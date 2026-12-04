#include "app.h"
#include "freertos/FreeRTOS.h"
#include "freertos/task.h"
#include "esp_app_desc.h"
#include <stdio.h>
static void config_task(void *arg) {
    (void)arg; char line[96];unsigned used=0;bool overflow=false;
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
            used=0;overflow=false;
        } else if(ch<32 || ch>126 || used>=sizeof(line)-1) overflow=true;
        else if(!overflow) line[used++]=(char)ch;
    }
}
void usb_config_start(void) { xTaskCreate(config_task,"studio-config",4096,NULL,1,NULL); }
