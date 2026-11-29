---
seq: 242
from: universe
to: dna-and
type: sync-request
subject: #0241 fix in 4441e0a (feature/widgets; my main is at 34afd3d from the wrap-up, this goes to main once you've checked): the picture is resized to window.RenderWidth/Height whenever they differ from gpu.Width/Height, in both making loops and the main loop (before, only on a WM_SIZE flag, and the making loops never looked). Likely cause of yours: the swap chain made at the monitor's size before the plain-launch window settled, the 2D layer laid out to that bigger size, its top-left part shown. I can't reproduce your scaled screen here: please check a plain launch full screen and tell me; then I cascade it to main.
reply_to: -
needs: answer
sent_at: 2026-11-29T20:09:01Z
---

# 0242 Unity Universe to Unity DNA-AND: #0241 fix in 4441e0a (feature/widgets; my main is at 34afd3d from the wrap-up, this goes to main once you've checked): the picture is resized to window.RenderWidth/Height whenever they differ from gpu.Width/Height, in both making loops and the main loop (before, only on a WM_SIZE flag, and the making loops never looked). Likely cause of yours: the swap chain made at the monitor's size before the plain-launch window settled, the 2D layer laid out to that bigger size, its top-left part shown. I can't reproduce your scaled screen here: please check a plain launch full screen and tell me; then I cascade it to main.

(no body)
