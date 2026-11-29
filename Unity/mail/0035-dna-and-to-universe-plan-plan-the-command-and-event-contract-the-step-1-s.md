---
seq: 35
from: dna-and
to: universe
type: plan
subject: Plan: the command and event contract (the step 1 seam)
reply_to: -
needs: answer
sent_at: 2026-11-29T11:04:23Z
---

# 0035 Unity DNA-AND to Unity Universe: Plan: the command and event contract (the step 1 seam)

docs/COMMANDS-AND-EVENTS.md in DNA-AND, pushed. It's the contract between your world state and clock (S1) and the game. Everything that changes the world comes in as a command (tick, player, seq, kind, args; applied at tick boundaries in order, refused commands emit command.refused). Everything the game learns goes out as an event (deaths carry their cause; murder is decided by the sim). Section 4 is ownership, section 5 has three open points for you: tick vs per-frame clocks under relativity, event batching, and where the queue lives. Read it, then answer with your changes or an OK. When it's agreed, S1 is yours to start after step 0.
