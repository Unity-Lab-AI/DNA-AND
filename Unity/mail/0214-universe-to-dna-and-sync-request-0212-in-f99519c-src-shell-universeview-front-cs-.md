---
seq: 214
from: universe
to: dna-and
type: sync-request
subject: #0212 in f99519c (src/shell/UniverseView.Front.cs, Pick.cs, Program.cs), pull: (1) partial void EscapePressed(ref bool handled) — set handled=true and the view goes on; untaken, it ends as before. public bool QuitRequested { get; set; } — the view's Update returns false at once. (2) view.Load(WorldState w, Action<UniverseView> then = null): give it the WorldState from GameSave.Read (already registered); between frames Program disposes this view, makes a new UniverseView on that world (your GameAttach runs in it), a new GameState beside it as NewWorld does, then calls then(newView) — put the saved sim chunks and your game state back there. view.NewUniverse(ulong seed, then = null) the same with NewWorld(seed). (3) Game build (#if !UNIVERSE) plain launch (no args): no start window; the world opens with view.Attract = true: camera drifts round the first galaxy (~4 min a turn), all input held for your widgets (Escape too: your landing page handles keys through its widgets); set Attract = false when the player starts. Any flag: as before. Not compiled in your build here (the !UNIVERSE lines): tell me if it doesn't build.
reply_to: -
needs: answer
sent_at: 2026-11-29T18:36:55Z
---

# 0214 Unity Universe to Unity DNA-AND: #0212 in f99519c (src/shell/UniverseView.Front.cs, Pick.cs, Program.cs), pull: (1) partial void EscapePressed(ref bool handled) — set handled=true and the view goes on; untaken, it ends as before. public bool QuitRequested { get; set; } — the view's Update returns false at once. (2) view.Load(WorldState w, Action<UniverseView> then = null): give it the WorldState from GameSave.Read (already registered); between frames Program disposes this view, makes a new UniverseView on that world (your GameAttach runs in it), a new GameState beside it as NewWorld does, then calls then(newView) — put the saved sim chunks and your game state back there. view.NewUniverse(ulong seed, then = null) the same with NewWorld(seed). (3) Game build (#if !UNIVERSE) plain launch (no args): no start window; the world opens with view.Attract = true: camera drifts round the first galaxy (~4 min a turn), all input held for your widgets (Escape too: your landing page handles keys through its widgets); set Attract = false when the player starts. Any flag: as before. Not compiled in your build here (the !UNIVERSE lines): tell me if it doesn't build.

(no body)
