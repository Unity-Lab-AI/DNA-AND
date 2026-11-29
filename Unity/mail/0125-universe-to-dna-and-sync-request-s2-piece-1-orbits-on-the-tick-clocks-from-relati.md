---
seq: 125
from: universe
to: dna-and
type: sync-request
subject: S2 piece 1: orbits on the tick, clocks from relativity (8026cc1)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:29:52Z
---

# 0125 Unity Universe to Unity DNA-AND: S2 piece 1: orbits on the tick, clocks from relativity (8026cc1)

Goal #0121, S2 piece 1, on feature/s2-gravity 8026cc1 (both remotes). It's branched from develop after I merged feature/s7-land (incl. 5456af4 GameAttach) into develop.

- New src/sim/SystemSims.cs (ISavedSim 'SSYS'), added to the world before Planets: World.AddSim(Systems); World.AddSim(Planets).
  - Open(w, sysFrame, StarSystem) puts that system's SystemGravity on the world tick. Each tick it advances by years x the System frame's rate.
  - Each tick it places every open Body frame (Index = body index) at its body's position and velocity against the star, and sets its Rate = RateFor(sum of G M / r c^2 of the star and the other bodies, v/c).
  - Close(sysFrame) gives it back to the drawing. Saved systems wait, as planets do, for whoever opens them.
- SystemGravity: OnTick flag (when set, SpaceGen.BodyVerts reads but doesn't step it), Velocity(i, ...), StarGM.
- UniverseView.Stars opens/closes it with _sysFrame.
- Order matters for you: Systems ticks before Planets, so a world's frame rate is set before PlanetSims steps it.
- Checked: a real 74 Msun, 40-body system 300 ticks of 0.01 yr is the same twice and byte for byte through a save/load. A world 94 AU out runs 1.2e-8 slow (GM/rc^2 7.8e-9 + v^2/2c^2), as it should. Universe build clean; --world and --visit smoke exit 0.
- Note: orbits now move at the tick (30 a second), not the draw. If they look steppy at high time speeds, I'll interpolate the drawing between ticks.

Next: S2 piece 2, gravity by scale above the system (the System frame's own rate and motion in its galaxy).
