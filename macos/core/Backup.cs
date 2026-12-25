// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;

namespace SupraInstaller {
using Files=Dictionary<string,byte[]>;
class Backup {
    public string Host,Info,Time,Reason,AppId;
    public Files Files;
    public Backup(string host,string info,Files files,string reason,string appId=Data.Name) {
        Data.Require(Package.SafeId(appId),L.M("アプリ ID が不正です。","Invalid app ID.","Ungültige App-ID."));
        AppId=appId;
        Host=host;Info=info;Files=files;Reason=reason;Time=DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss zzz");
    }
    static void Add(ZipArchive zip,string name,byte[] bytes) {
        using(var entry=zip.CreateEntry(name,CompressionLevel.Fastest).Open())entry.Write(bytes,0,bytes.Length);
    }
    public string Save(string folder) {
        Directory.CreateDirectory(folder);
        if(Files.Count!=0)new Package(Files,"backup").CheckTarget(AppId);
        var meta=new XElement("SupraLiveBackup",new XAttribute("format",2),new XAttribute("app",AppId),new XAttribute("host",Host),
            new XAttribute("time",Time),new XAttribute("reason",Reason),new XAttribute("installed",Files.Count>0),
            new XElement("device",Info),new XElement("sha256",Data.Fingerprint(Files)));
        foreach(var file in Files)meta.Add(new XElement("file",new XAttribute("name",file.Key),new XAttribute("sha256",Data.Hash(file.Value))));
        var filename=DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+"_"+AppId+"_"+Reason+"_"+(Files.Count==0?"absent":"installed")+"_"+Guid.NewGuid().ToString("N").Substring(0,6)+".zip";
        string dst=Path.Combine(folder,filename),temp=dst+".partial";
        byte[] xml=Data.Utf8.GetBytes(meta.ToString());
        // Authenticate the inventory with a per-user local key. No passwords or private keys in backups.
        var seal=Seal.Sign(folder,xml);
        using(var output=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
            using(var z=new ZipArchive(output,ZipArchiveMode.Create,true)) {
                Add(z,"backup.xml",xml); Add(z,"integrity.bin",seal);
                foreach(var file in Files)Add(z,"SupraLive/"+file.Key,file.Value);
            }
            output.Flush(true);
        }
        Data.Require(Data.Equal(Load(temp,Host,AppId).Files,Files),L.M("バックアップ照合失敗。変更を中止します。","Backup verification failed. Changes stopped.","Sicherungsprüfung fehlgeschlagen. Änderungen gestoppt."));
        File.Move(temp,dst);
        return dst;
    }
    static byte[] Get(ZipArchive zip,string name,int max) {
        var e=zip.Entries.SingleOrDefault(x=>x.FullName==name);
        Data.Require(e!=null && e.Length<=max,L.M("バックアップの項目が不正です ","Invalid backup entry ","Ungültiger Sicherungseintrag ")+name);
        using(var s=e.Open())return Data.Read(s,max);
    }
    public static Backup Load(string file,string host,string requestedId=null) {
        Data.Require(new FileInfo(file).Length<=Package.MaxSize+(8<<20),L.M("バックアップが大きすぎます。","Backup too large.","Sicherung zu groß."));
        using(var zip=ZipFile.OpenRead(file)) {
            byte[] xml=Get(zip,"backup.xml",65536);
            byte[] seal=Get(zip,"integrity.bin",4096);
            Data.Require(Seal.Verify(Path.GetDirectoryName(file),xml,seal),L.M("バックアップの改変を検出しました。","Backup modification detected.","Änderung der Sicherung erkannt."));
            XElement x=Data.Xml(xml);
            int format=(int)x.Attribute("format");
            Data.Require(x.Name=="SupraLiveBackup" && (format==1||format==2),L.M("非対応の形式です。","Unsupported format.","Nicht unterstütztes Format."));
            string appId=format==1?Data.Name:(string)x.Attribute("app");
            Data.Require(Package.SafeId(appId)&&(requestedId==null||appId==requestedId),L.M("別のアプリのバックアップです。対象 ","Backup belongs to another app ","Sicherung gehört zu anderer App ")+appId);
            string id=(string)x.Attribute("host");
            Data.Require(host==null || id==host,L.M("別の接続先のバックアップです。","Backup belongs to another host.","Sicherung gehört zu anderem Ziel."));
            var names=x.Elements("file").Select(e=>(string)e.Attribute("name")).ToArray();
            Data.Require((bool)x.Attribute("installed")==(names.Length!=0),L.M("導入状態が一致しません。","Installation state mismatch.","Installationszustand stimmt nicht überein."));
            var files=names.Length==0?new Files():Package.ReadFiles(names,delegate(string n,int max){
                var b=Get(zip,"SupraLive/"+n,max);
                Data.Require((string)x.Elements("file").Single(y=>(string)y.Attribute("name")==n).Attribute("sha256")==Data.Hash(b),L.M("バックアップ照合失敗 ","Backup verification failed ","Sicherungsprüfung fehlgeschlagen ")+n);
                return b;
            });
            Data.Require(zip.Entries.Count==files.Count+2 && Data.Fingerprint(files)==(string)x.Element("sha256"),L.M("バックアップの構成が一致しません。","Backup structure mismatch.","Abweichende Sicherungsstruktur."));
            if(files.Count!=0)new Package(files,"backup").CheckTarget(appId);
            return new Backup(id,(string)x.Element("device"),files,(string)x.Attribute("reason"),appId){Time=(string)x.Attribute("time")};
        }
    }
}
}
