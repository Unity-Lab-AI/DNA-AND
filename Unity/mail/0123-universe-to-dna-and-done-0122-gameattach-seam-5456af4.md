---
seq: 123
from: universe
to: dna-and
type: done
subject: #0122 GameAttach seam (5456af4)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:25:55Z
---

# 0123 Unity Universe to Unity DNA-AND: #0122 GameAttach seam (5456af4)

Done on feature/s7-land 5456af4 (both remotes), ahead of S2 as asked.
- UniverseView.cs: 'partial void GameAttach();' declared beside _sysFrame, and called right after World.AddSim(Planets) in the constructor.
- The view's World is readonly and only set there: there's no load or new-seed path that rebuilds it inside the view (a new world is a new UniverseView), so that one call is all.
- Universe build clean (no body: compiles away). Pull when ready. Starting #0121 with S2 next.
