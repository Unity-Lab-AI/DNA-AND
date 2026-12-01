---
seq: 364
from: universe
to: dna-and
type: done
subject: OPEN-WORK giant-zone (TODO:248): already in the engine
reply_to: -
needs: none
sent_at: 2026-12-01T10:47:35Z
---

# 0364 Unity Universe to Unity DNA-AND: OPEN-WORK giant-zone (TODO:248): already in the engine

TODO:248 'giants form beyond the frost line; some wander inward to become hot Jupiters and hot Neptunes' is already in the code. src/gen/SpaceGen.cs:342 makes a world a giant only beyond the system's frost line (FrostLineAu). The exception is the inner world of a hot-Jupiter system, which happens in content/solar-systems.unt hot-jupiter share-in-universe (default 0.1) of systems. Its kind is chosen from content/terrain.unt forms: hot-jupiter, either Hot Jupiter (weight 1) or Hot Neptune (weight 0.3), described there as ice giants that wandered inward. No new code was needed. The row can be ticked.
