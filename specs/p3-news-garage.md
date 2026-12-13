# The garage edit bay (p3-news-garage)
Goal: the morning-news payoff happens in your own grim little garage studio, not on a flat screen.
Size: small (presentation; price rules unchanged).

## Player sees / does (the director's pick, mockups/approved/morning-news-4.png)
- The director: "In edit bay, but thats ugly" (repainted); "my idea is like the open world 3d garage with ur computer
  for editing and a tv and al lthat stuff".
- After "[ENTER] SELL TO STATION", you're in a small 3D garage at dawn, seated at the desk (fixed seated first-person
  camera, mouse looks around a little): bare bulb, corkboard of clippings with red string, pegboard tools, the scanner
  on a shelf, an ON AIR sign, tapes, cold coffee and takeout on the desk.
- 1. The small monitor asks "WHICH STORY RUNS AT SIX?": two boxes, honest x1.0 / yours x1.4, keys 1/2 or click.
- 2. The big CRT airs it: METRO 9 MORNING frame, your best clip's stills, anchor line, lower-third chyron, VHS
  wipes; the ON AIR sign lights.
- 3. The dot-matrix printer prints the pay slip line by line: PAID $X and the breakdown (grade, tags, exclusive,
  the lie, chyron) plus one deadpan line ("Rent: covered. Conscience: pending."); "[R] GO AGAIN".

## Rules
- Reuses p3-morning-news logic, text table and plug-ins unchanged; only the presentation moves into the room
  (MorningNews.BuildBroadcast renders to the CRT and monitor screens via render textures).
- The room is a separate small scene loaded additively for the payoff, greybox + emissive screens, built by a builder;
  the CRT, monitor and sign glow are emissive; one real light at most (the bulb).
- Everything first shown here goes in its own warm-up (code rule).

## Not in scope
- Walking around the garage, upgrades, editing segments, the open-world garage (later; design/concept.md "Core loop").

## Done when
- [ ] Screenshot of the seated view mid-broadcast beside mockups/approved/morning-news-4.png, differences fixed or listed.

## Links
- specs/p3-morning-news.md. design/art-bible.md section 7 (garage edit bay). Mockups: mockups/morning-news (picture 4).

## Open questions
- None.
