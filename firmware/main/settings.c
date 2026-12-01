#include "app.h"
#include "nvs.h"
#include "nvs_flash.h"
#include "esp_log.h"
pl_settings settings={35,70,0,20};
static bool ready;
typedef struct { uint32_t version; pl_settings value; } saved_settings;
void settings_load(void) {
    esp_err_t e=nvs_flash_init();
    if (e!=ESP_OK) { ESP_LOGE("settings","NVS unavailable (%s); keeping defaults, no erase",esp_err_to_name(e)); return; }
    ready=true; nvs_handle_t h;
    if (nvs_open("playlink",NVS_READONLY,&h)!=ESP_OK) return;
    saved_settings stored={0}; size_t size=sizeof(stored);
    if(nvs_get_blob(h,"settings",&stored,&size)==ESP_OK && size==sizeof(stored) && (stored.version==1 || stored.version==2) &&
       stored.value.volume<=PL_MAX_VOLUME && stored.value.brightness>=10 && stored.value.brightness<=100 &&
       stored.value.activation_ms<=1000 && stored.value.dim_seconds<=600) {
        settings=stored.value;
        /* Old idle-dim preferences must not disable the newly requested standby. */
        if(stored.version==1 || settings.dim_seconds) settings.dim_seconds=20;
    }
    nvs_close(h);
}
bool settings_save(void) {
    if (!ready) return false;
    nvs_handle_t h; if (nvs_open("playlink",NVS_READWRITE,&h)!=ESP_OK) return false;
    saved_settings stored={.version=2,.value=settings};
    /* One NVS blob avoids mixed settings if power fails between separate keys. */
    esp_err_t e=nvs_set_blob(h,"settings",&stored,sizeof(stored));
    if (!e) e=nvs_commit(h);
    nvs_close(h); return e==ESP_OK;
}
