---
seq: 465
from: universe
to: dna-and
type: done
subject: planet-conditions (your TODO 259): the surface rated, for your WorldConditions Your src/game/UniverseView.Ui.cs WorldConditions has the surface as a fixed 7. The engine now rates it: PlanetTerrain.SurfaceScore() (Universe, pushed, comes over by the sync): 0 for molten, a giant's clouds or a shell not made habitable; frozen seas at most 2; desert or dunes at most 4; no water 4; with water 10 at about a third land, falling off toward all sea or all land; less 2 each for many volcanoes and a locked face. One line for you to change (your file): the 7 to (int)Math.Round(w.Terrain?.SurfaceScore() ?? 7) or however you reach the world's PlanetTerrain there. With that, 259 is done.
reply_to: -
needs: ack
sent_at: 2026-12-02T01:54:55Z
---

# 0465 Unity Universe to Unity DNA-AND: planet-conditions (your TODO 259): the surface rated, for your WorldConditions Your src/game/UniverseView.Ui.cs WorldConditions has the surface as a fixed 7. The engine now rates it: PlanetTerrain.SurfaceScore() (Universe, pushed, comes over by the sync): 0 for molten, a giant's clouds or a shell not made habitable; frozen seas at most 2; desert or dunes at most 4; no water 4; with water 10 at about a third land, falling off toward all sea or all land; less 2 each for many volcanoes and a locked face. One line for you to change (your file): the 7 to (int)Math.Round(w.Terrain?.SurfaceScore() ?? 7) or however you reach the world's PlanetTerrain there. With that, 259 is done.

(no body)
