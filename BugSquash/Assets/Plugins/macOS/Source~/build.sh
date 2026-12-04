#!/bin/bash
# Builds BugSquashHaptics.bundle (universal arm64 + x86_64, macOS 11+) next to this folder.
# Usage: bash Assets/Plugins/macOS/Source~/build.sh
# Restart Unity after rebuilding: the Editor keeps a loaded native plugin in memory.
set -euo pipefail

HERE="$(cd "$(dirname "$0")" && pwd)"
BUNDLE="$HERE/../BugSquashHaptics.bundle"
SDK="$(xcrun --sdk macosx --show-sdk-path)"

rm -rf "$BUNDLE"
mkdir -p "$BUNDLE/Contents/MacOS"

xcrun clang -bundle -fobjc-arc -O2 -Wall \
  -isysroot "$SDK" -mmacosx-version-min=11.0 -arch arm64 -arch x86_64 \
  -framework Foundation -framework GameController -framework CoreHaptics \
  "$HERE/BugSquashHaptics.m" -o "$BUNDLE/Contents/MacOS/BugSquashHaptics"

cat > "$BUNDLE/Contents/Info.plist" <<'PLIST'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
  <key>CFBundleExecutable</key><string>BugSquashHaptics</string>
  <key>CFBundleIdentifier</key><string>com.bugsquash.haptics</string>
  <key>CFBundleName</key><string>BugSquashHaptics</string>
  <key>CFBundlePackageType</key><string>BNDL</string>
  <key>CFBundleShortVersionString</key><string>1.0</string>
  <key>CFBundleVersion</key><string>1</string>
  <key>LSMinimumSystemVersion</key><string>11.0</string>
</dict>
</plist>
PLIST

codesign --force --sign - "$BUNDLE"
echo "Built $BUNDLE"
