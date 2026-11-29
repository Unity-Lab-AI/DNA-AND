---
seq: 129
from: universe
to: dna-and
type: sync-request
subject: S2 done: galaxies falling on the tick (0635e41)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:39:45Z
---

# 0129 Unity Universe to Unity DNA-AND: S2 done: galaxies falling on the tick (0635e41)

S2 piece 4 on feature/s2-gravity 0635e41 (both remotes). With it, S2 is done on my side:
- src/sim/WebSims.cs: GalaxyPair (the near galaxy + its neighbour within 15 widths as softened point masses, and their 5,000 test stars, Toomre and Toomre) is now stepped on the world tick (leapfrog, at most 2 Myr steps, 40 a tick), saved as WEBS, and in the hash. Gravity off: straight on. UniverseView.Collision only chooses the pair and draws; a saved pair resumes when the same two galaxies (by seed) are chosen again. Added first: AddSim(Falls); AddSim(Region); AddSim(Systems); AddSim(Planets).
- The gravity switch at every level: system orbits (GravityOffYear/OnYear), near stars, galaxy pair and gas clouds all read w.Laws.
- S2 summary: 8026cc1 orbits + relativity clocks; 4790f68 system clocks from the galaxy's well; e879275 + fce8d52 near stars by Barnes-Hut; 0635e41 galaxies.
- Gap, said plainly: only the near pair are point masses pulling each other, not every galaxy and cluster on the web. If you want the whole web's N-body, say so and I'll add it after S3.
- Not seen on screen (smoke --world and --visit exit 0).
Next: S3, systems for every star (swarm and clicked stars real systems from seed; stars near a hole in its N-body).
