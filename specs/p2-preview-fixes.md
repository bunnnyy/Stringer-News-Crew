# Preview fixes: turning, light preview, trunk, crouch/jump, bob (p2-preview-fixes)
Goal: fix what the director hit in the revision preview: stepwise turning, blind light placement, the trunk.
Size: small. Severity: wrong / looks wrong (PRODUCTION.md).

## Player sees / does
- The director: "Q and E should be hold to rotate, lights should ghost what the light would would actually look like
  too. Like the shine or whatever. And theres no hint to press e to open inveotry and the boot blockls it anyways
  And its dark."
- Q/E: hold to turn smoothly (placement copy, and a held object); a tap still nudges. Alt+scroll unchanged.
- Placing a light stand: the see-through copy also shows its light: the stand's real spot light and fake cone switch
  on at the copy, so you see exactly where it will shine before you place it.
- At the back of your car: "[E] OPEN TRUNK" shows under the view centre when you're in range (and "[E] CLOSE" while
  open), in the place-hint style.
- The open trunk can always be reached: the lid and car body never block the aim ray or the view into the trunk.
- The director: "Oh also we should be able to crouch and jump and also view bob is way too strong still".
- Crouch: hold Left Ctrl to crouch (eye height 1.0 m, walk 1.5 m/s); you can film crouched for low shots. You stand
  up when released unless something is above you.
- Jump: Space, about 0.9 m high, not while crouched or with the trunk open.
- Head bob: a quarter of the original strength (half of today's), walking and in the viewfinder; the toggle stays.
- The trunk is readable: the trunk lamp lights its contents clearly (brighter emissive glow and fake light; no new
  real light), and the view into the trunk is not dark.

## Rules
- Turn speed while holding Q/E: 120 deg/s (InventoryTuning); a tap under 0.15 s turns one step as today.
- The light preview uses the stand's own light (it is one of the 8 budgeted lights, only on while previewing or placed).
- E by context: with a placeable item in hand, E only turns the copy (with Q). With empty hands, E opens the trunk
  at the car or picks up a placed prop; the "[E] OPEN TRUNK" hint shows only with empty hands.
- Crouch/jump numbers and head bob strength in PlayerTuning. New bindings (Crouch, Jump) in the shared input actions.
- Trunk reach: E works within 1.8 m of the trunk's open edge, from behind or the sides; the aim ray ignores the car's
  own colliders while the trunk is open.

## Not in scope
- New lights, trunk redesign, other hints.

## Done when
- [ ] Screenshot: placing a light stand with its preview shining on the victim.
- [ ] PlayMode test: holding Crouch lowers the eye to 1.0 m; Jump lifts the player at least 0.8 m.
- [ ] Screenshot: standing behind the car with "[E] OPEN TRUNK", and the open trunk clearly lit.

## Links
- design/concept.md "Prototype findings". specs/p2-bag-hotbar.md, specs/p2-trunk-loadout.md, specs/p2-lights.md.

## Open questions
- None.
