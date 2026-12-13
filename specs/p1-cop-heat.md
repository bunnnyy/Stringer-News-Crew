# The cop and Heat (p1-cop-heat)
Goal: a cop arrives about a minute in, and being seen staging the scene raises Heat until the tape is taken.
Size: big (Heat rules).

## Player sees / does
- 15 s before the cop arrives, a red/blue siren icon and "Cop ETA 0:15" countdown appear in a red/blue
  bordered box above the Heat rail (no audio in Prototype 1).
- Heat rail (the director's pick "B - Side rails", mockups/approved/p1-viewfinder-2.png): left edge, mirror
  of the shot rail, "HEAT" above, filling upward blue to red, marks with "WARNING", "KICKED OFF",
  "TAPE TAKEN" at the HeatTuning thresholds; a crossed step's word turns red and larger. The rail and siren
  box show in third person and in the viewfinder (staging happens with the camera lowered).
- A patrol car with flashing red/blue light bars drives in from the intersection and parks. One cop walks
  to the wreck, then strings police tape in a ring around it and patrols the ring.
- The Heat rail fills when the cop sees you staging.
- At Warning the cop turns to you and a text bark appears ("Hey. Back off."). At Kicked off the screen
  fades and you stand outside the tape. At Tape confiscated the take ends.
- Filming the cop is legal and adds no Heat.

## Rules (Heat in pure C#, Stringer.Rules.Heat; all numbers in a `HeatTuning` asset)
- Cop arrives at a random 50-70 s after the take starts. Car 12 m/s along the scene's arrival path, parks
  15 m from the wreck. Lights are emissive + fake cones, flashing at 2 Hz; no real lights.
- 10 s after arriving the perimeter goes up: radius 8 m around the wreck. Patrol 4 points on the ring at
  1.4 m/s, 3 s pause at each, facing the wreck.
- Vision: 100 degree cone, 18 m, two line-of-sight rays (player head and chest), checked 5 times a second.
- Heat 0-100. Seen while handling a body +30/s; handling a prop +12/s; each tape seen +15 once; inside the
  perimeter while seen +8/s; re-entering after Kicked off +20/s. Nothing before the cop arrives.
- Decay -4/s once 3 s have passed without a gain.
- Thresholds: 25 Warning; 50 Kicked off (moved outside the ring); 80 Tape confiscated (take ends, all clips
  of the take grade F "Tape confiscated").
- The cop is a ShotSubject: Crime 2 ("Police Activity"); standing between camera and subject obstructs it.
- The phase switches from Golden to CopsOnScene when the cop arrives (grading freshness).

## Not in scope
- Arrest, donuts, disguises, bribes, more cops, ambulance, the detective arc, a cop chasing the player.

## Done when
- [ ] Rule tests: gains and decay over a scripted 20 s; the three thresholds; no Heat before arrival.
- [ ] Screenshot of the third-person view with Heat at Warning beside mockups/approved/p1-viewfinder-2.png
  (lower-left picture), differences fixed or listed.

## Links
- Design doc: design/concept.md "Cops & Heat", "Core loop" (golden minutes).

## Open questions
- None.
