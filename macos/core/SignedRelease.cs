// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace SupraInstaller {
using Files=Dictionary<string,byte[]>;

static class SignedRelease {
    // Preserve the original four runtime files, including metadata in snapshots.
    internal const string Marker="SLQNX1:";
    internal const string Prefix="\n<!--"+Marker;
    internal static Version Parse(string number){
        Version v;
        Data.Require(Version.TryParse(number,out v)&&v.ToString()==number&&
            v.Major<=255&&v.Minor<=255&&v.Build<=255&&v.Revision>0&&
            (v>new Version(0,8,2,6)||(v.Major==0&&v.Minor==8&&v.Build==1&&v.Revision>=7)),
            L.M("署名版の版番号が不正です。","Invalid signed version.","Ungültige signierte Version."));
        return v;
    }
    internal static byte[] Message(Version v,string digest){
        return Data.Utf8.GetBytes("SUPRA-LIVE-QNX-V1|ID6FullSupraLive|243|NBTevo_T22181I|1280x480|"+v+"|"+digest);
    }
    // DCQNX1 matches the revision field understood by the DID USB updater.
    internal const string DidMarker="DCQNX1:", DidPrefix="\n<!--"+DidMarker;
    internal const string DidManifest=Package.DidId+".manifest";
    internal static Version ParseDid(string number){
        Version v;
        Data.Require(Version.TryParse(number,out v)&&v.ToString()==number&&
            v.Major<=255&&v.Minor<=255&&v.Build<=255&&v.Revision>0&&v.Revision<=65535&&
            v>new Version(0,4,6),L.M("DID Check の署名版番号が不正です。","Invalid DID Check signed version.","Ungültige signierte DID Check-Version."));
        return v;
    }
    internal static byte[] DidMessage(Version v,string digest){
        return Data.Utf8.GetBytes("SUPRA-DID-CHECK-QNX-V1|ID6DIDCheck|244|NBTevo_T22181I|1280x480|"+v+"|"+digest);
    }
    internal static void CheckDid(Files files,Version v){
        const string worker="did-worker-qnx", xml=Package.DidId+".xml";
        Data.Require(files.Count==4&&files.ContainsKey(worker)&&files.ContainsKey(xml)&&
            files.ContainsKey("lib"+Package.DidId+".so")&&files[DidManifest].Length<=4096,
            L.M("DID Check の署名対象は指定の4ファイルです。","DID Check requires four specified signed files.","DID Check erfordert vier vorgegebene signierte Dateien."));
        string number=v.ToString(3);
        Data.Require(
            System.Text.Encoding.ASCII.GetString(files[worker]).Contains("SDIDC-RELEASE-"+number+"\0"),
            L.M("DID Check のアプリ内の版が署名対象と一致しません。","DID Check internal version differs from signed version.","Interne DID Check-Version weicht von Signatur ab."));
    }
    internal static Version Verify(Files files,bool did=false){
        string name=did?"DID Check":"Supra Live", manifest=did?DidManifest:Data.Manifest;
        string marker=did?DidMarker:Marker;
        var text=Data.Utf8.GetString(files[manifest]);
        Data.Require(!text.Contains(did?Marker:DidMarker),name+L.M(" の署名種別が異なります。"," signature type mismatch."," Signaturtyp stimmt nicht überein."));
        int offset=text.IndexOf(marker,StringComparison.Ordinal);
        if(offset<0)return null;
        var m=Regex.Match(text,@"\n<!--"+Regex.Escape(marker)+@"([0-9.]{7,22}):([A-Za-z0-9+/]{512})-->\z",RegexOptions.CultureInvariant);
        Data.Require(m.Success&&m.Index+"\n<!--".Length==offset,name+L.M(" の署名欄が不正です。"," invalid signature field."," Signaturfeld ungültig."));
        var version=did?ParseDid(m.Groups[1].Value):Parse(m.Groups[1].Value);
        var original=new Files(files);
        original[manifest]=Data.Utf8.GetBytes(text.Substring(0,m.Index));
        Data.Xml(original[manifest]);
        string digest=Data.Fingerprint(original);
        var message=did?DidMessage(version,digest):Message(version,digest);
        using(var rsa=RSA.Create()){
            rsa.ImportParameters(ReleaseKey.Parameters);
            Data.Require(rsa.VerifyData(message,
                Convert.FromBase64String(m.Groups[2].Value),HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1),
                name+L.M(" の署名が一致しません。配布元の ZIP を確認してください。"," signature mismatch. Check the original ZIP."," Signatur stimmt nicht überein. Original-ZIP prüfen."));
        }
        if(did)CheckDid(files,version);
        return version;
    }
}
}
