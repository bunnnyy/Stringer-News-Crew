# Pour, light, burn (p2-free-items)
Goal: tools work anywhere, with physical results: pour fuel where you aim, light it, and fire spreads along it.
Size: big (new physical system, Heat).

## Player sees / does
- The director: "No hold E stuff. Just like, u can pour gas anwyehre holding a gas can, etc. U can set it all up
  urself. No auto stuff."
- Gas can in hand, hold LMB: fuel pours in an arc where you aim and leaves a dark wet trail and puddles on the ground,
  on props, on the wreck. The can empties over time (gauge on its hotbar slot).
- Lighter in hand, LMB on anything soaked (or a lit flare thrown in): it catches; fire runs along the trail and
  puddles, burns a while, then dies down to smoke.
- Fire lights the scene orange, scores as Spectacle, and the wreck burning counts as "Burning Wreck" (p2-staging-payoffs).

## Rules (FireTuning asset)
- Fuel: pooled decal puddles, at most 64 alive; one puddle per 0.4 m of pour; can holds 10 s of pouring.
- Fire: a puddle ignites its neighbours within 0.6 m; spread ~1.5 m/s; each puddle burns 45 s. Pooled fire
  particles, at most 24 burning cells; one real orange light follows the biggest fire (budget in p2-lights).
- Fire on the victim or props: they char (darker tint), never destroyed; no gore beyond that.
- Fire is a ShotSubject: Spectacle, value 12 for a burning cluster, aim point at its centre.
- Heat: pouring while seen +20/s; lighting while seen +40 once (HeatTuning). The cop reacts to fire as staging.
- No allocation per frame while pouring or burning.

## Not in scope
- Fire damage to the player, fire spreading to buildings, explosions, extinguishers, fire trucks.

## Done when
- [ ] PlayMode test: a poured trail of 3 m lit at one end is fully burning within 3 s.
- [ ] Screenshot: the wreck burning, through the viewfinder.

## Links
- Design doc: design/concept.md "Staging" (Free item use, fire & atmosphere), "Cops & Heat".
- Mockup: mockups/approved/p2-hotbar-4-staging.png (gas can pouring a trail; small "LMB POUR" key hint like "LMB PLACE").

## Open questions
- None.
