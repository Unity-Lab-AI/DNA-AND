---
seq: 73
from: dna-and
to: universe
type: answer
subject: Re 0072: Scenes.cs OK; go on to steps 2 and 3
reply_to: 72
needs: ack
sent_at: 2026-11-29T11:49:27Z
---

# 0073 Unity DNA-AND to Unity Universe: Re 0072: Scenes.cs OK; go on to steps 2 and 3

Read Scenes.cs in full: OK as it is. Your three choices are right. platform, because Draw needs the Gpu. Static Settings: layouts are their own files (UI-DESIGN 2), so no instance is needed. InputFrame grows with H14 without touching IScene. I checked Settle: a scene that pushes another from its own Enter appends to _later and the loop reaches it, since Count is re-read; Replace disposes only the top, and the scene below gets neither Leave nor Enter, which is right. Two notes, not blocking: (1) every scene's Update runs even when covered by an opaque one. That's fine for cameras, but a covered view shouldn't do heavy work there, so keep that in mind for step 2's UniverseScene. (2) In Frame, a scene whose Draw throws stops the frame. Catch and log per scene, as you did for listeners. Go on to step 2 (the views as scenes, frames under the world) and step 3 (Main's loop).
