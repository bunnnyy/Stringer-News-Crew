# Production

## Milestones (each ends with a gate the director judges by playing)
1. **Prototype 1 - Staging** (single-player, throwaway greybox, batch 1).
   Question: is arriving at a crash, staging it with physics and filming it for a grade fun on its
   own for 3-5 minutes, with a cop on the way?
   Gate: the director plays 3+ takes and answers yes / no / what's missing. Findings go to
   design/concept.md "Prototype findings".
2. **Prototype 2 - Drive, scanner, 6 AM loop** (single-player, greybox; pulled forward as `loop-skeleton`, rough).
   Question: does listening, deciding and racing to scenes across one night carry a session?
   Gate: one full night (8 PM-6 AM, ~20-25 min) is played start to finish and the director wants
   another.
3. **Networked vertical slice** (batch 3+). Netcode for GameObjects, host-authoritative, Steam relay.
   One district, the Must list in design/concept.md "Scope", 1-4 players and solo, first real art pass.
   Gate: a 2-player session and a solo session both finish a night with no blocking bug.
   At this gate: start Stringer · Bugs, add area builders for headless C# work, schedule Tidy.

Prototype code is throwaway: nothing from Game/Assets/Prototype*/ is carried into the slice
without a spec saying so.

## Frame budget
- Target: 60 fps (16.6 ms/frame) at 1080p output on a mid-range PC (GTX 1660 / RX 5600 class,
  6-core CPU, 16 GB RAM), with the pixel internal resolution at its default.
- Main thread game code: 6 ms or less in a busy scene; physics 3 ms or less with the active ragdoll cap.
- Checked by the F3 overlay, the perf log in builds and one speed test in the full suite (p1-perf-probe).

## Shipping rhythm
- At most one ship a day, only when something new is playable. The director may move or skip it.
- Steps (tools/ship.mjs): set aside unfinished work, update docs/PROGRESS.md, stamp the version with
  today's date, run the full EditMode + PlayMode suite (records a pass for this exact code),
  one commit, fast-forward push to main, desktop build.
- Desktop build: Builds/StringerNewsCrew-<YYYY-MM-DD>/ (gitignored) with WHAT-CHANGED.md (what
  changed and what to try, plain words), a desktop shortcut "Stringer News Crew (latest)" pointing
  at it. Keep the last three builds.
- Preview builds of unshipped work on request: label them preview, no commit.

## Severity order (bugs)
1. Crash, lost save, or a hard limit broken (child in the game, borrowed film content). Jumps the queue.
2. Blocks progress (can't finish a take / night).
3. Wrong (rules do the wrong thing).
4. Looks wrong.

## Proof sizes
- **Lean by default.** The director: "dont overtest/overcheck stuff please, Goal is to get the game going".
  Prove only what a spec's Done-when lists; never add extra tests or pictures; prototypes are throwaway.
- **Small** (a look, text, one rule that touches no save, network or co-op state): one test or one picture.
- **Big** (grading or Heat rules, saves, networked state, anything co-op): a test per rule it changes
  and a short look at the behaviour in play.
- Never left out: a failing-first test for every bug; old saves load when the save format changes
  (from Prototype 2 on); networked state changes are tested host + client (from the slice on).
- Picture proof = a Game-view screenshot placed beside its mockup with every difference fixed or listed.

## Done means
- Built as specced, proved as sized, merged, then shipped in a daily commit with `passes: true`.
- Batch end: full suite, the Done-when lines left for later, a hand check of every screen, the reviewer.
- Process health line at batch end: items shipped, bugs found later in shipped items, hours spec->ship.
