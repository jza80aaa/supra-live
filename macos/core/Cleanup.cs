// SPDX-License-Identifier: MPL-2.0
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
namespace SupraInstaller {
using Files=System.Collections.Generic.Dictionary<string,byte[]>;
sealed partial class Target {
    // Only the transaction created by this invocation is eligible. Never
    // enumerate other sessions, follow links or recursively remove a tree.
    void CleanFlat(string tx,string child,Files expected,bool verify,bool helperReady=true){
        Data.Require(Regex.IsMatch(tx,"^"+Regex.Escape(Root)+"/SupraLive-[0-9a-f]{16}$")&&
            (child==""||child=="new"||child=="previous"||child=="failed")&&
            expected.Count>0&&expected.Keys.All(Package.SafeFile),L.M("作業場所を確認できません。","Cannot verify workspace.","Arbeitsordner nicht prüfbar."));
        string dir=tx+(child==""?"":"/"+child);
        string guard=BaseCheck+" && test -d "+tx+" && test ! -L "+tx+" && test -d "+dir+" && test ! -L "+dir;
        string names=String.Join(" ",expected.Keys.OrderBy(n=>n,StringComparer.Ordinal));
        // Validate the full inventory before removing the first owned file.
        string prefix=guard+" && cd "+dir+" || exit 3; ";
        string inventory="for f in * .[!.]* ..?*; do test ! -L \"$f\" || exit 4; test -e \"$f\" || continue; "+
            "test -f \"$f\" || exit 5; case \"$f\" in "+names.Replace(" ","|")+") ;; *) exit 6;; esac; done; ";
        string inspect=prefix+inventory+"echo checked";
        Data.Require(Text(inspect)=="checked",L.M("作業フォルダーの構成が異なります。","Unexpected workspace structure.","Unerwartete Ordnerstruktur."));
        if(verify)foreach(var f in expected){
            byte[] b=Run(prefix+"test ! -L "+f.Key+" && cat "+f.Key,null,f.Value.Length+1);
            Data.Require(Data.Hash(b)==Data.Hash(f.Value),L.M("旧版がバックアップと一致しないため残しました。","Old version differs from backup and has been retained.","Alte Version weicht von Sicherung ab und bleibt erhalten."));
        }
        // Never execute a helper that failed upload, readback or startup.
        Data.Require(helperReady||child=="",L.M("補助ファイルを確認できません。","Cannot verify helper.","Hilfsdatei nicht prüfbar."));
        string operation=helperReady?tx+"/fileops clean "+dir+" "+names:
            "rm -f "+tx+"/fileops && rmdir "+tx;
        string remove=prefix+inventory+"cd "+Root+" && "+operation+
            " && test ! -e "+dir+" && test ! -L "+dir+" && echo cleaned";
        Data.Require(Text(remove)=="cleaned",L.M("作業フォルダーの消去を確認できません。","Workspace removal unconfirmed.","Entfernen des Arbeitsordners nicht bestätigt."));
    }

    // An empty shared Plugins folder belongs to the factory unless a protected
    // PC receipt proves this installer created that same directory.
    string ParentReceipt {get{return Path.Combine(folder,"Plugins-"+Data.Id(remote.Identity)+".owner");}}
    string ParentToken(string ops){
        string id=Text(BaseCheck+" && "+ops+" token").Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        Data.Require(id!=null&&Regex.IsMatch(id,"^[1-9][0-9]*$"),L.M("共有フォルダーの識別に失敗しました。","Shared folder unidentified.","Gemeinsamer Ordner nicht erkannt."));
        return remote.Identity+"|"+Plugins+"|"+id;
    }
    void RememberParent(string ops){
        byte[] proof=ProtectedData.Protect(Data.Utf8.GetBytes(ParentToken(ops)),null,DataProtectionScope.CurrentUser);
        File.WriteAllBytes(ParentReceipt,proof);
    }
    void RestoreParent(bool created,string ops){
        if(!created){
            if(!File.Exists(ParentReceipt)){log(L.M("所有記録のない共有フォルダーは保持します。","Shared folder retained. No ownership record.","Gemeinsamer Ordner bleibt ohne Eigentumsnachweis erhalten."));return;}
            string token;
            try{token=Data.Utf8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(ParentReceipt),null,DataProtectionScope.CurrentUser));}
            catch(CryptographicException){log(L.M("所有記録を確認できないため共有フォルダーを保持します。","Shared folder retained. Ownership unverified.","Gemeinsamer Ordner bleibt erhalten. Eigentümer unbestätigt."));return;}
            if(token!=ParentToken(ops)){log(L.M("共有フォルダーが変更されているため保持します。","Shared folder changed and was retained.","Gemeinsamer Ordner geändert und beibehalten."));return;}
        }
        string result=Text(BaseCheck+" && cd "+Plugins+" || exit 3; "+
            "for f in * .[!.]* ..?*; do if test -e \"$f\" || test -L \"$f\"; then echo shared; exit 0; fi; done; "+
            "cd "+Root+" && "+ops+" clean "+Plugins+" && test ! -e "+Plugins+" && echo empty");
        Data.Require(result=="shared"||result=="empty",L.M("共有フォルダーの状態が不明です。","Shared folder state unknown.","Zustand des gemeinsamen Ordners unbekannt."));
        if(result=="empty"){
            log(L.M("新規作成した空の Plugins を削除しました。","Removed newly created empty Plugins folder.","Neu angelegten leeren Plugins-Ordner entfernt."));
            if(File.Exists(ParentReceipt))File.Delete(ParentReceipt);
        }
    }
}
}
