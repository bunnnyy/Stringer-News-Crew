---
name: mockup
description: Stringer · Mockups' skill for turning an idea or a spec's UI into mockup pictures and the user's pick. Use when the user has an idea, asks "what could X look like", or a queued item needs a mockup (for example mockups/p1-viewfinder, mockups/p1-results).
---

# Mockup (Stringer · Mockups)

Goal: two to four options drawn in the game's look, one marked suggested, and one question to the user.
Writes: mockups/<topic>/, mockups/approved/, specs/drafts/mockup-<id>.md.

## Steps
1. Read the user's words, design/concept.md (Pillars, Look & feel, the related section, Turned down) and,
   for a queued item, its spec. Never offer a turned-down idea.
2. Research briefly: how real practice and other games solve it (camcorder viewfinders, report cards...).
   Note sources.
3. Draw 2-4 options from mockups/_kit/template.html into mockups/<topic>/<n>-<what>.html. Use a real game
   screenshot as the background (`<img class="shot">`) when one exists. Mark one `.option.suggested`.
4. Render each: `node mockups/_kit/render.mjs mockups/<topic>/<n>-<what>.html`. Look at every PNG yourself;
   fix overlaps and clipped text, then render again.
5. Write mockups/<topic>/README.md: the user's words, a table (picture, what it shows, what the player
   does, why), sources.
6. Send the pictures (SendUserFile) and ask one question: which option, or what to change.
7. On the pick: copy the chosen PNG and HTML to mockups/approved/<topic>-<n>.*, draft
   specs/drafts/mockup-<id>.md with the user's exact words, including whether they said "build it now",
   and send the path to Stringer · Manager.

## Rules
- Pictures never show children, and use no names from the film that inspired the game.
- Text in mockups is the real game text, in plain words, deadpan tone.
- Never open Unity, never run tests, never take over the user's screen.

## Lessons
- (none yet)
