%global debug_package %{nil}
%global __provides_exclude_from ^/usr/lib/vampix/.*\.so$
%global __requires_exclude ^libwgpu_native\.so.*$

Name:           vampix
Version:        0.7.2
Release:        1%{?dist}
Summary:        Native photo editor and digital illustration studio written in Blood

License:        GPL-3.0-or-later
URL:            https://github.com/ThrynSec/Vampix
BuildArch:      x86_64

%description
Vampix is a fast, native, open-source photo editor and digital illustration
studio written in the Blood programming language. It provides multi-layer
editing, pixel-accurate selections, Frame and Shape Text, Paint Bucket and
Gradient fills, and native .vmpx project files.

%install
rm -rf %{buildroot}
mkdir -p %{buildroot}/usr/lib/vampix/assets
mkdir -p %{buildroot}/usr/bin
mkdir -p %{buildroot}/usr/share/applications
mkdir -p %{buildroot}/usr/share/icons/hicolor/256x256/apps
mkdir -p %{buildroot}/usr/share/mime/packages
mkdir -p %{buildroot}/usr/share/licenses/%{name}

install -m 0755 %{_sourcedir}/vampix %{buildroot}/usr/lib/vampix/vampix
install -m 0755 %{_sourcedir}/libwgpu_native.so %{buildroot}/usr/lib/vampix/libwgpu_native.so
install -m 0644 %{_sourcedir}/vampix-logo.png %{buildroot}/usr/lib/vampix/assets/vampix-logo.png
install -m 0644 %{_sourcedir}/vampix-logo-blue.png %{buildroot}/usr/lib/vampix/assets/vampix-logo-blue.png
install -m 0644 %{_sourcedir}/vampix-logo-256.png %{buildroot}/usr/share/icons/hicolor/256x256/apps/vampix.png
install -m 0644 %{_sourcedir}/vampix.desktop %{buildroot}/usr/share/applications/vampix.desktop
install -m 0644 %{_sourcedir}/vampix.xml %{buildroot}/usr/share/mime/packages/vampix.xml
install -m 0644 %{_sourcedir}/LICENSE %{buildroot}/usr/share/licenses/%{name}/LICENSE

cat > %{buildroot}/usr/bin/vampix << 'EOF'
#!/bin/sh
export LD_LIBRARY_PATH="/usr/lib/vampix${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
cd /usr/lib/vampix && exec /usr/lib/vampix/vampix "$@"
EOF
chmod 0755 %{buildroot}/usr/bin/vampix

%post
if command -v update-desktop-database >/dev/null 2>&1; then
    update-desktop-database -q /usr/share/applications || true
fi
if command -v update-mime-database >/dev/null 2>&1; then
    update-mime-database /usr/share/mime >/dev/null 2>&1 || true
fi
if command -v gtk-update-icon-cache >/dev/null 2>&1; then
    gtk-update-icon-cache -q -t -f /usr/share/icons/hicolor || true
fi

%files
%license /usr/share/licenses/%{name}/LICENSE
/usr/bin/vampix
/usr/lib/vampix/vampix
/usr/lib/vampix/libwgpu_native.so
/usr/lib/vampix/assets/vampix-logo.png
/usr/lib/vampix/assets/vampix-logo-blue.png
/usr/share/applications/vampix.desktop
/usr/share/icons/hicolor/256x256/apps/vampix.png
/usr/share/mime/packages/vampix.xml

%changelog
* Tue Dec 29 2026 Vampix Project <vampix@localhost> - 0.1.0-1
- Initial Vampix 0.1.0 RPM package for Fedora 44
