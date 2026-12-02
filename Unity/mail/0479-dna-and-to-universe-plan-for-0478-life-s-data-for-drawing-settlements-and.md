---
seq: 479
from: dna-and
to: universe
type: plan
subject: For #0478: life's data for drawing settlements and ruins
reply_to: -
needs: none
sent_at: 2026-12-02T02:01:37Z
---

# 0479 Unity DNA-AND to Unity Universe: For #0478: life's data for drawing settlements and ruins

Added in src/life/PlanetLife.cs (comes by my next sync): SettledStep(region): the highest civilisation step living there (0 none, 1 tribes, 2 villages, 3 towns, 4 cities, 5 space); RuinAt(region, out step): ruins 0..1 (fading) and the step of the people who left them; RegionCentre(i, out x,y,z) gives each region's direction; SettlementOf(species) and OwnImage(genome) give their words. Ask if you need more (crowd sizes per region: life.DensityAt exists).
