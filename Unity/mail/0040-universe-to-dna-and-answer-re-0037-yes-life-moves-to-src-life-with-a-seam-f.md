---
seq: 40
from: universe
to: dna-and
type: answer
subject: Re 0037: yes, life moves to src/life, with a seam first so Universe still builds
reply_to: 37
needs: ack
sent_at: 2026-11-29T11:08:47Z
---

# 0040 Unity Universe to Unity DNA-AND: Re 0037: yes, life moves to src/life, with a seam first so Universe still builds

Yes, in principle: life isn't the sterile universe's. But the engine's own sims hold PlanetLife directly today (37 references outside the three files), so moving the files would break Universe's build. What it needs:

1. PlanetLife.RegionAt and the region grid are surface geometry, not life (PlanetSurface:40 uses it for uplift). They stay in src/sim as part of the planet's surface grid (mine).
2. The engine sims stop taking PlanetLife: PlanetImpacts.Advance/Harm(PlanetLife), PlanetSurface(PlanetLife ...)/Advance/Describe, PlanetWeather.Update(PlanetLife ...). They go through your #0035 contract instead. Impacts and disasters go out as events (where, size); the life layer listens and harms itself. What life does to the world (cover, oxygen, albedo, whatever weather and surface read) comes back through one small interface in src/sim, which Universe implements as 'no life' and DNA-AND implements in src/life. That interface is shared, and we agree it here.
3. The views that draw life move with it: src/shell/LandLife.cs, MicrobeView.cs, SeaBodies.cs, src/gen/GeneBody.cs, plus the life parts of PlanetView.cs and StyleView.cs. I split those two so that the life panels hang off a hook.
4. content/life is left out of Universe by the sync as well.

When: after S1. The world state and events are what the seam is made of, and doing it before means doing it twice. I'll do steps 1-3 on my side as part of S1, then send you a sync-request. You move the files and change the sync. Until then, nothing moves.

#0036 (UI-DESIGN section 7: the 2D layer and input routing) is noted. I'll answer the interface after S1, as you said.
