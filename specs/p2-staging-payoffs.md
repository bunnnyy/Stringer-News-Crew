# Staging that pays off (p2-staging-payoffs)
Goal: what the player stages clearly changes the grade, and the game says so.
Size: big (grading rules).

## Player sees / does
- The director: "It seemed like nothing I did made a big difference." Decisions: feedback pop-ups, bigger payoffs,
  deadpan hints.
- When a staged thing first counts in a clip, a small pop-up beside the shot rail: "+TEDDY · FAMILY", "+FIRE · SPECTACLE",
  "+BURNING WRECK x1.4". Pooled, fades in ~1.5 s.
- Near an opportunity, the protagonist mutters a deadpan text line at the bottom of the view (once per take each):
  - gas can in hand within 8 m of the wreck: "Fire photographs well."
  - a family prop in hand, no car seat placed yet: "Context is everything."
  - handbag in hand within 5 m of the victim: "Every story needs a motive."
  - victim in the dark (light under 0.2) with a light in the bag: "Nobody buys a shadow."
- The results screen adds a "STAGING" line: the combos and staged things that counted in the best clip.

## Rules (GradingTuning; first guesses, tuned at the next gate)
- Values: teddy 6, small shoe 5, juice box 3, car seat 6, handbag 5, road flare 4, gas can 2, fire cluster 12;
  victim 10, wreck 6, smoke 2 unchanged.
- Combos (all visible in one sample):
  - Family Tragedy x1.5: car seat + at least 1 other family prop + the victim or the wreck.
  - Burning Wreck x1.4: fire within 3 m of the wreck + the wreck.
  - Robbery Gone Wrong x1.3: handbag within 2 m of the victim + the victim.
  - Combos multiply; the total is capped at x2.0.
- Continuity stays: a family prop with no car seat within 6 m scores 0 and flags Fact-check.
- A thing "counts" when its subject score in a sample is above 0.5; the pop-up fires once per thing per clip.

## Not in scope
- More hints or voice, stations paying for tags, money.

## Done when
- [ ] Rule test: a sample with car seat + teddy + victim, and fire by the wreck, scores the stacked x2.0 cap.
- [ ] Screenshot: "+BURNING WRECK x1.4" pop-up beside the shot rail.

## Links
- Design doc: design/concept.md "Staging" (Feedback, Payoffs, Deadpan hints). specs/p1-grading-rules.md.
- Mockup: mockups/approved/p2-hotbar-4-staging.png (muttered hint, "+TEDDY · FAMILY" pop-up).

## Open questions
- None.
