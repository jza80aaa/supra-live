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
static class Data {
    public const string Name="ID6FullSupraLive", Manifest=Name+".manifest", Screen="supra-live-screen", Plugin="lib"+Name+".so";
    public static readonly string[] Names={Manifest,Name+".xml",Plugin,Screen};
    public static readonly Encoding Utf8=new UTF8Encoding(false,true);
    public static byte[] Embedded(string name) {
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream(name)) {
            Require(s!=null,L.T("内蔵ファイルがありません ","Missing embedded file ","Eingebettete Datei fehlt ")+name);
            return Read(s,16<<20);
        }
    }
    public static void Require(bool ok,UiLine why){if(!ok)throw why.Attach(new InvalidDataException(why.Text));}
    public static byte[] Read(Stream s,int max) {
        using(var result=new MemoryStream()) {
            byte[] b=new byte[32768]; int n;
            while((n=s.Read(b,0,b.Length))>0) {
                Require(result.Length+n<=max,L.T("データが上限を超えました。","Data exceeds limit.","Daten überschreiten Grenze."));
                result.Write(b,0,n);
            }
            return result.ToArray();
        }
    }
    public static string Hash(byte[] b){
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(b)).Replace("-","").ToLowerInvariant();
    }
    public static string Id(string text){return Hash(Utf8.GetBytes(text));}
    public static XElement Xml(byte[] b) {
        var settings=new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=512*1024};
        using(var r=XmlReader.Create(new MemoryStream(b),settings))return XElement.Load(r);
    }
    public static void Validate(Files f) {
        if(f.Count==0)return;
        Require(f.Count==Names.Length && Names.All(n=>f.ContainsKey(n) && f[n].Length>0),L.T("Supra Live の構成が不完全です。","Incomplete Supra Live package.","Supra Live-Paket unvollständig."));
        var m=Xml(f[Manifest]);
        Require((string)m.Element("name")==Name && (string)m.Element("file")=="{pluginDir}/"+Name &&
            m.Descendants("DescFile").Single().Value=="{pluginDir}/"+Name+".xml" &&
            m.Descendants("pluginAppConnector").Single().Element("id").Value=="243",L.T("登録情報が一致しません。","Registration mismatch.","Registrierung stimmt nicht überein."));
        var a=Xml(f[Name+".xml"]).Element("pluginApp");
        Require(a!=null && (string)a.Attribute("text")=="Supra Live" && (string)a.Attribute("applicationType")=="VehicleInformation",L.T("アプリの登録先が異なります。","Wrong app registration destination.","Falsches Registrierungsziel."));
        new Elf(f[Plugin],3);new Elf(f[Screen],2);
    }
    public static bool Equal(Files a,Files b){
        return a.Count==b.Count && a.All(x=>b.ContainsKey(x.Key)&&Hash(x.Value)==Hash(b[x.Key]));
    }
    public static string Fingerprint(Files files){
        return Id(String.Join("\n",files.OrderBy(e=>e.Key,StringComparer.Ordinal).Select(e=>e.Key+" "+Hash(e.Value))));
    }
}
}
