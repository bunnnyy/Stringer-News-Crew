---
name: bug
description: Handle a bug report from the user for Stringer: News Crew. Use when the user says something is broken, wrong, crashes, "bug", "it doesn't work", sends a screenshot or log of a problem. Run by Stringer · Manager until Stringer · Bugs exists.
---

# Bug

Goal: turn a report into evidence, a cause and a draft spec with a failing-first test.
Writes: bugs/, specs/drafts/bug-<id>.md (the Manager then finalises it with the decision skill).

## Steps
1. Save the evidence as bugs/YYYY-MM-DD-<what>.<ext>: the picture, the log (Player.log in
   %USERPROFILE%\AppData\LocalLow\<company>\<product>\), a description of what was done.
2. Bug or design? Check design/concept.md and memory. If the game does what was agreed, say which rule
   and offer Stringer · Mockups if the user wants it changed.
3. Find the cause, reading only: file and line, why, how sure.
4. Draft specs/drafts/bug-<id>.md from specs/_TEMPLATE.md: the user's exact words, the cause, the fix
   as behaviour (not code), Not in scope, a failing-first test, suggested areas, severity (PRODUCTION.md).
5. Severity 1 jumps the queue. Tell the user in two to four lines what you found.
6. Could not reproduce: ask for a log and a description made right after it happens.

## Lessons
- (none yet)
