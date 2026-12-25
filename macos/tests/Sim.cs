// SPDX-License-Identifier: MPL-2.0
using System;
using System.IO;
using System.Linq;
namespace SupraInstaller {
static class Tests {
    internal static Package Fixture;
    static void Assert(bool ok,string label){
        if(!ok)throw new Exception(label);
        Console.WriteLine("PASS "+label);
    }
    static void Main(string[] args){
        L.Index=1;
#if NET
        if(args[0]=="--transport"){
            System.Runtime.InteropServices.NativeLibrary.SetDllImportResolver(typeof(Ssh).Assembly,
                (name,assembly,paths)=>name.EndsWith("/libssh2.1.dylib",StringComparison.Ordinal)?
                    System.Runtime.InteropServices.NativeLibrary.Load(args[1]):IntPtr.Zero);
            using(var ssh=new Ssh("127.0.0.1","fixture",Data.Utf8.GetBytes("test-only"),k=>k==args[3],int.Parse(args[2]))){
                var sample=new byte[180000];
                new Random(10).NextBytes(sample);
                Assert(Data.Utf8.GetString(ssh.Run("identify",null,512))=="fixture","SSH read");
                Assert(ssh.Run("echo-bytes",sample,sample.Length).SequenceEqual(sample),"SSH binary integrity");
            }
            return;
        }
#endif
        Fixture=Verifier.ReadZip(args[0]);
        var apps=args.Select(Verifier.ReadZip).ToArray();
        var folder=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString("N"))).FullName;
        if(File.Exists("previous.zip")){
            var previous=Verifier.ReadZip("previous.zip");
            var unit=new MockQnx(previous,Fixture);
            new Target(unit,folder,Console.WriteLine,unit.Profiles,previous).Execute(Operation.Deploy,null,x=>true);
            var current=new Target(unit,folder,Console.WriteLine,unit.Profiles,Fixture);
            current.Execute(Operation.Deploy,null,x=>true);
            Assert(unit.Clean && Data.Equal(Fixture.Files,unit.Current(Data.Name)),"upgrade v0.8.5 to v0.8.6");
            int before=unit.Writes;
            bool blocked=false;
            try{new Target(unit,folder,Console.WriteLine,unit.Profiles,previous).Execute(Operation.Deploy,null,x=>true);}
            catch(InvalidDataException){blocked=true;}
            Assert(blocked && unit.Writes==before,"downgrade blocked");
            folder=Directory.CreateDirectory(Path.Combine(folder,"pair")).FullName;
        }
        var q=new MockQnx(apps){Parent=false};
        foreach(var app in apps){
            var target=new Target(q,folder,Console.WriteLine,q.Profiles,app);
            int before=q.Writes;
            target.Execute(Operation.Inspect,null,x=>{throw new Exception("inspect asked for write");});
            Assert(q.Writes==before,"inspect read only");
            bool asked=false;
            try{target.Execute(Operation.Deploy,null,x=>{asked=true;return false;});}catch(InvalidDataException){}
            Assert(asked && q.Writes==before,"decline changes");
            target.Execute(Operation.Deploy,null,x=>true);
            Assert(q.Clean && Data.Equal(app.Files,q.Current(app.Id)),"install "+app.Id);
            int count=q.Writes;
            target.Execute(Operation.Deploy,null,x=>{throw new Exception("duplicate");});
            Assert(count==q.Writes,"same package no-op");
        }
        foreach(var app in apps.Reverse()){
            Assert(Data.Equal(app.Files,q.Current(app.Id)),"other package preserved");
            var target=new Target(q,folder,Console.WriteLine,q.Profiles,app);
            target.Execute(Operation.Remove,null,x=>true);
            Assert(q.Clean&&q.Current(app.Id).Count==0,"remove "+app.Id);
        }
        Assert(q.Empty && !q.Parent,"clean after remove with verified owner receipt");
        Assert(Directory.GetFiles(folder,"*.zip").Length==apps.Length*2,"backup count");
        var bad=new MockQnx(apps){Collision=true};
        try{new Target(bad,folder,Console.WriteLine,bad.Profiles,Fixture).Execute(Operation.Deploy,null,x=>true);}
        catch(InvalidDataException){}
        Assert(bad.Writes==0,"connector collision blocked");
    }
}
}
