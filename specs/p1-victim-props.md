# Ragdoll victim and eight props (p1-victim-props)
Goal: the scene has something to stage: an adult crash victim and a bag of props that each tell part of a story.
Size: small.

## Player sees / does
- An adult victim (greybox ragdoll) lies near the wrecked car, a dark stain under them.
- The prop bag at the player's car holds: teddy bear, small shoe, car seat, juice box, 3 road flares,
  clamp light, gas can, spilled handbag. Each can be grabbed and taped (p1-grab-tape).
- A lit flare glows red and lights what is near it; the clamp light throws a white cone where it points.

## Rules
- Victim: adult only (hard limit: no children), 11 bodies, 75 kg total, `ShotSubject` Tragedy value 10.
- Ragdoll sleep: kinematic unless handled or settling. After release it settles; when every body moves
  under 0.05 m/s for 0.5 s (or 3 s pass) it goes kinematic. At most 3 ragdolls simulate at once (tuning).
- `ShotSubject` component (Shared): category (Tragedy, Spectacle, Crime, HumanInterest, Absurd), base value,
  aim point, flags FamilyProp / FamilyAnchor / Wreck. Also on the scene's wreck (Spectacle 6) and smoke (Spectacle 2).

| Prop | Category, value | Mass | Notes |
| --- | --- | --- | --- |
| Teddy bear | Tragedy 3 | 0.4 kg | FamilyProp |
| Small shoe | Tragedy 3 | 0.3 kg | FamilyProp |
| Juice box | Tragedy 1 | 0.2 kg | FamilyProp |
| Car seat | Tragedy 4 | 6 kg | FamilyAnchor |
| Road flare x3 | Spectacle 3 | 1 kg | lights on first grab; LightZone r 6 m, 0.8; burns 120 s |
| Clamp light | none | 2 kg | LightZone cone 10 m, 1.0; one real spot light allowed |
| Gas can | Spectacle 2 | 5 kg | |
| Spilled handbag | Crime 2 | 1.5 kg | |

- Props are pooled; a take reset (p1-take-loop) puts them back in the bag.
- Values and masses live in one `PropCatalog` ScriptableObject.
- No blood beyond the stain decal in Prototype 1 (gore ceiling is an open design question).

## Not in scope
- Prop shop, more props, context actions (pour fuel, light fire), stage blood, children (never).

## Done when
- [ ] Rule test: the ragdoll sleep rule (settled -> kinematic; held -> never kinematic; cap of 3).
- [ ] Screenshot: the victim by the wreck and the eight props laid out by the car.

## Links
- Design doc: design/concept.md "Staging", "Look & feel" (no children), "MVP / prototype goal".

## Open questions
- None.
