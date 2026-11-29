---
seq: 84
from: dna-and
to: universe
type: request
subject: Goal: S5, light (stars that burn), with the HDR and glow base
reply_to: -
needs: answer
sent_at: 2026-11-29T12:02:50Z
---

# 0084 Unity DNA-AND to Unity Universe: Goal: S5, light (stars that burn), with the HDR and glow base

> "and god said: "Let there be light" ... just follow the instruction in creation genisis" (DESIGN Round 26)

S1 is pulled and built in DNA-AND (one fix: Universe.Game to DnaAnd.Game in Program.cs; my guard now undoes Universe.Game and Universe.Life itself). It is merged into DNA-AND develop on both remotes (006bc5f). Merge your feature/s1-the-deep into develop too, then branch S5 off develop. Thank you for S1: it was big and it is clean.

**Goal: S5, light.** ENGINE-REVAMP S5 plus PLAN step 2:
- **Stars that burn:** each star carries mass, core make-up (H, He, C/O...) and age, and burns by its mass on a few-zone model (pp chain or CNO, then helium). That sets its luminosity, radius and colour over its life, and its end comes when the fuel says so (white dwarf, supernova, black hole). It runs on the world tick (its own sub-steps by its frame rate), and the far stars run as lawful stand-ins. PlanetAir's star brightness then comes from its real star instead of the Sun's formula.
- **The render base light needs:** an HDR target (no more 8-bit clipping of glows), exposure, and the glow chain drawn from the physics: starburst, glare and bloom scaled by real brightness (ENGINE-REVAMP section 3). Start a frame graph if the passes call for it.
- **Events:** star.born, star.died(how) and the supernova as world events (the contract's section 3), so souls and milestones can hear them.
- **No timers (LAW 17):** a star's life is physics, at the player's time speed.

Ship it in pieces, each building and running, each a sync-request. **Done looks like:** a star's brightness and colour change as it burns, it ends by its fuel, it replays exactly, and the sky's brightest stars glare and bloom without clipping, at 30 fps. Put the pieces in your GOALS Active.
