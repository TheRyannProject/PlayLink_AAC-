#include "playlink.h"
#include "cJSON.h"
#include <string.h>
#include <stdlib.h>
#include <ctype.h>
#include <math.h>
#include "default_phrases.inc"
static bool string_field(cJSON *o,const char *key,char *dst,size_t n,bool optional) {
    cJSON *v=cJSON_GetObjectItemCaseSensitive(o,key);
    if (!v && optional) { dst[0]=0; return true; }
    if (!cJSON_IsString(v) || (!optional && !v->valuestring[0]) || strlen(v->valuestring)>=n) return false;
    for (const unsigned char *p=(const unsigned char *)v->valuestring;*p;p++) if (*p<32 || *p>126) return false;
    strcpy(dst,v->valuestring); return true;
}
static bool number(cJSON *o,const char *key,int max,int *out) {
    cJSON *v=cJSON_GetObjectItemCaseSensitive(o,key);
    if (!cJSON_IsNumber(v) || !isfinite(v->valuedouble) || v->valuedouble<0 || v->valuedouble>max || floor(v->valuedouble)!=v->valuedouble) return false;
    *out=v->valueint; return true;
}
bool pl_catalog_parse(const char *json,pl_catalog *out,char *err,unsigned cap) {
    const char *end=NULL; cJSON *root=cJSON_ParseWithOpts(json,&end,true);
    pl_catalog *tmp=calloc(1,sizeof(*tmp)); bool ok=false; const char *why="Invalid phrase JSON";
    if (!root || !tmp || !cJSON_IsObject(root)) goto done;
    int version; if (!number(root,"version",2,&version) || version!=2) goto done;
    cJSON *a=cJSON_GetObjectItemCaseSensitive(root,"phrases");
    if (!cJSON_IsArray(a) || cJSON_GetArraySize(a)<1 || cJSON_GetArraySize(a)>PL_MAX_PHRASES) goto done;
    cJSON *o; unsigned enabled=0;
    cJSON_ArrayForEach(o,a) {
        pl_phrase *p=&tmp->items[tmp->count]; int page,pos; char color[8];
        if (!cJSON_IsObject(o) || !string_field(o,"id",p->id,sizeof(p->id),false) ||
            !string_field(o,"label",p->label,sizeof(p->label),false) ||
            !string_field(o,"file",p->file,sizeof(p->file),true) ||
            !string_field(o,"icon",p->icon,sizeof(p->icon),true) ||
            !string_field(o,"category",p->category,sizeof(p->category),false) ||
            !string_field(o,"color",color,sizeof(color),false) ||
            !string_field(o,"target",p->target,sizeof(p->target),true) ||
            !number(o,"page",PL_MAX_PAGES-1,&page) || !number(o,"position",3,&pos)) goto done;
        if (color[0]!='#' || strlen(color)!=7) goto done;
        for (int k=1;k<7;k++) if (!isxdigit((unsigned char)color[k])) goto done;
        p->color=(uint32_t)strtoul(color+1,NULL,16); p->page=page; p->position=pos;
        cJSON *e=cJSON_GetObjectItemCaseSensitive(o,"enabled"); if (!cJSON_IsBool(e)) goto done;
        p->enabled=cJSON_IsTrue(e); enabled+=p->enabled;
        cJSON *silent=cJSON_GetObjectItemCaseSensitive(o,"silent");
        if(silent && !cJSON_IsBool(silent)) goto done;
        p->silent=cJSON_IsTrue(silent);
        if(p->silent && !p->target[0]) goto done;
        size_t len=strlen(p->file);
        if ((!p->silent || len) && (len<5 || strcmp(p->file+len-4,".wav") || strstr(p->file,".."))) goto done;
        for (const char *q=p->file;*q;q++) if (!isalnum((unsigned char)*q) && *q!='_' && *q!='-' && *q!='.') goto done;
        for (unsigned j=0;j<tmp->count;j++) {
            pl_phrase *other=&tmp->items[j];
            if (!strcmp(p->id,other->id) || (p->enabled && other->enabled && !strcmp(p->category,other->category) && page==other->page && pos==other->position)) { why="Duplicate ID or page position"; goto done; }
        }
        tmp->count++;
    }
    if (!enabled) { why="No enabled phrases"; goto done; }
    bool home=false;
    for(unsigned i=0;i<tmp->count;i++) {
        pl_phrase *p=&tmp->items[i];
        if(p->enabled && !strcmp(p->category,"home")) home=true;
        if(!p->enabled || !p->target[0]) continue;
        bool found=false;
        for(unsigned j=0;j<tmp->count;j++) if(tmp->items[j].enabled && !strcmp(p->target,tmp->items[j].category)) found=true;
        if(!found) { why="Menu points to an empty screen"; goto done; }
    }
    if(!home) { why="Missing home screen"; goto done; }
    *out=*tmp; ok=true;
done:
    if (cap) snprintf(err,cap,"%s",ok?"":why);
    free(tmp); cJSON_Delete(root); return ok;
}
void pl_catalog_default(pl_catalog *out) { char err[1]; if (!pl_catalog_parse(default_json,out,err,sizeof(err))) memset(out,0,sizeof(*out)); }
unsigned pl_page_count(const pl_catalog *c,const char *cat) {
    unsigned count=0,max=0;
    for (unsigned i=0;i<c->count;i++) if (c->items[i].enabled && (!cat || !strcmp(cat,c->items[i].category))) {
        count++; if (c->items[i].page>max) max=c->items[i].page;
    }
    return count?max+1:1;
}
const pl_phrase *pl_slot(const pl_catalog *c,const char *cat,unsigned page,unsigned slot) {
    if(!cat) cat="home";
    for (unsigned i=0;i<c->count;i++) if (c->items[i].enabled && !strcmp(cat,c->items[i].category) && c->items[i].page==page && c->items[i].position==slot) return &c->items[i];
    return NULL;
}

unsigned pl_layout_page_count(const pl_catalog *c,const char *cat,unsigned count) {
    if(!pl_layout_valid(count)) return 1;
    if(count==4) return pl_page_count(c,cat);
    if(!cat) cat="home";
    unsigned n=0;
    for(unsigned i=0;i<c->count;i++) if(c->items[i].enabled && !strcmp(cat,c->items[i].category)) n++;
    return n?(n+count-1)/count:1;
}
const pl_phrase *pl_layout_slot(const pl_catalog *c,const char *cat,unsigned page,unsigned slot,unsigned count) {
    if(!pl_layout_valid(count) || slot>=count || page>=pl_layout_page_count(c,cat,count)) return NULL;
    if(count==4) return pl_slot(c,cat,page,slot);
    unsigned n=0,target=page*count+slot;
    for(unsigned p=0;p<PL_MAX_PAGES;p++) for(unsigned s=0;s<4;s++) {
        const pl_phrase *item=pl_slot(c,cat,p,s);
        if(item && n++==target) return item;
    }
    return NULL;
}
bool pl_config_command(const char *line,char nonce[17],unsigned *count) {
    size_t n=strlen(line);
    if(n<26 || n>31 || strncmp(line,"PLCFG ",6) || line[22]!=' ') return false;
    for(unsigned i=6;i<22;i++) if(!isxdigit((unsigned char)line[i])) return false;
    if(!strcmp(line+23,"GET")) *count=0;
    else if(n==31 && !strncmp(line+23,"LAYOUT ",7) && (line[30]=='1' || line[30]=='4' || line[30]=='6')) *count=(unsigned)(line[30]-'0');
    else return false;
    memcpy(nonce,line+6,16);nonce[16]=0;return true;
}
