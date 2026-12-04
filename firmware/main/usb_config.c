#include "app.h"
#include "profile_storage.h"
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
    printf("\n{\"type\":\"board\",\"protocol\":1,\"board\":\"waveshare-esp32-s3-touch-lcd-1.83\",\"nonce\":\"%s\",\"ok\":%s,\"capacity\":%u,\"received\":%u,\"activeProfile\":\"%s\",\"activeHash\":\"%s\"}\n",nonce,ok?"true":"false",PL_BOARD_CAPACITY,profile_received(),profile_active_id(),profile_active_hash());
    fflush(stdout);
}
static void config_task(void *arg) {
    (void)arg; char line[1200];unsigned used=0;bool overflow=false;
    while(true) {
        int ch=getchar();
        if(ch==EOF) { clearerr(stdin);vTaskDelay(pdMS_TO_TICKS(20));continue; }
        if(ch=='\r') continue;
        if(ch=='\n') {
            line[used]=0;char nonce[17];unsigned count;
            if(!overflow && pl_config_command(line,nonce,&count)) {
                bool ok=!count || ui_apply_layout(count);
                printf("\n{\"type\":\"config\",\"protocol\":1,\"board\":\"waveshare-esp32-s3-touch-lcd-1.83\",\"version\":\"%s\",\"nonce\":\"%s\",\"ok\":%s,\"tileCount\":%u,\"layouts\":[1,4,6]}\n",
                    esp_app_get_description()->version,nonce,ok?"true":"false",device_tile_count);
                fflush(stdout);
            }
            else if(!overflow && !strncmp(line,"PLX ",4))transfer_command(line);
            used=0;overflow=false;
        } else if(ch<32 || ch>126 || used>=sizeof(line)-1) overflow=true;
        else if(!overflow) line[used++]=(char)ch;
    }
}
void usb_config_start(void) { xTaskCreate(config_task,"studio-config",8192,NULL,1,NULL); }
