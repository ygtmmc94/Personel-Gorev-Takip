import Cocoa
import WebKit

let test = CommandLine.arguments.contains("--test")
let directory = test ? URL(fileURLWithPath:FileManager.default.currentDirectoryPath) : FileManager.default.urls(for:.applicationSupportDirectory,in:.userDomainMask)[0].appendingPathComponent("PersonelGorevTakip")
let dataURL = directory.appendingPathComponent("pano.json")
class App: NSObject, NSApplicationDelegate, WKScriptMessageHandler, WKNavigationDelegate {
 let process=Process()
 let channel=Pipe()
 var window:NSWindow!
 var web:WKWebView!
 func applicationDidFinishLaunching(_ notification:Notification) {
    let menu = NSMenu()
    NSApp.mainMenu = menu
    for (title, items) in [("Görev Takip",[("Gizle","hide:","h"),("Çık","terminate:","q")]),("Düzen",[("Geri al","undo:","z"),("Kes","cut:","x"),("Kopyala","copy:","c"),("Yapıştır","paste:","v"),("Tümünü seç","selectAll:","a")]),("Pencere",[("Simge durumuna küçült","performMiniaturize:","m"),("Kapat","performClose:","w")])] {
        let sub = NSMenu(title:title)
        menu.addItem(withTitle:title,action:nil,keyEquivalent:"").submenu=sub
        for (name,action,key) in items { sub.addItem(withTitle:name,action:NSSelectorFromString(action),keyEquivalent:key) }
    }
    let config = WKWebViewConfiguration()
    config.websiteDataStore = .nonPersistent()
    config.userContentController.add(self,name:"backup")
    let secret=UUID().uuidString
    let out=Pipe()
    process.executableURL=URL(fileURLWithPath:"/usr/bin/python3")
    process.arguments=["-I","-B",Bundle.main.path(forResource:"server",ofType:"py")!,directory.path,test ? "test":"app"]
    process.standardInput=channel
    process.standardOutput=out
    do {
        try process.run()
        channel.fileHandleForWriting.write(Data((secret+"\n").utf8))
    } catch { NSAlert(error:error).runModal();exit(1) }
    guard let port=Int(String(decoding:out.fileHandleForReading.availableData,as:UTF8.self).trimmingCharacters(in:.whitespacesAndNewlines)) else {
        let alert=NSAlert()
        alert.messageText="Ekip sunucusu başlatılamadı. Açık bir Ekip penceresi varsa onu kullan."
        alert.runModal()
        exit(1)
    }
    let source="window.desktopKey='"+secret+"';"
    config.userContentController.addUserScript(WKUserScript(source:source,injectionTime:.atDocumentStart,forMainFrameOnly:true))
    web=WKWebView(frame:.zero,configuration:config)
    web.navigationDelegate=self
    let screen=NSScreen.main!.visibleFrame
    window=NSWindow(contentRect:NSRect(x:0,y:0,width:min(1380,screen.width-48),height:min(860,screen.height-72)),styleMask:[.titled,.closable,.miniaturizable,.resizable],backing:.buffered,defer:false)
    window.title="Personel Görev Takip · Ekip"
    window.contentMinSize=NSSize(width:940,height:590)
    window.contentView=web
    window.center()
    window.makeKeyAndOrderFront(nil)
    NSApp.activate(ignoringOtherApps:true)
    web.load(URLRequest(url:URL(string:"http://127.0.0.1:\(port)/")!))
    if test { DispatchQueue.main.asyncAfter(deadline:.now()+30){exit(2)} }
 }
 func webView(_ view:WKWebView,didFinish navigation:WKNavigation!) {
    if test {
        view.callAsyncJavaScript(try! String(contentsOf:directory.appendingPathComponent("tests.js"),encoding:.utf8),arguments:[:],in:nil,in:.page) { result in
            print(result)
            guard case .success(let value)=result,value as? String=="ok" else {exit(1)}
            DispatchQueue.main.asyncAfter(deadline:.now()+0.5) {
                view.takeSnapshot(with:nil){ img,_ in
                    if let img=img { try? img.tiffRepresentation?.write(to:directory.appendingPathComponent("test.tif")) }
                    exit(0)
                }
            }
        }
    }
 }
 func userContentController(_ controller:WKUserContentController,didReceive message:WKScriptMessage){
    guard let value=message.body as? String else{return}
    let panel=NSSavePanel()
    panel.nameFieldStringValue="Pano.json"
    if panel.runModal() == .OK, let url=panel.url {
        do {try Data(value.utf8).write(to:url,options:.atomic)}catch{NSAlert(error:error).runModal()}
    }
 }
 func applicationWillTerminate(_ n:Notification) {channel.fileHandleForWriting.closeFile()}
 func applicationShouldTerminateAfterLastWindowClosed(_ sender:NSApplication)->Bool{true}
}
let app=NSApplication.shared
let delegate=App()
app.delegate=delegate
app.setActivationPolicy(.regular)
app.run()
