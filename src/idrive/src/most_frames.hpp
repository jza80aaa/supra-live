// SPDX-License-Identifier: MPL-2.0
// Supra Live read-only MOST transport. Field layouts and message identifiers
// follow the R9 NBTFoundry Manager integration pinned in vendor/most/NOTICE.txt.
#pragma once
#include <stdint.h>
#include <stddef.h>
#include <string.h>

namespace slmost {
using Byte = uint8_t;
constexpr unsigned serviceKey = 0x06f0;
constexpr uint16_t function = 0x050;
constexpr size_t maxPart = 4096;
constexpr size_t answerLimit = 512;
enum Status { Answer=0, TimedOut=1, Refused=2, Unavailable=3, Oversize=5 };
inline uint16_t word(const Byte* data){
    return uint16_t(data[0] | (unsigned(data[1])<<8));
}
inline uint32_t number(const Byte* data){
    return word(data) | (uint32_t(word(data+2))<<16);
}
inline void store(Byte* out,uint32_t value,unsigned count){
    for(unsigned i=0;i<count;++i) out[i]=Byte(value>>(8*i));
}

// A registry update replaces the old destination only after validation.
// An empty or unrelated registry is valid and revokes a previous address.
inline bool destination(const Byte* p,size_t n,uint16_t& result){
    if(n<4) return false;
    const size_t entries=number(p);
    if(entries>(n-4)/4) return false;
    result=0;
    for(size_t i=0;i<entries && i<1000;++i){
        const Byte* entry=p+4+i*4;
        uint16_t address=word(entry);
        if(word(entry+2)==serviceKey && address>=256 && address<0x5000){
            result=address;
            break;
        }
    }
    return true;
}

constexpr size_t maxRead=1+2*15, packetLimit=45+maxRead;
struct Query {
    Byte target;
    Byte uds[maxRead];
    size_t length;
    bool set(Byte ecu,const Byte* data,size_t n){
        if(!data || n<3 || n>sizeof uds || n%2==0 || *data!=0x22) return false;
        target=ecu;
        length=n;
        memcpy(uds,data,n);
        return true;
    }
    // Separate offsets for the DSI client, MOST header and diagnosis payload.
    size_t encode(Byte (&bytes)[packetLimit],uint32_t client,uint16_t from,uint16_t to) const {
        memset(bytes,0,sizeof bytes);
        store(bytes,client,4);
        Byte* header=bytes+4;
        header[4]=1;
        store(header+12,to,2);
        store(header+14,from,2);
        header[16]=Byte(serviceKey>>8);
        header[17]=Byte(serviceKey);
        store(header+18,function,2);
        header[28]=Byte(9+length);
        Byte* route=header+32;
        const Byte prefix[]={0x63,Byte(serviceKey),0x31,1,0x0f,0x0b};
        memcpy(route,prefix,sizeof prefix);
        route[6]=target;
        route[8]=Byte(length);
        memcpy(route+9,uds,length);
        return 45+length;
    }
};

struct Block { const Byte* bytes; size_t length; };

// Only one destination service is accepted. Partial replies can still be
// interleaved, so each stream has its own address, operation and tag.
class Segments {
    struct Buffer {
        uint32_t endpoints,tag;
        Byte operation;
        uint64_t age;
        size_t size;
        Byte content[maxPart];
    };
    Buffer slots[8];
    uint64_t serial;
public:
    void reset(){
        serial=0;
        for(auto& s:slots) s.age=0;
    }
    bool accept(const Byte* p,size_t n,Block& out){
        if(n<32 || p[16]!=(serviceKey>>8) || p[17]!=Byte(serviceKey) ||
           word(p+18)!=function || p[20]>=15) return false;
        size_t length=number(p+28);
        if(length>maxPart || length>n-32) return false;
        uint32_t variant=number(p+4)==2 ? number(p+8) : 0;
        if(variant>=4 && variant<=9) return false;
        if(number(p)!=1 || variant<19 || variant>21){
            out={p+32,length};
            return true;
        }
        const uint32_t endpoints=number(p+12), tag=number(p+24);
        Buffer* current=nullptr;
        Buffer* victim=slots;
        for(auto& b:slots){
            if(b.age<victim->age) victim=&b;
            if(b.age && b.endpoints==endpoints && b.tag==tag && b.operation==p[20])
                current=&b;
        }
        if(variant==19){
            if(!current) current=victim;
            current->endpoints=endpoints;
            current->operation=p[20];
            current->tag=tag;
            current->age=++serial;
            current->size=0;
        }
        if(!current) return false;
        if(length>maxPart-current->size){
            current->age=0;
            return false;
        }
        memcpy(current->content+current->size,p+32,length);
        current->size+=length;
        if(variant!=21) return false;
        out={current->content,current->size};
        current->age=0;
        return true;
    }
};

enum Event { Ignore, MoreTime, Denied, Complete, TooLarge };
inline Event decode(const Query& query,Block frame,Block& reply,Byte& reason){
    const Byte* data=frame.bytes;
    if(frame.length<5) return Ignore;
    if(data[2]==0x7f && data[3]==0x31){
        if(data[4]==0x78) return MoreTime;
        reason=data[4];
        return Denied;
    }
    const Byte match[]={0x71,1,0x0f,0x0b,query.target};
    if(frame.length<12 || memcmp(data+2,match,sizeof match)) return Ignore;
    size_t length=unsigned(data[7])*256+data[8];
    if(length<3 || length>frame.length-9) return Ignore;
    const Byte* inner=data+9;
    if(inner[0]==0x7f && inner[1]==0x22){
        if(inner[2]==0x78) return MoreTime;
    }else if(inner[0]!=0x62 || word(inner+1)!=word(query.uds+1)){
        return Ignore;
    }
    if(length>answerLimit) return TooLarge;
    reply={inner,length};
    return Complete;
}
}
