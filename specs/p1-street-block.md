# One street block with a fresh crash (p1-street-block)
Goal: a small, readable night street where a car has just hit a pole, built so it can be regenerated.
Size: small.

## Player sees / does
- Spawns beside their own parked car (rust-bucket greybox, not drivable) about 30 m from the crash.
- A two-lane street with sidewalks, building blocks with lit windows, parked cars, 6 sodium streetlights,
  wet-looking asphalt, fog. One streetlight near the crash is dead, so that corner is dark.
- The crash: a sedan wrapped around a pole, bonnet up, one door open, smoke rising, glass and debris.
- A "prop bag" box at the player's car (props come in p1-victim-props).

## Rules
- Block about 60 m x 40 m; the intersection at the far end is where the cop arrives (p1-cop-heat).
- Built by an editor script, `Stringer.EditorTools.P1SceneBuilder.Build`, run headless; it writes
  Assets/Scenes/P1_Crash.unity and makes it the only scene in Build Settings. Rerunning it rebuilds the scene.
- Greybox only: Unity primitives and simple combined meshes, materials from p1-pixel-render.
- Streetlights: pole + emissive head + fake cone. At most 2 real spot lights in the scene (cap of 4 total
  leaves room for the cop car and one prop light). Shadows off.
- `LightZone` component (Shared): sphere or cone volume with an intensity 0-1, used later by grading to
  measure how lit a subject is. Each streetlight has one (intensity 0.9, radius 9 m); the dead one has none.
  Ambient light level 0.12 (tuning).
- Smoke: one pooled particle system, at most 300 particles.
- Spawn point, cop arrival path (a list of points from the intersection to a stop 15 m from the wreck) and
  perimeter centre are scene markers other items read.
- Layer names: Player, Props, Victim, Cop, World, Perimeter (in ProjectSettings, shared by later items).

## Not in scope
- Driving, traffic, pedestrians, interiors, audio, real art. No children anywhere (hard limit).

## Done when
- [ ] Rule test: the built scene has at most 4 real Light components and every streetlight but the dead one has a LightZone.
- [ ] Screenshot: from the spawn point and from 25 m up, looking at the crash.

## Links
- Design doc: design/concept.md "MVP / prototype goal" (one street block, one car-crash scene), "Look & feel".

## Open questions
- None.
