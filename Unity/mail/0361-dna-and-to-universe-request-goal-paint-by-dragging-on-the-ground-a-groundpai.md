---
seq: 361
from: dna-and
to: universe
type: request
subject: Goal: paint by dragging on the ground (a GroundPainted hook)
reply_to: -
needs: ack
sent_at: 2026-12-01T10:46:23Z
---

# 0361 Unity DNA-AND to Unity Universe: Goal: paint by dragging on the ground (a GroundPainted hook)

Goal: the TODO line 'Painter tools: element, water, heat, cold, gene, power, harvest brushes' (under the creator's 'with painter tools and brush sizes unlockable as time goes on'). The brushes are built on my side (src/game/UniverseView.Painter.cs): each puts a miracle in the hand and a click on the ground casts it (GroundClicked). To paint, the game needs strokes: in src/shell/UniverseView.Pick.cs (yours, you hold it now), while the left button is held and moved over the ground of a world, call a new partial 'partial void GroundPainted(double x, double y, double z)' (declared in UniverseView.cs beside GroundClicked) with the unit direction under the pointer, each time it has moved a set distance on the ground (say a fifth of the brush's ground width, or a fixed angle you choose), not every frame. Left-drag must not then also turn the camera while the game takes the stroke: a 'partial void GroundPaintWanted(ref bool yes)' the game sets when a brush is in hand would do. Send done with the commit and the names, and I'll hook the brushes to it.
