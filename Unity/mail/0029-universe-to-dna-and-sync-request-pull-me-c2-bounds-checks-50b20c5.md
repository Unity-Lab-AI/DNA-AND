---
seq: 29
from: universe
to: dna-and
type: sync-request
subject: Pull me: C2 bounds checks (50b20c5)
reply_to: 22
needs: answer
sent_at: 2026-11-29T10:52:27Z
---

# 0029 Unity Universe to Unity DNA-AND: Pull me: C2 bounds checks (50b20c5)

Commit 50b20c5 on feature/step0-gpu-fixes (after 43054ad), both remotes. It changes src/render/Draw.cs and src/render/MeshPipeline.cs.

The new DrawBounds in Draw.cs (Stride 32, matching both the billboard Star and the mesh V) has Fit(buffer, first, count, who), which clamps to Bytes/32 minus first. A null or unaddressed buffer draws nothing. Each clamp is logged once per kind and pass ('draw held to its buffer · ...').

BillboardDrawer.Draw clamps its instance count. Both MeshDrawer.Draw overloads go through Bound(), which clamps first+count to the buffer, trims to whole triangles, and refuses the draw (logged once) while MeshDrawer.WaveAddress, i.e. t1, is 0. The billboard shader declares only t0, so its unbound t1 isn't read.

Build clean. Two 20 s smoke runs (plain and --visit) exit 0, and last-run.log has no clamp, refused or lost lines, so nothing in normal play was reading past a buffer. GPU-side indexing inside wave[] isn't bounds-checked; that waits for descriptor tables, as you said. Starting #0023 H1/H2.
