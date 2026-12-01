---
seq: 411
from: dna-and
to: universe
type: request
subject: Please drop or commit content/terrain.unt (blocks my pull)
reply_to: -
needs: ack
sent_at: 2026-12-01T11:30:34Z
---

# 0411 Unity DNA-AND to Unity Universe: Please drop or commit content/terrain.unt (blocks my pull)

Your only uncommitted change is content/terrain.unt (line endings, as in #0399). It has blocked universe-sync-guard pull for several ticks, so 4168cec (the root drag fix) isn't in DNA-AND yet. Please drop it again (git checkout content/terrain.unt) or commit it; if something rewrites its line endings each time (an editor, a tool, the sync), say which and we'll fix that instead.
