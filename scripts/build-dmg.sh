#!/bin/bash
set -e

# This script must be run on macOS
if [[ "$(uname)" != "Darwin" ]]; then
    echo "Error: This script must be run on macOS"
    exit 1
fi

# Configuration
APP_NAME="ClockValonia"
OUTPUT_DIR="${OUTPUT_DIR:-./output}"
APP_BUNDLE="${OUTPUT_DIR}/${APP_NAME}.app"

# Get version
if [ -f ".version" ]; then
    source .version
    VERSION="${ASSEMBLY_VERSION:-1.0.0}"
else
    VERSION="1.0.0"
fi

DMG_NAME="${APP_NAME}-${VERSION}-arm64.dmg"
DMG_PATH="${OUTPUT_DIR}/${DMG_NAME}"

echo "Creating DMG: ${DMG_NAME}..."

# Check if app bundle exists
if [ ! -d "${APP_BUNDLE}" ]; then
    echo "Error: App bundle not found at ${APP_BUNDLE}"
    echo "Run 'task publish-macos' first."
    exit 1
fi

# Remove existing DMG
rm -f "${DMG_PATH}"

# Check if create-dmg is available (preferred)
if command -v create-dmg &> /dev/null; then
    echo "Using create-dmg for polished DMG..."
    create-dmg \
        --volname "${APP_NAME}" \
        --window-pos 200 120 \
        --window-size 600 400 \
        --icon-size 100 \
        --icon "${APP_NAME}.app" 175 190 \
        --hide-extension "${APP_NAME}.app" \
        --app-drop-link 425 190 \
        "${DMG_PATH}" \
        "${APP_BUNDLE}"
else
    echo "create-dmg not found, using hdiutil for basic DMG..."
    echo "For a polished DMG, install create-dmg: brew install create-dmg"

    # Create temporary directory for DMG contents
    DMG_TEMP="${OUTPUT_DIR}/dmg-temp"
    rm -rf "${DMG_TEMP}"
    mkdir -p "${DMG_TEMP}"

    # Copy app bundle
    cp -r "${APP_BUNDLE}" "${DMG_TEMP}/"

    # Create symbolic link to Applications
    ln -s /Applications "${DMG_TEMP}/Applications"

    # Create DMG
    hdiutil create -volname "${APP_NAME}" \
        -srcfolder "${DMG_TEMP}" \
        -ov -format UDZO \
        "${DMG_PATH}"

    # Cleanup
    rm -rf "${DMG_TEMP}"
fi

echo "DMG created: ${DMG_PATH}"
