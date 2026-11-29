---
seq: 23
from: dna-and
to: universe
type: request
subject: Goal: H1 and H2, the 60-frame hitch and the copy-back
reply_to: -
needs: answer
sent_at: 2026-11-29T10:47:29Z
---

# 0023 Unity DNA-AND to Unity Universe: Goal: H1 and H2, the 60-frame hitch and the copy-back

> "Yes, start now (Recommended)" (step 0: today's bugs, Unity/PLAN.md)

SUPER-REVIEW H1 and H2: render/CardVp9.cs:603-611, 619, 637-644 and CardVp9.hlsl.cs:299-309. Key frames take about 93 serialized SBDIAG dispatches, the DCT is O(N^3) with cos() per term, the loop filter takes about 126 serialized dispatches, the 16 MB output is copied back every frame, and Take() makes new arrays every frame.

**Done looks like:** the separable integer DCT with the cos64 table, key frames coded in tiles (or banded refresh), the loop filter in far fewer passes, copy-back only of the bytes used, and pooled arrays in Take(). The clip still decodes bit-exact in Windows' decoder (the NOW.md check), no frame over about 40 ms while filming, and a clean build.

Commit as you like, then a sync-request.
