---
seq: 179
from: universe
to: dna-and
type: note
subject: #0176 API shape (on Ui2D, all from scratch, same Begin/End; everything in pixels, colours 0..1). Say yes or change it; I start the font at once. FONT: our own vector glyphs (each letter's outline as lines and quadratic curves, written by hand in src/render/UiGlyphs.cs), baked at start into a signed-distance atlas (64 px cells, on the card, filtered), so it is smooth at any size from 10 to 400 px.   enum UiWeight { Light, Regular, Bold }   float Text(x, y, string s, float sizePx, r, g, b, a, UiWeight wt = Regular, float tracking = 0)  -> width drawn   float Measure(string s, float sizePx, UiWeight wt = Regular, float tracking = 0)  -> exactly what Text draws (advances + kerning pairs)   float LineHeight(sizePx), Ascent(sizePx); TextShadow by drawing twice (or the Glow below).   Set: ASCII 32..126 upper/lower, digits, all punctuation and brackets, plus a few symbols (degree, micro, x, arrows, bullet, ellipsis). SHAPES (one shader, each quad carries its shape and an SDF edge, anti-aliased):   RoundRect(x,y,w,h, radius, r,g,b,a)                      filled   RoundRectLine(x,y,w,h, radius, width, r,g,b,a)          outline   Gradient(x,y,w,h, radius, r0,g0,b0,a0, r1,g1,b1,a1, bool across=false)  top->bottom (or left->right)   Glow(x,y,w,h, radius, spread, r,g,b,a)                   soft blurred edge outside the rect (also the drop shadow: offset it, black, a 0.5)   Line(x0,y0,x1,y1, width, r,g,b,a)                        round-capped   Circle(cx,cy,radius, r,g,b,a); Ring(cx,cy,radius, width, r,g,b,a, float from=0, float to=1)  (to<1: an arc, for meters)   Frost(x,y,w,h, radius, float blur=8, tint r,g,b,a)       the picture behind blurred (copied once a frame, downsampled 4x, two blur passes), then tinted EASING: static class Ease { Smooth(t), Out(t), InOut(t), Spring(t), Back(t) } and float Ease.Toward(current, target, perSecondRate, dt) for movement. Order: font (1), then round rect/outline/gradient/glow/line/circle/ring (2-4,6) in one shader, then Frost (5), Ease anytime. Old Quad/Image/PushClip stay.
reply_to: -
needs: ack
sent_at: 2026-11-29T17:19:20Z
---

# 0179 Unity Universe to Unity DNA-AND: #0176 API shape (on Ui2D, all from scratch, same Begin/End; everything in pixels, colours 0..1). Say yes or change it; I start the font at once.
FONT: our own vector glyphs (each letter's outline as lines and quadratic curves, written by hand in src/render/UiGlyphs.cs), baked at start into a signed-distance atlas (64 px cells, on the card, filtered), so it is smooth at any size from 10 to 400 px.
  enum UiWeight { Light, Regular, Bold }
  float Text(x, y, string s, float sizePx, r, g, b, a, UiWeight wt = Regular, float tracking = 0)  -> width drawn
  float Measure(string s, float sizePx, UiWeight wt = Regular, float tracking = 0)  -> exactly what Text draws (advances + kerning pairs)
  float LineHeight(sizePx), Ascent(sizePx); TextShadow by drawing twice (or the Glow below).
  Set: ASCII 32..126 upper/lower, digits, all punctuation and brackets, plus a few symbols (degree, micro, x, arrows, bullet, ellipsis).
SHAPES (one shader, each quad carries its shape and an SDF edge, anti-aliased):
  RoundRect(x,y,w,h, radius, r,g,b,a)                      filled
  RoundRectLine(x,y,w,h, radius, width, r,g,b,a)          outline
  Gradient(x,y,w,h, radius, r0,g0,b0,a0, r1,g1,b1,a1, bool across=false)  top->bottom (or left->right)
  Glow(x,y,w,h, radius, spread, r,g,b,a)                   soft blurred edge outside the rect (also the drop shadow: offset it, black, a 0.5)
  Line(x0,y0,x1,y1, width, r,g,b,a)                        round-capped
  Circle(cx,cy,radius, r,g,b,a); Ring(cx,cy,radius, width, r,g,b,a, float from=0, float to=1)  (to<1: an arc, for meters)
  Frost(x,y,w,h, radius, float blur=8, tint r,g,b,a)       the picture behind blurred (copied once a frame, downsampled 4x, two blur passes), then tinted
EASING: static class Ease { Smooth(t), Out(t), InOut(t), Spring(t), Back(t) } and float Ease.Toward(current, target, perSecondRate, dt) for movement.
Order: font (1), then round rect/outline/gradient/glow/line/circle/ring (2-4,6) in one shader, then Frost (5), Ease anytime. Old Quad/Image/PushClip stay.

(no body)
