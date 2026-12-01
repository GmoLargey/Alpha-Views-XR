# Alpha Views XR

**See your real hands, steering wheel and flight controls inside PC VR games.**

Alpha Views XR is an OpenXR API layer that cuts see-through sections into PC VR games, so your
headset's passthrough camera shows your real room there. It works with the runtime's alpha
channel where supported, with green / blue / pink colour-key passthrough (e.g. Virtual
Desktop), or, on SteamVR headsets with cameras (Valve Index, Reverb G2 with Oasis, ...), with
the headset camera's own picture. With games that share their depth, windows become 3D boxes and your hands hide behind
game objects correctly. Everything is set up in the headset with hand tracking, controllers or
the keyboard.

[Download](https://github.com/GmoLargey/Alpha-Views-XR/releases) · [User guide](packaging/README.txt) · [Building from source](#building-from-source) · [Support me on Ko-fi](https://ko-fi.com/virtuallyreal)
---

## Features

- **Hand cutouts:** your tracked hands show as passthrough, tight to the hand.
- **Windows:** place rectangles, circles or free shapes around your wheel, shifter, button box
  or HOTAS. Move, tilt, resize and round the corners. Lock a window's angle so it can't tilt
  while you move it, or snap it upright or level with one button. Up to 32 per game, saved
  per game.
- **Depth boxes:** pull a window into a box, and only the game's surfaces *inside* the box turn
  to passthrough. Put one around your wheel to see your real wheel and hands, while the game's
  dials behind it stay visible. Boxes can be as deep as you like.
- **Box faces:** choose which faces of a box let passthrough in (whole box, top + far wall, far
  wall + floor, or all but front + floor), so a box can act like a room with real walls.
- **Keep boxes:** the opposite. The box shows your room, but whatever the game draws inside it
  (a character, a cockpit display) stays.
- **See-through slider:** choose how much of your room shows through each window, from 100%
  (only the room) down to only the game, with alpha passthrough or the headset camera.
- **Hands behind objects:** game surfaces closer than your hand cover it.
- **Alpha, colour key or camera:** transparent cutouts on runtimes with an alpha channel, cutouts
  painted green, blue or pink for streamers with colour-key passthrough, or the headset camera's
  picture through SteamVR (Index, Vive Pro, G2 with Oasis...; chosen automatically). Saved per runtime.
- **Three ways to edit:** hand gestures, controllers (with a laser for headsets without eye
  tracking), or keyboard shortcuts. An in-headset guide panel shows the controls.
- **Presets:** save and restore three window layouts per game.
- **Wide game support:** Direct3D 11 and Vulkan OpenXR games, 64-bit and 32-bit. Direct3D 12 is
  experimental (Ctrl+Alt+D).
- **Windows and Linux:** the same layer for Linux (Vulkan games; e.g. Monado or WiVRn).
- **Test scene included:** a spinning cube to check passthrough, depth and hands before you play.

## Controls

| Hand gestures | Controllers |
| :---: | :---: |
| ![Hand gestures](docs/images/Gestures.png) | ![Controllers](docs/images/Controllers.png) |
| **Keyboard (Ctrl + Alt + key)** | **Shapes, boxes and colours** |
| ![Keyboard shortcuts](docs/images/Keyboard.png) | ![Shapes and boxes](docs/images/Shapes.png) |

## Requirements

- Windows 10/11, 64-bit, and a headset with passthrough that streams PC VR; or Linux x86-64
  (glibc 2.35+) with an OpenXR runtime that offers alpha-blended passthrough.
- A game that runs in **OpenXR** mode with **Direct3D 11** or **Vulkan** (Direct3D 12
  experimental; Linux: Vulkan). OpenGL games aren't supported. SteamVR-only (OpenVR) games
  need **Alpha Views XR Injector** (installed with it), which loads GmoLargey's
  [OpenComposite-Depth](https://github.com/GmoLargey/OpenComposite-Depth) instead of SteamVR so the game runs on
  your OpenXR runtime. It isn't needed for OpenXR games, and doesn't add depth to OpenXR games that don't send it.
  Tested with Automobilista 2 and Half-Life: Alyx.
- A streamer or runtime with an **alpha channel** option, or with **colour-key passthrough**
  (e.g. Virtual Desktop).
- Boxes, keep boxes and hands behind objects need the game to send its depth
  (`XR_KHR_composition_layer_depth`). The guide panel shows whether it does. OpenVR games through the
  injector send their depth (Direct3D 11). If boxes cut out at the wrong distance, use **Calibrate depth** on the
  guide panel.

## Getting started

1. Download `AlphaViewsXR-Setup-<version>.exe` from [Releases](https://github.com/GmoLargey/Alpha-Views-XR/releases) and run it.
   (Or extract the zip somewhere permanent and run `Install.bat`.)
2. Check the right OpenXR runtime is selected, and that Alpha Views XR is **On** under
   *Manage OpenXR API Layers* (SteamVR Settings > OpenXR shows both).
3. Turn on your streamer's alpha option, or its colour-key passthrough and pick the same colour
   in Alpha Views XR with **Ctrl+Alt+C**.
4. Try the test scene first (Start menu: *Alpha Views XR test scene*).
5. In a game: open **edit mode** with a picture-frame gesture, both grips + triggers, or
   **Ctrl+Alt+E**. Frame your wheel to make a window, adjust it with its handles, then give
   a thumbs up to save.

Linux: download `AlphaViewsXR-<version>-linux.tar.gz`, extract it and run `./install.sh`
(per user, no root). See [packaging/linux/README.txt](packaging/linux/README.txt).

The full guide, including troubleshooting, is in [packaging/README.txt](packaging/README.txt).

> **Safety:** Alpha Views XR can fail or show the wrong area at any time (for example if
> tracking is lost). Don't rely on it to keep you safe; keep your play area clear. Some games,
> online services and anti-cheat systems don't allow programs that change what a game shows,
> so check first.

## Building from source

**You need:** Visual Studio 2022 with *Desktop development with C++* (MSVC and the Windows
10/11 SDK, which provides `fxc.exe`), CMake 3.20+, and Git. Inno Setup 6 is needed only for the
installer.

Build everything (64-bit and 32-bit layers, test scene, zip, installer and source package
in `dist\`):

```powershell
.\package.ps1
```

Or just the 64-bit layer:

```powershell
.\packaging\gen_gestures.ps1     # once: draws packaging\gestures\*.bmp, used by guide_icons.rc
cmake -S . -B build -A x64
cmake --build build --config Release
.\install.ps1                    # registers build\Release for the current user (-Machine: all users)
```

For the 32-bit layer, use `-A Win32` and a separate folder (`build32`). CMake downloads the
OpenXR SDK headers itself. The version number lives only in `CMakeLists.txt`.

The Vulkan shaders are compiled by `dxc` from the Vulkan SDK when it is installed; otherwise the
prebuilt SPIR-V headers in `spirv/` are used (`package.ps1` refreshes them).

### Linux

**You need:** GCC 11+ or Clang, CMake 3.20+, Git (Ubuntu: `sudo apt install build-essential cmake git`).

```sh
cmake -S . -B build -DCMAKE_BUILD_TYPE=Release
cmake --build build -j
./packaging/package.sh           # or: the tarball in dist/
```

CMake downloads the OpenXR and Vulkan headers, DirectXMath and stb_truetype. The guide panel
pictures come from `packaging/gestures/*_120.bmp` (made on Windows by `gen_gestures.ps1`;
included in the source package).

### Code style

`.clang-format` holds the code style (Visual Studio and VS Code use it when formatting). After changing
the C++ files, run `clang-format -i` on them (clang-format 18+; Visual Studio installs it).

### Tests

`tests/` has a pretend OpenXR runtime and game (`-DAVXR_HARNESS=ON`, needs the Vulkan SDK or
`libvulkan-dev`) that drives the layer with D3D11 or Vulkan and saves what it drew:
`tests
un_harness.ps1` (Windows: compares D3D11 with Vulkan), `tests/run_harness.sh` (Linux;
Mesa's lavapipe works without a GPU).

### Project layout

| Path | What it is |
| --- | --- |
| `layer.cpp` | The layer: OpenXR hooks, hand and controller input, windows and boxes, edit mode, Direct3D 11 drawing, Direct3D 12 through D3D11On12 |
| `render_vk.h` | Vulkan drawing (Windows and Linux) |
| `guide_font.h` | Linux: the guide panel's text (stb_truetype) and pictures |
| `shaders.hlsl` | Shaders, compiled by `fxc` (Direct3D) and `dxc` (SPIR-V, Vulkan) into headers at build time |
| `spirv/` | Prebuilt SPIR-V shader headers, for builds without `dxc` |
| `linux/` | Linux manifest, export list and build helpers |
| `tests/` | Test harness: pretend runtime and game |
| `version.rc`, `guide_icons.rc` | DLL version info and the guide panel pictures |
| `XR_APILAYER_GMO_alpha_views_xr.json` | OpenXR layer manifest |
| `test_scene/` | `AlphaViewsXRTest.exe`, the OpenXR test scene |
| `packaging/` | Inno Setup script, zip install scripts, user guide, licence files, and `gen_gestures.ps1`, which draws all the control pictures; `linux/` and `package.sh` for the Linux tarball |
| `package.ps1` | Builds and packages everything (the Linux tarball through WSL, when installed) |

## Licence

Copyright (C) 2026 GmoLargey.

Alpha Views XR is free software under the **GNU General Public License version 3**
(GPL-3.0-only): see [LICENSE](LICENSE). You may use, share and change it. If you share a changed
version, you must share its source under the same licence. Please give it a different name and
OpenXR layer name (`XR_APILAYER_<you>_...`) so it can't be confused with, or clash with, the
official layer.

The test scene links the Khronos OpenXR loader (Apache-2.0) and JsonCpp (MIT), and the
Linux layer builds in DirectXMath (MIT) and stb_truetype (MIT / public domain): see
[THIRD_PARTY_NOTICES.txt](packaging/THIRD_PARTY_NOTICES.txt). Names of games, headsets,
streaming apps and runtimes belong to their owners; Alpha Views XR isn't made, endorsed or
supported by any of them.

## Support

If Alpha Views XR is useful to you, you can support me on
[Ko-fi](https://ko-fi.com/virtuallyreal). Bug reports are welcome in [Issues](https://github.com/GmoLargey/Alpha-Views-XR/issues):
please attach `%LOCALAPPDATA%\AlphaViewsXR\log.txt` (Linux: `~/.local/share/AlphaViewsXR/log.txt`)
from the game that had the problem.
