#include "profile_storage.h"
#include "esp_partition.h"
#include "esp_heap_caps.h"
#include "mbedtls/sha256.h"
#include "nvs.h"
#include <string.h>
#include <stdlib.h>
static const esp_partition_t *slots[2];
static pl_board *active;
static esp_partition_mmap_handle_t active_map;
static lv_image_dsc_t pictures[PL_BOARD_FILES];
static int active_slot=-1,staging=-1;
static unsigned length,received;
static char expected[65],active_hash[65];
typedef struct {uint32_t version,slot,size;char hash[65];} record;
static void hash_bytes(const uint8_t *p,size_t n,char out[65]) {
    uint8_t digest[32];mbedtls_sha256(p,n,digest,0);
    for(unsigned i=0;i<32;i++)snprintf(out+i*2,3,"%02x",digest[i]);
}
static pl_board *map_board(int slot,unsigned size,const char *hash,esp_partition_mmap_handle_t *handle) {
    const void *data=NULL;if(size<64 || size>PL_BOARD_CAPACITY || esp_partition_mmap(slots[slot],0,size,ESP_PARTITION_MMAP_DATA,&data,handle)!=ESP_OK)return NULL;
    char actual[65];hash_bytes(data,size,actual);
    pl_board *board=heap_caps_calloc(1,sizeof(pl_board),MALLOC_CAP_SPIRAM|MALLOC_CAP_8BIT);
    if(strcmp(actual,hash) || !board || !pl_board_parse(data,size,board)) {free(board);esp_partition_munmap(*handle);return NULL;}
    return board;
}
static void activate(pl_board *board,int slot,esp_partition_mmap_handle_t handle,const char *hash) {
    pl_board *old=active;esp_partition_mmap_handle_t old_map=active_map;
    lv_image_cache_drop(NULL);active=board;active_slot=slot;active_map=handle;snprintf(active_hash,sizeof(active_hash),"%s",hash);catalog=board->catalog;
    memset(pictures,0,sizeof(pictures));
    for(unsigned i=0;i<board->count;i++)if(board->files[i].size==16384 && strstr(board->files[i].name,".bgra")) {
        pictures[i].header.magic=LV_IMAGE_HEADER_MAGIC;pictures[i].header.cf=LV_COLOR_FORMAT_ARGB8888;
        pictures[i].header.w=64;pictures[i].header.h=64;pictures[i].header.stride=256;
        pictures[i].data_size=16384;pictures[i].data=board->files[i].data;
    }
    if(old) {free(old);esp_partition_munmap(old_map);}
}
bool profile_storage_start(void) {
    if(esp_partition_register_external(NULL,0x810000,PL_BOARD_CAPACITY,"board_a",ESP_PARTITION_TYPE_DATA,0x40,&slots[0])!=ESP_OK ||
       esp_partition_register_external(NULL,0xc00000,PL_BOARD_CAPACITY,"board_b",ESP_PARTITION_TYPE_DATA,0x40,&slots[1])!=ESP_OK)return false;
    nvs_handle_t h;record saved={0};size_t n=sizeof(saved);
    if(nvs_open("playlink",NVS_READONLY,&h)!=ESP_OK)return true;
    esp_err_t e=nvs_get_blob(h,"board",&saved,&n);nvs_close(h);
    if(e==ESP_OK && n==sizeof(saved) && saved.version==1 && saved.slot<2 && saved.hash[64]==0) {
        esp_partition_mmap_handle_t handle;pl_board *board=map_board(saved.slot,saved.size,saved.hash,&handle);
        if(board)activate(board,saved.slot,handle,saved.hash);
    }
    return true;
}
const char *profile_active_id(void) {return active?active->profile:"";}
const char *profile_active_hash(void) {return active_hash;}
unsigned profile_received(void) {return received;}
void profile_abort(void) {staging=-1;length=received=0;expected[0]=0;}
bool profile_begin(unsigned size,const char *hash) {
    if(!slots[0] || !slots[1] || size<64 || size>PL_BOARD_CAPACITY || strlen(hash)!=64)return false;
    profile_abort();int slot=active_slot==0?1:0;
    if(esp_partition_erase_range(slots[slot],0,(size+4095)&~4095u)!=ESP_OK)return false;
    staging=slot;length=size;snprintf(expected,sizeof(expected),"%s",hash);return true;
}
bool profile_chunk(unsigned offset,const uint8_t *data,unsigned size) {
    if(staging<0 || !size || size>512 || offset>length || size>length-offset)return false;
    if(offset<received) {uint8_t prior[512];return offset+size<=received && esp_partition_read(slots[staging],offset,prior,size)==ESP_OK && !memcmp(prior,data,size);}
    if(offset!=received || esp_partition_write(slots[staging],offset,data,size)!=ESP_OK)return false;
    received+=size;return true;
}
bool profile_commit(void) {
    if(staging<0 || received!=length)return false;
    esp_partition_mmap_handle_t handle;pl_board *board=map_board(staging,length,expected,&handle);if(!board)return false;
    if(!ui_profile_lock()) {free(board);esp_partition_munmap(handle);return false;}
    nvs_handle_t h;esp_err_t e=nvs_open("playlink",NVS_READWRITE,&h);
    if(e==ESP_OK) {
        record saved={.version=1,.slot=staging,.size=length};memcpy(saved.hash,expected,65);
        e=nvs_set_blob(h,"board",&saved,sizeof(saved));if(e==ESP_OK)e=nvs_commit(h);nvs_close(h);
    }
    if(e==ESP_OK) {activate(board,staging,handle,expected);ui_profile_refresh();profile_abort();}
    else {free(board);esp_partition_munmap(handle);}
    ui_profile_unlock();return e==ESP_OK;
}
FILE *profile_audio(const char *name) {
    if(!active)return NULL;
    const pl_board_file *f=pl_board_find(active,name);
    return f?fmemopen((void *)f->data,f->size,"rb"):NULL;
}
const lv_image_dsc_t *profile_picture(const char *name) {
    if(!active)return NULL;
    char file[32];snprintf(file,sizeof(file),"%s.bgra",name);
    const pl_board_file *f=pl_board_find(active,file);return f?&pictures[f-active->files]:NULL;
}

unsigned profile_copy_active(uint8_t *out,unsigned capacity) {
    if(!active || active_slot<0)return 0;
    uint8_t header[64];if(esp_partition_read(slots[active_slot],0,header,sizeof(header))!=ESP_OK)return 0;
    unsigned n=header[8]|((unsigned)header[9]<<8)|((unsigned)header[10]<<16)|((unsigned)header[11]<<24);
    if(n<64 || n>capacity || n>PL_BOARD_CAPACITY)return 0;
    return esp_partition_read(slots[active_slot],0,out,n)==ESP_OK?n:0;
}
