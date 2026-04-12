#!/bin/bash
set -e

# Configuration
APP_NAME="CodeMade Clock"
BUNDLE_ID="com.codemade.clockvalonia"
EXECUTABLE="CodeMade.Clock.App"
OUTPUT_DIR="${OUTPUT_DIR:-./output}"
PUBLISH_DIR="${OUTPUT_DIR}/macos-arm64"
APP_BUNDLE="${OUTPUT_DIR}/${APP_NAME}.app"

# Get version from .version file if it exists
if [ -f ".version" ]; then
    source .version
    VERSION="${ASSEMBLY_VERSION:-1.0.0}"
else
    VERSION="1.0.0"
fi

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

# Copy icon if it exists (AppIcon.icns)
if [ -f "AppIcon.icns" ]; then
    cp "AppIcon.icns" "${APP_BUNDLE}/Contents/Resources/"
    echo "Icon copied."
elif [ -f "src/CodeMade.Clock.App/Assets/AppIcon.icns" ]; then
    cp "src/CodeMade.Clock.App/Assets/AppIcon.icns" "${APP_BUNDLE}/Contents/Resources/"
    echo "Icon copied from Assets."
else
    echo "Warning: No AppIcon.icns found. App will use default icon."
fi

# Create PkgInfo file
echo "APPL????" > "${APP_BUNDLE}/Contents/PkgInfo"

echo "App bundle created: ${APP_BUNDLE}"
echo "To test on macOS, copy this .app bundle to a Mac and run it."
