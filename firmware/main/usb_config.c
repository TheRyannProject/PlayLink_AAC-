#include "app.h"
#include "profile_storage.h"
#include "board_export.h"
#include <string.h>
#include <stdlib.h>
#include <ctype.h>
#include "freertos/FreeRTOS.h"
#include "freertos/task.h"
#include "esp_app_desc.h"
#include <stdio.h>
static bool hex_string(const char *s,unsigned n) {
    if(strlen(s)!=n)return false;
    for(unsigned i=0;i<n;i++)if(!isxdigit((unsigned char)s[i]))return false;
    return true;
}
static int nibble(char c) {return c<='9'?c-'0':tolower((unsigned char)c)-'a'+10;}
static void transfer_command(char *line) {
    char *save=NULL;char *prefix=strtok_r(line," ",&save),*nonce=strtok_r(NULL," ",&save),*command=strtok_r(NULL," ",&save);
    if(!prefix || strcmp(prefix,"PLX") || !nonce || !hex_string(nonce,16) || !command)return;
    char *a=strtok_r(NULL," ",&save),*b=strtok_r(NULL," ",&save),*extra=strtok_r(NULL," ",&save);
    bool ok=false;
    if(!strcmp(command,"EXPORT") && !a) {
        ok=profile_received()==0 && board_export_start();
        printf("\n{\"type\":\"board\",\"protocol\":1,\"board\":\"" PL_BOARD_ID "\",\"nonce\":\"%s\",\"ok\":%s,\"size\":%u,\"sha256\":\"%s\"}\n",nonce,ok?"true":"false",board_export_size(),board_export_hash());fflush(stdout);return;
    }
    if(!strcmp(command,"READ") && a && !b) {
        char *end;unsigned long offset=strtoul(a,&end,10);uint8_t data[512];unsigned n=0;
        if(*a && !*end && offset<PL_BOARD_CAPACITY)n=board_export_read((unsigned)offset,data,sizeof(data));
        char hex[1025];for(unsigned i=0;i<n;i++)snprintf(hex+i*2,3,"%02x",data[i]);hex[n*2]=0;
        printf("\n{\"type\":\"board\",\"protocol\":1,\"board\":\"" PL_BOARD_ID "\",\"nonce\":\"%s\",\"ok\":%s,\"offset\":%lu,\"data\":\"%s\"}\n",nonce,n?"true":"false",offset,hex);fflush(stdout);return;
    }
    if(!strcmp(command,"CLOSE") && !a) {board_export_end();ok=true;}
    else if(board_export_size() && strcmp(command,"HELLO"))ok=false;
    else

    if(!strcmp(command,"HELLO") && !a)ok=true;
    else if(!strcmp(command,"ABORT") && !a) {profile_abort();ok=true;}
    else if(!strcmp(command,"COMMIT") && !a)ok=profile_commit();
    else if(!strcmp(command,"BEGIN") && a && b && !extra && hex_string(b,64)) {
        char *end;unsigned long size=strtoul(a,&end,10);
        if(*a && !*end && size<=PL_BOARD_CAPACITY)ok=profile_begin((unsigned)size,b);
    } else if(!strcmp(command,"DATA") && a && b && !extra) {
        char *end;unsigned long offset=strtoul(a,&end,10);size_t n=strlen(b);
        if(*a && !*end && offset<=PL_BOARD_CAPACITY && n>0 && n<=1024 && !(n&1) && hex_string(b,n)) {
            uint8_t bytes[512];for(unsigned i=0;i<n/2;i++)bytes[i]=(uint8_t)((nibble(b[i*2])<<4)|nibble(b[i*2+1]));
            ok=profile_chunk((unsigned)offset,bytes,n/2);
        }
    }
    printf("\n{\"type\":\"board\",\"protocol\":1,\"board\":\"" PL_BOARD_ID "\",\"nonce\":\"%s\",\"ok\":%s,\"capacity\":%u,\"received\":%u,\"activeProfile\":\"%s\",\"activeHash\":\"%s\"}\n",nonce,ok?"true":"false",PL_BOARD_CAPACITY,profile_received(),profile_active_id(),profile_active_hash());
    fflush(stdout);
}
static void config_task(void *arg) {
    (void)arg; char line[1200];unsigned used=0;bool overflow=false;
    while(true) {
        board_export_tick();
        int ch=getchar();
        if(ch==EOF) { clearerr(stdin);vTaskDelay(pdMS_TO_TICKS(20));continue; }
        if(ch=='\r') continue;
        if(ch=='\n') {
            line[used]=0;char nonce[17];unsigned count;
            if(!overflow && pl_config_command(line,nonce,&count)) {
                bool ok=!count || ui_apply_layout(count);
                printf("\n{\"type\":\"config\",\"protocol\":1,\"board\":\"" PL_BOARD_ID "\",\"version\":\"%s\",\"nonce\":\"%s\",\"ok\":%s,\"tileCount\":%u,\"layouts\":[1,4,6],\"volume\":%u,\"evenSound\":%s,\"speechPreset\":\"even-v1\"}\n",
                    esp_app_get_description()->version,nonce,ok?"true":"false",device_tile_count,audio_volume(),atomic_load(&device_even_sound)?"true":"false");
                fflush(stdout);
            }
            else if(!overflow && !strncmp(line,"PLX ",4))transfer_command(line);
            used=0;overflow=false;
        } else if(ch<32 || ch>126 || used>=sizeof(line)-1) overflow=true;
        else if(!overflow) line[used++]=(char)ch;
    }
}
void usb_config_start(void) { xTaskCreate(config_task,"studio-config",8192,NULL,1,NULL); }
