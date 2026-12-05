#!/bin/bash
set -e

# Configuration
APP_NAME="CodeMade Clock"
BUNDLE_ID="com.codemade.codemade-clock"
EXECUTABLE="CodeMade.Clock.App"
OUTPUT_DIR="${OUTPUT_DIR:-./output}"
PUBLISH_DIR="${OUTPUT_DIR}/macos-arm64"
APP_BUNDLE="${OUTPUT_DIR}/${APP_NAME}.app"

# Version for CFBundleVersion, which must be numeric (x.y.z): passed in by the Taskfile,
# or read from src/Directory.Build.props
VERSION="${VERSION:-$(sed -n 's:.*<VersionPrefix>\(.*\)</VersionPrefix>.*:\1:p' src/Directory.Build.props)}"

echo "Building ${APP_NAME}.app version ${VERSION}..."

# Clean previous bundle
rm -rf "${APP_BUNDLE}"

# Create app bundle structure
mkdir -p "${APP_BUNDLE}/Contents/MacOS"
mkdir -p "${APP_BUNDLE}/Contents/Resources"

# Copy published files to MacOS directory
echo "Copying application files..."
cp -r "${PUBLISH_DIR}/"* "${APP_BUNDLE}/Contents/MacOS/"

# Make the main executable... executable
chmod +x "${APP_BUNDLE}/Contents/MacOS/${EXECUTABLE}"

# Create Info.plist with correct version
echo "Creating Info.plist..."
cat > "${APP_BUNDLE}/Contents/Info.plist" << EOF
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
    <key>CFBundleName</key>
    <string>${APP_NAME}</string>
    <key>CFBundleDisplayName</key>
    <string>${APP_NAME}</string>
    <key>CFBundleIdentifier</key>
    <string>${BUNDLE_ID}</string>
    <key>CFBundleVersion</key>
    <string>${VERSION}</string>
    <key>CFBundleShortVersionString</key>
    <string>${VERSION}</string>
    <key>CFBundlePackageType</key>
    <string>APPL</string>
    <key>CFBundleSignature</key>
    <string>????</string>
    <key>CFBundleExecutable</key>
    <string>${EXECUTABLE}</string>
    <key>CFBundleIconFile</key>
    <string>AppIcon</string>
    <key>LSMinimumSystemVersion</key>
    <string>11.0</string>
    <key>NSHighResolutionCapable</key>
    <true/>
    <key>NSHumanReadableCopyright</key>
    <string>Copyright (c) CodeMade. All rights reserved.</string>
    <key>LSApplicationCategoryType</key>
    <string>public.app-category.utilities</string>
</dict>
</plist>
EOF

# Generate AppIcon.icns from SVG source
ICNS_PATH="${APP_BUNDLE}/Contents/Resources/AppIcon.icns"
if [ -f "icon.min.svg" ] && command -v iconutil &> /dev/null; then
    echo "Generating AppIcon.icns from icon.min.svg..."
    ICON_TMP="$(mktemp -d)"
    ICONSET_DIR="${ICON_TMP}/AppIcon.iconset"
    mkdir -p "${ICONSET_DIR}"
    for size in 16 32 64 128 256 512; do
        sips -s format png --resampleHeightWidth "${size}" "${size}" "icon.min.svg" \
            --out "${ICON_TMP}/icon-${size}.png" > /dev/null
    done
    cp "${ICON_TMP}/icon-16.png"  "${ICONSET_DIR}/icon_16x16.png"
    cp "${ICON_TMP}/icon-32.png"  "${ICONSET_DIR}/icon_16x16@2x.png"
    cp "${ICON_TMP}/icon-32.png"  "${ICONSET_DIR}/icon_32x32.png"
    cp "${ICON_TMP}/icon-64.png"  "${ICONSET_DIR}/icon_32x32@2x.png"
    cp "${ICON_TMP}/icon-128.png" "${ICONSET_DIR}/icon_128x128.png"
    cp "${ICON_TMP}/icon-256.png" "${ICONSET_DIR}/icon_128x128@2x.png"
    cp "${ICON_TMP}/icon-256.png" "${ICONSET_DIR}/icon_256x256.png"
    cp "${ICON_TMP}/icon-512.png" "${ICONSET_DIR}/icon_256x256@2x.png"
    cp "${ICON_TMP}/icon-512.png" "${ICONSET_DIR}/icon_512x512.png"
    iconutil -c icns "${ICONSET_DIR}" -o "${ICNS_PATH}"
    rm -rf "${ICON_TMP}"
    echo "Icon generated."
elif [ -f "AppIcon.icns" ]; then
    cp "AppIcon.icns" "${ICNS_PATH}"
    echo "Icon copied."
elif [ -f "src/CodeMade.Clock.App/Assets/AppIcon.icns" ]; then
    cp "src/CodeMade.Clock.App/Assets/AppIcon.icns" "${ICNS_PATH}"
    echo "Icon copied from Assets."
else
    echo "Warning: No icon source found. App will use default icon."
fi

# Create PkgInfo file
echo "APPL????" > "${APP_BUNDLE}/Contents/PkgInfo"

# Ad-hoc code sign the bundle so Gatekeeper doesn't reject it as "damaged"
echo "Code signing (ad-hoc)..."
codesign --force --deep --sign - "${APP_BUNDLE}"
echo "Code signing done."

echo "App bundle created: ${APP_BUNDLE}"
echo "To test on macOS, copy this .app bundle to a Mac and run it."
