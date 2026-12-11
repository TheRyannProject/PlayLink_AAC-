#include "app.h"
#include "nvs.h"
#include "nvs_flash.h"
#include "esp_log.h"
pl_settings settings={35,70,0,20};
unsigned device_tile_count=4;
atomic_bool device_even_sound=true;
static bool ready;
static bool display_preference;
bool settings_has_display_preference(void) { return display_preference; }
/* Keep the 12-byte v1/v2 layout; the last two bytes were padding. */
typedef struct { uint32_t version; pl_settings value; uint8_t contrast, display_set; } saved_settings;
_Static_assert(sizeof(saved_settings)==12,"Preserve existing NVS layout");
void settings_load(void) {
    atomic_store(&device_even_sound,true);
    device_tile_count=4; ready=false; display_preference=false; device_high_contrast=false; device_display_mode=PL_VIEW_ORIGINAL;
    settings=(pl_settings){35,70,0,20};
    esp_err_t e=nvs_flash_init();
    if (e!=ESP_OK) { ESP_LOGE("settings","NVS unavailable (%s); keeping defaults, no erase",esp_err_to_name(e)); return; }
    ready=true; nvs_handle_t h;
    if (nvs_open("playlink",NVS_READONLY,&h)!=ESP_OK) return;
    uint8_t sound=1;
    if(nvs_get_u8(h,"even_sound",&sound)==ESP_OK && sound<=1)atomic_store(&device_even_sound,sound!=0);
    uint8_t layout=4;
    if(nvs_get_u8(h,"layout",&layout)==ESP_OK && pl_layout_valid(layout)) device_tile_count=layout;
    saved_settings stored={0}; size_t size=sizeof(stored);
    if(nvs_get_blob(h,"settings",&stored,&size)==ESP_OK && size==sizeof(stored) && (stored.version>=1 && stored.version<=5) &&
       (stored.version<3 || (stored.contrast<(stored.version==3?2:stored.version==4?5:PL_VIEW_COUNT) && stored.display_set<=1)) &&
       stored.value.volume<=PL_MAX_VOLUME && stored.value.brightness>=10 && stored.value.brightness<=100 &&
       stored.value.activation_ms<=1000 && stored.value.dim_seconds<=600) {
        settings=stored.value;
        /* Old idle-dim preferences must not disable the newly requested standby. */
        if(stored.version==1 || settings.dim_seconds) settings.dim_seconds=20;
        if(stored.version>=3 && stored.display_set) {
            /* Retired v4 grayscale maps to Original without resetting other settings. */
            device_display_mode=stored.contrast==4?PL_VIEW_ORIGINAL:(pl_display_mode)stored.contrast; device_high_contrast=device_display_mode!=PL_VIEW_ORIGINAL; display_preference=true;
        }
    }
    nvs_close(h);
}
bool settings_save(void) {
    if (!ready) return false;
    nvs_handle_t h; if (nvs_open("playlink",NVS_READWRITE,&h)!=ESP_OK) return false;
    saved_settings stored={.version=5,.value=settings,.contrast=device_display_mode,.display_set=1};
    /* One NVS blob avoids mixed settings if power fails between separate keys. */
    esp_err_t e=nvs_set_blob(h,"settings",&stored,sizeof(stored));
    if (!e) e=nvs_commit(h);
    nvs_close(h);
    if(e==ESP_OK) display_preference=true;
    return e==ESP_OK;
}

bool settings_set_layout(unsigned count) {
    if(!ready || !pl_layout_valid(count)) return false;
    nvs_handle_t h; if(nvs_open("playlink",NVS_READWRITE,&h)!=ESP_OK) return false;
    esp_err_t e=nvs_set_u8(h,"layout",(uint8_t)count);
    if(e==ESP_OK) e=nvs_commit(h);
    nvs_close(h);
    if(e==ESP_OK) device_tile_count=count;
    return e==ESP_OK;
}

bool settings_set_sound(bool enabled) {
    if(!ready)return false;
    nvs_handle_t h;if(nvs_open("playlink",NVS_READWRITE,&h)!=ESP_OK)return false;
    esp_err_t e=nvs_set_u8(h,"even_sound",enabled?1:0);
    if(e==ESP_OK)e=nvs_commit(h);
    nvs_close(h);
    if(e==ESP_OK)atomic_store(&device_even_sound,enabled);
    return e==ESP_OK;
}
