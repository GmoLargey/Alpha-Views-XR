OpenComposite-Depth (installed with Alpha Views XR)
===================================================

The OpenComposite build that Alpha Views XR Injector loads for OpenVR (SteamVR) games:
vrclient_x64.dll (64-bit games) and vrclient.dll (32-bit games). It runs OpenVR games on your
OpenXR runtime and sends their depth (XR_KHR_composition_layer_depth; for Direct3D 11 games that
don't send it themselves it captures their depth buffer), so Alpha Views XR's box windows and
hands behind objects work in them.

The injector copies these files to %LOCALAPPDATA%\AlphaViewsXR\OpenComposite\bin and uses them
from there; "Update OpenComposite-Depth..." replaces that copy with a newer release zip.
Settings: opencomposite.ini (the injector's "OpenComposite settings" button).
Log: %LOCALAPPDATA%\OpenComposite\logs\opencomposite.log

Source and licence
------------------
GPL-3.0 (LICENSE.txt in the Alpha Views XR folder). Source:
https://github.com/GmoLargey/OpenComposite-Depth (branch alpha-views), a fork of OpenComposite
https://gitlab.com/znixian/OpenOVR with WinlatorXR's OpenComposite fixes and depth support.
Includes MinHook (BSD-2-Clause, LICENSE_MINHOOK.txt), inih (LICENSE_INIH.txt) and the OpenVR
headers (LICENSE_OPENVR.txt).
Not made or endorsed by the OpenComposite authors.
