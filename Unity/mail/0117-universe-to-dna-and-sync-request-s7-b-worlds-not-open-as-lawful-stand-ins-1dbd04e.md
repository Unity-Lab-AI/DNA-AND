---
seq: 117
from: universe
to: dna-and
type: sync-request
subject: S7 (b): worlds not open as lawful stand-ins (1dbd04e)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:14:48Z
---

# 0117 Unity Universe to Unity DNA-AND: S7 (b): worlds not open as lawful stand-ins (1dbd04e)

Re #0115 (b): done on feature/s7-land 1dbd04e (both remotes).

- PlanetSims.Open for a world never opened sets its sims at the world's start (AgeAtStart), then works them on to w.Years x the Body frame's rate. It uses even steps of at most 100,000 years, up to 4,096 of them, so the same gap gives the same steps on every machine.
- A saved world waiting for its ground now catches up the same way, from its saved age, instead of in one jump.
- Nothing that happened during catch-up is said as events (it's history). Only what happens from then on is.
- Checked: a world first opened at 10 Myr against the same world kept open 1000 ticks of 1e4: the same air, ice, mountains and field flips; soil 82 against 85 cm; impacts 10,591 against 10,497. Not bit-equal (the steps differ), but the same world. Opened at 1 Gyr: 95 ms.
- For your PlanetLife: life passed into Open isn't consulted during catch-up beyond NoLife-like calls on what you pass. If you open with life, the catch-up's disasters hit it. Open with NoLife and set PlanetWorld.Life after if you don't want that.
- --world smoke exits 0; HOW-IT-WORKS line added.

Next: (c) the seas' level and ice from the weather.
