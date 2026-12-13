# First person (p2-first-person)
Goal: the game is played in first person; raising the camcorder brings the viewfinder up to your eye.
Size: big (changes how everything is aimed and grabbed).

## Player sees / does
- The director: "I think we should do first person, 3rd doesnt seem to feel good." Decision: first person always.
- Walk and look from eye height; your hands and the item in hand show at the bottom of the view.
- Hold right mouse: the camcorder comes up to your eye (short raise, ~0.25 s) into the side-rails viewfinder.
- Aim dot: hidden with empty hands, unless you aim at something you can grab. Then a small dot sits on that part,
  the part gets an orange outline and its name with "F" under the dot ("F GRAB ARM"), as in
  mockups/approved/p2-hotbar-1.png (small frame). The director: "when ur cursor is over something u can drag,
  u have the center dot, or its overlayed over the part u can move around, otherwise u dont."
- Head bob: half its current strength, both walking and in the viewfinder, and an on/off setting (pause menu).
  The director: "The headbob when walking is cool, in camera. Although can get sickening. Chill it out a bit."

## Rules
- Eye height 1.6 m, field of view 75 degrees on foot (viewfinder keeps its own 30-60 zoom). Walk/run speeds,
  acceleration and the speed-factor hook stay as in p1-walk.
- Grab reach 2.5 m from the eye along the view centre; hold point 1.5 m ahead of the eye (scroll range stays).
- A first-person body: arms/hands visible, the rest of the body hidden from your own camera but present for
  shadows-free collisions and for co-op later (the full body is seen by others).
- The third-person orbit camera is removed. The p1 walk PlayMode test keeps working (it checks distance, not view).
- Head bob strength and the on/off default in PlayerTuning.

## Not in scope
- Driving, co-op body animation, leaning, crouching.

## Done when
- [ ] Screenshot: hands free, aim on the victim's arm (outline, dot, label), beside mockups/approved/p2-hotbar-1.png small frame.
- [ ] Existing tests pass (walk distance, grab + tape, kick-off release).

## Links
- Design doc: design/concept.md "Look & feel" (Camera), "Prototype findings". specs/p1-walk.md, specs/p1-viewfinder.md.

## Open questions
- None.
