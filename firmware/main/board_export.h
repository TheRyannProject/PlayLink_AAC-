#pragma once
#include <stdbool.h>
#include <stdint.h>
bool board_export_start(void);
void board_export_end(void);
unsigned board_export_size(void);
const char *board_export_hash(void);
unsigned board_export_read(unsigned offset,uint8_t *out,unsigned size);
void board_export_tick(void);
