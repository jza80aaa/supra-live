// SPDX-License-Identifier: MPL-2.0
// Dashboard queries remain read-only. Controller input uses status notifications only.
#include "rotary.hpp"
#include "wheel_hold.hpp"
#include "most_frames.hpp"
#include "nbt/most.h"
#include "nbt/dsi.h"
#include "nbt/core/check.hpp"
#include <pthread.h>
#include <stdlib.h>
#include <time.h>
#include <errno.h>

namespace nbt { namespace core {
void invariantFailed(const char*,int){abort();}
}}

namespace slmost {
namespace {
constexpr unsigned interval=2000;
constexpr unsigned extensions=5;
constexpr unsigned pace=100;

bool clockMs(uint64_t& value){
    timespec t;
    if(clock_gettime(CLOCK_MONOTONIC,&t)) return false;
    value=uint64_t(t.tv_sec)*1000+t.tv_nsec/1000000;
    return true;
}

// One process-lifetime context. No DSI call may run under stateLock:
// registration or a send can deliver a synchronous callback in the host tests.
pthread_mutex_t stateLock=PTHREAD_MUTEX_INITIALIZER;
pthread_cond_t signal=PTHREAD_COND_INITIALIZER;
struct Guard {
    Guard(){if(pthread_mutex_lock(&stateLock)) abort();}
    ~Guard(){if(pthread_mutex_unlock(&stateLock)) abort();}
    Guard(const Guard&)=delete;
    Guard& operator=(const Guard&)=delete;
};

struct Budget {
    uint64_t last;
    unsigned credit;
    bool initialized;
    bool spend(uint64_t now){
        if(!initialized || (now>last && now-last>=1000)){
            credit=pace*1000;
            initialized=true;
        }else if(now>last){
            credit+=unsigned(now-last)*pace;
            if(credit>pace*1000) credit=pace*1000;
        }
        last=now;
        if(credit<1000) return false;
        credit-=1000;
        return true;
    }
};

struct Exchange {
    bool occupied;
    int outcome;
    Query query;
    uint64_t deadline;
    unsigned added;
    Byte data[answerLimit];
    size_t size;
    Byte code;
    bool waiting() const {return occupied && outcome<0;}
    void end(int status){
        outcome=status;
        pthread_cond_signal(&signal);
    }
    void receive(Block frame){
        Block result={};
        switch(decode(query,frame,result,code)){
        case Ignore: return;
        case MoreTime:{
            uint64_t now;
            if(added<extensions && clockMs(now) && now<deadline){
                ++added;
                deadline=now+interval;
                pthread_cond_signal(&signal);
            }
            return;
        }
        case Denied: end(Refused);return;
        case TooLarge: end(Oversize);return;
        case Complete:
            size=result.length;
            memcpy(data,result.bytes,size);
            end(Answer);
            return;
        }
    }
    void await(){
        while(waiting()){
            uint64_t now;
            timespec wake;
            if(!clockMs(now) || clock_gettime(CLOCK_REALTIME,&wake)){
                end(Unavailable);
                break;
            }
            if(now>=deadline){end(TimedOut);break;}
            // Bound wall-clock waits, rechecking the monotonic deadline.
            const long step=long(deadline-now>100 ? 100 : deadline-now);
            const long ns=wake.tv_nsec+step*1000000L;
            wake.tv_sec+=ns/1000000000L;
            wake.tv_nsec=ns%1000000000L;
            int error=pthread_cond_timedwait(&signal,&stateLock,&wake);
            if(error && error!=ETIMEDOUT && error!=EINTR && waiting()) end(Unavailable);
        }
    }
};
struct State {
    bool opening,started,connected,answered,registered,seenGood,lost;
    uint32_t client;
    uint16_t self,node;
    Budget budget;
    Segments segments;
    Exchange exchange;
    Rotary rotary;
    WheelHold wheel;
    bool wheelRegistered=false;
    bool ready() const {
        return started && connected && registered && !lost && node;
    }
    void interrupt(){
        segments.reset();
        if(exchange.waiting()) exchange.end(Unavailable);
    }
    void reset(bool up){
        interrupt();
        rotary.clear();
        wheel.disarm();wheelRegistered=false;
        connected=up;
        answered=registered=seenGood=lost=false;
        node=self=0;
        client=0;
    }
} state;

void attached(void*){
    {
        Guard lock;
        state.reset(true);
    }
    constexpr char name[]="NBTAPP_SupraLive";
    Byte packet[4+((sizeof name+3)/4)*4]={};
    packet[0]=sizeof name;
    memcpy(packet+4,name,sizeof name);
    nbt_dsi_request(NBT_MOST_REQ_REGISTER_CLIENT,packet,sizeof packet);
    // Required service notifications, including discovery. The optional
    // application-level subscription machinery is intentionally absent.
    const uint32_t attributes[]={0xc0000002u,0xc0000003u,NBT_MOST_ATTR_REGISTRY};
    for(auto id:attributes) nbt_dsi_notify(id);
    for(unsigned i=0;i<7;++i) nbt_dsi_notify(NBT_MOST_INFO_MESSAGE+i);
}

void detached(void*){
    Guard lock;
    state.reset(false);
}

void registration(const Byte* data,size_t length){
    if(length<6) return;
    uint32_t id=number(data);
    {
        Guard lock;
        if(!state.connected || state.answered) return;
        state.answered=true;
        if(id==NBT_MOST_CLIENT_REFUSED) return;
        state.client=id;
        state.self=word(data+4);
    }
    nbt_dsi_notify(NBT_MOST_ATTR_COMM_STATE);
    Byte control[16]={};
    store(control,id,4);
    control[4]=3;
    store(control+8,serviceKey,2);
    store(control+10,0xe501,2);
    store(control+12,0xe503,2);
    control[4]=4;store(control+14,0x1502,2);
    // As in R9, the call result isn't an acknowledgement from the service.
    // Require a live session and a discovered destination to report readiness.
    const bool withWheel=nbt_dsi_request(NBT_MOST_REQ_REGISTER_CONTROLS,control,sizeof control)==0;
    if(!withWheel){control[4]=3;control[14]=control[15]=0;}
    if(!withWheel&&nbt_dsi_request(NBT_MOST_REQ_REGISTER_CONTROLS,control,sizeof control)<0){
        control[4]=1;control[10]=control[11]=0;
        if(nbt_dsi_request(NBT_MOST_REQ_REGISTER_CONTROLS,control,12)<0)return;
    }
    Guard lock;
    if(state.connected && state.answered && state.client==id){
        state.registered=true;state.wheelRegistered=withWheel;
    }
}

void input(uint32_t kind,const Byte* data,uint32_t length,void*){
    if(!data || length>NBT_DSI_PAYLOAD_MAX) return;
    if(kind==NBT_MOST_INFO_CLIENT){registration(data,length);return;}
    Guard lock;
    if(!state.connected) return;
    if(kind==NBT_MOST_ATTR_COMM_STATE && length>=4){
        bool good=number(data)==NBT_MOST_COMM_OK;
        state.seenGood|=good;
        state.lost=state.seenGood && !good;
        if(state.lost){state.interrupt();state.rotary.clear();state.wheel.disarm();}
    }else if(kind==NBT_MOST_ATTR_REGISTRY){
        uint16_t address;
        if(destination(data,length,address) && address!=state.node){
            state.interrupt();
            state.node=address;
        }
    }else if(kind==NBT_MOST_INFO_MESSAGE && length>=32 && data[16]==0x15&&data[17]==2){
        uint64_t now;
        if(state.registered&&state.wheelRegistered&&!state.lost&&clockMs(now))
            state.wheel.receive(data,length,now);
    }else if(kind==NBT_MOST_INFO_MESSAGE && length>=32 && data[16]==0xe5){
        uint64_t now;
        if(state.registered&&!state.lost&&state.rotary.until&&clockMs(now))
            state.rotary.receive(data,length,now);
    }else if(kind==NBT_MOST_INFO_MESSAGE && state.exchange.waiting()){
        Block payload={};
        if(state.segments.accept(data,length,payload)) state.exchange.receive(payload);
    }
}
} // namespace
bool readWheel(uint64_t now,WheelHold::Mode mode,bool stopped,bool clearInput,
               WheelHold::Action action,WheelInfo& info){
    Guard lock;
    const bool up=state.started&&state.connected&&state.registered&&state.wheelRegistered&&!state.lost;
    auto& w=state.wheel;
    if(!up)w.disarm();
    const bool next=w.poll(now,up?mode:WheelHold::Off,stopped,clearInput,action);
    info=w.info;info.registered=up;return next;
}
int readKnob(uint64_t now,bool visible,bool ready,RotaryStats& snapshot){
    Guard lock;
    auto& r=state.rotary;
    const bool up=state.started&&state.connected&&state.registered&&!state.lost;
    if(!visible||!up)r.clear();
    else r.enable(now);
    snapshot=r.stats;snapshot.linked=up;snapshot.active=r.source!=0;
    return r.poll(now,ready);
}
} // namespace slmost

extern "C" int slMostOpen(){
    using namespace slmost;
    {
        Guard lock;
        if(state.started) return 0;
        if(state.opening) return -1;
        state.opening=true;
    }
    static const nbt_dsi_handlers hooks={attached,detached,input,nullptr,nullptr};
    int rc=nbt_dsi_start(nullptr,&hooks);
    Guard lock;
    state.opening=false;
    state.started=(rc==0);
    if(rc) state.reset(false);
    return rc;
}
extern "C" int slMostReady(){
    slmost::Guard lock;
    return slmost::state.ready();
}
extern "C" int slMostRead(uint8_t ecu,const uint8_t* request,size_t size,
                          uint8_t* out,size_t* used,uint8_t* code){
    using namespace slmost;
    if(!out || !used || !code) return Unavailable;
    *used=0;
    *code=0;
    Query query={};
    if(!query.set(ecu,request,size)) return Unavailable;
    Byte packet[packetLimit];
    size_t length;
    Exchange& tx=state.exchange;
    {
        Guard lock;
        uint64_t now;
        if(!state.ready() || tx.occupied || !clockMs(now) || !state.budget.spend(now))
            return Unavailable;
        tx.occupied=true;
        tx.query=query;
        tx.size=tx.added=tx.code=0;
        tx.deadline=now+interval;
        tx.outcome=-1;
        state.segments.reset();
        length=query.encode(packet,state.client,state.self,state.node);
    }
    int error=nbt_dsi_request(NBT_MOST_REQ_PROCESS_MESSAGE,packet,length);
    Guard lock;
    if(error) tx.end(Unavailable);
    tx.await();
    if(tx.outcome==Answer){
        memcpy(out,tx.data,tx.size);
        *used=tx.size;
    }
    *code=tx.code;
    tx.occupied=false;
    return tx.outcome;
}
