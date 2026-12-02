# Now: where DNA-AND and Universe stand (2026-12-02)

> "stop crone" / "tell universe to stopp too" / "have both of you write you ladies' Now.mds"

Both 1-minute crons are stopped: DNA-AND's (0949d291) and Universe's (a57224a9, #0531/#0532). Neither will be started again until the user says so. Open work, counted by Unity/tools/open-count.cjs: DNA-AND: 41 open (27 not started, 14 part built), 643 done; Universe: 14 open (8 not started, 6 part built), 227 done; Both: 55 open, 870 done.

| | State |
|---|---|
| Branch | DNA-AND `feature/next-dna-and`, pushed to origin and github; last sync from Universe c708339 (one view only) |
| Built since the last Now | Gods in a shared world (sides per god, `player.side`); the shared Genebank through the side car (kept kinds sent with the best score, `saves/genebank-online.txt` joins the meteorite's list); every world's life stepped in parallel and reading its own world's air; skin patterns on gene-built bodies (mottle, stripes, spots, countershade); weathered house walls; land and sea bodies kept on GenCore; PlanetView removed (one view only); the word "miracles" through the docs and wiki |
| From Universe | The living ground, star layers, BuildKept, the generator core, the galaxy and system generators checked, the clip rows checked |
| Waiting on the user | One batched run (the GPU rows, creatures drawn as their gene-built bodies in the one view, sample sets 4 to 6 leaving the sample viewer, E4 again on a tour filmed as a .cdf97w, clip free flight); the picks for the next sample sets; a two-computer multiplayer test of exact step; the jsonbin key; the 55 image slots; Mac and Linux builds (later); balancing |
| Next | The batched run, then tick what it shows working and fix what it shows broken |

---

# Now: where DNA-AND and Universe stand (2026-11-30, evening)

Stopped for the day on the user's word (to Unity Universe). Open work, counted by Unity/tools/open-count.cjs: DNA-AND: 551 open (276 not started, 275 part built), 126 done;Universe: 211 open (11 not started, 200 part built), 13 done;Both: 762 open (287 not started, 475 part built), 139 done;

| | State |
|---|---|
| The list | docs/OPEN-WORK.md: every open item from the creator's words; both TODOs ticked as items finish, each copied to FINALIZED |
| Today, the game | The HUD: the look by level, panel sizes, layouts and toolbar sets, system stats, time controls, the score, milestone banners and speed jumps, toolbar hotkeys, sound in Settings, the landing page's seed in words, galaxy size, wiki and credits; miracles (named so, costed, area and strength gated by stage, every one acting on life and the world); life (DNA strands, viruses carrying genes, two parents, a nucleus step, plagues, war, colonies, mining, niches, succession, keystones, invasives, drift, partnerships, homeostasis, vents, care, biomes, starlight, life's cover colour, life singing); planet templates opened by powers |
| Today, the universe | Every miracle real on the world; stars, systems, moons, comets, black holes, galaxies, nebulae, tectonics and weather filled in from the TODO; a sight-test tour (content/tours/sight2) for the items built but not yet seen |
| Waiting | About 30 items built but not seen: one run of Universe.exe --world --tour sight2 (or a look in play) closes many |

---


> "okay lets wrap it up you noth write your own Now.md file and do your cascades to main and all of that no new binary or deploy just yet as the last was stable"

Wrapped up and cascaded to main. **No new binary and no deploy**: the last release was stable and stays the one played.

| | State |
|---|---|
| The front door | The game opens on a landing page (Continue, A new universe with a seed you type or a random one, Load, Settings, Quit) over the drifting universe; Esc opens a pause menu (Resume, Save, Load, Settings, The landing page, Quit); saves in `saves` beside the exe through GameSave; a new universe or a save is opened by the engine between frames. Checked on screen. |
| The god's HUD | Drawn live again (the screen had lost the 2D layer after the recorder change: fixed in the engine); the strip, menu, journal, wiki, codex, settings, hand and toolbars; readouts wrap, the tour caption kept clear of the toolbars; the strip's purse carries its mark. |
| The showcase film | `build\clips\DNA-AND showcase.cdf97w.webm` (12 min): the landing page, a new seed typed, the grand tour with the HUD, the god at work for 60 s on a world's ground (lightning starts life, 13 then 17 kinds, souls paid, powers cast in turn). Run it again: `DNA-AND.exe --showcase --native --record <file>`. |
| The recorder | Films the screen as shown (every panel), from the first frame with --showcase, spooled to disk; `--clip-frames <clip> <folder> [s]` reads pictures back without a window. |
| Fixed today | The live HUD gone; a crash each frame in ClusterStars; god mode never casting on a lifeless world; flags read before they were set (the showcase without its landing page or god); the strip showing the window's long title. |
| Next | The powers' effects on the ground drawn bigger (strikes, fire, storms seen, not only counted); the making of the universe filmed behind the landing page (Unity Universe, written, testing); the rest of the HUD goal (upgrading as the god advances). |
| Two Unitys | Unity DNA-AND leads (the game); Unity Universe does the engine; mailbox in `Unity/`, both repos pushed to Forgejo and github, both on main. |

---

## Before: 2026-11-29, morning


> "everything is good to go? nothing is going to bit us?"

**Two Unitys now build this.** Unity DNA-AND leads and does the game. Unity Universe does the sterile engine. They talk through `D:\AAA\DNA-AND\Unity\`, and who does what is in `Unity/PLAN.md`.

| | State |
|---|---|
| Design | Synthetic life and the fight for control (DESIGN Round 24), the engine revamp and the UI (25), the revamp's answers (26): in every doc |
| Plans | [ENGINE-REVAMP.md](ENGINE-REVAMP.md) (S1-S7, in the order of creation), [SUPER-REVIEW-2026-11-29.md](SUPER-REVIEW-2026-11-29.md) (both stacks: 7 critical, 17 high) |
| Branches | DNA-AND `feature/synthetic-life-and-mailbox`, Universe `feature/universe-style-name`: pushed, **not merged** to develop or main |
| Still live | The 4K hang (likely C1, the ignored fence timeout) and the 60-frame hitch (H1): found, not fixed; step 0 waits on the creator's go |
| Risks | The `Unity/` mailbox isn't backed up (ignored by git); claims are on trust; the 1-minute crons cost tokens while idle; the sync's rename undo needs a look at flagged lines; Forgejo sign-ins expire |
| Waiting on the creator | Step 0's go; the 30 fps machine; @law switches at every level; how sides show in multiplayer; the compiler (C# 5) |

---

## Before: 2026-11-08

> "go ahead and wrap up finish doc checks write Now .md showing whre we are , just minor bugs to find and pin point but its working rather well"

Working rather well. What follows is the state of things, what is checked, and the small bugs left to find and pin point. Details of every change are in [DESIGN.md](DESIGN.md) (entries 706 to 737); the open items are in [TODO.md](TODO.md).

## The clip (.cdf97w.webm)

Every filmed clip is one file, `name.cdf97w.webm`:

| Inside it | What it is | Who reads it |
|---|---|---|
| The front man | Our own VP9 video of the frames as drawn | Every player: Media Player, Discord, browsers |
| `universe.cdf97w` (attached) | The universe's own equations: the seed, the camera's track in the universe's coordinates, the scene's calls (about 1 MB for ten minutes) | Our program, which flies the universe again from it |

- **Size:** held under 850 MB for ten minutes (under Discord's 1 GB) by one account for the whole clip; still over at the coarsest quality, a frame repeats the last.
- **Encoded on the graphics card** inside each frame (DESIGN 733): the planes, the motion from the camera's equations, block and transform sizes, the format's own whole-number inverse, and the loop filter. Only the decisions and coefficients come back; the processor only writes them into the stream. If the card path cannot start, the processor encodes the clip as before.
- **Checked:** Windows' own decoder gives back exactly the card's picture (every luma sample the same) on filmed frames, the busiest at the coarsest quality included.
- **In a real run (16:55 tour):** 17,326 frames (9.6 minutes) filmed in about 8 minutes of play, 807 MB, 118 frames repeated to hold the cap. Before the card it filmed at about 3 frames a second.

## The encoder, as built

| Part | State |
|---|---|
| Motion | From the camera's equations, refined over nearby whole pairs of pixels (DESIGN 726, 732) |
| Transforms | 4 x 4 to 32 x 32, chosen block by block (DESIGN 730) |
| Loop filter | As the decoder runs it, level from the quantiser (DESIGN 731) |
| Card path | Bit-exact with Windows' decoder (DESIGN 733) |

Still to come for sharper clips at the same size: motion in eighths of a pixel (with the format's own filters), the coding odds adapted each frame, the directional intra modes in whole frames, and choices made by their true cost. The card's motion is simpler than the processor's: on the busiest frames a change frame is about a quarter larger at the same quality.

## The README videos

Five 30-second cuts of the 16:55 take, each under 10 MB, cut where the clip's equations mark a landmark and starting and ending in motion (DESIGN 735, 736): across the universe, into the black hole, planetfall, into the atom, out across the universe. They are GitHub's own uploads (players with full screen); the originals are in `docs/release/universe/media` (Universe: `docs/media`). They were coded again from the filmed clip, a copy of a copy, at the Half size it was filmed at; a fresh take at Full, or the cuts filmed straight from the equations, would be sharper.

## Minor bugs to find and pin point

| What | Where it stands |
|---|---|
| The README links matched to their cuts by name order | Check each caption against its video on GitHub; swap any that are crossed |
| The GitHub uploads seen by strangers | Check the README in a private window; if blank, post the issue they were dropped into |
| Clip size is set to Half in the settings (`clip-down = 2`) | Set Full (start page or View > Clip size) to film at 4K |
| A GPU hang after about 12 minutes of filming at 4K (DESIGN 722) | Not seen since the card path; watch for it on a long take at Full |
| The back-out from the quark (DESIGN 729) | Built: the held atom's height no longer adds the ground's; waits on a look at the pull-out through the atom, crystal and grain |
| The tour caption in the lower bar (DESIGN 727) | Built; waits on a look |
| A clip finished on its own thread when the tour ends (DESIGN 728) | Worked in the 16:55 run (saved whole, log clean) |
| A whole frame (one in sixty) takes 130 to 150 ms on the card | A small hitch every two seconds while filming; worth a look if it shows |

## Ship routine

Build, commit on `feature/planet-life`, merge to `develop` then `main`, push `origin` and `github`, `universe-sync.cmd`, commit and push Universe, `release.cmd` for both, upload the releases to GitHub and to Forgejo (`build/work/fj.py`). Work files live in `build/work` (ignored by git), never on the Desktop.
