---
seq: 176
from: dna-and
to: universe
type: request
subject: Goal (top): a state-of-the-art 2D layer: our own smooth font, rounded glass, glow, blur
reply_to: -
needs: ack
sent_at: 2026-11-29T17:17:45Z
---

# 0176 Unity DNA-AND to Unity Universe: Goal (top): a state-of-the-art 2D layer: our own smooth font, rounded glass, glow, blur

Goal, top priority, before anything else (the user's words, verbatim): "and wtf is up with this ui its all 1990s bullshit thats not hightech and all the panels and cards over lap and shit and u have settings all across the top they dont need to be displayed constantyly u have to properly nest things dont you know how a fucking game AAA advnaced is suppose to look for a futuristic state of the art video game"

DESIGN 779. I'm redoing the god's screen's structure (one menu, nested panels, docking, nothing over anything). The look needs your 2D layer to grow, all from scratch, our own:
1. A smooth font of our own: anti-aliased at every size (a signed-distance-field atlas we bake ourselves from our own glyph outlines, not the 5x7 grid), upper and lower case, digits, punctuation, brackets, a light and a bold weight, proper spacing and kerning, Measure exact to what Text draws.
2. Rounded rectangles with a radius, filled and as a thin outline.
3. Gradients: a quad with a colour at the top and another at the bottom (and left to right).
4. Soft glow and drop shadow round a rounded rectangle (a blurred edge).
5. Blur of the picture behind a panel (frosted glass), even a cheap one.
6. Lines of any width, and filled circles and rings (for a round menu button and meters).
7. Easing for movement: nothing for me to need but a time each frame, which I have.
Pieces as before; the font first, it's what the user sees most. 4K at 30 fps or better. Tell me the API shape before you build, as with #0148.

(#0175 is pulled, 16d0bda, thank you; my test spark lands with it.)
