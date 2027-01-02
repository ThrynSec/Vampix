# Vampix

**Professional photo editing and digital illustration, built native from the ground up.**

Vampix is the flagship raster, retouching, and digital painting application of the **Masquerade Suite** (alongside **Vamplay**, **Vampen**, and **Vampoly**). Engineered natively in the **Blood** programming language with GPU-accelerated rendering, Vampix delivers the depth and speed of a modern creative studio with zero subscriptions, zero telemetry, and 100% open-source freedom under the **GNU GPL v3** license.

---

## Why Vampix

- **Native Speed, Tiny Footprint:** Compiled directly to native machine code (~3 MB binary) with GPU acceleration via Direct3D 12 on Windows and Vulkan/WebGPU on Linux. No Electron, no browser runtime, no background updaters.
- **Built for Both Photographers and Illustrators:** Switch seamlessly between photo retouching, RAW development, HDR/focus stacking, and precision digital inking in one unified workspace.
- **Yours Forever:** Free and open source (GNU GPL v3). No cloud lock-in, no account walls, and native `.vmpx` project files that keep every layer, mask, adjustment, and filter intact.

---

## Five Dedicated Studio Personas

Vampix organizes complex workflows into five focused personas in the top toolbar so you only see the tools you need:

1. **Photo Persona:** Full multi-layer compositing, painting, retouching, selections, vector shapes, and typography.
2. **Liquify Persona:** Interactive warp mesh with 9 sculpt brushes (Push, Twirl CW/CCW, Pinch, Punch, Turbulence, Reconstruct, Freeze, Thaw).
3. **Develop Persona:** Non-destructive RAW development with pure-Blood Bayer RGGB demosaicing and live Exposure, Blackpoint, Brightness, Contrast, Clarity, Saturation, Vibrance, White Balance, Shadows, and Highlights controls.
4. **Tone Mapping Persona:** Local contrast and HDR tone compression with 6 curated studio presets (Natural, Detailed, Dramatic, Monochrome, High Key, Warm Film).
5. **Export Persona:** Interactive export slices with multi-resolution scaling (`@1x`, `@2x`, `@3x`) across PNG, JPEG, WebP, GIF, BMP, QOI, and PPM.

---

## Core Capabilities

### Non-Destructive Layer & Compositing Engine
- **32 Industry-Standard Blend Modes:** Normal, Darken, Multiply, Color Burn, Linear Burn, Darker Color, Lighten, Screen, Color Dodge, Add, Lighter Color, Overlay, Soft Light, Hard Light, Vivid Light, Linear Light, Pin Light, Hard Mix, Difference, Exclusion, Subtract, Divide, Hue, Saturation, Color, Luminosity, Average, Negation, Reflect, Glow, Contrast Negate, and Erase.
- **23 Non-Destructive Adjustment Layers:** Levels, White Balance, HSL, Recolour, Black & White, Brightness & Contrast, Posterise, Vibrance, Exposure, Shadows/Highlights, Threshold, Curves, Channel Mixer, Gradient Map, Selective Color, Color Balance, Invert, Soft Proof, 3D LUT, Lens Filter, Split Toning, OCIO, and Shadows/Highlights Live.
- **19 Live & Destructive Filters:** Gaussian, Box, Motion, Radial, Bilateral, and Depth-of-Field Blurs; Unsharp Mask, Clarity, and High Pass; Add Noise, Denoise, and Dust & Scratches; Vignette, Halftone, Procedural Texture, Ripple, Twirl, Pinch, and Perspective; plus **Frequency Separation** for high-end portrait retouching.
- **10 Non-Destructive Layer FX:** Gaussian Blur, Outer Shadow, Inner Shadow, Outer Glow, Inner Glow, Outline, 3D, Bevel/Emboss, Color Overlay, and Gradient Overlay.
- **Masks & Color Depth:** Raster Masks, Clipping Masks, 8/16/32-bit color depth workflows, and a live 64-bin RGB + Luminance Histogram scope.

### Digital Painting, Custom Brushes & Stylus Studio
- **Universal Brush Importer:** Import industry brush packs directly: **Photoshop / Affinity `.abr`** (v1, v2, and v6 through v10 with PackBits RLE), **GIMP `.gbr` & `.gih`**, **Krita `.kpp`**, **Vampix `.vbr`**, and standard images (`PNG`, `JPG`, `WebP`, `BMP`, `QOI`, `PPM`). Or capture any layer or selection as a custom brush tip with live previews.
- **Dedicated Stylus Engine:** Built-in Lazy Nezumi-style smoothing with 4 position smoothing modes (Pulled String, Moving Average, Exponential, Massive Spring), Catch-up, **Force Fade** auto-tapering for clean lineart even with a mouse, 4 pressure processing modes, invertible pressure curves, speed scaling, real-time Stroke Scripts (Sine Wave, Sawtooth, Dashed, Splatter), procedural **L-Systems**, unlimited Stylus Presets, and QR Brush/Palette share cards.
- **Interactive Drawing Rulers & Symmetry:** Snap strokes with configurable 0 to 100% accuracy and Magnetic Ticks to Straight, Circular, Elliptical, Radial, Perspective Array, and Kaleidoscope rulers, plus Mirror X/Y and Radial 4/8 symmetry.
- **Fast Coloring & Retouching:** One-stroke **Lasso Fill**, **Lasso Eraser**, and **Copy Pen**; **Smart Bucket** with Gap Recognition, Expansion/Contraction, and Eraser Bucket; a permanent paintable **Selection Layer**; plus **Smudge**, **Blur**, **Dodge/Burn/Sponge**, **Clone Stamp**, and **Healing** brushes.

### Precision Selections, Vector Shapes & Typography
- **Pixel-Accurate Selections:** Rectangular/Elliptical Marquee, Freehand/Polygonal/Magnetic Lasso, Selection Brush, Magic Wand (Flood Select), and a full **Refine Selection** dialog (Feather, Smooth, Grow/Shrink, Ramp).
- **22 Parametric Smart Shapes & Vector Pen:** Rectangle, Rounded Rectangle, Ellipse, Triangle, Diamond, Trapezoid, Polygon, Star, Double Star, Square Star, Arrow, Donut, Pie, Crescent, Cog, Cloud, Callout (Rounded & Ellipse), Tear, Heart, Cat, and Segment, plus a Vector Pen tool and Square/Isometric snapping grids.
- **Frame & Shape Text:** Draw reflowable text frames or convert closed shapes into text containers, type directly on the canvas, and use **any `.ttf` font installed on your computer** with Vampix's built-in pure-Blood TrueType outline rasterizer.

### Computational Photography & Studio Workflow
- **Computational Stacks:** HDR Merge, Focus Merge, Panorama Stitch, Live Stack Statistical Operators (Mean, Median, Min, Max, Range, StdDev), and Astrophotography Stacking.
- **Automation & Safety:** Multi-document tabs, Document Snapshots, Macro Recorder & Batch playback across open tabs, 64x64 tile-diff copy-on-write stroke deltas, and periodic crash-safe autosave recovery.
- **Refined Studio Interface:** Three WCAG 2.1 AA verified themes (**Vampix Red**, **Studio Blue**, **Vampix Light**), customizable drag-to-reorder left tool dock, inline-editable numeric controls, and direct clipboard integration (`Ctrl+C`, `Ctrl+X`, `Ctrl+V`, New from Paste).

---

## Part of the Masquerade Suite

Vampix is designed to work as part of the unified **Masquerade Suite** creative ecosystem:

- **Vampix:** Photo editing, RAW development, retouching, and digital painting.
- **Vamplay:** Media, playback, and motion workflows.
- **Vampen:** Vector illustration, layout, and design.
- **Vampoly:** 3D modeling, geometry, and spatial assets.

All applications in the Masquerade Suite share the same native Blood engineering philosophy: fast startup, crisp studio UI, and zero bloat.

---

## Supported Platforms

| Platform | Package | Renderer |
| --- | --- | --- |
| **Linux (Debian / Ubuntu)** | `.deb` package | Vulkan / WebGPU (`wgpu-native` bundled) |
| **Linux (Fedora / Bazzite)** | `.rpm` package | Vulkan / WebGPU (`wgpu-native` bundled) |
| **Windows 10 / 11 (x64)** | Native installer (`.exe`) | Direct3D 12 & DirectWrite |

---

## Roadmap

Vampix is actively developed. Upcoming milestones include:

- **Comic & Workspace Studio:** Floating Reference Window with direct eyedropper picking and a Frame Divider (Panel Cutter) tool with customizable gutters and automatic panel masking.
- **2D Animation & Speedpaint Recording:** Frame-by-frame animation timeline with onion skinning, audio tracks, and lightweight stroke-logged Time-Lapse MP4 recording.
- **Advanced 2.5D & 3D Workflows:** Hybrid 2.5D parallax camera moves, 3D mesh deformation for wrapping artwork onto curved surfaces, automated animation QA, and self-contained executable art exports.
