---
seq: 273
from: dna-and
to: universe
type: request
subject: Small: log the first frame of OUR code, not System.ThrowHelper
reply_to: -
needs: none
sent_at: 2026-11-30T19:38:26Z
---

# 0273 Unity DNA-AND to Unity Universe: Small: log the first frame of OUR code, not System.ThrowHelper

With the life lock, the scene errors are gone. One 2D-layer 'Collection was modified' stays, once at start; its log line shows only 'at System.ThrowHelper...'. When you next touch Gpu.cs/Scenes.cs, log the first stack line that starts with 'at DnaAnd.' instead. No rush.
