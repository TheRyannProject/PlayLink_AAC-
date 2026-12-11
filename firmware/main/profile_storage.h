#pragma once
#include "app.h"
#include "lvgl.h"
bool profile_storage_start(void);
const char *profile_active_id(void);
const char *profile_active_hash(void);
bool profile_begin(unsigned size,const char *hash);
bool profile_chunk(unsigned offset,const uint8_t *data,unsigned size);
bool profile_commit(void);
void profile_abort(void);
unsigned profile_received(void);
FILE *profile_audio(const char *name);
const lv_image_dsc_t *profile_picture(const char *name);
bool ui_profile_lock(void);
void ui_profile_refresh(void);
void ui_profile_unlock(void);

unsigned profile_copy_active(uint8_t *out,unsigned capacity);
