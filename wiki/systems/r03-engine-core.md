---
title: R3 · Engine core
status: partial
sources: [docs/ROADMAP.md#R3, docs/TODO.md#R3, docs/ENGINE-REVAMP.md, docs/COMMANDS-AND-EVENTS.md, docs/SCENES.md, src/core, src/game]
last-verified: eb7db12
---

# ⚙️ R3 · Engine Core

> "the arrays"

The base every system sits on.

| Module | Job |
|---|---|
| ➗ Math | Vectors, matrices, noise, seeded random numbers |
| 🧠 Memory | Holding billions of things without slowdown |
| 🗃️ Arrays | Tightly packed tables of creatures, cells, stars |
| 🧵 Jobs | Spreading work across every CPU core |
| 💾 Saves | Writing and reading whole universes |

## 🎲 Same seed = same universe
Every random choice comes from the world seed, so one seed always rebuilds the same galaxy.
✅ Our own small seeded random generator, written from scratch.

## 🔭 Galaxy-size numbers
Distances run from a virus to across galaxies.
✅ 64-bit numbers with a "moving origin" that re-centres on the camera.

## 🧠 Memory and 🧵 threads
✅ Large pre-reserved memory pools per system.
✅ One worker per CPU core, pulling small jobs from a shared queue.
- Built: `src/core/Jobs.cs`. `Jobs.Run` queues one job; `Jobs.For` spreads a loop over every core and waits. Used by: a planet measuring its 100 regions, and the land building every newly seen species' body at once.

## 💾 Save files
✅ Our own binary format made of versioned chunks (universe, planets, life, civs, player).
- Built: `src/core/SaveFile.cs`. A file is `DNAS`, the file version, then chunks (four-letter name, chunk version, length, bytes); unknown chunks are skipped, and a save is written aside first so a crash never leaves half a file. Genomes are saved field by field by name, so new genes can be added without breaking old saves.
- First chunk: `LIFE`, a planet's whole life (clock, souls, every species and where it lives, the random generator's state). Test switches: `--savelife <file>` after `--evolve`, `--loadlife <file>`.

## 🌊 S1 · The deep: one world, one clock (built 2026-11-29)
Built by Unity Universe (ENGINE-REVAMP S1, docs/COMMANDS-AND-EVENTS.md); reviewed and pulled into DNA-AND.

| Part | File | What |
|---|---|---|
| Deterministic maths | `src/core/DetMath.cs` | Our own sin, cos, exp, log, pow, atan and the rest, and integer hashes: the same bits on every machine. Everything inside the world's tick uses them; only drawing uses Math |
| Commands | `src/core/Commands.cs` | Everything that changes the world: (tick, player, seq) order, typed values, refused out loud, late ones refused again on a replay |
| Events | `src/core/Events.cs` | Everything the world tells the game, per tick; deaths counted and sent once per (body, species, cause) |
| The world state | `src/core/World.cs` | The seed, the laws (no physics in statics any more), the fixed tick (30 a second), the tree of frames with stable ids, each frame's own time rate (relativity) |
| The engine's commands | `src/core/Engine.cs` | law.set, time.rate, power.cast (wired: it reports power.applied; each real effect comes with its sim) |
| Hash and replay | `src/core/Replay.cs` | The world's hash; a replay with its header (engine, content, seed) gives the same hash or refuses |
| Saves | `src/core/SaveFile.cs` v2 | Chunks with a CRC each, written whole; the world (WRLD), its replay (RPLY), and every planet sim |
| The life seam | `src/sim/IWorldLife.cs`, `PlanetRegions.cs` | The planet's sims ask life only through IWorldLife; Universe gives them NoLife |
| Scenes | `src/platform/Scenes.cs`, `src/shell/UniverseScene.cs`, `ElementScene.cs` | The stack (docs/SCENES.md); Main steps the world once by the clock, then the scenes |
| The game beside it | `src/game/GameState.cs`, `Souls.cs`, `Powers.cs` | DNA-AND only: souls by cause of death (murder pays nothing), powers by tier x area x strength, unlocked by stage, no timers (LAW 17) |

**Same seed + same commands = same world**, checked at the core, late commands included. Each sim steps by the tick (S5, S4, S7 done; every saved sim in WorldHash); still to come: frames' rates from gravity and speed (S2), systems for every star (S3), small bodies (S6).

## ☀️ S5 · Light, and 🌫️ S4 · gas (built 2026-11-29, S4 in progress)
Built by Unity Universe (ENGINE-REVAMP S5, S4); pulled into DNA-AND.

| Part | File | What |
|---|---|---|
| Stars that burn | `src/sim/StarBurn.cs` | Mass, metallicity, age, core hydrogen, helium core, phase; H to He at 0.007 c², brightening on the main sequence, giants, helium burning, ends by the fuel (white dwarf, neutron star, black hole). The Sun at 4.6 Gyr: L 1.00, R 1.0 |
| Stars on the world tick | `src/sim/StarSims.cs` | Each open star burns by its frame's rate; star.phase, star.died, supernova events; a catalogue of known systems' stars, so every player hears each death at its exact world time, open or not |
| The picture in real light | `src/render/HdrTarget.cs` | A half-float target; the tone curve; bloom from light above white; six-spike starbursts; stars by their real magnitude up to 64 times white. 2.6 to 3.9 ms a frame at 4K |
| Gas that moves | `src/sim/GasCloud.cs` | SPH: pressure, viscosity, gravity, heating by real starlight, cooling, star birth past the Jeans limit (cores too small to resolve split into a cluster by the IMF). Sedov-Taylor within 2% |
| Gas on the world tick | `src/sim/GasSims.cs` | Supernova remnants as expanding shells, planetary nebulae from white dwarfs, star birth into the death catalogue; gas.opened, gas.faded, star.born events; GASS saves |
| Still to come | (S4 piece 3) | The look drawn from the gas: nebula glow from moving gas, fog and dust columns, volumetric drawing |

## 🎮 The game beside the world (DNA-AND only, `src/game`)

| Part | File | What |
|---|---|---|
| Souls | `Souls.cs` | Paid from the world's death events by cause: natural death pays, murder pays nothing; exact in millionths |
| Powers | `Powers.cs` | 100 powers from content/game/powers.dnat; cost = tier x area x strength; unlocked by stage; no cooldowns (LAW 17) |
| The game state | `GameState.cs` | Souls, powers and the stage reached, beside the world; casts a power as a power.cast command |
| The whole-game save | `GameSave.cs` | WRLD, RPLY, every sim's chunk, and the god's GAME chunk in one file; read back to the same world hash; refused if made by another engine |

## 📌 Decided specs (build from these)

- Physics core from `content/physics.dnat`: four forces, particles and atoms, isotopes and decay, fusion and fission.

## 📦 Content (build from these)

This system is built from these researched content files (`docs/CONTENT-FORMAT.md`). Every entry and every rule in them is part of the spec (WORK-LAWS LAW 1).

- `content/physics.dnat`: 49 entries (The four forces of nature, Particles and atoms, Inside a planet, What moves inside a planet, Atmospheres) and 8 rules
- `content/elements.dnat`: 118 entries (Main) and 5 rules

## 🔨 Built so far

- Maths: `src/core/MathCore.cs` has vectors, matrices, our own random numbers (SplitMix64 and xoshiro256**) and value noise.
- Content: `Content.cs` loads the `.dnat` files.
- Precision: positions are kept relative to whatever the camera is centred on, in double precision. The camera is built from its direction and then moved out, so it stays exact from galaxy size down to a micrometre.
- Decay before your eyes (DESIGN 583): `content/elements.dnat` half-life and decays; MatterView.SetClock (the universe's clock each frame), Daughter/DaughterOf (each atom's own moment by its hash and half-life), DecayFlash (the particle flying out), the cards' half-life lines.
