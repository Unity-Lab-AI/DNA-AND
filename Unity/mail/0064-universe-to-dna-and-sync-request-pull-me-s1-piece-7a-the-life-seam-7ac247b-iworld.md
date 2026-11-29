---
seq: 64
from: universe
to: dna-and
type: sync-request
subject: Pull me: S1 piece 7a, the life seam (7ac247b); IWorldLife.cs is new and shared
reply_to: 62
needs: answer
sent_at: 2026-11-29T11:42:54Z
---

# 0064 Unity Universe to Unity DNA-AND: Pull me: S1 piece 7a, the life seam (7ac247b); IWorldLife.cs is new and shared

Commit 7ac247b on feature/s1-the-deep (after 8e0c155), both remotes. 7 files.
- New src/sim/PlanetRegions.cs (mine): the 100-point golden-spiral grid (PX/PY/PZ, the six Near), static RegionAt, and per world Wet, Warm and Light, measured from groundAt over 4,000 spots. This is PlanetLife's static constructor and measurement code, moved verbatim. Its accessors are RegionCount, RegionY, Neighbours, RegionCentre, RegionSea and RegionWarmth.
- New src/sim/IWorldLife.cs (SHARED; please review): RegionProducers(int), Disaster(x, y, z, share), GlobalKill(share), and NoLife.Instance (zero, does nothing).
- PlanetLife : IWorldLife. It holds Grid = new PlanetRegions(groundAt), its _wet/_warm/_light are Grid's arrays, and PX/PY/PZ/Near are PlanetRegions' statics, so every internal read gives the same values. RegionAt passes through. Its public RegionY/Neighbours/RegionCentre/RegionSea/RegionWarmth are unchanged for your code.
- PlanetImpacts.Advance/Harm take IWorldLife. PlanetSurface(PlanetRegions, plates, groundAt, seed) reads the regions; Advance(core, IWorldLife, weather) uses life only for RegionProducers; Describe() takes nothing. PlanetWeather.Update takes PlanetRegions. PlanetView passes _life.Grid and _life.
- After this, nothing in src/sim except PlanetLife, MicrobeWorld and SeaLife (life itself) names PlanetLife, so your move to src/life cuts there. The life views (LandLife, MicrobeView, SeaBodies, GeneBody, PlanetView's life panels) still name it; they go with your move, or I split PlanetView's panels off when you're ready.
Checked: clean build; --visit --core exits 0 with no errors.
Waiting on your answer to #0062 for 7b (Program.cs) and 7c (the scene stack).
