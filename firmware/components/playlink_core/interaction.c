#include "playlink.h"
#include <stdlib.h>
bool pl_idle_due(uint32_t now,uint32_t last_activity,unsigned seconds,bool busy) {
    return seconds && !busy && (uint32_t)(now-last_activity)>=(uint32_t)seconds*1000;
}
void pl_touch_down(pl_touch *t,int x,int y,uint32_t now) {
    t->active=true; t->cancelled=false; t->x=x; t->y=y; t->down=now;
}
void pl_touch_move(pl_touch *t,int x,int y) {
    if (abs(x-t->x)>12 || abs(y-t->y)>12) t->cancelled=true;
}
bool pl_touch_up(pl_touch *t,uint32_t now,unsigned delay) {
    bool ok=t->active && !t->cancelled && now-t->down>=delay && (!t->has_last || now-t->last>=350);
    t->active=false;
    if (ok) { t->last=now; t->has_last=true; }
    return ok;
}
bool pl_button_poll(pl_button *b,bool pressed,uint32_t now) {
    if(pressed!=b->candidate) { b->candidate=pressed; b->changed=now; }
    if(!pressed && !b->stable) b->armed=true;
    if(b->candidate==b->stable || now-b->changed<40) return false;
    b->stable=b->candidate;
    if(!b->stable) { b->armed=true; return false; }
    bool fire=b->armed; b->armed=false; return fire;
}
