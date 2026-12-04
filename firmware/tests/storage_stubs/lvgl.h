#pragma once
#include <stdint.h>
typedef struct {struct {unsigned magic,cf,w,h,stride;} header;unsigned data_size;const uint8_t *data;} lv_image_dsc_t;
#define LV_IMAGE_HEADER_MAGIC 0x19
#define LV_COLOR_FORMAT_ARGB8888 1
void lv_image_cache_drop(const void *);

#ifdef _WIN32
#include <stdio.h>
FILE *fmemopen(void *,size_t,const char *);
#endif
