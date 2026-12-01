ALPHA VIEWS XR  v@VERSION@  (Linux)
by GmoLargey  -  https://github.com/GmoLargey/Alpha-Views-XR
If you want to support me: https://ko-fi.com/virtuallyreal
Free, open-source software under the GNU GPL version 3 (see LICENCE at the end).

See your real hands, wheel and flight controls inside VR games, through your
headset's passthrough: around your HANDS and in WINDOWS or depth BOXES you
place around your wheel, shifter or button box.

Full guide: the Windows README (https://github.com/GmoLargey/Alpha-Views-XR);
it applies here too. The pictures in this folder and the guide panel in the
headset show the controls.


=============================================================================
NEEDS
=============================================================================
  - Linux x86-64, glibc 2.35+ (Ubuntu 22.04, Debian 12, Fedora 36, SteamOS 3,
    Arch and newer).
  - An OpenXR runtime with ALPHA_BLEND passthrough (e.g. WiVRn, Monado), or a
    colour-key passthrough streamer.
  - A Vulkan OpenXR game (native, or Proton using the Linux runtime). No OpenGL.


=============================================================================
INSTALL
=============================================================================
  ./install.sh      per user, no root; run again to update
  ./uninstall.sh    remove

Flatpak Steam: let the sandbox see the layer, e.g.
  flatpak override --user --filesystem=xdg-data/openxr:ro \
      --filesystem=xdg-data/AlphaViewsXR com.valvesoftware.Steam

Off for one launch (Steam launch options):
  DISABLE_XR_APILAYER_GMO_alpha_views_xr=1 %command%


=============================================================================
USING IT
=============================================================================
As on Windows, but no Ctrl+Alt keys:
  Edit mode        picture frame, or both grips + triggers 1.2 s
  New window       picture frame (editing), or both grips 0.6 s
  Save             thumbs up, or grips + triggers
  Delete window    thumbs down, or hold B / Y
  Cutout colour    V sign, or thumbstick press
  Hands on / off   prayer
  Box depth        green box handle, or thumbstick up / down
  Presets 1-3      guide panel: hold to save, tap to load


=============================================================================
FILES
=============================================================================
In ~/.local/share/AlphaViewsXR: log.txt, windows_<game>.cfg (+ presets; same
format as Windows), settings.cfg, key_<runtime>.cfg.

The guide panel needs a sans-serif font (e.g. fonts-dejavu), or has no text.


=============================================================================
TROUBLESHOOTING
=============================================================================
  - No log.txt: the game isn't OpenXR, or the loader can't find the layer
    (Flatpak: see INSTALL). XR_LOADER_DEBUG=all shows what the loader does.
  - "has no alpha passthrough": use a cutout colour with a colour-key
    streamer.
  - "not D3D11, D3D12 or Vulkan": OpenGL game, not supported.


=============================================================================
LICENCE
=============================================================================
GNU General Public License version 3 (LICENSE.txt). Use it for anything
(streaming too), share and change it; if you share it, share its source
under the same licence. Source: https://github.com/GmoLargey/Alpha-Views-XR
and the -source.zip of each release. Third-party parts: THIRD_PARTY_NOTICES.txt.

NO WARRANTY, use at your own risk. It can fail or show the wrong area at any
time: keep your play area clear. Some games and anti-cheat systems don't
allow programs that change what a game shows: check first.


Copyright (C) 2026 GmoLargey  -  https://github.com/GmoLargey/Alpha-Views-XR
If you want to support me: https://ko-fi.com/virtuallyreal
