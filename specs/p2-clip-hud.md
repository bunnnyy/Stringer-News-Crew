# Clip tiles and a calmer grade (p2-clip-hud)
Goal: the player always knows which clip is recording, that it saved, how many they have, and the grade stops jumping.
Size: small.

## Player sees / does (the director's pick "B - Tape tiles", mockups/approved/p2-clip-grade-hud-2.png)
- The director: "showing what clip ur currently recording would be cool too ... it isnt super clear if what u recorded
  just got saved"; "the top big letter saying our overral rating and the bar showing our current view rating."
- Top centre of the viewfinder (replaces the take clock there): a row of small tiles, one per saved clip on this tape,
  clip number and letter. While recording, a wide red tile at the end: red dot, "CLIP 4", "0:07".
- Stop: REC becomes "STBY", the red tile becomes a green "4 B" tile, and "CLIP 4 SAVED 0:12" shows in green under the
  row for 2 s. The timecode resets in STBY. A clip under 1 s gets no tile; "TOO SHORT" shows for 1.5 s instead.
- Right rail: big letter = this clip's grade so far, label "THIS CLIP" ("LAST CLIP" in STBY). The bar = what you see
  now, smoothed, label "NOW". A white pointer beside the bar marks the clip's grade on the same scale (not in STBY).

## Rules
- Clip letter: the running clip score; it moves at most one letter per 3 s. Bar: the live score eased over 0.5 s.
  Both in GradingTuning.
- The row is per tape; with no room left, the oldest tiles collapse into "+n". Swapping in a spare tape starts a new row.
- The take clock shows only on foot (top centre with the camera down); in the viewfinder the tiles take its place.

## Not in scope
- Reviewing or deleting clips, editing, battery.

## Done when
- [ ] Screenshot while recording clip 4, beside mockups/approved/p2-clip-grade-hud-2.png.

## Links
- Design doc: design/concept.md "Prototype findings". specs/p1-viewfinder.md. Mockups: mockups/p2-clip-grade-hud (picture 2).

## Open questions
- None.
