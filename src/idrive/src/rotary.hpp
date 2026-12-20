// SPDX-License-Identifier: MPL-2.0
// Controller status mapping adapted from NBTFoundry/manager. See vendor/most/NOTICE.txt.
#pragma once
#include "physical.hpp"
#include "most_frames.hpp"
namespace slmost {
struct RotaryStats {
    unsigned packets=0,steps=0,keys=0,dropped=0;
    int last=-1;
    bool linked=false,active=false;
};
struct Rotary {
    struct Item { int key; uint64_t at; };
    Item events[16]={};
    unsigned count=0,source=0;
    int pos=-1,tilt=-1;
    bool push=false,option=false,back=false;
    uint64_t until=0;
    RotaryStats stats;
    void clear(){
        count=source=0;pos=tilt=-1;push=option=back=false;until=0;
    }
    void enable(uint64_t now){
        if(now>until)clear();
        until=now+300;
    }
    void add(int key,uint64_t now){
        using namespace idrive;
        if(key<0)return;
        stats.last=key;
        if(key>JogCW)stats.steps+=unsigned(key&255);
        else ++stats.keys;
        if(count==16){stats.dropped+=17;count=0;return;}
        if(count&&key>JogCW&&events[count-1].key>JogCW&&now>=events[count-1].at&&
           now-events[count-1].at<90&&(key>JogCCW)==(events[count-1].key>JogCCW)&&
           (key&255)+(events[count-1].key&255)<=16){
            events[count-1].key+=key&255;return;
        }
        events[count++]={key,now};
    }
    void turn(int current,uint64_t now){
        using namespace idrive;
        int delta=(current-pos+65536)&65535;
        if(delta>=32768)delta-=65536;
        if(pos>=0&&delta&&delta>=-16&&delta<=16)
            add(delta>0?JogCW+delta:JogCCW-delta,now);
        pos=current;
    }
    void edge(bool& held,bool down,int key,uint64_t now){
        if(!held&&down)add(key,now);
        held=down;
    }
    void direction(int key,uint64_t now){
        if(tilt!=key)add(key,now);
        tilt=key;
    }
    void receive(const Byte* p,size_t len,uint64_t now){
        using namespace idrive;
        if(!p||!until||now>until||len<32||p[16]!=0xe5||p[20]!=12)return;
        const unsigned n=number(p+28),f=word(p+18),inst=p[17];
        const unsigned v=number(p+4)==2?number(p+8):0;
        if(n>len-32||n>32||(v>=4&&v<=9)||(number(p)==1&&v>=19&&v<=21))return;
        const Byte* a=p+32;
        if(source&&inst!=source)return;
        if(inst==3&&f==0xc46&&n>=5&&a[4]<=12){
            source=inst;
            turn((a[1]<<8)|a[2],now);
            int d=a[4];
            direction(!d?-1:d<=2||d==12?JogCCW+1:d<=5?KeyRight:d<=8?JogCW+1:KeyLeft,now);
            edge(push,a[3]!=0,KeyPush,now);
        }else if(inst==3&&(f==0xc47||f==0xc4f)&&n>=3){
            edge(back,a[1]!=0,KeyBack,now);
            edge(option,a[2]!=0,KeyOption,now);
        }else if(inst==1&&f==0xc10&&n>=7){
            if(a[2]==255||a[5]!=30){pos=-1;return;}
            source=inst;
            if(a[6])pos=-1;
            turn((a[3]<<8)|a[4],now);
        }else if(inst==1&&f==0xc20&&n>=7&&a[2]!=255&&a[3]<=2){
            const bool down=a[3]!=0;
            if(a[5]==30&&a[6]==1)edge(push,down,KeyPush,now);
            else if(a[5]==29)direction(!down?-1:a[4]==1?JogCCW+1:a[4]==4?JogCW+1:
                                       a[4]==2?KeyRight:a[4]==8?KeyLeft:-1,now);
            else if(a[5]==0&&a[6]==2)edge(back,down,KeyBack,now);
            else if(a[5]==0&&a[6]==4)edge(option,down,KeyOption,now);
            else return;
        }else return;
        ++stats.packets;
    }
    int poll(uint64_t now,bool take){
        if(!until||now>until){clear();return -1;}
        while(count){
            Item e=events[0];
            bool stale=e.at>now||now-e.at>250;
            if(!stale&&!take)return -1;
            for(unsigned i=1;i<count;i++)events[i-1]=events[i];
            --count;
            if(stale){++stats.dropped;continue;}
            return e.key;
        }
        return -1;
    }
};
int readKnob(uint64_t now,bool visible,bool ready,RotaryStats& snapshot);
}
