// SPDX-License-Identifier: MPL-2.0
// ID5 layout, connector inventory, and shared lock follow iDriveDeck v0.7.19.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
#if NET
using System.Text.Json;
#else
using System.Web.Script.Serialization;
#endif
namespace SupraInstaller {
using Files=Dictionary<string,byte[]>;
enum Operation { Inspect,Snapshot,Install,Restore,Remove,Upgrade,Deploy }
sealed partial class Target {
    const string Root="/var/opt/hmi/data/ID5",Plugins=Root+"/Plugins";
    readonly Package app;
    string Live {get{return Plugins+"/"+app.Id;}}
    const string Lock=Root+"/GaugeDeck-install-lock";
    const string Control="LD_LIBRARY_PATH=/opt/sys/lib:/lib:/usr/lib /opt/sys/bin/LayerManagerControl";
    const string BaseCheck="test -d "+Root+" && test ! -L "+Root+" && test ! -L "+Plugins+" && { test ! -e "+Plugins+" || test -d "+Plugins+"; }";
    readonly IRemote remote;
    readonly Action<UiLine> log;
    readonly string folder;
    readonly string profileData;
    bool split,experimental;
    string firmware,displaySize;
    internal static string TrialWarning {get{return TrialLine.Text;}}
    static UiLine TrialLine {get{return L.M("NBTevo_T22181I 開発試験用です。純正フレームワークは既知の互換性リストにありません。関数名の一致だけでは内部構造の互換性は保証されません。純正画面が起動しなくなる可能性があります。","NBTevo_T22181I test build. Factory frameworks are not on the compatibility list. Matching function names do not guarantee internal compatibility. The factory interface may fail to start.","Testversion für NBTevo_T22181I. Die Werksframeworks fehlen in der Kompatibilitätsliste. Gleiche Funktionsnamen garantieren keine interne Kompatibilität. Die Werksoberfläche startet möglicherweise nicht.");}}
    internal static bool TrialMatch(string version,string size,string digest,Dictionary<string,string> hashes){
        return TrialPlatform(version,size,hashes)&&
            (digest==Package.TrialR6||digest==Package.DiagnosticR5||digest==Package.DiagnosticR4||digest=="4e6cdbdcd0f90689acf77b46465fc83e45ad4302a3a5cb09a6c91fc9fd260364"||
             digest=="b39c3a6995e52143f9eb14985f8863b2d49186499923175d57720e931f48f322");
    }
    internal static bool TrialPackage(string version,string size,Package pkg,Dictionary<string,string> hashes){
        if(pkg.IsDid)return pkg.VerifiedVersion!=null&&TrialPlatform(version,size,hashes);
        return pkg.Id==Data.Name&&pkg.Connector==243&&(pkg.SignedVersion!=null?
            TrialPlatform(version,size,hashes):TrialMatch(version,size,pkg.Digest,hashes));
    }
    static bool TrialPlatform(string version,string size,Dictionary<string,string> hashes){
        string a,c,s;
        return version=="NBTevo_T22181I"&&size=="1280x480"&&
            hashes.TryGetValue("libAppFramework.A.so",out a)&&a=="48e2aa1f6abbee26de5d46fc037ad62c01edbbae6b26c7b187625d66a00ec429"&&
            hashes.TryGetValue("libCoreFramework.A.so",out c)&&c=="f8beae57b84b189c9a8922e24a973933b360a064e2b3e59c801e98a8e7493caa"&&
            hashes.TryGetValue("libstdc++.so.6",out s)&&s=="57a95b3afd5df1d78e7f9fa9c96666501c540bfd04dd156a8dd14ae49d443f3c";
    }
    string info="";
    public Target(IRemote r,string backupDir,Action<string> output,string profiles,Package selected,Action<UiLine> display=null) {
        remote=r;folder=backupDir;log=display??(line=>output(line.Text));
        if(selected==null)throw new ArgumentNullException("selected");
        app=selected;
        profileData=profiles??Data.Utf8.GetString(Data.Embedded("profiles.json"));
    }
    byte[] Run(string cmd,byte[] input=null,int max=4096) {
        if(split)cmd="on -f hu-omap /bin/sh -c '"+cmd.Replace("'","'\\''")+"'";
        return remote.Run(cmd,input,max);
    }
    string Text(string cmd,int max=4096){return Data.Utf8.GetString(Run(cmd,null,max)).Trim();}
    byte[] Fetch(string path,int max){return Run("cat "+path,null,max);}
    void Describe(UiLine text){info+=text.Text+"\n";log(text);}
    void Identify(){
        string uname=Text("uname -a");
        if(Regex.IsMatch(uname,@"^QNX\s+hu-jacinto\s+")){
            split=true;
            uname=Text("uname -a");
        }
        Data.Require(Regex.IsMatch(uname,@"^QNX\s+hu-omap\s+6\.5\.0\s+.*\barmle$"),L.M("対象の QNX 6.5.0 ARM / hu-omap を確認できません。","Cannot verify QNX 6.5.0 ARM / hu-omap.","QNX 6.5.0 ARM / hu-omap nicht bestätigt."));
        Data.Require(Text(BaseCheck+" && echo OK")=="OK",L.M("ID5 の配置を確認できません。","Cannot verify the ID5 layout.","ID5-Struktur nicht bestätigt."));
        string version=Text("if test -r /opt/sys/etc/nbt_version.txt; then cat /opt/sys/etc/nbt_version.txt; fi");
        var m=Regex.Match(version,@"(?i)\bNBTevo[_ ]+([a-z][0-9]{5}[a-z])\b");
        firmware=m.Success?"NBTevo_"+m.Groups[1].Value.ToUpperInvariant():L.T("版番号不明","Unknown version","Version unbekannt");
        Describe(firmware+" / QNX 6.5 ARM / "+(split?"hu-jacinto → hu-omap":"hu-omap"));
    }
    Package CheckIdentity(Files files){
        var current=new Package(files,L.T("車載機 / 復元","Head unit / restore","Headunit / Wiederherstellung"));
        current.CheckTarget(app.Id);
        Data.Require(current.Connector==app.Connector&&current.Title==app.Title,
            L.M("同じ ID で登録番号または表示名が異なります。上書きせず停止しました。","Same ID with a different registration or name. No overwrite.","Gleiche ID mit anderer Registrierung oder anderem Namen. Nicht überschrieben."));
        return current;
    }
    Files ReadCurrent(){
        string output=Text("d="+Live+"; test ! -L \"$d\" || exit 2; if test -d \"$d\"; then echo installed; "+
            "for f in \"$d\"/* \"$d\"/.[!.]* \"$d\"/..?*; do test ! -L \"$f\" || exit 3; test -e \"$f\" || continue; "+
            "test -f \"$f\" || exit 4; case \"$f\" in *[!a-zA-Z0-9_./-]*) exit 6;; esac; echo \"$f\"; done; elif test ! -e \"$d\"; then echo absent; else exit 5; fi");
        if(output=="absent")return new Files();
        var entries=output.Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
        Data.Require(entries[0]=="installed"&&entries.Skip(1).All(n=>n.StartsWith(Live+"/",StringComparison.Ordinal)),
            L.M("既存のアプリフォルダーが想定外です。上書きせず停止しました。","Unexpected app folder. No overwrite.","Unerwarteter App-Ordner. Nicht überschrieben."));
        var current=Package.ReadFiles(entries.Skip(1).Select(p=>p.Substring(Live.Length+1)),(n,max)=>Fetch(Live+"/"+n,max));
        CheckIdentity(current);
        return current;
    }
    void CheckConnectors(){
        string list=Text("if test -d "+Plugins+"; then find "+Plugins+" -name '*.manifest'; fi",65536);
        int count=0;
        foreach(var path in list.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries)){
            Data.Require(Regex.IsMatch(path,"^"+Plugins+@"/[A-Za-z0-9_./-]+\.manifest$")&&!path.Contains(".."),L.M("登録パスが想定外です。","Unexpected registration path.","Unerwarteter Registrierungspfad."));
            if(path==Live+"/"+app.Id+".manifest")continue;
            var doc=Data.Xml(Run("test -f "+path+" && test ! -L "+path+" && cat "+path,null,256*1024));
            Data.Require(!String.Equals((string)doc.Element("name"),app.Id,StringComparison.OrdinalIgnoreCase),L.M("別の場所に同名のアプリがあります。","Another app with this name exists elsewhere.","Gleichnamige App an anderem Ort vorhanden."));
            foreach(var node in doc.Descendants("pluginAppConnector")){
                int id;
                Data.Require(Int32.TryParse((string)node.Element("id"),out id)&&id!=app.Connector,L.M("登録番号が不明、または ","Unknown registration or ID ","Unbekannte Registrierung oder ID ")+app.Connector+L.M(" が使用中です。"," is in use."," ist belegt."));
            }
            count++;
        }
        log(L.M("登録情報 ","Registrations ","Registrierungen ")+count+L.M(" 件を確認。"," checked."," geprüft.")+app.Connector+L.M(" の重複なし。"," is unique."," ist eindeutig."));
    }
    void CheckDisplay(){
        string result=Text(Control+" get screen 0",16384);
        var m=Regex.Match(result,@"(?i)resolution:\s*x\s*=\s*([0-9]+),\s*y\s*=\s*([0-9]+)");
        var size=m.Groups[1].Value+"x"+m.Groups[2].Value;
        Data.Require(new[]{"1280x480","1440x540","1920x720","800x480","960x480"}.Contains(size),L.M("画面サイズを確認できません。","Unknown display size.","Bildschirmgröße unbekannt."));
        if(app.IsDid)Data.Require(size=="1280x480",L.M("DID Check の対象は 1280x480 です。検出 ","DID Check requires 1280x480. Found ","DID Check benötigt 1280x480. Erkannt ")+size);
        if(app.Id!=Data.Name&&!app.IsDid){
            Data.Require(size!="800x480"&&size!="960x480",L.M("専用の小型画面レイアウトが必要です。検出 ","A compact layout is required. Found ","Kompaktlayout erforderlich. Erkannt ")+size);
            if(app.Id=="BEAMer"||app.Id=="RoadJet")
                Data.Require(size=="1280x480",app.Id+L.M(" は 1280x480 専用です。検出 "," requires 1280x480. Found "," benötigt 1280x480. Erkannt ")+size);
            Describe(L.M("画面 ","Display ","Anzeige ")+size+L.M(" / 標準レイアウト"," / standard layout"," / Standardlayout"));return;
        }
        if(experimental)Data.Require(size==displaySize,L.M("照合後に画面サイズが変わりました。","Display size changed after verification.","Bildschirmgröße nach Prüfung geändert."));
        displaySize=size;
        CheckInactive();
        Describe(L.M("画面 ","Display ","Anzeige ")+size+L.M(" / サーフェス 1291 の使用なし"," / surface 1291 free"," / Fläche 1291 frei"));
    }
    byte[] Library(string lib){
        var paths=lib.Contains("Framework")?new[]{"/opt/hmi/ID5/lib","/opt/hmi/lib"}:
            new[]{"/opt/hmi/lib","/opt/sys/lib","/lib","/usr/lib","/boot/lib","/proc/boot","/opt/hmi/ID5/lib"};
        string command="for p in "+String.Join(" ",paths.Select(p=>p+"/"+lib))+"; do if test -r \"$p\"; then cat \"$p\"; exit $?; fi; done; exit 7";
        try {return Run(command,null,24<<20);}
        catch(Exception ex){throw UiLine.IO(lib+L.M(" を確認できません。"," could not be verified. "," nicht prüfbar. ")+UiLine.Error(ex));}
    }
    void CheckLibraries(Package next){
        string[] hmi={"libAppFramework.A.so","libCoreFramework.A.so"};
        var all=new Dictionary<string,Elf>();var hashes=new Dictionary<string,string>();
        var failures=new List<string>();
        foreach(string name in next.Binaries.Values.SelectMany(b=>b.Libraries).Union(new[]{"libc.so.3"})){
            log(L.M("車載ライブラリを読み取り中 ","Reading library ","Lese Bibliothek ")+name);
            var data=Library(name);
            hashes[name]=Data.Hash(data);
            Describe(name+"  "+hashes[name]+"  "+data.Length+" B");
            try{
                var parsed=new Elf(data,3,true);
                Data.Require(parsed.Exports.Count>0,L.M("公開シンボルがありません。","No exported symbols.","Keine exportierten Symbole."));
                all.Add(name,parsed);
                log(name+"  "+parsed.SymbolSource+L.M("  公開 ","  exports ","  Exporte ")+parsed.Exports.Count+L.M(" 件","",""));
            }catch(Exception ex){
                if(!(ex is InvalidDataException||ex is OverflowException))throw;
                string hint=data.Length<52?"":" / shnum="+BitConverter.ToUInt16(data,48)+" phnum="+BitConverter.ToUInt16(data,44);
                log(name+L.M(" 照合不可 "," verification failed "," Prüfung fehlgeschlagen ")+UiLine.Error(ex)+hint);
                failures.Add(name);
            }
        }
#if NET
        string[] match;
        using(var doc=JsonDocument.Parse(profileData)){
            match=doc.RootElement.EnumerateObject().Where(p=>!p.Value.TryGetProperty("capture_only",out _) &&
                p.Value.GetProperty("app").GetString()==hashes[hmi[0]] &&
                p.Value.GetProperty("core").GetString()==hashes[hmi[1]]).Select(p=>p.Name).ToArray();
        }
#else
        var profiles=new JavaScriptSerializer().Deserialize<Dictionary<string,Dictionary<string,object>>>(profileData);
        var match=profiles.Where(p=>!p.Value.ContainsKey("capture_only")&&(string)p.Value["app"]==hashes[hmi[0]]&&
            (string)p.Value["core"]==hashes[hmi[1]]).Select(p=>p.Key).ToArray();
#endif
        Describe(match.Length==0?L.M("iDriveDeck 既知の組合せに一致しません。","No known iDriveDeck match.","Kein bekanntes iDriveDeck-Profil."):L.M("iDriveDeck 比較用プロファイル ","iDriveDeck reference profile ","iDriveDeck-Referenzprofil ")+String.Join(", ",match));
        bool trial=match.Length==0&&TrialPackage(firmware,displaySize,next,hashes);
        if(next.IsDid){
            if(match.Length>0)log(L.M("DID Check / 純正フレームワークは登録済みです。","DID Check / Known factory framework.","DID Check / Werksframework bekannt."));
            else if(trial)log(L.M("DID Check / 配布物、T22181I、1280x480、純正ライブラリ3件が一致。試験導入の確認が必要です。","DID Check / Package, T22181I, 1280x480 and three factory libraries match. Confirm test installation.","DID Check / Paket, T22181I, 1280x480 und drei Werksbibliotheken stimmen überein. Testinstallation bestätigen."));
            else log(L.M("DID Check / 試験条件不一致　","DID Check / Test requirements not met. ","DID Check / Testbedingungen nicht erfüllt. ")+(next.VerifiedVersion==null?L.M("配布ファイル未登録","Unregistered package","Paket nicht registriert"):firmware+" / "+displaySize+L.M(" / 純正ライブラリの照合を確認してください。"," / Check factory libraries."," / Werksbibliotheken prüfen.")));
        }
        if(trial)Describe(TrialLine);
        Data.Require(failures.Count==0,L.M("動的シンボルを確認できません。対象 ","Cannot verify dynamic symbols for ","Dynamische Symbole nicht prüfbar für ")+String.Join(", ",failures));
        foreach(var name in next.Binaries.Keys) {
            var elf=next.Binaries[name];
            var libs=elf.Libraries.Union(new[]{"libc.so.3"}).ToArray();
            var missing=elf.Imports.Where(sym=>!libs.Any(lib=>all[lib].Exports.Contains(sym))).ToArray();
            Data.Require(missing.Length==0,name+L.M(" で必要な関数が不足 "," missing functions "," fehlende Funktionen ")+missing.Length+L.M(" 件 ","  ","  ")+String.Join(", ",missing.Take(8)));
            log(name+L.M(" の外部参照 "," external references "," externe Verweise ")+elf.Imports.Count+L.M(" 件を照合。"," verified."," geprüft."));
        }
        VerifyHelper(all["libc.so.3"]);
        experimental=trial;
        Data.Require(match.Length>0||trial,L.M("純正フレームワークの組合せが未確認です。導入を保留しました。","Unknown factory framework combination. Installation suspended.","Unbekannte Framework-Kombination. Installation angehalten."));
    }
    void VerifyHelper(Elf libc){
        var helper=new Elf(Data.Embedded("fileops"),2);
        var missing=helper.Imports.Except(libc.Exports).ToArray();
        Data.Require(helper.Libraries.SetEquals(new[]{"libc.so.3"})&&missing.Length==0,
            L.M("車載作業用の関数が不足 ","Missing helper functions ","Fehlende Hilfsfunktionen ")+String.Join(", ",missing.Take(8)));
        log(L.M("作業用 fileops の外部参照 ","fileops external references ","fileops externe Verweise ")+helper.Imports.Count+L.M(" 件を照合。"," verified."," geprüft."));
    }
    void Space(Files next){
        var line=Text("LC_ALL=C df -kP "+Root).Split('\n').Last().Trim();
        var cols=Regex.Split(line,@"\s+");
        long free=0;
        Data.Require(cols.Length==6 && Int64.TryParse(cols[3],out free) && free>=(next.Values.Sum(b=>b.Length)+1023)/1024+2048,
            L.M("空き容量を確認できないか、作業領域が不足しています。","Free space unknown or insufficient.","Speicherplatz unbekannt oder unzureichend."));
        log(L.M("空き容量 ","Free space ","Freier Speicher ")+free+" KiB");
    }
    void Upload(string file,byte[] bytes) {
        Run("umask 022; set -C; cat > "+file,bytes);
        Data.Require(Data.Hash(Fetch(file,bytes.Length+1))==Data.Hash(bytes),L.M("転送照合失敗 ","Transfer verification failed ","Übertragungsprüfung fehlgeschlagen ")+Path.GetFileName(file));
    }
    void Publish(Files old,Package package,bool uninstall,UsbCopy usb) {
        var next=package==null?new Files():package.Files;
        string tx=Root+"/SupraLive-"+Guid.NewGuid().ToString("N").Substring(0,16);
        string ops=tx+"/fileops", stage=tx+"/new", previous=tx+"/previous";
        bool acquired=false,uncertain=false;
        log(L.M("車載側の作業記録 ","Working directory record ","Arbeitsprotokoll ")+tx);
        Data.Require(Text(BaseCheck+" && test ! -e "+Lock+" && test ! -L "+Lock+" && umask 077 && mkdir "+tx+" && echo OK")=="OK",
            L.M("別の導入処理が進行中、または作業場所を確保できません。","Another installation is running or staging failed.","Installation läuft bereits oder Arbeitsbereich fehlt."));
        bool helperReady=false,staged=false,retired=false,failed=false,created=false,committed=false;
        try {
            log(L.M("一時ファイル fileops を転送・照合します。","Transferring and checking fileops.","fileops übertragen und prüfen."));
            Upload(ops,Data.Embedded("fileops"));
            log(L.M("fileops の起動を確認します。","Checking fileops startup.","Start von fileops prüfen."));
            Run("chmod 700 "+ops+" && "+ops+" check");
            helperReady=true;
            log(L.M("fileops 起動確認済み。","fileops started.","fileops gestartet."));
            if(next.Count>0) {
                Run("umask 022; mkdir "+stage);
                staged=true;
                foreach(string name in next.Keys){
                    log(L.M("転送・照合 ","Transferring and checking ","Übertragen und prüfen ")+name+"  "+next[name].Length+" B");
                    Upload(stage+"/"+name,next[name]);
                }
                foreach(string worker in package.Executables)Run("chmod 755 "+stage+"/"+worker);
            }
            log(L.M("転送後の状態確認とロック取得","Checking transfer and acquiring lock","Übertragung prüfen und Sperre setzen"));
            Run("mkdir "+Lock);
            acquired=true;
            Data.Require(Text(BaseCheck+" && echo OK")=="OK"&&Data.Equal(old,ReadCurrent()),L.M("バックアップ後に車載側の内容が変更されました。","Vehicle files changed after backup.","Fahrzeugdateien nach Sicherung geändert."));
            if(next.Count>0) {
                CheckConnectors(); CheckDisplay();
                if(Text("if test -d "+Plugins+"; then echo present; else echo absent; fi")=="absent"){
                    Run("umask 022; mkdir "+Plugins);
                    created=true;
                    RememberParent(ops);
                }
            }else {
                CheckInactive();
                if(uninstall)VerifyUsb(usb);
            }
            string move=ops+" move ";
            // Reverse a failed second rename on the device, independent of the SSH link.
            // Parse the whole group before either rename. An incomplete stdin
            // transfer must not run the first half of the update.
            string script="set -e\n{\ntrap '' HUP INT TERM\n";
            if(old.Count>0)script+=move+Live+" "+previous+"\n";
            if(next.Count>0)script+="if ! "+move+stage+" "+Live+"; then\n"+
                (old.Count>0?"  "+move+previous+" "+Live+" || exit 22\n":"")+"  echo reverted\n  exit 0\nfi\n";
            script+="echo committed\n}\n";
            log(L.M("車載ファイルを切り替えます。","Switching files.","Dateien werden ausgetauscht."));
            uncertain=true;
            string msg=Data.Utf8.GetString(Run("/bin/sh -s",Data.Utf8.GetBytes(script))).Trim();
            if(msg=="reverted" && Data.Equal(old,ReadCurrent())){
                uncertain=false;
                throw UiLine.IO(L.M("切替に失敗し、元の状態に戻りました。","Switch failed. Original state restored.","Austausch fehlgeschlagen. Ausgangszustand wiederhergestellt."));
            }
            Data.Require(msg=="committed",L.M("切替結果が不明です。","Switch result unknown.","Ergebnis des Austauschs unbekannt."));
            staged=false;
            try {
                Data.Require(Data.Equal(next,ReadCurrent()),L.M("公開後のハッシュが一致しません。","Final hash mismatch.","Abschließender Hash stimmt nicht überein."));
                if(package!=null)foreach(string worker in package.Executables)Run("test -x "+Live+"/"+worker);
            } catch {
                string rollback="set -e\n{\ntrap '' HUP INT TERM\n"+(next.Count>0?move+Live+" "+tx+"/failed\n":"")+
                    (old.Count>0?move+previous+" "+Live+"\n":"")+"}\n";
                Run("/bin/sh -s",Data.Utf8.GetBytes(rollback));
                Data.Require(Data.Equal(old,ReadCurrent()),L.M("自動復旧を確認できません。","Automatic recovery could not be confirmed.","Automatische Wiederherstellung nicht bestätigt."));
                failed=next.Count>0;
                uncertain=false;
                throw UiLine.IO(L.M("最終照合に失敗したため、変更前の状態に戻しました。","Final verification failed. Original state restored.","Abschlussprüfung fehlgeschlagen. Ausgangszustand wiederhergestellt."));
            }
            uncertain=false;
            committed=true;
            retired=old.Count>0;
        } finally {
            if(uncertain){
                log(L.M("切替結果が不明です。復旧用ファイルとロックを保持しました。再実行せず状態を確認してください。","Outcome unknown. Recovery files and lock retained. Check state before retrying.","Ergebnis unbekannt. Sicherungsdateien und Sperre bleiben erhalten. Zustand vor erneutem Versuch prüfen."));
            }else{
                try {
                    try {
                        if(staged)CleanFlat(tx,"new",next,false);
                        if(failed)CleanFlat(tx,"failed",next,false);
                        if(retired)CleanFlat(tx,"previous",old,true);
                        if(committed&&usb!=null)RemoveUsb(usb,ops);
                        if(acquired&&((committed&&next.Count==0&&old.Count>0)||(created&&!committed)))RestoreParent(created,ops);
                    } finally {
                        if(acquired)Run(ops+" unlock "+Lock);
                    }
                    CleanFlat(tx,"",new Files{{"fileops",null}},false,helperReady);
                    log(L.M("今回の車載作業フォルダーと補助ファイルの消去を確認しました。","Temporary workspace and helper files removed.","Arbeitsordner und Hilfsdateien entfernt."));
                } catch(Exception e){
                    log((committed?L.M("切替済み。","Files switched. ","Dateien ersetzt. "):L.M("アプリの切替なし。","No app switch. ","App unverändert. "))+L.M("後処理が完了していません。作業場所 ","Cleanup incomplete. Workspace ","Bereinigung unvollständig. Arbeitsbereich ")+tx);
                    throw UiLine.IO(L.M("残存ファイルを確認してください。","Check remaining files.","Verbleibende Dateien prüfen.")+UiLine.Error(e),e);
                }
            }
        }
    }
    public ReviewPlan Pending {get;private set;}
    internal static void RequireDeployable(Package package){
        Data.Require(package.CanDeploy,
            L.M("自動判定には署名済みの Supra Live・DID Check、または照合済みの DID Check v0.4.5／v0.4.6 が必要です。","Select signed Supra Live or DID Check, or verified DID Check v0.4.5 or v0.4.6.","Signiertes Supra Live oder DID Check oder geprüftes DID Check v0.4.5 oder v0.4.6 wählen."));
    }
    public void Execute(Operation op,string restoreFile,Func<string,bool> confirm) {
        experimental=false;
        bool autoSelect=op==Operation.Deploy;
        if(autoSelect)RequireDeployable(app);
        if(autoSelect||op==Operation.Install||op==Operation.Upgrade){
            app.RequireRelease();
            Data.Require(app.Digest==Data.Fingerprint(app.Files),L.M("選択後にアプリの内容が変わりました。","App changed after selection.","App nach Auswahl geändert."));
        }
        Identify();
        var old=ReadCurrent();
        var previous=old.Count==0?null:CheckIdentity(old);
        var current=previous==null?null:previous.VerifiedVersion;
        var incoming=app.VerifiedVersion;
        UiLine installed=previous==null?L.M("未導入","Not installed","Nicht installiert"):(current==null?L.M("版不明","Unknown version","Unbekannte Version"):previous.VersionLine)+"  "+previous.Digest.Substring(0,12);
        Describe(L.M("選択中 ","Selected ","Ausgewählt ")+app.SummaryLine+L.M("  /  車載側 ","  / Installed ","  / Installiert ")+installed);
        if(autoSelect){
            Data.Require(previous==null||current!=null,
                L.M("車載版を識別できないため、自動判定を中止しました。車載ファイルは変更していません。","Installed version unknown. Stopped without changes.","Installierte Version unbekannt. Ohne Änderungen angehalten."));
            if(Data.Equal(old,app.Files)){log(L.M("同じ内容が導入済みです。変更はありません。","Identical version installed. No changes.","Identische Version installiert. Keine Änderungen."));return;}
            op=previous==null?Operation.Install:Operation.Upgrade;
            log(op==Operation.Install?L.M("未導入のため新規インストールを確認します。","Ready to review a new installation.","Neuinstallation prüfen."):L.M("導入済みのためバージョンアップを確認します。","Ready to review an update.","Update prüfen."));
        }
        if(op==Operation.Install&&old.Count!=0){
            if(Data.Equal(old,app.Files)){log(L.M("同じ内容が導入済みです。変更はありません。","Identical version installed. No changes.","Identische Version installiert. Keine Änderungen."));return;}
            throw UiLine.IO(L.M("導入済みです。変更にはバージョンアップを選んでください。","Already installed. Update required.","Bereits installiert. Update erforderlich."));
        }
        if(op==Operation.Upgrade){
            Data.Require(old.Count!=0,L.M("未導入です。新規インストールを選んでください。","App is not installed.","App ist nicht installiert."));
            Data.Require(app.SignedVersion==null||incoming!=current||app.Digest==previous.Digest,
                L.M("同じ署名版番号で内容が異なります。更新を中止しました。","Same signed version with different contents. Update stopped.","Gleiche signierte Version mit anderem Inhalt. Update gestoppt."));
            Data.Require(current==null||incoming==null||incoming>=current,
                L.M("旧版への更新は中止しました。以前の状態に戻すにはバックアップから復元してください。","Downgrade blocked. Restore the previous state from a backup.","Downgrade blockiert. Vorherigen Stand aus Sicherung wiederherstellen."));
        }
        if(op==Operation.Snapshot) {
            Data.Require(Data.Equal(old,ReadCurrent()),L.M("読み取り中に状態が変化しました。バックアップを中止しました。","State changed during read. Backup stopped.","Zustand beim Lesen geändert. Sicherung gestoppt."));
            log(L.M("バックアップ保存・読戻し確認済み ","Backup saved and verified ","Sicherung gespeichert und geprüft ")+new Backup(remote.Identity,info,old,"manual",app.Id).Save(folder));
            return;
        }
        var next=op==Operation.Restore?Backup.Load(restoreFile,remote.Identity,app.Id).Files:op==Operation.Remove?new Files():app.Files;
        Package package=next.Count==0?null:CheckIdentity(next);
        if(package!=null){
            Data.Require(!package.NeedsGateway||next.ContainsKey(Package.Gateway),L.M("アプリ用ゲートウェイ IPv4 が必要です。","App gateway IPv4 required.","IPv4 für App-Gateway erforderlich."));
            CheckConnectors();CheckDisplay();CheckLibraries(package);
        }
        bool uninstall=op==Operation.Remove&&app.Id==Data.Name;
        if(package==null&&(old.Count>0||uninstall))CheckInactive();
        var usb=uninstall?ReadUsb():null;
        if(package==null)VerifyHelper(new Elf(Library("libc.so.3"),3,true));
        Space(next);
        Data.Require(Text("if test -w "+Root+" && test -x "+Root+"; then echo writable; else echo denied; fi")=="writable",
            L.M("ID5 に作業フォルダーを作成できる権限がありません。車載側の変更前に停止しました。","No write access to create an ID5 workspace. Nothing changed.","Keine Schreibrechte für ID5-Arbeitsordner. Keine Änderungen."));
        log(L.M("ID5 の書込権限を確認。後処理には同梱の fileops を使用します。","ID5 write access verified. Cleanup uses bundled fileops.","ID5-Schreibrechte geprüft. Bereinigung mit fileops."));
        if(op==Operation.Inspect) {
            log(L.M("静的照合完了。実車での読み込みと画面復帰は未検証です。","Static checks passed. Startup and display recovery untested.","Statische Prüfung bestanden. Start und Anzeigerückkehr ungetestet."));return;
        }
        if(usb==null&&Data.Equal(old,next)){log(L.M("すでに指定の状態です。変更はありません。","Already in the requested state. No changes.","Gewünschter Zustand bereits erreicht. Keine Änderungen."));return;}
        UiLine action=op==Operation.Remove?L.M("アンインストール","Uninstall","Deinstallieren"):next.Count==0?L.M("未導入の状態に戻す","Return to uninstalled state","Installation rückgängig machen"):op==Operation.Restore?L.M("バックアップを復元する","Restore backup","Sicherung wiederherstellen"):op==Operation.Upgrade?L.M("バージョンアップ","Update","Aktualisieren"):L.M("新規インストール","Install","Installieren");
        string details=action.Text+"\n"+app.Title+"   /   #"+app.Connector+"\n"+Live;
        if(autoSelect&&op==Operation.Install)details+=L.T("\n導入先 ","\nInstall version ","\nZielversion ")+app.Version;
        if(next.Count==0)details+=L.T("\n対象アプリとそのフォルダー内の設定を削除します。純正設定と他のアプリは変更しません。","\nThis removes the app and settings in its folder. Factory settings and other apps remain unchanged.","\nEntfernt die App und Einstellungen in ihrem Ordner. Werkseinstellungen und andere Apps bleiben unverändert.");
        if(op==Operation.Upgrade){
            details+=L.T("\n車載側 ","\nInstalled ","\nInstalliert ")+installed.Text+L.T("\n更新先 ","\nUpdate to ","\nZielversion ")+(incoming!=null?app.Version:L.T("版不明（ファイル名の表示 ","Unknown version (file label ","Version unbekannt (Dateiname ")+app.Version+"）");
            if(current==null||incoming==null)details+=L.T("\n新旧を判定できません。旧版への置換も可能です。更新先を確認してください。","\nVersion order unknown. This could install an older version. Verify the target.","\nVersionsfolge unbekannt. Eine ältere Version könnte installiert werden. Ziel prüfen.");
        }
        if(package!=null){
            details+="\n"+next.Count+L.T(" ファイル   SHA-256  "," files   SHA-256  "," Dateien   SHA-256  ")+package.Digest;
            if(package.NeedsGateway)details+=L.T("\nゲートウェイ ","\nGateway ","\nGateway ")+Data.Utf8.GetString(next[Package.Gateway]).Trim();
            if(op==Operation.Install||op==Operation.Upgrade)details+=L.T("\n外部アプリは車載機で動作します。提供元と内容を確認してください。\n","\nThe app runs on the head unit. Check its source and contents.\n","\nDie App läuft auf der Headunit. Quelle und Inhalt prüfen.\n")+app.Source;
        }
        var rows=new System.Collections.Generic.List<ChangeRow>();
        foreach(string name in old.Keys.Union(next.Keys).OrderBy(x=>x,StringComparer.Ordinal)){
            byte[] before,after;
            old.TryGetValue(name,out before);next.TryGetValue(name,out after);
            rows.Add(new ChangeRow(Live+"/"+name,before,after));
        }
        if(usb!=null){
            details+=L.T("\n車載機内の USB 更新用フォルダーも削除します。 ","\nThe USB update directory on the head unit will also be removed. ","\nAuch der USB-Update-Ordner auf der Headunit wird entfernt. ")+UsbRoot;
            if(usb.Meta!=null){
                details+=L.T("\n退避版 v","\nPrevious version v","\nVorversion v")+usb.Version+L.T(" は PC に別の復元用 ZIP として保存します。"," will be saved on the PC as a separate recovery ZIP."," wird als separate Sicherungs-ZIP auf dem PC gespeichert.");
                foreach(var n in Data.Names)rows.Add(new ChangeRow(UsbRoot+"/previous/"+n,usb.Files[n],null));
                rows.Add(new ChangeRow(UsbRoot+"/backup",usb.Meta,null));
            }else details+=L.T("（空）","(empty)","(leer)");
        }
        details+=L.T("\nファイル一覧 ","\nFiles ","\nDateien ")+rows.Count+L.T(" 件","","");
        if(experimental)details=TrialWarning+"\n"+details;
        Pending=new ReviewPlan(action,details,rows,experimental);
        Data.Require(confirm(details+"\n"+String.Join("\n",rows.Select(r=>r.ToString()))),L.M("変更をキャンセルしました。","Changes cancelled.","Änderungen abgebrochen."));
        if(usb!=null&&usb.Meta!=null){
            string saved=new Backup(remote.Identity,info,usb.Files,"before-RemoveUSB",app.Id).Save(folder);
            log(L.M("USB 退避版を PC に保存・検証しました ","USB backup saved and verified on this PC ","USB-Sicherung auf dem PC gespeichert und geprüft ")+saved);
        }
        var path=new Backup(remote.Identity,info,old,"before-"+op.ToString(),app.Id).Save(folder);
        log(L.M("変更前バックアップ保存・読戻し確認済み ","Pre-change backup saved and verified ","Sicherung vor Änderung gespeichert und geprüft ")+path);
        Publish(old,package,uninstall,usb);
        log(L.M("車載ファイルの最終照合完了。自動再起動は行いません。","Final vehicle files verified. No automatic restart.","Fahrzeugdateien abschließend geprüft. Kein automatischer Neustart."));
    }
}
}
