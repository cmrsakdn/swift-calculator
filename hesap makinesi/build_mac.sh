#!/bin/zsh
set -euo pipefail

SCRIPT_DIR="${0:A:h}"
APP_DIR="$SCRIPT_DIR/HesapMakinesi.app"
MACOS_DIR="$APP_DIR/Contents/MacOS"
RESOURCES_DIR="$APP_DIR/Contents/Resources"
MODULE_CACHE="/tmp/swift-module-cache"
ICONSET_DIR="/tmp/HesapMakinesi.iconset"

mkdir -p "$MACOS_DIR" "$RESOURCES_DIR" "$MODULE_CACHE"

echo "1/4 Compiling HesapMakinesi..."
swiftc -O \
    -module-cache-path "$MODULE_CACHE" \
    -framework AppKit \
    -framework SwiftUI \
    -framework Foundation \
    "$SCRIPT_DIR/Sources/CalculatorEngine.swift" \
    "$SCRIPT_DIR/Sources/HesapMakinesiApp.swift" \
    -o "$MACOS_DIR/HesapMakinesi"

echo "2/4 Generating Info.plist..."
cat > "$APP_DIR/Contents/Info.plist" << 'EOF'
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleDevelopmentRegion</key>
    <string>tr</string>
    <key>CFBundleDisplayName</key>
    <string>Hesap Makinesi</string>
    <key>CFBundleExecutable</key>
    <string>HesapMakinesi</string>
    <key>CFBundleIconFile</key>
    <string>AppIcon</string>
    <key>CFBundleIdentifier</key>
    <string>com.hesapmakinesi.mac</string>
    <key>CFBundleInfoDictionaryVersion</key>
    <string>6.0</string>
    <key>CFBundleName</key>
    <string>Hesap Makinesi</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>CFBundleShortVersionString</key>
    <string>1.0</string>
    <key>CFBundleVersion</key>
    <string>1</string>
    <key>LSApplicationCategoryType</key>
    <string>public.app-category.utilities</string>
    <key>LSMinimumSystemVersion</key>
    <string>14.0</string>
    <key>NSHighResolutionCapable</key>
    <true/>
    <key>NSPrincipalClass</key>
    <string>NSApplication</string>
</dict>
</plist>
EOF

echo "3/4 Generating AppIcon.icns..."
cat > /tmp/generate_calc_icon.swift << 'EOF'
import CoreGraphics
import Foundation
import ImageIO
import UniformTypeIdentifiers

let outFile = CommandLine.arguments[1]
let specs: [(Int, String)] = [
    (16, "icp4"),
    (32, "icp5"),
    (32, "ic11"),
    (64, "icp6"),
    (64, "ic12"),
    (128, "ic07"),
    (256, "ic13"),
    (256, "ic08"),
    (512, "ic14"),
    (512, "ic09"),
    (1024, "ic10")
]

let cs = CGColorSpaceCreateDeviceRGB()
var pngCache: [Int: Data] = [:]

func renderPNG(px: Int) -> Data? {
    if let cached = pngCache[px] { return cached }
    let size = CGFloat(px)
    guard let ctx = CGContext(
        data: nil,
        width: px,
        height: px,
        bitsPerComponent: 8,
        bytesPerRow: 0,
        space: cs,
        bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue
    ) else { return nil }

    ctx.clear(CGRect(x: 0, y: 0, width: size, height: size))

    let pad = size * 0.09
    let rect = CGRect(x: pad, y: pad, width: size - pad * 2, height: size - pad * 2)
    let radius = rect.width * 0.225
    let path = CGPath(roundedRect: rect, cornerWidth: radius, cornerHeight: radius, transform: nil)

    ctx.saveGState()
    ctx.addPath(path)
    ctx.clip()
    let bgColors = [
        CGColor(red: 0.14, green: 0.16, blue: 0.23, alpha: 1.0),
        CGColor(red: 0.08, green: 0.09, blue: 0.13, alpha: 1.0)
    ] as CFArray
    if let grad = CGGradient(colorsSpace: cs, colors: bgColors, locations: [0.0, 1.0]) {
        ctx.drawLinearGradient(grad, start: CGPoint(x: size / 2, y: size), end: CGPoint(x: size / 2, y: 0), options: [])
    }

    let innerPad = rect.minX + rect.width * 0.12
    let gap = rect.width * 0.06
    let tileW = (rect.width * 0.76 - gap) / 2
    let tileR = tileW * 0.28

    let tiles: [(CGRect, CGColor)] = [
        (CGRect(x: innerPad, y: innerPad + tileW + gap, width: tileW, height: tileW), CGColor(red: 0.20, green: 0.23, blue: 0.33, alpha: 1.0)),
        (CGRect(x: innerPad + tileW + gap, y: innerPad + tileW + gap, width: tileW, height: tileW), CGColor(red: 0.20, green: 0.23, blue: 0.33, alpha: 1.0)),
        (CGRect(x: innerPad, y: innerPad, width: tileW, height: tileW), CGColor(red: 0.20, green: 0.23, blue: 0.33, alpha: 1.0)),
        (CGRect(x: innerPad + tileW + gap, y: innerPad, width: tileW, height: tileW), CGColor(red: 0.39, green: 0.40, blue: 0.95, alpha: 1.0))
    ]

    for (tileRect, tileColor) in tiles {
        let tPath = CGPath(roundedRect: tileRect, cornerWidth: tileR, cornerHeight: tileR, transform: nil)
        ctx.setFillColor(tileColor)
        ctx.addPath(tPath)
        ctx.fillPath()
    }

    ctx.setStrokeColor(CGColor(red: 0.97, green: 0.98, blue: 1.0, alpha: 1.0))
    ctx.setLineWidth(max(1.2, size * 0.042))
    ctx.setLineCap(.round)

    func drawLine(_ x1: CGFloat, _ y1: CGFloat, _ x2: CGFloat, _ y2: CGFloat) {
        ctx.beginPath()
        ctx.move(to: CGPoint(x: x1, y: y1))
        ctx.addLine(to: CGPoint(x: x2, y: y2))
        ctx.strokePath()
    }

    let arm = tileW * 0.23

    let tl = CGPoint(x: tiles[0].0.midX, y: tiles[0].0.midY)
    drawLine(tl.x - arm, tl.y, tl.x + arm, tl.y)
    drawLine(tl.x, tl.y - arm, tl.x, tl.y + arm)

    let tr = CGPoint(x: tiles[1].0.midX, y: tiles[1].0.midY)
    drawLine(tr.x - arm, tr.y, tr.x + arm, tr.y)

    let bl = CGPoint(x: tiles[2].0.midX, y: tiles[2].0.midY)
    let diag = arm * 0.78
    drawLine(bl.x - diag, bl.y - diag, bl.x + diag, bl.y + diag)
    drawLine(bl.x - diag, bl.y + diag, bl.x + diag, bl.y - diag)

    let br = CGPoint(x: tiles[3].0.midX, y: tiles[3].0.midY)
    let eqOff = arm * 0.48
    drawLine(br.x - arm, br.y + eqOff, br.x + arm, br.y + eqOff)
    drawLine(br.x - arm, br.y - eqOff, br.x + arm, br.y - eqOff)

    ctx.restoreGState()

    ctx.setStrokeColor(CGColor(red: 1, green: 1, blue: 1, alpha: 0.14))
    ctx.setLineWidth(max(1.0, size * 0.012))
    ctx.addPath(path)
    ctx.strokePath()

    guard let image = ctx.makeImage() else { return nil }
    let mutableData = NSMutableData()
    guard let dest = CGImageDestinationCreateWithData(mutableData, UTType.png.identifier as CFString, 1, nil) else {
        return nil
    }
    CGImageDestinationAddImage(dest, image, nil)
    guard CGImageDestinationFinalize(dest) else { return nil }
    let data = mutableData as Data
    pngCache[px] = data
    return data
}

func appendUInt32BE(_ data: inout Data, _ value: UInt32) {
    var be = value.bigEndian
    withUnsafeBytes(of: &be) { data.append(contentsOf: $0) }
}

var body = Data()
for (px, code) in specs {
    guard let png = renderPNG(px: px) else { continue }
    body.append(contentsOf: code.utf8)
    appendUInt32BE(&body, UInt32(8 + png.count))
    body.append(png)
}

var icns = Data()
icns.append(contentsOf: "icns".utf8)
appendUInt32BE(&icns, UInt32(8 + body.count))
icns.append(body)

try icns.write(to: URL(fileURLWithPath: outFile))
EOF

swiftc -O -module-cache-path "$MODULE_CACHE" -framework CoreGraphics -framework ImageIO -framework UniformTypeIdentifiers /tmp/generate_calc_icon.swift -o /tmp/generate_calc_icon
/tmp/generate_calc_icon "$RESOURCES_DIR/AppIcon.icns"
rm -rf "$ICONSET_DIR" /tmp/generate_calc_icon.swift /tmp/generate_calc_icon

echo "4/4 Ad-hoc signing HesapMakinesi.app..."
codesign --force --deep --sign - "$APP_DIR"

echo "Build succeeded: $APP_DIR"
