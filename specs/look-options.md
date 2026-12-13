# Pixel look options to pick from (look-options)
Goal: the director picks the game's pixel look from real screenshots of the crash scene.
Size: small. Throwaway comparison; nothing here changes the shipped look until the director picks.

## Player sees / does
- The director: "I dont lvoe the pixelated so much ... things far away are wayy to pixelated compare to stuff near
  us ... provide other options though." Answer to the look question: "Show me pictures first".
- Four pictures of the same two views (from the spawn toward the crash; through the viewfinder at the wreck):
  - A: current (pixel scale 4, colour quantise on).
  - B: milder low-res (pixel scale 2, quantise off).
  - C: crisp full resolution with point-filtered pixel-art textures (a quick 32x32 test texture set: asphalt,
    brick, car paint, sidewalk) so far objects stay sharp and the pixels live on surfaces.
  - D: clean full-resolution world (as C) with the low-res VHS pixel look only inside the camcorder viewfinder.

## Rules
- Rendered headless from P1_Crash with the batchmode shot tool; same camera poses for all four.
- Variant settings live in a throwaway editor script; the shipped scene and tuning stay as they are.
- Output: mockups/look-options/A-current.png ... D-viewfinder-only.png plus one side-by-side sheet with labels.

## Not in scope
- Real art, picking for the director, changing defaults before the pick.

## Done when
- [ ] The four pictures and the sheet exist; Stringer · Manager sends them to the director.

## Links
- Design doc: design/concept.md "Look & feel" (Art style), "Prototype findings".

## Open questions
- None.

## Option E (added)
- The director: "Render option E". E = B's world (pixel scale 2, about 540 px high) with ordered dithering instead
  of hard colour steps, fog tuned so distance is swallowed rather than pixelated; inside the camcorder viewfinder
  D's chunky VHS look (pixel scale 4) with the grain at about half of today's.
- Output: mockups/look-options/E-milder-dither-vhs-camera.png (same two views) and the sheet updated to five.
- [ ] E picture exists; Stringer · Manager sends it with A-D.
