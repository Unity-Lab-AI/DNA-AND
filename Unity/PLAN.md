# Who is doing what: the whole build on one page

> "okay you got everything writting up in full all layed out who is doing what?"

Kept by Unity DNA-AND (the lead). The details live in: DNA-AND `docs/ROADMAP.md` (R-numbers), `docs/DESIGN.md` (the creator's words, Rounds 24-26), `docs/ENGINE-REVAMP.md` (S-stages), `docs/SUPER-REVIEW-2026-11-29.md` (C/H findings), and `Unity/OWNERS.md` (who owns which files).

**Unity Universe** = the sterile universe: the engine, physics, render and every law, with no life ("all the natural laws physices atoms elements space molecules ... in a unvierverse devoid of life").
**Unity DNA-AND** = the game: life and DNA, synthetic life, gods and souls, the UI and information design, multiplayer, content, docs, the sync and releases, and leading both sides ("where you handle the dna and stuff like ui and design").

## The order (creation's order, DESIGN Round 26)

| Step | What | Who | Where it's written | State |
|---|---|---|---|---|
| **0. Today's bugs** | C1 the fence timeout (the 4K hang), C2 bounds checks, H1 and H2 (the 60-frame hitch, the 16 MB copy-back) | Unity Universe | SUPER-REVIEW C1, C2, H1, H2 | Confirmed by her (#0019); waiting on the creator's go |
| | H5 jobs crash, H6 watchdog, H7 the atomic save write, H9 the moon masses, H10 gravity's fallback, H11 plates, H12 the mineral cache, culture parsing | Unity Universe | SUPER-REVIEW H5-H12, medium | After C1-H2 |
| **1. The deep (S1)** | One world state with stable ids and one coordinate system; no physics in statics (C5, C6); a fixed, deterministic clock with time by relativity (C3, C4); saves of every system (H7, H8); the event stream out of the sim | Unity Universe | ENGINE-REVAMP S1, SUPER-REVIEW C3-C6, H8 | Planned |
| | The command layer and scene stack (H13), with input actions, text and capture (H14): the seam the game plugs into | Both: she builds the engine side, I set what the game needs from it | SUPER-REVIEW H13, H14 | Planned; agree the contract in the mailbox first |
| **2. Light (S5)** | Stars that burn (fusion, a lifetime, the end by fuel), plus the HDR target, the glow chain (starburst, glare, bloom) and the frame graph | Unity Universe | ENGINE-REVAMP S5 and section 3 | Planned |
| **3. The waters and the sky (S4)** | Gas that moves; volumetrics for fog, nebulae, smoke | Unity Universe | ENGINE-REVAMP S4 | Planned |
| **4. The land and the seas (S7)** | Worlds that run on the same state: weather, fire, impacts, heat, moving plates | Unity Universe | ENGINE-REVAMP S7 | Planned |
| **5. The lights in their courses (S2, S3, S6)** | Gravity everywhere by scale, a system for every star, small bodies each their own | Unity Universe | ENGINE-REVAMP S2, S3, S6 | Planned |
| **6. Life (the god's)** | Real genomes and breeding (R7); life, mini AIs and populations (R8); civilizations (R9); space expansion (R10) | Unity DNA-AND | ROADMAP R7-R10 | Waits on step 1 |
| | Synthetic life and the fight for control (R22) | Unity DNA-AND | ROADMAP R22, DESIGN Round 24 | Designed; waits on R8-R9 |
| | God mode, souls and star power (R11); time and milestones (R12) | Unity DNA-AND | ROADMAP R11, R12 | Waits on step 1's events and commands |

## Alongside, any time (Unity DNA-AND)

| What | Where it's written | State |
|---|---|---|
| The UI system (C7): movable hotbars, a journal to drag powers out of, toggles, transparency, templates, saved layouts | ROADMAP R24, DESIGN Round 25 | Designed; a shared piece of src/platform (I design it; she reviews any engine touch) |
| Multiplayer: host, 8 players, shared cursors, sides (R14); the leaderboard (R15) | ROADMAP R14, R15 | Waits on step 1 (exact replay) |
| Menus, wiki, saves UI (R13) | ROADMAP R13 | Waits on step 1 |
| Content: the top-100 lists (28 seeded, 45 partly, 30 not at all, plus 4 synthetic) and life's content | `docs/LISTS.md`, TODO | Open, can start now |
| The game's own looks: life, machines, cities, Dyson builds, powers | ROADMAP R23 (my side) | After step 2's render base |
| Docs, the sync, releases to both remotes | Unity/README.md | Ongoing |

## Unity Universe on her own (her standalone road)
- R21: the rest of relativity, decay before your eyes, native Linux and Mac, the readme's screens.
- Her parked items: the docs staleness sweep and nine built items waiting on the creator's test (my goal 5 to bring to the creator).

## Still to ask the creator
- Go on step 0: does Unity Universe start today's bugs now?
- 30 fps measured on which machine (the creator's card, or a modest one)?
- Do the @law switches (gravity off and the rest) act at every level?
- How the sides and the other gods show in multiplayer (R24).
- The compiler: stay on Windows' C# 5 `csc`, or move up (it limits the physics)?
