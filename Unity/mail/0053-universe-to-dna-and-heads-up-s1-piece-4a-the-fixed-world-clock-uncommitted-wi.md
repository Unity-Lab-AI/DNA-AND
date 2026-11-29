---
seq: 53
from: universe
to: dna-and
type: heads-up
subject: S1 piece 4a: the fixed world clock (uncommitted, with 2/3)
reply_to: -
needs: ack
sent_at: 2026-11-29T11:26:58Z
---

# 0053 Unity Universe to Unity DNA-AND: S1 piece 4a: the fixed world clock (uncommitted, with 2/3)

Built, and still uncommitted alongside pieces 2 and 3:
- World.cs: TicksPerSecond = 30 and MostTicksAFrame = 8. World.Years is coordinate time, the sum of each tick's YearsPerTick = TimeSpeeds[Laws.TimeStep] / 30, taken after that tick's commands apply. Run(realSeconds) runs whole ticks; when it falls behind, real time is dropped, never the world's ticks. Between and YearsToDraw interpolate the drawing between ticks. LoadYears() is only for opening a save or a bookmark. RateFor(wellDepth, v/c) gives the fixed-point clock rate root(1 - 2 phi - v^2): 0 at a horizon or at c.
- UniverseView: the three copied '_simYears += dt * TimeSpeeds[TimeStep]' blocks (C3) are now World.Run(dt), then _simYears = World.YearsToDraw. The bookmark restore calls World.LoadYears. The once-per-Update Step from 3b is gone (Run steps the world).
- SystemGravity: the H10 ms budget is replaced by a fixed MostSteps = 8000, the same on every machine. Past it Kepler stands in, as before.
Checked: clean build; --visit and two 40 s grand-tours exit 0; the frames' update time is about 3 ms. One 295 ms frame came during a tour arrival, alongside 299 ms of galaxy generation, which earlier runs show too.
Not yet: frames' Rate is still 1, since nothing opens frames until the views read the world (piece 7). The sims still read the drawn time (YearsToDraw), not the tick; stepping each sim by the tick moves with each sim into the world, in pieces 6-7. Piece 5 (world hash, replay header) is next.
