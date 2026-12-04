#include "playlink.h"
#include "cJSON.h"
#include <string.h>
bool pl_display_parse(const char *json, bool *high_contrast) {
    if(!json || !high_contrast || strlen(json)>256) return false;
    cJSON *root=cJSON_ParseWithOpts(json,NULL,true);
    if(!cJSON_IsObject(root)) { cJSON_Delete(root); return false; }
    unsigned seen=0; bool valid=true, value=false;
    for(cJSON *item=root->child;item;item=item->next) {
        unsigned bit=0;
        if(!strcmp(item->string,"schemaVersion")) { bit=1; valid=cJSON_IsNumber(item) && item->valuedouble==1; }
        else if(!strcmp(item->string,"boardId")) { bit=2; valid=cJSON_IsString(item) && !strcmp(item->valuestring,"waveshare-esp32-s3-touch-lcd-1.83"); }
        else if(!strcmp(item->string,"highContrast")) { bit=4; valid=cJSON_IsBool(item); value=cJSON_IsTrue(item); }
        else valid=false;
        if(!valid || (seen & bit)) { valid=false; break; }
        seen|=bit;
    }
    valid=valid && seen==7;
    if(valid) *high_contrast=value;
    cJSON_Delete(root); return valid;
}

bool pl_display_pixels(uint8_t *bgra, size_t bytes, pl_display_mode mode) {
    if(!bgra || bytes%4 || mode<PL_VIEW_ORIGINAL || mode>=PL_VIEW_COUNT) return false;
    if(mode==PL_VIEW_ORIGINAL) return true;
    for(size_t i=0;i<bytes;i+=4) {
        if(mode==PL_VIEW_HIGH_CONTRAST) {
            for(unsigned c=0;c<3;c++) {
                int value=((int)bgra[i+c]-128)*145/100+128;
                bgra[i+c]=(uint8_t)(value<0?0:value>255?255:value);
            }
        } else {
            unsigned level=(54u*bgra[i+2]+183u*bgra[i+1]+19u*bgra[i]+128u)>>8;
            level=255-level; if(level) level=128+(level*127+127)/255;
            bgra[i]=(uint8_t)(mode==PL_VIEW_YELLOW_BLACK?0:level);
            bgra[i+1]=bgra[i+2]=(uint8_t)level;
        }
    }
    return true;
}
