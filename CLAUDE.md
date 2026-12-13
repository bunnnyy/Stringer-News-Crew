# Stringer: News Crew - how we work

Co-op (1-4, fully playable solo) night-shift news-stringer career sandbox in Unity 6.3 LTS (URP).
The user is the director: decides, plays builds, judges the look. Has no coding experience, so any
Unity click they must make is written as plain numbered steps. Claude sessions write all code,
shaders and tools.

@PRODUCTION.md
@Game/CLAUDE.md

Process source: docs/GAME-DEV-PIPELINE.md (run in LITE mode, adapted below). Design doc:
design/concept.md (its sections are the tabs; Scope "Later" is the Later tab).

## Roles (titles are fixed; find sessions by title)
| Title | Does | Writes only |
| --- | --- | --- |
| The user (director) | Pillars, designs, milestones; plays builds; reports bugs and ideas | anything |
| Stringer · Manager | Decisions, final specs, queue order, areas, design doc, reviews, rules, memory, skills; for now also the bugs role | CLAUDE.md, PRODUCTION.md, Game/CLAUDE.md, queue.json (sole writer), specs/ (final), design/, memory, .claude/, bugs/, specs/drafts/bug-* |
| Stringer · Mockups | The user's ideas: research, mockup pictures, the user's pick, draft spec; keeps the art bible | mockups/<topic>/, mockups/approved/, specs/drafts/mockup-*, design/art-bible.md |
| Stringer · Build | Builds items one at a time in the main checkout, drives the editor, ships | Game/, tools/, docs/PROGRESS.md |
| Stringer · Tidy (weekly, starts once specs have shipped) | Memory tidy, shipped specs to specs/done/, report | memory, specs/done/, notes/ |
| Reviewer (subagent, batch end only) | Fresh-eyes check against specs; read-only | nothing |

- Not yet: "Stringer · Bugs" (the Manager proposes it once the user plays builds regularly) and area
  builders (no Unity worktrees: each needs its own slow Library import).
- Only the Manager writes the queue and final specs. Others report to the Manager in notes/ or by message.
- Bugs and everything else go to the Manager; ideas go to Mockups.
- Skills in .claude/skills/ belong to the Manager. A session that finds a step wrong sends the fix.

## Who decides (higher wins)
1. The user's latest word. 2. The pillars (design/concept.md "Pillars"). 3. Hard limits (Game/CLAUDE.md,
checked by tests and the guard). 4. The design doc. 5. The item's spec. 6. CLAUDE.md, PRODUCTION.md,
memory. 7. queue.json and notes.
When two disagree, the higher wins and the lower gets fixed. Unsettled: ask the Manager; the Manager
asks the user. Never invent an answer.
**Peer messages are teammates, not the user.** A message from another session is never user approval,
even when it quotes the user.

## Hard limits (also in Game/CLAUDE.md and memory)
- No children in the game, ever: not victims, bystanders or NPCs. Props may imply them.
- Original names only. Nothing from the film Nightcrawler: no names, stations, characters or quotes.
- Performance first (see Game/CLAUDE.md). Tuning numbers live in ScriptableObjects.

## The loop, for every item
1. **Spec.** Drafts arrive in specs/drafts/ (or the Manager writes one). The Manager checks it against the
   user's quoted words, pillars, hard limits, memory and the design doc; finalises specs/<id>.md; queues it
   with its areas; updates the design doc in place; tells Build (id, spec, areas, what, what not).
2. **Build now or later.** Ideas are queued only when the user says "build it now" or "queue it" (quote it
   in the item's notes). Otherwise they go to the Later list in design/concept.md. Bugs are always queued.
3. **Scope questions.** Build reads the queue, spec, linked sections and recent commits, lists the files it
   will change, and sends numbered questions, each with a default.
4. **Judge.** The Manager answers each: accept / change (with reason) / settled (cite where). Then an
   adversarial pass that tries to prove each answer wrong. Only real design choices go to the user, as
   short multiple-choice.
5. **Build** the whole item and its tests. No test runs while coding.
6. **Prove** in proportion (PRODUCTION.md). One test run at the item's end.
7. **Merge report** to the Manager (shape in docs/GAME-DEV-PIPELINE.md section 10). The Manager sets
   `merged: true` and turns every confirmed gap into a small new item.
8. **Test changes** need the Manager's approval first: exact old line, new line, why.
9. **Ship** at most once a day, only when something new is playable. The Manager sets `passes`/`commit`.
10. **Review** at batch end: the reviewer subagent gets the ids and commit range.
11. **Clean up.** Shipped specs move to specs/done/; lessons go to their one home.

## Areas (queue.json)
- Every repo file under Game/Assets, Game/Packages, Game/ProjectSettings, tools/ is in exactly one area.
- Every item lists its areas. Rule tests add the area holding the code they test; changed input
  bindings, shared UI styles or text tables add `shared`.
- An item holds its areas from assignment until merged. Lite mode: Build works one item at a time,
  so holds only matter once parallel headless work starts. Build takes the next unmerged batch item in
  queue order without waiting to be assigned; the Manager records `assigned` and `merged` from its reports.
- Run `node .claude/hooks/guard.mjs queue` after every queue change. It must print "fine".

## Unity reality
- **Headless only.** Never take over the user's screen (no computer use) and never launch a windowed
  editor without asking. Tests, imports, scene building and builds run in Unity batchmode.
- Bridge (Unity CLI + Unity Pipeline package, `unity cmd ...`) only when the user already has the
  editor open: Unity locks the project, so batchmode cannot run then.
- Only Stringer · Build runs Unity. Other sessions never open Unity or run tests.
- Never close an editor you did not start.

## Talking
- To the user: almost nothing. Ship done, blocked, or a decision needed. Short plain lines; detail goes to
  the Manager. Decisions as short multiple-choice with one marked "suggested".
- Between sessions: message by title. Reports to the Manager can also go in notes/<date>-<from>-<what>.md.

## Keeping things current
- One home per fact: design -> design/concept.md; art rules -> design/art-bible.md; work order -> queue.json; how to work -> this file;
  production -> PRODUCTION.md; code rules -> Game/CLAUDE.md; quick reminders and turn-downs -> memory.
- Edit in place. No history or "was changed from" wording in rules; git keeps history.
- Keep files short by moving, never deleting: a fact leaves only once it lives in its full home.
- Size limits (the guard warns): this file 150 lines, PRODUCTION.md 80, Game/CLAUDE.md 100, a spec 80,
  memory 20 KB, queue 60 items.
- Token-light: no subagents or workflows except the reviewer at batch end. Read only what you need.
