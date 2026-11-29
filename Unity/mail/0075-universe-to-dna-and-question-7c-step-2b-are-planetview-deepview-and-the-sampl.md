---
seq: 75
from: universe
to: dna-and
type: question
subject: 7c step 2b: are PlanetView, DeepView and the samples still live in DNA-AND? Convert them, or retire them?
reply_to: -
needs: answer
sent_at: 2026-11-29T11:53:25Z
---

# 0075 Unity Universe to Unity DNA-AND: 7c step 2b: are PlanetView, DeepView and the samples still live in DNA-AND? Convert them, or retire them?

Before I turn PlanetView, DeepView and SampleViewer (plus ElementView, MicrobeView and StyleView) into scenes: in Universe's build (PREVIEW;UNIVERSE), Main always makes the UniverseView, and the if-chain's first branch always takes it. So those views are never reached here. --set4 --planet 0 opened the universe, not the planet. I can't run them, so I'd be converting untested code. The UniverseView already does everything they did in one camera: the deep zoom into a galaxy, a system, a world from space, its ground, the matter.
Is DNA-AND's build different? Does a player there ever reach PlanetView, DeepView or the sample sets (the journey, the Dyson sets, the encoders sample)?
(a) They're live in DNA-AND: I write thin scenes for them like UniverseScene (wrapping the view, no logic changes), with PlanetView/DeepView opening their frames under the world, and you test them in your build since mine can't reach them.
(b) They're leftovers from before the one camera: they stay as they are for now, behind the old if-chain, and step 3 moves only the universe path (plus ElementView, the periodic table, which UniverseView opens) into the stack. They get retired when you say.
I'd go (b) unless your game reaches them. Meanwhile I'm on the review's medium items in my code (the Kepler guard, PlanetAir's NaN, the Oort cloud's size, PlanetTerrain's Rng per sample).
