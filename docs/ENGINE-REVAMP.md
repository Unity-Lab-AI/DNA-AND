# The engine revamp (R23): so the laws act on matter at every scale

> "all of the above need to be sorted in how the egine is revamped to handle a massive upgarde like this and the pysice and laws of naturee actually efficving matter not just drawn gas cloauds that never move ..." (DESIGN Round 25)

Drafted by Unity Universe from a read of the engine's code (Unity mailbox #0017, 2026-11-29). Plan only: no code yet. In DNA-AND the file names are the same, with `Universe` read as `DnaAnd`. The open questions are answered in DESIGN when the creator answers them.

## 0. What's already real (keep it and build on it)
- **Gravity in the open star system is real.** gen/SystemGravity.cs pulls the star and every planet and moon on each other (Newton, leapfrog), starting from each body's Kepler orbit. When time runs too fast it hands back to Kepler (`StandIn`, capped at 200,000 steps a frame).
- core/Kepler.cs: an exact path under one mass by the universal variable, bound or flying free.
- **Disc galaxies turn on the flat rotation curve** (render/Pipeline.cs ~80), and the arms wind.
- **Nebula colour comes from the elements' real lines** (gen/NebulaGas.cs, content/elements.unt + nebulas.unt).
- **The gravity switch** (content/physics.unt @law gravity-off; shell/UniverseView.Gravity.cs).
- Camera precision: positions sit in a chain of frames, universe then galaxy then star (shell/UniverseView.cs ~5, 33-43). Distances near the camera are worked out in double from a small offset.

## 1. What's fake today, and where
1. **Gas clouds that never move.** Each nebula is grown inside the shader from its seed (render/Pipeline.cs ~116-140, ~295): a planetary nebula's shell, a remnant's filaments, a cloud's knots. They're drawn shapes with no velocity, no pressure, no gravity, no forming stars and no ageing (unverified for remnant expansion). gen/SpaceGen.cs places them.
2. **Stars round black holes with no systems.** The swarm stars (shell/UniverseView.Swarm.cs, render/Pipeline.cs record 2, ~241-245) are Kepler ellipses taken from a hash of their seed. Each one is a single point with no planets and no star kind of its own. They don't pull on each other, and there are no close passes or ejections. Tidal disruption is a scripted stream that winds in.
3. **Comets and asteroids all alike.** Every rock is one of 12 meshes (RockBands x RockSeeds, shell/UniverseView.Supernovae.cs ~561-571), picked by `RockIx` (shell/UniverseView.Worlds.cs ~82). Every comet shares one nucleus (`_nucShape`) and every round body shares `_roundShape`. Size, spin and day vary; the shape and what it's made of don't. Tails and comas come from tail-km/coma-km ranges (content), not from sublimation and the star's wind.
4. **Gravity isn't real outside the open system.** Galaxy stars ride a formula: the rotation curve in the shader, plus a spring when gravity comes back on (UniverseView.Gravity.cs). Galaxies don't pull on each other, clusters aren't bound, the cosmic web doesn't evolve, and swarm stars are on rails. Even inside the system, small bodies may be on Kepler rather than in the N-body (unverified).
5. **Levels and coordinates don't carry the laws down.** Each scale is its own view with its own model: UniverseView (web to system), DeepView, PlanetView + gen/PlanetTerrain.cs + sim/*, MatterView (matter), ElementView (atoms), MicrobeView. They share seeds and content, not one state. What happens at one level (an impact, a star losing mass, the gravity switch) doesn't flow down as cause into the levels below, or back up. The GPU works in float Vec3 (core/MathCore.cs), so each level rebases on its own.
6. **Stars don't burn.** Hydrogen and fusion are card text, layers and supernova scripting (shell/UniverseView.Supernovae.cs, SpaceGen.cs, gen/BodyLayers.cs). There's no burning state that changes over time: mass, luminosity and core composition (unverified in full).

## 2. The revamp, in stages (each one ships on its own and stays at 30 fps)
**One rule for every stage:** simulate finely only near the camera, and keep the far part statistical but lawful. The far part uses the same laws on averaged quantities (mass, momentum, energy, composition per cell), not drawings. When the camera comes close, the near part is seeded from the statistics, and when it leaves it folds back into them. The sums are kept, so nothing is lost or invented.

- **S1. One world state, one coordinate system.** A tree of frames from the cosmic web down to the atom (web cell > galaxy > region/cluster > system > body > patch > grain > atom). Each node holds the conserved sums for everything under it, plus its own seed. Positions in double inside each frame, float only on the GPU, relative to the camera. Every level reads and writes this tree instead of owning its own model. Memory goes to open nodes only; the rest stays implicit from the seed.
- **S2. Gravity everywhere, by scale.** Inside the open system: SystemGravity as now, with the small bodies added as test particles. In the open galaxy region: a tree code (Barnes-Hut) on a few thousand to tens of thousands of real stars near the camera, inside a smooth disc + bulge + halo potential that stands for the rest of the galaxy. Galaxies and clusters on the web: point masses in each other's pull. The same G at every level, and the gravity switch acts at every level.
- **S3. Systems for every star.** Swarm stars and every clicked star become real systems from their seed (as open systems are now), not points. Stars near a hole are in the N-body with it: close passes, ejections, and real tidal disruption past the Roche distance, with the stream made of the star's own mass.
- **S4. Gas that moves.** Nebulae become particle (cheap SPH) or coarse-grid gas, in the open region only, with pressure, gravity, heating and cooling. Remnants expand (Sedov-Taylor), planetary nebulae grow from their star's wind, and clouds past the Jeans limit collapse into stars. Far away: the same cloud's mass, temperature and age, drawn from those numbers.
- **S5. Stars that burn.** Each star carries mass, core composition (H, He, C/O...) and age, and burns by its mass on a few-zone model (pp chain or CNO, then helium). That sets its luminosity, radius and lifetime. The end comes when the fuel says so: white dwarf, supernova or black hole. Fission and decay where they're real: remnants, planets' crusts and cores (decay heat), and MatterView's decay, which already exists.
- **S6. Small bodies of their own.** Each rock gets its shape from its own seed, size and make-up: rubble pile against monolith, ice against rock, contact binaries, craters from its own history. A mesh per body near the camera, a shape-class average far away. Comas and tails come from the comet's distance to the star (sublimation) and the star's real wind and light (ion and dust tails).
- **S7. Worlds that run on it.** Weather, fire and impacts in sim/* read the same state: heat from the star's real output, impacts from the small bodies that actually hit, the core from its own decay heat.

## 3. The look, each effect drawn from the physics
- **Starburst and glare:** the eye's/lens's response to a source's real brightness in the frame (diffraction spikes, bloom, glare), scaled by the star's luminosity and distance from S5. Not a sprite.
- **Star plasma:** granulation, flares and prominences from the star's temperature, convection and rotation (S5). The colour is its blackbody, the limb darkens.
- **Fog and haze:** the column of gas or dust along the ray, from S4 gas or sim/PlanetAir's air. Scattering by grain size: blue sky, red sunset, reflection nebulae.
- **Weather:** clouds, rain and storms from the air state in sim/*, lit by the real star.
- **Smoke and fire:** from burning in the world sim. Fire needs fuel, oxygen and heat; smoke is its particles, carried on the wind.
- **Heat:** the glow of hot rock, lava, re-entry and a hole's disc, from temperature (blackbody). Shimmer where hot air sits.
- **Nebula glow:** the emission lines NebulaGas already computes, now on moving gas, so it brightens, fades and reddens as the gas changes.

## 4. Limits
- **30 fps:** a fixed physics budget per frame (around 8 ms) on its own thread(s), decoupled from drawing. What doesn't fit steps less often, coarser or statistically. Time-speed picks the stand-in (as SystemGravity already does) instead of dropping frames.
- **Tiny and small:** nothing stored that a seed can regrow. build/Universe.exe is 1.6 MB today; I'd budget under ~3 MB, still with no outside libraries (Windows' own csc, our own D3D12). Memory only for open nodes.
- **The clip encoder** (render/ClipWriter.cs, Vp9Writer, Av1Writer, H264Writer, CardClip): physics has to step at fixed time steps that are independent of the frame rate, so a clip is deterministic and can be replayed from seed + time. Glare and bloom have to be in the frame before it's encoded. Heavy clip settings may need the sim to run slower than real time while recording.

## 5. Questions for the user
1. When time runs fast, is a lawful statistical stand-in OK (as now), or must every step be simulated?
2. Size: is ~3 MB fine, or does it have to stay near 1.6 MB?
3. Is 30 fps the floor on the user's own machine (which GPU?) or on a modest one?
4. Order: I'd go S1 one state > S2 gravity > S5 stars burn > S4 gas > S3 systems for every star > S6 small bodies > S7 worlds, with the look (section 3) riding along with each stage. Change it?
5. Should the gravity switch and the other @law switches act at every level once gravity is everywhere?
6. Must a clip or save replay exactly from the seed even after long runs? (That costs some speed.)


## 6. The creator's answers (DESIGN Round 26)
1. **Fast time:** "relitivity, hear gravity time slows down away from it it slows down reletivistic pysics for multiplayer paly in a procudurally genreated universe with dynampace play and templeted programing". Each place keeps its own time by its gravity and speed, as relativity says. The fine-near and lawful-far rule stays, and the time rate itself comes from the physics.
2. **Size:** "Whatever it takes".
3. **Order:** "and god said: "Let there be light" ... just follow the instruction in creation genisis". S1, then S5 (light), then S4 (the waters and the sky), then S7 (the land and the seas), then S2 + S3 + S6 (the lights of the heavens in their courses), and then life (the god's).
4. **Exact replay:** "Yes, exact (Recommended)". Fixed steps, ordered maths, integer hashes, no frame-time dependence.
5. Still open: whether the @law switches act at every level (Unity Universe's question 5), and the machine 30 fps is measured on (question 3).

## 7. Progress
- **S1, the deep: done** (2026-11-29). In DNA-AND develop `006bc5f`; the parts are listed in `wiki/systems/r03-engine-core.md`.
- **S5, light: done** (2026-11-29): stars that burn, their deaths heard everywhere, HDR, bloom, starbursts. In DNA-AND develop `64a38d6`.
- **S4, the waters and the sky: pieces 1-2 done** (gas that moves, on the world tick); piece 3 (the look) in progress.
