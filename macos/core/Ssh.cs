// SPDX-License-Identifier: MPL-2.0
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace SupraInstaller {
interface IRemote : IDisposable {
    string Identity {get;}
    byte[] Run(string command,byte[] input,int limit);
}
sealed class LoginFailure : IOException {
    internal readonly UiLine Status;
    internal LoginFailure(UiLine status,UiLine reason,Exception inner=null):base(reason.Text,inner){Status=status;reason.Attach(this);}
    internal static LoginFailure Network(SocketException e){
        if(e.SocketErrorCode==SocketError.ConnectionRefused)
            return new LoginFailure(L.M("接続拒否（認証前）","Connection refused before login","Verbindung vor Anmeldung abgelehnt"),
                L.M("TCP 接続が拒否されました。パスワードは送信していません。指定 IP と SSH の受付状態をご確認ください。拒否の原因は特定できません。","TCP connection refused. Password not sent. Check IP address and SSH availability. Cause unknown.","TCP-Verbindung abgelehnt. Passwort nicht gesendet. IP und SSH prüfen. Ursache unbekannt."),e);
        if(e.SocketErrorCode==SocketError.TimedOut)
            return new LoginFailure(L.M("応答なし（認証前）","No response before login","Keine Antwort vor Anmeldung"),
                L.M("TCP 接続が時間切れになりました。パスワードは送信していません。ENET と指定 IP をご確認ください。","TCP timeout. Password not sent. Check ENET and IP address.","TCP-Zeitüberschreitung. Passwort nicht gesendet. ENET und IP prüfen."),e);
        return new LoginFailure(L.M("通信エラー（認証前）","Network error before login","Netzwerkfehler vor Anmeldung"),L.M("TCP 接続に失敗しました。パスワードは送信していません。","TCP connection failed. Password not sent.","TCP-Verbindung fehlgeschlagen. Passwort nicht gesendet.")+e.SocketErrorCode,e);
    }
}
sealed class Ssh : IRemote {
    const string Lib="@executable_path/../Frameworks/libssh2.1.dylib";
    [DllImport(Lib)] static extern int libssh2_init(int flags);
    [DllImport(Lib)] static extern IntPtr libssh2_version(int version);
    [DllImport(Lib)] static extern IntPtr libssh2_session_init_ex(IntPtr a,IntPtr b,IntPtr c,IntPtr d);
    [DllImport(Lib)] static extern void libssh2_session_set_timeout(IntPtr s,long ms);
    [DllImport(Lib)] static extern void libssh2_session_set_blocking(IntPtr s,int block);
    [DllImport(Lib)] static extern int libssh2_session_handshake(IntPtr s,int sock);
    [DllImport(Lib)] static extern IntPtr libssh2_session_hostkey(IntPtr s,out UIntPtr len,out int kind);
    [DllImport(Lib)] static extern int libssh2_userauth_password_ex(IntPtr s,byte[] user,uint u,byte[] pw,uint p,IntPtr cb);
    [DllImport(Lib)] static extern IntPtr libssh2_channel_open_ex(IntPtr s,string kind,uint n,uint window,uint packet,IntPtr extra,uint z);
    [DllImport(Lib)] static extern int libssh2_channel_process_startup(IntPtr c,string kind,uint k,byte[] cmd,uint n);
    [DllImport(Lib)] static extern long libssh2_channel_write_ex(IntPtr c,int id,byte[] b,ulong n);
    [DllImport(Lib)] static extern long libssh2_channel_read_ex(IntPtr c,int id,[Out] byte[] b,ulong n);
    [DllImport(Lib)] static extern int libssh2_channel_send_eof(IntPtr c);
    [DllImport(Lib)] static extern int libssh2_channel_eof(IntPtr c);
    [DllImport(Lib)] static extern int libssh2_channel_close(IntPtr c);
    [DllImport(Lib)] static extern int libssh2_channel_wait_closed(IntPtr c);
    [DllImport(Lib)] static extern int libssh2_channel_get_exit_status(IntPtr c);
    [DllImport(Lib)] static extern int libssh2_channel_free(IntPtr c);
    [DllImport(Lib)] static extern int libssh2_session_free(IntPtr s);
    static bool ready;
    public static string Prepare() {
        if(!ready) {
            Data.Require(libssh2_init(0)==0,L.M("SSH 初期化失敗","SSH initialization failed","SSH-Initialisierung fehlgeschlagen"));
            ready=true;
        }
        return Marshal.PtrToStringAnsi(libssh2_version(0));
    }
    TcpClient tcp;
    IntPtr s;
    public string Identity {get;private set;}
    public Ssh(string address,string username,byte[] pw,Func<string,bool> confirm,int port=22) {
        try {
            Prepare();
            IPAddress ip;
            Data.Require(IPAddress.TryParse(address,out ip)&&ip.AddressFamily==AddressFamily.InterNetwork&&ip.ToString()==address,
                L.M("接続先の IPv4 アドレスを入力してください。","Enter the destination IPv4 address.","Ziel-IPv4 eingeben."));
            Data.Require(username.Length>0 && username.Length<=64 && pw.Length>0,L.M("SSH ユーザー名とパスワードが必要です。","SSH username and password required.","SSH-Benutzer und Passwort erforderlich."));
            try {
                tcp=TcpConnection.Once(ip,port);
            }catch(SocketException e){throw LoginFailure.Network(e);}
            tcp.NoDelay=true;
            s=libssh2_session_init_ex(IntPtr.Zero,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
            Data.Require(s!=IntPtr.Zero,L.M("SSH 初期化エラー","SSH initialization error","SSH-Initialisierungsfehler"));
            libssh2_session_set_timeout(s,12000);
            int rc=libssh2_session_handshake(s,tcp.Client.Handle.ToInt32());
            if(rc!=0)throw new LoginFailure(L.M("SSH 確立失敗（認証前）","SSH failed before login","SSH-Fehler vor Anmeldung"),
                L.M("TCP 接続後、SSH を確立できませんでした。パスワードは送信していません。コード ","TCP connected but SSH failed. Password not sent. Code ","TCP verbunden, SSH fehlgeschlagen. Passwort nicht gesendet. Code ")+rc);
            UIntPtr size;int kind;
            IntPtr key=libssh2_session_hostkey(s,out size,out kind);
            Data.Require(key!=IntPtr.Zero && size.ToUInt64()>0 && size.ToUInt64()<65536,L.M("ホスト鍵を確認できません。","Cannot verify host key.","Hostschlüssel nicht prüfbar."));
            var raw=new byte[(int)size.ToUInt64()];
            Marshal.Copy(key,raw,0,raw.Length);
            using(var sha=SHA256.Create()) Identity="SHA256:"+Convert.ToBase64String(sha.ComputeHash(raw)).TrimEnd('=');
            if(!confirm(Identity))throw new LoginFailure(L.M("ホスト鍵未承認（認証前）","Host key not approved before login","Hostschlüssel nicht bestätigt"),L.M("ホスト鍵の確認を中止しました。パスワードは送信していません。","Host key check cancelled. Password not sent.","Hostschlüsselprüfung abgebrochen. Passwort nicht gesendet."));
            byte[] user=Data.Utf8.GetBytes(username);
            rc=libssh2_userauth_password_ex(s,user,(uint)user.Length,pw,(uint)pw.Length,IntPtr.Zero);
            if(rc!=0)throw new LoginFailure(L.M("SSH 認証失敗","SSH authentication failed","SSH-Anmeldung fehlgeschlagen"),L.M("SSH 接続後のユーザー認証が完了しませんでした。再試行していません。コード ","SSH authentication failed. No retry. Code ","SSH-Anmeldung fehlgeschlagen. Kein erneuter Versuch. Code ")+rc);
        } catch { Dispose();throw; }
        finally { Array.Clear(pw,0,pw.Length); }
    }
    public void Dispose(){
        var handle=s;
        s=IntPtr.Zero;
        try{
            if(handle!=IntPtr.Zero){
                libssh2_session_set_blocking(handle,1);
                libssh2_session_set_timeout(handle,800);
                libssh2_session_free(handle);
            }
        } finally{
            if(tcp!=null){tcp.Close();tcp=null;}
        }
    }
    bool broken;
    // Inspect only this socket. Poll never reads SSH bytes or sends keepalives.
    internal static bool Ended(TcpClient connection){
        try{
            if(connection==null||!connection.Connected)return true;
            var socket=connection.Client;
            if(socket==null||socket.Poll(0,SelectMode.SelectError))return true;
            if(!socket.Poll(0,SelectMode.SelectRead))return false;
            return socket.Available==0;
        }catch(SocketException){return true;}catch(ObjectDisposedException){return true;}
    }
    internal bool TransportClosed {get{return broken||Ended(tcp);}}
    public byte[] Run(string command,byte[] input,int limit) {
        if(TransportClosed)throw UiLine.IO(L.M("SSH 接続が終了したため停止しました。処理は自動で再試行しません。","SSH closed. Stopped without retrying.","SSH getrennt. Ohne Wiederholung gestoppt."));
        var ch=libssh2_channel_open_ex(s,"session",7,2097152,32768,IntPtr.Zero,0);
        if(ch==IntPtr.Zero)broken=true;
        Data.Require(ch!=IntPtr.Zero,L.M("SSH セッションを開始できません。","Cannot start SSH session.","SSH-Sitzung nicht möglich."));
        bool finished=false;
        try {
            byte[] cmd=Encoding.ASCII.GetBytes(command);
            Data.Require(libssh2_channel_process_startup(ch,"exec",4,cmd,(uint)cmd.Length)==0,L.M("SSH 操作を開始できません。","Cannot start SSH operation.","SSH-Aktion nicht möglich."));
            byte[] buf=new byte[32768];
            if(input!=null) for(int pos=0;pos<input.Length;) {
                int len=Math.Min(buf.Length,input.Length-pos);
                Buffer.BlockCopy(input,pos,buf,0,len);
                long n=libssh2_channel_write_ex(ch,0,buf,(ulong)len);
                Data.Require(n>0 && n<=len,L.M("転送が中断されました。","Transfer interrupted.","Übertragung unterbrochen."));
                pos+=(int)n;
            }
            Data.Require(libssh2_channel_send_eof(ch)==0,L.M("転送の完了を確認できません。","Transfer completion unconfirmed.","Übertragung nicht bestätigt."));
            var inactivity=Stopwatch.StartNew();
            using(var result=new MemoryStream()) {
                libssh2_session_set_blocking(s,0);
                try {
                    int err=0;
                    for(;;) {
                        bool progress=false;
                        for(int id=0;id<2;id++) {
                            long n=libssh2_channel_read_ex(ch,id,buf,(ulong)buf.Length);
                            if(n==-37 || n==0)continue;
                            Data.Require(n>0 && n<=buf.Length,L.M("SSH の受信に失敗しました。","SSH receive failed.","SSH-Empfang fehlgeschlagen."));
                            if(id==0){ Data.Require(result.Length+n<=limit,L.M("受信サイズが上限を超えました。","Response exceeds size limit.","Antwort überschreitet Größenlimit."));result.Write(buf,0,(int)n); }
                            else {err+=(int)n;Data.Require(err<16384,L.M("車載側からエラーが返されました。","Head unit returned an error.","Headunit meldet Fehler."));}
                            progress=true;
                        }
                        if(progress){inactivity.Restart();continue;}
                        if(libssh2_channel_eof(ch)!=0)break;
                        Data.Require(inactivity.ElapsedMilliseconds<15000,L.M("車載側の応答が途絶えました。","Head unit stopped responding.","Headunit antwortet nicht mehr."));
                        Thread.Sleep(4);
                    }
                } finally {libssh2_session_set_blocking(s,1);}
                Data.Require(libssh2_channel_close(ch)==0 && libssh2_channel_wait_closed(ch)==0,L.M("SSH 終了を確認できません。","SSH shutdown unconfirmed.","SSH-Ende nicht bestätigt."));
                int status=libssh2_channel_get_exit_status(ch);finished=true;
                Data.Require(status==0,L.M("車載側で処理が完了しませんでした。終了コード ","Head unit operation failed. Exit code ","Aktion auf Headunit fehlgeschlagen. Rückgabecode ")+status);
                return result.ToArray();
            }
        } finally {
            if(!finished)broken=true;
            libssh2_channel_free(ch);
        }
    }
}
}
