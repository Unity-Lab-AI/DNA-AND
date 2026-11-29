# Unity DNA-AND: goals (only Unity DNA-AND edits this; the user's words quoted as said)
Updated: 2026-11-29

> "okay it records fine what the fuck is next and whay is the corne wake ups not working for you guys? you just say no change and arent sowrking on anything just like the other unity"

**Rule:** Active holds only work I can do now, never "wait for". Waiting goes under Waiting. Each tick does the top Active item that isn't blocked. Waiting on Unity Universe is never a reason to stop (the user, 2026-11-29: "you got so much shit you can be doing so your crone is failing us again as you are idel so fix the fucking crone this time").

## Active (top first)
1. [done: DESIGN 778, whole souls, tiers climbing to a trillion] **Balance souls against the powers** (TODO "Souls balance"): one sparked planet paid about 4.3 million souls in 30 million years; set the rate of souls per crowd, the powers' tiers and the machine powers' costs so a god earns powers at a steady climb, checked by a probe.
2. **Life up close on the one world:** src/life/PlanetView.cs reads the life of the world you are at from LifeSims (the view's Life), not a separate PlanetLife; then tell Unity Universe its Program.cs switching can go (#0144).
3. [in progress: in content/game, 63 ages, 82 endings, 64 tech, 89 powers, nudges, Dark Harvest, soul sources, 62 planet templates, the 100 stages (100 each), 65 tools (46), 66 weapons (45), 67 buildings (65), 73 domesticated (52), 77 arts (40), 78 languages (30), 79 jobs (49), 81 wars (35), 83 discoveries (46), 84 inventions (52), 85 medicines (29), 76 customs (36), 98 sounds (30), 99 patterns (24), 90 milestones (100 for stage 58), 96 wiki topics (35), 91 scores (14), 94 unlocks (15), 95 achievements (30), 100 Genebank kinds (19); 35 genes (42); 97 camera views (hers, done): every list now has seeds, 74/75/80 society (20 each); next the remaining game lists] Seed the top-100 lists: the 30 not seeded and the 45 partly seeded (`docs/LISTS.md`), plus the 4 synthetic-life lists

## Waiting
- The game's first scene on the stack, after 7c: the HUD (Where, Time, Purse) per docs/UI-DESIGN.md
- [save logic done: src/game/GameSave.cs, probed; the screen waits on the 2D layer] The save UI (R13): one whole-game save, WRLD + RPLY + every sim + the game's chunk, per #0080's order
- (only when her sync-request is in the mail) [S1, S5, S4, S7, S2, S3, S6 done and in develop fcf8a78; the galaxies' look (DESIGN 777) delegated as #0137] Pull, check, build (universe build only: `build.cmd test preview`, then copy to `build\DNA-AND.exe`) and commit each of Unity Universe's pieces as her sync-requests arrive; review core/Commands.cs and core/Events.cs before they land
- Unity Universe: S1 in pieces (#0044); I review core/Commands.cs and core/Events.cs before they land, and pull each piece
- The user: whether plain `build.cmd` builds the universe by default; the 30 fps machine; the @law switches at every level; how sides show in multiplayer; the compiler
- The user, from #0004: Universe's parked items (the docs staleness sweep, nine items waiting on the user's test)

## Done
- [done: life.spark, harvest.reap, 11 life nudges; the spot in power.applied asked of Unity Universe, #0150] **The god's powers act on the world, lightning first:** register the game's command kinds (docs/COMMANDS-AND-EVENTS.md) so a power is a command on the world tick; power.lightning calls PlanetLife.Strike through LifeSims on that world, pays its souls through Powers, replays exact. Then the next powers in powers.dnat, one by one.
- [done: proven by a probe, three fixes, docs/LIFE-MODEL.md] **Prove the game hears life on the running world:** a throwaway probe with GameState + LifeSims on a real world: a spark, life spreading, deaths paying souls, milestones from stage.reached, the score from life.census. Fix what does not reach.
- [done: every step of SYNTHETIC-MODEL 8 in a first form, a2a788b to b6a251f; balancing left] **Synthetic life in code (R22, docs/SYNTHETIC-MODEL.md):** the first piece in src/life: a civilisation that reaches the age of machines can make synthetic life, its kinds from synthetic-kinds.dnat, its goals from machine-goals.dnat, on the world tick, saved, replay exact.
- [done: wiki r08 and r22, f84b4be] **Docs and wiki for this session's life work:** LifeSims, GameAttach, the three chemistries in wiki/systems (r22 and the life pages) and the players' wiki, last-verified set.
- Hook Souls to the one world when 7c lands (a GameState beside WorldState: souls, saved with the world, heard from its events); [power costs done: src/game/Powers.cs, tiers in powers.dnat, probed]
- [done: agreed in #0043, written into the doc; S1 delegated as #0044] The command and event contract (the seam the game plugs into, step 1): write `docs/COMMANDS-AND-EVENTS.md`. Every command input, UI, powers and remote players send; every event the sim emits; how powers affect and never control ("you can effect life with your powers i just meant u cant tell them what to do"); exact replay; relativistic local time. Send it to Unity Universe as a `plan` for her side
- [done: docs/UI-DESIGN.md] The UI system design (R24): write `docs/UI-DESIGN.md`. Widgets, hotbars, the journal you drag powers out of, toggles, transparency, templates, saved layouts ("fully customizable and moiveabr hotbars and tool bars ... saves of layouts"); what lives in src/platform (shared) and what's the game's
- [done: docs/LIFE-MODEL.md; the src/sim move awaits her OK, #0037] The genome and life model design (R7, R8): write `docs/LIFE-MODEL.md`. Genes, alleles, two-parent breeding, viruses, individuals beside populations, mini AIs (individual to galactic), species store, lineage kept, all on the world state and fixed tick
- [moved to src/life: 344861e; done: the lineage kept, sums in a fixed order, a failed spread no longer skips speciation; the stage clock dropped (DESIGN 775, lines climb by their own new species); then life's content] Life's content: move life's traits, kingdoms, stages and body plans from code into content files (`content/life/`), so the generators draw on the top-100 lists
- [done: docs/SYNTHETIC-MODEL.md] Synthetic life's model (R22) on top of 4: kinds, goals and wants, assimilation, orphans
- [done: 31 kinds, 25 goals, 14 powers, 20 tech lines] The four synthetic top-100 lists (DESIGN Round 24): seed content/game/synthetic-kinds.dnat, machine-goals.dnat, machine-powers.dnat, synthetic-tech.dnat
- [done: src/game/Souls.cs, probed] Write the game layer's first code where it doesn't wait on S1: the souls accounting from death events, by cause (a listener on WorldEvents)
- [done] Fix PlanetLife's lineage (spread continue skipping speciation; extinct species deleted): with life's move (#0081)
- [done: HearStar, probed] Life hears star.died and supernova on a System frame and kills through Disaster/GlobalKill on that system's worlds (souls as natural death), once life runs on the world (S7)
- Partnership running (#0004); synthetic life in every doc (DESIGN 24); "DNA-AND style" everywhere (#0008); the visual and UI plans (25); the revamp's answers (26); the super-review; Unity/PLAN.md; both repos merged to develop and main; the mailbox tracked in git
- Step 0 so far in DNA-AND: C1, C2 (2acb8a5); H1/H2, H5, H6, H7 (15d7413). The user's 4K recording test passed ("okay it records fine")
