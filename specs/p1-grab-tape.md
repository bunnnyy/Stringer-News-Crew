# Grab and gaffer tape (p1-grab-tape)
Goal: the player physically drags things into place, feels their weight, and tapes them so they stay.
Size: big (staging events feed Heat).

## Player sees / does
- Aim the centre dot at a grabbable thing within 2.5 m and hold F: it is pulled to a point in front of you.
  Release F to drop it. Heavy things lag behind and slow you down.
- Scroll changes the hold distance; Q/E turn the held thing.
- Press G while holding: a strip of grey tape appears and the thing freezes where it is. Aim at a taped
  thing and press G to peel the tape off. Tape rolls left are shown by the centre dot ("TAPE 7").

## Rules
- Grabbable = a Rigidbody with a `Grabbable` component. Ragdoll limbs are grabbable one at a time; the
  rest of the body follows through its joints (R.E.P.O.-style).
- Hold point 1.5 m ahead of the camera (scroll 1.0-3.0 m). Held body driven by velocity toward the hold
  point, max force 900 N, so heavy things trail.
- Speed multiplier while holding = clamp(1 - mass / 120 kg, 0.35, 1.0) (mass = whole ragdoll for a limb).
- Over 150 kg: can be dragged on the ground only, never lifted.
- Tape: makes the body kinematic in place; a taped ragdoll limb holds its pose. 10 tape strips per take.
- Every grab start and every tape raises a `StagingAction` event (kind: HandleBody, HandleProp, Tape)
  with position and time; p1-cop-heat listens. Holding raises a "still handling" state each frame.
- Numbers in a `StagingTuning` ScriptableObject.

## Not in scope
- Context actions (hold E), the hand truck/dolly, two-player carrying, throwing.

## Done when
- [ ] Rule test: speed multiplier at 0.3 kg, 10 kg, 75 kg, 200 kg.
- [ ] PlayMode test: a taped 10 kg crate is still within 1 cm of its spot after 2 s of physics.
- [ ] PlayMode test: grab start raises one StagingAction(HandleProp); tape raises one StagingAction(Tape).

## Links
- Design doc: design/concept.md "Mechanics & controls" (Grab, Gaffer tape), "Staging".

## Open questions
- None.
