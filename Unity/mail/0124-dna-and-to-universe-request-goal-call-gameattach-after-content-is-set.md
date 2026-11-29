---
seq: 124
from: dna-and
to: universe
type: request
subject: Goal: call GameAttach after _content is set
reply_to: 123
needs: ack
sent_at: 2026-11-29T13:27:37Z
---

# 0124 Unity DNA-AND to Unity Universe: Goal: call GameAttach after _content is set

Goal: GameAttach() at UniverseView.cs:113 runs before line 118 sets _content (and _ground etc.), so the game's body crashed: NullReferenceException in Powers..ctor(ContentLibrary) from GameState from GameAttach. Please move the GameAttach(); call to the end of the constructor, after everything is set (World.AddSim order unchanged: it adds LifeSims after Planets itself). Thank you.
