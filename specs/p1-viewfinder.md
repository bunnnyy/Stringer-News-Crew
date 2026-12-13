# Viewfinder, recording, live grade (p1-viewfinder)
Goal: raising the camcorder becomes a first-person VHS viewfinder where the player hunts for the shot and
sees the grade react live.
Size: big (feeds the grading rules).

## Player sees / does
- Hold right mouse: the view goes first-person through the camcorder. Release to lower it.
- Left mouse (while raised) starts and stops recording. Scroll zooms.
- Viewfinder overlay: REC dot, timecode, tape left, battery, corner brackets, scanlines, noise that grows
  in the dark, and the live grade meter (letter, bar, current tags). "+FAMILY TRAGEDY x1.5" pops up the
  first time a combo hits in a clip. The look comes from the user's pick in mockups/p1-viewfinder.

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
- Pop-ups are pooled. All numbers in a `CamcorderTuning` asset.

## Not in scope
- Other camera tiers, audio, editing footage, replaying clips, battery drain.

## Done when
- [ ] Rule test: screen area and off-centre from bounds corners (centred box, edge box, box behind camera).
- [ ] PlayMode test: recording 3 s aimed at the victim gives 14-16 samples, each with the victim as a Tragedy subject.
- [ ] Screenshot beside the picked mockup (mockups/approved/p1-viewfinder-*), differences fixed or listed.

## Links
- Design doc: design/concept.md "Mechanics & controls" (Record), "Video grading", "Look & feel" (Viewfinder = filter).
- Mockups: mockups/p1-viewfinder (to be drawn by Stringer · Mockups; the user picks before this UI is built).

## Open questions
- None.
