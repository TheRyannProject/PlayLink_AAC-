#pragma once
#include <stdbool.h>
#include <stdint.h>
#include <stdio.h>
#define PL_MAX_PHRASES 128
#define PL_MAX_PAGES 16
typedef struct {
    char id[32], label[24], file[64], icon[20], category[20], target[20];
    uint32_t color;
    uint8_t page, position;
    bool enabled, silent;
} pl_phrase;
typedef struct { pl_phrase items[PL_MAX_PHRASES]; unsigned count; } pl_catalog;
bool pl_catalog_parse(const char *json, pl_catalog *out, char *error, unsigned capacity);
void pl_catalog_default(pl_catalog *out);
unsigned pl_page_count(const pl_catalog *c, const char *category);
const pl_phrase *pl_slot(const pl_catalog *c, const char *category, unsigned page, unsigned slot);
typedef struct { uint32_t data_offset, data_bytes, sample_rate; } pl_wav;
bool pl_wav_read(FILE *f, pl_wav *out, const char **error);
/* Signed 16-bit mono input/output. Ten millisecond fade at both ends. */
void pl_pcm_ramp(int16_t *samples, unsigned count, uint32_t offset, uint32_t total);
typedef struct { bool active, cancelled, has_last; int x, y; uint32_t down, last; } pl_touch;
void pl_touch_down(pl_touch *t, int x, int y, uint32_t now);
void pl_touch_move(pl_touch *t, int x, int y);
bool pl_touch_up(pl_touch *t, uint32_t now, unsigned delay_ms);
typedef struct { bool candidate, stable, armed; uint32_t changed; } pl_button;
/* One event per debounced press; a held button never repeats. */
bool pl_button_poll(pl_button *button, bool pressed, uint32_t now);
bool pl_idle_due(uint32_t now, uint32_t last_activity, unsigned seconds, bool busy);

/* Strict board-specific display.json; failure preserves the caller value. */
bool pl_display_parse(const char *json, bool *high_contrast);

/* Display-only modes; source pictures remain unchanged. */
typedef enum { PL_VIEW_ORIGINAL, PL_VIEW_HIGH_CONTRAST, PL_VIEW_WHITE_BLACK, PL_VIEW_YELLOW_BLACK, PL_VIEW_COUNT } pl_display_mode;
bool pl_display_pixels(uint8_t *bgra, size_t bytes, pl_display_mode mode);

/* Layout is a view over the unchanged four-slot catalog. */
static inline bool pl_layout_valid(unsigned count) { return count==1 || count==4 || count==6; }
unsigned pl_layout_page_count(const pl_catalog *c,const char *cat,unsigned count);
const pl_phrase *pl_layout_slot(const pl_catalog *c,const char *cat,unsigned page,unsigned slot,unsigned count);
/* Strict, bounded USB command; count 0 means GET. */
bool pl_config_command(const char *line,char nonce[17],unsigned *count);

#define PL_BOARD_CAPACITY 0x3f0000
#define PL_BOARD_FILES 256
typedef struct { char name[32]; const uint8_t *data; uint32_t size; } pl_board_file;
typedef struct { pl_catalog catalog; pl_board_file files[PL_BOARD_FILES]; unsigned count,layout,view,revision; char profile[33]; } pl_board;
bool pl_board_parse(const uint8_t *data,size_t size,pl_board *out);
const pl_board_file *pl_board_find(const pl_board *board,const char *name);
