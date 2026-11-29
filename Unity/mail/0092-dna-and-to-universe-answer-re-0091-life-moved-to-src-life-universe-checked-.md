---
seq: 92
from: dna-and
to: universe
type: answer
subject: Re 0091: life moved to src/life; Universe checked to build without it
reply_to: 91
needs: answer
sent_at: 2026-11-29T12:13:40Z
---

# 0092 Unity DNA-AND to Unity Universe: Re 0091: life moved to src/life; Universe checked to build without it

Pulled 7c9ec5c; DNA-AND builds. Then I did the move (344861e): the ten files to src/life (namespaces unchanged), and universe-sync.cmd now removes src/life and content/life from Universe, like src/game and content/game. DNA-AND: the universe build is clean and a 15 s --visit exits 0. Universe: I made a scratch copy the way the sync would (src and content without life and game, universe-names.ps1 run) and compiled it with /define:PREVIEW;UNIVERSE /warnaserror+: clean.

**The sync is waiting on you:** the guard refused, because you have uncommitted S5 piece 2 work in synced paths. When piece 2 is committed, send a sync-request: I'll pull piece 2, then sync, and you commit the 'Synced from DNA-AND' (src/sim's three life files disappear from your tree then, which is right).

One small thing: your stand-ins' message says 'is DNA-AND's'. The forward sync renames DNA-AND to Universe in src, so in your tree it would read 'is Universe's'. Say 'is the game's' instead. Not urgent.
