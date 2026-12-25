// SPDX-License-Identifier: MPL-2.0
using System;
using System.Security.Cryptography;
using System.IO;
namespace SupraInstaller {
static class Seal {
    static byte[] Tag(string folder, byte[] xml, bool create){
        var path=Path.Combine(folder,"backup-auth.key");
        byte[] key=null;
        try {
            if(create && !File.Exists(path)){
                key=new byte[32];
                using(var rng=RandomNumberGenerator.Create())rng.GetBytes(key);
#if NET
                using(var f=new FileStream(path,new FileStreamOptions { Mode=FileMode.CreateNew,
                    Access=FileAccess.Write,Share=FileShare.None,UnixCreateMode=UnixFileMode.UserRead | UnixFileMode.UserWrite }))
#else
                using(var f=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))
#endif
                { f.Write(key,0,key.Length); f.Flush(true); }
                Array.Clear(key,0,key.Length);
            }
#if NET
            if(new FileInfo(path).LinkTarget!=null || (File.GetUnixFileMode(path) & ~(UnixFileMode.UserRead|UnixFileMode.UserWrite))!=0)
                throw new IOException("Check backup key permissions.");
#endif
            using(var f=File.OpenRead(path))key=Data.Read(f,32);
            if(key.Length!=32)throw new IOException("Invalid local backup key.");
            using(var h=new HMACSHA256(key))return h.ComputeHash(xml);
        } finally { if(key!=null)Array.Clear(key,0,key.Length); }
    }
    public static byte[] Sign(string folder,byte[] xml){return Tag(folder,xml,true);}
    public static bool Verify(string folder,byte[] xml,byte[] sig){
        var tag=Tag(folder,xml,false);
#if NET
        return CryptographicOperations.FixedTimeEquals(tag,sig);
#else
        return System.Linq.Enumerable.SequenceEqual(tag,sig);
#endif
    }
}
}
