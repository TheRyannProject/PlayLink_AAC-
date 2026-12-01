#include "app.h"
#include "bsp/esp-bsp.h"
#include "lvgl.h"
#include "esp_log.h"
#include "esp_system.h"
#include "esp_spiffs.h"
#include <stdlib.h>
#include <string.h>
pl_catalog catalog;
static char notice[96];
void app_main(void) {
    ESP_LOGI("playlink","PlayLink 0.4.0, offline; reset reason %d",esp_reset_reason());
    settings_load();
    if (board_start()!=ESP_OK) { ESP_LOGE("playlink","Display bring-up failed; stopped"); return; }
    bsp_display_lock(0);
    lv_obj_t *splash=lv_label_create(lv_screen_active());
    lv_label_set_text(splash,"PlayLink\nStarting..."); lv_obj_center(splash);
    bsp_display_unlock();
    pl_catalog_default(&catalog);
    if (board_sd()) {
        FILE *f=fopen(BSP_SD_MOUNT_POINT "/phrases.json","rb");
        if(f) {
            if(fseek(f,0,SEEK_END)==0) {
                long n=ftell(f);
                if(n>0 && n<=65536 && fseek(f,0,SEEK_SET)==0) {
                    char *json=calloc(1,(size_t)n+1);
                    if(json && fread(json,1,n,f)==(size_t)n && pl_catalog_parse(json,&catalog,notice,sizeof(notice))) notice[0]=0;
                    else if(!notice[0]) snprintf(notice,sizeof(notice),"Config unreadable; defaults");
                    free(json);
                } else snprintf(notice,sizeof(notice),"Config too large/empty; defaults");
            }
            fclose(f);
        } else snprintf(notice,sizeof(notice),"Default phrases; add phrases.json");
    } else snprintf(notice,sizeof(notice),"No SD card; speech unavailable");
    esp_vfs_spiffs_conf_t recordings={.base_path="/recordings",.partition_label="speech",.max_files=2,.format_if_mount_failed=false};
    esp_err_t recordings_result=esp_vfs_spiffs_register(&recordings);
    ESP_LOGI("playlink","Bundled demo speech: %s",esp_err_to_name(recordings_result));
    if(recordings_result==ESP_OK && !strcmp(notice,"No SD card; speech unavailable")) snprintf(notice,sizeof(notice),"Demo speech; no SD card");
    if(!audio_start()) snprintf(notice,sizeof(notice),"Audio initialization failed");
    if(notice[0]) ESP_LOGW("playlink","%s",notice);
    bsp_display_lock(0); lv_obj_delete(splash); ui_start(notice); bsp_display_unlock();
    /* Wi-Fi, BLE and microphone are deliberately never initialized. */
}

