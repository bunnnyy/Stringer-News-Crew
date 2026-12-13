# Walk in third person (p1-walk)
Goal: the player walks and runs around the block with a third-person camera that feels steady.
Size: small.

## Player sees / does
- WASD walks, Shift runs, the mouse orbits the camera. A greybox adult stringer holding a boxy camcorder.
- A small centre dot shows what grab (p1-grab-tape) would aim at.

## Rules
- CharacterController. Walk 3.0 m/s, run 5.5 m/s, acceleration 12 m/s2, gravity -20 m/s2. No jump, no crouch.
- Camera: orbits 3.5 m behind the character, 0.6 m right shoulder offset, pitch -60 to +70 degrees,
  pulls in when a wall is between camera and character. Mouse sensitivity 0.12 degrees per mouse unit.
- `MoveSpeedMultiplier` hook (0.35-1.0) that grab and the viewfinder use to slow the player.
- Input System actions asset (shared area): one "Player" map with all Prototype 1 actions so later items
  need not touch it: Move (WASD), Look (mouse), Run (Shift), Grab (hold F), Tape (G), RotateHeld (Q/E),
  HoldDistance (scroll), RaiseCamera (hold right mouse), Record (left mouse), Zoom (scroll while raised),
  EndTake (hold Tab), Restart (R), Pause (Esc). (F5 pixel scale is read by p1-pixel-render directly.)
- The game camera is the `PixelCamera` prefab from p1-pixel-render; this item adds the orbit to it.
- Cursor locked and hidden while playing; Esc frees it.
- All numbers in a `PlayerTuning` ScriptableObject.

## Not in scope
- Animation beyond a simple bob, controller (gamepad) bindings, driving, entering the car.

## Done when
- [ ] PlayMode test: running forward for 2 s from rest moves the character 9.5-11.5 m (on flat test ground).
- [ ] Screenshot: the character at the spawn point, crash visible in the fog behind.

## Links
- Design doc: design/concept.md "Mechanics & controls".

## Open questions
- None.
