# Mockups: p1-viewfinder

What it is for: the first-person camcorder viewfinder while the camera is raised and recording
(specs/p1-viewfinder.md), with the Heat meter and siren warning (specs/p1-cop-heat.md).

Task words (from the Manager's brief, not the director): "REC dot, timecode, tape left (3:00 per take), battery,
VHS overlay, the live grade meter (letter F-S + bar + current category/penalty tags), the '+FAMILY TRAGEDY x1.5'
combo pop-up, and the Heat meter with the SIREN / 'Cop ETA 0:15' warning. Keep the shot readable: the centre of
the frame is where the player composes."

Each picture: the big frame is golden minutes (cop 15 s away, Heat empty, combo just hit). The small frame
below is the same layout a minute later (cop on scene and in the way, Heat at Warning, grade down to C).
The blue panel is annotation, not game UI. The street is a stand-in pixel scene (scene.js); no game
screenshot exists yet.

| Picture | What it shows | What the player does | Why |
| --- | --- | --- | --- |
| 1-corners.png (A) | All readouts in the four corners as plain text with a hard shadow; grade bottom-right, Heat bottom-left, siren top-centre | Composes in a clean middle; glances to corners | Most like a real 90s camcorder; least clutter |
| 2-rails.png (B, suggested) | Two tall bars at eye level: shot grade on the right climbs F to S, Heat on the left climbs to "Tape taken"; camera readouts in corners | Watches the shot bar climb while keeping an eye on the Heat bar | Shot against risk side by side (pillars 1 and 2); vertical bars read at a glance like a thermometer, the letter ladder shows how far to the next grade |
| 3-lcd-bars.png (C) | Black info bars top and bottom; everything outside the picture | Composes in a fully clean picture | Cleanest image, but the picture is shorter and the eye travels furthest |

Shared in all three: centre mark (the Centre score rewards it), letter ladder at the real score thresholds
(D 3, C 6, B 11, A 17, S 24 on a 0-30 bar), Heat marks at 25 / 50 / 80, take clock top-centre, tags in the
kit colours (penalties red).

## Sources (from general knowledge, no browsing)
- 1990s VHS-C / Hi8 camcorder viewfinders (Sony Handycam, JVC GR series): REC top-left, tape counter, battery
  icon, everything at the edges, centre left clear.
- Content Warning (Landfall, 2024): diegetic camcorder UI, small corner readouts.
- Dead Rising photo mode: score and genre tags (Brutality, Drama...) pop up per photo.
- Splinter Cell light meter, Hitman suspicion meter: one always-visible bar for risk.
- Pokemon Snap: size / pose / centring scoring, rewarding framing.
