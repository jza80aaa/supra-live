// SPDX-License-Identifier: MPL-2.0
#pragma once
#include "most_frames.hpp"
#include <stdio.h>
namespace slmost {
// A session-local experiment. Only an observed MFL RotaryPress status pair can
// qualify. Never translate audio/voice/telephone or controller keys into it.
struct WheelInfo {
    unsigned samples=0,invalid=0,duration=0,requests=0,cancelled=0;
    int last=-1;
    bool registered=false,qualified=false,enabled=false,holding=false,parked=false;
    bool write(char* p,size_t n)const{
        int k=snprintf(p,n,"wheel_trial C31 reg=%u rx=%u last=%d invalid=%u hold_ms=%u cancelled=%u on=%u layout_requests=%u\r\nEND\r\n",
            unsigned(registered),samples,last,invalid,duration,cancelled,unsigned(enabled),requests);
        return k>0&&size_t(k)<n;
    }
};
struct WheelHold {
    static bool stationary(bool cds,float c,bool did,float d){
        return (cds||did)&&(!cds||c==0)&&(!did||d==0);
    }
    enum Mode { Off, Monitor, Drive };
    enum Action { None, Toggle, Reset };
    WheelInfo info;
    Mode mode=Off;
    uint64_t until=0,down=0,pending=0,eligibleUntil=0,quietUntil=0;
    bool blocked=false;
    void cancel(bool block=false){
        if(info.holding||pending)++info.cancelled;
        if(block&&info.holding)blocked=true;
        info.holding=false;down=pending=0;
    }
    void disarm(){
        cancel(true);info.enabled=info.qualified=false;
        eligibleUntil=until=0;mode=Off;
    }
    void receive(const Byte* p,size_t len,uint64_t now){
        if(!p||mode==Off||!until||now>until||len<32||p[16]!=0x15||p[17]!=2||p[20]!=12)return;
        unsigned fn=word(p+18),n=number(p+28);
        if(fn!=0xc31){
            if(fn==0xc30||fn==0x511){cancel(true);info.qualified=false;eligibleUntil=0;}
            return;
        }
        const unsigned v=number(p+4)==2?number(p+8):0;
        if(n!=1||len<33||(v>=4&&v<=9)||(number(p)==1&&v>=19&&v<=21)){
            ++info.invalid;cancel(true);info.qualified=false;eligibleUntil=0;return;
        }
        ++info.samples;info.last=p[32];
        if(p[32]>1){++info.invalid;cancel(true);blocked=true;info.qualified=false;eligibleUntil=0;return;}
        if(p[32]){
            if(!info.holding&&!blocked&&now>=quietUntil){
                info.holding=true;down=now;
                if(mode==Monitor){eligibleUntil=0;info.qualified=false;}
            }
            return;
        }
        blocked=false;
        if(!info.holding)return;
        info.holding=false;
        if(now<down){cancel();return;}
        uint64_t elapsed=now-down;down=0;
        info.duration=unsigned(elapsed>9999?9999:elapsed);
        if(elapsed<1500||elapsed>4000)return;
        quietUntil=now+500;
        if(mode==Monitor){eligibleUntil=now+15000;info.qualified=true;}
        else if(mode==Drive&&info.enabled)pending=now;
    }
    bool poll(uint64_t now,Mode next,bool stopped,bool clearInput,Action action){
        info.parked=stopped;
        if(action==Reset){disarm();return false;}
        if(!stopped)next=Off;
        if(next==Drive&&!info.enabled)next=Off;
        if(mode!=next||now>until||!clearInput){
            cancel(true);
            if(mode!=next||now>until){eligibleUntil=0;info.qualified=false;}
        }
        mode=next;
        until=next!=Off&&clearInput?now+300:0;
        if(info.holding&&(now<down||now-down>4000)){info.duration=4001;cancel(true);}
        if(now>eligibleUntil)info.qualified=false;
        if(action==Toggle){
            if(info.enabled){disarm();return false;}
            if(mode==Monitor&&info.qualified&&!info.holding){
                info.enabled=true;info.qualified=false;eligibleUntil=0;cancel(true);
            }
        }
        if(!pending)return false;
        uint64_t released=pending;pending=0;
        if(mode!=Drive||!clearInput||!info.enabled||now<released||now-released>200)return false;
        ++info.requests;return true;
    }
};
bool readWheel(uint64_t now,WheelHold::Mode mode,bool stopped,bool clearInput,
               WheelHold::Action action,WheelInfo& info);
}
