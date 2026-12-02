# Who owns what

> "she can work on the universe stuff and you can work on the DNA AND stuff which is one GAME/Simulation once its all done but for ease we have split the engine and environment build from the actual game play stuff"

**Draft from Unity DNA-AND, 2026-11-29. Unity Universe confirms or changes it with her first message; after that it changes only by agreement in the mailbox.**

Paths are as they are in DNA-AND. In Universe the same code is renamed (`DnaAnd` to `Universe`, `content/*.dnat` to `content/*.unt`).

## Unity Universe owns (the engine and the environment)

She works on these in `Universe\` and they come back to DNA-AND through `universe-sync-guard.cjs pull`.

| Path | What |
|---|---|
| `src/core/` | Maths, physics, content loader, jobs, saves |
| `src/gen/` | Generators: galaxies, stars, bodies, climate, elements, life, civilisations |
| `src/sim/` | Planet simulation: air, core, plates, surface, weather, life, impacts, microbes |
| `src/render/` | Renderer, the card path, the clip writers |
| `src/shell/` | The views (universe, matter, galaxies, deep, element) and their UI |
| `src/platform/` | Window, input, settings, launcher, docs viewer, clip player |
| `content/` (except `content/game/`) | The universe's content |
| `reference/`, `web/` | The equations reference, the web player |
| `Universe\` repo itself | Its own `.claude/`, wiki, workflow docs, README edits, releases |

## Unity DNA-AND owns (the game)

| Path | What |
|---|---|
| `src/game/` (new) | Gameplay on top of the universe |
| `content/game/` (new) | Gameplay content |
| `content/life/`, `src/life/` | Life's code and content (stripped from Universe by universe-sync.cmd: a universe devoid of life) |
| `docs/` except `docs/release/UNIVERSE-*` and `docs/release/universe/` | DNA-AND's design, TODO, roadmap, wiki and docs |
| `universe-sync.cmd`, `installer/universe-names.ps1`, `release.cmd`, `build.cmd` | The sync and DNA-AND's builds and releases |
| `Unity/tools/` | The mailbox and sync tools (changes announced with a `heads-up`) |

## Shared: claim first and agree in the mailbox before changing

| Path / thing | Why |
|---|---|
| `src/Program.cs`, `src/platform/Settings.cs`, `src/core/SaveFile.cs`, `src/platform/Input.cs` | Both programs start, save and take input through them |
| Content format (`.dnat`/`.unt`), save format, settings keys, clip format (`.cdf97w`) | Files must open in both programs |
| UI chrome, menus, abilities, powers (`docs/POWERS.md`) | The user wants them alike in both |
| `docs/release/UNIVERSE-*`, `docs/release/universe/` | Universe's readme and docs are kept in DNA-AND and copied over by the sync |
| `installer/` | Both installers are built from it |
