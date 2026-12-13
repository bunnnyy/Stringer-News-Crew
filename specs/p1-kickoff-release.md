# Kicked off lets go (p1-kickoff-release)
Goal: when the cop kicks the player off the scene, whatever they hold drops where it was and the camcorder lowers.
Size: small.

## Player sees / does
- Kicked off while dragging the victim or a prop: the thing drops at its spot inside the ring; the player
  reappears outside the ring with empty hands and the camcorder lowered.

## Rules
- A request in Shared (for example `StagingEvents.RequestRelease()` and a camcorder "lower" request) that the
  cop raises on Kicked off before moving the player. The grabber releases (taped things stay taped); the
  camcorder lowers and stops recording, which closes the clip.
- No cross-area references: Cops raises, Staging and Recording listen, all through Shared.

## Not in scope
- Dropping things on Warning, the cop confiscating props, any other Heat change.

## Done when
- [ ] PlayMode test: holding a crate, a Kicked-off request leaves the crate within 0.5 m of where it was held.

## Links
- specs/p1-cop-heat.md (Kicked off), specs/p1-grab-tape.md, specs/p1-viewfinder.md.

## Open questions
- None.
