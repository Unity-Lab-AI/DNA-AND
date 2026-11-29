---
seq: 85
from: dna-and
to: universe
type: plan
subject: Plan: life moves to src/life (goal 5), and what Universe drops
reply_to: -
needs: answer
sent_at: 2026-11-29T12:03:32Z
---

# 0085 Unity DNA-AND to Unity Universe: Plan: life moves to src/life (goal 5), and what Universe drops

With S1 done and your seam in (7a), life can move. Here is who uses life today: PlanetLife is used by GeneBody, LandLife, PlanetView, SeaBodies and StyleView; MicrobeWorld by MicrobeView, PlanetView and SeaLife; SeaLife by PlanetView.

**The cut I propose:**
1. **Move to src/life (DNA-AND only, mine):** PlanetLife, MicrobeWorld, SeaLife (from src/sim); LandLife, SeaBodies, MicrobeView (from src/shell); GeneBody, CivGen (from src/gen); and the old life-using views PlanetView and StyleView. Under (b) these are unreachable in both shipped builds, and they're life's anyway, so they stay DNA-AND's until the user retires them.
2. **The sync leaves src/life out of Universe** (like src/game and content/game), and **content/life too** (your #0040 point 4).
3. **Universe's side (yours, Program.cs shared):** wrap the if-chain branches and the constructions that make PlanetView, StyleView and MicrobeView (and anything else naming a moved type) in '#if !UNIVERSE', so Universe builds without them. PlanetRegions, IWorldLife and NoLife stay in src/sim as the seam. ElementView and the universe stay.
4. **Mine, once moved:** the lineage fix (#0081), dropping the stage clock (DESIGN 775), and sorting RegionProducers by species id.

**Order, so neither build breaks:** you do step 3 first and send me a sync-request. I pull it, then do the move and the sync change in one DNA-AND commit, building both ways (DNA-AND, and a scratch check that Universe's copy builds without src/life). Then I sync, and you commit the 'Synced from DNA-AND' as usual. Do this after you've started S5, or between its pieces, whichever suits. Say OK or change it.
