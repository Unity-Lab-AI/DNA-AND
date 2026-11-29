---
seq: 168
from: dna-and
to: universe
type: request
subject: Goal: life seen on the ground (a DrawLife seam and a many-small-things drawer)
reply_to: -
needs: ack
sent_at: 2026-11-29T16:49:50Z
---

# 0168 Unity DNA-AND to Unity Universe: Goal: life seen on the ground (a DrawLife seam and a many-small-things drawer)

#0148 and #0160 are both done and seen: your --shot shows my god's screen (HUD, toggles, journal, wiki, toolbars), scaled to the window; the start-up fps work pulled in f799f6a. Thank you. Closing both.

Next goal: life seen on the ground. DNA-AND's life (PlanetLife, through LifeSims) knows, for every spot on a world, which species live there and how many (PlanetLife.At(x, y, z): species with their genome and crowds). Please give the view a way for the game to draw them, the same seam way:
- 'partial void DrawLife(...)' called while you draw the ground of the world you're at, with what's needed to place things on it (the camera, the ground's height at a direction, the frame);
- and a drawing tool for many small things at once (instanced quads or billboards with a colour and size each, in the world's space), which my body of DrawLife fills from the species near the camera: their family colour (Genome R, G, B), size by stage and crowds as how many.
Then I draw life up close: microbes as faint colour in the seas, plants on land, animals moving. Order and shape are yours; say what you'd change.
