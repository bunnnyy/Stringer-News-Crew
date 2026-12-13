# Progress (current state only; history is in git)

- Milestone: Prototype 1 - Staging (batch 1). First playable build: every batch-1 item is in; waiting for the
  director's gate (3+ takes: is staging and filming a crash fun for 3-5 minutes with a cop on the way?).
- Scene: Assets/Scenes/P1_Crash.unity, regenerated in one headless run by `Stringer.EditorTools.BuildAll.P1`
  (pixel look > street block > player > grab/tape > victim/props > viewfinder > cop/Heat > take loop > perf probe).
- Playable: walk/run third person; grab, drag and gaffer-tape props and the ragdoll victim; flares light the scene;
  camcorder viewfinder with live grade, clips and best still; one cop with Heat, warning, kick-off and confiscation;
  a take ends on Tab (hold), confiscation or 5:00, then the freeze-frame results screen; R restarts, Esc pauses.
- Performance: speed test (full suite, category Perf) median main thread ~0.3 ms, physics ~0.3 ms per step headless;
  F3 overlay; builds write perf CSVs to %USERPROFILE%\AppData\LocalLow\Stringer\Stringer News Crew\.
- Tests: EditMode rules (grading, Heat, staging, ragdoll sleep, pixel maths, shot maths), scene light budget, hard
  limits; PlayMode run distance, grab + tape, kick-off release, take loop results, the speed test.
- Not tried by hand yet: the feel of every system is first checked at the director's gate.
- Next: the director's gate findings go to design/concept.md "Prototype findings"; then batch 2 (Prototype 2).
