// SPDX-License-Identifier: MPL-2.0
using System;
using System.Linq;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;

namespace SupraInstaller {
static class Verifier {
    internal static Package ReadZip(string path) {
        if (!String.Equals(Path.GetExtension(path),".zip",StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException();
        using (var file=File.OpenRead(path)) {
            if(file.Length>64L*1024*1024) throw new InvalidDataException();
            using(var zip=new ZipArchive(file,ZipArchiveMode.Read)) {
                var inputs=new Dictionary<string,ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
                var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string folder=null;
                foreach(var entry in zip.Entries) {
                    string name=entry.FullName;
                    if(seen.Count>=128 || !seen.Add(name) || name.Length>255 ||
                       name.Contains("\\") || name.StartsWith("/") || name.Any(Char.IsControl) ||
                       ((entry.ExternalAttributes>>16)&0xF000)==0xA000)
                        throw new InvalidDataException();
                    var parts=name.TrimEnd('/').Split('/');
                    if(parts.Any(s=>s.Length==0 || s=="." || s=="..")) throw new InvalidDataException();
                    if(name.EndsWith("/") && entry.Length==0) continue;
                    string root=parts[0];
                    if(root==Data.Name || root==Package.DidId) {
                        if(parts.Length!=2 || (folder!=null && root!=folder)) throw new InvalidDataException();
                        folder=root;
                        inputs.Add(parts[1],entry);
                    } else if(!((parts.Length==1 && (name.StartsWith("README",StringComparison.Ordinal) && name.EndsWith(".md",StringComparison.Ordinal)
                                || name=="guide.en.md" || name=="THIRD-PARTY-NOTICES.txt")) || root=="LICENSES" || root=="notices"))
                        throw new InvalidDataException();
                }
                if(inputs.Count!=4) throw new InvalidDataException();
                var files=Package.ReadFiles(inputs.Keys,(name,max)=>{
                    var e=inputs[name];
                    if(e.Length>max) throw new InvalidDataException();
                    using(var stream=e.Open()) {
                        byte[] bytes=Data.Read(stream,max);
                        if(bytes.Length!=e.Length) throw new InvalidDataException();
                        return bytes;
                    }
                });
                var app=new Package(files,"local");
                if(app.Id!=folder || !app.CanDeploy || app.SignedVersion==null ||
                   app.Connector!=(app.IsDid?244:243)) throw new InvalidDataException();
                return app;
            }
        }
    }
    public static int Main(string[] args) {
        L.Index=1;
        if(args.Length==1 && args[0]=="--lib") {
            Data.Require(Data.Hash(Data.Embedded("fileops"))=="d7babe23c49774e386ff98b8e9f79383c56407f575e04b23f3ba01c0279bee42","Invalid helper");
            Data.Require(Data.Hash(Data.Embedded("profiles.json"))=="79dee3b86afc712c8bdd68f2deadacd523f7f43d125a7457241510c0881b7d12","Invalid profiles");
            Console.WriteLine("PASS embedded resources and libssh2 "+Ssh.Prepare());
            return 0;
        }
        if(args.Length==2 && args[0]=="--session") return Session.Run(args[1]);
        if(args.Length!=1) return 2;
        try {
            var app=ReadZip(args[0]);
            var v=app.SignedVersion;
            Console.WriteLine("{0} v{1} R{2}  (#{3})",app.IsDid?"Supra DID Check":"Supra Live",v.ToString(3),v.Revision,app.Connector);
            return 0;
        } catch (Exception) {
            Console.Error.WriteLine("Invalid or unsupported QNX ZIP.");
            return 1;
        }
    }
}
}
