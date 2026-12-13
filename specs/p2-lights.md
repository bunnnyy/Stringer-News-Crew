# Head torch, camera light, light stands (p2-lights)
Goal: the player can light a shot without holding a flashlight: a weak head torch, a light on the camcorder, and
light stands they place and aim.
Size: small.

## Player sees / does
- The director: "holding a flashlight is awkward while trying to film"; "maybe first one is a head torch, u can turn on
  and off. But gives bad range and low strength compared to others."
- L toggles the head torch (always worn): a small, weak warm pool where you look.
- Camera light (a bag item): while it is in the bag, the camcorder has a light on top; T toggles it while the camera
  is up. Brighter and longer than the head torch, aimed where you film.
- Light stand (a bag item, 2 owned): place it like a prop, then it stands and shines where it was facing; Q/E turn
  it before placing; grab its head (F) later to re-aim. The clamp light prop is replaced by the light stand.

## Rules (all in a LightsTuning asset)
- Head torch: spot, 25 degrees, range 6 m, intensity low; LightZone level 0.35 at the centre.
- Camera light: spot, 35 degrees, range 10 m; LightZone 0.7.
- Light stand: spot, 50 degrees, range 12 m; LightZone 1.0.
- Real light budget becomes 8 per scene (shadows off on all): 2 streetlight spots, flare light, head torch, camera
  light, 2 stands, 1 spare (fire, p2-free-items). URP per-object light limit raised to 8. Lights that are off cost nothing.
- Grading reads the new lights through LightZones like every other light.

## Not in scope
- Light colours / gels, batteries, buying lights, roof light bar, light crew.

## Done when
- [ ] Screenshot: the dark victim corner lit by one light stand, viewed through the viewfinder.
- [ ] The scene light-count test is updated to the new cap of 8 (Manager-approved test change, recorded here).

## Links
- Design doc: design/concept.md "Mechanics & controls" (Light), "Goal, failure & progression" (light ladder).

## Open questions
- None.
