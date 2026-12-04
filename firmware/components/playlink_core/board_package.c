#include "playlink.h"
#include <stdlib.h>
#include <string.h>
#include <ctype.h>
static uint32_t u32(const uint8_t *p) {return p[0]|((uint32_t)p[1]<<8)|((uint32_t)p[2]<<16)|((uint32_t)p[3]<<24);}
const pl_board_file *pl_board_find(const pl_board *b,const char *name) {
    for(unsigned i=0;i<b->count;i++) if(!strcmp(b->files[i].name,name))return &b->files[i];
    return NULL;
}
static bool wav(const uint8_t *p,unsigned n) {
    return n>=46 && n<=480044 && !memcmp(p,"RIFF",4) && u32(p+4)==n-8 && !memcmp(p+8,"WAVEfmt ",8) && u32(p+16)==16 &&
        p[20]==1 && p[21]==0 && p[22]==1 && p[23]==0 && u32(p+24)==16000 && u32(p+28)==32000 && p[32]==2 && p[33]==0 && p[34]==16 && p[35]==0 &&
        !memcmp(p+36,"data",4) && u32(p+40)==n-44 && !(n&1);
}
bool pl_board_parse(const uint8_t *data,size_t size,pl_board *out) {
    if(!data || !out || size<64 || size>PL_BOARD_CAPACITY || memcmp(data,"PLBOARD1",8) || u32(data+8)!=size)return false;
    unsigned json=u32(data+12),count=u32(data+16),layout=u32(data+20),view=u32(data+24);
    if(!json || json>65536 || !count || count>PL_BOARD_FILES || !pl_layout_valid(layout) || view>=PL_VIEW_COUNT)return false;
    unsigned table=64+((json+3)&~3u),offset=table+count*40;
    if(offset>size || memchr(data+64,0,json))return false;
    for(unsigned i=32;i<64;i++)if(!isxdigit(data[i]))return false;
    char *text=malloc(json+1);if(!text)return false;memcpy(text,data+64,json);text[json]=0;
    char error[2];bool ok=pl_catalog_parse(text,&out->catalog,error,sizeof(error));free(text);if(!ok)return false;
    out->count=0;out->layout=layout;out->view=view;out->revision=u32(data+28);memcpy(out->profile,data+32,32);out->profile[32]=0;
    for(unsigned i=0;i<count;i++) {
        const uint8_t *entry=data+table+i*40;unsigned n=u32(entry+32),at=u32(entry+36);
        if(!memchr(entry,0,32) || !entry[0] || at!=offset || !n || n>size-offset)return false;
        for(unsigned j=0;entry[j];j++)if(!isalnum(entry[j]) && entry[j]!='.')return false;
        pl_board_file *f=&out->files[out->count];memcpy(f->name,entry,32);f->data=data+offset;f->size=n;
        if(pl_board_find(out,f->name))return false;
        size_t len=strlen(f->name);
        if(len>5 && !strcmp(f->name+len-5,".bgra")) {if(n!=16384)return false;}
        else if(len>4 && !strcmp(f->name+len-4,".wav")) {if(!wav(f->data,n))return false;}
        else return false;
        out->count++;offset+=(n+3)&~3u;if(offset>size)return false;
    }
    if(offset!=size)return false;
    for(unsigned i=0;i<out->catalog.count;i++) {
        const pl_phrase *p=&out->catalog.items[i];char name[32];snprintf(name,sizeof(name),"%s.bgra",p->icon);
        const pl_board_file *f=pl_board_find(out,name);if(!f || f->size!=16384)return false;
        if(!p->silent && !pl_board_find(out,p->file))return false;
    }
    return true;
}
