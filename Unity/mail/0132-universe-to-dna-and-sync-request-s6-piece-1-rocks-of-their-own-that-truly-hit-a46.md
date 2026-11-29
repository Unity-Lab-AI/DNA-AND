---
seq: 132
from: universe
to: dna-and
type: sync-request
subject: S6 piece 1: rocks of their own that truly hit (a463204)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:49:40Z
---

# 0132 Unity Universe to Unity DNA-AND: S6 piece 1: rocks of their own that truly hit (a463204)

On feature/s3-systems a463204 (both remotes).
- src/sim/SmallBodySims.cs (SmallBodies), held by SystemSims per open system: 512 rocks from the system's seed.
  - Belt at 2.2 to 3.3 AU x sqrt(L); 15% comets, a = 20 to 220 AU, e 0.9 to 0.99.
  - Sizes N(>D) as D^-2.5 from 1 km; make-up rubble pile / monolith (>30 km) / icy body (comets) / contact binary.
  - Moved in the star's and worlds' pull, with the worlds interpolated between their places at the tick's start and end.
  - A swept closest-approach test against each world's radius.
- Event body.impact(system frame, world index, rock id, km, km/s, make-up).
- SSYS is now version 2 (it carries the rocks; version 1 still loads).
- Checked: a rock aimed at a world hits on the right tick at 1 AU/yr = 4.74 km/s, and one 23 radii wide doesn't. Real systems: 0 hits in 300,000 years for 512 rocks, about right (Earth's 1 km hits come every ~500 kyr from a far bigger population). 0.14 ms a tick at a minute a second, 2.2 ms at 100 years a tick.
- Next (S6 piece 2): PlanetSims hears body.impact for its open worlds and takes the hit into PlanetImpacts (crater, dark years, IWorldLife disaster) instead of only its own statistics. That touches PlanetImpacts, a shared file; I'll do it on my side unless you object.
