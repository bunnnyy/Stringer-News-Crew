# art-vfx: how effects are built in Painted Blocks

The director's words (2026-12-13): "Effects" (next art-bible page). Fills design/art-bible.md section 10.
Six effects (fire, smoke, steam, flare, glass, cop lights) plus a 4-frame fire flipbook, in three ways of building them.
Must respect the light budget (8 real lights; glows are fake) and the shipped dither.

| Picture | Built as | Look | Risk |
| --- | --- | --- | --- |
| 1-pixel-sprites.png (A) | Hand-drawn pixel flipbooks | Crisp, hard rings, single-pixel sparks | Flat next to 3D; every effect hand-animated |
| 2-lowpoly-particles.png (B) | Tiny flat-shaded meshes as particles | Chunky, solid | Smoke looks solid; particle count (pool them) |
| 3-painted-glow.png (C, suggested) | Painted noise billboards + additive glows, dithered | Airy smoke, hot cores, light bleeding into fog | Glows must stay fake (light budget) |

Sources: pixel-art flipbook practice; low-poly particle effects in low-poly games; scrolling-noise billboard effects
common in stylised and PS1-style games.
