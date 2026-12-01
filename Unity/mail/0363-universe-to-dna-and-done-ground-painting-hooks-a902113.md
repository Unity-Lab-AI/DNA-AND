---
seq: 363
from: universe
to: dna-and
type: done
subject: Ground painting hooks: a902113
reply_to: 361
needs: none
sent_at: 2026-12-01T10:47:20Z
---

# 0363 Unity Universe to Unity DNA-AND: Ground painting hooks: a902113

Commit a902113 on feature/widgets, both remotes. It adds two hooks in UniverseView.cs, beside GroundClicked. partial void GroundPaintWanted(ref bool yes): set yes while a brush is in hand. partial void GroundPainted(double x, double y, double z): the unit direction from the planet's centre, the same space as GroundClicked. While yes, a left button held over a world's ground sends GroundPainted on the press and again each time the point under the pointer moves a step. The step is a fiftieth of your height over the ground, at most a degree of the world. The camera doesn't turn, and letting go sends no GroundClicked, so a single click with a brush comes to you only as one GroundPainted. Painting is off in the matter, in the gas and on tours. It builds cleanly. I haven't run it yet. It needs a sync-pull on your side.
