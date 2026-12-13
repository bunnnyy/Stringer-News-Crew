# Stutter when dragging a body or near the cop (bug-p1-hitches)
Goal: the prototype plays smoothly: no visible stutter when dragging the victim or standing near the cop car.
Size: big (performance across several systems). Severity: wrong (PRODUCTION.md).

## Player sees / does
- The director: "lots of lag when i go near cop/cop car"; "i also lag like crazy moving a body".
- After the fix: dragging the victim past the cop car feels smooth at the capped frame rate.

## Evidence (bugs/2026-12-13-playtest1-*)
- Frames run uncapped (~1-2 ms, 500-1000 fps). 57 of 366 seconds hold a frame over 30 ms.
- While dragging the body: average 21 ms, spikes 160-400 ms. Near the cop: spikes 50-160 ms.
- The perf log's physics column always reads 0 and the ragdoll count stays 0 most of the time: the probe misreads,
  which is why the headless speed test missed this.

## Rules
- Frame cap: VSync on by default, plus a target-frame-rate setting (60 / 120 / unlimited) in a tuning asset.
- Measure first: a PlayMode repro in P1_Crash with the real player Grabber dragging the victim by an arm past the
  parked cop car (lights flashing, cop patrolling) for 10 s. Record "GC Allocated In Frame" and frame time.
- Fix the causes the repro shows (likely candidates: per-frame allocations in grab, ragdoll sleep, cop light flashing
  or vision; material instancing on flashing lights; physics joint/solver settings on the ragdoll).
- Fix the probe: physics time from a marker that is really recorded in players, ragdoll count from the sleep system.

## Not in scope
- Gameplay changes, first person, hotbar (batch 2 revision items).

## Done when
- [ ] Failing-first PlayMode test: the repro fails before the fix (allocations per frame or worst frame over budget),
  passes after: 0 B GC allocated per frame after warm-up, worst frame under 16.6 ms (headless CPU).
- [ ] A build's perf CSV from a short headless run shows non-zero physics time.

## Links
- PRODUCTION.md "Frame budget". specs/p1-perf-probe.md, specs/p1-grab-tape.md, specs/p1-cop-heat.md.

## Open questions
- None.
