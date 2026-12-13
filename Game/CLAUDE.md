# Code rules (Game/)

Unity 6.3 LTS (6000.3.28f1), URP 17.3, Input System, Unity Test Framework. Windows PC first.

## Hard limits
- **No children in the game, ever.** No child models, voices, names or NPCs. Props (car seat, teddy,
  small shoe) may imply an off-screen story. A review that finds one is severity 1.
- **Original names only.** Nothing from the film Nightcrawler (names, stations, characters, quotes).
- **Performance first.** Frame budget in PRODUCTION.md.
  - Pool everything spawned more than once (NPCs, traffic, props, popups, VFX). No Instantiate/Destroy
    in steady-state play.
  - Few real lights: emissive materials plus fake light cones (mesh + additive shader). Real lights only
    where a spec allows them, and never more than the spec's cap.
  - Ragdolls simulate only while handled (or for a short settle time after release), then sleep /
    go kinematic. Cap active ragdolls (number in a tuning asset).
  - Incidents simulate only near players; far ones are data only.
  - Pixel render: low internal resolution, point-filtered upscale. The pixel scale is a player setting.
  - No per-frame allocations in Update paths (no LINQ, no string building, no boxing).
  - Anything first shown mid-play (hidden objects, new materials, lights, decals) is added to RenderWarmup,
    or its first appearance stalls on a shader compile.
- **Tuning numbers in ScriptableObjects** (Game/Assets/Tuning/ or a prototype's Tuning/ folder), with
  [Tooltip] in plain words and [Range] where sensible, so the director can change them in the Inspector.
  No gameplay magic numbers in code.

## Structure
- Rules (grading maths, Heat, scanner, economy) live in pure C# classes in their own assembly
  (asmdef, `noEngineReferences` where possible) so EditMode tests run fast and headless.
- MonoBehaviours are thin: read input, call rules, show results.
- Networking (from the vertical slice): Netcode for GameObjects, host-authoritative. Networked state
  lives in a few authoritative components; clients send requests, the host decides. Prototypes are
  single-player and throwaway (Game/Assets/Prototype1/...).
- Namespaces: `Stringer.<Area>`. One class per file; file name = class name.
- Input: Input System actions asset; no `UnityEngine.Input` calls. Bindings are in the `shared` area.

## Unity serialization and git
- Asset Serialization: Force Text. Version control: Visible Meta Files. Always commit the .meta with its asset.
- Binary assets through Git LFS (.gitattributes). Never commit Library/, Temp/, Logs/, UserSettings/, Builds/.
- Generated assets (lighting, baked data) are never hand-merged; regenerate them.

## Tests
- EditMode tests for rules: Game/Assets/<Area>/Tests/Editor or the rule assembly's Tests folder.
- PlayMode tests only where physics, scenes or timing must be real.
- `node tools/run-tests.mjs [--mode EditMode|PlayMode|all] [--filter Name] [--full]` runs batchmode.
  It refuses while an editor has the project open (Unity locks it); then ask the user to close it.
- One run at an item's end, as small as it needs; the full suite at the ship.
- Never edit, skip or delete an existing test to get a pass; ask the Manager (CLAUDE.md loop step 8).
- Tests never open windows, folders or URLs.
- Failing-first test for every bug.

## Git
- One branch: main. Fast-forward pushes only. Never force-push, delete branches or skip hooks.
- Only the daily ship commits (tools/ship.mjs), after the full suite recorded a pass for this exact code.
  Setup and pipeline-file commits by the Manager are the exception.
- Hooks: `git config core.hooksPath tools/githooks` in every clone.
- Never ask for a token or password. If git auth fails, stop and tell the user.

## Editor (headless only)
- Never take over the user's screen. Work in batchmode: `-batchmode -projectPath Game` plus
  `-runTests`, `-executeMethod Stringer.EditorTools.<Class>.<Method>` (editor scripts that build scenes,
  prefabs and assets in code) or `-buildWindows64Player`. Batchmode never shows modal dialogs.
- Scenes, prefabs and tuning assets are made by editor scripts run in batchmode, so they can be
  regenerated; never hand-merge them.
- Bridge (`unity cmd ...`) only when the user has the editor open. In Git Bash set
  `MSYS_NO_PATHCONV=1` first, or paths like `/Root/Obj` get rewritten to Windows paths.
- Screenshots for picture proof: a batchmode editor method renders the scene camera to a PNG.
- Never close an editor you did not start.
