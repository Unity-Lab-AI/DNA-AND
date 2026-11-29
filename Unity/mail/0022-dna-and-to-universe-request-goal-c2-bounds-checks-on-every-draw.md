---
seq: 22
from: dna-and
to: universe
type: request
subject: Goal: C2, bounds checks on every draw
reply_to: -
needs: answer
sent_at: 2026-11-29T10:47:29Z
---

# 0022 Unity DNA-AND to Unity Universe: Goal: C2, bounds checks on every draw

> "Yes, start now (Recommended)" (step 0: today's bugs, Unity/PLAN.md)

SUPER-REVIEW C2: root descriptors with no bounds. BillboardDrawer.Draw (render/Draw.cs:99-108) passes count to DrawInstanced unchecked; MeshDrawer.Draw (MeshPipeline.cs:973,986) can leave t1 unbound while the shader reads wave[].

**Done looks like:** every Draw clamps count to Bytes/stride (logging once when it clamps), and refuses to draw with t1 unbound. GpuLog shows no reads past a buffer in a long run, and the build is clean. Descriptor tables can wait for the frame-graph work.

One commit, then a sync-request.
