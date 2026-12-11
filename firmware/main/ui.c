#include "app.h"
#include "profile_storage.h"
#include "bsp/esp-bsp.h"
#include "lvgl.h"
#include "pictures.h"
#include "esp_timer.h"
#include "esp_log.h"
#include "esp_heap_caps.h"
#include <string.h>
static lv_obj_t *root,*status_label,*battery_label,*battery_header;
static pl_power latest_power;
static void refresh_battery_header(void) {
    if(!battery_header) return;
    const pl_power p=latest_power;
    const char *icon=LV_SYMBOL_BATTERY_EMPTY;
    if(p.percent>=90) icon=LV_SYMBOL_BATTERY_FULL;
    else if(p.percent>=60) icon=LV_SYMBOL_BATTERY_3;
    else if(p.percent>=35) icon=LV_SYMBOL_BATTERY_2;
    else if(p.percent>=15) icon=LV_SYMBOL_BATTERY_1;
    char text[40];
    if(!p.valid) snprintf(text,sizeof(text),LV_SYMBOL_BATTERY_EMPTY " --");
    else if(!p.battery) snprintf(text,sizeof(text),LV_SYMBOL_USB " USB");
    else if(p.percent<0) snprintf(text,sizeof(text),LV_SYMBOL_BATTERY_EMPTY " ?");
    else snprintf(text,sizeof(text),"%s%s %d%%",p.charging?LV_SYMBOL_CHARGE:"",icon,p.percent);
    lv_label_set_text(battery_header,text);
}
static lv_image_dsc_t view_pictures[6];
static uint8_t *view_pixels[6];
static unsigned picture_slot;
static uint32_t view_foreground(void) { return device_display_mode==PL_VIEW_YELLOW_BLACK?0xffff00:device_display_mode==PL_VIEW_WHITE_BLACK?0xffffff:0x000000; }
static uint32_t view_background(void) { return device_display_mode==PL_VIEW_WHITE_BLACK || device_display_mode==PL_VIEW_YELLOW_BLACK?0x000000:0xffffff; }
static const char *view_names[]={"View: Original","View: High contrast","View: White on black","View: Yellow on black"};
static unsigned page; static const char *category="home";
static int view; /* 0 communication, 2 settings */
static int last_id=-1;
static pl_touch touch;
static pl_button settings_key;
static bool navigation_pending;
static uint32_t last_activity;
static bool sleeping,wake_pending,wake_touch;
static char banner[96]; static uint32_t banner_until;
typedef struct { unsigned page; const char *cat; int view; } location;
static location history[32]; static unsigned history_size;
static void render(void);
static uint32_t now(void) { return (uint32_t)(esp_timer_get_time()/1000); }
static void push(void) {
    if(history_size==32) { memmove(history,history+1,31*sizeof(*history)); history_size=31; }
    history[history_size++]=(location){page,category,view};
}
static void flash(const char *s) { snprintf(banner,sizeof(banner),"%s",s); banner_until=now()+5000; }
enum { BACK=1000, MORE, MENU, REPEAT, STOP, VOL_DOWN, VOL_UP, BRIGHT, DELAY, DIM, SAVE, CONTRAST, SOUND };
static void activate(int action) {
    if(action<PL_MAX_PHRASES) {
        const pl_phrase *p=&catalog.items[action];
        if(!p->silent && audio_submit(p)) last_id=action;
        if(p->target[0]) { push(); category=p->target; page=0; view=0; render(); }
        return;
    }
    switch(action) {
    case BACK:
        if(history_size) { location l=history[--history_size]; page=l.page; category=l.cat; view=l.view; }
        else {page=0; category="home"; view=0;} break;
    case MORE: if(page+1>=pl_layout_page_count(&catalog,category,device_tile_count)) return; push(); page++; break;
    case MENU: view=(view==2)?0:2; break;
    case REPEAT: if(last_id>=0) audio_submit(&catalog.items[last_id]); else flash("Choose a phrase first"); return;
    case STOP: audio_stop(); return;
    case SOUND:
        audio_stop();
        flash(settings_set_sound(!atomic_load(&device_even_sound))?"Sound saved":"Sound save failed");break;
    case VOL_DOWN: settings.volume=settings.volume>=5?settings.volume-5:0; audio_set_volume(settings.volume); break;
    case VOL_UP: settings.volume=(settings.volume+5>PL_MAX_VOLUME)?PL_MAX_VOLUME:settings.volume+5; audio_set_volume(settings.volume); break;
    case BRIGHT: settings.brightness=settings.brightness>=100?20:settings.brightness+20; board_brightness(settings.brightness); break;
    case DELAY: settings.activation_ms=settings.activation_ms>=600?0:settings.activation_ms+150; break;
    case DIM: settings.dim_seconds=settings.dim_seconds?0:20; break;
    case CONTRAST:
        device_display_mode=(device_display_mode+1)%PL_VIEW_COUNT;
        device_high_contrast=device_display_mode!=PL_VIEW_ORIGINAL;
        flash(settings_save()?"View saved":"Save failed; change is temporary");
        break;
    case SAVE: flash(settings_save()?"Settings saved":"Settings save failed"); break;
    default: break;
    }
    render();
}
static void event(lv_event_t *e) {
    lv_event_code_t code=lv_event_get_code(e); lv_indev_t *input=lv_indev_active();
    if(!input) return;
    lv_point_t p; lv_indev_get_point(input,&p); uint32_t t=now();
    if(sleeping || wake_pending) {
        if(code==LV_EVENT_PRESSED) {
            wake_pending=true;
            touch.active=false; touch.cancelled=true;
            lv_indev_wait_release(input);
        }
        return;
    }
    if(code==LV_EVENT_PRESSED) {
        wake_touch=false; last_activity=t;
        pl_touch_down(&touch,p.x,p.y,t);
        /* Two-pixel edge guard avoids ambiguous touches between adjacent tiles. */
        lv_area_t bounds; lv_obj_get_coords(lv_event_get_target(e),&bounds);
        if(p.x<bounds.x1+2 || p.x>bounds.x2-2 || p.y<bounds.y1+2 || p.y>bounds.y2-2) touch.cancelled=true;
        ESP_LOGD("touch","down %ld,%ld",(long)p.x,(long)p.y);
    } else if(code==LV_EVENT_PRESSING) { pl_touch_move(&touch,p.x,p.y); last_activity=t; }
    else if(code==LV_EVENT_PRESS_LOST) { touch.cancelled=true; touch.active=false; }
    else if(code==LV_EVENT_RELEASED) {
        pl_touch_move(&touch,p.x,p.y); last_activity=t;
        int action=(int)(intptr_t)lv_event_get_user_data(e);
        unsigned delay=action<PL_MAX_PHRASES?settings.activation_ms:0;
        if(pl_touch_up(&touch,t,delay) && !wake_touch && action>=0) activate(action);
        wake_touch=false;
    }
}
static int sx(int value) { return value*PL_SCREEN_WIDTH/240; }
static int sy(int value) { return value*PL_SCREEN_HEIGHT/284; }
static lv_obj_t *button(int x,int y,int w,int h,const char *text,int action,uint32_t color) {
    lv_obj_t *b=lv_button_create(root); lv_obj_set_pos(b,sx(x),sy(y)); lv_obj_set_size(b,sx(w),sy(h));
    lv_obj_remove_flag(b,LV_OBJ_FLAG_SCROLLABLE); lv_obj_set_style_bg_color(b,lv_color_hex(device_high_contrast?view_background():color),0);
    lv_obj_set_style_text_color(b,lv_color_hex(device_high_contrast?view_foreground():0x172333),0); lv_obj_set_style_radius(b,10,0);
    if(device_high_contrast) {
        lv_obj_set_style_border_color(b,lv_color_hex(view_foreground()),0); lv_obj_set_style_border_width(b,3,0);
        lv_obj_set_style_bg_color(b,lv_color_hex(view_background()),LV_STATE_PRESSED);
        lv_obj_set_style_text_color(b,lv_color_hex(view_foreground()),LV_STATE_PRESSED);
        lv_obj_set_style_border_color(b,lv_color_hex(0xffb000),LV_STATE_PRESSED);
    }
    lv_obj_set_style_pad_all(b,2,0); lv_obj_set_style_shadow_width(b,0,0);
    lv_obj_add_event_cb(b,event,LV_EVENT_ALL,(void *)(intptr_t)action);
    lv_obj_t *l=lv_label_create(b); lv_label_set_text(l,text); lv_obj_set_width(l,sx(w)-4);
    lv_obj_set_style_text_align(l,LV_TEXT_ALIGN_CENTER,0);
    if(PL_SCREEN_WIDTH>240) lv_obj_set_style_text_font(l,&lv_font_montserrat_20,0);
    lv_obj_center(l); return b;
}
static void phrase_picture(lv_obj_t *b,const pl_phrase *p) {
    lv_obj_clean(b);
    lv_obj_update_layout(b);
    const int content_width=lv_obj_get_content_width(b);
    const int content_height=lv_obj_get_content_height(b);
    const int label_height=sy(32);
    const int inset=sx(6), top=sy(6), gap=sy(4), bottom=sy(6);
    const int picture_height=content_height-top-gap-label_height-bottom;
    const lv_image_dsc_t *picture=profile_active_id()[0]?profile_picture(p->icon):pl_picture(p->icon);
    if(picture) {
        if(device_display_mode!=PL_VIEW_ORIGINAL && picture_slot<6 && picture->header.cf==LV_COLOR_FORMAT_ARGB8888 && picture->data_size<=16384) {
            unsigned slot=picture_slot++;
            if(!view_pixels[slot]) view_pixels[slot]=heap_caps_malloc(16384,MALLOC_CAP_SPIRAM|MALLOC_CAP_8BIT);
            if(view_pixels[slot]) {
                memcpy(view_pixels[slot],picture->data,picture->data_size);
                pl_display_pixels(view_pixels[slot],picture->data_size,device_display_mode);
                view_pictures[slot]=*picture; view_pictures[slot].data=view_pixels[slot];
                picture=&view_pictures[slot];
            } else flash("Picture view unavailable");
        }
        lv_obj_t *im=lv_image_create(b); lv_image_set_src(im,picture);
        /* LVGL transforms pixels without enlarging the object's layout box.
         * Anchor the transform at its origin and center the rendered bounds,
         * otherwise a scaled image grows upward into the tile's clipping edge. */
        int available_width=content_width-2*inset;
        if(picture->header.w && picture->header.h && available_width>0 && picture_height>0) {
            unsigned scale_x=available_width*256/picture->header.w;
            unsigned scale_y=picture_height*256/picture->header.h;
            unsigned scale=scale_x<scale_y?scale_x:scale_y;
            unsigned preferred=sx(device_tile_count==1?640:device_tile_count==6?176:352);
            if(scale>preferred) scale=preferred;
            lv_image_set_pivot(im,0,0);
            lv_image_set_scale(im,scale);
            int width=picture->header.w*scale/256;
            int height=picture->header.h*scale/256;
            lv_obj_set_pos(im,(content_width-width)/2,top+(picture_height-height)/2);
        }
    }
    lv_obj_t *label=lv_label_create(b); lv_label_set_text(label,p->label);
    lv_obj_set_width(label,content_width-2*inset);
    lv_label_set_long_mode(label,LV_LABEL_LONG_DOT); lv_obj_set_height(label,label_height); lv_obj_set_style_text_align(label,LV_TEXT_ALIGN_CENTER,0);
    lv_obj_set_style_text_font(label,PL_SCREEN_WIDTH>240?&lv_font_montserrat_20:&lv_font_montserrat_14,0);
    lv_obj_align(label,LV_ALIGN_BOTTOM_MID,0,-bottom);
}
static const char *screen_title(void) {
    if(!strcmp(category,"home")) return "PlayLink";
    for(unsigned i=0;i<catalog.count;i++) if(!strcmp(catalog.items[i].target,category)) return catalog.items[i].label;
    return category;
}
static void render(void) {
    lv_obj_clean(root);
    battery_header=NULL; battery_label=NULL;
    for(unsigned i=0;i<6;i++) if(view_pixels[i]) lv_image_cache_drop(&view_pictures[i]);
    picture_slot=0;
    lv_obj_set_style_bg_color(root,lv_color_hex(device_high_contrast?0x000000:0x102e34),0);
    status_label=lv_label_create(root); lv_obj_set_pos(status_label,sx(6),sy(2)); lv_obj_set_width(status_label,sx(154));
    if(PL_SCREEN_WIDTH>240) { lv_obj_set_pos(status_label,64,16);lv_obj_set_width(status_label,PL_SCREEN_WIDTH-218); }
    lv_obj_set_style_text_color(status_label,lv_color_white(),0);
    lv_obj_set_style_text_font(status_label,PL_SCREEN_WIDTH>240?&lv_font_montserrat_16:&lv_font_montserrat_12,0);
    lv_label_set_long_mode(status_label,LV_LABEL_LONG_DOT);
    battery_header=lv_label_create(root);
    lv_obj_set_pos(battery_header,PL_SCREEN_WIDTH>240?PL_SCREEN_WIDTH-148:sx(164),PL_SCREEN_WIDTH>240?16:sy(2));
    lv_obj_set_width(battery_header,PL_SCREEN_WIDTH>240?84:sx(70));
    lv_obj_set_style_text_align(battery_header,LV_TEXT_ALIGN_RIGHT,0);
    lv_obj_set_style_text_color(battery_header,lv_color_white(),0);
    lv_obj_set_style_text_font(battery_header,PL_SCREEN_WIDTH>240?&lv_font_montserrat_16:&lv_font_montserrat_12,0);
    refresh_battery_header();
    if(view==0) {
        for(unsigned i=0;i<device_tile_count;i++) {
            const pl_phrase *p=pl_layout_slot(&catalog,category,page,i,device_tile_count); if(!p) continue;
            unsigned cols=device_tile_count==1?1:2, rows=device_tile_count/cols;
            /* AMOLED's rounded visible corners need a larger safe margin. */
            bool rounded=PL_SCREEN_WIDTH>240;
            unsigned cell=(rounded?240:260)/rows;
            int left=rounded?12:4, top=rounded?30:24;
            int step=rounded?110:118, width=cols==1?(rounded?216:232):(rounded?106:114);
            lv_obj_t *b=button(left+(i%cols)*step,top+(i/cols)*cell,width,cell-4,"",(int)(p-catalog.items),p->color);
            phrase_picture(b,p);
        }
    } else {
        char text[40]; snprintf(text,sizeof(text),"Volume %u -",settings.volume); button(12,30,106,30,text,VOL_DOWN,0xc8e6ff);
        button(122,30,106,30,"Volume +",VOL_UP,0xc8e6ff);
        snprintf(text,sizeof(text),"Brightness %u%%",settings.brightness); button(12,64,216,26,text,BRIGHT,0xffe4a3);
        snprintf(text,sizeof(text),"Touch delay %u ms",settings.activation_ms); button(12,94,216,26,text,DELAY,0xdde3eb);
        button(12,124,216,26,view_names[device_display_mode],CONTRAST,0xffffff);
        button(12,154,216,26,atomic_load(&device_even_sound)?"Sound: Even":"Sound: Original",SOUND,0xc8e6ff);
        button(12,184,216,26,settings.dim_seconds?"Sleep: after 20 sec":"Sleep: off",DIM,0xdde3eb);
        battery_label=lv_label_create(root); lv_obj_set_pos(battery_label,sx(16),sy(214)); lv_obj_set_style_text_font(battery_label,&lv_font_montserrat_12,0); lv_obj_set_style_text_color(battery_label,lv_color_white(),0); lv_label_set_text(battery_label,"Battery: checking");
        button(16,232,66,32,"Save",SAVE,0xcdeecd);
        button(87,232,66,32,"Repeat",REPEAT,0xc8e6ff);
        button(158,232,66,32,"Stop",STOP,0xffc6bb);
    }
}
static void navigate_after_gesture(void *argument) {
    navigation_pending=false;
    if(view==0 && !sleeping && !wake_pending && !wake_touch) activate((int)(intptr_t)argument);
}
static void gesture(lv_event_t *e) {
    (void)e;
    lv_indev_t *input=bsp_display_get_input_dev();
    lv_dir_t direction=lv_indev_get_gesture_dir(input);
    if(direction!=LV_DIR_LEFT && direction!=LV_DIR_RIGHT) return;
    touch.cancelled=true; touch.active=false;
    lv_indev_wait_release(input); /* Never let the swipe speak the tile underneath. */
    last_activity=now();
    if(view!=0 || wake_touch || sleeping || wake_pending || navigation_pending) return;
    navigation_pending=true;
    if(lv_async_call(navigate_after_gesture,(void *)(intptr_t)(direction==LV_DIR_LEFT?MORE:BACK))!=LV_RESULT_OK) navigation_pending=false;
}
static void wake_home(void) {
    page=0; category="home"; view=0; history_size=0;
    banner_until=0; last_id=-1;
    touch=(pl_touch){0}; wake_touch=true;
    sleeping=false; wake_pending=false; last_activity=now();
    render();
    board_standby(false);
    ESP_LOGI("ui","Wake to Home; wake contact ignored");
}
static void physical_key_tick(lv_timer_t *timer) {
    (void)timer;
    uint32_t t=now();
    if(!pl_button_poll(&settings_key,board_settings_pressed(),t)) return;
    touch.active=false; touch.cancelled=true;
    lv_indev_wait_release(bsp_display_get_input_dev());
    if(sleeping || wake_pending) wake_home();
    wake_touch=false; last_activity=t;
    activate(MENU); /* Settings is an overlay: preserve page and Back history. */
    ESP_LOGI("ui","Physical settings key: %s",view==2?"open":"return");
}
static void tick(lv_timer_t *timer) {
    (void)timer;
    if(wake_pending) wake_home(); /* Rebuild only after the input event has returned. */
    if(sleeping) return;
    uint32_t t=now(); char text[96]; audio_status(text,sizeof(text));
    if((int32_t)(banner_until-t)>0) lv_label_set_text(status_label,banner);
    else if(view==2) lv_label_set_text(status_label,"Settings - BOOT to return");
    else if(!strcmp(text,"Ready") && view==0) { snprintf(text,sizeof(text),"%s %u/%u",screen_title(),page+1,pl_layout_page_count(&catalog,category,device_tile_count)); lv_label_set_text(status_label,text); }
    else lv_label_set_text(status_label,text);
    bool busy=audio_busy() || navigation_pending || touch.active ||
        lv_indev_get_state(bsp_display_get_input_dev())==LV_INDEV_STATE_PRESSED || board_settings_pressed();
    if(busy) last_activity=t;
    if(pl_idle_due(t,last_activity,settings.dim_seconds,busy)) {
        board_standby(true); sleeping=true;
        /* A full-screen touch target also wakes on headers and gaps between tiles. */
        lv_obj_t *cover=lv_obj_create(root);
        lv_obj_remove_style_all(cover); lv_obj_set_pos(cover,0,0); lv_obj_set_size(cover,PL_SCREEN_WIDTH,PL_SCREEN_HEIGHT);
        lv_obj_remove_flag(cover,LV_OBJ_FLAG_SCROLLABLE);
        lv_obj_add_flag(cover,LV_OBJ_FLAG_CLICKABLE);
        lv_obj_add_event_cb(cover,event,LV_EVENT_ALL,(void *)(intptr_t)-1);
        ESP_LOGI("ui","Idle sleep after 20 seconds");
    }
}
static void power_task(void *arg) {
    (void)arg;
    while(true) {
        pl_power p=board_power();
        bsp_display_lock(0);
        latest_power=p;
        if(!sleeping) refresh_battery_header();
        if(view==2 && !sleeping) {
            char text[48];
            if(!p.valid) snprintf(text,sizeof(text),"Battery: unavailable");
            else if(!p.battery) snprintf(text,sizeof(text),"USB / no battery");
            else if(p.percent<0) snprintf(text,sizeof(text),"Battery: unknown");
            else snprintf(text,sizeof(text),"Battery %d%%%s",p.percent,p.charging?" charging":"");
            lv_label_set_text(battery_label,text);
        }
        if(p.valid && p.battery && p.percent>=0 && p.percent<=15 && !p.charging) flash("Low battery - connect USB");
        bsp_display_unlock(); vTaskDelay(pdMS_TO_TICKS(10000));
    }
}
void ui_start(const char *notice) {
    root=lv_screen_active(); lv_obj_remove_flag(root,LV_OBJ_FLAG_SCROLLABLE);
    lv_obj_add_flag(root,LV_OBJ_FLAG_CLICKABLE);
    lv_obj_add_event_cb(root,event,LV_EVENT_ALL,(void *)(intptr_t)-1);
    lv_indev_add_event_cb(bsp_display_get_input_dev(),gesture,LV_EVENT_GESTURE,NULL);
    last_activity=now(); if(notice[0]) flash(notice); render(); lv_timer_create(tick,100,NULL);
    lv_timer_create(physical_key_tick,20,NULL);
    xTaskCreate(power_task,"battery",3072,NULL,1,NULL);
}

bool ui_apply_layout(unsigned count) {
    if(!pl_layout_valid(count) || !bsp_display_lock(2000)) return false;
    bool ok=settings_set_layout(count);
    if(ok) {
        lv_async_call_cancel(navigate_after_gesture,(void *)(intptr_t)MORE);
        lv_async_call_cancel(navigate_after_gesture,(void *)(intptr_t)BACK);
        navigation_pending=false;
        lv_indev_wait_release(bsp_display_get_input_dev());
        wake_home();
    }
    bsp_display_unlock();return ok;
}

bool ui_profile_lock(void) {
    if(!bsp_display_lock(2000))return false;
    audio_stop();vTaskDelay(pdMS_TO_TICKS(50));
    for(unsigned i=0;i<100 && audio_busy();i++)vTaskDelay(pdMS_TO_TICKS(10));
    if(audio_busy()) {bsp_display_unlock();return false;}
    return true;
}
void ui_profile_refresh(void) {
    lv_async_call_cancel(navigate_after_gesture,(void *)(intptr_t)MORE);
    lv_async_call_cancel(navigate_after_gesture,(void *)(intptr_t)BACK);
    navigation_pending=false;lv_indev_wait_release(bsp_display_get_input_dev());wake_home();
}
void ui_profile_unlock(void) {bsp_display_unlock();}
