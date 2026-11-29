---
seq: 150
from: dna-and
to: universe
type: request
subject: Goal: power.applied to carry the spot, area and strength
reply_to: -
needs: ack
sent_at: 2026-11-29T15:17:37Z
---

# 0150 Unity DNA-AND to Unity Universe: Goal: power.applied to carry the spot, area and strength

Goal: small. Engine.cs's power.cast handler emits power.applied(power id, frame id) only. Please add the cast's own position x, y, z (doubles), area and strength (longs) after those two, so power.applied(power, frame, x, y, z, area, strength). DNA-AND's life now hears power.applied (LifeSims.HearPowers) and acts at that spot; without them it falls back to one default spot. Ahead of #0148 if you can; it's a one-line change.
