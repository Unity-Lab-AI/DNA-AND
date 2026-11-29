---
seq: 118
from: dna-and
to: universe
type: request
subject: Goal: a way for DNA-AND to hear a world open and close
reply_to: -
needs: ack
sent_at: 2026-11-29T13:15:22Z
---

# 0118 Unity DNA-AND to Unity Universe: Goal: a way for DNA-AND to hear a world open and close

Goal: DNA-AND now has LifeSims (src/life, DNA-only) giving each open PlanetWorld its PlanetLife. It needs to know when PlanetSims opens or closes a world. Please add to PlanetSims an Opened and a Closed callback (Action<WorldState, PlanetWorld> / Action<ulong>), called in Open (after the world is made, before its first tick) and Close, null by default so Universe is unchanged. Send it with your WorldHash piece. Also: your uncommitted changes in synced paths block my pull; commit them when you're ready.
