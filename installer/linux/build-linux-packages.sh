#!/usr/bin/env bash
set -euo pipefail

# Build Linux Vampix binary (if not already built) and package .deb (Debian) and/or .rpm (Fedora 44).
# Usage:
#   ./installer/linux/build-linux-packages.sh [all|build|deb|rpm]

MODE="${1:-all}"
VERSION="0.7.2"
ARCH_DEB="amd64"
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
DIST="$ROOT/dist"
LINUX_BIN="$DIST/vampix-linux-x64"
WGPU_SO="$DIST/libwgpu_native.so"
WGPU_VER="v29.0.1.1"
WGPU_DIR="$HOME/.local/share/vampix-wgpu-${WGPU_VER}"

mkdir -p "$DIST"

ensure_wgpu_native() {
    local zip="$ROOT/.tools/wgpu-${WGPU_VER}-linux-x86_64-release.zip"
    local url="https://github.com/gfx-rs/wgpu-native/releases/download/${WGPU_VER}/wgpu-linux-x86_64-release.zip"
    mkdir -p "$ROOT/.tools"
    if [[ ! -f "$zip" ]]; then
        echo "=== Downloading wgpu-native ${WGPU_VER} Linux x86_64 ==="
        curl -fL "$url" -o "$zip"
    fi
    if [[ ! -f "$WGPU_DIR/include/webgpu/webgpu.h" || ! -f "$WGPU_DIR/lib/libwgpu_native.so" ]]; then
        echo "=== Extracting wgpu-native ${WGPU_VER} ==="
        rm -rf "$WGPU_DIR"
        mkdir -p "$WGPU_DIR"
        if command -v unzip >/dev/null 2>&1; then
            unzip -q "$zip" -d "$WGPU_DIR"
        elif command -v python3 >/dev/null 2>&1; then
            python3 -m zipfile -e "$zip" "$WGPU_DIR"
        else
            echo "ERROR: Neither unzip nor python3 found to extract $zip." >&2
            return 1
        fi
    fi
    if [[ ! -f "$WGPU_DIR/include/webgpu/webgpu.h" || ! -f "$WGPU_DIR/lib/libwgpu_native.so" ]]; then
        echo "ERROR: wgpu-native archive missing include/webgpu/webgpu.h or lib/libwgpu_native.so." >&2
        return 1
    fi
    cp -f "$WGPU_DIR/lib/libwgpu_native.so" "$WGPU_SO"
    chmod 0755 "$WGPU_SO"

    local cc_wrap="$WGPU_DIR/wgpu-cc"
    cat > "$cc_wrap" << EOF
#!/bin/sh
exec clang -DUI_LINUX_HAS_WGPU=1 -I"${WGPU_DIR}/include" -L"${WGPU_DIR}/lib" -Wl,-rpath,'\$ORIGIN' -Wl,-rpath,/usr/lib/vampix "\$@"
EOF
    chmod 0755 "$cc_wrap"
    export BLOOD_CC="$cc_wrap"
}

build_linux_binary() {
    if [[ -x "$LINUX_BIN" && -f "$WGPU_SO" && "${FORCE_REBUILD:-0}" != "1" ]]; then
        echo "Using existing Linux binary: $LINUX_BIN"
        return 0
    fi

    ensure_wgpu_native

    BLOOD_BIN="${BLOOD_BIN:-$(command -v blood || true)}"
    if [[ -z "$BLOOD_BIN" ]]; then
        for cand in \
            "$HOME/.local/bin/blood" \
            "$ROOT/.tools/blood-0.0.30-linux/bin/blood" \
            "/usr/local/bin/blood"; do
            if [[ -x "$cand" ]]; then
                BLOOD_BIN="$cand"
                break
            fi
        done
    fi

    if [[ -z "$BLOOD_BIN" ]]; then
        local linux_dir="$HOME/.local/share/vampix-blood-0.0.30-linux"
        local tgz="$ROOT/.tools/blood-0.0.30-linux-x86_64.tar.gz"
        local expected_sha="0c5e90877eda2a174500dbe02f37b35b0c5e771a7e60919b3eb42cb517fd7e84"
        local url="https://github.com/anomalyco/blood/releases/download/v0.0.30/blood-0.0.30-linux-x86_64.tar.gz"
        mkdir -p "$ROOT/.tools"
        if [[ ! -f "$tgz" ]]; then
            echo "=== Downloading Blood 0.0.30 Linux x86_64 toolchain ==="
            curl -fL "$url" -o "$tgz"
        fi
        if [[ ! -x "$linux_dir/bin/blood" && ! -x "$linux_dir/blood" ]]; then
            echo "${expected_sha}  ${tgz}" | sha256sum -c -
            rm -rf "$linux_dir"
            mkdir -p "$linux_dir"
            tar -xzf "$tgz" -C "$linux_dir"
        fi
        BLOOD_BIN="$(find "$linux_dir" -maxdepth 3 -type f -name blood | head -n 1 || true)"
        if [[ -z "$BLOOD_BIN" ]]; then
            echo "ERROR: Extracted $tgz but could not locate 'blood' binary." >&2
            return 1
        fi
        chmod +x "$BLOOD_BIN"
    fi

    if [[ -z "${BLOOD_STD_STORE:-}" ]]; then
        local bin_dir
        bin_dir="$(cd "$(dirname "$BLOOD_BIN")" && pwd)"
        if [[ -d "$bin_dir/../share/blood/std-store" ]]; then
            export BLOOD_STD_STORE="$bin_dir/../share/blood/std-store"
        elif [[ -d "$bin_dir/share/blood/std-store" ]]; then
            export BLOOD_STD_STORE="$bin_dir/share/blood/std-store"
        fi
    fi

    export BLOOD_CACHE_DIR="${BLOOD_CACHE_DIR:-$HOME/.cache/vampix-blood}"
    export BLOOD_DB="${BLOOD_DB:-$HOME/.local/share/vampix-blood-db}"
    mkdir -p "$BLOOD_CACHE_DIR" "$BLOOD_DB"

    echo "=== Building Vampix Linux binary with $BLOOD_BIN (wgpu-native ${WGPU_VER}) ==="
    if ! (cd "$ROOT" && "$BLOOD_BIN" build vampix.main --release -o "$LINUX_BIN"); then
        echo "ERROR: Linux build failed. Ensure Linux GUI dev libraries are installed in WSL Debian:" >&2
        echo "  sudo apt update && sudo apt install -y clang lld pkg-config libwayland-dev libxcb1-dev libxcb-keysyms1-dev libxkbcommon-dev libfreetype-dev libharfbuzz-dev libfontconfig1-dev" >&2
        return 1
    fi
    chmod 0755 "$LINUX_BIN"
    echo "Built: $LINUX_BIN (with bundled $WGPU_SO)"
}

prepare_icon_256() {
    local out="$1"
    if command -v python3 >/dev/null 2>&1 && python3 -c "import PIL" >/dev/null 2>&1; then
        python3 -c "from PIL import Image; Image.open('$ROOT/assets/vampix-logo.png').resize((256,256), Image.LANCZOS).save('$out')"
    elif command -v convert >/dev/null 2>&1; then
        convert "$ROOT/assets/vampix-logo.png" -resize 256x256 "$out"
    else
        cp "$ROOT/assets/vampix-logo.png" "$out"
    fi
}

build_deb() {
    if [[ ! -x "$LINUX_BIN" ]]; then
        echo "ERROR: $LINUX_BIN not found. Build the Linux binary first." >&2
        return 1
    fi
    if ! command -v dpkg-deb >/dev/null 2>&1; then
        echo "ERROR: dpkg-deb not installed (run inside Debian WSL)." >&2
        return 1
    fi

    local stage
    stage="$(mktemp -d)"
    trap 'rm -rf "$stage"' RETURN

    mkdir -p "$stage/DEBIAN"
    mkdir -p "$stage/usr/bin"
    mkdir -p "$stage/usr/lib/vampix/assets"
    mkdir -p "$stage/usr/share/applications"
    mkdir -p "$stage/usr/share/icons/hicolor/256x256/apps"
    mkdir -p "$stage/usr/share/mime/packages"
    mkdir -p "$stage/usr/share/doc/vampix"

    install -m 0755 "$LINUX_BIN" "$stage/usr/lib/vampix/vampix"
    if [[ ! -f "$WGPU_SO" ]]; then
        echo "ERROR: $WGPU_SO not found. Rebuild the Linux binary with wgpu-native." >&2
        return 1
    fi
    install -m 0755 "$WGPU_SO" "$stage/usr/lib/vampix/libwgpu_native.so"
    install -m 0644 "$ROOT/assets/vampix-logo.png" "$stage/usr/lib/vampix/assets/vampix-logo.png"
    install -m 0644 "$ROOT/assets/vampix-logo-blue.png" "$stage/usr/lib/vampix/assets/vampix-logo-blue.png"
    prepare_icon_256 "$stage/usr/share/icons/hicolor/256x256/apps/vampix.png"
    chmod 0644 "$stage/usr/share/icons/hicolor/256x256/apps/vampix.png"
    install -m 0644 "$ROOT/installer/linux/vampix.desktop" "$stage/usr/share/applications/vampix.desktop"
    install -m 0644 "$ROOT/installer/linux/vampix.xml" "$stage/usr/share/mime/packages/vampix.xml"
    install -m 0644 "$ROOT/LICENSE" "$stage/usr/share/doc/vampix/copyright"

    cat > "$stage/usr/bin/vampix" << 'EOF'
#!/bin/sh
export LD_LIBRARY_PATH="/usr/lib/vampix${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
cd /usr/lib/vampix && exec /usr/lib/vampix/vampix "$@"
EOF
    chmod 0755 "$stage/usr/bin/vampix"

    local installed_kb
    installed_kb="$(du -sk "$stage/usr" | awk '{print $1}')"

    cat > "$stage/DEBIAN/control" << EOF
Package: vampix
Version: ${VERSION}
Section: graphics
Priority: optional
Architecture: ${ARCH_DEB}
Installed-Size: ${installed_kb}
Maintainer: Vampix Project <vampix@localhost>
Homepage: https://github.com/ThrynSec/Vampix
Description: Native photo editor and digital illustration studio written in Blood
 Vampix is a fast, native, open-source photo editor and digital illustration
 studio written in Blood with multi-layer editing, pixel-accurate selections,
 Frame and Shape Text, Paint Bucket and Gradient fills, and .vmpx projects.
EOF

    cat > "$stage/DEBIAN/postinst" << 'EOF'
#!/bin/sh
set -e
if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q /usr/share/applications || true
fi
if command -v update-mime-database >/dev/null 2>&1; then
    update-mime-database /usr/share/mime >/dev/null 2>&1 || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor || true
fi
EOF
    chmod 0755 "$stage/DEBIAN/postinst"

    local out_deb="$DIST/vampix_${VERSION}_${ARCH_DEB}.deb"
    dpkg-deb --build --root-owner-group "$stage" "$out_deb"
    echo "Built Debian package: $out_deb"
}

build_rpm() {
    if [[ ! -x "$LINUX_BIN" ]]; then
        echo "ERROR: $LINUX_BIN not found. Build the Linux binary first." >&2
        return 1
    fi
    if ! command -v rpmbuild >/dev/null 2>&1; then
        echo "ERROR: rpmbuild not installed (on Fedora 44: sudo dnf install -y rpm-build)." >&2
        return 1
    fi

    local topdir
    topdir="$(mktemp -d)"
    trap 'rm -rf "$topdir"' RETURN
    mkdir -p "$topdir"/{BUILD,RPMS,SOURCES,SPECS,SRPMS}

    cp "$LINUX_BIN" "$topdir/SOURCES/vampix"
    if [[ ! -f "$WGPU_SO" ]]; then
        echo "ERROR: $WGPU_SO not found. Rebuild the Linux binary with wgpu-native." >&2
        return 1
    fi
    cp "$WGPU_SO" "$topdir/SOURCES/libwgpu_native.so"
    cp "$ROOT/assets/vampix-logo.png" "$topdir/SOURCES/vampix-logo.png"
    cp "$ROOT/assets/vampix-logo-blue.png" "$topdir/SOURCES/vampix-logo-blue.png"
    prepare_icon_256 "$topdir/SOURCES/vampix-logo-256.png"
    cp "$ROOT/installer/linux/vampix.desktop" "$topdir/SOURCES/vampix.desktop"
    cp "$ROOT/installer/linux/vampix.xml" "$topdir/SOURCES/vampix.xml"
    cp "$ROOT/LICENSE" "$topdir/SOURCES/LICENSE"
    cp "$ROOT/installer/linux/vampix.spec" "$topdir/SPECS/vampix.spec"

    QA_RPATHS=0x0013 rpmbuild --define "_topdir $topdir" -bb "$topdir/SPECS/vampix.spec"
    local built_rpm
    built_rpm="$(find "$topdir/RPMS" -name '*.rpm' | head -n 1)"
    cp "$built_rpm" "$DIST/$(basename "$built_rpm")"
    echo "Built Fedora RPM package: $DIST/$(basename "$built_rpm")"
}

case "$MODE" in
    build) build_linux_binary ;;
    deb)   build_linux_binary && build_deb ;;
    rpm)   build_linux_binary && build_rpm ;;
    all)
        build_linux_binary
        if command -v dpkg-deb >/dev/null 2>&1; then build_deb; fi
        if command -v rpmbuild >/dev/null 2>&1; then build_rpm; fi
        ;;
    *)
        echo "Usage: $0 [all|build|deb|rpm]" >&2
        exit 2
        ;;
esac
