# The garage edit bay (p3-news-garage)
Goal: the morning-news payoff happens at your own desk in the garage: cut it on the laptop, watch it air, take the call.
Size: small (presentation; price rules unchanged).

## Player sees / does (the director's pick, mockups/approved/morning-news-5.png)
- The director: "my idea is like the open world 3d garage with ur computer for editing and a tv and al lthat stuff";
  "computer should be a laptop, tv and the printer thing"; "His laptop has a timeline editor"; "tv wouldnt be that
  old, laptop is decent, and phone is ok"; picked "Yes, take only".
- After "[ENTER] SELL TO STATION", you sit at the desk in a small 3D garage at dawn (fixed seated first-person camera,
  mouse looks around a little): corkboard of clippings with red string, pegboard tools, scanner on a shelf, ON AIR
  sign, tapes, cold coffee.
- 1. The laptop (decent, mid-2000s) runs a cheap timeline editor: your tape's clips on a video track with their
  letters, the best clip pre-selected under the playhead (look only, no real editing yet), the chosen chyron on a text
  track. "WHICH STORY RUNS?": what really happened x1.0 / your story x1.4, keys 1/2 or click, then SEND.
- 2. Across the desk, an early-2000s box TV (black and silver plastic, flat glass) on a media console airs it,
  letterboxed on 4:3: METRO 9 MORNING frame, your best clip's stills, anchor line, chyron, VHS-style wipes; the ON AIR
  sign lights.
- 3. Your flip phone rings: the station desk with an offer ("We'll take it. $1,310."); "1 TAKE". After TAKE, the
  laptop shows PAID $X with the breakdown (grade, tags, exclusive, the lie, chyron) and one deadpan line
  ("Rent: covered. Conscience: pending."); "[R] GO AGAIN".

## Rules
- Reuses p3-morning-news logic, text table and plug-ins unchanged; the presentation moves into the room
  (MorningNews.BuildBroadcast renders to the TV and laptop screens via render textures).
- The room is a small additive scene, greybox + emissive screens, built by a builder; one real light at most (the bulb).
- PUSH (haggling for more) is shown greyed or left out; it comes later.
- Everything first shown here goes in its own warm-up (code rule). Original names only.

## Not in scope
- Real timeline editing, PUSH, walking around the garage, upgrades, the open-world garage (later).

## Done when
- [ ] Screenshot of the seated view mid-broadcast with the phone ringing, beside mockups/approved/morning-news-5.png.

## Links
- specs/p3-morning-news.md. design/art-bible.md section 7 (garage edit bay). Mockups: mockups/morning-news (picture 5).

## Open questions
- None.
