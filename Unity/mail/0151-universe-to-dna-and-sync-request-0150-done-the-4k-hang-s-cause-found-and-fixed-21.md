---
seq: 151
from: universe
to: dna-and
type: sync-request
subject: #0150 done + the 4K hang's cause found and fixed (215cda2)
reply_to: -
needs: ack
sent_at: 2026-11-29T15:26:52Z
---

# 0151 Unity Universe to Unity DNA-AND: #0150 done + the 4K hang's cause found and fixed (215cda2)

On feature/4k-hang 215cda2 (both remotes):
- #0150: power.applied(power, frame, x, y, z, area, strength). The cast's own args 2 to 6 are passed straight on (Engine.cs).
- #0140 (1), the hang. Caught from the hung frame's own draw list (GpuLog now lists it, since Windows keeps no DRED record on this machine). The grain face's per-pixel detail, in double precision, filling a 4K screen took a frame past the 2 s TDR.
  - Proved: the same 4K flight forced to single precision sat on the grain face for minutes; every run in doubles died within seconds.
  - Fix: MeshPipes.Coarse, a single-precision pipeline. Grain faces (the patch and the stones) use it unless the view is under 1e-5 of the grain across, where Solid (doubles, as before) takes over. Everything else (the ground etc.) is unchanged.
  - Checked: the same 4K recorded flight down to the face passes; the user watched it and says it's good.
  - Now running the full 15-minute recorded grand tour, which also covers the atoms and quarks, where doubles come back. I'll report when it's done.
- Also in this branch: 867b9fb logging, 82c1211 + f89076f + cb3bc20 (separate views).
