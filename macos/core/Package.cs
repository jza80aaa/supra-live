// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace SupraInstaller {
using Files=Dictionary<string,byte[]>;

// A single, flat RHMI app. The destination is always derived from a checked ID.
// Keep the selected bytes in memory. A later edit on disk cannot change a pending operation.
sealed class Package {
    public const int MaxSize=48<<20, MaxBinary=24<<20, MaxFiles=20;
    public const string Gateway="gateway-ip.txt";
    static readonly string[] allowedLibs={"libAppFramework.A.so","libCoreFramework.A.so","libstdc++.so.6",
        "libc.so.3","libm.so.2","libsocket.so.3","libscreen.so.1","libEGL.so.1","libGLESv2.so.1"};
    // The standard iDriveDeck v0.7.19 apps need workers not declared in the RHMI XML.
    static readonly Dictionary<string,string> workers=new Dictionary<string,string>{
        {"BoostDeck","boostdeck-collector-qnx"},{"ShiftDeck","shift-deck-qnx"},{"LaunchDeck","shift-deck-qnx"},
        {"WarmDeck","warmdeck-collector-qnx"},{"HybridDeck","hybriddeck-collector-qnx"},{"RoadJet","road-jet-qnx"},
        {"BEAMer","beamer-qnx"},{"EngineCodes","engine-codes-qnx"},{"MgFlasher","mgflasher-qnx"},
        {"MhdMaps","mhd-maps-qnx exhaust-flap-worker-qnx"},{"Bootmod3Suite","bootmod3-qnx"},{"XDriveControl","xdrive-control-qnx"}
    };
    public readonly string Id,Title,Source,Digest;
    readonly string label;
    public string Version {get{return VersionLine.Text;}}
    public UiLine VersionLine {get{
        if(SignedVersion!=null)return "v"+SignedVersion.ToString(3)+"-r"+SignedVersion.Revision+L.M(" 署名確認済"," Signature verified"," Signatur geprüft");
        if(VerifiedVersion!=null)return CaptionLine(Digest,VerifiedVersion);
        return Id==Data.Name?L.M("版不明","Unknown version","Unbekannte Version"):label;
    }}
    public readonly System.Version VerifiedVersion,SignedVersion;
    public const string DidId="ID6DIDCheck";
    public bool IsDid {get{return Id==DidId&&Connector==244;}}
    // Signed releases and the two exact legacy packages qualify for automatic deployment.
    const string Did045="d6b884a218841a07043d66e7901b40f6748e10ce02a8f3b06ac60252bb953114";
    const string Did046="2dee3a74faba7716eb15e331e205fd7ec80e42b566f3e342477ab7fc27018b3f";
    public bool DidFull {get{return IsDid&&(SignedVersion!=null||Digest==Did045||Digest==Did046);}}
    public bool CanDeploy {get{return (Id==Data.Name&&SignedVersion!=null)||DidFull;}}
    System.Version DidVersion(){
        if(!IsDid)return null;
        if(Digest==Did045)return new System.Version(0,4,5);
        if(Digest==Did046)return new System.Version(0,4,6);
        switch(Digest){
          case "af08919e5c774c1923e6dea81c7958facdf0fe831210ff519ca64d28ca9d0545":return new System.Version(0,4,0);
          case "3d0561bfb0ac11d49a845b38b784a5e7a92d4d63fc24fbbfd505a88ed6950954":return new System.Version(0,4,1);
          case "6b427575b57b084a8f18abeb29bd843ab7a7c5c7d3d80d02c6d682b81f94df7d":return new System.Version(0,4,2);
          case "ab94721aa7f055403bfff22481ac16b9b995550fcb0ccf35489db908c29ddc36":return new System.Version(0,4,3);
          case "ee8895b6a68e72b8d7189616ca77fd18f62d723080eefaec03ae0662ff6037ad":return new System.Version(0,4,4);
          default:return null;
        }
    }
    public void RequireRelease(){
        Data.Require(Id!=DidId||VerifiedVersion!=null,L.M("DID Check の署名または旧版の照合値を確認できません。","Invalid DID Check signature or legacy checksum.","DID Check-Signatur oder alte Prüfsumme ungültig."));
        Data.Require(Id!=Data.Name||VerifiedVersion!=null,L.M("未確認の Supra Live です。既知の版または署名付きの ZIP を選んでください。","Unknown Supra Live. Choose a known or signed ZIP.","Unbekanntes Supra Live. Bekannte oder signierte ZIP wählen."));
    }
    public readonly int Connector;
    public readonly Files Files;
    public readonly Dictionary<string,Elf> Binaries=new Dictionary<string,Elf>();
    public bool NeedsGateway {get{return workers.ContainsKey(Id);}}
    public string Plugin {get{return "lib"+Id+".so";}}
    public string Summary {get{return SummaryLine.Text;}}
    public UiLine SummaryLine {get{return Title+(Version==""?(UiLine)"":" "+VersionLine)+"   /   "+Id+"   /   #"+Connector;}}
    public IEnumerable<string> Executables {get{return Binaries.Keys.Where(n=>n!=Plugin);}}
    public static bool SafeId(string s){return s!=null&&Regex.IsMatch(s,@"\A[A-Za-z][A-Za-z0-9_]{0,47}\z");}
    public static bool SafeFile(string s){
        return s!=null&&Regex.IsMatch(s,@"\A[A-Za-z0-9][A-Za-z0-9_.-]{0,95}\z")&&!s.Contains("..")&&!s.EndsWith(".");
    }
    public static int Limit(string name){
        if(name.EndsWith(".manifest")||name.EndsWith(".xml"))return 512<<10;
        if(name==Gateway)return 64;
        return MaxBinary;
    }
    public static Files ReadFiles(IEnumerable<string> entries,Func<string,int,byte[]> read) {
        string[] names=entries.ToArray();
        Data.Require(names.Length>=3&&names.Length<=MaxFiles&&names.All(SafeFile)&&
            names.Distinct(StringComparer.OrdinalIgnoreCase).Count()==names.Length,L.M("ファイル名、点数、または重複を確認してください。","Check names, file count and duplicates.","Namen, Anzahl und Duplikate prüfen."));
        int left=MaxSize;
        var files=new Files();
        foreach(var name in names) {
            var data=read(name,Math.Min(left,Limit(name)));
            Data.Require(data.Length>0&&data.Length<=Math.Min(left,Limit(name)),L.M("ファイルサイズが不正です ","Invalid file size ","Ungültige Dateigröße ")+name);
            files.Add(name,data);left-=data.Length;
        }
        return files;
    }
    static void Images(byte[] bytes) {
        using(var zip=new ZipArchive(new MemoryStream(bytes),ZipArchiveMode.Read)){
            Data.Require(zip.Entries.Count>0&&zip.Entries.Count<=4096,L.M("画像の点数が不正です。","Invalid image count.","Ungültige Bildanzahl."));
            var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int left=32<<20;
            foreach(var e in zip.Entries){
                Data.Require(Regex.IsMatch(e.FullName,@"\A[0-9]{1,10}\.png\z")&&names.Add(e.FullName)&&e.Length<=left,L.M("画像 ZIP の項目が不正です。","Invalid image ZIP entry.","Ungültiger Bild-ZIP-Eintrag."));
                using(var s=e.Open()){
                    var b=Data.Read(s,Math.Min(left,4<<20));
                    Data.Require(b.Length==e.Length&&b.Take(8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10}),L.M("画像の形式が不正です。","Invalid image format.","Ungültiges Bildformat."));
                    left-=b.Length;
                }
            }
        }
    }
    // These identifiers describe released file sets only; no app bytes are bundled.
    internal const string TrialR6="bfc0dd56fd138f2b10011adce823a7c5250c2f880146c2312f3bff62b464a11d";
    internal const string DiagnosticR5="cb9f6ccd000bdc944fbea58128d356f37cdb49504a2bbe711cbe8bafed2876f6";
    internal const string DiagnosticR4="fca4cca51d816ac4650cdf2677b98ff3f43765464ba1a3ee9771bb64dbcf3b98";
    internal const string ReleaseR3="b39c3a6995e52143f9eb14985f8863b2d49186499923175d57720e931f48f322";
    public static string Caption(string digest,System.Version v){return CaptionLine(digest,v).Text;}
    static UiLine CaptionLine(string digest,System.Version v){
        if(digest==TrialR6)return L.M("v0.8.2-r6 単一画面試験","v0.8.2-r6 single screen test","v0.8.2-r6 Einzelbildschirmtest");
        if(digest==DiagnosticR5)return L.M("v0.8.2-r5 表示診断","v0.8.2-r5 display test","v0.8.2-r5 Anzeigetest");
        if(digest==DiagnosticR4)return L.M("v0.8.2-r4 表示診断","v0.8.2-r4 display test","v0.8.2-r4 Anzeigetest");
        if(digest==ReleaseR3)return "v0.8.2-r3";
        return "v"+v;
    }
    public static System.Version KnownVersion(string digest){
        switch(digest){
            case TrialR6:return new System.Version(0,8,2,6);
            case DiagnosticR5:return new System.Version(0,8,2,5);
            case DiagnosticR4:return new System.Version(0,8,2,4);
            case "f9f7095636c7e15db7c753d3ec7d721713cd5cc6758b0899b19326609693911b":return new System.Version(0,7,29);
            case "a71a184c25af60de914d0a0711e9de64846ae54133ffac407f5afec76cca264d":return new System.Version(0,8,0);
            case "4e6cdbdcd0f90689acf77b46465fc83e45ad4302a3a5cb09a6c91fc9fd260364":
            case "cef95da31b33a133a071e90b5af8f0343c7c17c8e7edb631d51203a5c7998c38":
            case "60d99618f8be666a8f5d960b413cb3f21144759a462aa6ea047caa73fdfa0bd5":return new System.Version(0,8,1);
            case "b39c3a6995e52143f9eb14985f8863b2d49186499923175d57720e931f48f322":
            case "ea7a00dd2b2f03d4ecf04b7882efa13cd66f2bd57046ef6a947d10b9144c035a":
            case "b9e75b977a1ae710aed0dc0e87ead9fdde442652520d6580e6a38a59fa66ea06":return new System.Version(0,8,2);
            default:return null;
        }
    }
    public Package(Files files,string source,string version=""){
        Files=files;Source=source;label=version;
        Data.Require(files.Count>=3&&files.Count<=MaxFiles&&files.Keys.All(SafeFile)&&
            files.All(e=>e.Value.Length>0&&e.Value.Length<=Limit(e.Key))&&files.Values.Sum(b=>b.Length)<=MaxSize,L.M("アプリの構成が不正です。","Invalid app structure.","Ungültige App-Struktur."));
        var manifests=files.Keys.Where(n=>n.EndsWith(".manifest",StringComparison.Ordinal)).ToArray();
        Data.Require(manifests.Length==1,L.M("1 フォルダーに 1 つの .manifest が必要です。","Exactly one .manifest per folder required.","Eine .manifest pro Ordner erforderlich."));
        var m=Data.Xml(files[manifests[0]]);
        Id=(string)m.Element("name");
        Data.Require(m.Name=="plugin"&&SafeId(Id)&&manifests[0]==Id+".manifest"&&
            m.Elements("name").Count()==1&&(string)m.Elements("type").Single()=="App"&&
            (string)m.Elements("file").Single()=="{pluginDir}/"+Id,L.M("RHMI のアプリ ID または登録形式が不正です。","Invalid RHMI app ID or registration.","Ungültige RHMI-App-ID oder Registrierung."));
        Data.Require(Id!="ID6LibraryLab"&&!(Id.StartsWith("ID6Full",StringComparison.Ordinal)&&workers.ContainsKey(Id.Substring(7))),
            L.M("共通の全画面ランタイムが必要です。この版では単独導入できません。","Shared fullscreen runtime required. Standalone installation unavailable.","Gemeinsame Vollbildlaufzeit erforderlich. Einzelinstallation nicht möglich."));
        var cfg=m.Elements("config").Single();
        Data.Require(m.Elements().Count()==4&&cfg.Elements().All(e=>e.Name=="autoStart"||e.Name=="dependencies"||e.Name=="parameters")&&
            cfg.Elements("autoStart").Count()<=1,L.M("未対応の登録項目があります。","Unsupported registration entry.","Nicht unterstützter Registrierungseintrag."));
        var dep=cfg.Elements("dependencies").Single().Elements().Single();
        int connector;
        Data.Require(dep.Name=="pluginAppConnector"&&(string)dep.Elements("type").Single()=="Etch"&&
            m.Descendants("pluginAppConnector").Count()==1&&dep.Elements().All(e=>e.Name=="id"||e.Name=="type"||e.Name=="asyncCallbacks"),
            L.M("Etch コネクターが 1 件必要です。","Exactly one Etch connector required.","Genau ein Etch-Konnektor erforderlich."));
        var value=(string)dep.Elements("id").Single();
        Data.Require(Int32.TryParse(value,out connector)&&connector>=1&&connector<=255&&value==connector.ToString(),L.M("登録番号が不正です。","Invalid registration number.","Ungültige Registrierungsnummer."));
        Connector=connector;
        var param=cfg.Elements("parameters").Single();
        string xml=Id+".xml",images=Id+"_ALL_Images.zip";
        Data.Require((string)param.Elements("DescFile").Single()=="{pluginDir}/"+xml&&
            param.Elements().All(e=>e.Name=="DescFile"||e.Name=="ImageDBFile")&&files.ContainsKey(xml)&&files.ContainsKey(Plugin),
            L.M("同じフォルダーに ","In the same folder, ","Im selben Ordner sind ")+xml+L.M(" と "," and "," und ")+Plugin+L.M(" が必要です。"," are required."," erforderlich."));
        var desc=Data.Xml(files[xml]);
        var app=desc.Elements("pluginApp").Single();
        Title=(string)app.Attribute("text");
        Data.Require(desc.Name=="pluginApps"&&(string)app.Attribute("applicationType")=="VehicleInformation"&&
            !String.IsNullOrWhiteSpace(Title)&&Title.Length<=64&&!Regex.IsMatch(Title,@"[\p{C}\p{Zl}\p{Zp}]")&&app.Element("entryButton")!=null,
            L.M("車両情報メニューに登録できるアプリの記述が必要です。","A vehicle information menu entry is required.","Eintrag im Fahrzeuginformationsmenü erforderlich."));
        var expected=new HashSet<string>{manifests[0],xml,Plugin};
        if(param.Element("ImageDBFile")!=null||NeedsGateway){
            Data.Require((string)param.Elements("ImageDBFile").SingleOrDefault()=="{pluginDir}/"+images&&files.ContainsKey(images),L.M("画像ファイルが不足しています ","Missing images ","Fehlende Bilder ")+images);
            Images(files[images]);expected.Add(images);
        }
        if(Id==Data.Name){Data.Validate(files);expected.Add(Data.Screen);}
        if(NeedsGateway){
            foreach(var name in workers[Id].Split(' '))expected.Add(name);
            if(files.ContainsKey(Gateway)){
                CheckGateway(Data.Utf8.GetString(files[Gateway]).TrimEnd('\r','\n'));expected.Add(Gateway);
            }
        }else if(Id!=Data.Name){
            foreach(var name in files.Keys.Where(n=>n.EndsWith("-qnx",StringComparison.Ordinal)))expected.Add(name);
        }
        Data.Require(expected.SetEquals(files.Keys),L.M("不足または対象外のファイルがあります ","Missing or unsupported files ","Fehlende oder ungeeignete Dateien ")+String.Join(", ",expected.Except(files.Keys).Concat(files.Keys.Except(expected))));
        foreach(string n in expected.Where(n=>n==Plugin||n==Data.Screen||n.EndsWith("-qnx",StringComparison.Ordinal))){
            var elf=new Elf(files[n],n==Plugin?3:2);
            Data.Require(elf.Imports.Count>0&&(n!=Plugin||elf.Exports.Contains("pluginAppInfo"))&&
                (n!=Data.Screen||elf.Exports.Contains("kdMain")),L.M("起動シンボルがありません ","Missing startup symbol ","Startsymbol fehlt ")+n);
            Data.Require(elf.Libraries.Count>0&&elf.Libraries.All(l=>allowedLibs.Contains(l))&&
                (n!=Plugin||elf.Libraries.Contains("libAppFramework.A.so")&&elf.Libraries.Contains("libCoreFramework.A.so")),
                L.M("非対応のライブラリ構成です ","Unsupported libraries ","Nicht unterstützte Bibliotheken ")+n);
            Binaries.Add(n,elf);
        }
        Digest=Data.Fingerprint(files);
        if(Id==Data.Name)SignedVersion=SignedRelease.Verify(files);
        else if(IsDid)SignedVersion=SignedRelease.Verify(files,true);
        VerifiedVersion=SignedVersion??(IsDid?DidVersion():KnownVersion(Digest));
    }
    static void CheckGateway(string address){
        System.Net.IPAddress ip;
        Data.Require(System.Net.IPAddress.TryParse(address,out ip)&&ip.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork&&
             ip.ToString()==address&&!System.Net.IPAddress.IsLoopback(ip)&&ip.GetAddressBytes()[0]>0&&ip.GetAddressBytes()[0]<224,
             L.M("選択したアプリに必要なゲートウェイ IPv4 を確認してください。","Check the app gateway IPv4 address.","IPv4 des App-Gateways prüfen."));
    }
    public Package WithGateway(string address){
        if(!NeedsGateway)return this;
        CheckGateway(address);
        var files=new Files(Files);
        files[Gateway]=Data.Utf8.GetBytes(address+"\n");
        return new Package(files,Source,Version);
    }
    public void CheckTarget(string id){
        Data.Require(Id==id,L.M("別のアプリのファイルです。","File belongs to another app.","Datei gehört zu anderer App."));
    }
}
}
