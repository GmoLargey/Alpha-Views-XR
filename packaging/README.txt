ALPHA VIEWS XR  v1.8.1
by GmoLargey  -  https://github.com/GmoLargey/Alpha-Views-XR
If you want to support me: https://ko-fi.com/virtuallyreal
Free, open-source software under the GNU GPL version 3 (see LICENCE at the end).

See your real hands, wheel and flight controls inside PC VR games, through
your headset's passthrough:
  - your HANDS, tracked live
  - WINDOWS you place around your wheel, shifter, button box...
    A window can be flat or a BOX: a box only cuts out the game inside it, so
    you see your real wheel while the dials behind stay. (Boxes need the
    game's depth; without it a box is a plain cube of passthrough.)

Pictures of the controls: the Gesture guide folder (Gestures.png,
Controllers.png, Keyboard.png, Shapes.png).


=============================================================================
1. BEFORE YOU START
=============================================================================
You need Windows 10/11 (64-bit), a headset with passthrough streaming PC VR,
and a game in OpenXR mode with Direct3D 11 or Vulkan (Direct3D 12:
experimental, section 9; OpenGL: no; SteamVR-only games: section 12). Some VR
mods block other layers (e.g. Dead Space VR).

Check:
  1. The OpenXR runtime is your streamer's (SteamVR Settings > OpenXR, see
     Gesture guide\SteamVR-Settings.png).
  2. Same page, Manage OpenXR API Layers: Alpha Views XR is On.
  3. Passthrough, one of:
     a) ALPHA: turn on your streamer's alpha option (e.g. PICO Connect).
     b) COLOUR KEY: use your streamer's colour-key passthrough (e.g. Virtual
        Desktop) and pick the same colour here (Ctrl+Alt+C, section 6).
     c) HEADSET CAMERA: SteamVR headsets with cameras (Index, Vive Pro, G2
        with Oasis...). Chosen automatically.

Try the test scene first (Start menu). Put a hand behind the cube to test
hands behind objects; R or recentring brings the cube back.


=============================================================================
2. QUICK START
=============================================================================
  1. Start the game. Your hands already show.
  2. EDIT MODE: picture-frame gesture, both grips + triggers, or Ctrl+Alt+E.
  3. New WINDOW: picture frame around your wheel, both grips at opposite
     corners, or Ctrl+Alt+N (up to 32 per game).
  4. Adjust it with its handles (section 3).
  5. Save: thumbs up, grips + triggers, or Ctrl+Alt+E. Saved per game.


=============================================================================
3. WINDOW HANDLES (edit mode)
=============================================================================
Grab a window to select it. Pointing at a button shows its name.

  Blue arrows (centre)       move, tilt, turn
  Orange arrow (corners)     resize; under 2 cm deletes
  Magenta curve (corners)    round the corner
  Green box (right)          pull out for a box, push back for flat
  Solid box (beside green)   keep box on / off (section 7)
  Faces button (beside keep) which box faces show passthrough (section 7)
  Ring on a track (left)     see-through: up = more room, down = more game
  Padlock (above)            locks: tap for a list, tap what to lock
  Purple (above)             rectangle <-> free shape (section 5)
  Teal ring (above)          rectangle <-> circle
  Pencil (above, shapes)     draw the outline (section 5)
  Blue post (above, right)   snap upright / level (each press the next)


=============================================================================
4a. HANDS
=============================================================================
Grab: look at a handle and pinch anywhere (eye tracking), or pinch it directly.
Within reach: a dot shows where your pinch grabs; it learns from your pinches.
No eye tracking: beyond arm's length a laser comes from each hand; point and
pinch, like a controller (guide panel too). Box depth: pinch the green handle,
pull towards you or push away.

Gestures (hold about a second):
  Picture frame  both hands "L", thumbs together: edit mode, or new window
  Thumbs up      save and leave edit mode
  Thumbs down    delete the selected window
  Prayer         hand cutouts on / off
  V sign         next cutout colour

Virtual Desktop: turn on hand tracking forwarding (Quest, 1.30+), then
restart the game. PICO hands don't pass through: use controllers.


=============================================================================
4b. CONTROLLERS
=============================================================================
The game still gets the buttons: pause it while editing.
  Both grips + triggers, 1.2 s   edit mode on / save
  Trigger                        grab (touch, look, or laser)
  Both grips, 0.6 s              new window between the controllers
  Thumbstick up / down           box deeper / shallower
  Thumbstick press               next cutout colour
  B or Y, 0.8 s                  delete the selected window
Holding a window with the laser: thumbstick up / down pushes / pulls,
left / right turns.


=============================================================================
4c. KEYBOARD (Ctrl + Alt + key)
=============================================================================
  E      edit mode                    N      new window
  [  ]   box depth -/+ 1 cm           X      delete all windows
  P      windows on / off             J      hand cutouts on / off
  - =    hand cutouts smaller / bigger
  O      hands behind objects         V      tint cutouts
  C      cutout colour                G      guide panel
  1 2 3  load preset (Shift: save)    D      Direct3D 12 (section 9)
  K      force alpha (test only)


=============================================================================
5. FREE SHAPES
=============================================================================
Tap the purple button to switch a window to a free shape.
  - Orange points: drag to move, tap to remove.
  - "+" on an edge: pinch to add a point (up to 32).
  - Pencil: tap, then pinch and trace. Return to the yellow dot, or let go,
    to finish. Tap the red pencil to cancel.


=============================================================================
6. CUTOUT COLOUR
=============================================================================
Ctrl+Alt+C, a V sign or a thumbstick press cycles: alpha, green, blue, pink,
camera (when there is one). Saved per runtime.
  - Colour: set your streamer's colour key to the same colour. Pick one the
    game doesn't use much.
  - Camera: the picture is placed at each window's distance. camera.cfg
    (settings folder) can choose another camera: frame=1|2, pose=0|1,
    camera=N.
  - Steam Link: Room View > Key Mode: Key Content, same Key Color.
  - Partial see-through with a key colour needs a soft key (Steam Link: lower
    Key Threshold, e.g. 0.30). Steam Link on Quest keys alpha too.


=============================================================================
7. BOXES, KEEP BOXES, HANDS BEHIND OBJECTS
=============================================================================
These need the game's depth (guide panel: "Game depth: supported").

Box: only the game inside it is cut out. Fit it around the rim and hub, not
the dials behind. Up to 100 m deep.

Box faces: only the game seen through the chosen faces is cut out, like real
walls (e.g. "top + far wall" for a cockpit ceiling and wall).

Keep box: shows your room but keeps what the game draws inside (gold outline).
Keep its bottom just above the floor.

Hands behind objects (Ctrl+Alt+O): game surfaces nearer than your hand cover it.

Depth calibration: if boxes cut at the wrong depth (mostly OpenComposite
games), press "Calibrate depth" on the guide panel and follow its 3 steps:
mark your real wheel's face, find the game's wheel, centre the box on its rim.
Saved per game. Hold the button to cancel, or to reset to x1.


=============================================================================
8. GUIDE PANEL
=============================================================================
Shows the controls, the selected window and the game's status. Grab it to
move it. Ctrl+Alt+G hides it.
  - Hold to move all windows: hold and move your hand; all windows follow.
  - Presets 1-3: hold to save your windows, tap to load them.
  - Hands slider: how much room the hand cutouts show (0% = none).


=============================================================================
9. EXPERIMENTAL: DIRECT3D 12
=============================================================================
Start the game, press Ctrl+Alt+D, restart it. Ctrl+Alt+D again turns it off.
Send log.txt if anything goes wrong. UEVR: turn on "Enable Depth-based
Latency Reduction" for depth.


=============================================================================
10. TROUBLESHOOTING
=============================================================================
Check log.txt (see FILES).
  - No log: the game isn't OpenXR, or the layer is off (section 1).
  - Cutouts black or hidden: no alpha reaching the headset. Turn on alpha or
    use a colour key. (Before 1.8.1 some runtimes showed cutouts black even
    with alpha on: update.)
  - Handles don't light up when looked at: eye tracking off. Touch works.
  - No hand tracking: turn it on for PC games in your streamer.
  - Distorted view: restart the game after the streamer connects.
  - Off for one launch: DISABLE_XR_APILAYER_GMO_alpha_views_xr=1.


=============================================================================
11. LINUX
=============================================================================
Vulkan games on Monado, WiVRn or SteamVR: AlphaViewsXR-<version>-linux.tar.gz,
run ./install.sh. No Ctrl+Alt keys. See its README.txt.


=============================================================================
12. OPENVR (STEAMVR) GAMES: INJECTOR
=============================================================================
Alpha Views XR Injector runs OpenVR games through OpenComposite-Depth on your
OpenXR runtime, so the layer works there and Direct3D 11 games send depth.
Not needed for OpenXR games.
  Use OpenComposite / Default / Use SteamVR   what OpenVR games load
  Lock                 stop SteamVR switching it back
  OpenXR runtime       your headset's or streamer's (not SteamVR's)
  Update OpenComposite-Depth...   install a newer release zip
  Find game copies...  update old copies placed in game folders
  OpenComposite settings          opencomposite.ini for all games
Log: %LOCALAPPDATA%\OpenComposite\logs\opencomposite.log


=============================================================================
INSTALL, FILES, UNINSTALL
=============================================================================
Install: AlphaViewsXR-Setup-1.8.1.exe, or extract the zip and run Install.bat.

Files in %LOCALAPPDATA%\AlphaViewsXR:
  log.txt                   the last game's log (send it with problems)
  windows_<game>.cfg        windows (+ _preset1..3)
  settings.cfg              hand settings
  key_<runtime>.cfg         cutout colour
  depthscale_<game>.cfg     depth calibration
  OpenComposite\, injector.cfg   the injector's

Uninstall: Settings > Apps, or Uninstall.bat. OpenVR games go back to what
they used. Saved windows stay until you delete the folder above.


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
