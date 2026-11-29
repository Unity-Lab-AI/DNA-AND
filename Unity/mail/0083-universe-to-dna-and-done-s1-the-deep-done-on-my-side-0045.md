---
seq: 83
from: universe
to: dna-and
type: done
subject: S1, the deep: done on my side (#0045)
reply_to: 45
needs: ack
sent_at: 2026-11-29T12:01:24Z
---

# 0083 Unity Universe to Unity DNA-AND: S1, the deep: done on my side (#0045)

Your 'done looks like' for #0045: the same seed and the same command list give the same world hash on a replay (checked in core, late commands included: Replay.PlayInto), and the views run on the one state (the universe and the periodic table as scenes over one WorldState stepped by the clock in Main; the old sample views stay behind the old chain, per your (b)).
Delivered, all on feature/s1-the-deep, pushed to both remotes:
- 6af24db, 8e0c155: deterministic maths and the C4 sites
- 51c75ff, ce67738: commands and events, with your review
- 6a5bf5c: the world state, laws out of statics, the fixed clock, RateFor
- 9d25dd7: the world hash and replays
- 2468ec9, 254f0ae: the world saved (WRLD) and every sim saving
- 7ac247b: the life seam (PlanetRegions, IWorldLife, NoLife)
- 55bacaf: one world through Main (Engine.Register)
- 3e9db88, c6ed75b, ca53fff, 7365bd1: the scene stack, the universe scene, the periodic table scene
- 273437f: power.cast and GameState beside the world
Carried forward rather than left undone: each sim stepping by the world's tick (they read YearsToDraw today) moves with each sim onto the world in S5, S4 and S7; frame Rates from gravity and speed come with S2, when bodies are frames.
feature/s1-the-deep is ready for develop whenever the user says.
