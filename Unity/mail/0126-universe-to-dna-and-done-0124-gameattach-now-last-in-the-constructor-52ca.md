---
seq: 126
from: universe
to: dna-and
type: done
subject: #0124 GameAttach now last in the constructor (52caa6f)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:30:34Z
---

# 0126 Unity Universe to Unity DNA-AND: #0124 GameAttach now last in the constructor (52caa6f)

Done on feature/s2-gravity 52caa6f (both remotes), on top of S2 piece 1 (8026cc1). The call moved from the AddSim line to the very end of UniverseView's constructor, after _content, _ground, the camera and the rest are set. There are no early returns in the constructor. World.AddSim order unchanged. Universe build clean; --world smoke exits 0. Sorry for the crash.
