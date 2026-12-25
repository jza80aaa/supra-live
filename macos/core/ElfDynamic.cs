// SPDX-License-Identifier: MPL-2.0
// Sectionless ARM ELF32 device libraries. No native execution or address guessing.
using System;
using System.Collections.Generic;
namespace SupraInstaller {
sealed partial class Elf {
    uint Word(int p){return BitConverter.ToUInt32(b,p);}
    readonly List<int> loads=new List<int>();
    int Map(uint address,int length){
        int result=-1;
        foreach(int h in loads){
            long delta=(long)address-Word(h+8);
            if(delta<0||delta+length>Word(h+16))continue;
            int at=checked(U32(h+4)+(int)delta);
            Data.Require(result<0||at==result,L.M("ELF 仮想アドレスが重複しています。","Overlapping ELF virtual addresses.","Überlappende virtuelle ELF-Adressen."));
            result=at;
        }
        Data.Require(result>=0&&length>0&&(long)address+length<=0x100000000L,L.M("ELF の参照が PT_LOAD 範囲外です。","ELF reference outside PT_LOAD.","ELF-Referenz außerhalb von PT_LOAD."));
        return result;
    }
    int SysvCount(uint va){
        int p=Map(va,8),buckets=U32(p),n=U32(p+4);
        Data.Require(buckets>0&&n>0,L.M("DT_HASH の件数が不正です。","Invalid DT_HASH count.","Ungültige DT_HASH-Anzahl."));
        Map(va,checked(8+4*(buckets+n)));
        return n;
    }
    int GnuCount(uint va){
        int p=Map(va,16),buckets=U32(p),first=U32(p+4),bloom=U32(p+8);
        Data.Require(buckets>0&&first>0&&bloom>0,L.M("DT_GNU_HASH が不正です。","Invalid DT_GNU_HASH.","DT_GNU_HASH ungültig."));
        int size=checked(16+4*(bloom+buckets));
        Map(va,size);
        int top=0;
        for(int k=p+16+4*bloom;k<p+size;k+=4){
            int sym=U32(k);
            Data.Require(sym==0||sym>=first,L.M("DT_GNU_HASH の索引が不正です。","Invalid DT_GNU_HASH index.","Ungültiger DT_GNU_HASH-Index."));
            top=Math.Max(top,sym);
        }
        if(top==0)return first;
        int chain=checked(p+size+4*(top-first));
        while(chain<=b.Length-4){
            bool last=(Word(chain)&1)!=0;
            chain+=4;top++;
            if(last){Map(va,chain-p);return top;}
        }
        throw new System.IO.InvalidDataException(L.T("DT_GNU_HASH の終端がありません。","Missing DT_GNU_HASH terminator.","DT_GNU_HASH-Abschluss fehlt."));
    }
    void ReadDynamic(){
        int ph=U32(28),step=U16(42),num=U16(44),dyn=-1;
        Data.Require(ph>=52&&step>=32&&num>0&&num<=1024&&ph+(long)step*num<=b.Length,L.M("ELF プログラムヘッダーを確認できません。","ELF program header unverified.","ELF-Programmheader nicht bestätigt."));
        for(int i=0;i<num;i++){
            int h=ph+step*i;
            if(Word(h)!=1&&Word(h)!=2)continue;
            Data.Require((long)Word(h+4)+Word(h+16)<=b.Length&&Word(h+16)<=Word(h+20),L.M("ELF セグメント範囲が不正です。","Invalid ELF segment range.","Ungültiger ELF-Segmentbereich."));
            if(Word(h)==1)loads.Add(h);
            else {Data.Require(dyn<0,L.M("PT_DYNAMIC が重複しています。","Duplicate PT_DYNAMIC.","Doppeltes PT_DYNAMIC."));dyn=h;}
        }
        Data.Require(dyn>=0&&loads.Count>0,L.M(".dynsym または PT_DYNAMIC が必要です。",".dynsym or PT_DYNAMIC required.",".dynsym oder PT_DYNAMIC erforderlich."));
        int offset=U32(dyn+4),length=U32(dyn+16);
        Data.Require(length%8==0&&Map(Word(dyn+8),length)==offset,L.M("PT_DYNAMIC の位置が不正です。","Invalid PT_DYNAMIC location.","Ungültige PT_DYNAMIC-Position."));
        var tags=new Dictionary<uint,uint>();
        var needed=new List<int>();
        bool ended=false;
        const uint gnu=0x6ffffef5;
        for(int i=offset;i<offset+length;i+=8){
            uint t=Word(i);
            if(t==0){ended=true;break;}
            if(t==1)needed.Add(U32(i+4));
            if(t!=4&&t!=5&&t!=6&&t!=10&&t!=11&&t!=gnu)continue;
            Data.Require(!tags.ContainsKey(t),L.M("ELF 動的タグが重複しています。","Duplicate ELF dynamic tag.","Doppeltes dynamisches ELF-Tag."));
            tags.Add(t,Word(i+4));
        }
        Data.Require(ended&&tags.ContainsKey(5)&&tags.ContainsKey(6)&&tags.ContainsKey(10)&&tags.ContainsKey(11)&&tags[11]==16,
            L.M("PT_DYNAMIC に必要なシンボル表・文字列表情報がありません。","PT_DYNAMIC lacks symbol or string table data.","Symbol- oder Zeichenkettentabelle in PT_DYNAMIC fehlt."));
        Data.Require(tags.ContainsKey(4)||tags.ContainsKey(gnu),L.M("DT_HASH と DT_GNU_HASH がありません。","DT_HASH and DT_GNU_HASH missing.","DT_HASH und DT_GNU_HASH fehlen."));
        int count=tags.ContainsKey(4)?SysvCount(tags[4]):GnuCount(tags[gnu]);
        int size=checked((int)tags[10]),bytes=checked(count*16);
        int names=Map(tags[5],size),symbols=Map(tags[6],bytes);
        Data.Require(count>0&&b[names]==0&&b[names+size-1]==0&&
            (symbols+bytes<=names||names+size<=symbols),L.M("ELF 動的シンボル表の境界が不正です。","Invalid ELF dynamic symbol table bounds.","Ungültige Grenzen der dynamischen ELF-Symboltabelle."));
        foreach(int refIndex in needed)Libraries.Add(ReadName(names+refIndex,names+size));
        ReadSymbols(symbols,bytes,names,size);
        SymbolSource="PT_DYNAMIC/"+(tags.ContainsKey(4)?"DT_HASH":"DT_GNU_HASH");
    }
}
}
