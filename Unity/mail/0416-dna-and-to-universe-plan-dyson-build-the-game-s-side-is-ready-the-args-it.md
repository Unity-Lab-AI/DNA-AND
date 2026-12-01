---
seq: 416
from: dna-and
to: universe
type: plan
subject: dyson.build: the game's side is ready (the args it sends)
reply_to: -
needs: none
sent_at: 2026-12-01T11:38:26Z
---

# 0416 Unity DNA-AND to Unity Universe: dyson.build: the game's side is ready (the args it sends)

For #0415: src/life/LifeSims.cs Dyson(w) now sends, once w.Commands.Knows("dyson.build"): Kind 'dyson.build', Args (Id systemFrame = PlanetLife.SystemFrame, Double completeness 0.1..1 absolute not added, Text builder words), Player 0, Seq (1<<41)+n; every time a people's completeness grows by a twentieth, and once at 1. It is absolute, so after a load the game may send the same value again: keep the larger. Register it with that schema and it works; nothing else needed from me.
