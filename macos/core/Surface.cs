// SPDX-License-Identifier: MPL-2.0
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
namespace SupraInstaller {
sealed partial class Target {
    // A failed property lookup alone never proves that an ID is unused.
    const string Number=@"(?:0x[0-9a-f]+|[0-9]+)";
    const string Pair=@"(?<id>"+Number+@")(?:[ \t]*\([ \t]*(?<alt>"+Number+@")[ \t]*\))?";
    static bool ReadId(string value,out uint id){
        bool hex=value.StartsWith("0x",StringComparison.OrdinalIgnoreCase);
        return UInt32.TryParse(hex?value.Substring(2):value,hex?NumberStyles.AllowHexSpecifier:NumberStyles.None,
            CultureInfo.InvariantCulture,out id);
    }
    static bool ReadPair(Match m,out uint id){
        uint other;
        return ReadId(m.Groups["id"].Value,out id)&&(!m.Groups["alt"].Success||
            (ReadId(m.Groups["alt"].Value,out other)&&other==id));
    }
    // NBTevo_T22181I prints "94 Surface(s):" followed by decimal/hex pairs.
    // Match the full payload, never the shortened one-line excerpt in the log.
    static readonly Regex CountHeader=new Regex(@"\A(?<count>[0-9]+)\s+Surface\(s\)\s*:\s*",RegexOptions.IgnoreCase);
    static readonly Regex CountRow=new Regex(@"\G-\s*Surface\s+"+Pair+@"(?=\s|\z)\s*",RegexOptions.IgnoreCase);
    internal static bool SurfaceIds(string reply,out HashSet<uint> ids){
        ids=new HashSet<uint>();
        reply=reply.Trim();
        Match header=CountHeader.Match(reply);
        if(header.Success){
            uint expected;
            if(!ReadId(header.Groups["count"].Value,out expected)||expected==0)return false;
            int cursor=header.Length;
            while(cursor<reply.Length){
                Match row=CountRow.Match(reply,cursor);
                uint id;
                if(!row.Success||!row.Groups["alt"].Success||!ReadPair(row,out id)||
                    id==UInt32.MaxValue||!ids.Add(id))return false;
                cursor+=row.Length;
            }
            return ids.Count==expected&&ids.Contains(256);
        }
        // Accept named rows and labelled lists. Do not skip unknown or truncated lines.
        string list=Regex.Replace(reply.Trim(),@"(?i)^surfaces?(?:[ \t]+IDs?)?[ \t]*:[ \t]*","");
        foreach(string row in Regex.Split(list,@"\r?\n")){
            string line=Regex.Replace(row.Trim(),@"(?i)^[-*]?[ \t]*surface(?:[ \t]+id)?(?:[ \t]*:[ \t]*|[ \t]+)","");
            int pos=0;
            if(line.Length==0)return false;
            while(pos<line.Length){
                var m=IdEntry.Match(line,pos);
                uint id;
                if(!m.Success||!ReadPair(m,out id)||id==UInt32.MaxValue||!ids.Add(id))return false;
                pos+=m.Length;
            }
        }
        // 256 is the factory HMI surface used by Supra Live. Require a positive reference.
        return ids.Contains(256);
    }
    static readonly Regex IdEntry=new Regex(@"\G"+Pair+@"(?:\z|(?:[ \t]*,[ \t]*|[ \t]+)(?=[0-9]))",RegexOptions.IgnoreCase);
    string Probe(string query,out int rc){
        string result=Text(Control+" get "+query+" 2>&1; sl_rc=$?; echo; echo SL_RC=$sl_rc",16384);
        var end=Regex.Match(result,@"(?:^|\n)SL_RC=([0-9]{1,3})\z");
        Data.Require(end.Success,L.M("画面番号 1291 の照会結果が不完全です。処理を中止しました。","Incomplete surface 1291 response. Stopped.","Antwort für Fläche 1291 unvollständig. Gestoppt."));
        rc=Int32.Parse(end.Groups[1].Value,CultureInfo.InvariantCulture);
        return result.Substring(0,end.Index).Trim();
    }
    void ProbeLog(UiLine label,string value,int rc){
        string excerpt=Regex.Replace(value,@"[\p{C}\s]+"," ").Trim();
        if(excerpt.Length>380)excerpt=excerpt.Substring(0,380)+"…";
        log(L.M("画面1291 ","Surface 1291 ","Fläche 1291 ")+label+L.M(" (終了 "," (exit "," (Ende ")+rc+") "+(excerpt==""?L.M("応答なし","No response","Keine Antwort"):excerpt));
    }
    void CheckInactive(){
        if(app.Id!=Data.Name&&!app.IsDid)return;
        int rc;
        string detail=Probe("surface 1291",out rc);
        UiLine unknown=L.M("画面番号 1291 の空きを確認できません。ログの「画面1291」行を確認してください。","Cannot confirm surface 1291 is free. Check the log.","Fläche 1291 möglicherweise belegt. Protokoll prüfen.");
        if(Regex.IsMatch(detail,@"(?i)native\s+surface")){
            var fields=Regex.Matches(detail,@"(?im)^[ \t-]*native[ \t]+surface[ \t]*:[ \t]*(?:-1|"+Pair+@")[ \t]*\r?$");
            uint id=UInt32.MaxValue;
            if(rc!=0||fields.Count!=1||Regex.Matches(detail,@"(?i)native\s+surface").Count!=1||
                (fields[0].Groups["id"].Success&&!ReadPair(fields[0],out id))||
                Regex.IsMatch(detail,@"(?i)\b(error|failed|failure|denied)\b")){
                ProbeLog(L.M("個別","single","einzeln"),detail,rc);throw UiLine.IO(unknown);
            }
            if(id==0||id==UInt32.MaxValue)return;
            log(L.M("画面1291 使用中 (native surface ","Surface 1291 in use (native surface ","Fläche 1291 belegt (native surface ")+id+")");
            throw UiLine.IO(L.M("画面番号 1291 は使用中です。表示中のアプリを閉じ、純正メニューに戻ってから再確認してください。","Surface 1291 occupied. Close the app and return to the factory menu before retrying.","Fläche 1291 belegt. App schließen und zum Werksmenü zurückkehren."));
        }
        ProbeLog(L.M("個別","single","einzeln"),detail,rc);
        Data.Require(rc==0||rc==1,unknown);
        string list=Probe("surfaces",out rc);
        HashSet<uint> ids;
        if(!SurfaceIds(list,out ids)||rc!=0){
            ProbeLog(L.M("一覧","list","Liste"),list,rc);
            if(rc==0){
                var header=CountHeader.Match(list);
                if(header.Success)log(L.M("画面1291 読取 ","Surface 1291 entries ","Fläche 1291 Einträge ")+ids.Count+" / "+header.Groups["count"].Value+
                    L.M(" 件、純正256 "," / original 256 "," / Original 256 ")+(ids.Contains(256)?L.M("あり","present","vorhanden"):L.M("未確認","unconfirmed","unbestätigt"))+", 1291 "+(ids.Contains(1291)?L.M("あり","present","vorhanden"):L.M("未確認","unconfirmed","unbestätigt")));
            }
            throw UiLine.IO(unknown);
        }
        if(ids.Contains(1291)){
            ProbeLog(L.M("一覧","list","Liste"),list,rc);
            throw UiLine.IO(L.M("画面番号 1291 は一覧に存在しますが、使用状態を確認できません。純正メニューに戻ってから再確認してください。","Surface 1291 is listed but its state is unknown. Return to the factory menu and check again.","Zustand der Fläche 1291 unbekannt. Zum Werksmenü zurückkehren und erneut prüfen."));
        }
        log(L.M("画面1291 一覧 ","Surface 1291 list ","Fläche 1291 Liste ")+ids.Count+L.M(" 件 / 純正画面 256 あり / 1291 なし"," / original 256 present / 1291 absent"," / Original 256 vorhanden / 1291 fehlt"));
    }
}
}
