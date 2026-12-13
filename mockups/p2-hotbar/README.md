# p2-hotbar: the bag hotbar, in first person at the crash

The director's words (design/concept.md "Prototype findings"): "Grabbing props also feels weird, i think an inventory
or a inventory wheel/prop wheel works best." "I dont want it like phasmophobia where u can only pickup certain items,
id rather we just have all the stuff we bought on us, and we can select. Maybe hotbar, or selection wheel. ... Would be
nice if its grounded and not too immersion breaking." "holding a flashlight is awkward while trying to film".
"when ur cursor is over something u can drag, u have the center dot, or its overlayed over the part u can move around,
otherwise u dont."
Decided already (design/concept.md "Mechanics & controls"): first person always; shoulder bag of about 8 slots shown as
a hotbar 1-8 / scroll that fades when idle; select a prop and place it with a ghost preview, Q/E turn; physics grab
(F) for the victim and scene objects with the grabbable part highlighted under the aim dot; head torch (starter, weak, L).

Every picture: big frame = switching to the teddy (hotbar showing, teddy in hand, see-through copy where it lands,
head torch pool lighting the spot you look at). Small frame = a few seconds later, idle, hands free, aim dot on the
victim's arm with the arm outlined.

| Picture | What it shows | What the player does | Why |
| --- | --- | --- | --- |
| 1-strip.png (A, suggested) | 8 small slots along the bottom centre, chosen slot lifts, name above, fades to almost nothing | 1-8 / scroll; LMB place, Q/E turn; F grab | Smallest, always in the same place, quick to read mid-scene; fades so the view stays clean |
| 2-bag.png (B) | The actual shoulder bag swings into the bottom-left of the view, items in pockets, a paper tag on the chosen one | Same keys; the bag drops back to your hip when idle | Most grounded: no floating UI at all, but covers more of the view while switching |
| 3-list.png (C) | A written list down the left edge, item names and counts | Same keys; when idle only "hands free" / the held item's name stays | Easiest to read for new players, least like a real object, covers the left of the scene |

Shared in all three: the aim dot only appears over something you can grab, sitting on the outlined part ("F GRAB ARM");
the placement hint (LMB place, Q/E turn) shows only while a prop is in hand; the head torch is just light in the world,
no icon.

Sources (how others solve it): Minecraft / Rust hotbars (number keys + scroll, bottom centre); Half-Life weapon select
(shows on switch, hides after); Lethal Company and R.E.P.O. slots (few slots, physical items); Metro and Firewatch
(diegetic gear held up to the view); Rust / Valheim / The Sims placement (see-through ghost, rotate before placing);
R.E.P.O. and Hitman (outline what you can interact with).
