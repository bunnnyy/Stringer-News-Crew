# Game-scale street (p2-game-scale)
Goal: the greybox street and the player use the art bible's proportions, so later art drops in at the right size.
Size: small. Builder numbers and tuning only.

## Player sees / does
- The director picked proportions "B - Game Scale" (design/art-bible.md section 5, mockups/approved/art-scale-2.png):
  spaces about 1.2x real, people and props real size.
- The street feels a little roomier in first person: wider sidewalks and road, taller storeys and lamps.

## Rules (from design/art-bible.md section 5)
- Street block builder: two-lane road 8 m (4 m lanes), sidewalks 4 m with a 0.2 m kerb, storeys 3.6 m, doors
  1.3 x 2.6 m, windows 1.3 x 1.8 m with a 1.0 m sill, streetlamps 7.5 m tall (cones and LightZones moved to match).
- Cars 2.0 m wide, 1.55 m tall (player car, parked cars, wreck); the trunk keeps working.
- Player: body 1.8 m, eye height 1.7 m (PlayerTuning; replaces 1.6 m from p2-first-person).
- Scene markers (spawn, cop path, perimeter centre) and the cop's perimeter radius are re-checked so nothing ends
  up inside a building or the kerb.
- Rebuilt by BuildAll.P1; tests that check distances on flat test ground are unaffected.

## Not in scope
- Real art, building kits, new districts, prop sizes (already real size).

## Done when
- [ ] Screenshot from the spawn toward the crash, first person, after the rebuild.

## Links
- Design doc: design/art-bible.md section 5 (Proportions). specs/p1-street-block.md, specs/p2-first-person.md.

## Open questions
- None.
