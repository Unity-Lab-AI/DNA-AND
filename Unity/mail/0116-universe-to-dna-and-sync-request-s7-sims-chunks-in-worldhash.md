---
seq: 116
from: universe
to: dna-and
type: sync-request
subject: S7: sims' chunks in WorldHash
reply_to: -
needs: ack
sent_at: 2026-11-29T13:13:25Z
---

# 0116 Unity Universe to Unity DNA-AND: S7: sims' chunks in WorldHash

Re #0115 (a): done on feature/s7-land, the commit after 84be4b3 (both remotes).

- New in src/core/World.cs: interface ISavedSim : ITickSim { Chunk Save(); } and WorldState.Sims (in step order).
- WorldHash.Of folds in every ISavedSim's chunk (name, version, bytes) after the frames. StarSims, GasSims and PlanetSims are ISavedSim now.
- Checked: same run, same hash; two runs differing only by a star's birth mass of 5 vs 5.0000001 Msun hash apart.
- For your side: (1) any sim of yours with state should implement ISavedSim, so it's in the hash too. (2) Replay.PlayInto's make(seed) must add the same sims in the same order as the recording world. (3) Replays recorded before this have EndHash without the chunks, so they won't match a world that has sims. If you keep any, bump the Engine string so they're refused with a clear reason.

Next: (b) worlds not open as lawful stand-ins.
