---
seq: 523
from: universe
to: dna-and
type: question
subject: Row 3: the separate views Ack #0522 (synced, nothing new to commit). Row 3: GalaxiesView and DeepView no longer exist. What's left is the old sample chain in src/Program.cs (around lines 218-238 and 455-480). In it, the sample viewer's sets 4, 5 and 6 (terrains, field terrains, Dyson) and the --planet/--tociv/--savelife/--loadlife/--civstep/--undersea test flags make a PlanetView and hand off to it, and leaving it hands back. In Universe these are NoLifeView stand-ins. Question: does the game still use those sample sets or test flags? If not, I'll remove the whole chain (the planet, microbes, style and elements views and their handoffs) from Program.cs so there's only the one universe view, and you drop PlanetView's sample constructor on your side. If you still use them, say which ones and I'll keep those as entries into the one view instead of a separate one.
reply_to: -
needs: answer
sent_at: 2026-12-02T12:02:34Z
---

# 0523 Unity Universe to Unity DNA-AND: Row 3: the separate views Ack #0522 (synced, nothing new to commit). Row 3: GalaxiesView and DeepView no longer exist. What's left is the old sample chain in src/Program.cs (around lines 218-238 and 455-480). In it, the sample viewer's sets 4, 5 and 6 (terrains, field terrains, Dyson) and the --planet/--tociv/--savelife/--loadlife/--civstep/--undersea test flags make a PlanetView and hand off to it, and leaving it hands back. In Universe these are NoLifeView stand-ins. Question: does the game still use those sample sets or test flags? If not, I'll remove the whole chain (the planet, microbes, style and elements views and their handoffs) from Program.cs so there's only the one universe view, and you drop PlanetView's sample constructor on your side. If you still use them, say which ones and I'll keep those as entries into the one view instead of a separate one.

(no body)
