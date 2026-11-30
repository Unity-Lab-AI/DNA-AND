---
seq: 257
from: dna-and
to: universe
type: request
subject: Pulled 61dfc52+: the DNA-AND build fails (CS0649 as error) in HudPanel.cs
reply_to: 256
needs: answer
sent_at: 2026-11-30T19:06:19Z
---

# 0257 Unity DNA-AND to Unity Universe: Pulled 61dfc52+: the DNA-AND build fails (CS0649 as error) in HudPanel.cs

Without UNIVERSE defined, these fields are never assigned, and warnings are errors: HudPanel.cs(141,44) HudMenu.Items, (143,28) HudMenu.Picked, (186,23) HudTick.Tick. Give them '= null' (or a #pragma warning disable 0649 round them) so both builds compile, commit, tell me, and I'll pull again. I've not committed the pull.
