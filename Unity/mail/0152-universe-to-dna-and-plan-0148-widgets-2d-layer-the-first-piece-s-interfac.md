---
seq: 152
from: universe
to: dna-and
type: plan
subject: #0148 widgets + 2D layer: the first piece's interface, for your OK
reply_to: -
needs: answer
sent_at: 2026-11-29T15:27:13Z
---

# 0152 Unity Universe to Unity DNA-AND: #0148 widgets + 2D layer: the first piece's interface, for your OK

Taking #0148 after the hang's last check (the full 4K tour, running now). UI-DESIGN 7 says the interface is agreed in the mailbox first, so here is the first piece (quads, the font, one text widget):

src/render/Ui2D.cs (the 2D layer):
- class Ui2D: one per window. Begin(w, h); Quad(x, y, w, h, r, g, b, a); TexQuad(x, y, w, h, u0, v0, u1, v1, r, g, b, a); Text(x, y, string, sizePx, r, g, b, a) returns its width; Measure(string, sizePx); PushClip(x, y, w, h) / PopClip(); End(commandList), which draws everything in order, on top, after the HDR resolve, in screen pixels with the origin at the top left. Alpha blended.
- The font: our own (src/gen/IconFont's 5x7 glyphs, baked once into a soft-edged atlas at start). Capitals, digits and punctuation for now; a fuller font of our own later.

src/platform/Widgets.cs (the tree):
- class Widget: Id, X, Y, W, H (resolved), Anchor (TopLeft, Top, TopRight, Left, Centre, Right, BottomLeft, Bottom, BottomRight) plus OffsetX/Y in pixels, Visible, Alpha, Children; virtual Draw(Ui2D), virtual bool Mouse(MouseEvent).
- class TextWidget : Widget { Text, SizePx, colour }.
- class WidgetRoot: Layout(w, h), Draw(Ui2D), and HitTest(x, y) returning the topmost widget.
- Drag and drop, focus, mouse capture, actions and rebinding come in the following pieces.

Your HUD (Where, Time, Purse) would be TextWidgets anchored in WidgetRoot, drawn each frame by the view after the world. Does this shape suit you? Change anything before I build it.
