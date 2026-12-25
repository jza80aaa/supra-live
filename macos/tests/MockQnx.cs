// SPDX-License-Identifier: MPL-2.0
// Test double, never linked into the installer. No socket or shell is opened.
using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace SupraInstaller {
class MockQnx : IRemote {
    const string Root="/var/opt/hmi/data/ID5",Live=Root+"/Plugins/ID6FullSupraLive";
    readonly Dictionary<string,byte[]> files=new Dictionary<string,byte[]>();
    byte[] fixture;
    public string Profiles;
    public string BrokenLibrary;
    public int Writes;
    public string Detail, Inventory="Surface 256(0x100)\nSL_RC=0";
    public bool Split;
    public int Lookups;
    public Func<string,byte[]> UsbShell;
    readonly HashSet<string> work=new HashSet<string>();
    public bool Parent=true,Busy,Interrupt,NoCleaner,Unexpected,CorruptPrevious,BadStage;
    public int Inode=5818;
    public bool Clean{get{return !Locked&&work.Count==0&&!files.Keys.Any(k=>k.StartsWith(Root+"/SupraLive-"));}}
    public bool Empty{get{return Clean&&files.Count==0;}}
    public readonly List<string> CleanupScripts=new List<string>();
    public bool BadRead,Locked,Collision,BadTransfer;
    public int CollisionId=243;
    public string Resolution="1280, y=480";
    public Dictionary<string,byte[]> Current(string id){
        string prefix=Root+"/Plugins/"+id+"/";
        return files.Where(e=>e.Key.StartsWith(prefix,StringComparison.Ordinal)).ToDictionary(e=>e.Key.Substring(prefix.Length),e=>e.Value);
    }
    public string Identity{get{return "TEST-UNIT";}}
    public bool Installed{get{return files.ContainsKey(Live+"/"+Data.Screen);}}
    public string Digest{get{return Data.Hash(files[Live+"/"+Data.Name+".xml"]);}}
    public void ModifyXml(){var key=Live+"/"+Data.Name+".xml";files[key]=files[key].Concat(new byte[]{10}).ToArray();}
    public void Dispose(){}
    public MockQnx(params Package[] extra){
        var apps=Tests.Fixture.Files;
        // Build a synthetic ELF in memory with all required exports for parser tests.
        var symbols=new Elf(apps[Data.Plugin],3).Imports.Union(new Elf(apps[Data.Screen],2).Imports)
            .Union(extra.SelectMany(app=>app.Binaries.Values).SelectMany(elf=>elf.Imports)).ToList();
        symbols=symbols.Union(new Elf(Data.Embedded("fileops"),2).Imports).ToList();
        var names=new List<byte>();var raw=new byte[128+16*symbols.Count];
        Action<int,int> put=(pos,n)=>Buffer.BlockCopy(BitConverter.GetBytes(n),0,raw,pos,4);
        Array.Copy(apps[Data.Plugin],raw,52);put(32,56);put(46,40+2*65536);
        put(60,11);put(72,128);put(76,symbols.Count*16);put(80,1);put(92,16);put(112,raw.Length);
        for(int i=0;i<symbols.Count;i++){
            int at=128+i*16;put(at,names.Count);
            raw[at+12]=16;raw[at+14]=1;
            names.AddRange(Encoding.ASCII.GetBytes(symbols[i]+"\0"));
        }
        put(116,names.Count);
        fixture=raw.Concat(names).ToArray();
        Profiles="{\"fixture\":{\"app\":\""+Data.Hash(fixture)+"\",\"core\":\""+Data.Hash(fixture)+"\"}}";
    }
    public byte[] Run(string cmd,byte[] input,int limit){
        byte[] data=Execute(cmd,input);
        Data.Require(data.Length<=limit,"test limit");
        return data;
    }
    byte[] Execute(string cmd,byte[] input){
        Func<string,byte[]> text=Data.Utf8.GetBytes;
        if(Split){
            if(cmd=="uname -a")return text("QNX hu-jacinto 6.5.0 test armle");
            const string prefix="on -f hu-omap /bin/sh -c '";
            Data.Require(cmd.StartsWith(prefix)&&cmd.EndsWith("'"),"hu-omap routing");
            cmd=cmd.Substring(prefix.Length,cmd.Length-prefix.Length-1).Replace("'\\''","'");
        }
        if(cmd.StartsWith("usb="+Root+"/SupraLive-USB; ",StringComparison.Ordinal))
            return UsbShell==null?text("absent"):UsbShell(cmd);
        if(cmd.StartsWith("if test -w "+Root+" "))return text(NoCleaner?"denied":"writable");
        if(cmd=="uname -a")return text("QNX hu-omap 6.5.0 test armle");
        if(cmd.StartsWith("if test -r /opt/sys"))return text("NBTevo_N18032I");
        if(cmd.StartsWith("if test -d "+Root+"/Plugins; then echo present"))return text(Parent?"present":"absent");
        if(cmd=="umask 022; mkdir "+Root+"/Plugins"){Data.Require(!Parent,"parent exists");Parent=true;return text("");}
        if(cmd.EndsWith("/fileops token"))return text(Inode+" "+Root+"/Plugins");
        if(cmd.Contains(" && cd "+Root+"/Plugins || exit 3;")){
            Data.Require(Locked&&Parent,"unexpected shared directory");CleanupScripts.Add(cmd);
            if(files.Keys.Any(k=>k.StartsWith(Root+"/Plugins/")))return text("shared");
            Parent=false;return text("empty");
        }
        if(cmd.Contains(" && cd "+Root+"/SupraLive-")){
            CleanupScripts.Add(cmd);
            string dir=cmd.Split(new[]{" && cd "},StringSplitOptions.None)[1].Split(' ')[0];
            Data.Require(work.Contains(dir)&&!cmd.Contains("rm -r"),"unknown working directory "+dir);
            if(cmd.Contains(" && cat "))return files[dir+"/"+cmd.Split(' ').Last()];
            var allowed=cmd.Split(new[]{" in "},StringSplitOptions.None)[2].Split(')')[0].Split('|');
            var found=files.Keys.Where(k=>k.StartsWith(dir+"/",StringComparison.Ordinal)).ToArray();
            Data.Require(found.All(k=>allowed.Contains(k.Substring(dir.Length+1))),"unexpected entry");
            if(cmd.EndsWith("echo checked"))return text("checked");
            Data.Require((cmd.Contains("/fileops clean "+dir+" ")||
                (BadTransfer&&cmd.Contains("rmdir "+dir+" &&")&&cmd.Contains("rm -f ")))&&
                !work.Any(d=>d.StartsWith(dir+"/")),"unsafe cleanup");
            foreach(var k in found)files.Remove(k);
            work.Remove(dir);return text("cleaned");
        }
        if(cmd.StartsWith("test -d ")&&!cmd.Contains("mkdir"))return text("OK");
        if(cmd.StartsWith("d="+Root+"/Plugins/")){
            string dest=cmd.Split(';')[0].Substring(2);
            var names=files.Keys.Where(n=>n.StartsWith(dest+"/",StringComparison.Ordinal)).ToArray();
            return text(names.Length==0?"absent":"installed\n"+String.Join("\n",names));
        }
        if(cmd.Contains("find "+Root))return text(Collision?Root+"/Plugins/Other/Other.manifest":
            String.Join("\n",files.Keys.Where(n=>n.StartsWith(Root+"/Plugins/")&&n.EndsWith(".manifest"))));
        if(cmd.Contains("Other.manifest"))return text("<plugin><name>Other</name><pluginAppConnector><id>"+CollisionId+"</id></pluginAppConnector></plugin>");
        if(cmd.StartsWith("test -f ")&&cmd.Contains(" && cat "))return files[cmd.Split(' ').Last()];
        if(cmd.Contains("get screen 0"))return text("resolution: x="+Resolution);
        if(cmd.Contains("get surface 1291")){
            Lookups++;
            return text(Busy?"native surface: 41\nSL_RC=0":Detail??"native surface: 0\nSL_RC=0");
        }
        if(cmd.Contains("get surfaces"))return text(Inventory);
        if(cmd.StartsWith("for p in ")){
            if(BrokenLibrary!=null&&cmd.Contains("/"+BrokenLibrary+" "))return fixture.Take(52).ToArray();
            return fixture;
        }
        if(cmd.StartsWith("LC_ALL=C df"))return text("fs 100000 10000 90000 10% /fs");
        if(cmd.StartsWith("cat "))return files[cmd.Substring(4)];
        Writes++;
        if(cmd.Contains("umask 077 && mkdir ")){work.Add(cmd.Split(new[]{"umask 077 && mkdir "},StringSplitOptions.None)[1].Split(' ')[0]);return text("OK");}
        if(cmd.StartsWith("umask 022; mkdir "))work.Add(cmd.Split(' ').Last());
        if(cmd.StartsWith("umask 022; set -C;")){
            string key=cmd.Split(' ').Last();files.Add(key,(BadTransfer||BadStage&&key.Contains("/new/"))?text("broken"):input);
            return text("");
        }
        if(cmd=="mkdir "+Root+"/GaugeDeck-install-lock"){Data.Require(!Locked,"locked");Locked=true;return text("");}
        if(cmd.Contains(" unlock ")){Data.Require(Locked,"not locked");Locked=false;return text("");}
        if(cmd.StartsWith("chmod ")||cmd.StartsWith("umask 022; mkdir"))return text("");
        if(cmd.StartsWith("test -x ")){if(BadRead){BadRead=false;throw new IOException("test read failure");}return text("");}
        if(cmd=="/bin/sh -s"){
            Data.Require(Locked,"publication outside lock");
            string script=Data.Utf8.GetString(input);
            foreach(string line in script.Split('\n')){
                if(!line.Contains(" move ")||line.StartsWith("  ")) continue;
                string[] path=line.Split(new[]{" move "},StringSplitOptions.None)[1].Split(';')[0].Split(' ');
                if(path[0].StartsWith(Root+"/SupraLive-"))work.Remove(path[0]);
                if(path[1].StartsWith(Root+"/SupraLive-"))work.Add(path[1]);
                var items=files.Keys.Where(f=>f.StartsWith(path[0]+"/",StringComparison.Ordinal)).ToArray();
                Data.Require(items.Length!=0,"source folder empty");
                foreach(string from in items){
                    var to=path[1]+from.Substring(path[0].Length);
                    files.Add(to,files[from]);files.Remove(from);
                }
            }
            if(Interrupt)throw new IOException("transport interrupted");
            var old=files.Keys.FirstOrDefault(k=>k.Contains("/previous/"));
            if(old!=null&&Unexpected)files.Add(Path.GetDirectoryName(old).Replace('\\','/')+"/extra.dat",new byte[]{1});
            if(old!=null&&CorruptPrevious)files[old]=new byte[]{0};
            return text("committed");
        }
        throw new Exception("unhandled test command "+cmd);
    }
}
}
