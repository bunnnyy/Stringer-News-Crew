# The block is alive (p3-living-block)
Goal: the street around the crash feels lived in at night.
Size: small (dressing and pooled effects; performance-checked).

## Player sees / does (the director's pick "B - The Block Is Alive", mockups/approved/vibe-2-alive.png)
- A 24-hour laundromat glowing; TVs flickering blue in a few windows; a steam stack over a manhole; laundry lines
  across the street; a late bus crossing the far end every ~90 s; the bodega clerk standing in his doorway (adult,
  idle, looks toward the crash now and then); light rain and a wet street that mirrors the lamps.

## Rules
- Window and sign glows are emissive; TV flicker is a material property animation (no allocation).
- Rain and steam: pooled particles; rain at most 600 particles around the player only.
- Wet street: a smoothness/reflection boost on the asphalt material and puddle decals; no screen-space reflections.
- Bus: one pooled vehicle on a path with emissive windows; no real lights.
- Clerk: one character (art bible "bodega clerk"), idle loop and a head turn; not interactive yet.
- Everything is added to RenderWarmup (code rule). Frame budget must still hold (speed test + F3 overlay).

## Not in scope
- Onlookers who react (not picked), audio, interiors.

## Done when
- [ ] Screenshot of the block beside mockups/approved/vibe-2-alive.png, differences fixed or listed.
- [ ] The full suite's speed test still passes with rain and the block extras on.

## Links
- design/art-bible.md (districts, effects, vibe). PRODUCTION.md "Frame budget".

## Open questions
- None.
