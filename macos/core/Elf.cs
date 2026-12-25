// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using System.Text;

namespace SupraInstaller {
// Read only the ARM ELF32 dynamic symbol table. Never load target binaries on the PC.
sealed partial class Elf {
    readonly byte[] b;
    int U16(int p){return BitConverter.ToUInt16(b,p);}
    int U32(int p){return checked((int)BitConverter.ToUInt32(b,p));}
    public HashSet<string> Imports=new HashSet<string>(),Exports=new HashSet<string>(),Libraries=new HashSet<string>();
    string ReadName(int at,int end) {
        Data.Require(at<end,L.M("ELF 参照が不正です。","Invalid ELF reference.","Ungültige ELF-Referenz."));
        int stop=Array.IndexOf(b,(byte)0,at,Math.Min(4096,end-at));
        Data.Require(stop>=at,L.M("ELF 名が不正です。","Invalid ELF name.","Ungültiger ELF-Name."));
        return Encoding.ASCII.GetString(b,at,stop-at);
    }
    public Elf(byte[] data,int type,bool deviceLibrary=false) {
        b=data;
        Data.Require(b.Length>=52&&b[0]==127&&b[1]==69&&b[2]==76&&b[3]==70&&b[4]==1&&b[5]==1&&U16(18)==40&&U16(16)==type,L.M("QNX ARM ELF の形式が異なります。","Incorrect QNX ARM ELF format.","Falsches QNX-ARM-ELF-Format."));
        checked {
            int table=U32(32),stride=U16(46),count=U16(48);
            Data.Require((count==0&&deviceLibrary)||(stride>=40&&table+count*stride<=b.Length),L.M("ELF テーブルが不正です。","Invalid ELF table.","Ungültige ELF-Tabelle."));
            bool symbols=false;
            for(int i=0;i<count;i++){
                int sec=table+stride*i;
                int kind=U32(sec+4);
                if(kind!=11&&kind!=6)continue;
                int offset=U32(sec+16),len=U32(sec+20),link=U32(sec+24);
                int step=kind==6?8:16;
                Data.Require(link<count&&U32(sec+36)==step&&len%step==0&&offset+len<=b.Length,L.M("ELF シンボルが不正です。","Invalid ELF symbol.","Ungültiges ELF-Symbol."));
                int str=table+link*stride,start=U32(str+16),size=U32(str+20);
                Data.Require(start+size<=b.Length,L.M("ELF 文字列が不正です。","Invalid ELF string.","Ungültige ELF-Zeichenfolge."));
                if(kind==6){
                    for(int p=offset;p<offset+len;p+=8){
                        uint tag=BitConverter.ToUInt32(b,p);
                        if(tag==0)break;
                        if(tag==1)Libraries.Add(ReadName(start+U32(p+4),start+size));
                    }
                    continue;
                }
                symbols=true;
                ReadSymbols(offset,len,start,size);
            }
            if(symbols)return;
        }
        if(deviceLibrary&&type==3){ReadDynamic();return;}
        throw new System.IO.InvalidDataException(L.T("動的シンボルを照合できません。","Cannot verify dynamic symbols.","Dynamische Symbole nicht prüfbar."));
    }
    public string SymbolSource=".dynsym";
    void ReadSymbols(int offset,int len,int start,int size){
        for(int p=offset;p<offset+len;p+=16){
            int bind=b[p+12]>>4,vis=b[p+13]&3;
            if((bind!=1&&bind!=2)||(vis!=0&&vis!=3))continue;
            string symbol=ReadName(start+U32(p),start+size).Split('@')[0];
            if(U16(p+14)!=0)Exports.Add(symbol);
            else if(bind==1)Imports.Add(symbol);
        }
    }
}
}
