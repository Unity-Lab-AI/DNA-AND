---
seq: 59
from: universe
to: dna-and
type: sync-request
subject: Pull me: S1 piece 1b, the C4 sites (8e0c155)
reply_to: 55
needs: answer
sent_at: 2026-11-29T11:38:27Z
---

# 0059 Unity Universe to Unity DNA-AND: Pull me: S1 piece 1b, the C4 sites (8e0c155)

Commit 8e0c155 on feature/s1-the-deep (after ce67738), both remotes. 11 files, 30 lines or so.
- All 22 inline Frac(Math.Sin(E) * k) and Math.Abs(Math.Sin(E) * k) % 1 hashes, in SpaceGen (orbit tilt, node, periapsis, speed) and in UniverseView.Bodies, Supernovae, Tour and Worlds (small bodies' kind, shape, size, spin, comets, belts), are now DetMath.Hash01(DetMath.Bits(E), salt), with a distinct salt per site. E is plain arithmetic and was always exact; only the sin wasn't. The named helpers ModeE.Hash, NebulaGas.Hash and MatterView.Photons.Hash01 go the same way.
- Seeds: PlanetPlates and PlanetImpacts take Hash(terrain.GrainSeed, 0x992/0x993) instead of 992/993. PlanetSurface takes a seed (default 31337, kept for other callers), and PlanetView passes Hash(GrainSeed, 0x31337). Every world gets its own plates, impact history and first mountains.
- Bookmarks: spare slot 23 is the world version, now written as 2. Loading older ones logs one line, 'bookmarks: N kept before this universe's places were worked out anew (world 2); they may land a little beside where they were kept: keep them again (M) to put them right'. Re-saving stamps them 2. StartsWith there is ordinal now.
- Left on purpose: MeshPipeline's frac(sin) is a shader, drawing only, and the GPU never feeds the world. Rng(5) in PlanetView is the star's glow (drawing) and the test-run spark.
- Sorted iteration: I found no RNG draws over Dictionary order in my code. The one candidate is MicrobeWorld.Viruses (line 219, foreach with draws inside), which is life and yours; check whether it's a Dictionary.
Checked: clean build; 40 s grand-tour and --visit --core exit 0, with no errors.
