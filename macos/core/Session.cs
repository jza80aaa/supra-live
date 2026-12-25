// SPDX-License-Identifier: MPL-2.0
using System;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
namespace SupraInstaller {
static class Session {
    static string Read(){
        string text=Console.ReadLine();
        if(text==null || text.Length>4096)throw new IOException("Invalid input.");
        return text;
    }
    static void Send(string kind,string message){
        Console.WriteLine(kind+" "+Convert.ToBase64String(Data.Utf8.GetBytes(message)));
        Console.Out.Flush();
    }
    static bool Ask(string kind,string message){
        Send(kind,message);
        return Read()=="YES";
    }
    public static int Run(string path){
        byte[] pw=null;
        try {
            string lang=Read();
            L.Index=lang=="ja"?0:lang=="de"?2:1;
            string op=Read(), address=Read(), user=Read();
            pw=Convert.FromBase64String(Read());
            Operation action;
            switch(op) {
                case "inspect":action=Operation.Inspect;break;
                case "deploy":action=Operation.Deploy;break;
                case "remove":action=Operation.Remove;break;
                default:throw new InvalidDataException("Invalid action.");
            }
            IPAddress ip;
            if(!IPAddress.TryParse(address,out ip)||ip.ToString()!=address||ip.GetAddressBytes().Length!=4||
                !Regex.IsMatch(user,@"\A[a-zA-Z0-9._-]{1,64}\z")||pw.Length<1||pw.Length>1024)
                throw new InvalidDataException("Check IPv4 address, account and password.");
            var selected=Verifier.ReadZip(path);
            var root=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if(!Path.IsPathRooted(root))throw new IOException("Missing home directory.");
            var folder=Path.Combine(root,"Library","Application Support","Supra Live","Mac Preview","Backups");
            using(var remote=new Ssh(address,user,pw,id=>Ask("HOST",user+" @ "+address+"\n"+id))){
                var target=new Target(remote,folder,s=>Send("LOG",s),null,selected);
                target.Execute(action,null,plan=>{
                    if(action==Operation.Inspect)return false;
                    if(!Ask("PLAN",selected.Summary+"\n"+plan))return false;
#if NET
                    var mode=UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute;
                    var dir=Directory.CreateDirectory(folder,mode);
                    if(dir.LinkTarget!=null || (File.GetUnixFileMode(folder)&~mode)!=0)
                        throw new IOException("Check permissions of the private Backups folder.");
#endif
                    return true;
                });
            }
            Send("DONE",selected.Summary);
            return 0;
        } catch(Exception e){
            Send("FAIL",UiLine.Error(e).Text);
            return 1;
        } finally { if(pw!=null)Array.Clear(pw,0,pw.Length); }
    }
}
}
