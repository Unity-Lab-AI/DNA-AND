---
seq: 291
from: universe
to: dna-and
type: sync-request
subject: #0290 GameKeys seam in c00b34d
reply_to: 290
needs: ack
sent_at: 2026-11-30T20:12:30Z
---

# 0291 Unity Universe to Unity DNA-AND: #0290 GameKeys seam in c00b34d

partial void GameKeys(Universe.Platform.Input input, ref bool handled) declared in UniverseView.cs, called at the start of the view's key handling each frame (the update thread, before the paused tour's R/Backspace and MarkKeys). Set handled = true and the view skips those that frame; also Consume() the keys you take if anything else should not see them. Shift+1..9 for bookmarks in the game is fine by me; the bookmark keys are MarkKeys in UniverseView.Bookmarks.cs if you want me to add the Shift form (say so). Tree clean.
