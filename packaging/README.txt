ALPHA VIEWS XR  v1.7.1
by GmoLargey  -  https://github.com/GmoLargey/Alpha-Views-XR
If you want to support me: https://ko-fi.com/virtuallyreal
Free, open-source software under the GNU GPL version 3 (see LICENCE at the end).

See your real hands, steering wheel and flight controls inside PC VR games with
added depth support, using your headset's passthrough camera.

Alpha Views XR cuts holes in the game image so your real room shows through:
  - your HANDS, tracked live
  - WINDOWS you place around your wheel, shifter, button box, etc.
    A window can be flat, or a BOX with depth. A box only lets through the parts
    of the game inside it: put one around your wheel and you see your real wheel
    and hands, while the game's dials behind it stay visible. (Boxes need the
    game's depth: without it a box is just a plain cube of passthrough.)

Pictures in this folder (also in the Start menu):
  Gestures.png      hand gestures
  Controllers.png   controller buttons
  Keyboard.png      keyboard shortcuts
  Shapes.png        free shapes, keep boxes and cutout colours


=============================================================================
1. BEFORE YOU START
=============================================================================
You need:
  - Windows 10/11 (64-bit) and a headset with passthrough, streaming PC VR.
  - A game that runs in OpenXR mode with Direct3D 11 or Vulkan (64-bit or
    32-bit). Some VR mods block other OpenXR layers (e.g. the Dead Space VR
    mod); those can't work.
    (Direct3D 12: experimental, see section 9. OpenGL: not supported.
    SteamVR-only (OpenVR) games: use Alpha Views XR Injector, section 12.)

Check these:
  1. The right OpenXR runtime is selected: the one for the app that streams to
     your headset. SteamVR Settings > OpenXR shows it as "Current OpenXR
     Runtime" (SteamVR-Settings.png is an example).
  2. On the same page, under Manage OpenXR API Layers, Alpha Views XR is On.
  3. Passthrough, one of:
     a) ALPHA CHANNEL: if your streamer or PC runtime can pass transparency
        through (an "alpha" option), turn it on. Cutouts are then see-through.
        (For example PICO Connect has an "Alpha" developer option.)
     b) COLOUR KEY: if it can't, use its colour-key passthrough feature
        (e.g. Virtual Desktop), and set Alpha Views XR to paint cutouts that
        colour (Ctrl+Alt+C, see section 6).
     c) HEADSET CAMERA (SteamVR): on a headset whose cameras SteamVR can use
        (Valve Index, Vive Pro, Reverb G2 with the Oasis driver, ...), with
        SteamVR as the OpenXR runtime, cutouts show the headset camera's
        picture. Nothing to set up: it's chosen automatically (section 6).
        If SteamVR offers an alpha channel itself (e.g. Steam Frame), alpha
        (a) is used instead, showing the headset's own passthrough.

Try it first with the test scene (Start menu: "Alpha Views XR test scene"). It
shows a spinning cube just below eye level, within reach: put a hand behind it
to test "hands behind objects". Recentring your headset, or pressing R, puts the
cube back in front of you.


=============================================================================
2. QUICK START
=============================================================================
  1. Start the game. Your hands already show as passthrough.
  2. Open EDIT MODE: picture-frame gesture with both hands, or both controller
     grips + triggers, or Ctrl+Alt+E. A guide panel appears ahead of you.
  3. Make a WINDOW: picture-frame gesture around your wheel, or both grips at
     opposite corners, or Ctrl+Alt+N.
     Up to 32 windows per game; at 32, delete one before making another.
  4. Adjust it with its handles (section 3).
  5. Finish: thumbs up, or grips + triggers again, or Ctrl+Alt+E.
     Windows are saved for each game.


=============================================================================
3. WINDOW HANDLES (edit mode)
=============================================================================
Select a window by grabbing it. Its handles then appear, each with a symbol.
Pointing at one of its buttons (or the see-through slider) shows its name
above it: what a tap does, or what it's set to.

  Blue, four-way arrow (centre)   move, tilt and rotate the window
  Orange, diagonal arrow (corner) resize. Shrink below 2 cm to delete
  Magenta curve (inside a corner) drag to round that corner
  Green box (right of the window, pull towards you to make a box, deeper.
  dotted link)                    Push back flat for a flat window
                                  (pointed at: shows the depth; controllers:
                                  thumbstick up / down is easier)
  Solid box button (beside green) keep box on / off (white while on, section 7)
  Box faces button (beside keep)  which faces of a box show passthrough: whole box,
                                  top + far wall, far wall + floor, or all but
                                  front + floor. Its colour shows the choice
                                  (section 7)
  Half-filled ring (left of the   see-through: slide it up for more room, down for
  window, on a dotted track)      more game (100% = only the room, the default).
                                  With a key colour, partial see-through needs a
                                  streamer with a soft key (section 6)
  Padlock button (above, left)    lock the window's angle: moving it then never
                                  tilts or turns it. Gold while locked
  Purple button (above)           rectangle <-> free shape (section 5)
  Teal ring button (above, beside purple)
                                  rectangle <-> circle. A circle can still be
                                  moved, resized (to an oval), made a box or a
                                  keep box
  Pencil button (above, shapes)   draw the shape's outline (section 5)
  Blue upright button (above,     snap: square the window up, facing you. First
  right)                          press stands a tilted window upright; each
                                  further press: upright facing forward, upright
                                  facing the side, lying level

How you grab a handle depends on what you use: see the next three sections.


=============================================================================
4a. USING HANDS (put your controllers down)
=============================================================================
Grabbing:
  - With eye tracking: LOOK at a handle or window (it lights up), then pinch
    wherever your hand is. Move your hand to drag it.
  - Without eye tracking: reach out and pinch the handle or window itself.

Gestures (hold each one for about a second):
  Picture frame  Both hands make an "L", thumb tips together, index fingers up.
                 Not editing: opens edit mode. Editing: new window in the frame.
  Thumbs up      Edit mode: save and leave edit mode. (Does nothing outside
                 edit mode, so it's safe on the wheel.)
  Thumbs down    Edit mode: delete the selected window.
  Prayer         Palms together: show / hide the hand cutouts.
  V sign         Edit mode: next cutout colour (section 6).

Virtual Desktop: hand gestures need hand tracking passed to PC games. Quest
headsets: in Virtual Desktop's settings turn on forwarding of hand tracking
data (1.30 or newer), then restart the game. PICO headsets: Virtual Desktop
doesn't pass PICO hand tracking on, so use controllers (section 4b).


=============================================================================
4b. USING CONTROLLERS
=============================================================================
Works alongside hand tracking, in games with their own controller support.
The game still gets the buttons too, so pause it while editing.

  Both grips + both triggers, hold 1.2 s   edit mode on / save and leave
In edit mode:
  Trigger                    grab: touch a handle or window with the front of
                             the controller, or look at it, or point the laser
  Both grips, hold 0.6 s     new window between the controllers (hold them at
                             opposite corners)
  Thumbstick up / down       selected window deeper / shallower (box)
  Thumbstick press           next cutout colour (section 6)
  B or Y, hold 0.8 s         delete the selected window

Laser (headsets without eye tracking): point at a handle or window and pull
the trigger. A held window moves with the controller. While holding it:
  Thumbstick up / down       push it away / pull it closer
  Thumbstick left / right    turn it (not while its angle is locked)
To make a box with the laser, point at the green box handle, hold the trigger
and use the thumbstick. The deeper the box, the faster it grows.


=============================================================================
4c. USING THE KEYBOARD (hold Ctrl + Alt, then press)
=============================================================================
  E      edit mode on / off           N      new window in front of you
  [  ]   selected window: box depth -/+ 1 cm
  X      delete all windows           P      windows on / off
  J      hand cutouts on / off        - =    shrink / grow hand cutouts
  O      hands behind game objects    V      tint cutouts to see them
  C      cutout colour (section 6)    G      guide panel on / off
  1 2 3  load preset 1-3              Shift+1 2 3  save preset 1-3 (section 8)
  D      experimental Direct3D 12 (section 9)
  K      force alpha (test only)


=============================================================================
5. FREE-SHAPE WINDOWS
=============================================================================
For any outline other than a rounded rectangle (a wheel rim, a button box):
  - Tap the purple button above the selected window. It shows what a tap turns
    the window into: a free shape, or back to a rectangle.
  - Orange points: drag to move, quick tap to remove (minimum 3).
  - Small "+" on each edge: pinch to add a point there. Up to 32 points.
  - Pencil: tap it (turns red), then pinch and trace the outline. A yellow dot
    marks where you started: come back to it (it turns green) and the shape
    finishes by itself. Letting go early also finishes it, closed straight
    across. Tap the red pencil again to cancel.
    You draw on a flat surface facing you where you start, so you can turn to
    face the spot first; the window then turns to face you there.
  - The green box handle works the same, so shapes can be boxes too.


=============================================================================
6. CUTOUT COLOUR (alpha, colour key or headset camera)
=============================================================================
  alpha   cutouts are transparent (needs an alpha channel, section 1)
  green / blue / pink   cutouts are painted that colour, for a streamer or
          runtime that swaps a colour for passthrough (colour key)
  camera  cutouts show the headset camera's picture (SteamVR only, on headsets
          whose cameras SteamVR can use). The game's frames stay solid, so no
          alpha channel or colour key is needed. Chosen automatically when
          SteamVR has a headset camera, unless you picked something else while
          it was there, or SteamVR offers an alpha channel (e.g. Steam Frame):
          then alpha is used, showing the headset's own passthrough.
Change it with Ctrl+Alt+C, a V sign or a thumbstick press (edit mode): alpha,
green, blue, pink, then camera (only when there is one). For a colour, set your
streamer's colour-key passthrough to the same colour.
  - Saved per runtime, so one can use alpha while another uses a colour.
  - Camera mode: the picture is placed at each window's distance (and on your
    hands), so things near the window line up best. The guide panel's STATUS
    shows the camera ("showing", "waiting for pictures"...). It uses one camera
    for both eyes. camera.cfg (optional, in the settings folder) can choose
    another: frame=1|2, pose=0|1, camera=N (as in Alpha Views VR).
  - Steam Link (SteamVR beta + Steam Link beta, Quest or Steam Frame): in
    SteamVR Settings > Steam Link > Room View set Key Mode to Key Content and
    Key Color to the same colour. Key Content lets Alpha Views XR's colour
    through; Protect Content shifts colours away from the key, so it may not.
  - See-through sliders with a key colour (windows, and hands: section 8):
    the key colour is mixed over the
    game, so less than 100% only works on a streamer whose key fades colours
    near the key colour (Steam Link: lower Key Threshold for a softer key).
    A hard key shows either all room or all game.
  - Steam Link on Quest: alpha mode goes through the same key too (SteamVR
    turns the transparency into its key colour), so partly see-through
    windows and hands need a soft Key Threshold there as well (0.30 works;
    0.50 makes everything all room or all game). Even then the key only
    reaches so far: at 0.30, below about 50% you see a green tint instead
    of the room.
  - Pick a colour the game doesn't use much, or those parts key out too.
  - Boxes still use the game's depth, so they key out the same way (no depth:
    the box is a plain cube of colour).


=============================================================================
7. BOXES, KEEP BOXES AND HANDS BEHIND OBJECTS
=============================================================================
These need the game to share its depth. The guide panel shows "Game depth:
supported" if it does.
IMPORTANT: a box can only tell what is inside it from the game's depth. If the
game doesn't send depth, objects in the box are not cut out separately: the
whole box just shows as a plain cube of passthrough.

Box: only the game's surfaces INSIDE the box show passthrough. For a wheel,
pull the green box handle until the box just covers the rim and hub, not the
dials behind. Keep the game's own wheel visible and lined up with your real one.
Boxes can be as deep as you like (up to 100 m), e.g. a whole room.

Box faces: tap the box faces button (beside the keep box button) to choose which
faces of the box let passthrough through. Instead of everything inside the box,
only the game seen THROUGH those faces is cut out, so the box works like a room
with real walls: e.g. "top + far wall" for a cockpit with a real ceiling and
wall ahead, "far wall + floor" for standing in your real room. Game objects in
front of a face (inside the box) stay visible. Each window keeps its own choice.

Keep box (the opposite): the box shows your room, but whatever the game draws
inside it stays, e.g. a character standing in your room. Tap the solid box
button to switch (pointing at it shows what a tap does: KEEP GAME or
REMOVE GAME). Keep boxes have a gold outline in edit mode. Keep the bottom
of the box just above the floor, or the game's floor stays too.

Hands behind objects (on by default, Ctrl+Alt+O): a game surface closer than
your hand covers it, so the in-game wheel rim stays in front of your fingers.

Depth calibration: if boxes cut the game out at the wrong distance (some games,
e.g. Automobilista 2 through OpenComposite, send depth that reads too near or
too far), press "Calibrate depth with your wheel" at the bottom of the guide
panel. Your windows are hidden while you do it, and only the calibration
window can be moved (grab it, or thumbstick up / down for further / nearer):
  1. Make sure the cutouts show passthrough (alpha, or your streamer's key
     colour: a thumbstick press changes it). Put the flat window against the
     FACE of your real wheel or yoke, then tap the button.
  2. A 7 cm deep box appears on the same line of sight. Look through it and
     slide it nearer or further until the game's wheel inside it turns to
     passthrough, then tap the button.
The difference is saved for that game (depthscale_<game>.cfg) and applied to
all its depth. Hold the button to cancel, or (when not calibrating) to put
the game back to x1.


=============================================================================
8. GUIDE PANEL
=============================================================================
In edit mode a panel floats ahead of you. It shows the gestures, controller
buttons, keys and handle symbols, plus the selected window, the game's depth
support, and the runtime, alpha channel and cutout colour. Ctrl+Alt+G hides it.

Move the panel: grab it like a window (pinch or trigger on it, look at it and
pinch, or point the laser at it). It stays where you put it until you leave
edit mode.

Move ALL windows together: hold the "Hold to move all windows" button at the
top of the panel (pinch or trigger on it) and move your hand. Every window moves
with it, keeping their places relative to each other; turn your hand left or
right to turn them all around where you grabbed. Let go to place them (saved).
Handy when your seat or play area has moved.

PRESETS 1-3: saved layouts of all your windows, kept for each game. Next to the
move-all button on the panel:
  - HOLD a preset button (1.5 s, it fills up) to save your current windows to it.
  - TAP it to put the windows back exactly as saved in that preset.
  Keyboard: Ctrl+Alt+Shift+1/2/3 saves, Ctrl+Alt+1/2/3 loads (works outside
  edit mode too).
Save a preset once everything is right. If a window gets knocked out of place,
tap the preset to get it back. If your seat has moved since, load the preset,
then nudge everything with "move all" and save the preset again.

HANDS SEE-THROUGH: the "Hands: 100% room" slider beside the presets sets how
much of the room the hand cutouts show: 100% = all room (the default), less =
your hands blend with the game, 0% = no hand cutouts. Point at it, then pinch
or pull the trigger and slide. A tap sets it where you point. Kept for all
games. Works in alpha and key colour modes (camera mode: always 100%). A hand
over a partly see-through window shows at least that window's room (alpha), or
a bit more (key colour). Key colour: needs a soft key, like the window slider
(section 6).


=============================================================================
9. EXPERIMENTAL: DIRECT3D 12 GAMES
=============================================================================
Many newer games (e.g. Unreal Engine 5) use Direct3D 12. To try them:
  1. Start the game (log.txt says "D3D12 game: layer inactive").
  2. Press Ctrl+Alt+D (Windows plays a sound). Saved for all games.
  3. Restart the game.
Press Ctrl+Alt+D again to switch it off. Untested in many games: if anything
goes wrong, switch it off and send log.txt with the game's name. Boxes use the
game's depth in Direct3D 12 games too, when the game sends it (log.txt says
"Game sends depth"); otherwise they show as plain cubes of passthrough.
UEVR: turn on "Enable Depth-based Latency Reduction". Unreal Engine 5 games may
still send no depth through UEVR.


=============================================================================
10. TROUBLESHOOTING
=============================================================================
log.txt (see FILES) says what happened in the last game.
  - No log at all: the game isn't using OpenXR, or the layer is off. Check the
    OpenXR runtime and the API layer switch (section 1).
  - "has no alpha passthrough, so cutouts are hidden": turn on your streamer's
    alpha channel, or use a colour key (section 6).
  - Cutouts are black: transparency isn't reaching the headset. Check the
    streamer's alpha option, or use a colour key.
  - Camera mode shows the game in the windows: see the "Camera" lines in the
    log ("couldn't start", "STAGE space not located"...). The camera picture
    only covers what the camera sees; elsewhere the game stays.
  - "D3D12 game: layer inactive": see section 9.
  - "not D3D11, D3D12 or Vulkan": unsupported graphics API (OpenGL).
  - Looking at handles doesn't highlight them: eye tracking must be on and
    calibrated. Touching the handles always works.
  - "System says hand tracking not supported": turn on hand tracking for PC
    games in your streamer (section 4a).
  - Distorted view: restart the game after your streamer has fully connected.
  - Turn the layer off for one launch: set the environment variable
    DISABLE_XR_APILAYER_GMO_alpha_views_xr=1.


=============================================================================
11. LINUX
=============================================================================
Alpha Views XR also runs on Linux (x86-64) with OpenXR runtimes such as Monado,
WiVRn or Steam's, for Vulkan games: AlphaViewsXR-<version>-linux.tar.gz. Run
./install.sh inside it (no root needed). Everything works as on Windows except
the Ctrl+Alt keys: use hands or controllers. Its own README.txt has the details.


=============================================================================
12. OPENVR (STEAMVR) GAMES: ALPHA VIEWS XR INJECTOR
=============================================================================
For OpenVR (SteamVR) games only. Alpha Views XR is an OpenXR layer, and
SteamVR doesn't let it into OpenVR games. Alpha Views XR Injector (desktop
icon or Start menu, if chosen when installing) loads GmoLargey's custom
OpenComposite (OpenComposite-Depth) instead of SteamVR for every OpenVR game:
the game then runs on your OpenXR runtime, Alpha Views XR works in it, and
Direct3D 11 games get their depth sent for box windows.
Not needed for OpenXR games (with depth or without), and it doesn't add depth
to OpenXR games that don't send it.
  Use OpenComposite   OpenVR games load OpenComposite-Depth
  Default             back to the OpenVR runtime list you had before
  Use SteamVR         OpenVR games load SteamVR
  Lock                stops SteamVR switching the list back when it starts
  OpenXR runtime      what OpenComposite runs on: your headset's or streamer's
                      runtime (installed ones are listed, "your default" is
                      the one you had; Add runtime... picks another .json).
                      Not SteamVR's: it would load OpenComposite again.
  Update OpenComposite-Depth...   pick a newer release zip from
                      https://github.com/GmoLargey/OpenComposite-Depth/releases
                      ("Back to the installed version" undoes it).
  OpenComposite settings   opencomposite.ini for every game. A game can have
                      its own beside its exe or openvr_api.dll.
Log: %LOCALAPPDATA%\OpenComposite\logs\opencomposite.log


=============================================================================
INSTALL, FILES, UNINSTALL
=============================================================================
Install: run AlphaViewsXR-Setup-1.7.1.exe (asks for admin), or for the zip,
extract it somewhere permanent and double-click Install.bat.

Files, in %LOCALAPPDATA%\AlphaViewsXR:
  log.txt               the last game's log (send it when reporting a problem)
  windows_<game>.cfg    saved windows for each game
  windows_<game>_preset1.cfg (2, 3)   that game's presets
  settings.cfg          hand cutout settings
  key_<runtime>.cfg     cutout colour for each runtime
  depthscale_<game>.cfg depth calibration for each game (section 7)
  OpenComposite\        the injector's OpenComposite-Depth (section 12)
  injector.cfg, openvrpaths.vrpath.original   the injector's settings

Uninstall: Windows Settings > Apps > Alpha Views XR, or Uninstall.bat for the
zip. If OpenVR games use OpenComposite, uninstalling puts back what they used
before. Saved windows are kept; delete %LOCALAPPDATA%\AlphaViewsXR to remove them.


=============================================================================
LICENCE
=============================================================================
Alpha Views XR is free, open-source software under the GNU General Public
License version 3 (GPL-3.0). You may use it for anything (including while
streaming or recording), share it, and change it. If you share a changed
version, or the program itself, you must also make its source code available
under the same licence. Full terms: LICENSE.txt.

Source code: https://github.com/GmoLargey/Alpha-Views-XR, and
AlphaViewsXR-<version>-source.zip published with each release. The test scene
includes the OpenXR loader and JsonCpp under their own licences:
THIRD_PARTY_NOTICES.txt.

It comes with NO WARRANTY: use it at your own risk.
- It can fail or show the wrong area at any time (for example if tracking is
  lost or a setting is wrong). Don't rely on it to keep you safe; keep your
  play area clear as you would without it.
- It adds an OpenXR API layer to your games. Some games, online services and
  anti-cheat systems don't allow programs that change what a game shows.
  Check that the games and services you use allow it.


Copyright (C) 2026 GmoLargey  -  https://github.com/GmoLargey/Alpha-Views-XR
If you want to support me: https://ko-fi.com/virtuallyreal
