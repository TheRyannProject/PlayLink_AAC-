#include "profile_storage.h"
#include "esp_partition.h"
#include "nvs.h"
#include <stdlib.h>
#include <string.h>
#ifdef NDEBUG
#undef NDEBUG
#endif
#include <assert.h>
pl_catalog catalog;pl_settings settings;bool device_high_contrast;pl_display_mode device_display_mode;unsigned device_tile_count=4;
static uint8_t *flash[2],*original;static size_t original_size;
static esp_partition_t parts[2]={{0},{1}};static uint8_t saved[128],pending[128];static size_t saved_size,pending_size;
static bool fail_commit,fail_write;static unsigned refreshes;static int protected_slot=-1;
void lv_image_cache_drop(const void *p){(void)p;}
bool ui_profile_lock(void){return true;}void ui_profile_unlock(void){}void ui_profile_refresh(void){refreshes++;}
int mbedtls_sha256(const unsigned char *p,size_t n,unsigned char *out,int mode){(void)mode;memset(out,n==original_size && !memcmp(p,original,n)?0x11:0x22,32);return 0;}
esp_err_t esp_partition_register_external(void *chip,size_t offset,size_t size,const char *name,int type,int sub,const esp_partition_t **out){(void)chip;(void)name;(void)type;(void)sub;assert(size==PL_BOARD_CAPACITY);unsigned slot=offset==0x810000?0:1;assert(offset==0x810000 || offset==0xc00000);*out=&parts[slot];return 0;}
esp_err_t esp_partition_erase_range(const esp_partition_t *p,size_t at,size_t n){assert((int)p->slot!=protected_slot && at+n<=PL_BOARD_CAPACITY);memset(flash[p->slot]+at,255,n);return 0;}
esp_err_t esp_partition_read(const esp_partition_t *p,size_t at,void *out,size_t n){assert(at+n<=PL_BOARD_CAPACITY);memcpy(out,flash[p->slot]+at,n);return 0;}
esp_err_t esp_partition_write(const esp_partition_t *p,size_t at,const void *data,size_t n){assert((int)p->slot!=protected_slot && at+n<=PL_BOARD_CAPACITY);if(fail_write)return 1;memcpy(flash[p->slot]+at,data,n);return 0;}
esp_err_t esp_partition_mmap(const esp_partition_t *p,size_t at,size_t n,int mode,const void **out,esp_partition_mmap_handle_t *handle){(void)mode;assert(at+n<=PL_BOARD_CAPACITY);*out=flash[p->slot]+at;*handle=p->slot;return 0;}
void esp_partition_munmap(esp_partition_mmap_handle_t h){(void)h;}
esp_err_t nvs_open(const char *name,int mode,nvs_handle_t *h){(void)mode;assert(!strcmp(name,"playlink"));*h=1;return 0;}
esp_err_t nvs_get_blob(nvs_handle_t h,const char *key,void *out,size_t *n){(void)h;assert(!strcmp(key,"board"));if(!saved_size || *n<saved_size)return 1;memcpy(out,saved,saved_size);*n=saved_size;return 0;}
esp_err_t nvs_set_blob(nvs_handle_t h,const char *key,const void *data,size_t n){(void)h;assert(!strcmp(key,"board") && n<=128);memcpy(pending,data,n);pending_size=n;return 0;}
esp_err_t nvs_commit(nvs_handle_t h){(void)h;if(fail_commit)return 1;memcpy(saved,pending,pending_size);saved_size=pending_size;return 0;}
void nvs_close(nvs_handle_t h){(void)h;}
#ifdef _WIN32
FILE *fmemopen(void *data,size_t n,const char *mode){(void)mode;FILE *f=tmpfile();if(f){fwrite(data,1,n,f);rewind(f);}return f;}
#endif
static void upload(void){for(unsigned at=0;at<original_size;at+=512){unsigned n=original_size-at>512?512:original_size-at;assert(profile_chunk(at,original+at,n));}}
int main(int argc,char **argv){
    assert(argc==2);FILE *f=fopen(argv[1],"rb");assert(f);fseek(f,0,SEEK_END);original_size=ftell(f);rewind(f);original=malloc(original_size);assert(fread(original,1,original_size,f)==original_size);fclose(f);
    for(unsigned i=0;i<2;i++){flash[i]=malloc(PL_BOARD_CAPACITY);assert(flash[i]);memset(flash[i],255,PL_BOARD_CAPACITY);}
    char hash[65];memset(hash,'1',64);hash[64]=0;
    assert(profile_storage_start());assert(!profile_active_id()[0]);assert(!profile_commit());
    assert(profile_begin(original_size,hash));assert(!profile_chunk(5,original,10));assert(profile_chunk(0,original,512));assert(profile_chunk(0,original,512));assert(profile_received()==512);assert(!profile_commit());profile_abort();assert(!profile_active_id()[0]);
    assert(profile_begin(original_size,hash));upload();assert(profile_commit());protected_slot=0;assert(refreshes==1 && profile_active_id()[0]);assert(!strcmp(profile_active_hash(),hash));
    FILE *audio=profile_audio("t000.wav");assert(audio);pl_wav wav;const char *err;assert(pl_wav_read(audio,&wav,&err));fclose(audio);assert(profile_picture("i000"));
    assert(profile_begin(original_size,hash));fail_write=true;assert(!profile_chunk(0,original,512));fail_write=false;upload();fail_commit=true;assert(!profile_commit());fail_commit=false;assert(refreshes==1 && !strcmp(profile_active_hash(),hash));profile_abort();
    assert(profile_begin(original_size,hash));upload();flash[1][original_size-1]^=1;assert(!profile_commit());profile_abort();assert(refreshes==1);
    assert(profile_storage_start());assert(!strcmp(profile_active_hash(),hash)); /* Persisted slot reload, not uncommitted staging. */
    assert(profile_begin(original_size,hash));upload();assert(profile_commit());protected_slot=1;assert(refreshes==2);
    puts("PASS: actual storage driver preserves active slot on abort, failed writes, failed NVS commit and hash mismatch; duplicate chunks, WAV playback, pictures and persisted reload");return 0;
}
