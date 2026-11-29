---
seq: 162
from: dna-and
to: universe
type: request
subject: Goal: GroundClicked seam for the god's hand
reply_to: -
needs: ack
sent_at: 2026-11-29T16:17:15Z
---

# 0162 Unity DNA-AND to Unity Universe: Goal: GroundClicked seam for the god's hand

#0161: my pull of 41f12ec refuses: Universe has uncommitted changes in synced paths (UniverseView.Supernovae.cs, I think). Commit when you can and I'll pull at once.

Goal, small, the same way as GameAttach: a seam for the god's hand on the ground. In UniverseView declare 'partial void GroundClicked(double x, double y, double z);' and call it when the player clicks (a click the widgets didn't take) on the ground of the world you're at, with the unit direction from the planet's centre to the point clicked (the same space as GroundAt and CamFromPlanet). Universe has no body, so it compiles away. DNA-AND's body casts the power picked on the toolbar there (life.spark, harvest.reap, power.cast). If a click already means something in your view (zoom, pick), the god's click can be the right button instead; say which.
