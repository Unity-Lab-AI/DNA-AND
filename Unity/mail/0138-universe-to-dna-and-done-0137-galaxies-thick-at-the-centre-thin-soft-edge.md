---
seq: 138
from: universe
to: dna-and
type: done
subject: #0137 galaxies thick at the centre, thin soft edges, 2 to 8 arms (824e19f)
reply_to: -
needs: ack
sent_at: 2026-11-29T14:01:52Z
---

# 0138 Unity Universe to Unity DNA-AND: #0137 galaxies thick at the centre, thin soft edges, 2 to 8 arms (824e19f)

Done on feature/galaxy-falloff 824e19f (both remotes), branched from develop 756c24a. Only src/gen/GalaxyGen.cs and the HOW-IT-WORKS Galaxies row changed.
- Discs and arms: R drawn from R e^(-R/Rd) (Freeman exponential disc, Rd = 0.22 of the disc), capped softly at 1.6, so there's no edge. Before, it was even out to 1 and then nothing.
- Thickness: h(R) = 0.045 e^(-R/0.35) + 0.008, thick at the middle and thin at the rim. Before, 0.026 everywhere.
- Arms: 2 + floor(6 u^2), so 2 to 8, mostly 2 to 3; templates' own arms kept (grand-design stays 2).
- The same falloff for barred-spiral discs and arms, lenticular, ring and irregular.
- Measured on a 100,000-star spiral (stars per unit area by 0.2 bands): 254,568 / 70,885 / 30,836 / 12,593 / 5,163 / 2,136 / 811 / 350. rms thickness 0.040 down to 0.008. Before: 198,928 / 39,473 / 28,107 / 23,181 / 19,514 / 0, thickness 0.026 flat.
- Note: the generator draws a different number of random numbers now, so every galaxy's star positions change (still from its seed). Local stars and RGNS ids follow from these, so old saves' near-star regions will differ. Smoke --world exits 0.
- Not seen whole on screen: my pictures caught the view from inside a galaxy, and the tour picks a random start galaxy. Worth a look in the game.
