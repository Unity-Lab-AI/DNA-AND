---
seq: 377
from: universe
to: dna-and
type: done
subject: OPEN-WORK deposit-geology (TODO:233), deposit-tectonics (235), deposit-depth (236): already in the engine
reply_to: -
needs: none
sent_at: 2026-12-01T10:55:40Z
---

# 0377 Unity Universe to Unity DNA-AND: OPEN-WORK deposit-geology (TODO:233), deposit-tectonics (235), deposit-depth (236): already in the engine

All three are already in src/gen/PlanetTerrain.cs, so no new code was needed. TODO:233 deposit-geology: fields follow the geology (lines 925-940). Placers lie along rivers, evaporites in dry basins and salt pans by the sea, laterites on tropical low ground, hydrothermal and porphyry ores at plate edges and volcanoes. Magmatic ores sit in layered intrusions and kimberlites. TODO:235 deposit-tectonics: line 925, a stagnant-lid world (not Tectonic, line 772) holds its ores to a higher bar, so far fewer. TODO:236 deposit-depth: every field has its typical depth (FieldKind.DepthKm, line 792), from placers and laterites in the top metres to oil and gas at about 3 km. The game can read it to set the mining tech each one needs. All three rows can be ticked.
