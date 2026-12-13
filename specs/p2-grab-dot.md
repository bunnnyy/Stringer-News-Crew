# Grab dot on the surface (p2-grab-dot)
Goal: replace the outline with the director's pick: a dot painted on the surface where you aim, and lifting from it.
Size: small.

## Player sees / does (the director's pick "A - Dot on the surface", mockups/approved/p2-grab-dot-1.png)
- The director: "a kinda dot that appears in 3d space rather over them. Like a texture oberlay?"; "it kinda becomes
  the point ur lift it from. That little dot."
- No outline and no screen dot. Aim at something grabbable (body part, scene object, placed prop): a small orange dot
  sits on its surface exactly at the aim point, following it as it moves; "[F] GRAB ARM" shows under it.
- F lifts from exactly that point: the pull acts at the grabbed surface point, so a limb swings from where you took it.

## Rules
- One pooled decal or a small quad aligned to the surface normal; no per-frame allocation.
- Remove the outline hull and its materials. Labels use spaces, never "_".

## Not in scope
- Changing reach, hold distance or tape.

## Done when
- [ ] Screenshot: hands free, aim on the victim's arm, beside mockups/approved/p2-grab-dot-1.png.

## Links
- specs/p2-first-person.md. Mockups: mockups/p2-grab-dot (picture 1).

## Open questions
- None.
