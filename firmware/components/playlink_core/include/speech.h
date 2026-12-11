#pragma once
#include <stdbool.h>
#include <stddef.h>
#include <stdint.h>

/* 16 kHz mono; a bounded, playback-only transform. Originals are never changed.
 * These digital targets do NOT establish safe acoustic output or speaker power. */
#define PL_SPEECH_MAX_SAMPLES (16000u * 15u)
#define PL_SPEECH_PEAK 23170 /* -3.01 dBFS sample peak, not true-peak/SPL */
#define PL_SPEECH_TARGET_RMS 4125.0f /* about -18 dBFS, active 20 ms windows */
typedef struct {
    float active_rms, gain, minimum_limiter_gain;
    unsigned input_peak, output_peak, input_full_scale, limited_samples;
} pl_speech_stats;
/* scratch must hold 2*count floats and must not alias samples. Invalid arguments
 * leave samples unchanged. Processing is deterministic and allocates nothing. */
bool pl_speech_process(int16_t *samples,size_t count,float *scratch,size_t scratch_count,pl_speech_stats *stats);
