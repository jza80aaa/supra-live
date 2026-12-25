// SPDX-License-Identifier: MPL-2.0
using System;

using System.Globalization;
using System.IO;
using System.Linq;

using System.Collections.Generic;

namespace SupraInstaller {
sealed class ChangeRow {
    public readonly string Path,Change,Before,After;
    public readonly long OldBytes,NewBytes;
    public static string Bytes(long n){return n.ToString("N0",CultureInfo.InvariantCulture)+" B";}
    public ChangeRow(string path,byte[] old,byte[] next){
        Path=path;
        OldBytes=old==null?0:old.LongLength;
        NewBytes=next==null?0:next.LongLength;
        Before=old==null?"—":Bytes(OldBytes);
        After=next==null?"—":Bytes(NewBytes);
        Change=old==null?L.T("追加","Add","Neu"):next==null?L.T("削除","Delete","Löschen"):old.SequenceEqual(next)?L.T("同一","Unchanged","Gleich"):L.T("置換","Replace","Ersetzen");
    }
    public override string ToString(){return Change+"  "+Path+"  "+Before+" → "+After;}
}
sealed class ReviewPlan {
    public readonly string Action,Detail;
    public readonly UiLine ActionLine;
    public readonly List<ChangeRow> Rows;
    public readonly bool Experimental;
    public ReviewPlan(UiLine action,string detail,List<ChangeRow> rows,bool experimental=false){Experimental=experimental;ActionLine=action;Action=action.Text;Detail=detail;Rows=rows;}
}
}
