# Stringer: News Crew - art bible (living draft)

Draft by Stringer · Mockups. Each section fills in as the director picks mockups; open sections say what decides them.
This is the one home for art rules (design/concept.md "Look & feel" points here); kept by Stringer · Mockups.

How other teams do it (research, 2026-12-13): an art bible is written after the design doc and before art production,
and is the one reference every asset is checked against. Common sections: art style and pillars, references and
mood boards, colour palettes with hex codes, lighting, shape language, materials and textures, characters,
environments, props, VFX, UI, and technical standards (texel density, poly budgets, naming, LOD). Some teams split it
three ways: the bible says how the world is built, discipline style guides give per-discipline detail, and art plans
apply it level by level. Bloodless uses a small set of light-shaded colours plus a few accent colours that ignore
lighting; Dead Cells uses complementary palettes indoors and analogous ones outdoors.
Sources: Polycount wiki art bibles; Telang, "Game Art Bible - The secret sauce", GDC 2013; Game Developer deep dives on
Bloodless, Ikenfell and Dead Cells; Aeno art bible PDF; kiwitrek art bible guide.

## 1. Pillars of the look
Picked 2026-12-13: "A - Painted Blocks" (mockups/approved/art-direction-1.png). Mood line: "Charming from far,
disgusting up close."
- **Painted, not modelled.** Chunky low-poly shapes; every bit of detail is hand-painted pixel texture.
- **A dirty, lived-in city.** Rough NYC / Boston block: soot, grime, rust, trash, steam, tags. Nothing is ever clean.
- **Light tells the story.** Night is purple-grey; light only comes from things you can see, and the shot is where
  the light is (serves The Shot Above All).
- **Deadpan.** Mundane, stiff, matter-of-fact; the brutality is never dramatised by the art.
Rejected directions (do not mix in): voxels, faceted ink outlines, cardboard flats, plain untextured low-poly; and render-only looks (one-bit,
shadow play, neon, sodium noir, 2004 beige).

## 2. References and mood board
- Director's refs (2026-12-13): a hand-painted pixel-texture low-poly diorama room (warm candle light, purple night,
  mossy brick); an early-2000s mundane satirical shooter mall (washed beige, stiff low-poly people). Style only: no
  real people, no children, no names.
- Director's words: "quite gritty and grungy, like a dirty NYC or rough boston neighbourhood feel. But still that pixel
  hand drawn art style".

## 3. Palette
- Muted, dirty city colours (the picked frame): brick #844a36 #925440 #743f30 #9e5e42 (lit edge #b87a58), mortar
  #3e2e26, soot #2a2220, grime #56603e, concrete #857c70 #9a9282 #8e8676, asphalt #302f33 #2a292d #363539,
  faded line paint #c8ac54, metal #211e20, rust #74422a, glass #1a2228, car teal #56707a.
- Light colours: window warm #f6cc88, TV blue #7a9ad6, bodega fluorescent #d0ecd8, sodium #f0962f.
- Night ambient: purple-grey (multiplier about 0.48, 0.44, 0.62).
- Accents that ignore the night and always read: cop red/blue, flare red, REC red, tail lights, lit signs.
- Final image: pixel scale 2, 24 levels per channel with a fine 4x4 ordered dither (the shipped look, design/concept.md
  "Art style"). Mockup frames use fewer levels to show the steps more clearly.
Open: the full master palette (exact count) once characters and props are drawn.

## 4. Light
- Purple-grey night fills every shadow; pools of warm lamp, mint bodega, red flare and white headlight light.
- Light falls off in a few visible bands (painted look), not smooth gradients.
- Every lamp: a glow at the head, a pool on the ground, a wash on the nearest wall.
- Budget: at most 8 real lights per scene, shadows off (specs/p2-lights.md); everything else is emissive surfaces plus
  fake cones and glows (Game/CLAUDE.md). "Light only from visible sources" keeps every real light a visible lamp,
  flare, torch or stand.
Also settled: sodium streetlights, red/blue cop lights
in fog; light only from things you can see.

## 5. Shape language
- Chunky boxes, thick walls, a little larger than life; big readable silhouettes (fire escapes, water towers, wires).
- Few polygons: detail is never modelled (no modelled bricks, bolts, window frames beyond a simple box).
- **Proportions** (picked 2026-12-13, "B - Game Scale", mockups/approved/art-scale-2.png): spaces about 1.2x real,
  people and props real size, so first person has room to move, drag bodies and play co-op.

  | Measure | Size |
  | --- | --- |
  | Storey | 3.6 m |
  | Door | 1.3 x 2.6 m |
  | Window | 1.3 x 1.8 m, sill 1.0 m |
  | Sidewalk | 4 m, kerb 0.2 m |
  | Two-lane road | 8 m (4 m lanes) |
  | Car (w x h) | 2.0 x 1.55 m |
  | Streetlamp | 7.5 m |
  | Adult / eye height | 1.8 m / 1.7 m |
  | Props | Real size (section 9) |
- Every building kit (section 7) is built to these numbers.

## 6. Materials and textures
Picked 2026-12-13: "B - Grimy Detail" (mockups/approved/art-materials-2.png).
- Hand-painted pixel textures, **12 texels per metre** on every asset (a 2 m wall is a 24 x 24 texture), point-filtered.
- **5 shades per material ramp**, hard steps between shades (no blended gradients inside a texture).
- **Heavy grime**: soot rising about 1.3 m from the ground, stains, drips under sills, rust blooms, odd dirty bricks,
  grime collecting in corners. Nothing is ever clean.
- Painting rules: bricks have a lit top edge and a darker left edge; sidewalks are 1.5 m slabs with joints, cracks and
  gum; asphalt is patched and cracked with faded line paint; car paint has one clearcoat streak, dents and rust at the
  sills; metal is black iron with rust; glass is dark with one streak, lit panes glow; cloth is a fine dull weave;
  skin is smooth with few shades; trash bags have folds and one hard shine; cardboard has ribs, tape and printed marks.
- Ramps (dark to light): brick #5e3224 #743f30 #844a36 #925440 #b87a58; painted brick #6a635a #787066 #857c70 #90877a
  (peel #d2c4a0); sidewalk #6e685c #7a7466 #857c70 #8e8676 #a49c8c; asphalt #1e1d21 #242327 #2a292d #302f33 (line
  #c8ac54); car paint #34444c #3e5058 #4a5e68 #56707a #86a2ac; metal #121014 #18161a #211e20 #2e2a2c (rust #5a3220
  #74422a #8e5634); glass #0e141a #1a2228 #26323a #4e6670 (lit #f6cc88); wood #3e2a1a #4a3220 #5e4028 #7a5a3a #9a7a52;
  cloth #1e1a18 #24201c #2e2a26 #38322c #4e463e; skin #6a4e3a #7a5c46 #8a6a52 #a07c60 #b89474; trash bag #0c0c0e
  #141416 #1c1c20 #2a2a30 #5a5a66; cardboard #6a4c2e #7a5a36 #8e6a42 #a07a4a #c0a06c.
- Watch: fine texels can shimmer far away; fog and the dither hide it (point filter, no mipmap blur).

## 7. Environments
Districts picked 2026-12-13: "B - Different Kits" (mockups/approved/art-districts-2.png). Each district is built from its
own building kit, so you know where you are (and how rich it is) from one glance at a wall.
- **Poor block:** brick tenements, fire escapes, water towers, tagged shutters, ghost ads, trash piles, heavy grime.
- **Middle block:** brownstone rowhouses: big stone blocks, light cornice bands, tidier, little trash.
- **Rich block:** white stucco, planters, no fire escapes or tags, clean, many lit windows.
- **Industrial:** corrugated metal sheds, rust, floodlights, almost no windows.
- **One city:** every kit shares the palette, the material and light rules, and the street furniture (sodium lamps,
  hydrants, kerbs, wires, the bodega), so districts differ in walls and props, not in style.
- Street kit everywhere: bodegas with awnings, stoops, fire escapes (poor), water towers, sagging wires, manhole steam
  stacks, trash bags, hydrants.
- **Story at every scene** (vibe pick A, mockups/approved/vibe-1-story.png): each incident spawns a small "what just
  happened" kit painted to section 9: glass, an open door with its dome light on, hazards blinking, a phone lighting
  up with missed calls, spilled takeout, one adult shoe off (clearly adult, never the small-shoe prop), a leash with no dog. Details only imply; never gore, never a child.
- **A living block** (vibe pick B, mockups/approved/vibe-2-alive.png): a 24-hour laundromat, TVs flickering in windows,
  steam stacks, laundry lines across the street, a late bus, the bodega clerk in the doorway, light rain on a wet street
  that mirrors every lamp. Glow is emissive; real lights stay within the budget (section 4).
- **Your garage edit bay** (morning-news pick, mockups/approved/morning-news-5.png): old brick, a bare bulb, a corkboard of
  clippings with red string, a tool pegboard, the scanner on a shelf, an ON AIR sign, a decent laptop with a cheap timeline
  editor, an early-2000s box TV (black and silver plastic, flat glass, 4:3) on a media console, a flip phone, tapes and cold
  coffee. In the final game it is a walkable 3D garage in the world.
- **Arrival framing** (vibe pick C, mockups/approved/vibe-3-arrival.png): letterbox bars, the scanner line in green
  monospace, one deadpan voice-over line in the pixel font.
Open: landmarks per district; how many districts the vertical slice needs (design/concept.md Scope: one district).

## 8. Characters
Picked 2026-12-13: "Mix D and G" (mockups/approved/art-characters-8.png): PS1-painted faces on a body shape per role.
- **Adults only, always.** Adult proportions (head about 1/7 of height, never more than 1/5) and adult cues on every
  body (shoulders, stubble, posture, clothes). No childlike figures anywhere; props may only imply a story.
- **A silhouette per role** (about two thirds as exaggerated as a pulp caricature): cops are broad, bodega clerks round,
  the stringer thin, rivals stocky, pedestrians tall. Roles read from across the street; a cop is spotted by shape.
- **Bodies:** smooth low-poly (no boxes): tapered arms and legs, round skulls, shaped jaws (moderate, not square),
  simple hands. Detail is painted, not modelled.
- **Faces:** small and detailed, painted to the material rules: eye whites and pupils, brows, nose shade, mouth line,
  stubble or moustache where it fits. Deadpan; nobody emotes much.
- **Clothes:** mundane, dull city colours, painted with seams, zips, badges, aprons, plaid; every role has one or two
  colour keys (stringer olive, cop navy and gold, clerk plaid and apron, rival red, pedestrian grey coat).
- **Skin:** varied adult skin tones, each a 5-step ramp (light, medium, dark in the picked sheet).
- **Victims** are ordinary pedestrians; never gore close-ups.
- Shown roles: the stringer, cop, bodega clerk, rival stringer, pedestrian. Names are original when given.
Open: co-op player variants, paramedics and detectives, animation feel.

## 9. Props
Picked 2026-12-13: "C - Story-Worn" (mockups/approved/art-props-3.png).
- **Real size.** No oversizing; a juice box is tiny on the asphalt. Smooth low-poly shapes, detail painted.
- **Heavy wear with a little history** on every prop, painted to the material rules: grime blotches, scuffs, stains,
  and one small story detail each (a price sticker and a missing eye on the teddy, a crushed corner on the juice box,
  tape on the light stand, a worn label on the gas can). Every prop looks like it already had a bad night.
- **Props only imply a story**, never show a child (hard limit).
- **Readability** comes from light and the grab dot (section 11), not outlines: key colours stay strong (red flare,
  red gas can, warm camera and stand lights) and lit props pop.
- Emissive props (lit flare, camera light, light stand) carry their own glow.
- Owned set (Prototype 2): teddy, small shoe, car seat, juice box, road flare, gas can, lighter, spilled handbag,
  camera light, light stand, gaffer tape, spare tape.
Open: ghost-preview look while placing (mockups/approved/p2-hotbar-1.png shows a pale see-through copy).

## 10. VFX
Picked 2026-12-13: "C - Painted Glow" (mockups/approved/art-vfx-3.png).
- **Built as** camera-facing billboards with painted, scrolling noise textures (12 texels per metre) plus soft additive
  glows; the game's 24-level dither turns the softness into pixels. Few hand-animated frames: the noise scrolls.
- **Fire:** hot white-yellow core, orange body, dark red edges, a warm glow that bleeds into the fog; smoke rises off it.
- **Smoke and steam:** airy, soft-edged columns (smoke dark grey, steam pale) that drift and widen as they rise.
- **Flare:** a strong red glow with short spark streaks; **glass:** bright glints and streaks flying out.
- **Cop lights:** red and blue glows washing through the fog, alternating.
- **Light budget:** glows are fake (emissive + additive), never extra real lights; at most 8 real lights per scene
  (section 4). Particles are pooled (Game/CLAUDE.md).

## 11. UI
Settled: pixel font, paper white and sodium orange, hard black shadow, side-rails viewfinder, tape tiles, bottom
bag strip, grab dot on the surface (mockups/approved/).

## 12. Technical standards
Settled: pixel scale 2 (about 960x540 internal) with a reduced, dithered palette (p2-look-b); performance budget in
PRODUCTION.md. Open: poly budgets, texture sizes, naming, LOD.
