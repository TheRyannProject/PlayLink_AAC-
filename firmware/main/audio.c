#include "app.h"
#include "profile_storage.h"
#include "bsp/esp-bsp.h"
#include "esp_codec_dev.h"
#include "esp_log.h"
#include "freertos/FreeRTOS.h"
#include "freertos/task.h"
#include "freertos/queue.h"
#include "speech.h"
#include "esp_heap_caps.h"
#include "esp_timer.h"
#include <limits.h>
#include <stdlib.h>
#include <stdatomic.h>
#include <string.h>
typedef struct { char file[64],label[24]; unsigned generation; } request;
static QueueHandle_t queue;
static esp_codec_dev_handle_t speaker;
static atomic_uint generation,volume;
static atomic_bool busy;
static portMUX_TYPE status_lock=portMUX_INITIALIZER_UNLOCKED;
static char status[96]="Starting audio";
static void set_status(const char *s) {
    portENTER_CRITICAL(&status_lock); snprintf(status,sizeof(status),"%s",s); portEXIT_CRITICAL(&status_lock);
}
void audio_status(char *s,unsigned n) { portENTER_CRITICAL(&status_lock); snprintf(s,n,"%s",status); portEXIT_CRITICAL(&status_lock); }
bool audio_busy(void) { return atomic_load(&busy) || (queue && uxQueueMessagesWaiting(queue)>0); }
void audio_set_volume(unsigned v) { atomic_store(&volume,v>PL_MAX_VOLUME?PL_MAX_VOLUME:v); }
unsigned audio_volume(void) { return atomic_load(&volume); }
void audio_stop(void) { atomic_fetch_add(&generation,1); if(queue) xQueueReset(queue); }
bool audio_submit(const pl_phrase *p) {
    if (!queue || !speaker) { set_status("Audio unavailable"); return false; }
    request r={.generation=atomic_load(&generation)};
    snprintf(r.file,sizeof(r.file),"%s",p->file); snprintf(r.label,sizeof(r.label),"%s",p->label);
    if (xQueueSend(queue,&r,0)!=pdTRUE) { set_status("Queue full - try again"); return false; }
    return true;
}
static void player(void *arg) {
    (void)arg; request r; int16_t mono[256],stereo[512]; char path[128],msg[96];
    while (true) {
        if (xQueueReceive(queue,&r,portMAX_DELAY)!=pdTRUE) continue;
        if (r.generation!=atomic_load(&generation)) continue;
        atomic_store(&busy,true);
        snprintf(path,sizeof(path),"%s/audio/%s",BSP_SD_MOUNT_POINT,r.file);
        FILE *f=profile_audio(r.file);
        if(!f && !profile_active_id()[0])f=fopen(path,"rb");
        if(!f && !profile_active_id()[0]) { snprintf(path,sizeof(path),"%s/%s",BSP_SD_MOUNT_POINT,r.file); f=fopen(path,"rb"); }
        if(!f && !profile_active_id()[0]) { snprintf(path,sizeof(path),"/recordings/%s",r.file); f=fopen(path,"rb"); }
        if (!f) { snprintf(msg,sizeof(msg),"Missing: %.63s",r.file); set_status(msg); ESP_LOGW("audio","Cannot open %s",path); atomic_store(&busy,false); continue; }
        pl_wav w; const char *error;
        if (!pl_wav_read(f,&w,&error)) { set_status(error); ESP_LOGE("audio","%s: %s",path,error); fclose(f); atomic_store(&busy,false); continue; }
        int16_t *processed=NULL;
        if(atomic_load(&device_even_sound)) {
            uint32_t count=w.data_bytes/2;
            if(count>PL_SPEECH_MAX_SAMPLES) {
                set_status("Keep speech under 15 seconds");fclose(f);atomic_store(&busy,false);continue;
            }
            int64_t started=esp_timer_get_time();
            processed=heap_caps_malloc(w.data_bytes,MALLOC_CAP_SPIRAM|MALLOC_CAP_8BIT);
            float *scratch=heap_caps_malloc(2*count*sizeof(float),MALLOC_CAP_SPIRAM|MALLOC_CAP_8BIT);
            pl_speech_stats stats;
            bool ok=processed && scratch && fread(processed,2,count,f)==count && pl_speech_process(processed,count,scratch,2*count,&stats);
            free(scratch);
            if(!ok) {
                free(processed);fclose(f);set_status("Speech preparation failed");
                ESP_LOGE("audio","Even sound unavailable; no unprocessed loud fallback");atomic_store(&busy,false);continue;
            }
            ESP_LOGI("audio","Even v1: %s rms=%.0f gain=%.3f peak=%u limited=%u min_gain=%.3f full_scale_in=%u prep_ms=%ld",
                r.file,(double)stats.active_rms,(double)stats.gain,stats.output_peak,stats.limited_samples,(double)stats.minimum_limiter_gain,stats.input_full_scale,(long)((esp_timer_get_time()-started)/1000));
        }
        if(r.generation!=atomic_load(&generation)) {free(processed);fclose(f);set_status("Stopped");atomic_store(&busy,false);continue;}
        /* Explicit stereo expansion; codec dev reconfigures BSP I2S for these slots. */
        esp_codec_dev_sample_info_t fs={.sample_rate=16000,.channel=2,.bits_per_sample=16};
        int rc=esp_codec_dev_open(speaker,&fs);
        if (rc) { set_status("Codec open failed"); ESP_LOGE("audio","Codec open: %d",rc);free(processed); fclose(f); atomic_store(&busy,false); continue; }
        unsigned applied=atomic_load(&volume);
        rc=esp_codec_dev_set_out_vol(speaker,applied);
        if(!rc)rc=esp_codec_dev_set_out_mute(speaker,applied==0);
        if(rc) { set_status("Codec volume failed"); esp_codec_dev_close(speaker);free(processed); fclose(f); atomic_store(&busy,false); continue; }
        snprintf(msg,sizeof(msg),"Speaking: %s",r.label); set_status(msg);
        uint32_t played=0,total=w.data_bytes/2; bool failed=false,stopped=false;
        while (played<total) {
            unsigned n=total-played>256?256:total-played;
            if(processed)memcpy(mono,processed+played,n*sizeof(int16_t));
            else if (fread(mono,sizeof(int16_t),n,f)!=n) { failed=true; set_status("Audio read failed"); break; }
            pl_pcm_ramp(mono,n,played,total);
            stopped=r.generation!=atomic_load(&generation);
            for (unsigned i=0;i<n;i++) {
                int16_t s=mono[i];
                if (stopped) s=(int16_t)((int32_t)s*(int32_t)(n-1-i)/(int32_t)n);
                stereo[2*i]=stereo[2*i+1]=s;
            }
            unsigned requested=atomic_load(&volume);
            rc=0;
            /* Avoid 62 redundant I2C volume writes per second. Ramp increases
             * one codec step per block; decreases and explicit mute are immediate. */
            if(requested!=applied) {
                unsigned next=requested>applied?applied+1:requested;
                rc=esp_codec_dev_set_out_vol(speaker,next);
                if(!rc)rc=esp_codec_dev_set_out_mute(speaker,next==0);
                if(!rc)applied=next;
            }
            if (!rc) rc=esp_codec_dev_write(speaker,stereo,n*4);
            if (rc) { failed=true; set_status("Audio output failed"); ESP_LOGE("audio","Codec write/volume: %d",rc); break; }
            played+=n; if (stopped) break;
        }
        /* Flush a zero tail before closing/muting the amp. */
        memset(stereo,0,sizeof(stereo));
        if(esp_codec_dev_write(speaker,stereo,sizeof(stereo))) { failed=true; set_status("Audio tail failed"); }
        vTaskDelay(pdMS_TO_TICKS(40));
        if(esp_codec_dev_close(speaker)) { failed=true; set_status("Codec close failed"); }
        fclose(f);
        free(processed);
        if (!failed) set_status(stopped?"Stopped":"Ready");
        atomic_store(&busy,false);
    }
}
bool audio_start(void) {
    atomic_store(&volume,settings.volume);
    ESP_LOGI("audio","Speech preset even-v1; mode=%s volume=%u; codec gain/rails unchanged",atomic_load(&device_even_sound)?"Even":"Original",settings.volume);
    speaker=bsp_audio_codec_speaker_init();
    if (!speaker) { set_status("Audio init failed"); return false; }
    queue=xQueueCreate(4,sizeof(request));
    if (!queue || xTaskCreate(player,"speech",6144,NULL,4,NULL)!=pdPASS) {
        if(queue) vQueueDelete(queue);
        queue=NULL; set_status("Audio task failed"); return false;
    }
    set_status("Ready"); return true;
}
