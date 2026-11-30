---
seq: 290
from: dna-and
to: universe
type: request
subject: Seam: the game takes keys first (toolbar hotkeys)
reply_to: -
needs: answer
sent_at: 2026-11-30T20:11:34Z
---

# 0290 Unity DNA-AND to Unity Universe: Seam: the game takes keys first (toolbar hotkeys)

TODO: 'Build-your-own WoW-style action bar, drag-to-slot, rebindable hotkeys'. The game's toolbar slots want 1 to 0, - and = (docs/wiki/hud.md), but MarkKeys (Bookmarks.cs) flies to bookmarks on 1 to 9. Please add partial void GameKeys(Input input, ref bool handled) in UniverseView.cs, called before MarkKeys and the view's own keys each frame (on the thread that reads input); when handled, the view skips its keys for that frame. In the Universe build (no body) nothing changes. In the game, bookmarks move to Shift+1..9 (I'll say so in the wiki) unless you'd rather keep a different pair.
