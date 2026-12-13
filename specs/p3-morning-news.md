# Your footage on the morning news (p3-morning-news)
Goal: the grade means something: after the take, your best clip airs as the morning news with a price paid.
Size: big (new end-of-take flow).

## Player sees / does
- The director asked how the game compares with the film's loop; agreed next step, "queue it all yeah".
- After the results screen, "SELL TO STATION" (or Enter) cuts to the morning news: a news set lower third, the
  station's original logo, an anchor line read as text, and your best clip playing in the frame (replayed from the
  recorded samples' best still sequence) with a chyron.
- Chyron: pick one of two before it airs: an honest one built from the true facts ("CAR HITS POLE ON 4TH") or a
  sensational one built from your tags ("FAMILY TRAGEDY ON 4TH: WHO'S NEXT?"). Sensational pays more. Once
  p3-true-story is in, honest = WHAT REALLY HAPPENED and sensational = YOUR STORY.
- End card: "PAID $X" with the breakdown (grade, tags, exclusivity, chyron), then R to go again.

## Rules
- Price = base by letter (F 0, D 50, C 150, B 300, A 600, S 1,000) x tags bonus (+15 % per category tag, + 25 % for
  STORY DETAILS) x exclusivity (1.0, or 0.6 if a rival filmed the same scene, p3-rival-crew) x lie (p3-true-story, 1.0 until
  it lands) x chyron (honest 1.0,
  sensational 1.4). All in a NewsTuning asset; money is shown only, not saved yet.
- The "replay" is a short slideshow of stills captured during the best clip (up to 8 pooled render textures, like
  the best still), with a VHS wipe between them; no video recording.
- Station name, anchor lines and chyron templates: original text table (never names from the film).

## Not in scope
- Several stations, editing segments, saved money, upgrades, the true-vs-aired mirror (waits for the dirty-staging pick).

## Done when
- [ ] Rule test: price for an A clip with Tragedy + STORY DETAILS, no rival, sensational chyron.
- [ ] Screenshot of the broadcast with your clip and chyron.

## Links
- design/concept.md "Editing", "Stations", "Delivery". specs/p1-take-loop.md, specs/p1-viewfinder.md (best still).

## Open questions
- None.
