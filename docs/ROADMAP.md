# ROADMAP — Major Task List (High-Level Phases / Milestones)

**Tier 1 of 3 — the MAJOR task list.** Holds the high-level phases / milestones that span multiple sessions or multiple PRs. Each major item breaks down into MINOR tasks in `docs/TODO.md`, which break down further into DECOMPOSED tasks in `docs/DECOMPOSED.md`.

YOLO mode reads all three tiers on activation. The cascade rule: complete the current decomposed task → next decomposed task in the same minor → if minor is done, next minor in the same major → if major is done, surface a milestone-boundary check-in to the user → start next major unless user stops.

Status markers (same scheme as TODO.md):
- `[ ]` pending
- `[~]` in_progress
- `[x]` complete (move to FINALIZED.md immediately, never leave here)

LAW #0 reminder: every milestone description preserves the user's verbatim words.

**Three-tier cascade:** ROADMAP.md (major, this file) → TODO.md (minor) → DECOMPOSED.md (decomposed). YOLO mode reads all three and works the cascade — see `.claude/commands/yolo.md` and `.claude/WORKFLOW.md §YOLO MODE`.


---

## The two projects

One codebase, two projects, each its own name, repos and releases ("make sure each project is properly named and there is no over lap"). Every stage below is DNA-AND's; the Universe program is what the universe stages (R3 to R6, R16 to R20) ship on their own.

| | DNA-AND | Universe |
|---|---|---|
| **What it is** | "a full 3-d world game where u start on a random procedurally generated full massive wolrd with everything(when i say everything i fucking mean everything) that a wrold has on it like earth ... a game where u build life and we have a fully dynamic ggenology with microbes and viruses and plants and animals and insects and intelliegents life and civilizastion and space expansion to dysonsphere all with dynmaic play and genology and genome of all creatures liveing and even viruses ... like a simulation but with god mode" | "the program into its own repo with everything needed to build the universe only ... the full universe we have sdo anyone can use it and build with it" / "this is a tool menat to be stolen and used for any number of projects of any types wehere a universe is needed" |
| **What it entails** | Everything in this file: the engine (R1 to R4), the universe and the planet (R5, R6), genomes and life (R7, R8), civilization (R9), space (R10), god mode and souls (R11), time (R12), the shell (R13), multiplayer (R14), the leaderboard and Genebank (R15), shipping (R16), the docs (R17) | The universe alone: "noting this is just the univerese without game play or ui or features yet". One camera from the cosmic web and the supermassive black holes down to the quarks, every body and its make-up, the four forces, the living planet without life, the tour, the templates, the toolkit docs (R3 to R6, R16 to R20 as built; R21 below for what is still its own to come) |
| **Where it lives** | git.unityailab.com/GFourteen/DNA-AND and github.com/Unity-Lab-AI/DNA-AND; 0.1.0 is "the universe preview" of the game | git.unityailab.com/GFourteen/Universe and github.com/Unity-Lab-AI/Universe; 0.1.0; made from here by `universe-sync.cmd` ("none of the life and project stuff") |
| **Its docs** | Everything here (DESIGN, this roadmap, TODO, FINALIZED, the laws, the builder wiki) and the player wiki | Its public pages (the readme, the guide, the technical guide, the comparison, the Linux page, the credits and the in-game pages, kept in `docs/release/` here and synced), and its own workflow files in its own tree: `Universe/.claude/` (the same template), `Universe/docs/DESIGN.md`, `ROADMAP.md` (U1 to U12), `TODO.md`, `FINALIZED.md`, `DECOMPOSED.md`, `WORK-LAWS.md` and `Universe/wiki/`; no DNA-AND in its public pages |
| **Life** | Grows here, on the universe, from the first spark (R7 to R15) | None, ever: "then life on the worlds, and the larger game the lab builds on this universe" is DNA-AND's |

---

## In progress

- **R17 — Docs**: the full docs set is written. What's left is keeping it current as the game gets built (see `docs/TODO.md`).
- **R18 — Every body with its real make-up**: a star's layers down to its core left (below).
- **R21 — The Universe program's own road**: what is still to come for the program on its own (below).

---

## Pending

Every stage quotes the creator's words (see `docs/DESIGN.md` for the full record). Order goes top to bottom: each stage needs the ones above it. All of the creator's questions are answered (rounds 1–5 in `docs/DESIGN.md`). Nothing is blocked. **R17 (docs) is in progress**, and **R1 is next to build.**

### 🚦 Gate before code
> "topp -100 lists go only after a /superreview and/unity check that evrything ive said is proeprly done in all todo and docs everywhere as we havent done any code yet and are still do ing docs and making the work laws to use the fucking docs to write code when we do write code so todo needs work"

✅ **Passed:** both the `/super-review` and the `/unity` check. Then round 15 changed the order: **content first** (R0), then code ("Content first, then code (Suggested)"). All code follows `docs/WORK-LAWS.md`: **the docs are the spec**.

### [x] R0 — Game content (before code): sample subjects done

Produced (researched, 1,000+ entries):
  - `content/black-holes.dnat`
  - `content/cities.dnat`
  - `content/elements.dnat`
  - `content/galaxies.dnat`
  - `content/gas-giants.dnat`
  - `content/life/animals.dnat`
  - `content/life/archaea.dnat`
  - `content/life/bacteria.dnat`
  - `content/life/extinct.dnat`
  - `content/life/fungi.dnat`
  - `content/life/intelligent.dnat`
  - `content/life/plants.dnat`
  - `content/life/protists.dnat`
  - `content/life/viruses.dnat`
  - `content/moons.dnat`
  - `content/nebulas.dnat`
  - `content/physics.dnat`
  - `content/planets.dnat`
  - `content/resource-fields.dnat`
  - `content/small-bodies.dnat`
  - `content/solar-systems.dnat`
  - `content/space-tech.dnat`
  - `content/stars.dnat`

> "well i thought we needed to write the games content before we could have something to generate in the game engine"

The content the live generators work from: seeds, ranges, parts and rules, written now in our own text format (`docs/CONTENT-FORMAT.md`) and compiled to our own binary by our toolchain later. Sample subjects first, then the rest.

### [x] R1 — Build setup: C# with the compiler built into Windows
> "Use C# built into Windows"

The game is written in C# and compiled by `csc.exe`, the C# compiler that ships with Windows (.NET Framework 4.x, C# 5). Only the core runtime and Windows' own system files are used, called directly from our code. A single `build.cmd` makes `DNA-AND.exe`. The earlier self-built Helix toolchain is retired (rounds 19–20).

### [x] R2 — Talking to Windows directly (Mac and Linux later)
> "all three" / "nothing of this game runs in a html its its own system and program"

Opening a window, keyboard and mouse, sound, files, the clock, threads, network. Windows first, with no outside libraries. The only outside software allowed is Windows itself and the graphics card driver ("sure").

### [~] R3 — Engine core
The base every system sits on: math (vectors, matrices, noise, random numbers that repeat from a seed), memory handling, the "arrays" that hold billions of things, multithreading, saving data to disk.

- Real physics underneath everything: gravity, electromagnetism, and the strong and weak nuclear forces ("dont forget the forces of nature weak and nuclear forces of atoms pysics electormagnatisim magma in plantes that arte tectonic with magnic fields and shit come one wwhat about gravity and atmosphers").
- Big memory blocks reserved up front per system.
- One worker per CPU core, pulling jobs from a shared queue.
- 64-bit positions with a moving origin.
- Our own seeded random generator.
- Save files in our own versioned binary chunks.
- **S1, the deep, built (2026-11-29):** one world state with stable frame ids, the fixed tick (30 a second) with each frame's own time rate, commands and events, deterministic maths, the world hash and exact replay, saves of every sim, the life seam, the scene stack, and the game beside the world (souls, powers). See `wiki/systems/r03-engine-core.md` and `docs/ENGINE-REVAMP.md`.
> "the arrays"

### [~] R4 — AAA 3D graphics, built from scratch
> "ut will be a AAA game graphics that can do all the microbes and viruses an d gene mapings and peices for every traight and skill and evolutionary thing like breathing air to walking upright to photosynethesiis" / "3d top down world with god mode space mechanics"

Talking to the graphics card per system, lighting, shadows, water, sky, terrain, creatures, zooming from a quark up to the cosmic web of galaxies.

- Uses **Direct3D 12**, which is part of Windows.
- Also covers our own **3D image generator** and the **auto-capture tool** (a mode of the game exe) that renders every image the docs need: "we will need to design the #D genrator and botting of them".

### [x] R4.4 — Live generators (no pre-built assets)
> "and what about haveing a "crature" city" space tech" generator for everything full on like array dynamic content generation on the fly in the game so we dont pre build and assets but the games program builds them as they get living"

Every asset is built live, on the fly, from data arrays, while life evolves: creatures, plants, microbes, cities, tech, space tech, planets, stars, galaxies, resources, elements, weather and sound. Nothing ships pre-made. Spec: `wiki/systems/r04b-generators.md`.

### [x] R4.5 — Art style samples (before any final art)
> "things like ingame microbes viruses and intelligernt creature should all have samples 1,2,3 made in 3 diffeernt styles 1,2,3 for a hand ful of things in the game before we go with any one style" / "try a rimworld like and a, populous like, and a stardew like"

The live generators (R4.4) make samples of each subject, opened one set at a time. The first sets compared 3 styles (top-down, DNA-AND style, pixel). **DNA-AND style won and is locked for everything** (`docs/DESIGN.md`, item 67), so the sets that remain show that style only. Sets 1–8 are approved: galaxies, solar systems, stars, planets and gas giants, resource fields, the Dyson sphere, the elements and the microbes, and they join into one zoom from galaxies to microbes. The rest follow in the order each one depends on the one before: the kingdoms of life, intelligent creatures, cities, then stations, colonies and ships.

- **Live viewer:** our own program in its own window. Pick a subject and see its 9 samples moving and rotatable ("Live viewer, moving (Suggested)").
- **Direct3D 12** from day one ("Straight to Direct3D 12"), with our own shader-code generator.
- **Procedural:** every sample is generated from a seed ("and remember thses things are get dynamic procedural generations"). Built things follow the species that builds them: "ie insect species has insect spaceships ansd insect cities".

### [x] R5 — The universe: stars, planets, solar systems, galaxies
> "stars+planets>solar sytems> galaxys" / "obviously galaxy size to buidl dyson spheres and ingalactic war"

**Content:** `content/` galaxies, solar-systems, stars, black-holes, nebulas, small-bodies.

Random generation from a seed, at full galaxy scale, with more than one galaxy.

- 100 kinds of space objects: Oort clouds, the Kuiper belt, comets, asteroid belts, nebulas, moons, black holes and the rest. Comets and meteorites really hit planets (`docs/wiki/space-and-dyson-spheres.md`, round 16).

- Galaxy sizes: Small 100, Medium 500, Large 2,000, Massive 10,000 star systems, every one fully simulated ("Fewer, every one detailed").

### [ ] R6 — The planet: Earth and unlockable templates
> "EARTH(but other templets too you can unlock after reaching certain points on Earth." / "full massive wolrd with everything(when i say everything i fucking mean everything) that a wrold has on it like earth"

**Content:** `content/` planets, gas-giants, moons, physics, resource-fields, elements.

Ground, rock, plates, mountains, oceans, rivers, ice, air, weather, seasons, day and night, chemistry, minerals. "Everything" is the **top 100 of every category**, from `docs/LISTS.md`: real seeds each, with the rest invented live (round 14) ("do top 100 for everything..."). Entries are "real and dynamic invented combo procedurally".

- All 118 elements. Lab-made ones (93+) unlock once a civilization creates them.
- The surface is split into equal-size cells on a sphere.
- Planet interiors (core, mantle, magma), plate tectonics or a stagnant lid, a geodynamo magnetic field, and layered atmospheres that can be kept or lost.
- 100 planet templates. The first to unlock are Ocean, Desert, Ice, Jungle, Volcanic, Tidally locked and Gas-giant moon.
- On other templates, stages and ages can come in their own order.

### [ ] R7 — Real-style genomes
> "Real-style" / "genome of all creatures liveing and even viruses"

Real-style DNA that builds each body and behavior, with mutation, breeding (with or without sex), and viruses that change genes. A "gene map" showing which pieces give which trait or skill.

- DNA is stored at 2 bits per letter.

### [ ] R8 — Life: every kingdom, phylum to species
> "fully dynamic ggenology with microbes and viruses and plants and animals and insects" / "they will be like ants ais with genes that use thatev eveold or been infected with u know EVOLUTION"

**Content:** `content/` life/viruses, bacteria, archaea, protists, fungi, plants, animals, extinct, intelligent.

The full tree of life: viruses, bacteria, archaea, protists, fungi, plants and animals, each down to species (`docs/wiki/tree-of-life.md`). Each creature acts on its genes, like an ant. Crowds of the same kind are grouped by where they live ("1 worm can be 4396 worms"). Food chains, disease, extinction, new species.

- 100 stages of life (`docs/wiki/stages-of-life.md`), each with its own milestone.
- One group per cell and species. A group splits into a new species when its genes drift, and individuals appear when you zoom in.
- **Layered mini AIs:** individual → group → hive → species → galactic mind. They're selfish-gene driven, death always comes, and bigger steers smaller. A layer only appears when evolution builds it, and brainless life acts through chemistry ("and we will have to make the mini ai's that are individual, species, hive, glactic mind like typ dynamic control ai of what they are suppose to so selfish gene like all life tries to get more and do more before death but life is life death comes").
- **All things flock together:** every kind climbs the 100-step grouping ladder, and any line can reach intelligence ("and all things flock togther meaning intigenct>tirbes>villages>towns>cities wolf>pack>horde>intelligence>humanoioidwolf but more steps with all things do you get what i mean by all things").
- Mixed species can team up, tame, farm, rule or merge ("1 yes just like real life, one species can subjegate another in ever way possible this is a 18 plus game because it has all type of things form sex to killing and murder").
- The tree of life: circular family and gene trees, sortable by planet, system or galaxy, with every rank tracked to 100 ("option 1, every thing blows up to 100 ,, nutiorents, elements, species, the whoel kingdom philum class gensis species thing is all 100 tracking with the whole lengogy tree of life the circular type ones for the heretitary and the genr tree of lifee palnet or solor sytem or galaxy sortable").

### [ ] R9 — Intelligent life and civilization
> "intelligent life has technology and culture and war and tribalisze and pollitics and stuff like real life does" / "intelligent life has amazing ways of killing its self"

**Content:** `content/` cities, life/intelligent, resource-fields.

Tribes, culture, politics, wars, technology trees, and the ways civilizations can wipe themselves out.

- 100 ages in real-history order (`docs/wiki/ages-of-civilization.md`). A collapse can send a civilization back to earlier ages.
- The tech tree has 100 branches in 10 families. Each discovery needs the one before it in its family, plus links across families.
- 100 kinds of society (`docs/wiki/society.md`). 100 ways civilizations end.
- Intelligent life gradually takes over harvesting for the player, in 6 steps (`docs/wiki/tech-tree.md`).
- Life makes synthetic life from its own tech, helpful or bad or anything between (R22).

### [ ] R10 — Space expansion up to Dyson spheres
> "space expansion to dysonsphere" / "to get to other planbets intelligent life has to get there first" / "ingalactic war"

**Content:** `content/` space-tech, small-bodies, resource-fields, black-holes.

Space travel, spreading life to other planets, colonies, Dyson spheres, war across galaxies.

- Genebank genomes arrive by meteorite, from the first-life stage on.
- Worlds of every makeup: a 10 × 10 matrix of conditions, each level needing its own tech. Travel climbs a 100-step ladder from rockets to hyperdrives to intergalactic travel. Plus 100 space resources and 100 kinds of colony (mining outposts, prison colonies and more), round 16: "remebr space has all kind sof things for ort clouds to comets and merots hitting planets and astorid belts and nebulas andplanets of all makes ups with temp ranges that need different techs and inter solarystem flt hyperdrives for glaaxy to galaxty ect ect all planed out in all docs" / "resources and colinatzitions of other planets mining outsposert prison coloniers all of it".

### [ ] R11 — God mode
> "think populous form back in the day but gneological twists" / "only every nudge evrything but u get the power of god to basicly do everything peopel attribute god doing." / "no direct edit besids using powers to influence things to happen" / "points are amount of life in your galaxie(S!)"

Powers that help or hurt life, unlocked over time with points. Gene powers unlocked later have good or bad outcomes. Life starts from your first action. "THIS IS NOT A MOBILE CLICKER".

- 100 powers (`docs/POWERS.md`, approved: "Use them as is").
- Paid in **Souls** ("Souls"). Cost = tier × area × strength, with 100 tiers (T1–T100, ranked weakest to strongest). No cooldowns or timers (LAW 17): "new law, no timers in game, i hate them and they just wast time its consective advadncment not timers".
- 100 unlock points: the 100 stages of life. Every power unlocks at exactly one stage, and the 5 starters at stage 1.
- Harvesting is slow and scares intelligent life if they see it. Disasters that kill many give lots of souls ("a volcano kicking off a city will make lots of souls"). Only natural death feeds a god (old age, the food chain, sickness, disasters, reaping): "reeping ur life is a big part of the game/simulation". Murder (a thinking killer, intelligent or synthetic) pays nothing (DESIGN Round 24).
- **The one rule, read right:** your powers affect life, they never control it ("that rulle is a mis read you can effect life with your powers i just meant u cant tell them what to do liek with controlling them they do their own thing"). Every power has varied effects: a rain shower waters summer crops, and too many flood them.
- **Dark Harvest** (now the machine-loving god's path, DESIGN Round 24): 100 cruel methods (madness, plague, war, cruel laws, sacrifice, slavery, environment, gene weapons, machines, world grinders), each gated by age and matrixed by era ("i dont think you properly build the systems in for having the intelligencences harvets life for you in the most exteme 18 plus ways from driving animals mad, or probing viruses to kill better, or influsing politice to out law abortion and decrimalize rape...ect ect etc these are just a small amoutn of examples and needes the proper 100 treatment matrixed throught the full game and docs").
- Starting toolkit: lightning, heat (fire), cold, water, spark of life, add genes, and add elements from the full periodic table.

### [ ] R12 — Time: pause, speed, milestones
> "time and pasue all balances to run like reall time scales and can back off on the speed once certain mile stones are met like walking or fire making or agriculture or space age or dyson sphere" / "a full game should take about 4-6 hours to get a civ to space"

Milestones for every stage of life. Balance so a game reaches space in about 4 to 6 hours.

- Pause plus 5 speeds: 1×, 10×, 100×, 1,000× and max.
- 100 milestones per stage (10,000 in all), built from the top-100 lists ("Built from the 100 lists"). Only each stage's headline milestone drops time to 1× and plays a cinematic ("Only each stage's big one (Suggested)"). The cinematic can be turned off.
- Each stage has its own years-per-second.

### [ ] R13 — Game shell: menus, wiki, settings, saving
> "yeas a normal game landing a nd wiki of everything setting quit."

Main screen, an in-game wiki of everything in the game, settings, quit, save and load.

- Main menu: New World, Continue/Load, Multiplayer, Genebank + Leaderboard, Wiki, Settings, Credits, Quit ("all of the above and wiki and settings, i already told you this and credits").
- Autosave every 10 minutes and at every headline milestone. Unlimited slots.
- Settings groups: Graphics, Sound, Controls, Gameplay, Online, Accessibility.
- **A non-intrusive HUD:** a slim header (settings, wiki, souls, counters, time), a build-your-own WoW-style action bar, click-to-open and drag-to-move panels, an element tree, and painter brushes whose sizes unlock as life spreads (round 18, `docs/wiki/hud.md`).
- The in-game wiki reads the same pages as `docs/wiki/`.
- Open-ended: "open ended till u resarts to get a new world and galaxy".

### [ ] R14 — Single player, co-op and multiplayer
> "single/coop/multi player see each others cursors all working to one goal."

Players share one world and see each other's cursors. Built on our own networking code.

- One player's computer hosts ("yes").
- The host shares a join code. Up to 8 players.
- Our own reliable messaging over UDP.

### [ ] R15 — Leaderboard and Genebank
> "have everyoner that plays attribute to the leader boards and be listed in the Genebank with maybe the top three or so being able to uplaod a genome" / "https://jsonbin.io/app/dashboard" / "no its added to the oceans or land via meteorite" / "combination of all of them."

Scores stored on jsonbin. The top players upload a genome, and other players can bring it into their world by meteorite.

- Score = life in your galaxy + life harvested ("life in your galaxy and life \"havested\"").
- jsonbin is the only outside service, behind a swappable **side car**: its own small program on the same computer ("lets keep it as a side car so if needed we can pop something else in there.").
- Our own TLS 1.3 secure connection, written from scratch.
- The Genebank top three is locked in weekly ("Genome of the Week").

### [x] R16 — Shipping the Windows exe (Mac and Linux later; on Linux now through Wine, with `linux/run.sh` in the zip and `docs/release/UNIVERSE-LINUX.md`)
> "once we build the exe like the past project like gladiator"

A finished Windows program, built entirely with our own tools.

- Our own `DNA-AND-Setup.exe` installer, posted on release pages on both git.unityailab.com and GitHub ("should be a release page on both with link to it in the readme first thing").
- Uninstall keeps saves and asks whether to delete them.

### [~] R17 — Docs, wiki, how-to, setup, readmes
> "the todo needs made and all the docs and wikis and how to and setup and readmes"

Kept up to date alongside every stage above.

> "okay we need to write all the wikis and docs and readmes for the entire project in full to complete final endgame and play through completely in full no text wealls easy and fun to read beautifully written and well designed and formated with tool tips and everything like a AAA game using all the icons and images of the game in the docs with links and relseas link at top of readme and everything as if the game was full and complete wee will make everything but the geam itself yet"

The full set is written: the player wiki, the builder wiki, setup, the build guide and the README. Public docs carry no work notes (WORK-LAWS LAW 15). Still open: filling the 55 image slots (needs R4), and keeping every page true as real code lands.

---

### [~] R18 — Every body landed on and zoomed into, with its real make-up
> "ie i should be able to find a gold astroid or nickle being most common ect ect and zoom infinated on any body or abject" / "stars shoiuld be mostly hydrogen till getting to it heavey m,etal cores ect ect"

Every body a place to land and zoom into without end, as worlds already are, with its real make-up from a template: asteroids by class (stony, carbonaceous, metal of iron and nickel with gold and platinum in their real traces), comets' ice and dust, moons' regolith, stars mostly hydrogen and helium down through their layers to the heavier elements at the core, neutron stars, the gas of nebulas. DESIGN 486. Status 2026-11-07: the small bodies (asteroids by class with their real traces, comets, Kuiper bodies, rogue planets), the stars' surface make-up and plasma, and the neutron star's crust are built (DESIGN 546); left: a star's layers down through to the heavier elements at its core.

### [x] R19 — Black holes: the shadow by the law, the disc bent by the hole, the fall to the singularity down the gravity well
> "black holes tho will be a special case to fall into event horzon in pitch black till u get to the singularity of near infinate quarks in one smallest space singularity" / "FUCK LOOK UP A BALCK HOLE GRAVITY WELL AND WHAT IT LOOKS LIKE"

Every hole's shadow black at the size the law gives from where you stand; the disc a thin sheet, its far side arched over the shadow, its captured light bent round the shadow's edge, lopsided by its beaming; a supermassive feeder tearing several stars at once; the approach down to the horizon with the disc all round; the fall through it, black, the gravity well round you as a grid from the metric (Flamm's surface outside the throat, its inner surface to the point), in looking back at the horizon's ring, the view turning over on the way down; the escape speed, your own time left and the tide on the card; the singularity at the quarks' size. Built 2026-11-07 (DESIGN 547, 548, 553, 554, 555, 557, 558, 559, 560; the fall as travel on the law's own clock, the funnel to the point and the cards in the dive, 562 to 568). Status note of R18 below: the make-up of the small bodies, the stars' surfaces and the neutron star's crust came with it (DESIGN 546); what is left of R18 is a star's layers down to its core.

### [x] R20 — Supernovae: every galaxy's own, of every real kind, with what they leave
> "and what about super novas and nurton star creation and black hole creations and shit should super novas be very bright seen far away like 100s of time brighter than stars, check the math do the research , make it happen" / "like solar systems should be wiped out if a super nova"

Every galaxy's supernovae from its seed and the clock (content/physics.dnat, researched rates and light curves): six kinds in every stage, each as bright as physics says from where you stand, the fireball at its real size in the colour of its heat, the shells seen only from near in the real colours of their gas, the neutron star, black hole or magnetar born at the middle, the star that died gone with its worlds, its neighbours scorched; the tour's flyby. Built 2026-11-07 (DESIGN 550, 553, 557).

### [~] R21 — The Universe program's own road: what is still to come for the program on its own
> "noting this is just the univerese without game play or ui or features yet" / "this is a tool menat to be stolen and used for any number of projects of any types wehere a universe is needed"

Everything the Universe program still owes on its own, apart from the game. Each item keeps the creator's words from its TODO line; the public side of this list is "Still to come" in `docs/release/UNIVERSE-README.md`.

- A star's layers down through to the heavier elements at its core (R18's remainder): "stars shoiuld be mostly hydrogen till getting to it heavey m,etal cores ect ect"
- Gravity as a live force: orbits shaped moment by moment (built for the open system in Set 3 of the 2026-11-10 super-review, src/gen/SystemGravity.cs; the small bodies and far systems still on Kepler's law), and the gravity switch: "as i dont thinkg galxies are acutally being held togetther buy the laws of nature. like if i has a setting to turn off all gravity.. would stars explode pressures of all bodies zero and every body move to straight line travel... right?" (DESIGN 519)
- The rest of relativity: length contraction, redshift, frame dragging
- Decay happening before your eyes (today each nucleus says how it would decay), and the fields particles are waves in
- Light rendered truly below its wavelength: "later when ther is color properly do it"
- The waveform carrying every field, from the cosmic web to the microbes (gas and star fields, the ground itself, clouds, stars' surfaces): R4.6
- Native Linux and Mac builds (Vulkan, their own windowing, a C# runtime there); today Linux runs it through Wine with the script in the zip, and that path still waits on a Linux desktop's report: "okay well make sure that path is real"
- Screens of the landing page, the installer and the document viewer in the readmes: "and we will need screen shots of like the docs viewer and install requirments and installer posints but not alot of screen shots just the main things" / "and landing page"
- The readme's clip from a take the creator approves, and the social images from it

### [ ] R22 — Synthetic life, and god, life and synthetic life fighting for control
> "the addition we need to add to is that life eventual makes artificial lifein therei advancement sometimes its helpul some times they are bad sometimes they go on biological wiping sprees until stopped by the life more powerful thats intelligent or the help of the player(gods)" / "goes in with the whole god life and synthetic life fighting for control"

**Owner:** Unity DNA-AND (the game). The full decisions are in DESIGN Round 24.

- **It comes from their own tech:** any intelligent species can make it once its tech reaches computing, robotics and AI. It's never guaranteed, and each kind is built in its makers' image.
- **Its own mini AIs**, with morphing, procedurally generated goals and wants: from benevolent (helps life fight the bad ones) to the most extreme (wipe out all life, not just its makers).
- **Assimilation:** of other machines, living bodies (cyborgs), worlds and stars, and its makers' knowledge, resources and tech.
- **It spreads like intelligent life:** Dyson spheres, killing machines, expanding control. With tech it gets things like god powers, but it obeys physics and has no omnipresence.
- **Orphans:** benevolent AI is tied to its makers, but it can be marooned or orphaned (a major node lost in battle) and take on its own goals, propagate its creators, or be assimilated. Every isolated thing tries to propagate: "be fruitful".
- **Conquest:** each side has its own tech lines. Conquering gives techs by what was conquered (a synthetic home world, an orb, a cube, nanobots), and conquered machines become a resource for life.
- **Strengths and weaknesses** for each side, tailored through the whole game (the DESIGN Round 24 table). Each side has an optimal range, with conditions outside it bad up to the point of death, and enough tech lets either live anywhere.
- **God's bane:** synthetic life kills life, and murder pays no souls. Advanced machines sense and resist powers.
- **The machine-loving god:** fed by power from their stars. The Dark Harvest is that god's path, and its open-ended endgame is organics ground for iron and calcium.
- **Choosing a side:** in multiplayer, everyone is in the host's seed universe. Imbalances between life and synthetic life are moments when every player chooses a side, rivals in one galaxy.
- **Four new top-100 lists** (top level only, the 100 rule): kinds of synthetic life, machine goals and wants, machine god powers, synthetic tech lines.
- **Universe side:** none. The sterile universe has no life and no machines. The physics the machines obey (power, matter, radiation, vacuum, heat) is already the engine's.

### [ ] R23 — The visual upgrade: National Geographic, not blocks (planned, no work yet)
> "we also will be needing to do visual upgrades to the Universe as currently its kinda mine crafty looking when it needs to look more like nation geographic space photos so maybe a engine and effects vidsual upgfrades and all that stuff we would need to do need to be planned out by you*no work starting yet) use ask me question for all of this."

Scope: "everything but vegitation and life thats god's job to start that off". It's split so no one steps on toes ("Both, split by area"), and it's all built from scratch, from our own work.

**Unity Universe (the sterile physical engine; both programs get it through the sync):**
- **Space:** stars as real point-spread (a core, a halo, spikes only where a lens makes them); nebulae with depth, dust that hides and reddens, and lit edges; galaxies with dust lanes and star-forming knots. Exposure and colour as long-exposure plates are taken.
- **Planets from orbit:** atmospheric scattering (blue limb, red terminator), clouds with depth and shadow, ocean sun glint, ice and desert, the night side, and auroras.
- **The ground:** no blocks. Smooth terrain shaped by erosion, with rock, sand, ice, lava, water and sky at walking scale (no vegetation or life).
- **Camera and effects:** physical exposure, bloom, lens flare, depth of field, motion blur, grain, and colour as a real photograph.

**Unity DNA-AND (the game's own looks):** life and DNA, synthetic life and machines, cities and Dyson builds, and the look of every god power.

**Answered (DESIGN Round 25):** it's an engine revamp first: "the pysice and laws of naturee actually efficving matter not just drawn gas cloauds that never move and stars swirling ouround black holes that have nor solar system to them and commets and asteriods that are jsut all the same and gravity isnt real and the levels and cordinate system from everything down to atoms all needs solves for the laws and gravity and physics to really work". The look comes from the physics (starburst, glare, fog, weather, smoke, fire, heat, star plasma, fusion and fission), "30 fps is fine", and it stays "tiny and small", with no supercomputer. **The plan:** [docs/ENGINE-REVAMP.md](ENGINE-REVAMP.md), by Unity Universe. **S1, S5, S4 and S7 done** (2026-11-29), and life rides on each open world (LifeSims); **S2 + S3 + S6 (the lights of the heavens in their courses) next**, in creation's order. Seven stages, each shipping on its own at 30 fps: S1 one world state and one coordinate system, S2 gravity everywhere by scale, S3 systems for every star, S4 gas that moves, S5 stars that burn, S6 small bodies of their own, S7 worlds that run on it. The look rides along with each stage. Fine near the camera, statistical but lawful far away. Its six open questions go to the creator.

### [ ] R24 — The UI and information design: fitting the whole universe on one screen (planned, no work yet)
> "where you handle the dna and stuff like ui and design of how we are going to fit somemuch information  from cordinalt locations in spoace and of atoms down to god lists and soul counts whats all thetemplet style dynamice prodcedurally way we are going to do EVERYTHING ALL ON OUR OWN FROM SCRATCH NOT USING ANY ONES ELSE WROK AS THE RULES AND LAWS STATE"

**Owner:** Unity DNA-AND. Shared with Unity Universe where the engine's own views show it (coordinates, scale, the bars).

- One template system for every list, panel and view, dynamic and procedural. The top-100 lists (life, synthetic life, powers, ages, tech) are all drawn by the same templates.
- What has to fit: where you are (coordinates and scale, from the cosmic web down to the atom), what you're looking at, the god's lists (powers, nudges, both currencies: souls and power from their stars), counters (life, harvested, score), time, the imbalance moments and the sides, and the other players.
- **Answered (DESIGN Round 25):** "fully customizable and moiveabr hotbars and tool bars to weher u have like a journal like wikei wher u can drag out powers and tool alike widgets and buttons to use as u please all toggleable on off with click like and draggable and setting for all kind of things like transpacny placemet templets saves of layouts". Still open: how the sides and the other gods show in multiplayer.

## TOMBSTONES

_(none)_

---

## How major milestones get added

Major milestones are added in any of these situations:

1. **User explicitly says one** — "the next big thing is X" / "I want to ship Y by Friday" / "make Z the goal" — add verbatim per LAW #0
2. **Sprint planning or roadmap session** — when planning multiple weeks/months of work, each major chunk becomes a milestone here
3. **YOLO mode reads existing minor tasks and identifies a clustering** — Unity may propose a major milestone if she sees several minor tasks that share a coherent goal; she proposes it and waits for user confirmation before adding it here

NEVER auto-add major milestones without user awareness. The MAJOR tier is the user-visible roadmap; surprise items break the contract.

## How major milestones get closed

When a major milestone's last minor task moves to FINALIZED:
1. Append a `## Milestone closed: <name> — <date>` block to FINALIZED.md with the full milestone summary (every minor task it contained + every decomposed task under those minors + the final test plan)
2. Flip the status here to `[x]`
3. Move the milestone block to a `## Closed milestones` section at the bottom (NEVER delete — same rule as TODO/FINALIZED ledger integrity)
4. If YOLO is active, surface a milestone-boundary check-in to the user before starting the next milestone — do NOT auto-continue past a major milestone boundary
