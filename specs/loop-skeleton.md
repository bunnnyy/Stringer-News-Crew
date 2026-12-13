# The whole loop, rough (loop-skeleton)
Goal: one playable night from call to payday and back, end to end, as fast as possible. Rough is fine.
Size: big, but proof is minimal (speed over polish).

## Player sees / does
- The director: "Ok rather than fleshing the whole thing out. Can u super quickly just make the whole game loop.
  Super duper as quick as u can."
- **Garage (start of night, 8 PM):** you're in the garage (the edit-bay room, walkable or seated is fine) next to your
  car. Money and upgrades shown. "[E] HEAD OUT" starts the night.
- **Night:** a clock runs 8 PM -> 6 AM (12 real minutes by default). A city of a few greybox blocks (the game-scale
  street builder repeated on a 3x3 grid, one station building, your garage).
- **Scanner:** calls come in over the night (3 by default): a text line on a radio HUD ("10-50 MAJOR INJURY, 4TH AND
  GARNET") and a map marker / direction arrow. Calls expire if you don't get there in time.
- **Drive:** your car is drivable: E to get in/out, WASD, simple arcade handling, camera stays first person.
- **Scene:** arriving at a call spawns that incident at its site (the existing crash setup: wreck, victim, story kit,
  props, cop arriving ~60 s after the call, rival optional). Stage, film, leave whenever you like. Tape carries over.
- **Deliver:** drive to the station before 6 AM, "[E] DROP TAPE" at the loading dock. Not delivered by 6 AM = worth
  nothing.
- **Payday (6 AM):** back to the garage automatically: the morning-news payoff for the best clip of each delivered
  scene (existing news flow, one after another), money added.
- **Upgrades:** a simple list on the laptop with prices: better camera (+quality), more flares, a faster car, scanner
  that shows the cop ETA. Buy, then "NEXT NIGHT".
- Money and upgrades are saved between sessions (one save file). Arrest or confiscation still ends that scene's tape.

## Rules
- Reuse everything that exists: grading, Heat, cop, story kit, true story, morning news, bag, trunk, lights, fire.
- Only one incident is simulated at a time (the one you're at); the others are data (code rule).
- Numbers (night length, calls per night, call expiry, prices, upgrade effects, car speed) in one LoopTuning asset.
- Greybox everything; no new mockups; reuse existing UI styles. Pooled cars/props as usual; RenderWarmup for new things.
- The single-take "R to go again" flow stays as a debug option (F9) so the scene can still be tested alone.

## Not in scope
- Traffic, pedestrians, multiple stations, haggling, editing, co-op, real art, audio, a real map screen.

## Done when
- [ ] A headless smoke run drives a scripted night: head out, reach one call, record a clip, deliver, payday adds money.
- [ ] One screenshot each: driving at night with a call on the radio HUD; payday in the garage.

## Links
- design/concept.md "Core loop", "Police scanner", "Delivery", "Garage (home base)". PRODUCTION.md milestone 2.

## Open questions
- None. Build picks the quickest workable way for anything unspecified and lists it in the report.
