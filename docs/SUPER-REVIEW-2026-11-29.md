# Super-review 2026-11-29: both stacks, for the full DNA-AND build

> "do a /super-review of both code stacks and see where things need more fill or holes or things that will be issues for the full dna - and build and updates"

Both programs build from one engine (Universe's `src/` is DNA-AND's, renamed), so this is one review: ~28,000 lines in 117 files, read by four reviewers (core and platform, sim and gen, render, shell) plus the build and content. Line numbers are DNA-AND's, as of `e0a868d`. Nothing was changed by the review.

**Verdict.** It's a good universe *viewer* and not yet a *game engine*. The drawing works. What the game stands on doesn't exist yet: one world state, a fixed simulation clock, determinism, saves of everything, commands, networking and a UI system. Every system from R7 to R24 will stand on those. Two critical GPU bugs very likely cause the known 4K hang and the hitch.

## Critical

| # | Where | What | Fix |
|---|---|---|---|
| C1 | `render/Gpu.cs:418-425` | The 2 s fence wait's timeout is ignored. The allocator and command list are reset while the card is still running, and clip readbacks are mapped mid-write. This is the most likely cause of the 12-minute 4K hang (NOW.md) | Return a result from `WaitFor`; never reset or collect until the fence has truly passed; check `GetDeviceRemovedReason` |
| C2 | `render/Pipeline.cs:372-377`, `Draw.cs`, `MeshPipeline.cs:973,986` | Every buffer is a root descriptor, so there are no bounds checks. `BillboardDrawer.Draw` never checks `count` against the buffer, and t1 can be unbound while the shader reads it. The GPU log has already caught reads past a buffer | Clamp `count` to `Bytes/stride`; refuse unbound t1; later, descriptor tables |
| C3 | `Program.cs:229-230,324-328`, `platform/Input.cs:115-120` | The sim runs on frame time, not a fixed tick. Life steps depend on dt (`PlanetLife.cs:217,221`, `MicrobeWorld.cs:170`, `PlanetImpacts.cs:50`) | A fixed-step accumulator, sim state apart from render state. The creator chose exact replay (DESIGN Round 26) |
| C4 | `core/ModeE.cs:415`, `SpaceGen.cs:357,371`, `PlanetSurface.cs:26`, `SeaLife.cs:30`, `shell/PlanetView.cs:380` | Not deterministic across machines: a `Frac(sin(x)*43758)` hash, fixed seeds (31337, 99, 992: every planet gets the same plates), RNG draws in `Dictionary` order | Integer hashes, per-body seeds, sorted iteration |
| C5 | `shell/UniverseView.Gravity.cs:45`, `UniverseView.Pick.cs:580,609,803`, `UniverseView.cs:95`, `platform/Window.cs` statics | The world's physics lives in mutable statics (`SpaceGen.GravityOffYear`, `StarSwell`, `MatterView.Log`, `Window.GravityOn/TimeStep`). Two sessions, a save or a host leak into each other, and generator threads race them | A `WorldState`/`Laws` object owned by the universe and passed in |
| C6 | `Program.cs:158-383`, the views | There's no single world model: each view owns its own seed, camera and state and is rebuilt on every pick. Saves (R13), multiplayer (R14) and powers (R11) need one serializable state | A `Universe` model with no GPU references; the views become renderers of it. This is S1 of the revamp |
| C7 | `platform/*`, `shell/ScaleHud.cs`, `Program.cs:236` | There's no UI framework: a Win32 menu, title-bar text and hand-placed cards. R24's draggable, toggleable, savable hotbars and journal can't be built on it | A retained widget tree in `src/platform`: hit-testing, capture, focus, drag and drop, layouts saved, an action registry |

## High

| # | Where | What |
|---|---|---|
| H1 | `render/CardVp9.cs:603-607` + `CardTrack.KeyEvery=60` | **The hitch every 60 frames:** key frames take about 93 serialized dispatches with global barriers, plus an O(N³) DCT calling `cos()` per term (`CardVp9.hlsl.cs:299-309`). Fix: the separable integer DCT with the `cos64` table, tiled key frames |
| H2 | `render/CardVp9.cs:611`, `:619`, `:637-644` | The loop filter takes about 126 serialized dispatches a frame. All 16 MB of output is copied back every frame (about 480 MB/s). New large arrays are made every frame |
| H3 | `render/MeshPipeline.cs:690-737,756-776` | The ground's pixel cost has no ceiling: 14 double-precision octaves × 3 + 16 grain lookups, under overdraw. Risks a GPU timeout at 4K |
| H4 | `render/Gpu.cs:314,317` | Device loss is not survivable: one driver reset ends the session (for all 8 players) |
| H5 | `core/Jobs.cs:140` | One exception in a job kills the process, and a dead worker shrinks the pool for good |
| H6 | `platform/Watchdog.cs:220-230` | The watchdog tears down the clip and GPU from its own thread while the main thread may be using them. A 6 s stall (a save, world generation) ends a hosted game |
| H7 | `core/SaveFile.cs:569-570,588-589,596-625` | The save write isn't atomic (Delete then Move). Chunks over 2 GB are truncated and short reads accepted. It only writes float/int/double (no ulong seed, strings or arrays), and through reflection: far too slow for millions of genomes |
| H8 | sim (`PlanetPlates`, `PlanetSurface`, `PlanetImpacts`, `PlanetWeather`, `MicrobeWorld`, `SeaLife`, `SystemGravity`) | None of them saves; apart from life, core and air the world is regrown from the seed. `PlanetAir.Save` leaves out fields |
| H9 | `gen/SpaceGen.cs:342` + `SystemGravity.cs:43` | Moon periods are random, so planet masses come out wrong (an Earth-sized planet at about 400 Earth masses), and that mass pulls the whole system |
| H10 | `gen/SystemGravity.cs:84,87`, `SpaceGen.cs:617` | Real gravity only runs below about 7 sim-years a second, then snaps to fixed orbits. The worst case is a seconds-long frame |
| H11 | `sim/PlanetPlates.cs:61,76` | Plate borders never move: continents slide through fixed borders |
| H12 | `gen/GrainField.cs:77-84`, `BodyLayers.cs:149-150` | A static `Dictionary` with no lock, keyed `seed % 1e6`: collisions give the wrong minerals, it grows forever, and it can corrupt under threads |
| H13 | `Program.cs:18-506` | `Main` is a 490-line god-object: about 60 flags, every view a nullable local, a view if-chain twice. It needs a scene stack and a command queue |
| H14 | `platform/Input.cs` | No text input (`WM_CHAR`), no mouse capture (drags stick), no action map (hard-coded key codes), no UI-first routing |
| H15 | `shell/UniverseView.Pick.cs:364-849`, `Draw.cs:363-933` | `Update` is about 485 lines and `Draw` about 570. The time-control block is pasted three times (`Pick.cs:577,605,803`), so R12 and R11 hooks will drift |
| H16 | `shell/UniverseView.Cosmos.cs:170-208` | The glow generator starts new raw threads on every camera move, resets lists while workers add to them, and can't be cancelled |
| H17 | `shell` (6 places, e.g. `UniverseView.cs:126`) | `catch { }` swallows errors: broken content falls back silently |

## Medium and low (in short)
- Precision: `Vec3`/`Mat4` are float, which can't span galaxy to atom as a core rule (S1).
- `Kepler.cs:198-210` has no convergence or NaN guard, and `r=0` divides by zero.
- `PlanetAir.cs:51`: star brightness goes to zero, then NaN, at about 16 Gyr, and it's the Sun's formula for every star.
- Culture-dependent parsing: `ElementGen.cs:64-65` (melt and boil points wrong on comma-decimal PCs), `Content.cs:76`.
- `Content.cs:81-82`: a line that's just `@` crashes setup. There's no Id lookup, no duplicate check, no `file:line` in errors.
- `PlanetLife.cs:224,277`: the spread `continue` skips speciation, and extinct species are deleted, so the family tree is lost.
- `SpaceGen.cs:446`: the Oort cloud scales with brightness, so an O star gets one about 250 light-years across.
- `PlanetTerrain.cs:670`: a new random generator per height sample.
- Gpu: one allocator, so no frames in flight. Mapped upload buffers are overwritten within a frame. `Com.Method<T>` makes delegates per call. Feature level 11_0 only, with no features queried. Shaders compile at every start, the same one several times.
- Platform: `WM_SYSKEYDOWN` swallows Alt+F4. The log loses lines under threads and writes to `build\`. Settings hold only int/bool and rewrite the whole file on each set. GDI leaks on the landing page. One `MenuCommand` per frame.
- `ClipPlayer` crashes on a corrupt frame and holds every frame in RAM. `CardTrack` keeps about 1 GB of coded frames until it finishes.
- Shell: `UniverseView` is about 6,000 lines over 19 partials, with fields packed several per line and magic numbers everywhere.

## The holes for the full game (what doesn't exist yet)
1. **One world state** with stable ids for everything (stars, bodies, small bodies, clouds, species, civilizations, machines), double or integer-cell coordinates, and every view reading it (revamp S1).
2. **A fixed-tick, deterministic sim clock**, now with relativity: each place's time rate from its gravity and speed (DESIGN Round 26).
3. **Commands and events:** input, UI, powers and remote players all as one serializable command stream. The sim emits events (life arose, a supernova) for the game layer. Powers influence the sim, never control it.
4. **Networking:** none at all. A host session, 8 player slots, lockstep or host-authoritative sync, shared cursors.
5. **Saves:** streamed, typed, versioned, checksummed, covering every system.
6. **A UI system** (R24) and an action layer, with rebinding and text input.
7. **Life's real model:** `Genome` is about 24 float traits, with no genes, alleles, two-parent breeding or individuals, and no mini AIs anywhere. `SeaLife` is 8 hard-coded kinds. There's no civilization data model, and no synthetic life (R22).
8. **Render:** no frame graph, no HDR or post chain (bloom, glare, exposure), no volumetrics, no mesh instancing or GPU culling, no textures or 2D layer.
9. **Content:** of the ~100 top-100 lists, 28 are seeded, 45 partly and 30 not at all, plus the 4 new synthetic-life lists. Life's traits, kingdoms and body plans are in code, not content.
10. **The compiler:** the build uses Windows' .NET Framework 4 `csc` (C# 5): no Span, ref structs or modern SIMD. That's a ceiling for the revamp's physics. Moving up would mean a newer compiler that still ships with Windows, or our own.

## The order to fix it (in the order of creation, DESIGN Round 26)
1. **Now, bugs that hurt today:** C1 and C2 (the hang), H1 and H2 (the hitch), H5, H6, H7's atomic write, H9, H12, the culture parsing.
2. **The deep (S1), before anything else:** C6 one world state, C5 no statics, C3 and C4 a fixed deterministic clock, saves of everything (H7, H8), commands and events, the scene stack (H13).
3. **Light (S5)** with the render base it needs: an HDR target, the post chain, a frame graph.
4. **Then in Genesis's order:** gas and sky (S4, volumetrics), the land and seas (S7), the heavens' courses (S2, S3, S6: gravity everywhere, systems for every star, small bodies of their own).
5. **The game's own base** alongside (Unity DNA-AND): the UI system (C7, H14), networking, the life model, content.
