// SPDX-License-Identifier: MPL-2.0
using System;
using System.IO;
using System.Collections.Generic;
using System.Text;


namespace SupraInstaller {
// Keep only immutable display text, never callbacks to the connection, UI or package.
// Concatenation snapshots dynamic values once, preserving names, paths and device output.
[Serializable]
sealed class UiLine {
    readonly string ja,en,de;
    internal UiLine(string jp,string english,string german){ja=jp;en=english;de=german;}
    internal string Text {get{return L.T(ja,en,de);}}
    public override string ToString(){return Text;}
    public static implicit operator UiLine(string s){return new UiLine(s,s,s);}
    public static UiLine operator +(UiLine a,UiLine b){
        return new UiLine(a.ja+b.ja,a.en+b.en,a.de+b.de);
    }
    public static UiLine operator +(UiLine a,long b){return a+b.ToString();}
    public static UiLine operator +(UiLine a,System.Net.Sockets.SocketError b){return a+b.ToString();}
    const string Tag="SupraInstaller.LocalizedMessage";
    internal T Attach<T>(T error) where T:Exception {error.Data[Tag]=this;return error;}
    internal static UiLine Error(Exception error){
        return error.Data[Tag] as UiLine ?? (UiLine)error.Message;
    }
    internal static IOException IO(UiLine why,Exception cause=null){
        return why.Attach(new IOException(why.Text,cause));
    }
}
}
