#pragma once
#include "hardware.h"
#include "playlink.h"
#include "esp_err.h"
#include <stdatomic.h>
#define PL_MAX_VOLUME 100
typedef struct { uint8_t volume, brightness; uint16_t activation_ms; uint16_t dim_seconds; } pl_settings;
typedef struct { bool valid, battery, charging; int percent; } pl_power;
extern pl_settings settings;
extern pl_catalog catalog;
void settings_load(void);
bool settings_save(void);
bool settings_has_display_preference(void);
esp_err_t board_start(void);
bool board_sd(void);
pl_power board_power(void);
void board_brightness(unsigned value);
void board_standby(bool enabled);
bool board_settings_pressed(void);
bool audio_start(void);
bool audio_submit(const pl_phrase *p);
void audio_stop(void);
void audio_set_volume(unsigned volume);
unsigned audio_volume(void);
bool audio_busy(void);
void audio_status(char *text,unsigned capacity);
void ui_start(const char *notice);

extern bool device_high_contrast;

extern pl_display_mode device_display_mode;

extern unsigned device_tile_count;
bool settings_set_layout(unsigned count);
extern atomic_bool device_even_sound;
bool settings_set_sound(bool enabled);
bool ui_apply_layout(unsigned count);
void usb_config_start(void);
