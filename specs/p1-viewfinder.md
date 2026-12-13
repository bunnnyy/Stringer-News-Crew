# Viewfinder, recording, live grade (p1-viewfinder)
Goal: raising the camcorder becomes a first-person VHS viewfinder where the player hunts for the shot and
sees the grade react live.
Size: big (feeds the grading rules).

## Player sees / does
- Hold right mouse: the view goes first-person through the camcorder. Release to lower it.
- Left mouse (while raised) starts and stops recording. Scroll zooms.
- Viewfinder overlay: REC dot, timecode, tape left, battery, corner brackets, scanlines, noise that grows
  in the dark, and the live grade meter (letter, bar, current tags). "+FAMILY TRAGEDY x1.5" pops up the
  first time a combo hits in a clip.
- Layout (the director's pick "B - Side rails", mockups/approved/p1-viewfinder-2.png): readouts in the corner
  brackets (REC top-left, clip timecode top-right, TAPE bottom-left, BATT bottom-right), take clock top-centre,
  a faint centre +. Shot rail on the right edge: tall bar filling upward in sodium orange, big letter and
  "SHOT" above, F-S marks beside it at their GradingTuning thresholds (bar top = score 30, tuning), live tags
  stacked under it. The combo pop-up ("+FAMILY TRAGEDY" / "x1.5") appears left of the bar at its fill
  height, then fades. Live tags use the last 2 s with the clip tag rules.

## Rules
- Camera at eye height 1.6 m, field of view 50 degrees, zoom 30-60. Walking while raised is slowed to
  1.5 m/s (MoveSpeedMultiplier). Walking adds a small sway, so standing still films steadier.
- Tape: 180 s per take (tuning). Recording stops when tape runs out. Battery is shown full, no drain.
- Each start-stop of recording is one clip, kept in the take's clip list.
- Sampling every 0.2 s while recording: for each ShotSubject within 40 m and in the view: screen area and
  off-centre from its renderer bounds (8 corners), one raycast from the camera to its aim point (a Cop-layer
  hit = blocked by cop), light from the LightZones at its aim point plus ambient (capped at 1), family
  distances; plus camera turn speed and the incident phase. Passed to the grading rules.
- Sampling budget: 0.3 ms per sample with 20 subjects. No allocations per sample.
- The viewfinder filter applies only while raised; it sits on top of the pixel render, not instead of it.
- Best still (for the results screen, p1-take-loop): while recording, when a sample beats the take's best
  sample so far, GPU-copy the camera's pixel-resolution image (before the viewfinder overlay) into a
  render texture, with that clip's number and timecode. Two pooled render textures (take best, current
  candidate); no readback, no allocation per sample.
- Pop-ups are pooled. All numbers in a `CamcorderTuning` asset.

## Not in scope
- Other camera tiers, audio, editing footage, replaying clips, battery drain.

## Done when
- [ ] Rule test: screen area and off-centre from bounds corners (centred box, box behind camera).
- [ ] Screenshot beside mockups/approved/p1-viewfinder-2.png, differences fixed or listed.

## Links
- Design doc: design/concept.md "Mechanics & controls" (Record), "Video grading", "Look & feel" (Viewfinder = filter).
- Mockups: mockups/approved/p1-viewfinder-2.png (options in mockups/p1-viewfinder/README.md).

## Open questions
- None.
