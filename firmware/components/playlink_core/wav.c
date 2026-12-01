#include "playlink.h"
#include <string.h>
#include <limits.h>
static uint16_t u16(const uint8_t *p) { return p[0] | ((uint16_t)p[1]<<8); }
static uint32_t u32(const uint8_t *p) { return u16(p) | ((uint32_t)u16(p+2)<<16); }
bool pl_wav_read(FILE *f, pl_wav *out, const char **error) {
    uint8_t h[16]; bool fmt=false, data=false; pl_wav w={0};
    *error="Invalid or truncated WAV";
    if (fseek(f,0,SEEK_END)) return false;
    long length=ftell(f);
    if (length<12 || fseek(f,0,SEEK_SET) || fread(h,1,12,f)!=12) return false;
    if (memcmp(h,"RIFF",4) || memcmp(h+8,"WAVE",4)) return false;
    uint64_t end=(uint64_t)u32(h+4)+8;
    if (end<12 || end>(uint64_t)length || end>LONG_MAX) return false;
    uint64_t pos=12;
    while (pos<end) {
        if (end-pos<8 || fseek(f,(long)pos,SEEK_SET) || fread(h,1,8,f)!=8) return false;
        uint32_t size=u32(h+4); uint64_t body=pos+8, next=body+size+(size&1);
        if (next>end) return false;
        if (!memcmp(h,"fmt ",4)) {
            if (fmt || size<16 || fread(h,1,16,f)!=16) return false;
            if (u16(h)!=1 || u16(h+2)!=1 || u32(h+4)!=16000 || u32(h+8)!=32000 || u16(h+12)!=2 || u16(h+14)!=16) {
                *error="Use PCM mono 16-bit 16 kHz WAV"; return false;
            }
            fmt=true; w.sample_rate=16000;
        } else if (!memcmp(h,"data",4)) {
            if (data || !size || size%2) return false;
            data=true; w.data_offset=(uint32_t)body; w.data_bytes=size;
        }
        pos=next;
    }
    if (!fmt || !data || fseek(f,(long)w.data_offset,SEEK_SET)) return false;
    *out=w; *error=NULL; return true;
}
void pl_pcm_ramp(int16_t *s, unsigned n, uint32_t offset, uint32_t total) {
    for (unsigned i=0;i<n;i++) {
        uint32_t p=offset+i, gain=160;
        if (p<gain) gain=p;
        if (p>=total) gain=0;
        else if (total-1-p<gain) gain=total-1-p;
        s[i]=(int16_t)((int32_t)s[i]*(int32_t)gain/160);
    }
}
