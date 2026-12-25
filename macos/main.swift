// SPDX-License-Identifier: MPL-2.0
import AppKit
import UniformTypeIdentifiers

let app = NSApplication.shared
app.setActivationPolicy(.regular)
let lang = Locale.preferredLanguages.first?.prefix(2) ?? "en"
func tr(_ ja: String, _ en: String, _ de: String) -> String {
    return lang == "ja" ? ja : (lang == "de" ? de : en)
}
let helper = Bundle.main.bundleURL.appendingPathComponent("Contents/MacOS/Verifier")
let name = "iDrive Installer   /   macOS   0.1.0 beta 1"
let warning = tr("実機・実車未テスト。停車中に電源と復旧手段を確保してください。",
    "Untested on a real Mac and vehicle. Park first. Ensure stable power and a recovery plan.",
    "Nicht am Mac oder Fahrzeug erprobt. Parken, Strom und Wiederherstellung sichern.")

func verify(_ url: URL) -> String? {
    let task = Process(), pipe = Pipe()
    task.executableURL = helper
    task.arguments = [url.path]
    task.standardOutput = pipe
    task.standardError = FileHandle.nullDevice
    do { try task.run() } catch { return nil }
    let b = pipe.fileHandleForReading.readDataToEndOfFile()
    task.waitUntilExit()
    guard task.terminationReason == .exit, task.terminationStatus == 0 else { return nil }
    return String(data:b, encoding:.utf8)?.trimmingCharacters(in:.whitespacesAndNewlines)
}

func scrollBox(_ width: CGFloat,_ height: CGFloat) -> (NSScrollView,NSTextView) {
    let box = NSScrollView(frame:NSRect(x:0,y:0,width:width,height:height))
    box.hasVerticalScroller = true
    box.borderType = .bezelBorder
    let view = NSTextView(frame:NSRect(origin:.zero,size:box.contentSize))
    view.isEditable = false
    view.isRichText = false
    view.isVerticallyResizable = true
    view.autoresizingMask = [.width]
    view.textContainer?.widthTracksTextView = true
    view.textContainerInset = NSSize(width:8,height:7)
    view.font = .monospacedSystemFont(ofSize:12,weight:.regular)
    box.documentView = view
    return (box,view)
}

final class Controller: NSObject, NSWindowDelegate, NSApplicationDelegate {
    let window = NSWindow(contentRect:NSRect(x:0,y:0,width:740,height:548),
                          styleMask:[.titled,.closable,.miniaturizable],backing:.buffered,defer:false)
    let ip = NSTextField(string:"169.254.199.119")
    let user = NSTextField(string:"root")
    let password = NSSecureTextField()
    let summary = NSTextField(labelWithString:"Supra Live  /  Supra DID Check")
    let state = NSTextField(labelWithString:"")
    let display = scrollBox(692,200)
    var panel:NSScrollView { display.0 }
    var log:NSTextView { display.1 }
    var buttons:[NSButton] = []
    var selected: URL?
    var busy = false
    func place(_ view: NSView,_ x:Int,_ y:Int,_ w:Int,_ h:Int) {
        view.frame = NSRect(x:CGFloat(x),y:CGFloat(y),width:CGFloat(w),height:CGFloat(h))
        window.contentView!.addSubview(view)
    }
    func label(_ text:String,_ x:Int,_ y:Int,_ w:Int) {
        place(NSTextField(labelWithString:text),x,y,w,20)
    }
    func button(_ title:String,_ x:Int,_ y:Int,_ w:Int) {
        let b = NSButton(title:title,target:self,action:#selector(click(_:)))
        b.tag = buttons.count
        b.isEnabled = b.tag == 0
        buttons.append(b)
        place(b,x,y,w,34)
    }
    func setup() {
        window.title = name
        window.delegate = self
        window.isReleasedWhenClosed = false
        window.center()
        let heading = NSTextField(labelWithString:"SUPRA / LIVE    iDrive Installer")
        heading.font = .boldSystemFont(ofSize:22)
        place(heading,24,495,690,32)
        let caution = NSTextField(labelWithString:warning)
        caution.textColor = .systemRed
        caution.font = .systemFont(ofSize:13,weight:.semibold)
        place(caution,24,468,696,24)
        button(tr("車載用ZIPを選ぶ","Select QNX ZIP","QNX-ZIP wählen"),18,417,184)
        summary.font = .systemFont(ofSize:15,weight:.semibold)
        place(summary,214,422,490,23)
        label("NBT Evo IPv4",24,387,210)
        label(tr("ユーザー名","SSH user","SSH-Benutzer"),264,387,160)
        label(tr("パスワード（保存なし）","Password (never saved)","Passwort (nicht gespeichert)"),440,387,278)
        place(ip,24,356,222,26)
        place(user,264,356,160,26)
        place(password,440,356,276,26)
        button(tr("接続・互換性確認","Compatibility check","Kompatibilität prüfen"),18,303,219)
        button(tr("インストール・更新","Install or update","Installieren / Aktualisieren"),241,303,260)
        button(tr("アンインストール","Uninstall","Deinstallieren"),505,303,216)
        place(state,24,260,690,28)
        state.stringValue = tr("まずZIPを確認します。車両接続は不要です。","Select a ZIP for an offline check.","ZIP für lokale Prüfung wählen.")
        place(panel,24,58,692,200)
        log.string = tr("SSHは事前に有効にしてください。操作ごとに接続先とホスト鍵を確認します。",
            "Enable SSH separately. Verify the host key before each login.",
            "SSH separat aktivieren. Hostschlüssel vor jeder Anmeldung prüfen.")
        label(tr("変更前にMacへバックアップします。作業中は接続と電源を維持してください。",
            "Local backup before changes. Keep the network and power connected.",
            "Lokale Sicherung vor Änderungen. Strom und Netzwerk verbunden lassen."),24,18,690)
    }
    func windowShouldClose(_ sender:NSWindow) -> Bool { return !busy }
    func applicationShouldTerminate(_ sender:NSApplication) -> NSApplication.TerminateReply {
        return busy ? .terminateCancel : .terminateNow
    }
    func applicationShouldTerminateAfterLastWindowClosed(_ sender:NSApplication) -> Bool { true }
    func lock(_ value:Bool) {
        busy = value
        for b in buttons { b.isEnabled = !value && (b.tag==0 || selected != nil) }
        for field in [ip,user,password] { field.isEnabled = !value }
    }
    func ask(_ host:Bool,_ message:String) -> Bool {
        let a = NSAlert()
        a.alertStyle = .warning
        a.messageText = host ? tr("車載機のホスト鍵を照合","Check host key","Hostschlüssel prüfen")
            : tr("変更内容を確認","Review changes","Änderungen prüfen")
        a.informativeText = host ? tr("信頼できる記録と一致する場合だけ続けてください。","Continue only if this matches a trusted record.","Nur bei Übereinstimmung mit vertrauenswürdigen Daten fortfahren.") : warning
        let (box,text) = scrollBox(550,host ? 90:300)
        text.string = message
        a.accessoryView = box
        a.addButton(withTitle:tr("中止","Cancel","Abbrechen"))
        a.addButton(withTitle:host ? tr("一致・接続","Matches, connect","Stimmt überein") : tr("変更を実行","Apply changes","Änderungen ausführen"))
        return a.runModal() == .alertSecondButtonReturn
    }
    @objc func click(_ sender:NSButton) {
        guard !busy else { return }
        if sender.tag == 0 {
            let chooser = NSOpenPanel()
            chooser.allowedContentTypes = [.zip]
            chooser.allowsMultipleSelection = false
            guard chooser.runModal() == .OK, let url = chooser.url else { return }
            selected = nil
            password.stringValue = ""
            log.string = ""
            if let text = verify(url) {
                selected = url
                summary.stringValue = text
                state.stringValue = tr("署名確認済み。次に接続・互換性確認を選んでください。","Signature verified. Next, check compatibility.","Signatur geprüft. Jetzt Kompatibilität prüfen.")
            } else {
                summary.stringValue = "—"
                state.stringValue = tr("署名付きの対応車載用ZIPを確認できません。","Cannot verify this signed vehicle ZIP.","QNX-ZIP konnte nicht geprüft werden.")
            }
            lock(false)
            return
        }
        guard let url = selected, !password.stringValue.isEmpty, !ip.stringValue.isEmpty, !user.stringValue.isEmpty,
              !(ip.stringValue+user.stringValue).contains(where:{$0.isNewline}) else {
            state.stringValue = tr("接続情報を入力してください。","Enter the connection details.","Verbindungsdaten eingeben.")
            return
        }
        guard verify(url)==summary.stringValue else {
            selected = nil
            summary.stringValue = "—"
            state.stringValue = tr("ZIPを再選択してください。","Reselect ZIP.","ZIP erneut wählen.")
            lock(false)
            return
        }
        let op = ["","inspect","deploy","remove"][sender.tag]
        let language = lang == "ja" ? "ja" : lang == "de" ? "de" : "en"
        let request = [language,op,ip.stringValue,user.stringValue,Data(password.stringValue.utf8).base64EncodedString()].joined(separator:"\n")+"\n"
        password.stringValue = ""
        lock(true)
        log.string = ""
        state.stringValue = tr("処理中…","Working…","In Arbeit…")
        DispatchQueue.global(qos:.userInitiated).async { [self] in
            let proc = Process(), input = Pipe(), output = Pipe()
            proc.executableURL = helper
            proc.arguments = ["--session",url.path]
            proc.standardInput = input
            proc.standardOutput = output
            proc.standardError = FileHandle.nullDevice
            var done = false
            do {
                try proc.run()
                let writer = input.fileHandleForWriting
                try writer.write(contentsOf:Data(request.utf8))
                var buffer = Data()
                while true {
                    let chunk = output.fileHandleForReading.availableData
                    if chunk.isEmpty { break }
                    buffer.append(chunk)
                    while let i = buffer.firstIndex(of:10) {
                        let line = String(decoding:buffer[..<i],as:UTF8.self)
                        buffer.removeSubrange(...i)
                        let pair = line.split(separator:" ",maxSplits:1,omittingEmptySubsequences:false)
                        guard pair.count==2, let data=Data(base64Encoded:String(pair[1])) else { throw CocoaError(.fileReadCorruptFile) }
                        let kind=String(pair[0]), msg=String(decoding:data,as:UTF8.self)
                        if kind=="HOST" || kind=="PLAN" {
                            let yes = DispatchQueue.main.sync { self.ask(kind=="HOST",msg) }
                            try writer.write(contentsOf:Data((yes ? "YES\n" : "NO\n").utf8))
                        } else {
                            if kind=="DONE" { done = true }
                            DispatchQueue.main.async {
                                self.log.string += msg+"\n"
                                self.log.scrollToEndOfDocument(nil)
                            }
                        }
                    }
                }
            } catch { done = false }
            input.fileHandleForWriting.closeFile()
            if proc.isRunning { proc.waitUntilExit() }
            let success = done && proc.terminationStatus==0
            DispatchQueue.main.async {
                self.lock(false)
                self.state.stringValue = success ? tr("処理が完了しました。","Finished.","Abgeschlossen.")
                    : tr("中止または失敗。下の記録をご確認ください。","Cancelled or failed. Check messages below.","Abgebrochen oder fehlgeschlagen. Meldungen prüfen.")
            }
        }
    }
}
let controller = Controller()
app.delegate = controller
controller.setup()
if CommandLine.arguments.count==3 && CommandLine.arguments[1]=="--smoke" {
    guard controller.buttons.count==4, !controller.buttons[2].isEnabled,
          let actual=verify(URL(fileURLWithPath:CommandLine.arguments[2])),
          actual.contains("Supra Live v0.8.6 R10") else { exit(1) }
    print("PASS AppKit window and bundled verifier")
    exit(0)
}
let bar = NSMenu()
let appMenu = NSMenu()
appMenu.addItem(withTitle:tr("終了","Quit","Beenden"),action:#selector(NSApplication.terminate(_:)),keyEquivalent:"q")
let item = NSMenuItem()
bar.addItem(item)
item.submenu = appMenu
let edit = NSMenu(title:tr("編集","Edit","Bearbeiten"))
for (title,action,key) in [("Cut","cut:","x"),("Copy","copy:","c"),("Paste","paste:","v"),("Select All","selectAll:","a")] {
    edit.addItem(withTitle:title,action:NSSelectorFromString(action),keyEquivalent:key)
}
let editItem = NSMenuItem()
bar.addItem(editItem)
editItem.submenu = edit
app.mainMenu = bar
controller.window.makeKeyAndOrderFront(nil)
app.activate(ignoringOtherApps:true)
app.run()
