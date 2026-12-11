#include "app.h"
#include "bsp/esp-bsp.h"
#include "bsp/display.h"
#include "driver/i2c_master.h"
#include "esp_log.h"
#include "esp_pm.h"
static esp_pm_lock_handle_t awake_lock;
static bool standby;
static i2c_master_dev_handle_t pmic;
static esp_err_t reg_read(uint8_t reg,uint8_t *v) { return i2c_master_transmit_receive(pmic,&reg,1,v,1,100); }
#ifndef PL_AMOLED
static esp_err_t reg_update(uint8_t reg,uint8_t mask,uint8_t value) {
    uint8_t old; esp_err_t e=reg_read(reg,&old); if(e) return e;
    uint8_t data[]={reg,(old & (uint8_t)~mask) | (value & mask)};
    return i2c_master_transmit(pmic,data,sizeof(data),100);
}
#endif
esp_err_t board_start(void) {
    const esp_pm_config_t power={.max_freq_mhz=240,.min_freq_mhz=80,.light_sleep_enable=false};
    ESP_ERROR_CHECK(esp_pm_configure(&power));
    ESP_ERROR_CHECK(esp_pm_lock_create(ESP_PM_CPU_FREQ_MAX,0,"playlink_awake",&awake_lock));
    ESP_ERROR_CHECK(esp_pm_lock_acquire(awake_lock));
    /* Official 04_Immersive_block BOOT/calibration input: active-low GPIO0. */
    const gpio_config_t key={.pin_bit_mask=1ULL<<GPIO_NUM_0,.mode=GPIO_MODE_INPUT,
        .pull_up_en=GPIO_PULLUP_ENABLE,.pull_down_en=GPIO_PULLDOWN_DISABLE,.intr_type=GPIO_INTR_DISABLE};
    esp_err_t key_result=gpio_config(&key);
    if(key_result!=ESP_OK) return key_result;
    esp_err_t e=bsp_i2c_init(); if (e) return e;
    /* Address, ID and read-only status fields from Waveshare 01_AXP2101. */
    i2c_device_config_t cfg={.dev_addr_length=I2C_ADDR_BIT_LEN_7,.device_address=0x34,.scl_speed_hz=100000};
    e=i2c_master_bus_add_device(bsp_i2c_get_handle(),&cfg,&pmic);
    uint8_t id=0;
    if (e || reg_read(0x03,&id)!=ESP_OK || id!=0x4a) {
        ESP_LOGW("board","AXP2101 not identified; telemetry disabled"); pmic=NULL;
    }
    #ifndef PL_AMOLED
    if(pmic) {
        /* Schematic A3V3 = ALDO1. Official example sets 3.3 V: (3300-500)/100.
           Only this audio rail is enabled; retain other outputs and all charger limits. */
        e=reg_update(0x92,0x1f,28);
        if(!e) e=reg_update(0x90,0x01,0x01);
        if(e) ESP_LOGE("board","Audio power rail initialization: %s",esp_err_to_name(e));
    }
    #endif
    /* Official display path; no charger-register writes. */
    if (!bsp_display_start()) return ESP_FAIL;
    board_brightness(settings.brightness);
    ESP_LOGI("board","PlayLink display/touch initialized, portrait %dx%d; verify physically",PL_SCREEN_WIDTH,PL_SCREEN_HEIGHT);
    return ESP_OK;
}
bool board_settings_pressed(void) { return gpio_get_level(GPIO_NUM_0)==0; }
bool board_sd(void) {
    esp_err_t e=bsp_sdcard_mount();
    ESP_LOGI("board","SD mount: %s (never auto-format)",esp_err_to_name(e));
    return e==ESP_OK;
}
void board_brightness(unsigned v) { bsp_display_brightness_set(v); }
void board_standby(bool enabled) {
    if(enabled==standby) return;
    if(enabled) {
        board_brightness(0);
        ESP_ERROR_CHECK(esp_pm_lock_release(awake_lock));
    } else {
        ESP_ERROR_CHECK(esp_pm_lock_acquire(awake_lock));
        board_brightness(settings.brightness);
    }
    standby=enabled;
    ESP_LOGI("board","Standby %s (touch remains enabled)",enabled?"on":"off");
}
pl_power board_power(void) {
    pl_power p={0}; uint8_t s1,s2,percent;
    if (!pmic || reg_read(0,&s1) || reg_read(1,&s2)) return p;
    p.valid=true; p.battery=(s1&(1<<3))!=0; p.charging=(s2>>5)==1; p.percent=-1;
    if (p.battery && reg_read(0xa4,&percent)==ESP_OK && percent<=100) p.percent=percent;
    return p;
}
