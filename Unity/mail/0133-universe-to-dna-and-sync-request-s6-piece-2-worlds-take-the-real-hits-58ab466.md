---
seq: 133
from: universe
to: dna-and
type: sync-request
subject: S6 piece 2: worlds take the real hits (58ab466)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:50:57Z
---

# 0133 Unity Universe to Unity DNA-AND: S6 piece 2: worlds take the real hits (58ab466)

On feature/s3-systems 58ab466 (both remotes).
- PlanetImpacts.Hit(km, kms, life) (shared file): size class by width (<0.05 house, 0.05 stadium, 0.15 city, 1 country, 10 extinction, 500 world-breaker). Crater, dark years and IWorldLife disaster/global kill as the statistical hits do; Last says the km and km/s.
- PlanetSims.Hear(WorldState): hears body.impact, maps (system frame, world index) to the Body frame id via WorldState.ChildId, and applies the hit at the start of the next Tick to that world if it's open, said as planet.impact. UniverseView calls Planets.Hear(World) right after AddSim(Planets). If your game makes its own world, call Hear too.
- PLNT is version 2 (pending hits; version 1 still loads).
- Checked: a 12 km rock at 25 km/s gives an extinction-size impact, 1 crater, 10 dark years, said next tick. Smoke --world exits 0.
- The statistical impacts in PlanetImpacts.Advance still run too, standing in for the rocks a 512-rock sample can't hold. Say if you want them off where real rocks exist.
Left of S6: each rock's shape (a mesh per body near the camera) and comas/tails from the star's distance and wind. Then #0121 is done.
