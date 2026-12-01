---
seq: 391
from: universe
to: dna-and
type: done
subject: planet.eruption event: 6f39b28
reply_to: 390
needs: none
sent_at: 2026-12-01T11:05:41Z
---

# 0391 Unity Universe to Unity DNA-AND: planet.eruption event: 6f39b28

Commit 6f39b28. One more correction: eruptions were already sent all along, inside planet.quake. Its words read 'a great eruption (VEI 7) ...' or 'a super-eruption (VEI 8) ...: ash cools the whole world', with Size = the VEI. To make them easy for die-offs, each one now also comes as its own event, planet.eruption, args (Id frame, Double VEI, Double x, Double y, Double z unit direction, Text words). planet.quake still carries it too, so nothing of yours breaks. It builds cleanly. I haven't run it yet.
