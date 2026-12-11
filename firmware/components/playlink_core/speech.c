#include "speech.h"
#include <math.h>
#include <string.h>

bool pl_speech_process(int16_t *s,size_t n,float *work,size_t capacity,pl_speech_stats *stats) {
    if(!s || !work || !stats || !n || n>PL_SPEECH_MAX_SAMPLES || capacity<2*n)return false;
    pl_speech_stats result={.gain=1,.minimum_limiter_gain=1};
    float *filtered=work,*envelope=work+n;
    /* First-order 100 Hz high-pass: reduce DC/rumble, retain speech fundamentals.
     * Initialize to the first input to avoid a DC step at the start of a file. */
    float previous=s[0],state=0;
    for(size_t i=0;i<n;i++) {
        int value=s[i],magnitude=value<0?-value:value;
        if((unsigned)magnitude>result.input_peak)result.input_peak=(unsigned)magnitude;
        if(value==32767 || value==-32768)result.input_full_scale++;
        state=0.9622279f*(state+value-previous);previous=(float)value;filtered[i]=state;
    }
    float loudest=0;
    for(size_t at=0;at<n;at+=320) {
        size_t count=n-at<320?n-at:320;float energy=0;
        for(size_t i=at;i<at+count;i++)energy+=filtered[i]*filtered[i];
        float rms=sqrtf(energy/count);if(rms>loudest)loudest=rms;
    }
    /* Relative gating keeps long pauses out of the level estimate. Absolute
     * floor prevents boosting near-silence; this is not a speech detector. */
    float gate=fmaxf(64.0f,loudest*0.1f),energy=0;size_t active=0;
    for(size_t at=0;at<n;at+=320) {
        size_t count=n-at<320?n-at:320;float block=0;
        for(size_t i=at;i<at+count;i++)block+=filtered[i]*filtered[i];
        if(block/count>=gate*gate){energy+=block;active+=count;}
    }
    result.active_rms=active?sqrtf(energy/active):0;
    if(active)result.gain=fminf(4.0f,PL_SPEECH_TARGET_RMS/result.active_rms);
    /* Offline look-ahead peak limiter: backward attack (up to 5 ms) and
     * forward release (up to 100 ms). Both passes only reduce the per-sample
     * allowable gain, so no sample can exceed the ceiling. No hard clipping
     * is used to obtain loudness. The final clamp only guards rounding. */
    float next=1;
    for(size_t i=n;i-->0;) {
        float magnitude=fabsf(filtered[i]*result.gain);
        float required=magnitude>PL_SPEECH_PEAK?PL_SPEECH_PEAK/magnitude:1;
        next=fminf(required,next+1.0f/80.0f);envelope[i]=next;
    }
    float gain=1;
    for(size_t i=0;i<n;i++) {
        gain=fminf(envelope[i],gain+1.0f/1600.0f);
        if(gain<result.minimum_limiter_gain)result.minimum_limiter_gain=gain;
        if(gain<0.9999f)result.limited_samples++;
        float value=filtered[i]*result.gain*gain;
        value=fmaxf(-PL_SPEECH_PEAK,fminf(PL_SPEECH_PEAK,value));
        s[i]=(int16_t)lrintf(value);
        unsigned magnitude=s[i]<0?-(int)s[i]:s[i];if(magnitude>result.output_peak)result.output_peak=magnitude;
    }
    *stats=result;return true;
}
