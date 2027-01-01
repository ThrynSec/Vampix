<div align="center">

<img src="assets/vampix-logo.png" alt="Vampix logo" width="128" height="128" />

# Vampix

**A fast, native, open-source photo editor and digital illustration studio written in Blood.**

[![License: GPL v3](https://img.shields.io/badge/License-GPLv3-d7263d.svg)](LICENSE)
[![Language: Blood](https://img.shields.io/badge/Blood-0.0.25-1e1f24.svg)](#building-from-source)
[![Status: Alpha](https://img.shields.io/badge/Status-Active%20Development-3898ec.svg)](#future-features)

</div>

---

## Overview

**Vampix** is a native desktop photo editing and digital art application built in the [Blood](https://blood.so) programming language. Designed with a flush, distraction-free pro studio interface inspired by modern creative suites, Vampix pairs a clean, hardware-accelerated UI with a decoupled raster, selection, typography, and multi-layer document engine.

Vampix is free and open-source software licensed under the **GNU General Public License v3.0**.

---

## Current Features

### Workspace & Interface
- **Flush Pro Studio Chrome:** Edge-to-edge docked workspace with a unified Windows 11 title bar (native Minimize / Maximize / Close + `File`, `Document`, and `Preferences` menus), icon-driven Persona bar, contextual tool options bar, resizable Left Tool Dock (1-column, 2-column, or icon+label with persistent drag-to-reorder), and resizable Right Studio Dock.
- **Three WCAG 2.1 AA Verified Themes:** **Vampix Red** (default dark charcoal + scarlet accent), **Studio Blue** (cool dark studio + `#3898EC` accent with matching blue app and taskbar logo), and **Vampix Light**.
- **Display & Accessibility Preferences:** Adjustable canvas backdrop gray, UI gamma, transform handle sizes (`Small`, `Medium`, `Large`), Reduced Motion toggle, and clickable inline numeric inputs (`px`, `%`, `pt`) on every slider readout.
- **Multi-Document Tabs:** Open and edit multiple documents side by side with per-tab dirty tracking and discard protection.

### Canvas & Viewport
- **High-Performance Viewport:** Dirty-rectangle compositing, checkerboard transparency backdrop, high-zoom pixel grid (`>= 800%`), smooth `Ctrl+Scroll` zoom (`5%` to `3200%`), scrubby Zoom tool, Hand pan (with temporary `Spacebar` hold), Canvas Rotation, **Mirror View**, and **Split View** (Before / After divider).
- **Document & Canvas Sizing:** Resize Document (Nearest, Bilinear, Bicubic, Lanczos resampling), Resize Canvas with 9-point anchor grid, physical unit conversion (`px`, `in`, `cm`, `mm`, `pt` at custom DPI), **Trim Transparent Canvas**, and interactive **Crop** with aspect presets, Thirds / Golden / Diagonal guides, and Straighten angle.

### Multi-Layer Editing & Transforms
- **Full Layer Stack:** Add, duplicate, **Power Duplicate** (`Ctrl+J`), reorder via drag-and-drop or up/down controls, inline double-click rename, flat-color layer thumbnails, dedicated visibility toggle checkbox, opacity control, and last-layer deletion guard. Organize layers into nested groups, collapse groups in the dock, drag layers into groups, and toggle group visibility.
- **9-Handle Transform Box:** Interactive Move / Transform handles with default aspect-ratio lock (`Shift` for freeform), `Ctrl` center-anchored resizing, crossover horizontal/vertical flipping, and a 9th top rotation handle. Works on both active layers and active selections.
- **Alignment & Skew:** One-click vector icon actions for Align (`Left`, `Center`, `Right`, `Top`, `Middle`, `Bottom`) and Skew (`X-`, `X+`, `Y-`, `Y+`).

### Painting, Fills & Shapes
- **Brush & Eraser:** Quadratic Bezier stroke smoothing, tip shapes (`Round`, `Square`, `Flat`), single-stroke opacity ceiling, flow, hardness, true alpha transparency erasing, and live shape-aware cursor previews.
- **Paint Bucket (`G`) & Gradient (`Shift+G`):** Contiguous or global flood fill with `0..100%` tolerance, and **Linear**, **Radial**, or **Reflected** Foreground-to-Background gradients with a live canvas guide line. Both respect active selection masks.
- **Color Studio & Picker (`I`):** Interactive HSV Color Wheel, Rainbow Hue Spectrum bar, overlapping Foreground/Background color wells (swap & reset), quick swatches, and a pipette cursor with live color preview and `1x1` to `17x17` sample averaging.
- **Shape Tool (`U`):** Draw `Square`, `Circle`, and `Triangle` layers in Fill or Outline mode with configurable stroke width and `Shift` 1:1 constraint.

### Selection Suite
- **Pixel-Accurate `SelectionMask` Engine:** Rectangular, Elliptical, Single Row, and Single Column **Marquee** (`M`); Freehand, Polygonal, and Magnetic **Lasso** (`L`); smooth edge-aware **Selection Brush**; and contiguous/global **Magic Wand** (`W`) with `0..100%` tolerance.
- **Mask Operations:** `New`, `Add`, `Subtract`, and `Intersect` modes; Invert, Grow, Shrink, Feather, Smooth, Outline, Select Sampled Color, Select by Alpha, Select Tonal Range (Highlights / Midtones / Shadows), and **Refine Selection** dialog.

### Frame Text & Shape Text
- **Frame Text (`T`):** Click and drag to create a wrapping text container. Resizing via normal Move handles reflows text cleanly; dragging the detached bottom-right handle scales both box and font size proportionally.
- **Shape Text:** Click inside any closed shape layer (`Square`, `Circle`, `Triangle`) with the Text tool to convert it into a custom-shaped text container.
- **Typography Controls:** Font Family (`Sans`, `Serif`, `Mono`, `Display`), Font Variations popover (`Weight`, `Width`, `Slant`), Size (`8..256 pt`), Bold / Italic / Underline / Strikethrough, Horizontal & Vertical alignment (including Justification), Leading, Bulleted / Numbered lists, and Style Presets (`Body`, `Heading`, `Subheading`, `Caption`).

### File Formats & Clipboard
- **Import & Export:** Open and export **PNG**, **JPEG** (adjustable quality), **WebP**, **GIF**, **BMP**, **QOI**, and **PPM**.
- **Native Project Format (`.vmpx`):** Multi-layer binary project container with optional undo history persistence. Version 2 saves nested group structure and collapsed state, and version 1 projects remain readable.
- **Clipboard Integration:** `Ctrl+X` (Cut), `Ctrl+C` (Copy), `Ctrl+V` (Paste in place for selections, centered for external images, plus Explorer file paste), and **File -> New from Paste**.

---

## Keyboard Shortcuts

| Shortcut | Action |
| --- | --- |
| `V` / `H` / `Z` | Move / Hand / Zoom |
| `B` / `X` / `C` | Brush / Eraser / Crop |
| `M` / `L` / `W` | Marquee / Lasso / Magic Wand |
| `I` / `G` / `Shift+G` | Color Picker / Paint Bucket / Gradient |
| `T` / `U` | Text Tool / Shape Tool |
| `Space` (hold) | Temporary Hand pan |
| `Ctrl+Scroll` / `+` / `-` / `0` | Zoom in / out / reset to 100% |
| `Ctrl+Z` | Undo |
| `Ctrl+Y` / `Ctrl+Shift+Z` | Redo |
| `Ctrl+X` / `Ctrl+C` / `Ctrl+V` | Cut / Copy / Paste |
| `Ctrl+J` | Power Duplicate |
| `Ctrl+A` / `Ctrl+D` | Select All / Clear Selection |
| `N` / `O` / `Ctrl+S` / `E` | New / Open / Save `.vmpx` / Export |
| `Enter` / `Escape` | Apply crop or close lasso / Dismiss overlay or dialog |
| `?` | Toggle Keyboard Shortcuts overlay |

---

## Architecture

Vampix keeps document state strictly decoupled from rendering and platform I/O:

```text
assets/
  vampix-logo.png         Primary RGBA logo (Vampix Red & Light)
  vampix-logo-blue.png    Studio Blue theme logo variant
  vampix.ico              Multi-resolution Windows application icon
pkg/                      Vendored Blood 0.0.25 packages (ui, image, color, gpu, motion, verify)
src/
  model.blood             Domain model: documents, layers, history, tabs, tools, transforms
  selection.blood         Pixel-accurate SelectionMask engine & morphological/matting ops
  text_tool.blood         Frame Text & Shape Text layout, wrapping, and rasterization engine
  vmpx.blood              Multi-format image export and native .vmpx project container
  theme.blood             WCAG 2.1 AA theme palettes, tool icons, and preference encoding
  studio_chrome.blood     Pro studio chrome primitives, persona icons, and spectrum bars
  main.blood              Native UI shell, canvas overlays, dialogs, and host I/O
  model_tests.blood       Deterministic domain model and WCAG contrast test suite
  ui_tests.blood          Deterministic headless ui.Scene interaction test suite
```

---

## Building from Source

### Prerequisites
- **Blood 0.0.25** with its matching standard-library store
- **Clang 16+** (C23 support for native UI host compilation)
- **LLD (`lld-link`)** and platform SDK (Windows 10/11 SDK with Visual Studio C++ Build Tools on Windows; Linux build tools on Linux/WSL2)

### Build & Test Commands

Set `BLOOD_STD_STORE`, `BLOOD_CACHE_DIR`, `BLOOD_DB`, and `BLOOD_CC` to point to your Blood 0.0.25 toolchain and a cache directory outside the repository, then run:

```bash
blood check vampix --all-errors
blood lint vampix
blood test src/model_tests.blood --engine vm --timeout 30
blood test src/ui_tests.blood --engine native --timeout 60
blood build vampix.main --release -o dist/vampix
```

On Windows, if you keep your local toolchain under `.tools/`, you can run the helper script:

```powershell
powershell -ExecutionPolicy Bypass -File .tools\build-vampix-windows.ps1
```

---

## Future Features

Vampix is under active development toward full professional photo editing and digital illustration parity. Planned capabilities include:

### Non-Destructive Adjustments, Blend Modes & Live Filters
- **Full Blend Mode Suite:** Multiply, Screen, Overlay, Soft Light, Hard Light, Color Dodge, Color Burn, Difference, Exclusion, Hue, Saturation, Color, Luminosity, and more.
- **Layer Masks, Clipping Masks & Layer Effects:** Drop Shadow, Outer/Inner Glow, Bevel/Emboss, Outline, and Gradient/Color Overlays.
- **Non-Destructive Adjustment Layers:** Levels, Curves, Exposure, Shadows/Highlights, Brightness/Contrast, HSL, Vibrance, White Balance, Channel Mixer, Black & White, Recolor, and 3D LUTs.
- **Live Non-Destructive Filters:** Gaussian/Box/Motion/Radial/Lens Blur, Unsharp Mask, High Pass, Clarity, Denoise, Add Noise, Halftone, Vignette, and Mesh Warp / Perspective Deformation.

### Photo Retouching & Dedicated Personas
- **Retouching Toolset:** Smudge, Blur/Sharpen/Median brushes, Dodge/Burn/Sponge, Clone & Undo brushes, Healing, Patch, Blemish Removal, Inpainting, and Red-Eye Removal.
- **Dedicated Personas:** Live mesh-based **Liquify Persona**, native **Develop Persona** (including basic RAW decoding, exposure, white balance, lens correction, and split toning), **Tone Mapping Persona** (HDR local contrast), and multi-slice **Export Persona**.
- **Color Management & Precision:** 16-bit/32-bit float pipelines, live RGB/Luma Histogram, ICC profile handling, and CMYK/LAB soft-proofing.

### Digital Illustration, Lineart & Comic Studio
- **Advanced Brush Engine:** Force Fade (auto-tapering for mouse/non-pressure input), per-brush Real-Time and After-Correction stabilization, custom brush dynamics, and QR code brush & palette sharing.
- **Vector Lineart & Pen Tools:** Editable vector stroke layers, Bezier Pen & Node tools, and expanded parametric shapes (Star, Polygon, Callout, Arrow).
- **Interactive Drawing Rulers:** Straight, Circular, Elliptical, Radial, Kaleidoscope symmetry, and 3D Perspective Array rulers.
- **Smart Coloring & Comic Tools:** Lasso Fill / Lasso Eraser, Gap Recognition and Expand/Contract Smart Bucket, Eraser Bucket, dedicated Selection Layer, floating Reference Window, and Comic Frame Divider (Panel Cutter).

### Animation, Recording & Cross-Platform Release
- **2D Frame-by-Frame Animation & Time-Lapse:** Timeline with onion skinning, audio tracks, automatic clean time-lapse recording, and deterministic video export.
- **Extended Format Support:** Native Linux (Wayland/X11) release builds, desktop file-dialog/clipboard parity on Linux, and broader interchange formats (PSD, EXR, SVG, PDF).

---

## Contributing

Contributions, bug reports, and feature discussions are welcome.

1. Fork the repository and create a branch from `dev`.
2. Keep domain logic in `src/model.blood` (and sibling domain modules) separate from UI rendering in `src/main.blood`.
3. Add deterministic unit tests in `src/model_tests.blood` and/or headless scene tests in `src/ui_tests.blood`.
4. Ensure `blood check vampix --all-errors`, `blood lint vampix`, and both test suites pass before opening a pull request.

---

## License

Vampix is free software: you can redistribute it and/or modify it under the terms of the **GNU General Public License v3.0** as published by the Free Software Foundation. See [LICENSE](LICENSE) for details.
