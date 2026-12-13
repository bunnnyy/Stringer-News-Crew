# Grading rules (p1-grading-rules)
Goal: every fifth of a second of footage gets a score, and every clip a letter grade with reasons.
Size: big. Pure C# (assembly Stringer.Rules, no engine references), EditMode tests only.

## Player sees / does
- Nothing directly; p1-viewfinder shows the live meter and p1-take-loop the breakdown.

## Rules (all numbers in a `GradingTuning` asset; the rules take a plain settings object)
Input per sample (5 per second): subjects in view, each with category, base value, screen area (fraction
of frame), off-centre (0 = centre, 1 = frame edge), visible / blocked / blocked-by-cop, light 0-1, family
flags, distance to its nearest family anchor and to the wreck; plus camera turn speed (deg/s), incident
phase (Golden or CopsOnScene) and camera tier quality (camcorder 0.8).
- **Size**: area < 0.005 gives 0; 0.005-0.15 rises 0 to 1; 0.15-0.45 is 1; 0.45-0.8 falls 1 to 0.6; above 0.8 stays 0.6.
- **Centre**: off-centre up to 0.35 gives 1, falling to 0.4 at the edge.
- **Occlusion**: visible 1, blocked 0.25. Blocked by a cop also flags the sample Obstructed.
- **Steadiness** (whole sample): turn speed up to 15 deg/s gives 1, falling to 0.3 at 120 deg/s.
  Over 60 deg/s flags Shaky.
- **Light**: factor = 0.25 + 0.75 x light. Light under 0.2 flags Dark.
- **Quality** = camera tier x light factor. **Freshness**: Golden 1.0, CopsOnScene 0.75.
- **Subject score** = base value x size x centre x occlusion x quality.
- **Continuity**: a family prop counts only if a family anchor (car seat) is within 6 m of it and the anchor
  is within 8 m of the wreck. Otherwise it scores 0 and the sample gets Fact-check (x0.85, once per sample).
- **Combo "Family Tragedy"**: car seat plus at least 2 other believable family props visible, plus the victim
  or the wreck visible, in one sample: that sample x1.5.
- **Sample score** = sum of subject scores x steadiness x freshness x combo x continuity.
- **Clip score**: mean of the best 10 s window (50 samples). A clip under 10 s: mean of all its samples
  x (length / 10 s).
- **Letter**: S >= 24, A >= 17, B >= 11, C >= 6, D >= 3, else F.
- **Category tags**: a category is tagged when it gives at least 20 % of the clip's subject score.
  **Penalty tags** (Shaky, Dark, Obstructed, Fact-check): when at least 25 % of samples carry the flag.
- **Live meter**: mean sample score over the last 2 s, shown as a letter with the same thresholds.
- **Breakdown** for a clip: averages over its best window of size, centre, steadiness, light, freshness;
  combo count; category and penalty tags; letter; score.
- A confiscated take grades every clip F with the tag "Tape confiscated" (p1-cop-heat).

## Not in scope
- Money, stations, exclusivity, district wealth, audio quality, rivals, camera tiers above camcorder.

## Done when
- [ ] Rule tests: one per bold rule above (size bands, centre, occlusion and Obstructed, steadiness and Shaky,
  light and Dark, freshness, continuity and Fact-check, combo, best window, short clip, letter edges, tags).

## Links
- Design doc: design/concept.md "Video grading", "Staging" (Continuity & combos), "Cops & Heat".

## Open questions
- None. The numbers are a first guess, tuned by play at the Prototype 1 gate.
