#!/bin/bash
set -eu
cd "$(dirname "$0")"
app="../Personel Görev Takip Ekip.app/Contents"
mkdir -p "$app/MacOS" "$app/Resources"
cp server.py index.html "$app/Resources/"
cp Icon.icns "$app/Resources/" 
cat > "$app/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<plist version="1.0"><dict>
<key>CFBundleExecutable</key><string>Gorev</string>
<key>CFBundleName</key><string>Personel Görev Takip Ekip</string>
<key>CFBundleIdentifier</key><string>com.ygtmmc94.GorevTakipEkip</string>
<key>CFBundlePackageType</key><string>APPL</string>
<key>CFBundleIconFile</key><string>Icon</string>
<key>CFBundleVersion</key><string>1</string>
<key>CFBundleShortVersionString</key><string>2.0</string>
<key>NSLocalNetworkUsageDescription</key><string>Ekip üyelerinin yerel ağ üzerinden panoya erişmesini sağlar.</string><key>NSAppTransportSecurity</key><dict><key>NSAllowsLocalNetworking</key><true/></dict><key>NSHighResolutionCapable</key><true/>
</dict></plist>
PLIST
swiftc -module-cache-path ../.build/modules main.swift -o "$app/MacOS/Gorev"
codesign --force --sign - "${app%/Contents}"
