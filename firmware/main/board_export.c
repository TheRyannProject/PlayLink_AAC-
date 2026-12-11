#include "board_export.h"
#include "profile_storage.h"
#include "pictures.h"
#include "bsp/esp-bsp.h"
#include "esp_heap_caps.h"
#include "esp_timer.h"
#include "mbedtls/sha256.h"
#include "cJSON.h"
#include <stdlib.h>
#include <string.h>
static uint8_t *snapshot;
static unsigned snapshot_size;
static char digest[65];
static int64_t expires;
static void put32(uint8_t *p,unsigned n) {p[0]=n;p[1]=n>>8;p[2]=n>>16;p[3]=n>>24;}
void board_export_end(void) {free(snapshot);snapshot=NULL;snapshot_size=0;digest[0]=0;}
void board_export_tick(void) {if(snapshot && esp_timer_get_time()>expires)board_export_end();}
unsigned board_export_size(void) {return snapshot_size;}
const char *board_export_hash(void) {return digest;}
unsigned board_export_read(unsigned offset,uint8_t *out,unsigned n) {
    if(!snapshot || offset>=snapshot_size || n>512)return 0;
    if(n>snapshot_size-offset)n=snapshot_size-offset;
    memcpy(out,snapshot+offset,n);expires=esp_timer_get_time()+30000000;return n;
}
typedef struct {char name[32],source[64];unsigned size,offset;bool audio;} export_file;
static int add_file(export_file *files,unsigned *count,unsigned *used,const char *source,bool audio) {
    for(unsigned i=0;i<*count;i++)if(files[i].audio==audio && !strcmp(files[i].source,source))return (int)i;
    if(*count>=PL_BOARD_FILES)return -1;
    export_file *f=&files[*count];snprintf(f->name,sizeof(f->name),"e%03u.%s",*count,audio?"wav":"bgra");
    snprintf(f->source,sizeof(f->source),"%s",source);f->audio=audio;f->offset=*used;
    if(audio) {
        char path[128];snprintf(path,sizeof(path),"%s/audio/%s",BSP_SD_MOUNT_POINT,source);FILE *in=fopen(path,"rb");
        if(!in){snprintf(path,sizeof(path),"%s/%s",BSP_SD_MOUNT_POINT,source);in=fopen(path,"rb");}
        if(!in){snprintf(path,sizeof(path),"/recordings/%s",source);in=fopen(path,"rb");}
        if(!in)return -1;
        pl_wav wav;const char *error;
        if(!pl_wav_read(in,&wav,&error) || wav.data_bytes>480000 || *used+44+wav.data_bytes>PL_BOARD_CAPACITY){fclose(in);return -1;}
        uint8_t *p=snapshot+*used;memset(p,0,44);memcpy(p,"RIFF",4);put32(p+4,36+wav.data_bytes);memcpy(p+8,"WAVEfmt ",8);
        put32(p+16,16);p[20]=1;p[22]=1;put32(p+24,16000);put32(p+28,32000);p[32]=2;p[34]=16;memcpy(p+36,"data",4);put32(p+40,wav.data_bytes);
        bool ok=fseek(in,wav.data_offset,SEEK_SET)==0 && fread(p+44,1,wav.data_bytes,in)==wav.data_bytes;fclose(in);if(!ok)return -1;
        f->size=44+wav.data_bytes;
    } else {
        const lv_image_dsc_t *image=pl_picture(source);
        if(!image || image->header.cf!=LV_COLOR_FORMAT_ARGB8888 || image->data_size!=16384 || *used+16384>PL_BOARD_CAPACITY)return -1;
        f->size=16384;memcpy(snapshot+*used,image->data,f->size);
    }
    unsigned aligned=(f->size+3)&~3u;if(*used+aligned>PL_BOARD_CAPACITY)return -1;
    memset(snapshot+*used+f->size,0,aligned-f->size);*used+=aligned;return (int)(*count)++;
}
bool board_export_start(void) {
    board_export_end();snapshot=heap_caps_malloc(PL_BOARD_CAPACITY,MALLOC_CAP_SPIRAM|MALLOC_CAP_8BIT);if(!snapshot)return false;
    if(profile_active_id()[0]) {
        snapshot_size=profile_copy_active(snapshot,PL_BOARD_CAPACITY);
        if(!snapshot_size){board_export_end();return false;}
    } else {
        const unsigned payload_start=64+65536+PL_BOARD_FILES*40;
        unsigned used=payload_start,count=0;bool ok=true;
        export_file *files=calloc(PL_BOARD_FILES,sizeof(*files));cJSON *root=cJSON_CreateObject(),*phrases=cJSON_CreateArray();
        if(!files || !root || !phrases){free(files);cJSON_Delete(root);cJSON_Delete(phrases);board_export_end();return false;}
        cJSON_AddNumberToObject(root,"version",2);cJSON_AddItemToObject(root,"phrases",phrases);
        for(unsigned i=0;i<catalog.count && ok;i++) {
            const pl_phrase *p=&catalog.items[i];if(!p->enabled)continue;
            int image=add_file(files,&count,&used,p->icon,false),audio=p->silent?-1:add_file(files,&count,&used,p->file,true);
            if(image<0 || (!p->silent && audio<0)){ok=false;break;}
            char icon[20],color[8];snprintf(icon,sizeof(icon),"e%03u",(unsigned)image);snprintf(color,sizeof(color),"#%06lx",(unsigned long)p->color);
            cJSON *entry=cJSON_CreateObject();if(!entry){ok=false;break;}cJSON_AddItemToArray(phrases,entry);
            cJSON_AddStringToObject(entry,"id",p->id);cJSON_AddStringToObject(entry,"label",p->label);
            cJSON_AddStringToObject(entry,"file",audio<0?"":files[audio].name);cJSON_AddStringToObject(entry,"icon",icon);
            cJSON_AddStringToObject(entry,"category",p->category);cJSON_AddStringToObject(entry,"target",p->target);cJSON_AddStringToObject(entry,"color",color);
            cJSON_AddNumberToObject(entry,"page",p->page);cJSON_AddNumberToObject(entry,"position",p->position);
            cJSON_AddBoolToObject(entry,"enabled",true);cJSON_AddBoolToObject(entry,"silent",p->silent);
        }
        char *json=ok?cJSON_PrintUnformatted(root):NULL;unsigned json_size=json?(unsigned)strlen(json):0;
        if(!json_size || json_size>65536)ok=false;
        if(ok) {
            unsigned table=64+((json_size+3)&~3u),payload=table+count*40,delta=payload_start-payload;
            memmove(snapshot+payload,snapshot+payload_start,used-payload_start);memset(snapshot,0,payload);
            memcpy(snapshot,"PLBOARD1",8);snapshot_size=used-delta;put32(snapshot+8,snapshot_size);put32(snapshot+12,json_size);put32(snapshot+16,count);
            memset(snapshot+32,'0',32);memcpy(snapshot+64,json,json_size);
            for(unsigned i=0;i<count;i++){uint8_t *entry=snapshot+table+i*40;memcpy(entry,files[i].name,strlen(files[i].name));put32(entry+32,files[i].size);put32(entry+36,files[i].offset-delta);}
        }
        free(json);free(files);cJSON_Delete(root);if(!ok){board_export_end();return false;}
    }
    put32(snapshot+20,device_tile_count);put32(snapshot+24,device_display_mode);
    pl_board *check=heap_caps_calloc(1,sizeof(pl_board),MALLOC_CAP_SPIRAM|MALLOC_CAP_8BIT);
    bool valid=check && pl_board_parse(snapshot,snapshot_size,check);free(check);
    if(!valid){board_export_end();return false;}
    uint8_t hash[32];mbedtls_sha256(snapshot,snapshot_size,hash,0);for(unsigned i=0;i<32;i++)snprintf(digest+i*2,3,"%02x",hash[i]);
    expires=esp_timer_get_time()+30000000;return true;
}
