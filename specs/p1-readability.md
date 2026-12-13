# Readability pass (p1-readability)
Goal: the scene is readable enough for the director to judge the first build: crash, victim and player visible.
Size: small. Tuning values only, no new systems.

## Player sees / does
- From the spawn, the crash, the smoke and the dark corner read through the fog.
- Through the viewfinder at the wreck, the car and the victim are clearly visible; grain shows in the dark but
  does not hide the picture.

## Rules
- Ambient level 0.12 -> 0.20 (WorldTuning). Fog density 0.035 -> 0.025 (RenderTuning).
- Viewfinder dark noise at most half its current strength (CamcorderTuning).
- Change the builders' defaults and the existing tuning assets, so a rebuild keeps the new values.

## Not in scope
- New lights, colour-grade changes, art. The director tunes the rest at the Prototype 1 gate.

## Done when
- [ ] Screenshot through the viewfinder at the wreck: crash and victim visible.

## Links
- Design doc: design/concept.md "Look & feel". Notes in queue.json (street-block, walk, viewfinder).

## Open questions
- None.
