# Stringer: News Crew

> **Hook:** A co-op night-shift news-stringer sim: race the cops to crime scenes,
> "improve" reality for the shot, and sell the tape to the morning news before 6 AM.

Inspired by the *premise* of the film Nightcrawler. All names, characters, stations
and dialogue are original - no film names or quotes.

## Player fantasy
A deadpan, amoral hustler who speaks fluent corporate self-help and builds a media
empire one tragedy at a time. You start with a pawn-shop camcorder and a car that
stalls; you end with a fleet of vans, a newsroom and a detective on your trail.

## Pillars
1. **The Shot Above All** - every system feeds the grade of the footage. Ethics are a cost, never a rule.
2. **Race the Clock** - golden minutes before cops arrive, and the 6 AM broadcast deadline.
3. **Deadpan Brutality** - brutal events, pixelated and played completely straight. The comedy is the calm.

## Core loop
- **Moment to moment (~30 s):** listen to the scanner, decode, decide, drive. At a scene: find the angle, record, stage, dodge cops.
- **Short term (~5 min, one incident):** call -> race -> golden minutes (no cops) -> perimeter goes up -> cleanup. Earlier = better footage, more risk.
- **Session (one night, ~20-25 real min, 8 PM-6 AM):** chase several incidents, edit, deliver before 6 AM. Morning in the garage: payday, upgrades, hiring, sleep.
- **Long term:** station reputation, equipment tiers, staff, rivals, bigger "productions", a detective investigation arc.

## Mechanics & controls
| Verb | Input (KB/M, controller TBD) | What it does |
|------|-------|--------------|
| Walk / drive | WASD, E enter/exit car | First person on foot and in the car; co-op friends see your full body |
| Scanner | Q / car radio | Hear calls; decode codes (by ear early, auto later) |
| Record | Hold RMB to raise camera, LMB rec | Camcorder up to the eye: viewfinder; clip grade + live view meter |
| Gear | 1-8 / scroll | Shoulder bag shown as a hotbar that fades when idle; select a prop and place it (ghost preview, Q/E turn) |
| Loadout | E at your car trunk | Everything you own lives in the trunk; choose what goes in the bag (works mid-night) |
| Light | L / from the bag | Head torch (starter, weak, on/off), on-camera light, placeable light stands |
| Grab | F / hold | Physics grab for the victim and scene objects (R.E.P.O.-style, weight matters); the grabbable part highlights under the aim dot |
| Gaffer tape | G on held object | Freeze a prop/limb in place (GMod-style freeze) |
| Drop | H | Drop what is in your hand where you stand (physics); LMB places it precisely instead |
| Use item | Left mouse with an item in hand | Each item does its own thing anywhere: gas can pours where you aim, lighter lights it, prop places. No prompts |

**Police scanner** - calls = code (what) + district (wealth multiplier) + urgency.
Tiers: handheld (static, cheat sheet on dash, rough area) -> in-car decoder -> multi-band
(fire/EMS, exact pin, cop ETA) -> laptop + paid cop insider (early tips, cop units on map).

**Video grading** - sampled ~5x/sec while recording. Each tagged object in frame scores:
- *Subject value* + category tag: Tragedy, Spectacle, Crime, Human Interest, Absurd.
- *Framing*: screen size, centering, occlusion (1 raycast per tag), steadiness.
- *Quality*: camera tier, light level, audio (boom/lav).
- *Context*: freshness (incident phase), exclusivity (rivals present = less), district wealth.
- *Staging bonuses* and *combos* (see below). Penalties: shaky, dark, obstructed by cops.
- Result: letter grade per clip + category tags. Stations pay for the tags they want.

**Staging** - three layers: physics grab, gaffer tape freeze, using items freely.
- **Feedback:** a small pop-up when a staged element counts ("+TEDDY · FAMILY"), and a staging line on the results.
- **Payoffs:** props matter clearly next to the victim; 2-3 easy, discoverable combos per scene (e.g. "Burning Wreck").
- **Free item use, no prompts:** the director: "No hold E stuff. Just like, u can pour gas anwyehre holding a gas can,
  etc. U can set it all up urself. No auto stuff." Items are tools with physical results (fuel puddles and trails,
  fire that spreads along them); the grade recognises the result (e.g. fire near the wreck = "Burning Wreck").
  Using an item takes real time and is a big Heat jump if seen.
- **Bend the true story:** each scene has a true story; staging (adding, swapping, hiding real belongings) builds
  "your story". The lie size scales pay and Heat risk; the morning news airs your story or the truth (specs/p3-true-story.md).
- **Deadpan hints:** near an opportunity the protagonist mutters a one-liner (text), e.g. "Fire photographs well."
  A hint only; the player still does the action.
- Categories: body work (pose, drag into light, **relocate body to rich suburb**), scene
  dressing (teddy, child's shoe, "Just Married" cans, skid marks, flipping the wreck),
  fire & atmosphere (accelerant, burning tire, shoot out streetlight, fog, car alarms),
  directing people (re-cry, sad balloon for a bystander, crisis actors, leading interview questions,
  co-op friend plays dead), delaying help (block ambulance bay, stand on fire hose),
  cop handling (hoax calls, donuts, re-tie tape, disguises, lav mic on a cop),
  rival sabotage (fake calls, sugar in tank, swap tape, poach intern, brakes - then film it).
- **Productions** (late game): create news (oil on canyon bend, open zoo gate, withhold a
  suspect's footage to film the arrest). Huge pay, starts detective investigation.
- **Continuity & combos:** fact-checkers penalise nonsense (teddy at a crash with no sign
  of a family). Believable sets combo: car seat + teddy + juice box = "Family Tragedy"
  multiplier. Props only *imply* a story - no children ever appear (see Look & feel).

**Cops & Heat** - filming is legal; *staging* is the crime. Filming in front of cops is
allowed but "Obstructed" (~-40%, partly offset by "Police Activity" tag). Cops have vision
cones (Hitman-style). Heat: warning -> kicked off scene -> **tape confiscated** -> arrested
(night over). Donuts and a friendly detective reduce it. Muscle car is recognisable = more heat.

**Garage (home base)** - an open-world, walkable 3D garage: your computer for editing, a TV that airs your
footage, printer, corkboard, upgrades. The director: "my idea is like the open world 3d garage with ur computer for
editing and a tv and al lthat stuff". Prototype stand-in: a seated garage edit bay (specs/p3-news-garage.md).

**Editing (garage/studio)** - footage = timeline with a "value strip". Drag best 3-5
segments into slots; order bonus (wide -> close -> reaction). Pick a chyron: honest
("Minor fender-bender") vs sensational ("TERROR CREEPS INTO QUIET SUBURB") = more pay.
Editor hire automates it.

**Stations** (~5, each a news director NPC with a request board / soft contracts):
Bleeds-It-Leads morning show (gore, 6 AM deadline), 24h cable (fast, cheap, live feeds),
public broadcaster (wants dignified - stage subtly), Spanish-language station (different
districts/stories), tabloid site (Absurd tag, viral bonus). Exclusive = more pay; selling
to everyone = less pay and annoyed directors.

**Delivery** - drive the tape to the station yourself -> courier hire -> uplink van.

**Incidents** - crashes, house fires, wildfires, robberies, home invasions, chases,
standoffs; absurd ones (escaped zoo animal, celebrity DUI, gender-reveal wildfire,
sinkhole, raccoon at city council). Weather/calendar shift the mix.

**Rivals** - other stringer crews racing you to scenes; sabotage goes both ways.

## Goal, failure & progression
- **Structure:** career sandbox - no story campaign. Productions, rivals and the detective
  arc are systemic, triggered by what you do.
- **Progress:** money + per-station reputation -> equipment tiers, staff, vehicles, studio.
  Company rank in corporate-speak: Sole Proprietor -> ... -> Media Group.
- **Setbacks:** missed 6 AM deadline, confiscated tape, arrest, rival scoops, broken gear,
  staff quitting. No hard game over (TBD).
- **Difficulty:** more calls, faster cops, smarter rivals, detective arc as you scale up.
- **Tiers change how gear plays** (Phasmophobia-style), not just stats:
  - Camera: camcorder (VHS look, noisy in dark, 20-min tapes) -> prosumer HD -> broadcast ENG -> dashcam / button cam / drone.
  - Car: rust bucket -> used sedan -> muscle car -> news van (onboard edit, uplink) -> fleet.
  - Light: head torch (weak, short range) -> on-camera light -> placeable light stands -> roof light bar / light crew.
  - Audio: on-camera mic -> boom (2nd person) -> wireless lavs.
  - Staging kit: hands -> gaffer tape -> prop bag -> stage blood -> fog machine -> production tools.
  - Studio: kitchen laptop -> garage edit bay (grade preview) -> multicam -> newsroom.
  - Disguises: hi-vis vest -> press pass -> paramedic jacket -> coroner jacket.
- Tape and battery are limited resources (Content Warning-style).

## Co-op & solo
- 1-4 players, one shared company wallet (Lethal Company-style) + small personal perks.
- Natural roles: driver, navigator/scanner, camera, mic/stager/cop distraction.
- Heavy bodies are faster with two (R.E.P.O.-style). End-of-night reel watched together.
- **Solo must feel complete:** hired staff fill the roles (navigator auto-decodes, AI boom
  op follows you), hand truck/dolly for heavy bodies, incident pacing tuned for one player.

## Look & feel
- **Tone:** brutal events, pixel-art abstraction, delivered completely deadpan. Rated M.
- **No children in the game at all** - not as victims, bystanders or NPCs. Props (car seat,
  teddy, small shoe) may hint at an off-screen story for staging combos.
- **Art style:** low-poly 3D with hand-painted pixel textures, rendered at a reduced internal
  Current pick (Prototype 1 gate): pixel scale 2 with a reduced, dithered palette (look B); all values are tuning.
  Art direction: "Painted Blocks" (gritty NYC/Boston: chunky low-poly, hand-painted pixel textures,
  muted dirty colours, purple-grey night, light only from visible sources). Full rules: design/art-bible.md.
  resolution (pixel scale is a setting), point-filtered. Heavy fog, muted palette, pixel font UI,
  floating "+$" popups. Night city: sodium-orange streetlights, red/blue cop lights in fog, wet roads.
- **Viewfinder = filter:** REC dot, timecode, battery; image quality matches camera tier. Layout "side rails":
  shot grade bar on the right, Heat bar on the left (Heat also shows in third person); mockups/approved/p1-viewfinder-2.png.
- **Camera:** first person always (on foot, filming, driving). Gentle head bob with an on/off setting.
- **Narration:** protagonist's deadpan self-help one-liners as text barks (staging hints, results lines); voice TBD.
- **References:** Nightcrawler (premise/tone), Dead Rising photo mode, Content Warning,
  R.E.P.O., Lethal Company, Hitman, Viscera Cleanup Detail, Schedule I, the two attached art refs.

## Platform & constraints
- **Platform / input:** PC (Steam) first; keyboard/mouse + controller. Consoles TBD.
- **Engine / tech:** Unity, URP, Netcode for GameObjects, Steam relay transport,
  host-authoritative. Districts as additive scenes; pooled NPCs/traffic on spline lanes;
  few real lights (emissive + fake light cones); incidents simulated only near players;
  ragdolls simulate only while handled, then sleep/freeze; cap active ragdolls.
- **Team & time:** owner directs; Claude writes all code, shaders and tools, driving the
  editor via a Unity MCP bridge. Owner has Unity installed, no coding experience. Timeline TBD.
- **Art pipeline:** greybox first -> asset packs + pixel textures (sourcing TBD).

## Scope
- **Must:** third-person walk + drive, scanner calls, one district, incident lifecycle
  (golden minutes -> cops -> cleanup), recording + grading, physics staging + tape +
  free item use (pour, light, place), cops & Heat, one station + 6 AM delivery, money + basic upgrades,
  co-op 1-4 with solo support, pixel render pipeline.
- **Should:** editing/chyron, 3-5 stations + requests, staff hires, rivals, combos/continuity,
  more districts, equipment tier ladders, disguises.
- **Later:** productions + detective arc, drone/button cam, newsroom/fleet automation,
  weather/calendar events, absurd incident pack, consoles.

## MVP / prototype goal
- **Question to answer:** *Is arriving at a scene, staging it with physics and filming it
  for a grade fun on its own - for 3-5 minutes, with a cop on the way?*
- **Prototype 1 (single-player, throwaway Unity greybox):**
  - **In:** one street block, one car-crash scene, third-person walk, physics grab +
    gaffer tape, ragdoll victim, 6-8 props (teddy, shoe, flare, light...), viewfinder
    recording with live grade meter, end-of-take grade breakdown, one cop who arrives
    after ~60 s with a vision cone + Heat.
  - **Out:** driving, scanner, map, editing, stations, money, networking, real art, audio.
- **Queued** as batch 1 (queue.json p1-*, specs/p1-*.md): pixel look, street block, walk, grab + tape,
  victim + 8 props, grading rules, viewfinder, cop + Heat, take loop with results.
- **Next:** Prototype 2 = drive + scanner + 6 AM deadline loop. Then a networked vertical slice.

## Open questions
- Gore ceiling: blood yes - dismemberment?
- Fictional city: name, LA-like or something else?
- Narration: add voiced lines later, or text only?
- Player characters: one fixed protagonist + crew, or custom co-op avatars?
- Art sourcing: which asset packs; how pixel textures get made.
- Which Unity MCP bridge; Unity version.
- Economy numbers, night length, save system.
- Controller support from day one?

## Turned down
Ideas the director said no to. Never offer them again. Format: "- keyword: what and why" (the guard
flags any spec that mentions the keyword outside its Not in scope list).
- (none yet)

## Prototype findings
**Prototype 1 gate (2026-12-13, build 0a59e9a).** Director: "The general concept is very good." Changes asked,
being judged together before any building:
- Camera: "I think we should do first person, 3rd doesnt seem to feel good."
- Props: "Grabbing props also feels weird, i think an inventory or a inventory wheel/prop wheel works best."
  "I dont want it like phasmophobia where u can only pickup certain items, id rather we just have all the stuff
  we bought on us, and we can select. Maybe hotbar, or selection wheel. And selecting whats in those hotbar/wheels
  determines whats in them, thru a loadout selector or smth. Would be nice if its grounded and not too immersion breaking."
- Light: "holding a flashlight is awkward while trying to film, what else can we do with this."
- Clips: "showing what clip ur currently recording would be cool too ... it isnt super clear if what u recorded just
  got saved"; "not super clear how many clips ive recorded".
- Grade: "The judging feels weird ... goes up and down lots"; "the top big letter saying our overral rating and the
  bar showing our current view rating."
- Look: "I dont lvoe the pixelated so much ... things far away are wayy to pixelated compare to stuff near us ...
  provide other options though."
- Aim: "when ur cursor is over something u can drag, u have the center dot, or its overlayed over the part u can
  move around, otherwise u dont."
- Head bob (viewfinder): "cool ... can get sickening. Chill it out a bit."
- Staging impact: "what unethical things could I have done in that playtest? It seemed like nothing I did made a
  big difference." Pillar 1 (ethics as a cost) is not felt yet: props are worth 1-4 next to the victim's 10, the
  only combo needs four things in one frame, staging gives no feedback, and there are no context actions.
- Performance bugs: "lots of lag when i go near cop/cop car"; "i also lag like crazy moving a body". Evidence:
  bugs/2026-12-13-playtest1-*. Frames run uncapped (~1-2 ms), with 57 of 366 seconds holding a hitch over 30 ms;
  dragging a body averages 21 ms frames with 160-400 ms spikes. The perf log's physics column reads 0 (broken probe).
**Revision preview (2026-12-13, first person + bag + trunk + lights).** Director:
- "Q and E should be hold to rotate, lights should ghost what the light would would actually look like too."
- "theres no hint to press e to open inveotry and the boot blockls it anyways And its dark."
- "it feels super basic and boring right now. Like its not rlly what i imagined, theres no vibe and enviroment or
  storytelling or anything. But i know its a prottype. Can we mockup some ideas on that."
- "we should be able to crouch and jump and also view bob is way too strong still"
- "the whole part of the game of setting up a scene, with props doesnt feel great right now. Like putting the
  teddybear or light or whatever and doing all that setup. Doesnt feel like im really being that sneaky and unethical"
- Asked to compare with the film: the loop is only the middle (staging/filming); no race, payoff, rival or climb.

## Changelog
- 2026-12-13 - Created from brainstorm.
- 2026-12-13 - No children in the game (props may imply them). Career sandbox, no story.
- 2026-12-13 - Title set: "Stringer: News Crew".
