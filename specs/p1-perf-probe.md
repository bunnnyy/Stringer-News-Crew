# Frame-time overlay, log and one speed test (p1-perf-probe)
Goal: we know whether the prototype holds the frame budget on the director's PC, without extra work for them.
Size: small.

## Player sees / does
- F3 toggles a small corner overlay: frame time (ms), fps, CPU main-thread ms, active ragdolls, real lights.
- Nothing else; the log is written quietly.

## Rules
- In the desktop build, each take writes `perf-<date>-<time>.csv` next to Player.log
  (%USERPROFILE%\AppData\LocalLow\<company>\<product>\): one row per second with average and worst frame ms,
  main-thread ms, physics ms, active ragdolls. At most 600 rows per file, last 10 files kept.
- Budget (PRODUCTION.md "Frame budget"): 16.6 ms frame, 6 ms game code, 3 ms physics.
- One headless PlayMode speed test (Unity Performance Testing package): the crash scene with 3 ragdolls
  being dragged and a grading sample every 0.2 s for 10 s; fails if median main-thread time over 6 ms or
  physics over 3 ms. It runs in the full suite only (category "Perf"), not on every item.
- Overlay and logger allocate nothing per frame (FrameTimingManager / ProfilerRecorder).

## Not in scope
- GPU timing tests headless, a profiler UI, per-item speed tests, graphics settings menus.

## Done when
- [ ] The speed test passes in the full suite.
- [ ] A preview build writes a perf CSV after a short headless run (-batchmode on the player is fine).

## Links
- Design doc: design/concept.md "Platform & constraints". PRODUCTION.md "Frame budget".

## Open questions
- None.
