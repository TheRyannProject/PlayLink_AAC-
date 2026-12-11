#include "app.h"
#include "nvs.h"
#ifdef NDEBUG
#undef NDEBUG
#endif
#include <assert.h>
#include <stdio.h>
#include <string.h>
bool device_high_contrast;
pl_display_mode device_display_mode;
static unsigned char stored[12],pending[12];
static size_t stored_size;
static uint8_t stored_layout=4,pending_layout=4;
static bool blob_pending,layout_pending;
static uint8_t stored_sound=255,pending_sound;static bool sound_pending;
esp_err_t nvs_get_u8(nvs_handle_t h,const char *key,uint8_t *out) { (void)h;if(!strcmp(key,"even_sound")){if(stored_sound==255)return 1;*out=stored_sound;return ESP_OK;}assert(!strcmp(key,"layout"));*out=stored_layout;return ESP_OK; }
static int init_error,write_error,commit_error;
esp_err_t nvs_flash_init(void) { return init_error; }
esp_err_t nvs_open(const char *name,int mode,nvs_handle_t *h) {
    assert(!strcmp(name,"playlink")); (void)mode; *h=1; return ESP_OK;
}
esp_err_t nvs_get_blob(nvs_handle_t h,const char *key,void *data,size_t *size) {
    (void)h; assert(!strcmp(key,"settings"));
    if(!stored_size || *size<stored_size) return 1;
    memcpy(data,stored,stored_size); *size=stored_size; return ESP_OK;
}
esp_err_t nvs_set_blob(nvs_handle_t h,const char *key,const void *data,size_t size) {
    (void)h; assert(!strcmp(key,"settings")); assert(size==12);
    if(write_error) return write_error;
    blob_pending=true;memcpy(pending,data,size); return ESP_OK;
}
esp_err_t nvs_commit(nvs_handle_t h) {
    (void)h; if(commit_error) return commit_error;
    if(blob_pending) { memcpy(stored,pending,12); stored_size=12; }
    if(layout_pending) stored_layout=pending_layout;
    if(sound_pending)stored_sound=pending_sound;
    return ESP_OK;
}
void nvs_close(nvs_handle_t h) { (void)h;blob_pending=layout_pending=sound_pending=false; }
esp_err_t nvs_set_u8(nvs_handle_t h,const char *key,uint8_t value) { (void)h;if(write_error)return write_error;if(!strcmp(key,"even_sound")){pending_sound=value;sound_pending=true;return ESP_OK;}assert(!strcmp(key,"layout"));pending_layout=value;layout_pending=true;return ESP_OK; }
static void legacy(unsigned version,unsigned volume,unsigned sleep) {
    memset(stored,0,sizeof(stored)); stored_size=12;
    stored[0]=(unsigned char)version;stored[4]=(unsigned char)volume;
    stored[5]=80;stored[6]=150;stored[8]=(unsigned char)sleep;
    stored[10]=0xa5;stored[11]=0xff; /* Old struct padding is not a preference. */
}
int main(void) {
    assert(PL_MAX_VOLUME==100);
    settings_load();assert(settings.volume==35 && !settings_has_display_preference());
    legacy(1,90,0);settings_load();
    assert(settings.volume==90 && settings.brightness==80 && settings.activation_ms==150);
    assert(settings.dim_seconds==20 && !device_high_contrast && !settings_has_display_preference());
    legacy(2,85,0);settings_load();assert(settings.dim_seconds==0 && settings.volume==85);
    settings.volume=100;device_high_contrast=true;device_display_mode=PL_VIEW_HIGH_CONTRAST;assert(settings_save());
    settings_load();assert(settings.volume==100 && device_high_contrast && settings_has_display_preference());
    device_high_contrast=false;device_display_mode=PL_VIEW_ORIGINAL;assert(settings_save());settings_load();
    assert(!device_high_contrast && settings_has_display_preference()); /* OFF overrides SD, too. */
    assert(settings.brightness==80 && settings.activation_ms==150 && settings.dim_seconds==0);
    commit_error=1;device_high_contrast=true;device_display_mode=PL_VIEW_HIGH_CONTRAST;assert(!settings_save());commit_error=0;
    settings_load();assert(!device_high_contrast && settings.volume==100);
    write_error=1;device_high_contrast=true;device_display_mode=PL_VIEW_HIGH_CONTRAST;assert(!settings_save());write_error=0;
    settings_load();assert(!device_high_contrast);
    for(unsigned mode=0;mode<PL_VIEW_COUNT;mode++) {
        device_display_mode=(pl_display_mode)mode; assert(settings_save());settings_load();
        assert(device_display_mode==mode && device_high_contrast==(mode!=0));
    }
    legacy(3,80,20);stored[10]=1;stored[11]=1;settings_load();
    assert(device_display_mode==PL_VIEW_HIGH_CONTRAST && settings.volume==80);
    legacy(4,100,0);stored[10]=4;stored[11]=1;settings_load();
    assert(device_display_mode==PL_VIEW_ORIGINAL && !device_high_contrast && settings_has_display_preference());
    assert(settings.volume==100 && settings.brightness==80 && settings.dim_seconds==0);
    assert(settings_save());assert(stored[0]==5 && stored[10]==0);settings_load();
    assert(device_display_mode==PL_VIEW_ORIGINAL && settings.volume==100);
    for(unsigned n=1;n<=6;n++) {
        if(n==1 || n==4 || n==6) {assert(settings_set_layout(n));settings_load();assert(device_tile_count==n && settings.volume==100);}
        else assert(!settings_set_layout(n));
    }
    commit_error=1;assert(!settings_set_layout(1));assert(device_tile_count==6);commit_error=0;
    settings_load();assert(device_tile_count==6);stored_layout=2;settings_load();assert(device_tile_count==4);
    stored[4]=101;settings_load();assert(settings.volume==35 && !settings_has_display_preference());
    legacy(3,80,20);settings_load();assert(settings.volume==35); /* invalid boolean bytes */
    stored_size=8;settings_load();assert(settings.volume==35);
    legacy(9,80,20);settings_load();assert(settings.volume==35);
    assert(atomic_load(&device_even_sound));assert(settings_set_sound(false));settings_load();assert(!atomic_load(&device_even_sound));
    commit_error=1;assert(!settings_set_sound(true));commit_error=0;settings_load();assert(!atomic_load(&device_even_sound));
    write_error=1;assert(!settings_set_sound(true));write_error=0;settings_load();assert(!atomic_load(&device_even_sound));
    assert(settings_set_sound(true));settings_load();assert(atomic_load(&device_even_sound));
    stored_sound=2;settings_load();assert(atomic_load(&device_even_sound));
    init_error=1;settings_load();assert(!settings_save());assert(!settings_set_sound(false));
    puts("PASS: settings v1/v2 migration, 100 volume, contrast ON/OFF persistence, failed writes, invalid data and no-erase defaults");
    return 0;
}
