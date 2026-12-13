# Stringer: News Crew - art bible (living draft)

Draft by Stringer · Mockups. Each section fills in as the director picks mockups; open sections say what decides them.
The Manager decides where the finished bible lives (design/concept.md "Look & feel" points to it).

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
Rejected directions (do not mix in): voxels, faceted ink outlines, cardboard flats; and render-only looks (one-bit,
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
- Final image: reduced levels with a fine 4x4 ordered dither, slightly desaturated (fits p2-look-b).
Open: the full master palette (exact count) once characters and props are drawn.

## 4. Light
- Purple-grey night fills every shadow; pools of warm lamp, mint bodega, red flare and white headlight light.
- Light falls off in a few visible bands (painted look), not smooth gradients.
- Every lamp: a glow at the head, a pool on the ground, a wash on the nearest wall.
Settled before the pick: few real lights, emissive + fake cones (Game/CLAUDE.md); sodium streetlights, red/blue cop lights
in fog; light only from things you can see.

## 5. Shape language
- Chunky boxes, thick walls, a little larger than life; big readable silhouettes (fire escapes, water towers, wires).
- Few polygons: detail is never modelled (no modelled bricks, bolts, window frames beyond a simple box).
Open: proportions sheet (how chunky, how big props are against people).

## 6. Materials and textures
- Hand-painted pixel textures, about 10 texels per metre, point-filtered, picked from the palette.
- Painting rules: every brick has a lit top edge and a darker left edge; odd bricks off-colour; soot rises from the
  ground about 1.3 m; rust and dirt drip under windows and sills; grime collects in corners; asphalt is patched,
  cracked, stained; sidewalks have slab joints, cracks and gum.
Open: a material sheet (brick, concrete, asphalt, car paint, metal, glass, cloth, skin, cardboard, wood) with one
swatch each.

## 7. Environments
Open: the block kit (tenements, bodegas, stoops, fire escapes, water towers, wires, trash, steam), districts and how
wealth shows.

## 8. Characters
Settled: adults only, no children anywhere. Open: proportions, faces, clothing, the stringer, cops, victims (shapes,
never gore close-ups).

## 9. Props
Open: staging props (teddy, small shoe, car seat, juice box, flares, gas can, lighter, handbag), readability at a
distance, ghost preview look.

## 10. VFX
Open: fire, smoke, steam, flare, fuel trail, glass, VHS camera image.

## 11. UI
Settled: pixel font, paper white and sodium orange, hard black shadow, side-rails viewfinder, tape tiles, bottom
bag strip, grab dot on the surface (mockups/approved/).

## 12. Technical standards
Settled: pixel scale 2 (about 960x540 internal) with a reduced, dithered palette (p2-look-b); performance budget in
PRODUCTION.md. Open: poly budgets, texture sizes, naming, LOD.
