# Mockup kit

The game's look for mockups: pixel fonts (Press Start 2P for titles, VT323 for body, both SIL OFL, licences
in fonts/), fog-muted night palette, sodium orange, cop red/blue, VHS viewfinder overlay.

- `template.html` - copy it to `mockups/<topic>/<n>-<what>.html` and fix the `kit.css` path (`../_kit/kit.css`).
- `kit.css` - classes: `.frame` (1920x1080), `.scene` (stand-in night street) or `<img class="shot">` (a real
  game screenshot), `.vhs` `.rec` `.timecode` `.tape` `.battery`, `.panel` `.title` `.meter` `.meter.heat`
  `.ticks` `.grade` `.tag.<tragedy|spectacle|crime|human|absurd|penalty>` `.popup` `.chyron` `.option`
  (`.suggested`), `.callout` (annotation only, never game UI).
- `node mockups/_kit/render.mjs <page.html> [out.png]` - headless Edge render to PNG. No window opens.
- `node mockups/_kit/pair.mjs <game.png> <mockup.png> <out.png> "difference" ...` - picture proof.

Rules: look at every rendered picture yourself and fix overlaps or clipped text before sending.
No children anywhere in a mockup; no names from the film that inspired the game.
