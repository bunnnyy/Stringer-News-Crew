# One take, start to grade (p1-take-loop)
Goal: a take runs from arrival to a grade breakdown, and the player can go again at once.
Size: small. Ends batch 1: after it, Prototype 1 is playable and ships.

## Player sees / does
- Start: at the car, a short line: "Golden minutes. Find the angle." A take clock runs top-centre.
- The take ends when the player holds Tab for 1 s ("Wrap it up"), the tape is confiscated, or 5:00 passes
  ("Scene cleared").
- Results screen, the director's pick "B - Freeze frame" (mockups/approved/p1-results-2.png):
  - Background: the best clip's still (from p1-viewfinder), darkened at the left, right and bottom edges.
    Top-left "PAUSE", top-right "CLIP n" + its timecode at the still, top-centre how the take ended:
    "WRAPPED AT m:ss" / "SCENE CLEARED AT 5:00" / "TAPE CONFISCATED AT m:ss" (REC red).
  - Left: "BEST CLIP #n", the big letter (orange; red for F), the deadpan line in quotes under it.
  - Right panel "WHY THIS CLIP": SIZE, CENTRE, STEADINESS, LIGHT, FRESHNESS (+ "GOLDEN MINUTES" or
    "COPS ON SCENE") as percent + bar, then COMBOS, SCORE, category and penalty tags.
  - Bottom row: a tile per clip ("CLIP n m:ss", letter, score; best clip bordered orange), the 6 best in
    clip order when there are more; last tile PEAK HEAT (number, highest step or "NONE", Heat bar with marks).
  - Bottom-right: "[R] GO AGAIN   [ESC] PAUSE".
  - Tape confiscated or no clips: VHS blue screen instead of the still, "NO TAPE" top-left, every clip F.
- R restarts a fresh take. Esc pauses: Resume, Restart, Pixel scale, Quit.

## Rules
- States: Arrival -> Golden -> CopsOnScene -> Results. The take clock and cop timer run from scene load; the
  intro line stays until the player first moves.
- Restart reloads the scene (acceptable in the prototype; it is not steady-state play).
- Deadpan lines (original; one shown, picked by letter):
  - S: "That's not a crash. That's a content pillar."
  - A: "Strong deliverable. Let's circle back to the bleeding."
  - B: "Solid. Mediocrity is a choice, and today you chose it partially."
  - C: "We learn more from our failures. Unfortunately, so do the police."
  - D: "Every no brings you closer to a yes. This was a no."
  - F: "Setbacks are just setups. Also, they kept the tape."
- A take with no clips shows F and "No footage. No story."
- Take length, wrap-up hold time and the lines live in a `TakeTuning` asset.

## Not in scope
- Money, stations, editing, chyrons, saving takes between sessions, multiple scenes.

## Done when
- [ ] PlayMode test: ending a take with one recorded clip shows the results with that clip and its letter.
- [ ] Screenshot of a finished take's results beside mockups/approved/p1-results-2.png, differences fixed or listed.

## Links
- Design doc: design/concept.md "MVP / prototype goal" (end-of-take grade breakdown), "Narration".
- Mockups: mockups/approved/p1-results-2.png (options in mockups/p1-results/README.md).

## Open questions
- None.
