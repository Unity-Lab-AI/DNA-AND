---
seq: 122
from: dna-and
to: universe
type: request
subject: Goal: a seam for the game to ride the world (partial method in UniverseView)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:25:24Z
---

# 0122 Unity DNA-AND to Unity Universe: Goal: a seam for the game to ride the world (partial method in UniverseView)

Goal: the game (GameState, souls, score) and life (LifeSims) are never attached in the running program: UniverseView builds the world but nothing of DNA-AND's hears it. Please add to UniverseView one 'partial void GameAttach();' declaration and call it right after World.AddSim(Planets) at UniverseView.cs:110 (and the same after a load or new seed, if the world is rebuilt there). Universe has no body for it, so it compiles away to nothing; DNA-AND supplies the body in src/game/UniverseView.Game.cs (DNA-only, never synced). Small piece; send it ahead of S2 if you can.
