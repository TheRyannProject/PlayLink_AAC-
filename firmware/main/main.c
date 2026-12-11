#include "app.h"
#include "profile_storage.h"
#include "bsp/esp-bsp.h"
#include "lvgl.h"
#include "esp_log.h"
#include "esp_system.h"
#include "esp_app_desc.h"
#include "esp_spiffs.h"
#include <stdlib.h>
#include <string.h>
pl_catalog catalog;
bool device_high_contrast;
pl_display_mode device_display_mode;
static char notice[96];
void app_main(void) {
    ESP_LOGI("playlink","PlayLink %s, offline; reset reason %d",esp_app_get_description()->version,esp_reset_reason());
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
    /* Optional app-exported settings. Read only; never format or write the card. */
    /* A saved watch choice, including OFF, wins over an old card file. */
    FILE *display=settings_has_display_preference()?NULL:fopen(BSP_SD_MOUNT_POINT "/display.json","rb");
    if(display) {
        char json[258]={0}; size_t n=fread(json,1,257,display);
        bool valid=!ferror(display) && n>0 && n<=256 && !memchr(json,0,n) && pl_display_parse(json,&device_high_contrast);
        fclose(display);
        if(!valid) { device_high_contrast=false; snprintf(notice,sizeof(notice),"Invalid display.json; normal view"); }
        ESP_LOGI("display","SD display config: %s; high contrast %s",valid?"accepted":"rejected",device_high_contrast?"on":"off");
    }
    if(!settings_has_display_preference()) device_display_mode=device_high_contrast?PL_VIEW_HIGH_CONTRAST:PL_VIEW_ORIGINAL;
    ESP_LOGI("display","High contrast %s; saved watch preference %s",device_high_contrast?"on":"off",settings_has_display_preference()?"yes":"no");
    esp_vfs_spiffs_conf_t recordings={.base_path="/recordings",.partition_label="speech",.max_files=2,.format_if_mount_failed=false};
    esp_err_t recordings_result=esp_vfs_spiffs_register(&recordings);
    ESP_LOGI("playlink","Bundled demo speech: %s",esp_err_to_name(recordings_result));
    if(recordings_result==ESP_OK && !strcmp(notice,"No SD card; speech unavailable")) snprintf(notice,sizeof(notice),"Demo speech; no SD card");
    bsp_display_lock(0);profile_storage_start();bsp_display_unlock();
    if(!audio_start()) snprintf(notice,sizeof(notice),"Audio initialization failed");
    if(notice[0]) ESP_LOGW("playlink","%s",notice);
    bsp_display_lock(0); lv_obj_delete(splash); ui_start(notice); bsp_display_unlock();
    usb_config_start();
    /* Wi-Fi, BLE and microphone are deliberately never initialized. */
}

