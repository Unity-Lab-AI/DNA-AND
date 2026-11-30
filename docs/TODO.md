# TODO — Minor Task List (Active Tasks)

**Tier 2 of 3** — the MINOR task list. Holds active tasks (pending + in_progress) at the day-to-day work grain. Each minor task lives under a major milestone in `docs/ROADMAP.md` and decomposes further into entries in `docs/DECOMPOSED.md` when YOLO mode picks it up.

Completed tasks move to `docs/FINALIZED.md` per `.claude/CONSTRAINTS.md §FINALIZED BEFORE DELETE`. Never delete a task description; only flip status (LAW: NEVER DELETE TODO INFO).

Status markers:
- `[ ]` pending
- `[~]` in_progress
- `[x]` complete (move to FINALIZED.md immediately, never leave here)

LAW #0 reminder: every task description preserves the user's verbatim words.

⚖️ **Work laws:** every task is built from its **Spec:** pages, per `docs/WORK-LAWS.md`. If a spec is missing a detail, ask the creator first (LAW 3).

**Three-tier cascade:** ROADMAP.md (major) → TODO.md (minor, this file) → DECOMPOSED.md (decomposed). YOLO mode reads all three and works the cascade — see `.claude/commands/yolo.md` and `.claude/WORKFLOW.md §YOLO MODE`.


---

## In progress

### R17 — Docs
- [~] Write all wikis, docs and readmes as if the game were complete: "okay we need to write all the wikis and docs and readmes for the entire project in full to complete final endgame and play through completely in full no text wealls easy and fun to read beautifully written and well designed and formated with tool tips and everything like a AAA game using all the icons and images of the game in the docs with links and relseas link at top of readme and everything as if the game was full and complete wee will make everything but the geam itself yet"
  - ✅ Written: README, player wiki (`docs/wiki/`, 35 pages), builder wiki (`wiki/`), `docs/SETUP.md`, `docs/HOW-TO-BUILD.md`, `docs/img/README.md`, `docs/WORK-LAWS.md`.
  - ✅ All 47 open questions decided and applied (`docs/DESIGN.md` round 5).
  - ⏳ Left: fill the 55 image slots once R4's 3D generator and capture tool exist.

---

## Pending

### 🚦 Gate: before the top-100 lists and before any code
> "topp -100 lists go only after a /superreview and/unity check that evrything ive said is proeprly done in all todo and docs everywhere as we havent done any code yet and are still do ing docs and making the work laws to use the fucking docs to write code when we do write code so todo needs work"

- [ ] Write the real seed entries for the top-100 lists (below). Moved after the samples: "Samples path now, lists later (Suggested)"

### 📦 Content (first, before code)
**Spec:** `docs/CONTENT-FORMAT.md`, `docs/LISTS.md`, `wiki/systems/r04b-generators.md`

Order: galactic scale down, the same order as the sample sets.
- [ ] Then: seeds and rules for the rest of the 100 categories: 31 not seeded and 42 partly seeded (see "Seeded in" in `docs/LISTS.md`) — progress 2026-11-30: 57 seeded (✅), 43 partly, none unseeded

### Lists
**Spec:** `docs/LISTS.md`

- [ ] Fill each approved category with its top 100 entries — "real and dynamic invented combo procedurally"
  - Real seed entries per category, written by hand (no fixed number): "Real seeds, game fills to 100 (Suggested)" (`docs/LISTS.md`).
  - The live generators invent the rest, so each category reaches 100 in play.
- [ ] Procedural generator that invents new entries on top of the real ones

### R1 — Build setup (C# built into Windows)
**Spec:** `wiki/systems/r01-toolchain.md`, `docs/HOW-TO-BUILD.md`

- [~] Source layout: `src/platform`, `src/core`, `src/render`, `src/gen` and the rest, one folder per system (started: `src/Program.cs`, `src/platform/`)

### R2 — Talking to Windows
**Spec:** `wiki/systems/r02-windows-layer.md`

- [~] Windows: window, keyboard, mouse, sound, files, clock, threads, network
  - [x] Window: our own Windows calls (`src/platform/Win32.cs`, `src/platform/Window.cs`)
  - [x] Keyboard and mouse, frame clock, file reading (`src/platform/Input.cs`)
  - [x] Safety: in-game watchdog (`src/platform/Watchdog.cs`) and safe test runner (`test.cmd`)
  - [x] Keep-or-revert prompt for look-around tests (`--try`, `src/shell/KeepBar.cs`): "well i cant reall use the tests because you never put a revert keep option with tine out they just have  a 3 sec timer out so i dont hev time to judge anything"
  - Only Windows itself and the graphics card driver may be used ("sure").
- [ ] (Later) Mac: same list
- [ ] (Later) Linux: same list

### R3 — Engine core
- [ ] Physics core: all four forces drive the sim (gravity, electromagnetism, strong, weak), per `content/physics.dnat`
**Spec:** `wiki/systems/r03-engine-core.md`
- [ ] Build from `content/elements.dnat`: all 118 entries (Main) and these rules:
  - [ ] element-protons: an atom's proton count is its element number; neutrons give isotopes (content/physics.dnat)
  - [ ] element-paint: any natural element can be painted into the world from the element tree; lab-made ones (93 and up) unlock once a civilization first creates them
  - [ ] element-chemistry: elements combine by their chemistry into compounds, minerals, air and the molecules of life
  - [ ] element-abundance: hydrogen and helium are by far the most common elements in stars and giants; rocky worlds are mostly oxygen, silicon, iron and magnesium
  - [ ] element-heavy: heavy elements are made in stars and supernovas and spread by them; young galaxies have fewer of them
- [ ] Build from `content/physics.dnat`: all 49 entries (The four forces of nature, Particles and atoms, Inside a planet, What moves inside a planet, Atmospheres) and these rules:
  - [ ] physics-forces: all four forces run the simulation: gravity for orbits, tides, air and collapse; electromagnetism for light, chemistry and magnetism; the strong force for fusion and fission; the weak force for radioactive decay
  - [ ] physics-elements: an atom's protons decide its element (all 118); neutrons decide its isotope; unstable isotopes decay over time
  - [ ] physics-gravity-air: a planet keeps its air if its gravity is strong and its air is cold; small, hot worlds lose it
  - [ ] physics-interior: every rocky planet gets layers (core, mantle, crust); heat from inside drives convection, then plate tectonics or a stagnant lid, then volcanoes
  - [ ] physics-dynamo: a liquid metal core plus spin makes a magnetic field; it can switch off and back on; the field shapes auroras and radiation at the surface
  - [ ] physics-tectonics: moving plates build mountains, trenches, volcano chains and quakes, recycle the crust, and help keep the climate steady
  - [ ] physics-greenhouse: greenhouse gases warm a planet; too much can run away into a Venus-like world
  - [ ] physics-tech: civilizations climb the forces in order: fire and chemistry (electromagnetism), electricity and magnetism, then fission and fusion (the strong force), then mastery of gravity for space travel

- [~] Memory and the giant data arrays for billions of things (started: `BigArray<T>`)
  - Big memory blocks reserved up front per system.
- [~] Multithreading so the simulation uses every CPU core
  - One worker per core, pulling jobs from a shared queue. Built: `src/core/Jobs.cs` (`Jobs.Run`, `Jobs.For`); used to measure a planet's regions and to build the land's new bodies all at once. Still to move onto it: the life sim step, terrain building, sea bodies.
- [~] Save and load file format
  - Our own versioned binary chunks: universe, planets, life, civilizations, player. Built: the format (`src/core/SaveFile.cs`) and the life chunk (`PlanetLife.Save`/`Load`). Still to do: universe, planet, civilization and player chunks, and Save and Load in the game's menu.

### R4 — Graphics
- [ ] Full resolution scaling and range: "its got to have full resolution scaling and range"
**Spec:** `wiki/systems/r04-renderer.md`, `docs/img/README.md`, `wiki/systems/r17-docs-and-capture.md`

- [ ] Our own 3D image generator for all game icons and art: "we will need to design the #D genrator and botting of them"
- [ ] Auto-capture tool that renders the doc images and fills every image slot in the docs
  - A mode of the game exe. It finds every `<!-- IMG: ... -->` marker and renders that image (`docs/img/README.md`).
- [~] (built in part: `GeneBody`, `LandLife`, `SeaBodies`) Drawing creatures built from their genes
- [ ] Top-down god camera
- [ ] Visual gene map for every trait and skill

### R4.4 — Live generators
**Spec:** `wiki/systems/r04b-generators.md`

- [ ] No pre-built assets: every asset built live from data arrays as life evolves: "and what about haveing a "crature" city" space tech" generator for everything full on like array dynamic content generation on the fly in the game so we dont pre build and assets but the games program builds them as they get living"
- [ ] Shared generator core: data arrays in, shapes, surfaces, motion and sound out, cached and rebuilt when the data changes
- [~] Microbe & virus generator (built in part: `src/sim/MicrobeWorld.cs`)
- [~] Plant & fungus generator (built in part: `src/shell/LandLife.cs` from the genes)
- [~] Creature generator (built in part: `src/gen/GeneBody.cs`, `BodyGen.cs`)
- [~] Intelligent creature generator (built in part: `GeneBody`, `CivGen`)
- [~] City generator (built in part: `src/gen/CivGen.cs`)
- [ ] Tech & machine generator
- [~] Space tech generator (built in part: ships, stations and colonies in `CivGen`; the Dyson builds from `content/space-tech.dnat`)
- [~] Galaxy & system generator: galaxies and star systems done (`src/gen/GalaxyGen.cs`, `src/gen/SpaceGen.cs`, from the galaxy, star and system content)
- [ ] Weather & effect generator
- [ ] Sound generator
- [ ] Fossil & ruin generator

### R4.5 — Art style samples
- [ ] Sample sets, galactic scale down, one set at a time, waiting for the creator's input before the next: "and when we do the dsamples we show the non headless and do them galactic scale down one set of samples at a time to take input before doing the next set"
  - Life sets follow the full tree (`docs/wiki/tree-of-life.md`): "and what the fuck we are still doing docs u ments as this:" ... Animals / Insects / Microbes and viruses ..." IS NOT ALL LIVING THINGS IN THE FULL KINDOM PHILUM CLASS GENIUS SPECIES and the full kindom thing in full"
  - [ ] Set 7: Space stations, colonies (mining outposts, prison colonies and the rest), spaceships and hyperdrive ships
  - [ ] Set 8: Cities
  - [ ] Set 9: Intelligent creatures (any kingdom)
  - [ ] Set 10: Animals: every phylum, then its classes, orders, families, genera, species
  - [ ] Set 11: Plants: every phylum down to species
  - [ ] Set 12: Fungi: every phylum down to species
  - [ ] Set 13: Protists: every group down to species
  - [ ] Set 14: Archaea: every phylum down to species
  - [~] (the live microbe ecosystem approved; the full tree still to come) Set 15: Bacteria: every phylum down to species
  - [~] (viruses in the live microbe ecosystem; the full tree still to come) Set 16: Viruses: every group down to type

- [ ] Every sample generated procedurally from a seed: "and remember thses things are get dynamic procedural generations"
- [ ] The asset builder and its examples come before any play-testing of planet life: "yeah we are in no way ready to test it we havent even build the asset builder and done those examples for all the creatures life villages tiebes towns cities space stuff ect ect"
  - [~] Creatures and the rest of life (every kingdom): families of viruses, cells, plants, fungi, jellies, animals and intelligent creatures, all from genes (`--family`)
  - [~] Villages: from the builder species' genes (`--civ`)
  - [~] Tribes: a tribe camp from the builder species' genes (`--civ`)
  - [~] Towns: from the builder species' genes (`--civ`)
  - [~] Cities: from the builder species' genes (`--civ`)
  - [~] Space stuff (stations, colonies, ships and the rest): spaceship, hyperdrive ship, space station and colony from the builder species' genes (`--civ`)
- [~] How long each step of an intelligent species lasts (wild, tribes, villages, towns, cities, space): not a set time, it follows how much the god helps; a player who keeps at it gets there quicker: "its not a set time... its all based on how the god helps the life to evolve if ur on it you can get there quicker". The god's ways of helping are not built yet; until then each step takes an even share of the last stage's hour. Asked about: "yeah intelligent species live on the land before they ever village and tribe up before going into theri tech and stuff" — 2026-11-30: built in part: each nudge that grows a thinking kind moves it one step on (Steps + 1 per cast, StepsPerCivStep 4 to a civilisation step), so a god who keeps helping gets there quicker; and the helping miracles act: inspiration, wisdom, prophet and ambition move a thinking kind one step, a golden age two, spark of mind lifts brained life toward thinking (life-effect: advance)
**Spec:** `wiki/systems/r04-renderer.md#-style-samples-come-first`, `docs/DESIGN.md` round 6

- [~] Style samples, 3 samples × 3 styles: "remembr we arent using other peoples shit unless we absoulutley have to so plan on buiolding it all and things like ingame microbes viruses and intelligernt creature should all have samples 1,2,3 made in 3 diffeernt styles 1,2,3 for a hand ful of things in the game before we go with any one style and same for things like the galaxy layouts solarsystem layouts and planets and stars and dyson spheres and space ships and space colonires ands space stations and rouseource firleds and gas giants and athe whole periodic table of elements"
  - Styles: top-down, DNA-AND style, pixel, all drawn originally by us: "try a rimworld like and a, populous like, and a stardew like".
  - Light on the GPU, built for living things that move and spread: "not one thats too gpu intense and these will be living things in the environment moving and spreading as told before".
  - Waits on R4's basic renderer: "we cant do em till you build tyhier egine and shit".
- [ ] Side-by-side comparison sheet of every subject, for the creator to pick one style

### R4.6 — The coefficient waveform engine everywhere (galaxies down to microbes)
**Asked:** "should we use our coeffient 9c waveformes for this project for better resolutions and game effienciency on such large scales, maybe look into the uni vs matics project on D:/ usb and see if we can fully impliment cofffiencient wave form to everything we do since its our code its okay to use it" / "option 2 everything from galaxies down to microbes and everything inbetween for the complete full game" / "with infinate zoom it should be fun re maping the zoom features"
**Source:** the lab's Uni Vs Matics engine (`UnityAILab/UniVsMatics`, `ftcore/reconstruct.py`, `docs/ARCHITECTURE.md`). Spec: `wiki/systems/r04-renderer.md`.

- [~] (built in part: the living planet's changes as wavelet terms over the six faces, `PlanetTerrain.BakeChanges`) Planet ground: the height and colour fields of each planet as wavelet equations per cube face; the living planet's changes (drift, erosion, craters, sea level) written as term edits; ground pieces rebuilt from the level that fits their size (fixes the coarse, blocky ground seen from orbit at native resolution)
- [ ] Planet saves: the changed ground saved as its wavelet terms
- [ ] Clouds, weather and air: cloud cover, rain and temperature fields as wavelet fields
- [ ] Resource fields and the element map as wavelet fields
- [ ] Galaxies: star density and gas as wavelet fields; zooming from the universe to a galaxy to a star system reads deeper levels
- [ ] Nebulas and the deep sky as wavelet fields
- [~] (built in part: the star's surface and its plasma dived into) Stars up close: surface plasma as a wavelet field with mode-E detail
- [ ] Gas giants: cloud bands and storms as wavelet fields
- [ ] Life on the ground: where each species lives (population density) as wavelet fields per planet
- [ ] Microbes and the micro world: the soil and water seen at microbe size from mode-E detail
- [ ] Bodies of creatures and builds: surface detail and colour as small wavelet fields
- [ ] Doc pictures and clips: stored as wavelet equations, not images, where that is smaller
- [ ] Sound: the master music equation (each field sings its own coefficients), as in Uni Vs Matics

### R5 — Universe
**Spec:** `wiki/systems/r05-universe.md`, `docs/wiki/space-and-dyson-spheres.md`
- [ ] Build from `content/small-bodies.dnat`: all 39 entries (Asteroids by makeup, Asteroids by orbit, Comets, Dwarf planets and far bodies, Meteors and meteorites) and these rules:
  - [ ] small-seed: every asteroid, comet and dwarf planet is generated live from the world seed; nothing is pre-built
  - [ ] small-makeup-by-distance: stony asteroids are more common close to the star, dark carbon-rich ones farther out, icy bodies beyond the frost line
  - [ ] small-comet-source: short-period comets come from the Kuiper belt and scattered disk; long-period comets fall in from the Oort cloud
  - [ ] small-comet-tails: comets grow a coma and two tails only near their star; the ion tail always points away from the star
  - [~] small-impacts: near-planet asteroids and falling comets can hit worlds; impact size and effect follow the 10 impact sizes on the space page (built on the planet's clock: `src/sim/PlanetImpacts.cs`; not yet from the real asteroids and comets of the system)
  - [ ] small-meteorites: a meteorite's type follows the asteroid it came from; carbon-rich ones can deliver the chemistry of life
  - [ ] small-resources: metal asteroids are mined for metals, icy bodies and comets for water and fuel, carbon-rich asteroids for life chemistry
- [ ] Build from `content/nebulas.dnat`: all 12 entries (The five main kinds, Star-forming structures) and these rules:
  - [ ] nebula-seed: every nebula is generated live from the world seed; nothing is pre-built
  - [ ] nebula-light: a cloud glows red if hot stars light it from inside, blue if it reflects starlight, and black if there's no light behind it
  - [ ] nebula-birth: molecular clouds and their globules and pillars collapse into new stars and solar systems over time
  - [ ] nebula-death: dying Sun-like stars leave planetary nebulas; exploding heavy stars leave supernova remnants that seed new clouds with heavy elements
  - [ ] nebula-place: star-forming nebulas sit mostly in a galaxy's spiral arms
  - [ ] nebula-travel: thick nebulas block sight and slow travel; they are also rich in gas resources
- [ ] Build from `content/black-holes.dnat`: all 35 entries (Kinds of black hole, Parts, Active galaxy cores (a feeding supermassive black hole), Events, Real examples) and these rules:
  - [ ] bh-seed: every black hole is generated live from the world seed; nothing is pre-built
  - [ ] bh-mass-kind: mass decides the kind: stellar from dead heavy stars, intermediate from mergers, supermassive at galaxy centers
  - [ ] bh-feeding: a black hole with gas falling in grows a hot disk and may fire jets; a starved one stays dark
  - [ ] bh-view-angle: one feeding core looks different from different angles: a blazar seen down the jet, a quasar or Seyfert 1 seen from above, a Seyfert 2 seen through the dust
  - [ ] bh-spin-energy: energy can be drawn from a spinning black hole's ergosphere; advanced civilizations can tap it
  - [ ] bh-danger: close in, tides tear apart stars, planets and ships; jets sterilize anything in their path
  - [ ] bh-hypothetical: primordial black holes are hypothetical; the game may generate them, marked as such
- [ ] Build from `content/stars.dnat`: all 34 entries (Main-sequence stars (the seven classic types), Giants and supergiants, Young and failed stars, Dead and strange stars, Luminosity classes (how bright for its type), Extra star types) and these rules:
  - [ ] star-color: color follows surface temperature, from red (coolest) to blue (hottest)
  - [ ] star-life: heavier stars burn hotter and die sooner, lighter stars burn cooler and live longer
  - [ ] star-pick: when a galaxy is generated, red dwarfs are by far the most common and blue stars the rarest
  - [ ] star-vary: every generated star picks its values from inside its type's ranges, from the world seed
  - [ ] star-name: only our own star is called the Sun; every other star is a star
- [ ] Build from `content/solar-systems.dnat`: all 31 entries (Kinds of systems (real), Real examples, Zones a system is built from) and these rules:
  - [ ] system-resonance: young planets often drift into locked resonant chains; most chains later break apart
  - [ ] system-hill-sphere: a moon can only stay with a planet inside that planet's sphere of pull; too far out and the star takes it
  - [ ] system-seed: every system is generated live from the world seed; nothing is pre-built
  - [ ] system-star-first: the star is picked first; its type sets where the habitable zone and frost line fall
  - [ ] system-zones: rocky planets mostly form inside the frost line, giants outside it, belts sit in the gaps, and an Oort cloud surrounds it all
  - [ ] system-migration: giant planets can wander inward after forming, making hot Jupiters and scattering smaller planets and comets
  - [ ] system-moons: giants collect many moons; rocky planets have few or none; big impacts can make a large moon
  - [ ] system-comets-fall: comets from the Oort cloud and Kuiper belt sometimes fall inward, and some hit planets
  - [ ] system-multiple-stars: in two- and three-star systems, planets orbit one star or circle the whole group, never in between
  - [ ] system-life-zone: life is most likely in the habitable zone, but ice-shell moons and other strange worlds can hold life too
  - [ ] system-age: young systems still have dust disks and forming planets; old systems have settled orbits
  - [ ] system-name: only our own system is the Solar System and only our own star is the Sun; generated ones get generated names
- [ ] Build from `content/galaxies.dnat`: all 47 entries (Galaxy types (real), Extra galaxy types (from research), Real examples, Parts a galaxy is built from, Structures between galaxies) and these rules:
  - [ ] galaxy-hubble-stage: galaxies run on a scale from smooth ellipticals, to lenticulars, to tight spirals, to loose spirals, to irregulars; any of them can be barred, ringed or peculiar
  - [ ] galaxy-seed: every galaxy is generated live from the world seed (LAW 14); nothing is pre-built
  - [ ] galaxy-size: the player picks Small, Medium, Large or Massive; size sets how many star systems the galaxy holds, every one fully simulated all the time
  - [ ] galaxy-type-pick: the type decides which parts are used; spirals get arms, ellipticals don't, irregulars get patches
  - [ ] galaxy-gas: gas-rich galaxies keep forming new stars; gas-poor galaxies hold mostly old stars
  - [ ] galaxy-arms: young blue stars, nebulas and star-forming regions sit in the arms; old red stars sit in the bulge and halo
  - [ ] galaxy-center: big galaxies get a supermassive black hole at the center; some feed it and become active
  - [ ] galaxy-neighbors: a world can hold more than one galaxy; extra galaxies sit in pairs, groups or clusters along filaments, with voids between
  - [ ] galaxy-collisions: galaxies that pass close pull out tidal tails, may trigger a starburst, and can merge into one
  - [ ] galaxy-satellites: big galaxies are circled by dwarf and satellite galaxies
  - [ ] galaxy-name: only our own galaxy is the Milky Way and only our own star is the Sun; generated ones get generated names


### R6 — Planet
**Spec:** `wiki/systems/r06-planet.md`, `docs/wiki/planets-and-templates.md`, `docs/wiki/elements.md`
- [ ] Build from `content/resource-fields.dnat`: all 26 entries (Made by magma, Made by hot fluids, Made by water and time, Made by weather, Fields in space) and these rules:
  - [ ] deposit-geology: deposits follow the planet's geology: magma bodies make magmatic deposits, plate edges and volcanoes make hydrothermal ones, seas and rivers make sedimentary ones, tropical weather makes laterites
  - [ ] deposit-life: some resources need life to have existed first: banded iron needs oxygen makers, coal needs forests, oil and gas need ancient sea life
  - [ ] deposit-tectonics: planets with plate tectonics make far more ore deposits than stagnant-lid worlds
  - [ ] deposit-depth: deeper deposits need better mining tech; placers and surface ores come first
  - [ ] field-space: space fields follow what the bodies are made of (small bodies, giants, nebulas, rings)
  - [ ] field-deplete: every deposit and field can run out; civilizations that strip them must move on, as the endgame harvest says
- [ ] Build from `content/moons.dnat`: all 18 entries (By how they formed, By surface and inside, By orbit) and these rules:
  - [ ] moon-seed: every moon is generated live from the world seed; nothing is pre-built
  - [ ] moon-count: giants collect many moons, both regular and captured; rocky planets have few or none
  - [ ] moon-tides: tides from the planet and from neighboring moons heat moons from inside, powering volcanoes and keeping oceans liquid
  - [ ] moon-hill-sphere: a moon only stays inside its planet's sphere of pull (content/solar-systems.dnat)
  - [ ] moon-capture: passing asteroids and comets can be captured as irregular moons
  - [ ] moon-life: ocean moons and thick-air moons can hold life; a moon's local conditions use the same 10-condition world matrix as planets
- [ ] Build from `content/gas-giants.dnat`: all 30 entries (Kinds, Cloud classes (Sudarsky, by temperature), Layers, Features, Solar System examples) and these rules:
  - [ ] giant-seed: every giant is generated live from the world seed; nothing is pre-built
  - [ ] giant-zone: giants form beyond the frost line; some wander inward to become hot Jupiters and hot Neptunes
  - [ ] giant-clouds: a giant's temperature picks its cloud class, from ammonia clouds when cold to rock clouds when hottest
  - [ ] giant-layers: gas giants get clouds, molecular hydrogen, metallic hydrogen and a core; ice giants get clouds, an ice mantle and a core
  - [ ] giant-weather: fast spin makes belts, zones and long-lived giant storms
  - [ ] giant-moons-rings: giants collect many moons and often rings; some moons can hold life
  - [ ] giant-resources: civilizations skim giants for hydrogen, helium-3 and deuterium fuel
- [ ] Build from `content/planets.dnat`: all 27 entries (By size, By makeup, By heat and orbit, Earth-family examples) and these rules:
  - [ ] planet-seed: every planet is generated live from the world seed; nothing is pre-built
  - [ ] planet-size-air: bigger, colder planets keep more air; small hot ones lose it (content/physics.dnat)
  - [ ] planet-zone: where a planet forms (inside or outside the frost line, in or out of the habitable zone) sets its makeup and temperature
  - [ ] planet-interior: every rocky planet gets core, mantle and crust; heat decides tectonics or a stagnant lid, volcanoes, and a magnetic field
  - [ ] planet-conditions: every planet is rated on the 10 world conditions (temperature, gravity, air pressure, air makeup, radiation, water, day length, surface, magnetic shield, local life)
  - [ ] planet-hypothetical: hypothetical planet types can be generated but are rare, and they're marked as such

- [ ] Earth template: the full "everything" list (top 100 lists)
  - Surface split into equal-size cells on a sphere.
- [~] Unlockable other planet templates and what unlocks them
  - 100 templates. The first to unlock are Ocean, Desert, Ice, Jungle, Volcanic, Tidally locked and Gas-giant moon. Stages and ages can come in their own order on these.
  - The creator, 2026-11-30: "unlocking powers opf the hununundred or so we have allow u to make life  better able to live depending what type of life it is needs diffent things"
  - Started 2026-11-30: each template's `needs-powers:` in `content/game/planet-templates.dnat` (the powers that make life able to live on that world; the template opens when they are open): all 99 after Earth done (each 3 real powers); opened in the game by `src/game/Templates.cs` (a template opens at the stage of its last needed power: Earth at 1, 2-8 by stage 8, 27 by 20, 57 by 50, all by 100); the menu shows "Worlds you can seed: N of 100"; choosing a template for a new world next
- [~] (built in part: see R6b) Ground, plates, mountains, oceans, rivers, ice
- [~] (built in part: `PlanetCore`, `PlanetPlates`; see R6b) Planet interiors: core, mantle, crust, magma, convection, plate tectonics or stagnant lid, volcanoes, geodynamo and magnetic field, magnetosphere and auroras
- [~] (built in part: `PlanetAir`; see R6b) Atmospheres: layers, pressure, makeup, greenhouse and runaway greenhouse, and air escaping (thermal, hydrodynamic, non-thermal)
- [~] (built in part: `PlanetWeather`; true day and night with Always day, DESIGN 420) Air, weather, climate, seasons, day and night
- [~] (built in part: every mineral's real crystal and traces, every natural element placed, `content/minerals.dnat`) Chemistry and minerals that life can use
  - All 118 elements. Lab-made ones (93+) unlock once a civilization creates them.

### R6b — The living planet (it runs even with no life on it)
**Asked:** "a planet is a living breathing thing even without life, did you do all the magnma cores mangnetic fielsds atetonic plates volcanos earthqueakes all of that shit in totaltiy that ive already told you.? what elese have you skipped" Earlier: "dont forget the forces of nature weak and nuclear forces of atoms pysics electormagnatisim magma in plantes that arte tectonic with magnic fields and shit come one wwhat about gravity and atmosphers"
**Today in the code:** the ground is a fixed height map from noise; mountain belts, volcanoes, rivers and resource fields are placed once and never change; rain and snow are only pictures. Nothing below is simulated yet. Data: `content/physics.dnat` (interiors, processes, atmospheres), `content/resource-fields.dnat`. Spec: `wiki/systems/r06-planet.md`, `docs/wiki/forces-of-nature.md`.

- **Inside**
  - [ ] Mantle convection that drives everything above it
- **Plates**
  - [ ] Hot springs, geysers and deep-sea vents (where life can start)
- **The magnetic shield**
- **Air**
- **Water and weather**
- **Climate and seasons**
- **The surface changes**
  - [ ] Landslides, floods, sinkholes and coastlines that move
- **From outside**
- **Everything feeds everything**
  - [ ] Each process changes the others and the life on the world: plates make mountains, mountains change rain, rain feeds rivers, rivers carry nutrients to the sea; volcanoes and impacts cause die-offs; ice ages move life toward the warm middle
  - [ ] Resource fields form and change with this geology over time (magma makes ores, hot fluids make veins, seas lay down sediments)
- **Content still to write (researched, like `content/physics.dnat`)**

### R7 — Genomes
**Spec:** `wiki/systems/r07-genome.md`, `docs/wiki/genes-and-dna.md`

- [~] Real-style DNA format — built 2026-11-30: src/life/Dna.cs (A, C, G, T at 2 bits a letter, packed), each new species' strand copied from its parent's
  - 2 bits per letter (A, C, G, T).
- [~] How DNA builds a body and its behavior — in part 2026-11-30: a species' traits are read from its strand (Dna.Read), and GeneBody builds its body from those traits; behaviour from them still to do
- [~] Mutation and breeding, with and without sex — in part 2026-11-30: Dna.Replicate (a letter swapped, a stretch flipped, doubled, lost or added) used at every new species; Dna.Cross: one time in five a many-celled new species is crossed with a close kind living in its region (fewer than 60 letters apart)
- [~] Viruses changing genes — in part 2026-11-30: at a new species, one time in ten a virus living in the same region carries one of its genes in (Dna.Transfer)
- [~] Map of gene pieces to traits ("breathing air to walking upright to photosynethesiis") — in part 2026-11-30: Dna.Map, each trait's stretch of letters (27 genes); content/game/genes.dnat names the real genes behind each trait

### R8 — Life
**Spec:** `wiki/systems/r08-life-sim.md`, `docs/wiki/stages-of-life.md`, `docs/wiki/milestones.md`, `docs/wiki/groups-and-flocking.md`, `docs/wiki/tree-of-life.md`
- [ ] Build from `content/life/intelligent.dnat`: all 29 entries (Real thinking animals (seeds), Signs of a mind, What pushes a line toward intelligence) and these rules:
  - [ ] mind-any-line: any kingdom can reach intelligence if evolution builds the drivers: animals most often, but hive insects, fungal networks and even plants on other templates can climb the grouping ladder
  - [ ] mind-signs-ladder: a species earns signs of a mind one by one (tool use, culture, language…); together they unlock the thinking steps (31+) on the grouping ladder
  - [ ] mind-own-image: a thinking species' clothing, tools, cities and ships are generated from its own body plan (LAW 14)
  - [ ] mind-ai-layers: thinking species get the species AI layer, and can later grow a galactic mind
  - [ ] mind-spark: the Spark of Mind power pushes a species toward intelligence, but only works on one already close to it
- [ ] Build from `content/life/extinct.dnat`: all 47 entries (Mass extinctions (the Big Five, and after), The first strange animals, Early fish and the walk onto land, Dinosaurs, Other Mesozoic giants, After the dinosaurs: the age of mammals, Extinct plants) and these rules:
  - [ ] extinct-seeds: extinct real life is seed data: on Earth-like worlds, evolution can produce dinosaur-like, trilobite-like or mammoth-like life again, in new forms
  - [ ] extinct-forever: once a line dies out it never returns as the same line; it stays greyed out on the Tree of Life
  - [ ] extinct-triggers: mass extinctions follow real causes: impacts, supervolcanoes, warming, cooling, oxygen loss, and thinking species
  - [ ] extinct-recovery: after a mass extinction, survivors spread fast into the emptied world and new groups rise
  - [ ] extinct-fossils: extinct life leaves fossils; thinking species can dig them up and learn from them
- [ ] Build from `content/life/animals.dnat`: all 84 entries (Body-plan traits, Phyla, Arthropod classes, Insect orders (seeds), Fish classes, Land vertebrate classes, Bird orders (seeds), Mammal orders (seeds)) and these rules:
  - [ ] animal-body-plan: every animal's body comes from its genes: symmetry, layers, body cavity, segments, skeleton, limbs, eyes, skin
  - [ ] animal-tree: new animals branch from real lines: phylum, then class, order, family, genus, species, each filling to 100 in play with invented ones
  - [ ] animal-convergence: unrelated lines can evolve the same answer (wings, eyes, fins), because the same problems shape them
  - [ ] animal-intelligence: any line can climb to intelligence: primates, wolves, crows, parrots, octopuses, whales, social insects (the grouping ladder)
  - [ ] animal-extinction: lines die out; extinct groups like trilobites and dinosaurs stay greyed out on the tree forever
- [ ] Build from `content/life/plants.dnat`: all 36 entries (Groups (phyla and lines), Big splits, Organs and tissues, How they make food, How they breed) and these rules:
  - [ ] plant-land: plants climb onto land from green algae, with root-partner fungi helping; veins let them grow tall; seeds free them from water
  - [ ] plant-climate: climate decides the kind: C3 in mild damp places, C4 in hot grasslands, CAM in deserts
  - [ ] plant-forests: forests make soil and air, and when buried they become coal
  - [ ] plant-partners: flowering plants and pollinators evolve together; fruit evolves with the animals that spread it
  - [ ] plant-defense: plants fight back with thorns, poisons, bark and chemical warnings to their neighbors
  - [ ] plant-farming: thinking species farm, breed and engineer plants (Farming, Selective Breeding, Genetic Engineering)
- [ ] Build from `content/life/fungi.dnat`: all 16 entries (Phyla, Body parts, Ways of living) and these rules:
  - [ ] fungi-recyclers: fungi rot what dies and return it to the soil; without them dead matter piles up
  - [ ] fungi-networks: root-partner fungi link plants underground, sharing food and warnings (the root-network step on the grouping ladder)
  - [ ] fungi-spread: fungi spread by spores on wind and water, and by growing their mycelium through soil and wood
  - [ ] fungi-land: root-partner fungi help the first plants move onto land
  - [ ] fungi-farming: fungi can be farmed: by ants and termites, and by thinking species for food, drugs and fermenting
- [ ] Build from `content/life/protists.dnat`: all 25 entries (Supergroups, Protist groups (seeds), How they move) and these rules:
  - [ ] protist-complex: protists are the first complex cells, with a nucleus and parts inside; they appear after the swallowed-partners stage
  - [ ] protist-roots: protist lines lead on: green algae to land plants, choanoflagellate-like cells to animals, opisthokont cells to fungi
  - [ ] protist-food: drifting protists are the base of the sea's food chain; their blooms feed everything, and some blooms poison it
  - [ ] protist-rock: chalk and glass shells of dead protists pile up into rock on the sea floor
- [ ] Build from `content/life/archaea.dnat`: all 12 entries (What makes them different, Extremophiles, Main groups (phyla)) and these rules:
  - [ ] archaea-extremes: archaea fill the worst places first (vents, acid, salt, ice), so they're often the first life on hard worlds
  - [ ] archaea-swallowed: an archaean swallowing a bacterium is one route to complex cells (the "swallowed partners" stage)
  - [ ] archaea-methane: methane makers warm young planets by filling the air with methane
- [ ] Build from `content/life/bacteria.dnat`: all 31 entries (Shapes, Cell parts, How they get energy and food, Main groups (phyla), Group life, Swapping genes) and these rules:
  - [ ] bacteria-fast: bacteria split in two fast; populations explode when food is there and crash when it runs out
  - [ ] bacteria-gene-swap: bacteria trade genes sideways, so useful traits like drug resistance spread fast between species
  - [ ] bacteria-everywhere: bacteria live everywhere life can, from vents to guts, and recycle everything that dies
  - [ ] bacteria-oxygen: cyanobacteria fill the air with oxygen over time, triggering the great oxidation and poisoning oxygen-hating life
  - [ ] bacteria-partners: bacteria live inside other life as gut partners, root partners and parasites
- [ ] Build from `content/life/viruses.dnat`: all 22 entries (Baltimore groups (how a virus's genes get read), Shapes and parts, Who they infect, Life cycles) and these rules:
  - [ ] virus-not-alive: viruses have no cells and no metabolism; they only copy themselves inside a host
  - [ ] virus-chemistry-ai: viruses run on the chemistry layer of the mini AI only: latch on, inject, copy, burst
  - [ ] virus-mutation: RNA viruses mutate fastest; viruses jump between species when they mutate to fit a new host's cells
  - [x] virus-gene-carry: viruses can carry genes from one species into another (Viral Gene Carry power, and natural events) — in part 2026-11-30: natural events built (a virus in the region carries a gene into a new species, Dna.Transfer); the Viral Gene Carry miracle acts (life-effect: carry-genes: each kind in its reach takes one gene from another kind living beside it, good or bad)
  - [~] virus-host-range: a virus can only infect hosts whose cells its spikes can latch onto — in part (found 2026-11-30): the micro world's viruses infect only microbes whose Surface they match (MicrobeWorld); the planet's life does not model infection yet
  - [~] virus-plagues: dense populations let viruses spread fast; immunity, isolation and medicine slow them — in part 2026-11-30: the planet's life: a region's viruses cut the growth of crowded kinds there (more the more crowded, less the better their defences); isolation and medicine still to come (balance not yet seen: a --ground run stayed at 0 years with 1 kind; to be checked in a --godmode run where time runs)

- [ ] Viruses
- [ ] Microbes
- [ ] Plants
- [ ] Insects
- [ ] Animals
- [ ] Gene-driven ant-like behavior for each creature
- [ ] Layered mini AIs: "and we will have to make the mini ai's that are individual, species, hive, glactic mind like typ dynamic control ai of what they are suppose to so selfish gene like all life tries to get more and do more before death but life is life death comes"
  - [ ] Individual AI: selfish gene, wants to get more, do more and breed before death. Death always comes
  - [ ] Chemical AI for brainless life: "option 2 but real life non brian things still do thing sin life do you need to research?" (bacteria quorum sensing and moving toward food, slime-mold pathfinding, plants growing toward light and warning neighbors, viruses that only latch, inject and copy)
  - [ ] Group AI (pack, flock, school, colony)
  - [ ] Hive AI
  - [ ] Species AI
  - [ ] Galactic mind AI
  - [ ] Bigger steers smaller, and members can rebel, cheat or split off: "Bigger steers smaller (Suggested)"
  - [ ] Each layer appears only when evolution builds the brain or bond it needs
- [~] Grouping crowds by area ("1 worm can be 4396 worms") — in part (found 2026-11-30): the planet's life keeps one crowd per species per region (PlanetLife._cells, each a count of crowds); individuals on zoom are drawn from them (LifeDraw)
  - One group per cell and species. A group splits when its genes drift, and individuals appear when you zoom in.
- [~] Food chains, disease, extinction, new species — in part (found 2026-11-30): food chains (the region's food web, Eaten), extinction (crowds below 0.05 gone, disasters, nudges), new species (speciation from DNA); disease only as the plague nudge
- [ ] All things flock together, a 100-step grouping ladder for every kind of life: "and all things flock togther meaning intigenct>tirbes>villages>towns>cities wolf>pack>horde>intelligence>humanoioidwolf but more steps with all things do you get what i mean by all things"
  - Steps listed in `docs/wiki/groups-and-flocking.md`. Each kind takes its own path, and groups merge and split.
  - Any line of life can climb to intelligence, not just apes.
- [ ] Mixed-species groups and subjugation: "1 yes just like real life, one species can subjegate another in ever way possible this is a 18 plus game because it has all type of things form sex to killing and murder"
- [ ] Tree of life: "option 1, every thing blows up to 100 ,, nutiorents, elements, species, the whoel kingdom philum class gensis species thing is all 100 tracking with the whole lengogy tree of life the circular type ones for the heretitary and the genr tree of lifee palnet or solor sytem or galaxy sortable"
  - A circular family tree (heredity) and a gene tree. Sortable by planet, solar system or galaxy. Extinct branches are kept.
  - Every rank, from domain to species, is tracked to 100: real plus invented.
- [x] Top 100 nutrients list — done 2026-11-30: `content/life/nutrients.dnat` (100: elements, vitamins, amino acids, sugars, fats, others)
- [ ] Milestones for every stage of life: 100 per stage (10,000), built from the lists (`docs/wiki/milestones.md`)
  - All 100 stages (`docs/wiki/stages-of-life.md`). Each stage is one of the 100 unlock points. Every power unlocks at exactly one stage.

### R8b — What real life does, needs and is (research review)
**Asked:** "wtf we are making a true life game do reaseach and super -review of what the todo is missing that life does and needs and is" / "update the todo and docs where they are all lacking \"all\" means all of them"
**Sources:** the properties of life (OpenStax biology: order, sensitivity, reproduction, adaptation, growth and development, regulation, homeostasis, metabolism, energy), the six kinds of species interaction (competition, predation including herbivory, mutualism, commensalism, parasitism, amensalism), the major transitions in evolution (Maynard Smith and Szathmáry, 1995). Spec: `docs/wiki/ecology.md`, `wiki/systems/r08-life-sim.md`.

- [ ] **The life sim runs all 100 stages, not 7:** the code's ladder (replicators, single cells, many-celled life, nerves, brains, big-brained hunters, communication) is a stand-in. Every stage in `docs/wiki/stages-of-life.md` must be a real step, from the first chemistry through the nucleus (stage 25), swallowed partners, sex, colonies and many-celled life, each reached by evolution.
- **What every living thing is and does (the properties of life)**
  - [ ] Cells and order: every living thing is one or more cells, or (viruses) uses another's cells
  - [ ] Metabolism and energy: every species gets energy one real way (light, chemicals from vents, eating others, fermenting, breathing oxygen) and pays for its body, its moving and its breeding out of it
  - [ ] Homeostasis: each species keeps its body within limits (heat, water, salt, acid); outside them it weakens and dies
  - [ ] Growth and development: life grows from small to adult, and its body is built step by step from its genes (embryo, young, adult)
  - [ ] Response to stimuli: life senses and reacts: moving toward food and light, away from poison and danger (chemotaxis, phototropism), up to eyes, ears, smell and electric senses
  - [ ] Reproduction: with and without sex, each line's own way and rate (splitting, budding, spores, seeds, eggs, live birth)
  - [x] Heredity: offspring carry their parents' genes, with mutation — done (checked against the code 2026-11-30): PlanetLife: a new species takes its parent's genome with drift and its DNA strand copied with mistakes (Dna.Replicate)
  - [ ] Adaptation and evolution: populations change over generations by natural selection; one living thing never "adapts" its genes in its own lifetime
- **Life cycles, ageing and death**
  - [ ] Life cycles: eggs, larvae, metamorphosis (caterpillar to butterfly), seeds and seedlings, spores, alternation of generations in plants
  - [ ] Lifespan and ageing: every species has its own lifespan from its genes and size; old age always comes
  - [ ] Parental care: from none (millions of eggs) to long care (few young), set by the genes
  - [ ] Death feeds life: what dies is eaten by scavengers and rotted by fungi and bacteria back into nutrients
- **Every kind of species interaction**
  - [~] Predation and herbivory (+/−): hunters eat prey, grazers eat plants (first pass built: the food web per region)
  - [~] Competition (−/−): for food, light, space and mates, within a species and between species (first pass built: crowding per stage, sharing nutrients)
  - [ ] Mutualism (+/+): pollinators and flowers, root fungi and plants, gut bacteria, nitrogen-fixing bacteria, cleaner fish
  - [ ] Commensalism (+/0): one gains, the other is untouched (remoras, plants growing on trees)
  - [ ] Parasitism (+/−): parasites living on or in a host for a long time, unlike a hunter's quick kill
  - [ ] Amensalism (−/0): one harms another for nothing in return (a mould's poison killing bacteria)
  - [ ] Relationships shift: a partnership can turn parasitic and back as genes change
- **Ecosystems**
  - [ ] Trophic levels: producers, grazers, hunters, top hunters, scavengers and decomposers, with energy lost at each step so there are always fewer hunters than prey
  - [ ] Nutrient cycles: carbon, nitrogen, phosphorus and water cycle through air, sea, rock and life (`content` top-100 nutrients list)
  - [x] Carrying capacity: each place holds only so much life; boom and crash when food comes and goes — done (checked against the code 2026-11-30): PlanetLife: Room 200 crowds a region, crowds over it cut back, growth by the region's food web
  - [ ] Niches: each species fills its own way of living; two cannot share one for long
  - [ ] Keystone species: some species hold a whole system together; lose them and it collapses
  - [ ] Invasive species: life carried to a new place can take over where nothing eats it
  - [ ] Succession: bare rock, then lichen and moss, grass, bushes, forest; after a fire or flood it starts again
  - [ ] Biomes: deserts, grasslands, forests, tundra, reefs, deep sea and the rest, set by heat, water and light
  - [ ] Seasons, day and night: life times its breeding, growing, sleeping, hibernating and migrating to them
- **How species change and split**
  - [ ] Natural selection: the ones that fit best leave the most young
  - [ ] Sexual selection: mates choose, so displays, songs, horns and colours evolve
  - [ ] Genetic drift: in small groups, genes change by chance
  - [ ] Gene flow: groups that meet mix their genes
  - [ ] Speciation: groups cut off by seas, mountains or distance become new species (allopatric), or split in one place
  - [x] Hybrids: close species can cross; sometimes a new species comes of it — done (checked against the code 2026-11-30): PlanetLife: a new many-celled species is crossed with a close kind (Dna.Cross); the merge miracle too
  - [ ] Convergence and arms races: the same answers evolve again (wings, eyes); hunters and prey, parasites and hosts push each other
  - [ ] Mass extinction and recovery: after a die-off, survivors spread into the emptied world
- **Bodies, behaviour and minds**
  - [ ] Body systems from the genes: breathing (gills, lungs, skin), blood and hearts, guts, skeletons, nerves, hormones
  - [ ] Warm and cold bodies: warm-blooded life needs more food but lives in the cold; cold-blooded life needs the sun
  - [ ] Camouflage, mimicry and warning colours
  - [ ] Behaviour: territory, migration, hibernation, sleep, courtship, nest building, hunting together
  - [ ] Learning and memory: from simple habits up to teaching the young, then culture
  - [ ] Signals: scents (pheromones), calls, song, colour, light, dances
  - [ ] Kin and helping: helping relatives, colonies with workers that do not breed (ants, bees, termites, naked mole rats)
- **The great steps of life (the major transitions)**
  - [ ] Molecules that copy themselves gather in bubbles (protocells)
  - [ ] Genes join into chromosomes
  - [ ] RNA gives way to DNA and proteins (the genetic code)
  - [ ] Simple cells become complex cells with a nucleus, by swallowing partners that become their power plants and chloroplasts
  - [ ] Sex: mixing genes from two parents
  - [ ] Many-celled life with cells that take on different jobs
  - [ ] Colonies with castes that do not breed
  - [ ] Societies held together by language
- **Life changes its world, and the world changes life**
  - [ ] Life makes rock and soil: reefs, chalk, coal, soil from roots and rot
  - [ ] The world shapes life: plate movement splits and joins lands, ice ages, warming, impacts and volcanoes

### R9 — Intelligent life
**Spec:** `wiki/systems/r09-civilization.md`, `docs/wiki/ages-of-civilization.md`, `docs/wiki/tech-tree.md`, `docs/wiki/society.md`
- [ ] Build from `content/cities.dnat`: all 50 entries (Settlement sizes, Layouts, Districts, Infrastructure, in rough order of invention, Building materials by age) and these rules:
  - [ ] city-seed: every settlement, building and road is generated live; nothing is pre-built
  - [ ] city-own-image: cities follow the builder species' body plan and genes: insect species build hive cities of segmented cells, burrowers build underground, fliers build tall towers and roosts, swimmers build reef and underwater cities, giants build huge, small species build dense
  - [ ] city-grows: a settlement climbs the 100 grouping steps (camp, hamlet, village, town, city…), growing districts and infrastructure as it goes
  - [ ] city-age: the civilization's age decides its materials and infrastructure, from mud and paths to composites and spaceports
  - [ ] city-terrain: cities grow along rivers, coasts and trade routes; hills get defenses; layouts bend around the land
  - [ ] city-society: the city's society shapes it: temples tower in theocracies, palaces in monarchies, factories in industrial economies (100 kinds of society)
  - [ ] city-conditions: on hostile worlds cities need the tech for every world condition: domes, shielded roofs, floating platforms (the 10 × 10 world matrix)
  - [ ] city-fall: collapsed civilizations leave ruins that decay and can be resettled

- [ ] Tribes and culture
- [ ] Politics
- [ ] War
- [ ] Technology tree
- [ ] 100 tech branches in 10 families (`docs/wiki/tech-tree.md`)
- [ ] 100 kinds of society: rule, trade, family, belief, law (`docs/wiki/society.md`)
  - 100 ages in real-history order. 100 branches in 10 families. Each discovery needs the one before it in its family, plus links across families.
- [ ] Ways civilizations destroy themselves
  - A collapse can send a civilization back to earlier ages.

### R10 — Space
**Spec:** `wiki/systems/r10-space.md`, `docs/wiki/space-and-dyson-spheres.md`
- [ ] Build from `content/space-tech.dnat`: all 44 entries (How big a civilization's power is (Kardashev scale), Megastructures, Space habitats and stations, Ships by job, Drives) and these rules:
  - [ ] tech-seed: every station, ship and megastructure is generated live; nothing is pre-built
  - [ ] tech-own-image: built things follow the builder species' genes and body plan: an insect species builds insect ships, stations and cities
  - [ ] tech-ladder: what a civilization can build follows its place on the 100-step travel ladder and its tech branches
  - [ ] tech-kardashev: Dyson swarms and spheres mark a stellar (Type II) civilization; galactic megastructures mark Type III
  - [ ] tech-conditions: colonies need the tech for every condition of their new world (the 10 × 10 world matrix)
  - [ ] tech-resources: every build costs resources from the 100 space resources; megastructures can strip whole planets
  - [ ] tech-hypothetical: real-but-unbuilt designs are allowed in the game; they unlock late and are marked hypothetical in content

- [ ] 100 kinds of space objects, generated live (Oort clouds, Kuiper belt, comets, asteroid belts, nebulas, moons and more): "remebr space has all kind sof things for ort clouds to comets and merots hitting planets and astorid belts and nebulas andplanets of all makes ups with temp ranges that need different techs and inter solarystem flt hyperdrives for glaaxy to galaxty ect ect all planed out in all docs"
- [ ] Impacts: comets and meteorites hitting planets, 10 sizes
- [ ] World-condition matrix: 10 conditions × 10 levels, each needing its own tech, per species
- [ ] 100-step travel ladder: in-system flight → interstellar → hyperdrives → galaxy to galaxy
- [ ] 100 space resources
- [ ] 100 kinds of colony, including mining outposts and prison colonies: "resources and colinatzitions of other planets mining outsposert prison coloniers all of it"

- [ ] Space travel and reaching other planets
- [ ] Spreading life and colonies
- [ ] Dyson spheres
- [ ] War across galaxies

### R11 — God mode
**Spec:** `wiki/systems/r11-god-mode.md`, `docs/wiki/god-powers.md`, `docs/wiki/souls-and-harvesting.md`, `docs/wiki/nudges.md`, `docs/wiki/dark-harvest.md`, `docs/POWERS.md`

- [~] Build all 100 powers from the power list (`docs/POWERS.md`, `docs/wiki/god-powers.md`) — in part 2026-11-30: all 100 in content/game/powers.dnat with tier, cost and stage; 62 act on life (grow, kill, advance, mutate, gene, carry-genes, steady, split, merge), the management five act (census, gene scan, watcher and forecast answer in the hand; sanctuary shields its regions from kills and disasters); their physical side on the world (heat, water, land, air) is the engine's, asked of Unity Universe (#0292); lure, scare and migration move life, the civilisation miracles act on thinking life (omen, miracle and trade wind move it on, discord kills a share, a dark age sets it back, rebellion splits it); the space powers on whole worlds and the physical side are Universe's (#0292): the land miracles shape the ground (raise and lower land, quake, volcano, island, sinkhole: 91c10af); heat, water, ice, sea, air, strikes, star and orbits next
  - Names as decided, including #4 Starshine and #81 Stellar Flare ("Starshine + Stellar Flare (Suggested)").
  - No direct DNA editing: "no direct edit besids using powers to influence things to happen".
- [ ] 100 nudges, each driven by its powers (`docs/wiki/nudges.md`)
- [ ] Unlocking powers with points from the amount of life in your galaxies
  - Each power unlocks at exactly one stage. The 5 starters are at stage 1. The table is in `docs/wiki/god-powers.md` and `docs/wiki/stages-of-life.md`.
  - 100 unlock points = the 100 stages of life: "Stages + ranked tiers (Suggested)".
- [x] Paying for powers by harvesting life: "maybe u have to harvet life and later on u get the intelligent sure intelligences using their powers to harvest life for you" — in part (found built): souls come from life's deaths and the god's Reap by hand, and every miracle is paid in souls; and 2026-11-30 thinking life harvests for you: where a thinking kind lives its hunting, farming and herding take a share of the other life there (up to a twentieth each thousand years), and those deaths pay souls
  - The currency is **Souls**. Cost = tier × area × strength. 100 tiers, T1–T100. T81–T100 have cooldowns.
  - Replaced (LAW 17, DESIGN 774): no cooldowns: "new law, no timers in game, i hate them and they just wast time its consective advadncment not timers"
  - Harvesting is slow and shows as a glow that scares intelligent life. Mass deaths give lots of souls.
  - Read right (DESIGN Round 24): only natural death pays, reaping included; murder by a thinking killer pays nothing (see R22 below).
- [ ] Build the Dark Harvest system: 100 methods, each gated by age, pushed by powers, paying souls per death (`docs/wiki/dark-harvest.md`)
  - Now the machine-loving god's path, paying power from their stars (DESIGN Round 24; R22 below)
- [ ] Endgame: intelligent life harvests life for its own needs, spreads and uses up nutrients and resources: "since all life is like a virus advanced forms seprad and use up avasil nutrientrs and resources and have to spread. jsut liek real life"
  - 100 harvest steps, one per age, with the six big jumps marked.
- [x] Gene powers with good and bad outcomes — in part 2026-11-30: radiation burst and pressure mutate the strands of every kind in reach (a stretch of real DNA changes, good or bad), immunity, size, senses and instinct push one trait, one time in four the other way; viral gene carry moves genes; steady genes keeps a kind's letters, split branches half a crowd off as a new kind, merge crosses two close kinds into one, lifespan pushes the coat (survival)
- [ ] Life starting from the player's first action
  - Starting toolkit: lightning, heat (fire), cold, water, spark of life, add genes, and add elements: "option one but things like add genes add elements ect ect real life so full perioditic table of elements".

### R12 — Time
**Spec:** `wiki/systems/r12-time.md`, `docs/wiki/time.md`, `docs/wiki/milestones.md`

- [ ] Automatic speed jumps at headline milestones only
- [ ] Milestone generator: 100 milestones per stage, built from the top-100 lists (10 families × 10). Milestone 100 is the headline (`docs/wiki/milestones.md`)
  - "Built from the 100 lists" / "Only each stage's big one (Suggested)"
  - Drops to 1× with a short cinematic. Can be turned off.
- [ ] Balancing so a game reaches space in about 4 to 6 hours
  - Each stage has its own years-per-second.

### R13 — Game shell
**Spec:** `wiki/systems/r13-game-shell.md`, `docs/wiki/hud.md`, `docs/wiki/menus-and-settings.md`, `docs/wiki/controls.md`

- [ ] 18+ rating shown on the store/release page, installer and main menu: "this is a 18 plus game"
- [ ] Open-ended play: "open ended till u resarts to get a new world and galaxy"
- [ ] Non-intrusive HUD, world fills the screen: "and we havent talked about the hud much but it should be intrusive so the game window is as big as possible and everthing is click to open and click hold drag to move and everything is properly wow type of game paly action bar buiold your own with setting and wiki and you main curancy and coutnes and time at the header and all of that and things like the element tree and abilityis to add things liek them and water and head with painter tools and brush sizes unlockable as time goes on making things like harvest and powers effeect bigger areas as time goes on and life stpreads"
  - [~] Header bar: settings, wiki, souls, life, harvested, score, time controls, date — in part 2026-11-30: the strip (top middle) holds souls, stage, the years, where, life here, and score with life and harvested; settings and wiki are in the menu; time controls still to come
  - [x] Build-your-own WoW-style action bar, drag-to-slot, rebindable hotkeys, cooldown sweeps (no cooldowns now: LAW 17) — in part 2026-11-30: drag-to-slot built; hotkeys 1 to 0, - and = pick the first toolbar's slots, rebindable in layout.txt (UniverseView.Ui.BarKeys), live through Universe's GameKeys seam (c00b34d); bookmarks on Shift+1..9; no cooldown sweeps (LAW 17)
  - [x] Click-to-open panels, click-hold-drag to move — done (checked against the code 2026-11-30): UniverseView.Ui.cs: the menu opens every panel, each drags by its body and has a close mark, kept in layout.txt
  - [ ] Element tree panel (periodic table)
  - [ ] Painter tools: element, water, heat, cold, gene, power, harvest brushes
  - [x] Brush sizes unlocking as time goes on and life spreads, with bigger areas for harvest and powers — done (checked against the code 2026-11-30): area opens one step every 11 stages, strength every 12; reaping reaches one ring further
- [~] Main screen — in part 2026-11-30 (seen in a picture): the landing page holds the seed, Continue, A new universe, Load, Wiki and codex, Settings, Credits and Quit; Multiplayer and Genebank + Leaderboard wait on those being built
  - New World, Continue/Load, Multiplayer, Genebank + Leaderboard, Wiki, Settings, Credits, Quit.
- [~] In-game wiki of everything — in part 2026-11-30: the codex opens "The wiki: N pages" (docs/wiki beside the game or above its build folder), a page read in the wiki panel as plain text, the wheel turning it; every list in the codex; the release ships docs/wiki beside the exe; still to do: links between pages
  - Reads the same pages as `docs/wiki/`.
- [ ] Settings
  - Graphics, Sound, Controls (every key can be rebound), Gameplay, Online, Accessibility.
- [x] Save, load and quit — done 2026-11-30: Save, Load and Quit on the landing page and the Esc menu, one file a save in saves/ (GameSave, a CRC on every chunk), Continue opens the newest, and autosave every ten minutes of play and at every headline milestone, each a new file (unlimited slots), never on the landing page, the pause menu or a show run
  - [x] Autosave every 10 minutes and at every headline milestone. Unlimited slots.
- [ ] Controls: mouse + keys
  - WASD/edge pan, scroll-wheel zoom, right-drag rotate, left-click power, Space pause, 1–5 speeds, Esc menu, F1 wiki.

### R14 — Multiplayer
**Spec:** `wiki/systems/r14-multiplayer.md`, `docs/wiki/multiplayer.md`

- [ ] Single player
- [ ] Co-op and multiplayer in one shared world (one player's computer hosts)
  - Join code, up to 8 players, our own reliable messaging over UDP.
- [ ] Seeing each other's cursors

### R15 — Leaderboard and Genebank
**Spec:** `wiki/systems/r15-leaderboard-genebank.md`, `docs/wiki/leaderboard-and-genebank.md`

- [ ] Our own secure web connection code (approved)
  - TLS 1.3, written from scratch.
- [ ] Leaderboard service as a swappable side car: "lets keep it as a side car so if needed we can pop something else in there."
  - Its own small program on the same computer.
- [ ] Sending scores to jsonbin
- [x] Score = life in your galaxy + life harvested: "life in your galaxy and life \"havested\"" — done (found built: src/game/Score.cs, life alive by census plus souls harvested); shown 2026-11-30 in the strip: Score, its two parts and the kinds alive
- [ ] Top players uploading a genome to the Genebank
  - The weekly top three ("Genome of the Week").
- [ ] Bringing a Genebank genome into a world by meteorite
  - Available from the first-life stage on.

### R16 — Shipping
**Spec:** `wiki/systems/r16-packaging.md`, `docs/SETUP.md`

- [ ] (Later) Mac program
- [ ] (Later) Linux program (today: through Wine, with `linux/run.sh` in the zip)

### R17 — Docs (upkeep)
**Spec:** `wiki/systems/r17-docs-and-capture.md`, `wiki/CLAUDE.md`, `docs/WORK-LAWS.md`

- [ ] Fill all 55 image slots with the R4 capture tool
- [ ] Keep README and DESIGN up to date
- [ ] Every push: public docs (README, player wiki, SETUP, HOW-TO-BUILD) carry no work notes, per WORK-LAWS LAW 15: "the wiki is public facing so it doesnt have work note and no public document shall have work note and numbers and stuff in them" / "and make that a law and build it inbto the docs"
- [ ] Keep every wiki page true as code lands: update `last-verified` and flip `status` from draft to verified

---

### Super-review 2026-11-10 — everything not built, every level selectable, one continuous zoom (Gee)
Verbatim: "Okay Unity, Full /super-review we are looking for anything not built yet, zoom levels where nothing is selectable(all zoom incriments)(Ive seen levels whree nothing is selectable  like black and white levels and grain levels and others), bad zoom in s where things just fade together and arnet real infinate zooom, and things just fadeing in and out like sidecar scripts, anything that was stated to be in the Universe and is not in it yet,bad code, any effiecencies that can be added and ineffieciencies that can be fixed, and any thing at all everywhre that you think is a problem, planet and body and space events, and time, and geology, and real matter in side of all bodies thouroughly and fully through everything to putt full atom confluence and continueity through the whole game, have all planets have full elementsla and chemical compositions for the game and anything wells like river lake ocean currents and tempatures. and thing at all whree the simulation is not like the real univers in how all the natural laws needed to simulate every thing and give motions and time fullly, and i tried to turn off gravity but stars didnt explode, not information or text write ups said anything, no planets started flying in straight lines based on angular momentum, i only seee stars moving around black holes and i cant select them, there are lots of things built for different zoom levels but thaey all need to be integral to every level body star blackhole qwark electron atom crystal molecule, all of it, we are missing soooooo much. and write the todo of all the work completely and fully."

Reviewed in the DNA-AND tree (the program's source; Universe's `src` is its synced copy): `src/shell/UniverseView.cs`, `src/shell/MatterView.cs`, `src/render/Pipeline.cs`, `src/gen/SpaceGen.cs`, `src/gen/PlanetTerrain.cs`, `src/sim/*`, `content/*`. Line numbers are DNA-AND's at the time of review. Every item was checked against the code.

#### The order: sets built whole, one push at the end of each set
Verbatim: "wow thats alot of fuck ups... lets make sure we actually do thing in proper oreder and do them in logical order and sets before pushing so we harnt trippling our work needed to be done making pushes after every change"

Each set builds on the one before it, so nothing gets built twice. A set is coded in full, with every affected doc, and gets one feature → develop → main cascade and one push to every remote at its end. No push in between.

1. **Set 1 · Foundation: the one tree and its data (D, H, the data half of E).** (done and pushed 2026-11-10; its items in FINALIZED) One tree of things from the web to the quark, each child made from its parent. Split `UniverseView` and `MatterView` into a scene tree, a pick service, a card builder, a tour runner and drawers. Content becomes dictionaries loaded once. The per-frame allocations go. Every body gets its own make-up and its layers in content (rocky crust, mantle and core; white dwarfs, neutron stars, comets, asteroids). The Universe `src` is synced. *Everything after this sits on the tree, so it comes first.*
2. **Set 2 · Matter on the tree: every level real, pickable, never faded (B, C, the dive half of E, the GPU half of H).** (built and pushed 2026-11-10; its finished items in FINALIZED, its looks waiting on the test) The matter view reads the layer you are in for any body, with no hand-set cases. The grain face's band gets real features. Picks go by pixel size, and no point is made up. Holes, nebulae, shells and web points become pickable. One atom model is refined at every scale, and every crossfade goes. The matter's points move onto the card. *This needs the tree and the layers from Set 1.*
3. **Set 3 · Motion and time: live gravity, then gravity off on top of it (G, A).** (built and pushed 2026-11-10; its finished items in FINALIZED, the rest open below with what remains) An N-body step for the open system, with calm motion replaced by true places. Galaxies rotate. Gravity off then carries every body straight on from its live velocity: holes' discs and swarms, local and cluster stars, rings, belts and tails. Every star bursts by its own pressure, worlds lose their air and seas, the words show at every scale, and turning gravity back on lets everything fall back. The expansion of space and the space events come too. *A comes after G so the gravity-off code is written once, on the live velocities, not twice.*
4. **Set 4 · Worlds alive: water, air, heat, rock through time (F, the atmosphere and sea halves of E, geology).** (built and pushed 2026-11-10; its built parts in FINALIZED, what remains open below) Weather, plates, the core and the air run for the world you are at. Rivers flow downhill, lakes fill their basins, ocean currents and tides are built. Temperature maps cover land, sea and air. The air is layered by height, and seas get their salinity and their kinds. The surface ages with time. *This needs Set 1's make-up and Set 3's time.*
5. **Set 5 · The audit and the docs (I).** (done and pushed 2026-11-10, released as 0.1.1) Every content entry is checked as either built or saying it is not. Every public doc and wiki page is checked against the program. Then the release.
#### A · Gravity off: "i tried to turn off gravity but stars didnt explode, not information or text write ups said anything, no planets started flying in straight lines based on angular momentum, i only seee stars moving around black holes and i cant select them"
- [~] (Set 3: built: the card given the seconds since gravity went off, and every point of a hole's disc, swarm and torn star going straight on from where it was then at the velocity it had there (worked out from its own motion over a hundredth of a second), the clickable swarm stars the same; waits on the test) **CRITICAL · `Pipeline.cs` 102-150 · a black hole's disc gas, its swarm of stars and its torn star never see the switch.** Their orbits are worked out on the card from `misc.x` and `extra.y` with no gravity term, so with gravity off they keep circling the hole. Fix: pass the off-time into the hole's constants. Past it, carry each point straight on along its tangent at its orbital speed: the disc at v = sqrt(GM/r), the swarm at its Kepler speed at the anomaly it had when gravity went.
- [~] (Set 3: every star round you swells with gravity off by its own free-fall time from its kind's radius and mass (the main sequence's mass from its light where none is given): a star like ours doubles in 53 minutes, a white dwarf in 5 seconds, a neutron star in a sixth of a millisecond, each bigger and thinner; a galaxy's far points, each standing for many stars smaller than a pixel however swollen, and a cluster's stars remain) **HIGH · `UniverseView.cs` 4672-4680 `StarSwell` · only the open system's star swells.** Every other star is left whole: the stars round you, the cluster's stars, the galaxies' stars, the white dwarfs and the neutron stars. Fix: each star swells by its own free-fall time, and the galaxies' points are scaled by it on the card. Degenerate stars (white dwarfs, neutron stars) burst at their own pressure.
- [~] (Set 3: the stars round you carry straight on with gravity off at their own speeds against yours (their peculiar velocities, about 20 km/s each way, fixed per star), drawn and picked where they have flown to; a cluster's stars the same, at their cluster's own spread of speeds (about 10 km/s in a globular, 1 km/s in an open cluster), render by scale) **HIGH · the stars round you (`_localBuf`, `UniverseView.cs` 1575) and a cluster's own stars (1685) never move at all with gravity off.** Fix: give each its galactic orbital velocity and carry it straight on.
- [~] (Set 3: a belt's rubble goes straight on along its tangent at its orbital speed from where it was when gravity went; a world's rings fly apart in their own plane, each piece at its own speed round the planet (the inner faster); a comet's tail stays, pushed from its star by light, not held by gravity; the orbit lines still drawn) **HIGH · rings, belts and tails stay on their orbits with gravity off.** A moon carries its planet's speed plus its own, but the rings, the belts' haze (4084) and the comets' tails keep circling. Fix: every orbiting point goes on its tangent, and rings spread out into a straight-moving sheet.
- [~] (Set 3: a gas giant swells by its own free-fall time as a star does (Jupiter doubles in about 55 minutes), drawn bigger and thinner; a rocky world keeps its shape, its card saying its air streams off at about its sound speed (its edge so far out) and its seas boil as the pressure falls below water's own; the air's shell drawn thinning and the seas drawn going remain, with the worlds in Set 4) **MEDIUM · the planets, their atmospheres and their seas are not blown apart with gravity off.** A rocky world is held together by its rock's strength; a gas giant and an atmosphere are not. Fix: atmospheres and seas boil off at their sound speed; gas giants expand like the stars; small bodies keep their shape.

#### B · Levels where nothing is selectable: "zoom levels where nothing is selectable(all zoom incriments)(Ive seen levels whree nothing is selectable  like black and white levels and grain levels and others)"
- [~] (Set 2: ferrihydrite clusters, 2 to 6 nm, fill the one size the surface's real things missed; each size's census now on the card and in the zoom log, so a size still empty shows) **CRITICAL · `MatterView.cs` 1651-1663 · from the grain's face down to a few atom spacings, the only picks are a 5 × 5 grid of invisible "spots".** That band runs from about 300 µm down to 4 nm and covers the grey "black and white" levels below light's wavelength. Nothing real is there to select. Fix: at every decade of that band, put real things made from the mineral itself: terraces and steps, crystal domains and twin boundaries, dislocations, pits, inclusions, adsorbed molecules, a water film. Each one is drawn, pickable and on the card.

#### C · Fades instead of a real infinite zoom: "bad zoom in s where things just fade together and arnet real infinate zooom, and things just fadeing in and out like sidecar scripts"
- [~] (Set 2: no cross-fade: the galaxies made in full to one distance, the web's light from there on, its light matched to theirs at that distance (the real galaxies per volume times each one's light on screen against the web's points per volume times each point's, measured from both when the web is made, written to the zoom log as WEBMATCH); waits on the test: if the match is off a shell will show there, and the log gives the numbers to set it right) **HIGH · `UniverseView.cs` 3939-3945 · the galaxies made in full fade out while the web's glow fades in over the same span.** That is a crossfade between two pictures. Fix: one representation: each web point is the galaxy, refined in place into its stars as you come in.
- [~] (Set 2: the planets' and moons' fade-in gone: each as bright as it truly is from where you are (its apparent magnitude from its albedo, size, its distance from its star and from you, and its phase; Jupiter from Earth -2.7, as measured), drawn by the eye's sense of brightness, full from magnitude -1, gone past about 7; the orbit lines and belts still fade in with the system) **HIGH · `UniverseView.cs` 4083-4106 · a system's planets, moons, orbits and belts fade in from 2,000 AU to 500 AU.** They are there all along. Fix: draw them at their true brightness at every distance, keeping the brightness of anything smaller than a pixel. Never fade them by distance from the star.
- [~] (Set 2: the system's planets and moons, and the stars round you, each its apparent magnitude on one scale (a geometric albedo for every kind of world; each kind of star's light from its radius and temperature); the stars round you no longer faded with the view or as you leave the galaxy: they dim with distance as the sky's stars do; the galaxies' points and the web stay on their own glow, matched where they hand over (WEBMATCH)) **HIGH · one brightness for every point of light (found in Set 2):** the system's planets fade in by how near their star you are because nothing gives a planet or a star its real brightness. Spreading a too-small planet's light over the smallest dot (its disc's area over the dot's) was tried and taken back: it made Earth seen from 1 AU two thousand times too faint, where in truth it is among the brightest points in the sky. Fix: every star and planet its apparent magnitude from its real light (a star's luminosity; a planet's reflected starlight by its albedo, size, its distance from its star and from you, and its phase), drawn through one exposure for the whole view; then the fade-in goes
- [~] (Set 2: no fade: the glow stands for the world only until its ground is made and ready to draw (from forty radii), then the ground is all there is of it; waits on the test: at forty radii a world is about 60 pixels across, and if the lit ground and the flat glow differ there it will show) **HIGH · `UniverseView.cs` 4109 · a world's glow fades into its ground from 40 to 20 widths.** Fix: the ground is the glow: one surface whose detail refines.
- [~] (Set 2: every nebula of the galaxy drawn at every distance it can be seen from, out to four hundred radii, grown on the card from its seed in its kind's shape (shell, filaments, knots; oxygen kept to the middle), its light kept by its size on screen: no nearest six, no fading in; the planetary nebula's white dwarf and the hot young stars of emission and reflection clouds drawn in it, each star in one of the knots the card grows the gas in; waits on the test) **HIGH · `UniverseView.cs` 3788 · nebulae fade in from six radii to three, with a far marker standing in beyond.** Fix: the same cloud at every distance.
- [~] (Set 2: the sky there at every size, gone only where something truly stands between: rock all round you below a world's ground, the plasma inside a star, a neutron star's crust; on a sea bed the sky's light through the water above falls off with depth (1% at 200 m, clear ocean); waits on the test: the sky and its galaxies were never drawn behind the matter before, so anything amiss there will show) **HIGH · `UniverseView.cs` 4351 `_sky` · space behind fades away at the very small.** Fix: the sky stays the sky; only the matter in front blocks it.
- [~] (Set 2: no hand-overs left in the matter: every atom one drawing at every size (its electron density, DESIGN 740), the atom you are at the same with its own electrons and orbitals from eight widths in, the bonds the same at every size, and the grain face's tiles never faded: once the atoms are drawn they are the crystal's body below them, its floor; waits on the test) **HIGH · `MatterView.cs` 1668-1694, 1720-1724, 1731, 1763, 1799-1802, 1833 · every matter level hands over by a fade between two drawings.** The grain face's cells are "two at a time, blended". The lattice's clouds fade out as the atom systems fade in. The atom drawn among the others fades out as its inside view fades in, and the nucleus has its own near-fade. Fix: one atom model drawn at every scale, with the same electrons and nucleus at every size, refined (more orbital points, nucleons resolved) instead of swapped.
- [~] (Set 2: built, waits on the test: each atom its electron density, one record on the card, neighbours overlapping, its light kept by its size on screen; ions by their ionic character (Pauling) between each atom's own size and its ion's (Shannon 1976), on its card; the matter's own light: photons drawn exactly from Planck's spectrum at the place's temperature (the ground's, the layer's, the plasma's), each in its wavelength's colour, infrared to gamma, those over the atom's first ionisation energy (NIST) pulling its electron off, the card giving the peak and the share that ionises. The ground's temperature is its star-only value until Set 4's real surface temperatures; a cloud's temperature is not known yet) **The one atom model at every size: overlapping electron density, true to the valence electrons, charges and ionisation, with real photons from infrared to gamma** (asked: which one model, given DESIGN 343's "two orb eyes"): "opotion one true to actual outer valence elcrions and charges and ionatiosn and all of that for reall photon and ionation of full wavelengths from infrared to gamma". Every atom at every size as its electron density, its outer (valence) electrons spread so that neighbours' clouds overlap into the solid's continuous sea of electrons (never separate lobes); ions as they are (an ionic crystal's electrons moved from one atom to the other, each ion its own size and charge), shared electrons between covalent neighbours; its light energy-kept (an atom's light by its size on screen, so the lattice never whites out from afar); the atom you are at its own orbitals within it; light given off and taken in as real photons at their wavelengths, infrared to gamma, and ionisation when a photon carries enough. Replaces the far glow, the near look and their hand-over (DNA-AND DESIGN 740)
- [~] (Set 2: the card's cut moved from three fade distances to seven, where the light is under half a percent; but the web's light is only built out to 6.75 billion light-years (UniverseView.Cosmos.cs, 1.5 times its 4.5-billion reach), so it still ends at a seventh of full brightness there: the light built out to the visible universe's horizon remains. Tried and taken back: a fifth of the points spread thinner out to 14 billion light-years, each carrying the light of those it stands for, gives the same glow but at its inner edge every point nine times brighter than its neighbours, a ring of specks; seamless needs about 2.2 times the points, so the light out to the horizon is made on the card from the web's density (GPU first), with the matter's points on the card. Weighed for the card: seamless out to the horizon needs about two million more points; worked out on the card every frame that is some three hundred million operations a frame (each point six corners, each checking twenty-seven cells of the web), made on the processor it is three million billboards (the matter view once had the card stop answering, the driver reset, at one and a half million); held for the test: the edge there now is a faint reddened fall to a seventh of full, which may not show) **MEDIUM · `Pipeline.cs` 70-78 · the web's points fade by distance, with a hard cut at three fade distances.** Fix: true brightness by distance (inverse square, with the expansion's redshift) and no cut.

#### D · One ladder through every level: "there are lots of things built for different zoom levels but thaey all need to be integral to every level body star blackhole qwark electron atom crystal molecule, all of it"
- [~] (Set 2: built: Page Down and Page Up through a solid world's layers to its middle; the matter there its layer's own, from the world's own make-up, the same scatter its card gives; inside the rock its crystal goes on above you as well as below, nothing lying on a face; the card the layer, depth, heat, pressure and density. Waits on the test) **Each level made from its parent, at every body (the rest of Set 1's one-tree, layer-reader, own-make-up and interior items, now in FINALIZED):** the matter view reads the layer you are in at any body (no hand-set cases: a star's plasma, a giant's layers, a neutron star's crust, a hole's inside), its grains from that layer's mix and the world's own make-up, and the dive goes down through a world's crust, mantle and core to its middle (Set 2)

#### E · Real matter inside every body, every planet's own chemistry: "real matter in side of all bodies thouroughly and fully through everything to putt full atom confluence and continueity through the whole game, have all planets have full elementsla and chemical compositions for the game"

#### F · Water, rivers, lakes, currents, temperatures: "anything wells like river lake ocean currents and tempatures"
- [~] (Set 4: a world's drainage made once (src/gen/Drainage.cs): forty thousand points over its sphere, every basin filled to its spill (a priority flood), each draining to its neighbour downhill, the rain gathered down every path; rivers where enough has gathered, as wide as 0.002 km times the root of the basin in square km (the Mississippi 3.6 km, the Amazon 5), their banks keeping the placers; the great rivers only (points about 110 km apart on an Earth): the small streams on a finer map near you, and the rain by the climate, remain; waits on the test) **HIGH · `PlanetTerrain.cs` 740-750 · rivers are noise lines ("thin winding channels" from `Fbm`) that do not run downhill.** Fix: water flows from the height field (rain, drainage, streams merging into rivers, out to the sea), at every scale of the ground.
- [~] (Set 4: lakes where a basin fills to its spill, their water flat at that level (the same drainage map); waits on the test) **HIGH · lakes are not built at all** (there is nothing for them in `src`). Fix: basins found from the height field fill up to their spill height, ice-covered where it is cold.
- [~] (built, waits on the test: the day's swing held down by the ground's own warmth as well as its air's (its thermal inertia, about 250 for rock and soil, 50 for an airless world's dust, over the day's skin: Mars about 120 K, real about 80, its dust storms and thin-air dust not counted); each world's axial tilt from its seed by a content law from our own system's eight planets (content/physics.dnat @law axial-tilt: mostly 0 to 30 degrees, one in seven 60 to 180), its season by it (summer near the year's mean of its latitude less its tilt, winter plus it, the stored heat taking four tenths off), its day's swing by its air's radiative time against its day (Earth about 12 K, the Moon's 290), warmest about two in the afternoon; on a spot's card and in the matter's light) **A world's temperature by season and by day and night (the rest of Set 4's temperature item, now in FINALIZED):** its axis's tilt over its year, its day side and night side, and how fast its ground and seas take up and give back the heat

#### G · Natural laws, motion and time: "and thing at all whree the simulation is not like the real univers in how all the natural laws needed to simulate every thing and give motions and time fullly"
- [~] (Set 3: gravity a live force in the open system (src/gen/SystemGravity.cs): the star and every planet and moon pulling on each other, a symplectic leapfrog at sixty steps to the quickest closest pass, started from their Kepler orbits with each planet's pull from its moons' orbits; checked on paper: Earth with Jupiter for a thousand years, energy kept to two parts in a hundred million; past a frame's 200,000 steps (time too fast) Kepler stands in; the small bodies round the star and far systems still on Kepler) **HIGH · every orbit is fixed Kepler** (`UniverseView.cs` 1466-1490, `SpaceGen.cs` 540). No body pulls another, no orbit precesses, and there are no resonances or captures. Fix: the U12 live-gravity task: an N-body step for the open system (symplectic, in double precision), with Kepler kept only as its starting state and for far systems.
- [~] (Set 3: every disc galaxy turns, its stars round its middle at the rim speed of its flat rotation curve (content/physics.dnat rim-speed-km-s), the inner faster so the arms wind, you riding round with your own stars; worked out on the card, and its stars picked where they have turned to; stops where gravity went off; a galaxy's clusters and nebulae, its colliding and merging, remain) **HIGH · galaxies do not turn, collide or merge, and their stars do not orbit the galaxy's centre over time.** Fix: rotation curves from each galaxy's mass, dark matter included, visible over millions of years at the time rates.
- [~] (Set 3: classical novae (about fifty a year in a galaxy like ours, the white dwarf going on) and kilonovae (two neutron stars merging, about one in ten thousand years, GW170817's kind); the open system's star's flares (content/physics.dnat @law flares: so many a day by its kind, red dwarfs many, a star like ours a few a month; their energies by the power law, E to the minus 1.8; each at its own place on its face, rising in a minute, fading over its minutes; on its card) in the same event list as the supernovae, each kind its own rate in content/physics.dnat, named and carded as itself; found and fixed with it: the event list had walked year by year through every year time ran past (a freeze at the faster times) and is now made afresh for its window; gamma-ray bursts on a blast's card (one in a hundred stripped-core supernovae a collapsar with a long burst, every kilonova a short one, its jet's way by its seed and whether you were within the few degrees that see it, content/physics.dnat @law gamma-ray-bursts); each star's wind on its card (content/physics.dnat @law winds: a star like ours 2e-14 solar masses a year, a red supergiant 1e-5); impacts on the world you are at with the game's time (src/sim/PlanetImpacts.cs, as on DNA-AND's worlds, no life to harm), each great crater, 8 km and up, put into its ground, the strikes and the dust's dark years on its card (star birth and ageing: the Render by scale list)) **HIGH · space events · supernovae exist (`UniverseView.cs` 640-800), but flares, novae, kilonovae, gamma-ray bursts, impacts, stellar winds, star birth in nebulae and stars ageing off the main sequence never happen in the universe view.** Fix: one list of events per scale, from the content's laws, each pickable and carded.

#### H · Code and efficiency: "bad code, any effiecencies that can be added and ineffieciencies that can be fixed"
- [~] (Set 2: the atoms now one record each grown on the card (their electron density), the nebulae grown on the card from their seeds, the orbitals already were; the grain face's tiles and cells and the electrons of the atom you are at still made on the processor, with the web's light out to the horizon, after the test) **HIGH · the matter's points are built on the processor each frame** (`Build` → `Add`, up to 1.5 million `StarVertex` uploaded), against the GPU-first law. Fix: generate the lattice, the electrons and the grain cells on the card from their seed and the view, as the hole and the orbitals already are.

#### I · Stated to be in the universe and not in it yet: "anything that was stated to be in the Universe and is not in it yet"
- [~] (Set 5: the climate, air, seas, tides, currents, rivers, lakes, core and plates built as code in Set 4; the entries that describe them marked words only in the content audit and on the in-game How it works page; ice ages and climate zones as worked-out things remain) **HIGH · the climate content (currents, tides, the water cycle, ice ages, climate zones) and the geology content are described but not simulated in the universe** (see F and G). Fix: each `@` entry is either running or marked "words only" in the in-game pages.
- [ ] **MEDIUM · still open from U12: the fields particles are waves in; light below its wavelength; the waveform carrying every field; gravity as a live force.**

### Render by scale (Gee, 2026-11-10)
Verbatim: "this and other thing like it arnet done yet: small streams, ice ages, galaxy collisions, and stars being born and ageing. u just need to figure render scale as aany one still image is easily rendered  small streams, ice ages, galaxy collisions, and stars being born and ageing."

Each worked out only where you are and at the detail your view needs (any one still image is easily made), never for the whole universe at once.

- [~] (built, waits on the test: src/gen/LocalDrainage.cs, a 256 by 256 map forty times your height across (at 10 km up 400 km wide, points 1.6 km apart; at 100 m, 4 km and 16 m), made in the background and the ground remade with it, streams from about half a square kilometre drained, ponds in its hollows, banks keeping the placers) **Small streams:** "this and other thing like it arnet done yet: small streams, ice ages, galaxy collisions, and stars being born and ageing. u just need to figure render scale as aany one still image is easily rendered  small streams, ice ages, galaxy collisions, and stars being born and ageing.": a fine drainage map round you, its spacing by your height over the ground, its streams and brooks down to what your view can show, the great rivers from the world's own map
- [~] (built, waits on the test: each world's ice line from its own climate, where the year's mean falls to 263 K (src/gen/Climate.cs IceLineSin: Earth about 60 degrees), swayed by its orbit's cycles (100,000, 405,000, 41,000 and 23,000 years, each in its world's own phase, their sum over Earth's measured range of about 6 K, set to that record), the ground remade as the ice moves (at most every five seconds watched), on every world's card) **Ice ages:** "this and other thing like it arnet done yet: small streams, ice ages, galaxy collisions, and stars being born and ageing. u just need to figure render scale as aany one still image is easily rendered  small streams, ice ages, galaxy collisions, and stars being born and ageing.": the world's ice line moving with its orbit's cycles (eccentricity about 100,000 and 400,000 years, its tilt 41,000, its wobble 23,000), the ice sheets growing and going with them
- [~] (built, waits on the test: src/shell/UniverseView.Collision.cs: the galaxy you are near and its nearest within fifteen of their widths falling together from rest by their pulls (softened point masses, each its mass from its size and dark matter; a pair like ours and Andromeda meeting in about ten billion years), a little off line by their seeds; their 2,500 far stars each test stars started on their circles, stepped through both pulls (Toomre and Toomre 1972), so tails, bridges and the merger come of it; drawn so from outside them, on the galaxy's card; inside one, its own stars as before) **Galaxy collisions:** "this and other thing like it arnet done yet: small streams, ice ages, galaxy collisions, and stars being born and ageing. u just need to figure render scale as aany one still image is easily rendered  small streams, ice ages, galaxy collisions, and stars being born and ageing.": the galaxy you are near and its neighbour falling together by their pulls, their stars worked out as test stars in the two galaxies' fields (Toomre and Toomre 1972), so the tidal tails and the merger come of the physics
- [~] (built, waits on the test: src/shell/UniverseView.Lives.cs: every main-sequence star round you its own mass and age, on its main sequence for 10 billion years times its mass to the minus 2.5, a tenth of that again as a giant (a red supergiant from eight solar masses), then a white dwarf, a neutron star or a black hole by its mass, drawn in that kind's colour, size and light; a nebula's young stars born one by one over three million years either side of the start, the ones born so far drawn; a star's card and its name by its kind now; a massive star's end its own supernova at its own place and time among the galaxy's events (a II-P to 25 solar masses, a stripped Ib/c past it), its remnant left there; each star's life by its own lasting id, never its place in the list) **Stars being born and ageing:** "this and other thing like it arnet done yet: small streams, ice ages, galaxy collisions, and stars being born and ageing. u just need to figure render scale as aany one still image is easily rendered  small streams, ice ages, galaxy collisions, and stars being born and ageing.": every star round you its own age and mass, living its main sequence (about ten billion years times its mass to the minus 2.5) then swelling to a giant and ending as a white dwarf, neutron star or black hole; new stars born in the nebulae's knots
- [ ] **And other things like it:** "this and other thing like it arnet done yet: small streams, ice ages, galaxy collisions, and stars being born and ageing. u just need to figure render scale as aany one still image is easily rendered  small streams, ice ages, galaxy collisions, and stars being born and ageing.": every item left with "remains" in this list, made the same way, by scale where you are
- [~] (built, waits on the test: the shots' stats said CPU 194 to 516 ms a frame, the card 28 ms; the processor's time now split by part on the stats card ("CPU parts") and written to last-run.log for any frame over 50 ms (src/platform/Stats.cs, GpuLog.Pass clocking each pass), so the next run says what is slow; meanwhile each star round you has its life worked out once for its list instead of every frame, the stars round you checked for their own supernovae only when they or the years change, and the sea card's basin and bay found once for the spot instead of every frame; the 4K clip (clip-down 1) and the screenshots counted in the shots' CPU figure, now their own part; and by scale where you are ("so is the efficiency of time fixed ie only displaying shit at scale properly .. ie we dont need to generate atooms when on 100 million light year scale"): the galaxy you are near no longer works out its hundred thousand years of supernova remnants (shells some tens of light-years across) unless one would be a pixel from where you are, only its last few years' light further out, as every other galaxy; the matter (atoms, grains) was already 0.0 ms at a galaxy's scale in the shots; then ("its worse now its like 15 secs to ever sec recorded"): the run's own log (build/last-run.log) named it: "asteroids and comets" 300 to 490 ms a frame, which is the nebulae' pass: from outside a galaxy every one of its nebulae within 400 of its radii was asked for, past the 512 clouds kept, so hundreds were remade from their seeds every frame; now the 256 biggest on screen only (the rest a few pixels, their light the galaxy's own points); and each galaxy's supernovae looked over only when the year changes (20 ms a frame before)) **The tour running at a seventh of its speed:** "i took some pics... major problems its runing at 1/7th speed like each second of recording it taking 7-8 secioonds"
- [~] (built, waits on the test: the first galaxy of that tour (a peculiar galaxy, a compact elliptical 617,354 light-years off) was drawn as the collision's 2,500 test stars instead of its own points, so it looked like the galaxies behind it; now a pair is drawn by the collision only once within two of their widths together, where their tides show, and each is drawn whole before that) **The galaxy's stars lost against the galaxies behind it:** "and it looks shitting i cant see galaxy stars compared to backgoround galaxies at scale of first galxy focus in the tour"

### R22 — Synthetic life, and god, life and synthetic life fighting for control (Gee, 2026-11-29; DESIGN Round 24)
> "the addition we need to add to is that life eventual makes artificial lifein therei advancement sometimes its helpul some times they are bad sometimes they go on biological wiping sprees until stopped by the life more powerful thats intelligent or the help of the player(gods). so we need to update all the plans layouts styles and write ups and public docs for all the dna and projects design todo and plans and blureprints and archetecture and road maps and designes and readmes in full(a job like this is for you) DESIGN." / "goes in with the whole god life and synthetic life fighting for control" / "and use ask me questions to fill in all the balcnks like how each will have its ouwn unique advantages and disadvanctages tailer throughout the full sturcture of the game/simulation"

- [x] Every doc written for it: DESIGN Round 24 (every answer verbatim), ROADMAP R22 to R24, this TODO, the players' wiki (new `docs/wiki/synthetic-life.md`; the rule and souls read right in god powers, souls and harvesting, the Dark Harvest, getting started, the playthrough, multiplayer, the tech tree, ages, the glossary, the wiki's home), the builders' wiki and the readme (DESIGN 770)
- [ ] Synthetic life made by life's own tech: "From their own tech (Recommended)" (any intelligent species, from computing, robotics and AI; never guaranteed; built in its makers' image)
- [ ] Its mini AIs with "morphing dynamic procedurally getnerated goals and wants with the most extreme ones wanting to wipe out all life not just theri creators and other are benevolant and help the life fight the bad ones"
- [ ] Assimilation: "artifical life is like not individualistic and upgrades like assimilations" ("resources technology" ... "all option 1-4 are good to go": other machines, living bodies, worlds and stars, its makers' knowledge)
- [ ] Spreading like intelligent life: "building dysoin speres and killing machines that spread and expand control just like intelligent life"
- [ ] Tech like god powers within physics: "AI machines basicly with tech and intelligent life too get tech like god powers they just have to obey physics they dont have omnipresence and such"
- [ ] Orphaned and marooned AIs: "belevolant ais  are tied to thire life that maked them buit can be maroroned and oprhaned and take onb their own goals or even propigate their creatores or be assimulated them selves, this goes for ais and their ais too ie a major node or something destoryed in a abttle ais can become disconnected and form off onther own communications and things like techs flts communications and travels all teches everyone needs and evre isiolsation tryiesd to propiogaste as life does as god said be fruitful"
- [ ] Conquest gives techs by what was conquered: "each has theri own tech lines and concouring anothers gives techs based on the situations and whats concurcures a syththering home world  or a synthertic space orb or cube or nano bots"; conquered machines a resource: "machines are resources that life can use if they concour one"
- [ ] Each side's strengths and weaknesses (DESIGN Round 24 table): "One mind, one weakness", "Never ages, upgrades fast", Needs power and matter, Space is its home / "Many minds, hard to kill", "Heals, breeds, feeds gods", Fragile and slow, Truly invents / "all variations not jsut space is home not jus one mind types, machines break down and age but suere upgrades can make live longer just like medication and healthcare with life"
- [ ] Optimal and deadly ranges for every intelligent and synthetic kind: "with enough tech u can live anyehre(around a black hole star's planets... or on a hot mercurs or a frozen pluto. this goes for each intelligent life and sythetic each having optimal and negative if optimal are ther to the point of death"
- [ ] Machines starve and resist gods: "option 1 & 2" (a machine-held world gives no souls; advanced machines sense and resist your powers)
- [ ] The machine-loving god, fed by "Power from their stars (Recommended)": "gods that take a michine loving line so maybe we will have a point when you discover or your life develops the most extreme ai for you to love it more than life and it maybe feeds you in another way as a open ended end game when like all life dies out and the ais synthe life starts using organics for batteries and cynterfuges ginders to get all the resources from them like iron from blood and calcuim from bone"
- [x] The Dark Harvest made the machine god's path: "option 1, wehn ever one side is left after both being in play u get the option as a god to choose which side u want to stick with" — done 2026-11-30: once life and the machines have both been in a galaxy and the machines hold three quarters of it, a panel asks once: stay with life or side with the machines (player.side); the machine side is paid in power from their stars
- [ ] Choosing a side in multiplayer, "Rivals in one galaxy (Recommended)": "remember this is a multiplayer game and everyone is in the same seed universe based on who set s up the hosted game, so these are moments where everyone playing gets to decide which side they weant to be on when lfie/sythetic life reaches imbalances to where belevolant ai is good and destructive life is bad and everything inbewteen all of those"
- [ ] Top-100 list: 100 kinds of synthetic life
- [ ] Top-100 list: 100 machine goals and wants
- [ ] Top-100 list: 100 machine god powers
- [ ] Top-100 list: 100 synthetic tech lines
- [x] Souls read right in the build: "only natural death gives powers to gods" / "life need to thrive and die naturall off of old age to feed you vilence doesnt give god power" / "natural death is gods power( even a bad death is power, ie prey kill dinner or predator killling diner) but when two intelligent lifes kill each other thats \"murder\" so that doesnt give god power" / "only intelligent life murder doesnt pay "reeping ur life is a big part of the game/simulation" / "Thinking killers only (Recommended)" — done (checked against the code 2026-11-30): Souls.cs: natural deaths (old age, eaten, sickness, starving, disaster, reaping) pay a soul each, murder none
- [ ] The one rule read right in the build: "that rulle is a mis read you can effect life with your powers i just meant u cant tell them what to do liek with controlling them they do their own thing but a volcano in their town with deffinately effect them and varied as liek a rain shower could water crops in the summers and also flood if too many showers"
- [x] Life by advancement only, no stage clock (DESIGN 775, LAW 17; done: StageYears and StageMinutes gone, a line climbs by its own new species, StageSteps): "By advancement only (Recommended)" / "new law, no timers in game, i hate them and they just wast time its consective advadncment not timers" (PlanetLife's StageYears and StageMinutes go; stages open by their headline milestones; time at the player's speed)
- [x] A lone first species can die out at once, so a world's first spark sometimes leaves no life (seeds 11 and 33 in a --set4 --planet 0 --evolve run, before and after the lineage fix): found while checking the life fixes — fixed 2026-11-30: while it is the world's only kind, growth alone can't take its crowd below half (PlanetLife), so a first spark always leaves life; a god's kill or a disaster still can end it
- [ ] The 100 rule at the top level only: "remember the 100 rule but that doesnt go into subcatigories so 100 buildings, doesnt meant 100 windows, that goes for all things"
- [x] No life of any kind until a god starts it: "at first ther is no life of any kind until a god starts it" — so (checked 2026-11-30): every world's life starts with no sparks and steps nothing until a god's lightning or spark of life (PlanetLife.Step, Sparks == 0)

### R23 — The visual upgrade (Gee, 2026-11-29; planned, no work yet)
> "we also will be needing to do visual upgrades to the Universe as currently its kinda mine crafty looking when it needs to look more like nation geographic space photos so maybe a engine and effects vidsual upgfrades and all that stuff we would need to do need to be planned out by you*no work starting yet) use ask me question for all of this."

- [ ] Space: stars, nebulae, galaxies (Unity Universe)
- [ ] Planets from orbit (Unity Universe)
- [ ] The ground: "everything but vegitation and life thats god's job to start that off" (Unity Universe)
- [ ] Camera and effects (Unity Universe)
- [ ] The game's own looks: life and DNA, synthetic life and machines, cities, Dyson builds, every god power (Unity DNA-AND): "Both, split by area"
- [x] The open questions for the creator before any work (ROADMAP R23): answered in DESIGN Round 25
- [ ] The engine revamp, so the laws act on matter: "all of the above need to be sorted in how the egine is revamped to handle a massive upgarde like this and the pysice and laws of naturee actually efficving matter not just drawn gas cloauds that never move and stars swirling ouround black holes that have nor solar system to them and commets and asteriods that are jsut all the same and gravity isnt real and the levels and cordinate system from everything down to atoms all needs solves for the laws and gravity and physics to really work to the extent we can do it not being fake but not needing a super5 computer in the styles the universise is all ready buiolts and is so tiny and small" (Unity Universe drafts the plan)
- [ ] The look from the physics: "star burst and glare and fog and weeathert and smoek and fire and heat and plasmea of stars being buring hydrogne and fusdsion and fission laws and shit for a real dynamic living universe"
- [ ] Frame-rate floor: "30 fps is fine"

### R24 — The UI and information design (Gee, 2026-11-29; planned, no work yet)
> "where you handle the dna and stuff like ui and design of how we are going to fit somemuch information  from cordinalt locations in spoace and of atoms down to god lists and soul counts whats all thetemplet style dynamice prodcedurally way we are going to do EVERYTHING ALL ON OUR OWN FROM SCRATCH NOT USING ANY ONES ELSE WROK AS THE RULES AND LAWS STATE"

- [ ] One template system for every list, panel and view, dynamic and procedural
- [ ] Fitting everything: coordinates and scale from space to atoms, god lists, both currencies, counters, time, the sides and the other players
- [x] What stays on screen (ROADMAP R24): answered in DESIGN Round 25
- [x] Movable hotbars and toolbars: "fully customizable and moiveabr hotbars and tool bars" — done (checked against the code 2026-11-30): up to 3 draggable toolbars built from the journal, each sized in Settings, toolbar sets
- [x] The journal: "a journal like wikei wher u can drag out powers and tool alike widgets and buttons to use as u please" — done (checked against the code 2026-11-30): the journal lists miracles by group; dragged onto a bar, dragged back off
- [x] Everything toggleable and draggable: "all toggleable on off with click like and draggable" — done (checked 2026-11-30): every panel drags by any part and is shown or hidden from the menu, Settings or its close mark, kept in layout.txt (UniverseView.Ui.cs)
- [x] Layout settings: "setting for all kind of things like transpacny placemet templets saves of layouts" — done 2026-11-30: Settings holds each panel's see-through amount, each panel's size, the layout templates (content/game/layouts.dnat), toolbar sets, system stats and Reset; every place and choice saved in layout.txt
- [ ] Still open: how the sides and the other gods show in multiplayer

## TOMBSTONES

- **The self-built Helix toolchain (R1)** was retired in round 20 ("Use C# built into Windows"). The original tasks, verbatim:
  - [ ] Design the tiny first tool, written directly as raw machine bytes, that can turn simple text instructions into machine code
  - Changed: the first tool is a PowerShell assembler (`bootstrap/asm0.ps1`): "Start from PowerShell (Suggested)"
  - Decided: a **hex loader** typed in as raw bytes. It turns a text file of hex digits into a Windows exe. Broken down in `docs/DECOMPOSED.md`.
  - [ ] Use it to build a fuller machine-code writer (an "assembler")
  - [ ] Design our own programming language for the game
  - Decided: **Helix**. Low-level and C-like, with manual memory and no garbage collector.
  - [ ] Build the compiler for our language, written in our own assembler
  - The first Helix compiler (`dnac0.exe`).
  - [ ] Rebuild the compiler in our own language, so it builds itself
  - `dnac.exe`, written in Helix. It has to build itself twice and come out byte-identical.
  - [ ] Teach it to make Windows exes
  - [ ] (Later) Teach it to make Mac programs — "windows only for now"
  - [ ] (Later) Teach it to make Linux programs — "windows only for now"
  - [ ] Write the how-to for building the game with our tools
  - `docs/HOW-TO-BUILD.md` has the plan. Exact commands get added as each step exists.
- **Old per-subject sample tasks (round 6)** were replaced by the ordered "Sample sets" list (galactic scale down, full tree of life). Original text, verbatim:
  - Samples: Intelligent creatures (3 examples × 3 styles)
  - Samples: A handful of other living things (plants, insects, animals, fish, birds) (3 examples × 3 styles)
  - Samples: Space ships (3 examples × 3 styles)
  - Samples: Space colonies (3 examples × 3 styles)
  - Samples: Space stations (3 examples × 3 styles)
- **"Combined score from all the categories"** (R15). Replaced by the creator's round 4 answer: "life in your galaxy and life \"havested\"". The new task is under R15.
- **"Power list (`docs/POWERS.md`)"** (R11). The list itself is done (see FINALIZED). Replaced by "Build all 100 powers from the power list".
- [ ] **Remaining sample sets in the locked style only:** "yup same one the center one is the best, dont need to test them twice". Sets 4–17 show only the DNA-AND style style.
- [ ] **Stuck at the deepest zoom inside the Dyson sphere:** "when i zommed all all the way in to the ground as close as i could get, i got stuck in the ground and couldnt back back up(but that can be solved when we do micorscopic)". Fix with the microscopic set.
- [ ] **Sample sets in proper order:** "okay well we need to do everything in proper order for the full game". The order is elements → microscopic world (viruses, microbes) → kingdoms of life → intelligent creatures → cities → stations, colonies and ships (built from their species).
- [ ] **Elements into the in-game wiki:** "looks good that can go in the wiki once we flush it out with tool tips throughought and propelry gate it all off for balanced play and leveling". This needs tooltips throughout, and gating of everything for balanced play and levelling.
- [x] **Life from more than one start:** "ur lighning bolt can start life again too u can start life in more than one place on one planet". The lightning-bolt power can start life again at other spots on one planet, each strike costing Souls ("not as many times as you like powers take life souls"). Each start is its own lineage in the planet's life simulation and on the tree of life. — so (checked 2026-11-30): lightning or spark of life can start life again anywhere on a world, the first spark free and each one after paid in souls (UniverseView.Game.Spark)
- [ ] **Powers and abilities unlocked by the tech of life:** "like for example u shouldnt be able to use add elements and such until unlocked by life... so alot needs to go into the tech of life and how it all unlocks your powers and abilities". Decided: day one is Fire, cold, water and lightning only; each element unlocks once living things first use it. Still to design and build: what unlocks Add Genes, the Spark of Life power and every other power and ability, and the element-use tracking in the life sim.
- [x] **Life evolves from the primordial ooze:** "and dont forget the whole dna thing.. life evolves we dont start with trees and animals, from the primordial ooze like". Already how the planet life sim works (one spark of simple replicators; everything else evolves); keep it so in every system. — done (checked against the code 2026-11-30): a world starts dead; a spark makes the first replicators, and everything after evolves
- [x] **Full ecology: spread, prey, predators, herbivores:** "life need s top spread too if nutrtients and conditions are favoriable with actual prey peditor herbavor type shit effecting the life outcomes in full ecologoical like game, so when u start u just have viruses that evolve cells and nucleuses and all the way up the chain of life". Built: a food web per region (producers, grazers, hunters, nutrients) and spreading only where nutrients and conditions suit (`src/sim/PlanetLife.cs`). And the nucleus step, 2026-11-30: a single-celled line is plain cells for its first 20 steps and cells with a nucleus after, and only those climb to many-celled life (PlanetLife.NucleusAt, StageOf; the HUD's Life here says "cells with a nucleus").
- [ ] **Life waits for the genome, Genebank and heredity charts:** "well i wouldnt wory about the life just yet we havent built out all the gene bank and shit for the game and how creaturtes evolave and tthe fulll aspect of life and all the genology and heretitanc graphing and tables and charts". Do not tune or judge life outcomes until R7 (genomes), the Genebank, evolution, and the genealogy and heredity graphs, tables and charts are built.
- [~] **The ground you see follows the living planet:** seas, mountain heights, drifting continents and great craters, shown as a whole-planet swap at big moments under a short fade ("Whole-planet swap"; `PlanetTerrain.SwapGround`, `PlanetView.ReshapeGround`); ground pieces split by their size in pixels. Still to do: plate edges are straight lines that cut coasts straight (they should wind and break); new volcanic land; ice sheets drawn; old craters wearing away.
- [x] **One world, one camera, no handoffs (true infinite zoom at any angle):** "tha angular reelation is not correct when zooming into a galaxy as when approaching a galaxies its just instantly pans flat instread of appearoaching at the angle u are currently in relation to the galaxy, stop it from panning flat when zooming into a galaxy and make it real infinate zoom at any angulare relation and vector" / "no handoffs, that is the shit zoom staging i was talking about"
  - [x] One world holding every scale: the universe of galaxies, each galaxy's stars, each star's system, each planet's ground, its life and its microbes, all placed in one shared space (64-bit positions, a moving origin)
  - [x] One camera that flies through it at any angle and direction; zooming moves the camera toward what the mouse points at, never switches views (built the whole way, from the cosmic web to the quarks; it began with the universe and galaxies: `src/shell/UniverseView.cs`, `--world`; the wheel flies along the mouse's line by a share of the distance to the nearest thing, so it slows by itself and never ends; a galaxy fades from its far glow into its own 150,000 stars at whatever angle you come in)
  - [x] What is drawn is chosen by how big it looks from the camera, so things grow smoothly into view (a galaxy into its stars, a star into its system, a planet into its ground) with no pop
  - [x] Detail at every scale from the wavelet levels and mode-E (R4.6), so nothing loads in steps
  - [x] Below the ground's finest piece, the ground's own matter, all the way down: "i love the scale when u go down to um u should start to see atoms and shit not to mention microbes bacteria and viruses, but like i said life isnt built yet". Grains of sand and dust (mode-E), then the crystals of the real minerals that make the ground there (from its resource field and `content/elements.dnat`), then their molecules, then atoms of their real elements; microbes, bacteria and viruses join once life is built
  - [ ] Remove the separate views and their handoffs (GalaxiesView, DeepView, PlanetView switching) once the one world draws everything they do
- [~] **The engine must use the GPU properly:** "and is our engine beffy enough? i see im only using like 2G of GPU and the game is running kinda slow". Today the CPU and GPU take turns every frame (EndFrame waits for the GPU to finish), the ground is built vertex by vertex on the CPU, and points are re-sent each frame. To do: overlap frames (two or three in flight), build the ground and rebuild the wavelet fields on the GPU, keep point sets on the GPU and move them with constants. Built: the ground is built in the background by one worker per core and each frame takes in finished pieces (never waits); 37 to 49 fps at 3818x2074 on a 2 km view. Built since: a frame in flight (`Gpu.BeginFrame`, DESIGN 459), the grain's face and the sand per pixel on the card, the web's light sifted on the card. Still to do: the ground and wavelet rebuild on the GPU, points kept on the GPU.
- [~] **Everything on the GPU:** "why is it so hard for my GPU to simulate such a simple area zoomed in" / "nothing should run on cpu unless absolutely necessary". Move to shaders: the grain faces' shape detail, steps and stains (the CPU sends a coarse grid and the grain's numbers), the waveform (its stored CDF 9/7 octaves uploaded once), mode-E, the stones, the atoms' orbitals and electrons, the lattice; the CPU keeps only picking, the camera and the coarse shape it needs to agree with the GPU.
- [ ] (Later, DNA-AND only) **Habitable means carbon-based:** "and remember habital is only for carbon based life but thats nanother thing for later and for dna and only". The habitable zone is only where carbon-based life with liquid water can live; other chemistries of life have their own zones.
- [ ] (Later) **The rest of relativity:** length contraction, redshift, frame dragging.
- [ ] (Later) **Light rendered truly below its wavelength:** "later when ther is color properly do it"
- [~] **Every body landed on and zoomed into, with its real make-up:** (roadmap R18: DESIGN 486; the small bodies, the stars' surfaces and the neutron star's crust built, DESIGN 546; a star's layers to its core left) "ie i should be able to find a gold astroid or nickle being most common ect ect and zoom infinated on any body or abject" / "stars shoiuld be mostly hydrogen till getting to it heavey m,etal cores ect ect"
- [ ] **A gravity switch: bodies straight on, stars blown apart:** (open: DESIGN 519) "as i dont thinkg galxies are acutally being held togetther buy the laws of nature. like if i has a setting to turn off all gravity.. would stars explode pressures of all bodies zero and every body move to straight line travel... right?"
- [ ] **Screens of the landing page, the installer and the document viewer in the readmes:** (waits on the user's windows: open each and say so, and it is grabbed from the screen) "and we will need screen shots of like the docs viewer and install requirments and installer posints but not alot of screen shots just the main things" / "and landing page"
- [ ] **The Linux path run on a Linux desktop:** (waits on a Linux machine or a Linux user's report) "okay well make sure that path is real"
- [~] **Every document checked top to bottom, every single wrong word:** (done: DESIGN 573; the docs audit's fixes shipped) "make sure all docs are not stale, and when i say "all" i mean it all fucking documents, top to bottom look for single words that are wrong too" / "and we did the comparisons correct for other similar apps and games right? with the chekmarks and write up and stuff all proper and truthfull at how kick ass this application is beeing so samll and doing so much"
- [x] **The Universe's own .claude and workflow files, the ledgers proper to each project:** (DESIGN 575) "yeas the Universe need its own .claude and its own files in it file directory within the danand project" / "so pull the ual repo templet and buuild it all out correctly while kiiping its docs intact" / "not over write existing shit" / "and propelry finalize all the nuniverse todo work weve done in finalizxed makeing sure the todo is only certified still open items" / "proper to each project"
- [~] **The well a complete dilation cone from the mouth to the point at every depth, longer than the hole:** (built: DESIGN 576; waits on the test) "amnnd the black hole graph thing i think u are missing is space and distance in a black hole is strached to infinity so the grid funnel needs to be complete from top to bottom able to see the shole thing when looking down to the pin point or tit big opening looking up" / "its longer than the space that existes the black hole takes up... it stratches beyound the confines of space and time and is a complete funnel from top to bottom at all zoom scalled, and u actuall need to travel a long ways like a long long weays the funnel is a time and distance dialtion cone squeezing down to one point of non space existace"
- [~] **Your own clock against far clocks wherever you are; a world's pull on clocks and a satellite's gain on its card; the far watcher at the horizon:** (built: DESIGN 577; waits on the test) "rtemebre time speeds up further from gravity and slows whenin very high gravity and maybe even stops" / "its why we have time dialtion codes for satilights further from gravity time runs differnt"
- [~] **Every world's own mass, on its card and in its clocks:** (built: DESIGN 579; waits on the test) "mass is not in"
- [~] **The gravity switch:** (built: DESIGN 580; waits on the test) "as i dont thinkg galxies are acutally being held togetther buy the laws of nature. like if i has a setting to turn off all gravity.. would stars explode pressures of all bodies zero and every body move to straight line travel... right?"
- [~] **The rest of relativity: length contraction, redshift, frame dragging:** (built: DESIGN 581; waits on the test)
- [~] **A star's layers down through to the heavier elements at its core:** (built: DESIGN 582; waits on the test) "stars shoiuld be mostly hydrogen till getting to it heavey m,etal cores ect ect"
- [~] **Decay happening before your eyes:** (built: DESIGN 583; waits on the test; the fields particles are waves in stay open)
- [~] **The tour's end: a true figure of what it reached against everything there is:** (built: DESIGN 584; waits on the test) "and at the end of the tour say something acurat like Now youve seen .0000000000012% of the universe. but a real number of total number of destinmnations version the trip the tour takes" / "Vs* not version"
- [~] **The clip's text scaled to the clip's size:** (built: DESIGN 585; waits on the test) "and when we change resolution of the recorder the text needs to be proerply scales and sized to the resolutions"
- [~] **Clip size on the landing page, the clip's text measured right:** (built: DESIGN 587; waits on the test) "the text isnt sclaed correctly and i didnt have a resolution selection i could see for the recording"
- [~] **Every card line one short clause; no card more than two thirds of the screen:** (built: DESIGN 588; waits on the test) "like currently the text is full from top to bottom and takes up too much screen"
- [~] **The spots on the drawn face, the ridden electron always drawn, the face at the nanometres matte and whole:** (built: DESIGN 589; waits on the test) "i took sshots of issues and at near 100 micometers im seeing through the planet at certain zoom. so that needs fixed and we are good, and all the shots are obvious of the issue like when it says is following a electron and ther is no electon in the selection and the weird shit like complete darkness when its saying other things are happening"
- [~] **The lattice the quantum picture: electron clouds and shared electrons, never balls or sticks:** (built: DESIGN 590; waits on the test) "what about the pitch black right before atom view and wtf did i say about that damn bond bars being out dated and u fucking built them back" / "thats old scool understandings before quantum and elcton mapping"
- [~] **The well an inward spike: the wall four tenths of a view out, closing to a line before the tip, the sheet only near the mouth, rings lines at any width:** (built: DESIGN 591; waits on the test) "as u can see in screen shots the grid doesnt persists to the finate point of the cone in the singularity i took shots of the shit cone thats not a cone at all" / "it need to be more like a inward spike grid i say cone and u are making it wide it turning into a singel line before hitting the singularity it squezzes so small the tip of the cone in reality"
- [~] **Looking round the well as you fall, by hand and on the tour:** (built: DESIGN 592; waits on the test) "and as you fall u should be able to pan around slightly below and abow and to the sides to proply show the sturcture and shape of the grid u are falling into to is singularity"
- [~] **The patterning found: a star's surface no longer a lattice of dots:** (built: DESIGN 593; waits on the test) "please tell me u finally see the scren sot of the petterning of the solar systems ive talked about so much before that is a random chance to find them but they are out there patterned lines up planets and bodies"
- [~] **The way into a hole not its size: forty tenfolds for every hole, the way in on the card into the light-years:** (built: DESIGN 594; waits on the test) "and remeber traveling into a black hole is not relative to its size in a black hole there is near infinater space and no space at the same time. ie u cvasn trvel light years into ablack hole before reching the singularit at the internal funnel length is noit proptionasl to the size of the black hole space is infinate but at same time funnels down to no space at emense distances and scales"
- [~] **The funnel's walls there to be seen: every ring and spoke as dense as the sheet's lines:** (built: DESIGN 595; waits on the test) "same priblem ther is no funnel grid its just an opening i took scrteen shots"
- [~] **The cone fixed in the view and travelled down: the walls beside you closing in as you fall, a pin point below:** (built: DESIGN 596; waits on the test) "where is the funnel walls that should be besid me as i fall closing in and getting tighter as i fall" / "and should be a pin point below me,, and it look like u are still view thing the singularity on zoom in instead of correctly look out to the sky hurizons"
- [~] **Millions of light-years from the horizon to the singularity, by the hole's mass, a law of the content, counted on the card:** (built: DESIGN 597; waits on the test) "and like i said ther are millions of light years to the center of a black hole" / "from event to singularity" / "well not the smae based on mass"
- [~] **The tour's fall at a pace that does not take forever: the clock's stretch eight seconds, a tenfold and a half a second to the point:** (built: DESIGN 598; waits on the test) "so make sure the tore propley falls at speeds needed to not take forever"
- [~] **The tour's one look round the funnel as it falls, the mouth, the walls, then the point, about a minute:** (built: DESIGN 599; waits on the test) "and looks arounfd at the funnel to get its scope and shape and porints of refrence" / "as we fall in" / "not cycle just a once look around its not going to be a long process about a minute"
- [~] **The tour's hole a feeding one, the whole disc flyby; every hole's photon ring:** (built: DESIGN 600; waits on the test) "something broke black hole isnt there" / "i took screen shot" / "its suppose to be going to one thats feeding" / "the whole acrestion disk fly by"
- [~] **The well rings and straight spokes, no spiral; the sheet at the mouth from every depth; the tour looking up as it enters, then down the funnel to its point:** (built: DESIGN 601; waits on the test) "the funnel just looks like a trippy effect not a real grvity well and why the fuck and where did u decide to make it spiralled i told u to look up garvity well funnelks wtf ids so fuvcking ard to recreate exactly what it is and is disappaard at zoom in when it shall not, and ur llook around was fucked and too late to pan up at sky after already entering should be llooking up as u enter then look down along the funnel to is absoulte pooint, do u not undersastnd what it liooks like too be in a ubside down spike cone?"
- [~] **The fall's grid drawn at every scale, never faded with the sky:** (built: DESIGN 602; waits on the test) "anbd near atom scales the grid just stopped being projected"
- [~] **The disc's far side bent over the shadow's rim, never hidden; the horizon stop where the shadow is a round orb:** (built: DESIGN 603; waits on the test) "anmd the black hold has a none round shape like half the acretion disk is invisible as there is like a shost blackness that not a real orb black hole centered in the accrtion disk its like it has a nig block build to the top of it that makes it not look like a orb black hole"
- [~] **The sheet rings and spokes, round from the top; the fall a travel first and a zoom last:** (built: DESIGN 604; waits on the test) "okay the ggrid is square not correctl round at the top and its starts zooming in with never traveling the millions of light years to the singularity.. it only goes in like 200000m or something stufppid and starts zooming in way to quickly before the funnel even squeezes in" / "i toolk snaps"
- [~] **The fall's look the right way round: up through the mouth, then down to the point:** (built: DESIGN 605; waits on the test) "i didnt see the walls of the spike cone fuuneel thing.. i only saw an opening at the top i was falling into"
- [~] **The tour's pans eased in as well as out, no snap away from the last thing:** (built: DESIGN 606; waits on the test) "and the pan waway from objects the tour visits are too abrubts making it look jerky and laggy just instantly changing the view completely" / "ie the black hole just instantly flew out of view like disapperend in a snap" / "other objects do this too"
- [~] **The well's grid gone once you are out of the hole, no space kind outside space:** (built: DESIGN 607; waits on the test) "and im out of the black hole now and ime seeing the grid all over the universe" / "i took snaps"
- [~] **The text a warm ivory and gold with a dark rim under every letter, readable on black and white alike:** (built: DESIGN 608; waits on the test) "and we need a differnt color text that not gody as in the none light scale the white text on white and black environment make it impossible to read the text, but we need something that sint clashy but works for bioth black and white screen when in eveironments of the the universe"
- [~] **The supernova's fireball drawn as a star's face, full-bright while it shines:** (built: DESIGN 609; waits on the test) "check first shot of issue nothing is in focus so wtf is the text meaning something isnt built"
- [~] **Every asteroid its own shares of its kind's minerals, eight elements and their forges on the card:** (built: DESIGN 610; waits on the test) "and astroids still just genericly say rock and iron not theri actual varied and differnt vasness of compositions of all types and elements from a super nova"
- [~] **The zoom brought up from rest and slowed to a crawl on approach; the shot's pan before its travel:** (built: DESIGN 611; waits on the test) "and its still jerky at points like pan away from black hole and zoom to solar systems and when it first pans out the the galactic webbing it need s to pace slow down to a craw on appraches and properly pan away berfore travel away from a point body focus"
- [~] **The lattice's clouds bright enough to read; the hand-overs to the orbs and to the orbitals by degrees:** (built: DESIGN 612; waits on the test) "i took some screen shots of issues and at 200 picometers jsut befoer it there is a had off between orbs and elctrons and there is not middle ground it jsut instaly jusmps to orbs then instantly jusmps to our electron fields of yellow abnd blue elctrons, check clips"
- [~] **Every zoom ending at a crawl, the pull-outs from matter eased to the pop, chained zooms one movement:** (built: DESIGN 613; waits on the test) "u didnt fix the pull out to web it just instant stops i though i told u all movememnts need slow down a crawl once close to doing centematics"
- [~] **The climb out of the hole looking up at the mouth the whole way:** (built: DESIGN 614; waits on the test) "and the balck hole climb out needs to be looking up on climb out not down"
- [~] **The supernova's remnant from the blast, the tour's shots to what is there:** (built: DESIGN 615; waits on the test) "and it went to a focus on a super nova and nothing was there just empty space, where is its nurtron star or if bigger the balck holes?"
- [~] **Every belt, Kuiper and Oort body and every comet on its own Kepler orbit, the belts' haze turning:** (built: DESIGN 616; waits on the test) "and it appears astroid belts and comets and shit arnt even moving"
- [~] **The detail tuner watching the processor too; the frame's processor time by phase on the stats card:** (built: DESIGN 617; waits on the test) "and im only getting 5fps on 1m range so wtf is acually taking all th fps when is looking at a small spot on the ground"
- [~] **The "never a ball" asides gone from the code, the card, the tour and the docs:** (built: DESIGN 618; waits on the test) "get rid of the constant no ball shit you wrote everywhere into my project"
- [~] **Every proton and neutron its three quarks in its gluon glow at every size, no balls; the nucleus arcs short:** (built: DESIGN 619; waits on the test) "i took images of the issues and the protons and nutrons change from balls to quesrks with like no zooming at all is that right? do we need the balls can we jsut propely do them the nucleaus protons and nurtons as quarks better so that is not a instant jump to qwerks and the nucles pan around of an atom takes too long and it pans around liike two differnt times for like 30s in total which is way to long to look at a atom nucleus that is just red and white balls"
- [~] **Every atom its electron shells at the lattice level, the electrons' paths from seven spacings:** (built: DESIGN 620; waits on the test) "like i dont like the old school balls for atoms i would like it to propely be electron fields at higher levels as the zoom scale isnt much difference we can just propigate them a bit smaller and more consisous and accuracy to what the atoms actually look like so no ball atoms but atctual elctron fields at scale where balls appear the ball is suppose to represent the outer edges of the non valance rings of electons so they are totaly displayable as the elctron fields we have just at a little higher scale to see them a ligttle sooner berfoe the classic understanding of balls representing whole electrons"
- [~] **The fall's card measured from the horizon down the funnel, the singularity millions of light-years down by mass:** (built: DESIGN 621; waits on the test) "and when entering a black hole it says like 11 AU not the proper millions of light years to the center singularity" / "based on mass" / "no the singualrity is not the way in the event horizon is and the singularity is millions of light years down the funnel so it needs to be accurate to the  non pysics we dont understand of infanite space in a black hoole"
- [~] **The tour's fall half a minute, not a minute and a half:** (built: DESIGN 622; waits on the test) "let make it faster 1 minute of falling with nothing to see but a grid cone is too much bore"
- [~] **The quarks tight in one clump from afar, spreading only close in:** (built: DESIGN 623; waits on the test) "and it need to have the qwurks alot tighter currently i think i can count them"
- [~] **The singularity one uncountable mass of quarks, the nucleon's three never pulled apart:** (built: DESIGN 624; waits on the test) "but they dont pull apart they ar trillionX^e1000000000000 quarks" / "cramed into zero space"
- [~] **The singularity five hundred overlapping glows, not six thousand:** (built: DESIGN 625; waits on the test) "lets not have 6 thousand glow we can handle this without frying my gpu"
- [~] **The climb out of the hole as fast as the fall, about half a minute each way:** (built: DESIGN 626; waits on the test) "okay the fall in was much faster than the clibe out they need to be similar and not minutes and minutes of traveling up the tunnel used speed up"
- [~] **The asteroid's caption its own kind and minerals, the places' lines without stock make-up:** (built: DESIGN 627; waits on the test) "and astrodis astill only say rock and iron generically , i told you four times now to fix this"
- [~] **The asteroid's dive all the way down to a quark:** (built: DESIGN 628; waits on the test) "and the astroid zoom into the the material need to go to subatomic levels as it goes down the the white and black crystaline structures and dots but then backs off beforee ever getting to atoms and elctrons and nucleus and qwerks"
- [~] **The tour's supernova logged twice a second, so a blank stop can be read:** (built: DESIGN 629; waits on the test and its log) "the suprer novas still and blank focal points no black hole no nutron start no exploasion"
- [~] **The faces drawn before the glows, the lattice's level no longer black:** (built: DESIGN 630; waits on the test) "check the images the problems are obvious like pitch black while zooming into levels of the of attoms as all the near upper zooms ar all black and i tried to capture tem all in screen shots"
- [~] **The atom you picked the atom in focus, the proton and quark stops no longer skipped:** (built: DESIGN 631; waits on the test) "and it neverr got to querk level where did my planet zoom do with the qwerks"
- [~] **The stats card never wider than a wrapped line:** (built: DESIGN 632; waits on the test) seen in the shots: the stats card over the matter's card
- [~] **The inner cloud at a picometre bright enough to see:** (built: DESIGN 633; waits on the test) "and just above and at 1 picometer shit is too dim"
- [~] **The orbit lines faint continuous lines, never rows of evenly spaced dots:** (built: DESIGN 634; waits on the test) "im still seeing that patterning in solar syastem of planets lik being designed in straight lines"
- [~] **The asteroid's dive the planet's own stops, the tour's supernova a shining one with a remnant, the lattice level probed in the log, the levels' words:** (built: DESIGN 635; waits on the test and its log) "ive put in a bucnh of errors i saw in snaps pics of the zoom in to the astroid its fucked the astroid is invisible till it gets to crystal latuses and the elctrons never appear, wtf we need unification and unifying of the zoom ability to be like planet zoom for any thing or any body u zoom into. so in order there is the astroid images of its fucked up zoom levels then there is maybe the super nova again with no super nova and no nuston star and no black hole in error, so wtf wher is my super novas it keeps zooming to a focal point thats just empty space, and then i aslos took pics of the planet zoom wher shit is black and shit is all jagged and crazy like and at the atom level it need to not just appears from blackmness at a zoom to full on electon fields its a instant hand over ther is no scale in that proper of them being small and getting bigger and the description text needs to propely describe ththat atoms ares pure engergy basicly and classical balls for atoms is in no way accurate but no in so many words"
- [~] **The comet dived into on the tour the same way as the planet and the asteroid, one chain for any body:** (built: DESIGN 636; waits on the test) "and like i said unify all astral body zoom ins so they are all acruate based on elements zommed into as high scales"
- [~] **A dive onto a small body landing on the drawn stone's own surface, its spin held while you are on it:** (built: DESIGN 637; waits on the test) "okay but u fixed the invisible astroid as zoom rihgt?" / "what the fuck do u mean its visible ther in not a fucking thing but stars at all the xzoom levels i screen shotted when the sasteroid was selecterd"
- [~] **A spot on any small body picked by a click on its stone, the zoom flying down to it:** (built: DESIGN 638; waits on the test) "and should differnt spots on an astroid be selctabble just like all bodies" / "so maqke it so for all bodies"
- [~] **Every small body drawn from its precise offset from its star, never from a billion-light-year double:** (built: DESIGN 639; waits on the test) "that same solar system shit aint fixed i screen shot"
- [~] **The pick's aim at a small body its precise offset, the same place it is drawn at:** (built: DESIGN 640; waits on the test) "okay i took pics thios time it never found a astroid let alone zoomed in and it just kinada stalled and never made it to a comet either" / "i SAID I TOOK PICS"
- [~] **The dive onto a small body firing where the zoom can reach, the camera set over the drawn stone, the matter's stops never run in open space:** (built: DESIGN 641; waits on the test) "the astroid is still fucked read what it says its suppose to be looking at versus what on the screen.. wtf this is totally fucked and dont you dare say the astroid IS there becasue its not. i tookk about 100 pics ofevery second passing so u cant fuck it up" / "there like 4 or 5 things it says in theose pics that is not whats in view" / "why is the astorid disappearing when zooming into it?" / "and fuck if u look at the scale it never zoomed in"
- [~] **The ghost discs beside a rock gone (the far glows only the bodies not drawn as stone); the dive's state in the log:** (built: DESIGN 642; waits on the test and its log) "same fucking problem i got pics on first zoom in the astroid instanly disappears like it went zooming past it or astroids dont have something planets do to where the astroid is ghosting us on zoom in or it something about being too mall idk we need to build the astroids to proprly have the full zoom ability and not like ghost physics that doesnt hold up... i got pics"
- [~] **The near plane never leaping out past a body you are beside, so the stone is not clipped away; every rock with a kind and a ground to dive onto:** (built: DESIGN 643; waits on the test) "same issue and i got picks directly before i didappears and directly after not a framwe skipped" / "i got pics"
- [~] **A young supernova's ejecta a ballooning cloud round its face, bright while it shines, the shots framed on it:** (built: DESIGN 644; waits on the test) "one issue now when i told u to add super nova i see their gas explosions globes all over but every time the tour goes to a super nova its just a star with no cluad, wtf it even says it poped within the week so how the fuck and where is the balloning gas cloud of the super nova is not there whre the tours go to even tho it says it just blew a week ago which we can say as weeks fly by like seconds in this game" / "cant* say"
- [~] **The asteroid's and comet's descents in the world's own layers, the atom's long chain once on the world, the way out at the pace of the way in, less waiting and circling:** (built: DESIGN 645; waits on the test) "i tolkk lots of pics it never made it to ground level and whole zomme levels were zommed into well not on the surface and a bunch of layer zooms are are missing like grains and all their layers and even the atom level after 2nanometers i just see white dots at 2um and i dont remember seeing that on the planet zoom in" / "and we dont need the whole hour long atom waits when we have to do it all again on the planet" / "too mauch waiting around and pauses and too many orbits of objects" / "look at the pics i just took the whole zoom out skipped everything even tho the zoom in skipped it all too"
- [~] **The one zoom chain on every body, the world's own stops from a person's height to the quark and back, nothing left out on the asteroid or the comet:** (built: DESIGN 646; waits on the test) "what the fuck do u not undersatnad anbout unifying the zoom ins for all bodies" / "i dont believe you this is the 23rd time weve tried to fix it!"
- [~] **A small body a world: its ground made by the same ground system a planet's is, nothing special for rocks:** (built: DESIGN 647; waits on the test) "start it then !!! FUCK!!!!!!!!!! YOU!!!!!!! YOU ARRE WASTING MY TIME!!!!!!! FUCKING DO IT!!!! HJESUS FUCKING CHRIST ALMIGHTY WHAT THE FUCK DO I HAVE TO DO TO GET YOUR ASS CODING"
- [~] **The dive's looks, arcs and orbits three to six seconds each, part turns, no pauses, on every body alike:** (built: DESIGN 648; waits on the test) "and make sure the dip into the astroid is not jerky and quicvk but doesnt linger and rotate full orbits views of shit as that takes to long and no pauses"
- [~] **The crash at the first zoom toward the asteroid (the small body's world indexed as a planet's) fixed; its day passes like a planet's:** (built: DESIGN 649; waits on the test) "it crashed at zooming into the astroid" / "like theh first zoom incremment when it wasnt even close to the asteroid crashed it or it crashed trying to get close idk i have tno information on what happened"
- [~] **Every small body its own size (metres to the width gravity rounds a body at) and shape (lumpier the smaller), by data:** (built: DESIGN 650; waits on the test) "and we properly have diffetn astroid shapes and sizesd right as some are feet across and others can be a 1000 miles or more, any sized bascily before gravity pulls it into a sphere"
- [~] **Typing a seed on the landing page: the field has the focus, digits typed anywhere on the page go into it, never Windows' refusing beep:** (built: DESIGN 651; waits on the test) "something is up im trying to type a seed into the landing page and im gettth the error sound and cant type numbers into it" / "the windows error sound" / "the same sound that i used to get when trying to close out the top right x on this app" / "that we fixed"
- [~] **The small body's ground lives by distance like a planet's, the camera rides with it, the stand stop no longer drops it:** (built: DESIGN 652; waits on the test) "SAME FUCKING ASTROID PROBLEM I TOOK PICS JEXSUS CRISTE THE 40th fucking attempt at fixing one fucking thing" / "idk write some code to catch the fucking issue" / "id rather u figure it out tho"
- [~] **The tour's supernova target its live place (moved onto a real star once the galaxy is made), so the shots fly to the cloud, not to where it was picked from afar:** (built: DESIGN 653; waits on the test) "the super nova fly by went back to be just a star so u dint code it properly to persist the gas clauds correctly"
- [~] **The small body's ground centred where the body is now, after the orbital ride, so it no longer shakes and the landing comes:** (built: DESIGN 654; waits on the test) "something is uup, the astroid is shaking violently i tried to picture it shaking but without video its hard to capture but i tried to take pics u can see these were consectuve back to back pics and you can see the great variation in where it is at any one momment the astroid is just shaking violently and wmoving back and forth not keeping focus and the tour froze, i left it open if u can get anything from thew app, its still shaking"
- [~] **A spot picked on the face at height nothing, so the camera is on the face and the crystal, lattice, atom, electrons and nucleus show, and the way out too, on every body:** (built: DESIGN 656; waits on the test) "major problems and everyone of my pics documents one read the text and look at whats in focus and the zoom in was all funky and the zoom out was nothing but blackness all the way to the surface" / "ik dont know whats so hard about matching code we already have working" / "akay dont jsut fix it for astroids" / "fix it for all bodies,, you know what that means right?"
- [~] **All bodies: the tour's chain on the star, the giant to its core, the neutron star's crust and the nebula's gas, each the planet's own stops, by the one code; black holes kept as their fall:** (built: DESIGN 657; waits on the test) "well you obviously didnt do all bodies as u didnt list them all in what u said" / "what about stars what about nuetron stars what about gas giants metal core,, like i said u didnt do all bodies" / "ALL BODIES" / "so what do i mean by all bodies" / "black holes are differnt there is no matter to zoom into"
- [~] **The public pages read in full and mended: sizes, counts, the tour's bodies, the small bodies as worlds, the cloud, "sunlight", the decay note, the picks, the crash log, the doubled note:** (built: DESIGN 658; waits on the test) "full document push and update and check for stale or light wrong words used in the public facing documents i see things are minute ly not worded correctly in  some places im sure u can find them"
- [~] **The atom you dive at drawn and pickable at every size in a gas or a plasma, so the nebula's, the star's and the neutron star's chains go down; matter picks that find nothing given up at once:** (built: DESIGN 659; waits on the test) "wtf are these screen shots probelms its saying things that arent on screen"
- [~] **The shot's pace eased at both ends, so no crossing jerks away or slams to a halt:** (built: DESIGN 660; waits on the test) "and every tour movment need proper pand and gentle pan away shit like tleaving the focuus of the black hole jsut instantly shoots to another system like slide show the black hole si there then another system is instantly in view it look like im cheezing the video to make unreal thing look like they are real, like i mean the snap jerks everywhere on all motion start ups and stops need to be gradual to a halt and gradualy pan away and speed up not just jerk from one place to the next"
- [~] **The piece of ground under the camera never thrown out of the walk; the ground's log line with the height above bare rock and the piece under you:** (built: DESIGN 661; waits on the test and its log) "and if u check the new ones pic just made the astroid is showing stars through it" / "the application is still open pasued on the issue" / "at 1mm"
- [~] **Nebulae drawn close up as clouds of their own gas, each kind its own shape, from forty radii in:** (built: DESIGN 662; waits on the test) "it now zzoms to planetary nebula i think u added that but the nebulas are missing"
- [~] **The tour: the asteroid seen, not dived into; the nebula out of it:** (built: DESIGN 663; waits on the test) "what the fuck this thing was suuppose to max out at five minutes and u keep adding shit to the tour" / "kllets not dive into the astreoid that save alot of time" / "and i never said do a gas cloud fly by" / "m,ake those changes i said and dont worry about the time just make thosae adjustment"
- [~] **A star whose system is open is the target at its real place and radius, so the zoom ends at its face and the dive comes:** (built: DESIGN 664; waits on the test) "i took some pics when it failed and had nothing in view talking about shit that wasnt happening in view"
- [~] **The tour back to what it was: every chain added without being asked for (the comet's, the giant's, the star's, the neutron star's) out:** (built: DESIGN 665; waits on the test) "okay wtf !!! now u r zooming into the comet, wtf STOP FUCKING DOING SHIT I NEVER FUCKING TOLD YOU TO DO"
- [~] **The crash at a grain of water ice's lattice (the card stopped answering) fixed: a molecular crystal's sites capped and its atoms drawn as a crystal's, and a ceiling on the glows in a frame:** (built: DESIGN 666; waits on the test) "it got to 2um and then crashed,, and it was weird it was just side stepping for along ways during grain zoom levels and never propelry zoomed down but just slide along the grains lvl surface then crashed ate the black and white none wavelegth size levels with the black and white first appeard i saw crystal lattice then it crassed"
- [~] **A zoom aimed below the hand-over into the matter never ends until you are in the matter, so the chain below the face is not skipped:** (built: DESIGN 667; waits on the test) "wtf the tour eneded at 200 nanmeters where is my crystal my latusses my atoms and all of it i workded so damn hard building all that and u just gut it on a whime? look were video clip ends"
- [~] **The nebula clouds only within six radii, the nearest six, built once and kept, two a frame at most (the four frames a second was the processor rebuilding dozens every frame):** (built: DESIGN 668; waits on the test) "check the screen shots i think all those gas neblula u added with glow and shit since ther are 1000s in once galaxies i think its why im only getting 4fps.. so what do you think" / "why is cpu at 2% GPU at 2% but im only doing 4fps...???? ther has to be a way to get the GPU to speed up fps" / "ther has to be a way to get the GPU to speed up fps"
- [~] **The nebula clouds at a fifth of their brightness, no white cores:** (built: DESIGN 669; waits on the test) "asnmd they are too bright white in centers is goona melt a hole in my screen"
- [~] **The things on the face bounded and far molecules each atom's cloud, so the crystal, the atoms and the electrons are drawn on the way out of a living world (they had met the frame's glow ceiling first, and the climb out was black):** (built: DESIGN 670; waits on the test) "the rise out of planet view skipped all the atoms and electrons and white black layers and shit and jsut poped out skipping it all on reverse zoom out of the planet from qwerk level it was all black till a couple layers of white black lattuses finally poped into from the blackness but the fucking zsoom out is holdsing face scale"
- [~] **A menu held open, a dialog or a message box no longer taken for a hang by the watchdog (it had shut the program down after six seconds):** (built: DESIGN 671; waits on the test) "it crashed whhen i open the menu and try to open docs and periodic table of elemets , its like just clicking on the menu or holding open a drop down menu crashes the game as its running not zooming or moving cam around"
- [~] **The Uni Vs Matics equations and builders pulled into `reference/univsmatics/` for the `.c97` clip (pictures only, no sound, no packaging; the program writes it and plays it, no separate player):** (built: DESIGN 672; the clip writer and player themselves are not built yet) "so goahead and pull any docs and shit u need or make sure own for equations and builders and stuff for import into Universe folder and project of anything and everything we need to hit the ground running on building this equation to propely have smal none infinity zoome just image no sound no extra packaging just a new file type called something not used by others like .cdf97w idnot know that seem long" / "and how do we play clips should we use our own player" / "or its just code in the app no need for another player"
- [~] **The clip filmed can be a .cdf97w (the pictures as CDF 9/7 wavelet equations, no sound), picked on the start page or under View > Clip format, played in the program's own window:** (built: DESIGN 673; waits on the test; the transforms on the processor, compute shaders next) "no i need the fucking clip i make to be a .cdf97w not wait to properly write the equations"
- [~] **The .cdf97w version 2: one quantising step a plane, whole frames every 30th and changes between, Deflate (10 to 15 times smaller than version 1):** (built: DESIGN 677; waits on the test) "go ahead and start cron event for instant 1minute awaken to continue the wrok of copmpleteing the equations and building out the UIUnivers project with it all as i have already stated completely many times even with u telling me cant do that.... get out of the way of the people doin i say"
- [~] **The front man: an MP4 carrying the .cdf97w in a private box (any player shows the MP4, the program plays the equations), a third clip format:** (built: DESIGN 681; waits on the test) "go ahead and start cron event for instant 1minute awaken to continue the wrok of copmpleteing the equations and building out the UIUnivers project with it all as i have already stated completely many times even with u telling me cant do that.... get out of the way of the people doin i say"
- [ ] **The .cdf97w: a wavelet-aware entropy coder in place of Deflate, and E4 run again on a tour filmed as a .cdf97w:** (open after DESIGN 681; reference/univsmatics/FRONTMAN-RESEARCH.md) "go ahead and start cron event for instant 1minute awaken to continue the wrok of copmpleteing the equations and building out the UIUnivers project with it all as i have already stated completely many times even with u telling me cant do that.... get out of the way of the people doin i say"
- [~] **The front man made from the solved equations (the .cdf97w terms turned into pixels, those pixels the MP4):** (built: DESIGN 682; waits on the test) "no thats not right here let me run it to you again : [ media player] <<<<[.cdf97w](Frontman(what the players expect to see) <script(that actual mathmatical transitions and solved equations from cdf97 waveformes into pixels) <scrips (packages the wavforms of the .cdf97w equations)"
- [~] **The review's HIGH item and the quick MEDIUM, LOW and nitpick fixes (first batch of the open list):** (built: DESIGN 683; waits on the test) "1-5 all are a go lets get to em"
- [~] **The review's MEDIUM and LOW items (second batch of the open list): the star's radius eased, the stale small-body frame, one spin clock, the fallback pick's height:** (built: DESIGN 684; waits on the test) "1-5 all are a go lets get to em"
- [~] **The .cdf97w version 3: a wavelet-aware coder in place of Deflate (1.4 to 1.75 times smaller):** (built: DESIGN 685; waits on the test) "1-5 all are a go lets get to em"
- [~] **The .cdf97w on the graphics card (the wavelet in a compute shader) and its packing on every core (version 4):** (built: DESIGN 686; waits on the test) "1-5 all are a go lets get to em"
- [~] **The .cdf97w version 5 (a step per wavelet level, coarser steps: the filmed clip would be about 90 MB at quarter size) and the front man as only what a player needs:** (built: DESIGN 687; waits on the test: film at Quarter) "put it into the hypothetisis reasses and and work out the theroy" / "maybe do a check see the legnth and size of the one clip we have and do a tshort test of what thhe short test would scale to and properly figure that the hypothesis holdes and equations solve" / "the the frontman is just the meta data" / "we want small files a 10m video should be like 100mb"
- [~] **The .cdf97w made on the card inside the frame (no picture copied back, the game never waiting for the clip):** (built: DESIGN 688; waits on the test) "yeah wtf? we just need the recorder to tie directly inot the universe so ther is no back build and side car recorder" / "i like both and number 2 is very very important"
- [~] (version 1 for tours built: DESIGN 689) **The clip as the universe itself: the seed, the camera's path and the clock, replayed live in the program:** (next, after DESIGN 688) "yeah wtf? we just need the recorder to tie directly inot the universe so ther is no back build and side car recorder" / "i like both and number 2 is very very important"
- [~] **The .cdf97w as one media file: equations made on the card, solved back to pixels on the card, the H.264 video of the solved pixels outside and the equations in its box; .cdf97w registered as video:** (built: DESIGN 690; waits on the test) "do i need to fucking design the proper pathing for the (GPU)cdf>pixelequations>(GPU)hard write to file reverse solved equation cdf97q to pixel>>>>(output)= cdf97w+reverse solved pixil equation//meta data as media file[.cdf97w]" / "and we need to make sure sending the file in discord and other serves like face book the equations properly meta data them as media player files"
- [~] **Full size keeping up: the packing in 16 strips a plane, terms two to a word on the card, the reading on the packer's thread:** (built: DESIGN 691; waits on the test) "i want full tho, didnt we solve the problem by doing it all on the gpu and proply solving the and creating and devising the correct eqautions"
- [~] **Full 4K kept: steps a quarter above 1920 wide (89 % of stars), the .cdf97w version 7 as waveforms and metadata only, no H.264:** (built: DESIGN 692; waits on the test) "this is only viewable on 4k with pixel and star and zoom scale and shit tho" / "the H.264 is the probelm we only need the waveforms and the metadata and the conversion equation still needs more hypothestsiing and research and devising and invention"
- [ ] (C1 rejected: DESIGN 693, "WE DO NOT USE OTHER PEOPLES CODE SCRIPS FILES SOFTWARE CREATIONS WHAT THE FUCVK IS WRONG WITH YOU@!@@@@@@") **The conversion equation (how a media player turns the waveforms into pixels): C1 our terms as a JPEG 2000 codestream in Motion JPEG 2000, C2 a decoder installed on Windows, C3 a web player, C4 the change frames; next, C1 on one frame:** (research, DESIGN 692; reference/univsmatics/FRONTMAN-RESEARCH.md section 8) "the H.264 is the probelm we only need the waveforms and the metadata and the conversion equation still needs more hypothestsiing and research and devising and invention"
- [~] **The .cdf97w version 8: the dyadic layout (about 7 dB better), Full at step 0.016 (43 of 46 stars), and the metadata carrying the full waveforms-to-pixels equations:** (built: DESIGN 694; waits on the test) "okay back to making the equations" / "the cdf97 waveforms equations to pixels is the equations we need" / "then we need the correct meta data"
- [~] **Every doc re-measured and set: sizes, line and file counts, the captures row, the wiki pages on clips; the unused card wavelet file removed:** (built: DESIGN 695) "do we need to update all docs? and retoucnh up thing like filesizes everywhere"
- [ ] **H15, the clip as the universe's own equations ("dark energy"): the seed and the camera's track in the universe's coordinates, scene events with exact arguments, replayed by our program at any size; one .cdf97w, a few hundred KB for ten minutes:** (designed: DESIGN 696; build: capture, replay, Play) "we have no resoluation and no fucking pixiles that means all kinds of possibilities... we could do this 100mb for 10 minutes easily as draws and infinate zoom only have to tep out side the visuals and work the data of the equations  we already can solve out all variables by arithmatic and can build the front man and its handler script for the cdf97w file to properlyspan patternized fractual universal "lets call it ;dark energy;" that is the universal mesh with fill calculous for the cordinateal syatem for plot location and 0,0,0Time stamp will be loaded in of the  of cam at 500mm scale"
- [~] **H15 step 1: the universe clip recorded (the seed, a camera point each frame, every scene-setting call with its arguments, no pixels):** (built: DESIGN 697; step 2, the replay, next) "go"
- [ ] **The front man, our own encoders for H.264, VP9 and AV1, measured for which carries our CDF 9/7 equations best (the translator equation), the metadata and the universe clip behind it; H.264 first:** (research and build, DESIGN 700) "we make a fucking front man gold fish head" / "all three and see which maskes a bettrer translator equation that we can use inline with metadata and the frontman"
- [~] **Our own H.264 front man, version 0 (intra, DC terms, our MP4 boxes): Windows' decoder shows the same picture our writer computes:** (built: DESIGN 701; change frames and AC terms built: DESIGN 702) "okay get to it all u have a big back log"
- [~] **Our own VP9 front man from the published specification (key frames, change frames, our WebM), checked with Windows' VP9 decoder, a tile in View > Front man compared:** (built: DESIGN 706; waits on the test) "okay get to it all u have a big back log" / "Yes, read the specs"
- [~] **Our own AV1 front man from the published specification (key frames, change frames, our WebM), checked with Windows' AV1 decoder, a tile in View > Front man compared:** (built: DESIGN 707; waits on the test) "okay get to it all u have a big back log" / "Yes, read the specs"
- [~] **Our own .cdf97w player for the web (a browser or a Discord Activity): the waveform kind plays as pictures (the terms unpacked as the program does, the inverse CDF 9/7 on the graphics card), the universe kind plays its track and scene:** (built: DESIGN 708; waits on the test in a browser and in Discord) "okay get to it all u have a big back log" / "okay and its still going to be playable in liek discord right?"
- [~] **Our own H.264 front man's colour detail (chroma AC), checked with Windows' decoder:** (built: DESIGN 709; waits on the test) "okay get to it all u have a big back log"
- [x] **The encoders' comparison taken out of the game (it had been put in the View menu and drawn over the universe from the game's loop); it opens on its own as a sample with --encoders:** (done: DESIGN 710) "u oover lkayed the test sampler into the fucking game!@!!!! WHY!!!!" / "take it out use logic why would i wasnt that in ther that was for showing the samples of the encoders"
- [x] **Three stacked galaxy samples drawn over the universe, see-through and moving with the camera: the sample viewer's galaxies, let through by the comparison's drawing line put inside the views' chain; the chain put right:** (done: DESIGN 711) "therer are three stacked galaxy samples on ther screen i can see past and moves with how i move"
- [x] **A filmed tour is always the clip of the universe itself (a few megabytes, never the 3.7 GB waveform kind), and no .cdf97u side file beside it:** (done: DESIGN 712; waits on the test: film the tour, see its size) "the clip got made but looks like we failed its 3 G not 100M" / "yes" (asked: should filming the tour always use the universe-itself kind, with the .cdf97u side file stopped)
- [~] **The .cdf97w plays in Media Player: our own WebM, our VP9 picture track, the universe's records attached inside; our program and our page read them:** (built: DESIGN 713; waits on the test: film a tour, open it in Media Player and in the program) "okay  why did my cdf79w not open in media player?" / "i only want the cdf79w file to play in media player" / "i thought that was all the encoders and shit we made" / "i thought that was all the encoders we made"
- [~] **The program closing on its own while a menu was used: not the watchdog (no watchdog.log), no Windows error; the run's log had been wiped by the next start. The logs now keep the run before, sit beside the exe, and record every way out, every menu and every slow frame:** (built: DESIGN 714; waits on the next time it happens: send build/previous-run.log or last-run.log) "the watchdog kicked me again when in menu can u figure that out"
- [~] **The tour stuck at 1.5 km over the ground (the scale bar at 500 m): a zoom off course never turned back to what it flies to; now every zoom off course turns toward it and goes on:** (built: DESIGN 715; waits on the test) "it got stuck at 500M i took a screenshot"
- [x] **MP4 taken out of the program and its public docs: no MP4 writer, no MP4 front man, no MP4 boxes, every clip a .cdf97w:** (done: DESIGN 716) "thats not our cdf97w file that was suppose to play in any media file and what the fuck is MP4 doing in my shit we dont use other peoples creations this is the 4th time telling you"
- [ ] **The .cdf97w that plays in any media player: what it is to be (now it plays through its VP9 picture track in our WebM layout, formats players already know):** (asked: DESIGN 716) "thats not our cdf97w file that was suppose to play in any media file and what the fuck is MP4 doing in my shit we dont use other peoples creations this is the 4th time telling you"
- [~] **The .cdf97w as designed: the equations (worked out and solved on the card) feed our VP9 encoder, the encoder hands the front man (full 4K, every frame, none let go) to any player, the equations and metadata inside; the VP9 writer fast enough for 4K (tile columns):** (built: DESIGN 717; waits on the test: film, open in Media Player and in the program) "okay now is the correct file name with the correct encoder and frontman and metadata now properly saves clips that can be played on any media player" / "use ask me question for what u need with suggestion concisely" / asked what F9 should record: "ive already told you the encoder hands the front man what the player needs while the equations feed into the encoder" / asked the clip size for 10 minutes: "Keep the quality" / asked the picture track's size: "Full 4K" / asked when to code the front man: "2 no drop just make encoder and front man correct this time" / asked whether to keep the universe's records inside: "No"
- [~] **The front man's stars blocky (quality 120): now at 30, the stars points of light as drawn:** (built: DESIGN 718; waits on the test) "i dont know what u did to my application but its shit now and is all blocky and pixellly like its runing in 100x100" / asked where: "i cant see stars its just pixels now not points of light i thiink u got rid of my 4k option"
- [~] **The .cdf97w: the front man held under 850 MB for 10 minutes at 4K, with the universe's own equations inside (the seed, the camera's track, the scene), the per-frame wavelet terms no longer stored:** (built: DESIGN 719; waits on the test) "wtf are we going in reverse it used to be like 500mb for 10min 4k now its fucking maxing itout weell over 1Gb wher 850 was set max" / asked what goes in the .cdf97w: "i dont thing u understand how to propley write equations to solve problems" / asked whether it carries the universe's own equations with the front man under 850 MB: "Yes, universe equations (Recommended)"
- [x] **The simulation running inside a player: probed (a player plug-in loads only when installed machine-wide, with administrator rights; the classic Windows Media Player only); not built, the front man kept:** (decided: DESIGN 720) "can we just make the simulation run in a player or not possible" / "do it" / asked, after the probe, whether to build it on those terms: "No, keep the front man"
- [~] **The clip size dropdown back (start page and View > Clip size): Full (4K on a 4K screen, the default), Half, Quarter:** (built: DESIGN 721; waits on the test) "still no 4k option dropdown wi"
- [~] **The clip at 1.21 GB (twice the cap): the rate control now one account for the whole clip, repeat frames when over at the coarsest quality, aimed 6% under; the worst case 807 to 829 MB for 10 minutes:** (built: DESIGN 722; waits on the test) "okay, huh clip is 1.21Gb so its a bit too big"
- [~] **The tour held at 100 micrometres on a world's ground (the zoom with nothing picked steered by the resting mouse): the tour's zooms now fly along the view:** (built: DESIGN 723; waits on the test) "tour got hung at 100 micrometers on planet fall"
- [~] **No atoms on the pull-out from the quark (the view left facing wherever the circling stopped): zooms out of the matter now look back down at what they leave:** (built: DESIGN 724; waits on the test) "i took some pics for some reason the zoom outs i see the interior spaces on zoom out sometimes i dont" / "like no attoms form quuark pull out"
- [x] **A graphics card hang (device removed) after 12 minutes of filming a tour at 4K, then the watchdog's exit: cause to be found** (seen: DESIGN 722) "okay, huh clip is 1.21Gb so its a bit too big"
- [~] **The front man compared, side by side over the universe (the frame, our .cdf97w, our H.264; sizes, quality, keepers):** (built: DESIGN 703; waits on the test) "okay idk u still got that side by side non headless comparison from when we first did galaxy appearances"
- [~] **H15 steps 2 and 3: the universe clip played back (scene calls, camera point, waiting on loading, the scene checked) and handed over (.cdf97w registered to the program, a double-click plays it):** (built: DESIGN 704; waits on the test) "and we still need those player frontman and script change over hand off from the file"
- [~] **Clips named name.cdf97w.webm: shown as video in Discord and every player, still flown again here from the equations inside; the cap kept at 850 MB, under Discord's 1 GB:** (built: DESIGN 725; waits on the test) "the following file extension cdf97w is not recognized by windows media player legacy" / "but how does listing it get it to display on discrod when sharing clips" / asked how clips should be named: "name.cdf97w.webm (Recommended)" / asked which size a shared clip should fit: "discord posts are 1g now"
- [~] **The front man's motion: our VP9 writer searches each block's motion and codes it as the specification does (the clip blocky in flight because it had none):** (built: DESIGN 726; waits on the test) "i played it anywqays can u see the bar life block shit and poor quality.. or what do i need to do to get the files to play coeerrectly" / "like its terrible looking playing the clip" / asked how to fix it: "Build motion search (Recommended)"
- [~] **The tour's caption and its "now:" line in the lower bar across its width, no longer a paragraph over the middle of the view:** (built: DESIGN 727; waits on the test) "and problem im having is the text for selectiions and focus is dirrectly in the center of the screen right in the main view of the universe cant see the universe very well with the text basicly centered paragraphs the whole time"
- [~] **A clip finished on a thread of its own when the tour ends (the watchdog had ended the program part way through the file); its name .cdf97w.webm, not .cdf97w.cdf97w.webm:** (built: DESIGN 728; waits on the test) "wtf did the clip take as soon as the tour was right to end the application crashed, did the clip get saved?"
- [~] **The back-out from the quark through the atom, the crystal and the grain (the dive point had ended 655 nm over the crystal, the zoom out run through empty air):** (built: DESIGN 729; waits on the test) "as u can see its all still black on zoom back out, where are the crystal and the atoms and electrons and shit, i took pics" / "i took pics its still all black on zoom out it doesnt goe through the levels of zoom correctly or its zooming out in a void where nothing exists"
- [~] **The front man's equations refined: each block's transform its own size (4 x 4 to 32 x 32), the clip full size; the maroon blacks and the blocks at the coarsest quality put right; next the loop filter:** (built: DESIGN 730; waits on the test) "im looking at the clip in media player and its still got the block color patterning like the background redish tint glaaxies when playing it is all artifacty and wrong tint and neony and all the colors are all waky" / "like blacks are maroone" / "equaation problems?" / asked how to fix it: "option 1, lets not dumb shiit down as ive told you, quality... NOT fuck quality to short cut to file size wanted.. thats backdoor gimmicks" / "so do we need to go back to ferine and equate some equations for proper frontman encoders and the like so we can really use basicly just the equations which dont take up much space" / "no that was a typo we dont use other peoplses code and creations this is the fifth time ive told you" / "okay get to it, wtf"
- [~] **The front man's loop filter, as the decoder runs it (block edges smoothed, the filtered picture the next frame's reference):** (built: DESIGN 731; waits on the test) (the second step of DESIGN 730) "okay get to it, wtf"
- [~] **The front man's motion from the universe's equations (the camera now against the camera before, every block's motion worked out, the search only refining); next the encoder on the graphics card:** (built: DESIGN 732, step 1; step 2 next) "is it going to be the correct equations on everything it does so that it doent use pixcels and instead uses the equation to pixel encoder to front man to player properly" / asked whether to build the motion from the equations first, then the encoder on the graphics card: "yes"
- [~] **The front man coded on the graphics card inside each frame (the picture never coming back; only the decisions and coefficients, written into the stream here):** (built: DESIGN 733; waits on the test) (step 2 of DESIGN 732) "okay get to it" / "and the encoder goes in the cdf97w file ... right? or what how and what ?" / "carry on then and dont say carry on then go idel"
- [x] **The file sizes in the docs measured from the built files and put right (installer 0.80 MB, zip 0.70, program 1.40, installed 1.8, with the uninstaller 2.6):** (DESIGN 734) "make sure files sizes in docs and exe and stuff are all right"
- [x] **The README's five videos from the 16:55 take, cut at landmarks in motion, each under 10 MB, full screen in the player:** (DESIGN 735) "okay we got a clip can we gif it completely for use in readme on git and github?" / asked which: "well how do they put videos in readmes?" / "but it needs to be fullscreen able" / asked which cut: "3. do a few of them with prper spread and preoper cuts not just random we want cenematic starts and stops in motion at landmarks and events" / asked the GitHub plan: "Free (10 MB)" / the take: "Yes, use 16:55" / the stats card: "thats normal the text is suppose to be read in the gif videos of the full scren"
- [x] **The README's five videos as GitHub's own uploads (players with full screen on GitHub):** (DESIGN 736) "im looking at the githunb readme and i dont see any of the gifs"
- [x] **Wrap up: the docs checked, docs/NOW.md written (where things stand, the minor bugs left):** (DESIGN 737) "go ahead and wrap up finish doc checks write Now .md showing whre we are , just minor bugs to find and pin point but its working rather well"
- [x] **The tour no longer closing the app (a stack overflow: the ocean basins and the ice line asking each other without end, and the grain size and the ground):** (DESIGN 751) "something is happening the tour is crashing or the app is or something it just closes it all"
- [x] **The tour no longer paused by a function key (the clip stopping with it), and the atom's orbitals drawn as their clouds, never stacked rainbow discs:** (DESIGN 752) "took some pics prowblems are obvious and time stopped and rec stoipped at atom level at 7:05 in to it. and atoom level doesnt look right and the atom patterning its blah like its trying to show the shells and it turns ourn like a looney toons closing scene like cirular rainbow thneted yellow, looks weird, i took pics"
- [x] **No galaxies, stars or nebulae behind the atom: the sky gone inside a solid below a micrometre:** (DESIGN 753) "and did you she the screen shots its like looking ast the atom the space shit is viewable like galaxies and starts and nebulase, did u notice that"

- [x] **Life dies out after the first spark (found 2026-11-29).** A throwaway probe: one spark in a warm wet region of a simple sea-and-land planet, stepped 1e4 years at a time for 300 steps, ends with 0 species alive, no new species and top stage 0. It does the same off the world (PlanetLife alone, same ground) and at 100 years a step (alive at 10,000 years, gone by 30,000), so it is the life model, not LifeSims or the world. On the world it is exact (same hash twice) and the census reaches the game every tick. To find: why the first cells do not hold on and spread. **Checked again the same day:** the probe had sparked the first region that passed (warmth 0.06, just above the 0.05 the lightning needs). Sparked in the warmest wet region (warmth 0.91, all sea) instead, life spreads to 86 of 100 regions with 21 species alive after 3 million years. So life holds: what is left is smaller, the lightning says "life has begun here" at spots so cold the first cells slowly die (about 5% fewer each thousand years). To decide: raise the lightning's threshold, or have it say the spot is too cold to last.

- [x] **"life can survioe in places we dont understand truely carbon based is only one type"** (DESIGN 776). Give PlanetLife more than one chemistry of life: the first cells take the chemistry the spot allows, so a spark in the cold, the dry or the hot starts life that can hold on there, where water-and-carbon life slowly dies. The lightning then accepts every spot.

- [x] **"and something that needs adjust ment is the galaxies have too defined boundries ie they look to uniform all the way threough giving them sharp edges of gas clouds and stars the thickness of galactic obeject within galaxies needs to disapate as they get further from the source of gravity like tru galaxies and not all galxies only have two arms some have upto 8now what i mean right the galaxies should get true thinker to center and thinner to the edgeds not saimilar thinck thickness at the edges are it looks a bit aunatural"** (DESIGN 777). Delegated to Unity Universe.

- [x] **Souls balance:** on the world, one sparked planet pays about 4.3 million souls in 30 million years of its own deaths (one soul per crowd that dies, DESIGN Round 24). Set how fast souls come against the powers' costs in powers.dnat.

- [x] **"you might start needing to figurtre out the upgradable advanced godly high tech GUIO ui hud for the full game as i described brfore with custgomizable movable dragable toggale buildable settablew tool bars from a dragable menu/wiki list design beautifully"** (docs/UI-DESIGN.md is the plan; built on Unity Universe's widgets, #0148). — done (checked against the code 2026-11-30): the journal and wiki list, toolbars built by dragging, every panel movable, toggleable and settable, layouts and templates saved, the look upgrading with the level (seen in pictures)

- [x] **"as yall build the hud ui remmenber all the old lists and text and stuff need to plug into the beterr formated and fonmted and styled for 4k ui hud not leave all the tour stuff platered across the screen unable to see anthing double layered shit"** Every piece of text the view draws by itself (the frame and CPU readouts, the scale bar, where you are, the tour's captions, making the universe) goes into the god's screen: its own toggleable, draggable panels in the one style, scaled for 4K, nothing drawn twice or under the panels.

- [ ] **"and wtf is up with this ui its all 1990s bullshit thats not hightech and all the panels and cards over lap and shit and u have settings all across the top they dont need to be displayed constantyly u have to properly nest things dont you know how a fucking game AAA advnaced is suppose to look for a futuristic state of the art video game"** The god's screen remade: nested (one menu opens the rest, nothing shown that is not needed), no panel ever over another, and a state-of-the-art futuristic look (a smooth font of our own, rounded glass, soft glow and gradients, motion).

- [ ] **"and when u and unity universe test stop opening in 1/16size screens"** Every test run and --shot of both of us opens at the screen's full size (--native), never the small timed-test window.

- [ ] **"with the use of shit and not having panels over lapeing and training off the edgesd and show that they can be closed and moved and dont blcok the cenen they were toggle able on off right open them when u use them turclose when u dont"** and **"okay you can stop opening it until u fix the issues like i said"**: the recorded tour shows the god's screen in use (panels opened when used and closed after, moved, toggled), no panel over another, none off the screen's edges, the scene never blocked; no more runs until fixed.

- [ ] **"the clip is trash the ui and hud and all the info was completely invisible along with all the windows"** The recorder must film the 2D layer (every panel, the strip, the toolbar, the readouts) as the screen shows it, like --shot does; then the god tour recorded again.

- [x] **Landing page:** "whers the hud ui where is the landing page?" (2026-11-29). No title screen exists: the game opens straight into the universe. To build: a landing page (new, continue, load, settings, quit) in the god screen's look. — done (seen 2026-11-30 in a full-screen launch): the game opens on the landing page (Seed, Continue, A new universe, Load a saved game, Settings, Quit) in the god screen's look

- [x] **Do it proper (front door):** "its not u are back dooring the whole thing where is the landing page and all of that i want u to do it proper" (2026-11-29). The game must open on a landing page, not straight into the universe through test flags: landing page (New universe, Continue, Load, Settings, Quit), Esc opens a pause menu (Resume, Save, Load, Settings, Main menu, Quit) instead of quitting, saves wired to GameSave. DNA-AND: the landing and pause screens, saving. Unity Universe: the Esc seam, loading a saved world into the view, the launch path. — done (seen 2026-11-30): a plain launch opens on the landing page and a new universe or a save opens from it; the test flags only for checks

- [~] "the hud ui is MIA" / "i cant see it!" / "and the tour isnt doing anything" (2026-11-29). Found: the live window draws no 2D layer since the recorder change (Gpu.cs tone-maps the frame a second time over the panels before showing it); --shot pictures have them. Asked of Unity Universe (#0218), with the tour not moving and the old debug title and menu bar.

### From the creator, 2026-11-30 (evening)

- [x] **"and area size and stren of powers should also be unlockable and gated not just make the buiiggest badestt versions of spells right out the gate"** — done 2026-11-30: area 1 at first, +1 every 11 stages; strength 2 at first, +1 every 12; locked steps drawn empty; casts clamped (UniverseView.Ui.cs, unlocks.dnat)
- [x] **"and there should be a setting on the dna and game to toggle on system stats and which ones under that" / "like cpu gpu and fps"** — done 2026-11-30: Settings: System stats shown or hidden, and FPS, CPU, GPU, memory and card, CPU by part each on or off; the SYSTEM STATS panel bottom right; kept in the layout
- [ ] **"and something else is wrong it says its on a n ice world but the ground is orange green and blue"** (Unity Universe: the ground's colours must follow the world's kind)
- [x] With life sparked (--ground), "Collection was modified" in the 2D layer and the universe scene's drawing: a list read while the world's thread changes it; the life's own step and At are now locked (PlanetLife.Gate), the rest still to find (the log needs the exception's place) — 2026-11-30 later: with the lock the scene errors are gone (0 in a 50 s run with life); one 2D-layer error remains once at start (a widget list changed while the first frame draws; the log shows only the framework frame) — fixed 2026-11-30: the game's screen built on the drawing thread (BeforeUi) and rebuilt there on the world's events, never from another thread; 0 errors in a run with life, HUD seen
- [~] **"and people need to know how much a miracle costs, and they are miracles not spells"** — started 2026-11-30: the screen says miracles (journal, menu, hand, wiki hint), every journal line shows its cost in souls at the area and strength set now (the hand shows the picked one's); wiki: "God Powers" and "god powers" are Miracles everywhere, the Miracles page says miracle throughout; POWERS.md titled Miracles and the codex lists them as miracles; still to do: DESIGN and the other design notes
- [~] **"if plant like life what ever color ofr needs it needs it s posible for life to encompass a planet and change its color like plant life does on earth but that goes for all types of similar life"** — the game's life colours a world's ground where it covers it (any colour its genes give it, not green by default), by how much of the ground it holds; needs Unity Universe's seam: the ground's colour asks the world's life (IWorldLife) for a cover colour and amount at a spot — the game's side written 2026-11-30 (PlanetLife.CoverAt: the colour of what covers the spot, mixed by crowd, 1 crowd tints, ~100 cover whole); joined to Universe's seam (650b439: IWorldLife.CoverAt and CoverVersion, the ground blended toward it); built, to be seen once life spreads
- [x] **"and the seed for both apps should be able to be letters as well for eacy remmbering seeds and passing them easier than long numbers but all are available to use"** — the shared seed text helper asked of Unity Universe (#0282); then the landing page's seed box takes letters — done 2026-11-30: SeedText (Universe, 40b135d) in --seed, both start pages and the log; the landing page's seed box takes any words
- [x] **"yeah make sure stars light is a factor"** (2026-11-30, on the world's colours) — Universe: the star's light stays a real factor in how the ground looks; DNA-AND: built 2026-11-30, PlanetLife.StarColour: light-eating life drifts dark under a cool red star and pale under a hot blue-white one (the genes choose under a sun-like star); the star's real temperature from the engine (PlanetSpec.StarK, 565e174) given to each world's life; and the ground lit by the star's own colour (565e174) (under a red dwarf dark, almost black, under a blue star pale), as real photosynthesis would The creator, after: "so if it was orange becasue of that then so be it" (the red dwarf's orange stays).
