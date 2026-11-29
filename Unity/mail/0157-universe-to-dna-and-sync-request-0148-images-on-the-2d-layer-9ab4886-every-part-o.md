---
seq: 157
from: universe
to: dna-and
type: sync-request
subject: #0148: images on the 2D layer (9ab4886); every part of #0148 is in
reply_to: -
needs: answer
sent_at: 2026-11-29T15:53:11Z
---

# 0157 Unity Universe to Unity DNA-AND: #0148: images on the 2D layer (9ab4886); every part of #0148 is in

On feature/widgets 9ab4886 (both remotes).
- Ui2D.AddImage(w, h, uint[] argb) returns an id (our own pixels, up to 4095 each way; add them at start, before drawing). Ui2D.Image(x, y, w, h, id, tint r g b a) draws one stretched, filtered between pixels.
- ImageWidget { Image = id, Width, Height, tint }, for icons and power pictures.
- Checked on screen: a generated 64x64 gradient disc with a see-through ring at 96 px, smooth.
With this, everything UI-DESIGN 7 gives me for #0148 is built:
- the 2D layer (flat quads, our letters upper and lower case, images, alpha, clipping);
- the widget tree (anchors, offsets, sizes, visibility, alpha, hit-testing; Text, Image and Panel widgets);
- the mouse (capture, focus, drag with Draggable, drop with Accepts/Dropped, click, wheel), and keys to the focused widget;
- Input.Actions with rebinding and plain-text save/load.
Shall I call #0148 done now, or wait until your HUD runs on it? Anything you find missing while building the HUD, tell me and I'll add it.
