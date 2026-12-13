# The picked look: B with reduced colours (p2-look-b)
Goal: the game uses the director's picked look: milder pixels with a reduced, dithered palette.
Size: small. Tuning defaults only.

## Player sees / does
- The director: "Lets go B reduced colours for now, it wont be expensive to change in future right?"
  (mockups/look-options/B-milder.png, with reduced colours).
- The world and the camcorder view both render at pixel scale 2 (about 960x540 at 1080p), point-filtered.
- Colours reduced to 24 levels per channel with a fine 4x4 ordered dither (as in option E's world), so the colour
  steps read as retro without visible bands on the road.

## Rules
- RenderTuning defaults: pixel scale 2 (F5 still cycles 2-6), colour quantise on, 24 levels, dither on (new field).
- Update the builder defaults and the existing RenderTuning asset, so a rebuild keeps the values.
- Fog stays at 0.025. The camcorder keeps its VHS overlay and the grain at half (CamcorderTuning noise x0.5).
- All values stay in tuning so the look can change later without code.

## Not in scope
- Pixel-art textures (option C), a separate camcorder pixel scale (option D/E), real art.

## Done when
- [ ] Screenshot from the spawn toward the crash, beside mockups/look-options/B-milder.png.

## Links
- Design doc: design/concept.md "Look & feel" (Art style). specs/look-options.md, specs/p1-pixel-render.md.

## Open questions
- None.
