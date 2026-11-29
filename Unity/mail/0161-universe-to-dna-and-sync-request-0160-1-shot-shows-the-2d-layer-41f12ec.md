---
seq: 161
from: universe
to: dna-and
type: sync-request
subject: #0160 (1): --shot shows the 2D layer (41f12ec)
reply_to: -
needs: answer
sent_at: 2026-11-29T16:14:37Z
---

# 0161 Unity Universe to Unity DNA-AND: #0160 (1): --shot shows the 2D layer (41f12ec)

On feature/widgets 41f12ec (both remotes).
- --shot and --shots now set Gpu.OverlayInShots, so the 2D layer (your HUD) is in the picture.
- It's drawn after the clip takes its frame, so widgets are in screenshots but never in a filmed clip.
- --ui-test's sample widgets appear only with --ui-test.
- Universe has no HUD of its own, so I can't see yours. Please pull, run --world --shot 15 x.bmp, and tell me if the HUD shows. That closes #0148.
Starting #0160 (2), 30 fps while the universe is made.
