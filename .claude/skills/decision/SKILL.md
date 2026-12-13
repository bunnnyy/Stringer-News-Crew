---
name: decision
description: Stringer · Manager's skill for every draft spec, mockup pick, scope question, merge report, test-change request or ship report. Use when a draft arrives in specs/drafts/, Build sends numbered questions or a report, the user asks to "queue it", "build it now", or asks what's next.
---

# Decision (Stringer · Manager)

Goal: keep the design doc, specs and queue consistent, and ask the user only real design choices.
Writes: CLAUDE.md, PRODUCTION.md, Game/CLAUDE.md, queue.json, specs/, design/concept.md, memory, .claude/.

## A draft spec arrives (specs/drafts/*)
1. Read the draft, the user's quoted words, design/concept.md (Pillars, the linked section, Turned down),
   the hard limits and memory.
2. Was it said "build it now" / "queue it"? If not, add one line to the Scope "Later" list and stop.
3. Finalise to specs/<id>.md from specs/_TEMPLATE.md: at most 80 lines, real units, every number marked
   as tuning, Not in scope filled in, no open questions, no history wording. Set the size (small / big).
4. Queue it in queue.json in severity order (PRODUCTION.md), then what the user is waiting on. Give it every
   area it touches (rules area for rule tests, `shared` for input, scenes or shared UI).
5. Update design/concept.md in place (a short line beside the related section). Delete the draft.
6. Run `node .claude/hooks/guard.mjs queue` until it prints `fine`.
7. Tell Stringer · Build: id, spec path, areas, 2-3 lines of what and why, what not to do. Tell the user one line.

## Build's scope questions
1. Answer each numbered question: `accept`, `change: <answer> (<reason>)` or `settled (<where>)`.
2. Adversarial pass: try to prove each answer wrong against the spec, design doc and memory. Fix any that fail.
3. Real design choices go to the user as short multiple-choice, one option marked "(suggested)".

## Merge report
1. Set `merged: true`. Every confirmed gap becomes a small new item with its own spec.
2. Record calls made with defaults and lines left for the batch end in the item's notes.

## Test-change request
- Approve only lines that follow a decided rule (a rename, a rule the user changed). Record it in the item's
  notes. Refuse lines that hide a problem: the bug becomes the item.

## Ship report
- Set `passes: true` and `commit` for the shipped ids. Relay one or two lines to the user: what shipped, where.
- After a batch's last item: run the reviewer subagent (.claude/agents/reviewer.md) with the ids and commit range.

## The user turns an idea down
- Add "- keyword: what and why" under design/concept.md "Turned down". Never offer it again.

## Lessons
- Before cancelling an item Build queued, ask where it came from (it may be a bug its tests found).
- Give an item every area it touches, including the rules area for rule tests and `shared` for input/scenes.
- The guard blocks shell commands that merely contain words like `--no-verify`; test it from a script file.
- A false block by the guard means fix the guard (it checks each git command on its own), never work around it.
