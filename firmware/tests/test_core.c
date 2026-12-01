#include "playlink.h"
#ifdef NDEBUG
#undef NDEBUG
#endif
#include <assert.h>
#include <stdlib.h>
#include <string.h>
static void le16(FILE *f,unsigned v) { fputc(v&255,f); fputc((v>>8)&255,f); }
static void le32(FILE *f,unsigned v) { le16(f,v); le16(f,v>>16); }
static FILE *wav(unsigned rate,unsigned channels,bool odd_junk,bool truncated,bool data_first) {
    FILE *f=tmpfile(); assert(f);
    fwrite("RIFF",1,4,f); le32(f,0); fwrite("WAVE",1,4,f);
    if(odd_junk) { fwrite("JUNK",1,4,f); le32(f,3); fwrite("abc\0",1,4,f); }
    if(data_first) { fwrite("data",1,4,f); le32(f,4); le32(f,0); }
    fwrite("fmt ",1,4,f); le32(f,18); le16(f,1); le16(f,channels); le32(f,rate); le32(f,rate*channels*2); le16(f,channels*2); le16(f,16); le16(f,0);
    if(!data_first) { fwrite("data",1,4,f); le32(f,truncated?100:4); le32(f,0); }
    long n=ftell(f); fseek(f,4,SEEK_SET); le32(f,n-8); rewind(f); return f;
}
static void wav_tests(void) {
    pl_wav w; const char *err;
    for(int junk=0;junk<2;junk++) for(int first=0;first<2;first++) {
        FILE *f=wav(16000,1,junk,false,first); assert(pl_wav_read(f,&w,&err)); assert(!err && w.data_bytes==4 && w.sample_rate==16000); assert(ftell(f)==(long)w.data_offset); fclose(f);
    }
    FILE *f=wav(44100,1,false,false,false); assert(!pl_wav_read(f,&w,&err)); fclose(f);
    f=wav(16000,2,false,false,false); assert(!pl_wav_read(f,&w,&err)); fclose(f);
    f=wav(16000,1,false,true,false); assert(!pl_wav_read(f,&w,&err)); fclose(f);
    f=tmpfile(); fwrite("RIFF\xff\xff\xff\xffWAVE",1,12,f); assert(!pl_wav_read(f,&w,&err)); fclose(f);
    f=tmpfile(); fwrite("not a wav",1,9,f); assert(!pl_wav_read(f,&w,&err)); fclose(f);
    int16_t pcm[400]; for(int i=0;i<400;i++) pcm[i]=16000;
    pl_pcm_ramp(pcm,400,0,400); assert(pcm[0]==0 && pcm[399]==0 && pcm[160]==16000 && pcm[80]==8000);
    int16_t short_pcm[]={-32000,-32000}; pl_pcm_ramp(short_pcm,2,0,2); assert(short_pcm[0]==0 && short_pcm[1]==0);
}
static void touch_tests(void) {
    pl_touch t={0};
    pl_touch_down(&t,10,10,0); assert(pl_touch_up(&t,20,0)); assert(!pl_touch_up(&t,1000,0));
    pl_touch_down(&t,10,10,30); assert(!pl_touch_up(&t,50,0));
    pl_touch_down(&t,10,10,500); pl_touch_move(&t,20,20); assert(pl_touch_up(&t,800,150));
    pl_touch_down(&t,10,10,1200); pl_touch_move(&t,23,10); pl_touch_move(&t,10,10); assert(!pl_touch_up(&t,1500,0));
    pl_touch_down(&t,10,10,2000); assert(!pl_touch_up(&t,2100,150));
    pl_touch_down(&t,10,10,2500); assert(pl_touch_up(&t,10000,150)); assert(!pl_touch_up(&t,20000,150));
    pl_touch z={0}; pl_touch_down(&z,0,0,UINT32_MAX-10); assert(pl_touch_up(&z,20,20));
    pl_touch swipe={0}; pl_touch_down(&swipe,100,100,0); pl_touch_move(&swipe,40,105);
    swipe.cancelled=true; swipe.active=false; assert(!pl_touch_up(&swipe,500,0));
}
static void button_tests(void) {
    pl_button b={0};
    assert(!pl_button_poll(&b,false,0));
    assert(!pl_button_poll(&b,true,10));
    assert(!pl_button_poll(&b,false,20)); /* contact bounce */
    assert(!pl_button_poll(&b,true,30));
    assert(!pl_button_poll(&b,true,69));
    assert(pl_button_poll(&b,true,70));
    assert(!pl_button_poll(&b,true,2000)); /* hold cannot toggle back */
    assert(!pl_button_poll(&b,false,2010));
    assert(!pl_button_poll(&b,false,2050));
    assert(!pl_button_poll(&b,true,2060));
    assert(pl_button_poll(&b,true,2100)); /* second click toggles back */
    pl_button held_at_boot={0};
    assert(!pl_button_poll(&held_at_boot,true,0));
    assert(!pl_button_poll(&held_at_boot,true,100));
    assert(!pl_button_poll(&held_at_boot,false,200));
    assert(!pl_button_poll(&held_at_boot,false,240));
    assert(!pl_button_poll(&held_at_boot,true,300));
    assert(pl_button_poll(&held_at_boot,true,340));
}
static void config_tests(void) {
    pl_catalog c; pl_catalog_default(&c); assert(c.count==93); assert(pl_page_count(&c,"home")==1);
    assert(!strcmp(pl_slot(&c,"home",0,0)->target,"people")); assert(!strcmp(pl_slot(&c,"needs",0,3)->file,"phrase_31.wav"));
    assert(pl_page_count(&c,"family")==2); assert(!pl_slot(&c,"family",9,0));
    assert(!strcmp(pl_slot(&c,"family",1,1)->icon,"person_6"));
    assert(pl_slot(&c,"people",0,0)->silent);
    assert(!pl_slot(&c,"family",0,0)->silent);
    assert(!strcmp(pl_slot(&c,"person_5",0,0)->file,"phrase_27.wav"));
    char err[80];
    const char *bad[]={"{}","[]","null","{\"version\":2,\"phrases\":[]}","{\"version\":2,\"phrases\":[]}","invalid"};
    for(unsigned i=0;i<sizeof(bad)/sizeof(*bad);i++) { assert(!pl_catalog_parse(bad[i],&c,err,sizeof(err))); assert(c.count==93); }
    const char *base="{\"version\":2,\"phrases\":[{\"id\":\"x\",\"label\":\"X\",\"file\":\"%s\",\"category\":\"home\",\"color\":\"#123456\",\"page\":0,\"position\":%s,\"enabled\":true}]}";
    char json[1024]; snprintf(json,sizeof(json),base,"hello.wav","0"); assert(pl_catalog_parse(json,&c,err,sizeof(err))); assert(c.count==1);
    const char *files[]={"../hello.wav","C:hello.wav","folder/hello.wav","hello.mp3","hello..wav"};
    for(unsigned i=0;i<sizeof(files)/sizeof(*files);i++) { snprintf(json,sizeof(json),base,files[i],"0"); assert(!pl_catalog_parse(json,&c,err,sizeof(err))); assert(c.count==1); }
    snprintf(json,sizeof(json),base,"hello.wav","9"); assert(!pl_catalog_parse(json,&c,err,sizeof(err)));
    snprintf(json,sizeof(json),base,"hello.wav","0.5"); assert(!pl_catalog_parse(json,&c,err,sizeof(err)));
    snprintf(json,sizeof(json),base,"hello.wav","0"); strcat(json," trailing"); assert(!pl_catalog_parse(json,&c,err,sizeof(err)));
    /* Deterministic malformed-input stress; parser must preserve the old catalog. */
    for(int i=0;i<1000;i++) { char fuzz[96]; for(int j=0;j<95;j++) fuzz[j]=(char)(33+rand()%94); fuzz[95]=0; assert(!pl_catalog_parse(fuzz,&c,err,sizeof(err))); assert(c.count==1); }
}
static void idle_tests(void) {
    assert(!pl_idle_due(19999,0,20,false));
    assert(pl_idle_due(20000,0,20,false));
    assert(!pl_idle_due(40000,0,20,true)); /* speech or held touch */
    assert(!pl_idle_due(40000,0,0,false)); /* disabled */
    assert(!pl_idle_due(39999,20000,20,false)); /* new activity restarts timeout */
    assert(pl_idle_due(40000,20000,20,false));
    assert(!pl_idle_due(9998,UINT32_MAX-10000,20,false));
    assert(pl_idle_due(9999,UINT32_MAX-10000,20,false)); /* timer wrap */
}
int main(int argc,char **argv) {
    if(argc>1) {
        for(int i=1;i<argc;i++) { FILE *f=fopen(argv[i],"rb"); assert(f); pl_wav w; const char *error; assert(pl_wav_read(f,&w,&error)); assert(w.data_bytes>0); fclose(f); }
        printf("PASS: %d generated demo WAV files parsed by firmware core\n",argc-1); return 0;
    }
    idle_tests(); wav_tests(); touch_tests(); button_tests(); config_tests(); puts("PASS: idle timeout/busy/wrap, WAV parsing/ramping, touch/swipe suppression, physical-button debounce, configuration/navigation and 1000 malformed inputs"); return 0;
}

