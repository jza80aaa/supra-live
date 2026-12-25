// SPDX-License-Identifier: MPL-2.0
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
namespace SupraInstaller {
using Files=System.Collections.Generic.Dictionary<string,byte[]>;
sealed partial class Target {
    const string UsbRoot=Root+"/SupraLive-USB";
    const string UsbCall="usb="+UsbRoot+"; "+BaseCheck+" && cd "+Root+" || exit 3; ";
    // Match only the final, quiescent USB updater layout. Partial transactions
    // and unknown/linked entries require inspection, never recursive removal.
    const string UsbAbsent="if test ! -e \"$usb\" && test ! -L \"$usb\"; then echo absent; exit 0; fi; ";
    const string UsbInventory=
        "test ! -L \"$usb\" && test -d \"$usb\" && cd \"$usb\" || exit 4; n=0; "+
        "for f in * .[!.]* ..?*; do test ! -L \"$f\" || exit 5; test -e \"$f\" || continue; "+
        "case \"$f\" in previous) test -d previous || exit 6;; backup) test -f backup || exit 7;; *) exit 8;; esac; n=$((n+1)); done; ";
    const string UsbPrevious=
        "test \"$n\" = 2 && cd previous || exit 9; n=0; "+
        "for f in * .[!.]* ..?*; do test ! -L \"$f\" || exit 10; test -e \"$f\" || continue; test -f \"$f\" || exit 11; "+
        "case \"$f\" in ID6FullSupraLive.manifest|ID6FullSupraLive.xml|libID6FullSupraLive.so|supra-live-screen) ;; *) exit 12;; esac; "+
        "n=$((n+1)); done; test \"$n\" = 4 || exit 13; ";
    sealed class UsbCopy {
        public Files Files=new Files();
        public byte[] Meta;
        public Version Version;
        public bool Same(UsbCopy other){
            return other!=null&&Data.Equal(Files,other.Files)&&
                (Meta==null?other.Meta==null:other.Meta!=null&&Meta.SequenceEqual(other.Meta));
        }
    }
    UsbCopy ReadUsb(){
        try{
            string kind=Text(UsbCall+UsbAbsent+UsbInventory+"if test \"$n\" = 0; then echo empty; exit 0; fi; "+UsbPrevious+"echo full");
            if(kind=="absent")return null;
            if(kind=="empty")return new UsbCopy();
            Data.Require(kind=="full",L.M("USB 保存領域が不明です。","Unknown USB storage.","USB-Speicher unbekannt."));
            var copy=new UsbCopy();
            string read=UsbCall+UsbInventory+UsbPrevious;
            var h=Run(read+"cat ../backup",null,284);
            Data.Require(h.Length==284&&Data.Utf8.GetString(h,0,8)=="SLUSB081",L.M("退避記録が不正です。","Invalid recovery record.","Ungültiger Sicherungseintrag."));
            copy.Meta=h;
            using(var sha=SHA512.Create()){
                for(int i=0;i<Data.Names.Length;i++){
                    string name=Data.Names[i];
                    int size=BitConverter.ToInt32(h,12+i*4);
                    Data.Require(size>0&&size<=Package.Limit(name),L.M("退避サイズが不正です。","Invalid recovery size.","Ungültige Sicherungsgröße."));
                    var bytes=Run(read+"cat "+name,null,size+1);
                    Data.Require(bytes.Length==size&&sha.ComputeHash(bytes).SequenceEqual(h.Skip(28+64*i).Take(64)),
                        L.M("退避データの照合失敗 ","Recovery verification failed ","Sicherungsprüfung fehlgeschlagen ")+name);
                    copy.Files.Add(name,bytes);
                }
            }
            var pkg=CheckIdentity(copy.Files);
            var v=pkg.VerifiedVersion;
            Data.Require(v!=null&&v>=new Version(0,8,1)&&BitConverter.ToInt32(h,8)==((v.Major<<16)|(v.Minor<<8)|v.Build),
                L.M("退避版の識別に失敗しました。","Previous version unidentified.","Vorversion nicht identifiziert."));
            copy.Version=v;
            return copy;
        }catch(Exception e){throw UiLine.IO(L.M("車載側の ","Head unit ","Headunit ")+UsbRoot+L.M(" を確認できません。更新中断や未知のファイルがないか確認してください。"," not verified. Check for interrupted updates or unknown files."," nicht bestätigt. Auf unterbrochene Updates oder unbekannte Dateien prüfen.")+UiLine.Error(e),e);}
    }
    void VerifyUsb(UsbCopy expected){
        var found=ReadUsb();
        Data.Require(expected==null?found==null:expected.Same(found),L.M("確認後に USB 更新用の退避データが変わりました。","USB rollback data changed after confirmation.","USB-Sicherung nach Bestätigung geändert."));
    }
    void RemoveUsb(UsbCopy copy,string ops){
        // Called only after the live files have been removed and verified.
        // The shared lock is held. Check again immediately before deletion.
        VerifyUsb(copy);
        string remove=copy.Meta==null?"test \"$n\" = 0 || exit 14; cd "+Root+" && "+ops+" clean "+UsbRoot:
            UsbPrevious+"cd "+Root+" && "+ops+" clean "+UsbRoot+"/previous "+String.Join(" ",Data.Names)+
            " && "+ops+" clean "+UsbRoot+" backup";
        Data.Require(Text(UsbCall+UsbInventory+remove+" && test ! -e \"$usb\" && test ! -L \"$usb\" && echo cleaned")=="cleaned",
            L.M("車載側の USB 退避データの削除を確認できません。","USB rollback data removal unconfirmed.","Entfernen der USB-Sicherung nicht bestätigt."));
        log(L.M("車載側の USB 更新用フォルダーの削除を確認しました。","USB update directory removed from head unit.","USB-Update-Ordner von Headunit entfernt."));
    }
}
}
