# Flares light the scene, plus a readability pass (p1-flare-light)
Goal: a lit road flare actually lights the victim and props near it, and the scene is readable enough for the
director to judge the first build.
Size: small.

## Player sees / does
- Drop a lit flare by the victim: the victim, props and road around it glow red and become readable.
- With several flares lit, the one nearest the player's camera lights things; the others keep their red glow.

## Rules
- One real point light, red (#E0312B), range 6 m, intensity tuned so a 0.8 LightZone reads clearly; shadows off.
  It moves to the lit flare nearest the active camera each 0.2 s (no per-frame search allocations).
- A slight flicker (intensity +/- 10 %, 8 Hz) so it reads as fire. Off when no flare is lit.
- This is the scene's 4th and last real light (2 streetlight spots + clamp light + this). The cop car uses
  emissive + fake cones only (p1-cop-heat).
- Numbers in the existing staging tuning asset.
- Readability pass (tuning defaults only, no new systems): ambient level 0.12 -> 0.20 (WorldTuning), fog density
  0.035 -> 0.025 (RenderTuning), viewfinder dark noise at most half its current strength (CamcorderTuning).
  The crash, the victim and the player must be readable from the spawn and through the viewfinder at the wreck.

## Not in scope
- More real lights, shadows, fire, smoke from flares, other prop light changes.

## Done when
- [ ] Screenshot: the victim corner with one lit flare beside it, before and after (light off / on).
- [ ] Screenshot: the viewfinder aimed at the wreck after the readability pass (crash and victim visible).

## Links
- Design doc: design/concept.md "Staging" (fire & atmosphere), "Look & feel". specs/p1-victim-props.md (flares).

## Open questions
- None.
