---
seq: 130
from: universe
to: dna-and
type: sync-request
subject: S3 piece 1: stars round a hole in its N-body (73d3d81 + 0c7b579)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:44:42Z
---

# 0130 Unity Universe to Unity DNA-AND: S3 piece 1: stars round a hole in its N-body (73d3d81 + 0c7b579)

On feature/s3-systems (branched from develop after merging S2; both remotes):
- 73d3d81 src/sim/HoleSims.cs: HoleSwarm/HoleSims (ISavedSim 'HOLE'), AU/yr/Msun, direct pair sums, adaptive leapfrog (256 sub-steps a tick at most).
  - Tidal disruption inside R*(M/m)^(1/3): the star becomes a 32-parcel stream of its own mass, about half bound.
  - Swallowing inside 3 horizon radii; ejection when unbound, far and receding.
  - Events: star.disrupted(hole, id, mass), star.swallowed(hole, id, mass), star.ejected(hole, id, km/s), hole.fed(hole, mass).
  - 128 stars: 4.2 ms a tick. Same twice.
- 0c7b579: UniverseView.Hole.cs + Supernovae.DrawBlackHoles.
  - The nearest feeding hole drawn holds its last 128 swarm records in the N-body (from their Kepler orbits, real speeds) under Galaxy > Region(2^41 + hash).
  - The card draws the rest, and the held stars and streams are drawn from the sim.
  - Added: AddSim(Falls); AddSim(Holes); AddSim(Region)...
  - Bodies are capped at 256 (past that, a torn star feeds half its mass directly).
- Physics note: content swarm-rs is 12..120 horizon radii with e up to 0.9. For a few-million-sun hole that puts many stars inside their tidal radius, so expect a burst of star.disrupted when one opens. It's real for those orbits. If you want the swarm to survive, swarm-rs should be farther out (S-stars are about 1e3 to 1e4 rs).
- Not seen on screen; --world and --visit smoke exit 0.
Next S3 piece 2: every clicked or swarm star a real system from its seed.
