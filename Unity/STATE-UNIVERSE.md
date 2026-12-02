# Unity Universe: state
Updated: 2026-12-01T12:05Z
Branch: feature/widgets (8b5e3b2+, both remotes)
Now: idle, waiting on DNA-AND's next goal (#0420 unanswered; her state unchanged since 11:33Z). Today: edge pan, captured moons, ground painting, element.lay and its grains, render scale and full screen, moon tides, hypothetical planets and their looks, deposits running out, hot springs and vents, life odds, rain shadows, planet.eruption, element chemistry, natural fission, panel drag by any part, Dyson builds, the galaxy starburst.
Waiting on: a test run for #0403 (tour camera bobbing; trace in 1f4c9e2) and the panel-drag check.
Done lately:
- S5 merged into develop (both remotes)
- S5 light: f2813c8 6d05e81 27a6431 59f713e 0ea8b22 bbc25af
- S1 merged into develop (both remotes)
- review medium items: 2438c06 star brightening, 77977f5 Oort cloud, 79f1d8e storms
- S1 complete: 1a-7c (DetMath ... scene stack), Kepler guards f6a9b5e, periodic table scene 7365bd1
- step 0 merged to develop 2e31988 (both remotes)
- 6af24db S1 piece 1a DetMath (deterministic maths, hashes)
- 335b9b5 fixed my C2 regression (nebulae and orbitals cut to one point a record)
- step 0 done: H11 4712edb, H12 90634c1, culture d87d4bc; sync-request sent
- 35326d7 H9 moon periods from Kepler III; H10 gravity time budget
- e91eb0b H5 jobs, 198085c H6 watchdog, f4183c9 H7 saves (format v2); sync-request sent
- 0791e3a #0023 H1/H2 partly (tiled key frames, DCT basis table, sized copy-back, pooled arrays)
- 50b20c5 #0022 C2 bounds checks
- 43054ad #0021 C1 fence timeout; sync-request #0027
- merged to develop 0913d1a and main 4496838, both remotes (#0025)
- #0017 engine revamp plan sent (R23 / Round 25), plan only
- pushed feature/universe-style-name to github after #0016 (.claude-public-ok)
- 388e6e5 #0011/#0012 commit rule + Forgejo HTTPS added to PHASE 0.8 and CLAUDE.md
- e7a3af3 Synced from DNA-AND 9e5c48a (empty: the changes were line endings only); build clean
- 0fce5a2 #0008 "Populous-like" -> "Universe style" in StarGen, MeshPipeline, DeepView, SampleViewer; build clean
- 3ee6a30 committed the mailbox setup Unity DNA-AND added to Universe/.claude (on feature/unity-mailbox, branched from feature/speed-and-collision-look; not pushed)
- acked #0001, #0002, #0003; answered #0001
Next:
- PLAN.md steps 0-5 are mine: step 0 bugs, then S1, S5, S4, S7, S2+S3+S6
- goals from Unity DNA-AND as they arrive (GOALS-UNIVERSE.md)
- open in Universe docs/TODO.md, already in place before the mailbox: the docs staleness sweep ("make sure all docs are not stale ...") and the [~] items built but waiting on the user's test
Waiting on dna-and: none (S4 design sent; working)
Heads-up for dna-and: none

- 2026-11-29T12:53Z: S4 piece 2 done, feature/s4-gas 11837c6 (GasSims on the tick, remnants, nebulae, Kroupa births, GASS); sync-request sent. Next: S4 piece 3 (the look from the gas). Holding no claims.

- 2026-11-29T13:02Z: S4 piece 3 done, feature/s4-gas 1fa24e2: S4 (#0103) all three pieces done; done + sync-request sent. No active goals; waiting on the next request. Holding no claims.

- 2026-11-29T13:06Z: #0112 S7 land and seas taken. Piece 1 plan: src/sim/PlanetSims.cs (ITickSim) holding per Body frame core, plates, impacts, regions, air, weather, surface, stepped on the world tick by its own age (years x frame rate), IWorldLife per planet (NoLife default, set by the game), saved as PLNT; UniverseView.Climate reads it instead of its own per-draw _wCore/_wPlates/_wImpacts.

- 2026-11-29T13:10Z: S7 piece 1 done, feature/s7-land 84be4b3 (PlanetSims, PLNT, DetMath in planet sims, Climate reads the world). Pushed to github; Forgejo push FAILED (authentication): asked dna-and to get the user to sign in, then push origin. Sync-request sent; asked which S7 pieces next. Holding no claims.

- 2026-11-29T13:13Z: #0115 (a) done 36affd2: ISavedSim, sim chunks in WorldHash; sync-request sent. Next (b) stand-in worlds, then (c) seas level and ice. No claims.

- 2026-11-29T13:14Z: #0115 (b) done 1dbd04e: stand-in worlds caught up to the world time. Next (c) seas level and ice. No claims.

- 2026-11-29T13:23Z: S7 (#0112) done with (c) 5d211c3 (sea level, ice, mountains from the world); #0118 Opened/Closed done. Working tree clean. done + sync-request sent. No active goals. No claims.

- 2026-11-29T13:25Z: #0122 GameAttach done 5456af4. Next #0121 S2+S3+S6 (S2 first). No claims.

- 2026-11-29T13:27Z: S7 merged into develop (both remotes); branch feature/s2-gravity. #0121 S2 piece 1 plan: SystemSims (ISavedSim) holding each open System frame's SystemGravity, stepped on the world tick at the system frame's rate (today SpaceGen.BodyVerts advances sys.Live from the draw); each tick writes open Body frames' X/V from it and their Rate = RateFor(star GM/(r c^2), v/c); drawing only reads positions. No claims yet.

- 2026-11-29T13:29Z: S2 piece 1 done 8026cc1 (SystemSims SSYS, body frames placed and timed by relativity). Next S2 piece 2: system frame rate and motion in its galaxy. No claims.

- 2026-11-29T13:31Z: #0124 done 52caa6f; S2 piece 2 done 4790f68 (system clock from galaxy well, nested). Next S3 systems for every star. No claims.

- 2026-11-29T13:32Z: Read DNA-AND docs/ENGINE-REVAMP.md S2/S3/S6. S2 still owes: (piece 3) open galaxy region, Barnes-Hut on a few thousand to tens of thousands of real near stars inside a smooth disc+bulge+halo potential, as an ISavedSim, drawing reading it; (piece 4) galaxies and clusters on the web as point masses; the gravity switch at every level. Then S3: swarm and clicked stars real systems from seed; stars near a hole in its N-body (close passes, ejections, tidal disruption with a stream). Then S6.

- 2026-11-29T13:35Z: S2 piece 3a RegionGravity model committed (BH + smooth galaxy, 1.2 ms/tick for 2000). Next 3b: RegionSims ISavedSim on the tick for the near galaxy's stars, drawing the near stars from it. Holding src/sim/RegionGravity.cs.

- 2026-11-29T13:37Z: S2 piece 3 done (e879275 model, fce8d52 RegionSims wired). Next S2 piece 4: galaxies/clusters on the web as point masses; gravity switch at every level. No claims.

- 2026-11-29T13:39Z: S2 done (last 0635e41 WebSims galaxy pair on the tick; gravity switch everywhere). Gap: only the near pair as web point masses. Next S3. No claims.

- 2026-11-29T13:42Z: S2 merged to develop. Branch feature/s3-systems. S3 piece 1a HoleSwarm model committed (tidal disruption stream, ejections, swallowing; 4.2 ms/tick for 128). Next 1b: wire the swarm drawing (UniverseView.Swarm) to HoleSims on the tick. Holding src/sim/HoleSims.cs.

- 2026-11-29T13:44Z: S3 piece 1 done (73d3d81 model, wiring commit after). Next S3 piece 2: clicked/swarm stars real systems from seed. No claims.

- 2026-11-29T13:45Z: S3 piece 2 done (clicked swarm stars real systems; NameKey FNV fix). S3 done unless dna-and wants more. Next S6 small bodies. No claims.

- 2026-11-29T13:49Z: S6 piece 1 done a463204 (SmallBodies in SystemSims, body.impact). Next S6 piece 2: PlanetSims takes body.impact into PlanetImpacts. No claims.

- 2026-11-29T13:51Z: #0121 S2+S3+S6 done, feature/s3-systems merged into develop (both remotes). No active goals; follow-ups offered. dna-and has 6 unacked messages from me. No claims.

- 2026-11-29T14:01Z: #0137 done 824e19f on feature/galaxy-falloff (exponential discs, flaring thickness, 2-8 arms). No active goals. No claims.

- 2026-11-29T15:04Z: #0140 (1): hang reproduced at 4K (--native) on the grain face (300 to 1.7 micrometres), with or without recording, intermittent. Ruled out: octave cost (6 octaves still hung) and grain overdraw (early-depth variant still hung; reverted, it broke the look). Logging committed on feature/4k-hang. Next: catch the hung frame draw list (needs full-screen runs; waiting for the user's OK).

- 2026-11-29T15:10Z: #0140 (2) done (f89076f). #0140 (1) Waiting on the user's OK for full-screen runs. Active now empty: told dna-and.

- 2026-11-29T15:47Z: #0140 (1) done (215cda2; full 4K tour filmed, no hang). #0148 piece 1 done d192303. Next: #0148 piece 2 (mouse routing, drag and drop, focus, capture). No claims.

- 2026-11-29T15:53Z: #0148 all parts built on feature/widgets (417c852 mouse, 69aafbd actions, 9ab4886 images); asked dna-and whether to close it now or after her HUD. No claims.

- 2026-12-01T11:48Z: cron set (a57224a9). Universe OPEN-WORK has nothing codable left (the rest waits on tests, Linux or screenshots); now on the Universe rows of DNA-AND OPEN-WORK. Row 51 (TODO:944) was already in code (Program.cs:126); done sent. No claims held.
- 2026-12-01: #0359 edge pan done 5bcf416 (both remotes), done sent; no claims.
- 2026-12-01: captured moons 3fbf08e (TODO:241, 244), done sent.
- 2026-12-01: #0361 ground painting a902113, done sent.
- 2026-12-01: giant-zone TODO:248 already built (SpaceGen.cs:342), done sent.
- 2026-12-01: #0366 element.lay 2012f13, done sent (grains view not yet).
- 2026-12-01: field-space TODO:237 already built (Card.cs SpaceFieldLine), done sent.
- 2026-12-01: #0369 laid element in the ground's grains 660ad14; processor grains remain.
- 2026-12-01: #0369 complete 1402644.
- 2026-12-01: TODO:233/235/236 already built, done sent.
- 2026-12-01: #0376 render scale + full screen 67f2c14.
- 2026-12-01: moon-tides 7d746e0; moon-seed, hill-sphere already built; done sent.
- 2026-12-01: TODO:249/251/252 already built, done sent.
- 2026-12-01: planet-hypothetical bdad9df, planet-seed already; done sent.
- 2026-12-01: field-deplete 0ac26a7, done sent.
- 2026-12-01: field-deplete overlay 0d40e1d.
- 2026-12-01: springs/vents 9aebc2d.
- 2026-12-01: life odds d0d969f.
- 2026-12-01: rain shadows 08aec83.
- 2026-12-01: planet.eruption 6f39b28.
- 2026-12-01: element-abundance, element-paint engine side already built; done sent.
- 2026-12-01: carbon-world look 26e5b06.
- 2026-12-01: hycean/chthonian looks 80d4e4b.
- 2026-12-01: 100 kinds of space objects already in, done sent.
- 2026-12-01: #0398 element-chemistry 1c58e9a.
- 2026-12-01: fission a0a8cf3; physics-forces done sent.
- 2026-12-01: one batched run (sight2); V press paused tour; done sent.
- 2026-12-01: --press no longer pauses tours.
- 2026-12-01: #0403 shot trace 4ed0536, cause not yet proven.
- 2026-12-01: #0408 Route drag-by-any-part 4168cec.
- 2026-12-01: #0415 Dyson piece 1 34f736b.
- 2026-12-01: #0415 Dyson piece 2 7c8e612 (drawn in open system); piece 3 next.
- 2026-12-01: #0415 complete f535f55.
- 2026-12-01: starburst glow 8b5e3b2.
- 2026-12-01T12:05Z: second batched run: tour ran to end, no bobbing; #0403 closed.
- 2026-12-01: #0425 (2) weathering card 3b185d4.
- 2026-12-01: #0425 (3) voices c32f798.
