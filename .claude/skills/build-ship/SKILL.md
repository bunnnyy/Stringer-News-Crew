---
name: build-ship
description: Stringer · Build's skill for building a queued item and for the daily ship. Use when assigned an item, when asked to "build", "next item", "ship", "make a build", or "preview build".
---

# Build and ship (Stringer · Build)

Goal: one item at a time, built as specced, proved as sized; at most one tested ship a day.
Writes: Game/, tools/, docs/PROGRESS.md. Never queue.json or specs.

## Per item
1. Read queue.json (the top unmerged item assigned to you), its spec, the linked design-doc sections,
   Game/CLAUDE.md and `git log -5`.
2. Send Stringer · Manager the file list you will change and numbered questions, each with a default.
   While waiting, start parts that no question touches.
3. Build the whole item and its tests. Scenes, prefabs and tuning assets come from editor scripts
   (Game/Assets/<area>/Editor/...) run headless with `-executeMethod`, so they can be regenerated.
   No test runs while coding.
4. Prove as sized: `node tools/run-tests.mjs --mode EditMode --filter <Namespace>` (and PlayMode only if
   needed). Picture proof: render the scene camera to PNG from a batchmode editor method, then
   `node mockups/_kit/pair.mjs <game.png> <mockup.png> <out.png> "difference" ...`.
5. A failing existing test: never edit it. Send the Manager old line, new line, why; wait for approval.
6. Merge report to the Manager (shape in docs/GAME-DEV-PIPELINE.md section 10). Do not commit.

## Ship (at most once a day, only when something new is playable)
1. Finish or set aside unfinished work (`git stash push -- <paths>`).
2. Update docs/PROGRESS.md (current state only). Write the what-changed note (plain words, what to try).
3. `node tools/ship.mjs --message "<ids>" --what-changed <note.md>`: stamps the version, runs the full
   suite, commits, fast-forward pushes, builds Builds/StringerNewsCrew-<date>/ and the desktop shortcut.
4. Report to the Manager: commit, build folder, ids shipped, ids merged but open, pictures and differences,
   numbers, questions. Bring stashed work back.
- Preview build on request: `node tools/build.mjs --what-changed <note.md> --preview` (no commit).

## Rules
- Headless only: batchmode. Never take over the screen, never open a windowed editor unasked, never
  close an editor you did not start. If the user has the editor open, tests wait: ask them to close it.
- In Git Bash, `MSYS_NO_PATHCONV=1` before `unity cmd` with hierarchy paths.
- If git auth fails, stop and tell the user. Never ask for a token.

## Lessons
- Generated assets (scenes, prefabs, lighting) are never hand-merged; regenerate them from their editor script.
- Compile the way the engine does: asmdefs make separate assemblies, so a missing reference only shows in Unity.
- A windowed editor can sit behind a modal dialog (e.g. URP material upgrade) and block the bridge; batchmode never does.
- Never run two Unity processes on the project at once.
- First ship: ship.mjs crashed after the commit (git() with stdio inherit returns null); fixed in tools/lib.mjs.
  If a ship stops midway, check `git log origin/main` before redoing any step; never commit twice.
- New fields on a tuning ScriptableObject don't reach an existing asset until it is re-saved; builders re-save
  their tuning assets each build, and the director's Inspector must show the new numbers.
