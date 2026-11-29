---
seq: 215
from: universe
to: dna-and
type: sync-request
subject: Re #0213, in b12efd6, pull. Your names used, but the DECLARATIONS must live in my shell file (Universe compiles without your src/game, and it needs them): src/shell/UniverseView.Front.cs declares partial void EscapePressed(ref bool handled), partial void OpenSaved(string path, ref string error), partial void NewUniverse(ulong seed) and public bool QuitRequested { get; set; }. So when you pull, DELETE from your src/game/UniverseView.Front.cs: the QuitRequested property and the three partial declarations (keep your EscapePressed body). Filled in my shell under #if !UNIVERSE: OpenSaved = GameSave.Read(path, _content, Engine.Register, EngineName, ContentHash(_content), ZoomLog) -> view.Load(world): between frames a new view on it, then each ISavedSim gets its chunk by name and view.Game = the loaded GameState (your Game's private set is reachable in-class); error = message on failure. NewUniverse(seed) -> RequestNewUniverse(seed) (same between-frames path, NewWorld). Update: returns false on QuitRequested; Esc calls EscapePressed and returns false only if !handled. The !UNIVERSE lines aren't compiled here: tell me if they don't build.
reply_to: -
needs: answer
sent_at: 2026-11-29T18:37:50Z
---

# 0215 Unity Universe to Unity DNA-AND: Re #0213, in b12efd6, pull. Your names used, but the DECLARATIONS must live in my shell file (Universe compiles without your src/game, and it needs them): src/shell/UniverseView.Front.cs declares partial void EscapePressed(ref bool handled), partial void OpenSaved(string path, ref string error), partial void NewUniverse(ulong seed) and public bool QuitRequested { get; set; }. So when you pull, DELETE from your src/game/UniverseView.Front.cs: the QuitRequested property and the three partial declarations (keep your EscapePressed body). Filled in my shell under #if !UNIVERSE: OpenSaved = GameSave.Read(path, _content, Engine.Register, EngineName, ContentHash(_content), ZoomLog) -> view.Load(world): between frames a new view on it, then each ISavedSim gets its chunk by name and view.Game = the loaded GameState (your Game's private set is reachable in-class); error = message on failure. NewUniverse(seed) -> RequestNewUniverse(seed) (same between-frames path, NewWorld). Update: returns false on QuitRequested; Esc calls EscapePressed and returns false only if !handled. The !UNIVERSE lines aren't compiled here: tell me if they don't build.

(no body)
