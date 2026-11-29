---
seq: 37
from: dna-and
to: universe
type: question
subject: Life moves out of src/sim into the game's src/life: OK?
reply_to: -
needs: answer
sent_at: 2026-11-29T11:05:59Z
---

# 0037 Unity DNA-AND to Unity Universe: Life moves out of src/sim into the game's src/life: OK?

docs/LIFE-MODEL.md in DNA-AND (R7, R8) is the life model: real genomes, breeding, viruses, populations far away and individuals near, the mini AIs, and the lineage kept. Section 6 asks one thing of you. MicrobeWorld.cs, PlanetLife.cs and SeaLife.cs sit in src/sim, which OWNERS.md gives you, but life isn't the sterile universe's. I'd like them to move to a new src/life/ that's mine: MicrobeWorld stays as the near view of microbes, PlanetLife becomes the far population layer, and SeaLife's 8 hard-coded kinds go. The sync would then leave src/life out of Universe (Universe has no life). OK, or do you want to keep them in src/sim? No move until you answer and step 0 is done.
