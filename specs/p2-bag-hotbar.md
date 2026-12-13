# The bag and its hotbar (p2-bag-hotbar)
Goal: everything you carry is in a shoulder bag shown as a hotbar; pick a thing, then place, use, drop or tape with it.
Size: big (replaces how props are handled).

## Player sees / does (the director's pick "A - Bottom strip", mockups/approved/p2-hotbar-1.png)
- The director: "id rather we just have all the stuff we bought on us, and we can select. Maybe hotbar ... Would
  be nice if its grounded and not too immersion breaking."
- Bottom centre: 8 slots (88 px at 1080p, 8 px gaps), key number top-left, stack count bottom-right ("x3").
- 1-8 or scroll: the strip shows at full strength, the slot lifts 12 px with a sodium border, its name and "BAG n/8"
  show above. After 2 s idle the strip fades to 15 % and the name hides.
- The selected thing is held in your right hand (bottom right of the view).
- Prop in hand: a see-through copy sits where you aim, with a turn arc; hint "LMB PLACE  Q E OR ALT+SCROLL TURN".
  LMB places the real prop there and it leaves the bag. Q/E or Alt+scroll turn it; plain scroll switches slots.
- H drops what is in your hand where you stand (physics). G stays gaffer tape on what you hold with F.
- Same number again: hands free. F with something in hand puts it away first, then grabs.
- The hotbar is fully hidden while the camcorder is up.

## Rules
- Bag: 8 slots; stacks up to a per-item cap, overflow goes to another slot (caps in the item catalogue).
- Item kinds: Prop (placed; has a ShotSubject), Tool (used with LMB: gas can, lighter, light stand placing, see
  p2-free-items / p2-lights), Consumable (flares: placed lit, x stack).
- Placed props become world objects again (grabbable, tapeable, scored). E on a placed prop with hands free
  puts it back in the bag.
- Props no longer start laid out on the sidewalk; they start in the trunk (p2-trunk-loadout) and the bag starts with
  teddy, small shoe, car seat, gaffer tape, gas can, lighter, 3 road flares, 1 light stand (tuning).
- Fade delay, faded strength, turn step per key press and per Alt+scroll notch in an InventoryTuning asset.
- New bindings in the shared input actions: slots 1-8, Drop (H), Use (LMB), Rotate (Q/E, Alt+scroll), Pick up (E).
  Check Alt+scroll in a windowed build (Alt must not stall input).
- Pooled ghost previews; no allocation when switching slots.

## Not in scope
- The trunk screen (p2-trunk-loadout), a selection wheel, buying things, controller bindings.

## Done when
- [ ] Screenshot: slot 1 selected with the teddy's placement copy, beside mockups/approved/p2-hotbar-1.png.
- [ ] PlayMode test: select the teddy, place it, it leaves the bag and stands at the copy's spot; H drops a flare.

## Links
- Design doc: design/concept.md "Mechanics & controls" (Gear, Drop). Mockups: mockups/p2-hotbar (picture 1).

## Open questions
- None.
