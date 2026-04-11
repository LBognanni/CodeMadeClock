#!/bin/bash
set -e

OUTPUT_DIR="${OUTPUT_DIR:-./output}"
PUBLISH_DIR="${OUTPUT_DIR}/linux"

# Get version
if [ -f ".version" ]; then
    source .version
    VERSION="${ASSEMBLY_VERSION:-1.0.0}"
else
    VERSION="1.0.0"
fi

# Download appimagetool
APPIMAGETOOL="appimagetool-x86_64.AppImage"
if [ ! -f "$APPIMAGETOOL" ]; then
    wget -q "https://github.com/AppImage/appimagetool/releases/download/continuous/${APPIMAGETOOL}"
    chmod +x "$APPIMAGETOOL"
fi

# Create AppDir
APP_DIR="ClockValonia.AppDir"
rm -rf "$APP_DIR"
mkdir -p "${APP_DIR}/usr/bin"

cp -r "${PUBLISH_DIR}/"* "${APP_DIR}/usr/bin/"
chmod +x "${APP_DIR}/usr/bin/CodeMade.Clock.App"

# AppRun
cat > "${APP_DIR}/AppRun" << 'APPRUN'
#!/bin/bash
SELF=$(readlink -f "$0")
HERE=${SELF%/*}
export LD_LIBRARY_PATH="${HERE}/usr/bin/:${LD_LIBRARY_PATH}"
exec "${HERE}/usr/bin/CodeMade.Clock.App" "$@"
APPRUN
chmod +x "${APP_DIR}/AppRun"

# Desktop entry
cat > "${APP_DIR}/clockvalonia.desktop" << 'DESKTOP'
[Desktop Entry]
Type=Application
Name=ClockValonia
Comment=Desktop clock with vector graphics
Exec=CodeMade.Clock.App
Icon=clockvalonia
Terminal=false
Categories=Utility;Clock;
DESKTOP

# Icon (use project icon or generate a placeholder)
if [ -f "icons/icon-256.png" ]; then
    cp "icons/icon-256.png" "${APP_DIR}/clockvalonia.png"
elif [ -f "icon.png" ]; then
    cp "icon.png" "${APP_DIR}/clockvalonia.png"
else
    echo "Warning: No icon found, AppImage will have no icon"
    # create a 1x1 transparent PNG as placeholder
    printf '\x89PNG\r\n\x1a\n' > "${APP_DIR}/clockvalonia.png"
fi

# Build
APPIMAGE_NAME="ClockValonia-${VERSION}-x86_64.AppImage"
ARCH=x86_64 ./"$APPIMAGETOOL" "$APP_DIR" "${OUTPUT_DIR}/${APPIMAGE_NAME}"

rm -rf "$APP_DIR"
echo "AppImage created: ${OUTPUT_DIR}/${APPIMAGE_NAME}"
