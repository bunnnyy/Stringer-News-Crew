# Art look test: one painted street corner (art-look-test)
Goal: check the art bible's painted textures in the real game look before anyone paints a whole street.
Size: small. Throwaway test scene; nothing shipped changes.

## Player sees / does
- The director: "yes queue both" (game-scale and this look test).
- A test scene: one tenement front (two storeys, door, windows, fire escape stub), a sidewalk and asphalt, built to
  design/art-bible.md section 5 proportions, with hand-painted pixel textures to section 6 (12 texels per metre,
  5 hard shades per material, heavy grime), lit by one streetlamp at night.

## Rules
- Textures: brick, concrete sidewalk, asphalt, window, door, painted by script or hand at 12 texels/m, point filtered,
  palette and ramps from the art bible.
- Rendered in the shipped look (pixel scale 2, 24-level dither, fog 0.025) through a short camera move (walk past at
  eye height 1.7 m) to spot shimmer and moire; also one still and one viewfinder still.
- Output: mockups/art-look-test/ (stills + a short frame strip). Report: does 12 texels/m shimmer at pixel scale 2?

## Not in scope
- Building kits, characters, other districts, changing the shipped scene.

## Done when
- [ ] Stills and the frame strip exist; Stringer · Manager sends them to the director with the shimmer verdict.

## Links
- design/art-bible.md sections 5-6. mockups/approved/art-materials-2.png.

## Open questions
- None.
