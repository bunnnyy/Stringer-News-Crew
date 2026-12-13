# The pixel look (p1-pixel-render)
Goal: the game renders as chunky, point-filtered pixels in heavy fog and a muted night palette, with the
pixel size as a setting.
Size: small.

## Player sees / does
- The 3D world drawn at a low internal resolution and scaled up with hard pixel edges. UI stays crisp on top.
- F5 cycles the pixel scale 2 > 3 > 4 > 5 > 6 > 2 (prototype stand-in for a settings menu).
- Heavy fog swallows the far end of the street; colours are muted except sodium orange and cop red/blue.

## Rules
- Internal resolution = output size / pixel scale, rounded up to whole pixels (1920x1080 at 4 = 480x270),
  made with URP's render scale and its Point upscale filter; the height may be 1 px under at odd window
  sizes. Default pixel scale 4 (design/concept.md "Art style": pixel scale is a setting).
- F5 is read straight from the keyboard (no input-actions entry) until a settings menu exists.
- One render path: the PC URP asset on every quality level; the Mobile assets and quality level are removed.
- Upscale with point filtering only; no anti-aliasing, no bilinear blur, no MSAA at the low resolution.
- Fog: exponential-squared, colour #4F5663, density 0.035 (tuning). Far clip 120 m.
- Colour grading via a URP Volume: saturation -30, slight cool shadows / warm highlights, low exposure.
- Optional colour quantising in the upscale pass: 32 levels per channel, on by default (tuning).
- Fake light cone shader: unlit, additive, fades with distance from the cone tip and with fog; used for
  streetlights, flares, clamp lights and cop lights (Game/CLAUDE.md "Few real lights").
- Emissive material set: sodium head, lit window, cop red, cop blue, flare red.
- Shadows off by default; at most 4 real lights per scene (others are emissive + fake cones).
- `PixelCamera` prefab (camera, night-grade Volume, controller, far clip 120 m) is the game camera that
  later items use.
- Pixel scale, fog and quantise values live in a `RenderTuning` ScriptableObject.

## Not in scope
- A real settings menu (Prototype 1 uses F5). Dithering, CRT curvature, the VHS viewfinder filter
  (that is p1-viewfinder).

## Done when
- [ ] Rule test: internal resolution maths (1920x1080 at 2/4/6; 1366x768 at 4 rounds up to 342x192).
- [ ] Screenshot: a test view with grey boxes, fog and one fake cone, at pixel scale 4 and 2, side by side.

## Links
- Design doc: design/concept.md "Look & feel" (Art style), "Platform & constraints".

## Open questions
- None.
