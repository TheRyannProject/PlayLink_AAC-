#include "speech.h"
#ifdef NDEBUG
#undef NDEBUG
#endif
#include <assert.h>
#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

static int16_t samples[32000],quiet[32000];
static float work[64000];
static pl_speech_stats stats;
static double rms(const int16_t *s,unsigned n){double e=0;for(unsigned i=0;i<n;i++)e+=(double)s[i]*s[i];return sqrt(e/n);}
static void tone(int16_t *s,unsigned n,float amplitude,float hz){for(unsigned i=0;i<n;i++)s[i]=(int16_t)(amplitude*sinf(6.283185307f*hz*i/16000));}
int main(void) {
    samples[0]=123;assert(!pl_speech_process(samples,1,work,1,&stats));assert(samples[0]==123);
    assert(!pl_speech_process(samples,0,work,64000,&stats));
    assert(!pl_speech_process(samples,PL_SPEECH_MAX_SAMPLES+1,work,64000,&stats));
    memset(samples,0,sizeof(samples));assert(pl_speech_process(samples,32000,work,64000,&stats));
    assert(stats.gain==1 && stats.output_peak==0);
    for(unsigned i=0;i<32000;i++)samples[i]=12000;
    assert(pl_speech_process(samples,32000,work,64000,&stats));assert(stats.output_peak==0);
    tone(samples,32000,20,1000);assert(pl_speech_process(samples,32000,work,64000,&stats));assert(stats.gain==1);
    tone(samples,32000,3000,1000);tone(quiet,32000,10000,1000);
    assert(pl_speech_process(samples,32000,work,64000,&stats));
    assert(pl_speech_process(quiet,32000,work,64000,&stats));
    assert(fabs(20*log10(rms(samples,32000)/rms(quiet,32000)))<0.1);
    assert(fabs(rms(samples,32000)-PL_SPEECH_TARGET_RMS)<5);
    tone(samples,32000,200,1000);assert(pl_speech_process(samples,32000,work,64000,&stats));assert(stats.gain==4);
    /* A loud transient on quiet speech must stay below the ceiling without wrapping. */
    tone(samples,32000,2000,1000);samples[10000]=32767;samples[20000]=-32768;
    assert(pl_speech_process(samples,32000,work,64000,&stats));
    assert(stats.input_full_scale==2 && stats.limited_samples && stats.minimum_limiter_gain<1);
    for(unsigned i=0;i<32000;i++)assert(abs(samples[i])<=PL_SPEECH_PEAK);
    /* Leading/trailing pauses must not increase the speech normalization gain. */
    memset(samples,0,sizeof(samples));tone(samples+8000,16000,5000,1000);
    assert(pl_speech_process(samples,32000,work,64000,&stats));float padded=stats.gain;
    tone(samples,16000,5000,1000);assert(pl_speech_process(samples,16000,work,64000,&stats));assert(fabsf(padded-stats.gain)<0.02f);
    /* Rail-level pathological input and largest supported file remain bounded. */
    for(unsigned i=0;i<32000;i++)samples[i]=i&1?32767:-32768;
    assert(pl_speech_process(samples,32000,work,64000,&stats));assert(stats.output_peak<=PL_SPEECH_PEAK);
    int16_t *large=calloc(PL_SPEECH_MAX_SAMPLES,sizeof(*large));float *scratch=calloc(2*PL_SPEECH_MAX_SAMPLES,sizeof(*scratch));assert(large && scratch);
    assert(pl_speech_process(large,PL_SPEECH_MAX_SAMPLES,scratch,2*PL_SPEECH_MAX_SAMPLES,&stats));free(large);free(scratch);
    puts("PASS: speech silence/DC, noise floor, level matching, gain cap, transient limiting, pauses, full scale and 15-second bounds");
}
