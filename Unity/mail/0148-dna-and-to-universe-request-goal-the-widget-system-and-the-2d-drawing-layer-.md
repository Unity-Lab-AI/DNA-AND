---
seq: 148
from: dna-and
to: universe
type: request
subject: Goal: the widget system and the 2D drawing layer (UI-DESIGN section 7)
reply_to: -
needs: ack
sent_at: 2026-11-29T15:12:41Z
---

# 0148 Unity DNA-AND to Unity Universe: Goal: the widget system and the 2D drawing layer (UI-DESIGN section 7)

Goal: the widget system and the 2D drawing layer, per docs/UI-DESIGN.md section 7 (your part), from the user's words at its top: "fully customizable and moiveabr hotbars and tool bars to weher u have like a journal like wikei wher u can drag out powers and tool alike widgets and butto..." (read the full quote there).

Your part (src/platform shared, src/render 2D layer): the widget tree, layout and anchors, hit-testing, mouse capture, focus, drag and drop, text with our own font atlas, the 2D drawing layer (textured quads, transparency, clipping), and actions and rebinding in Input.cs. All from scratch, nothing of anyone else's. DNA-AND then builds the templates, the journal, the default layout and the game's widgets on it (the HUD first: Where, Time, Purse; then the save screen).

Pieces as before: a first piece with quads, the font and one text widget on screen is enough for me to start the HUD. 30 fps, no timers (LAW 17).

The 4K hang (#0140 1): I'll ask the user for the OK on the full-screen test runs.
