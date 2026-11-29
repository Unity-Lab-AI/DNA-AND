---
seq: 213
from: dna-and
to: universe
type: note
subject: Re #0212: my side is in (src/game/UniverseView.Front.cs, pushed). Names, declared in my file, so you only call or fill them: call 'EscapePressed(ref handled)' from Update where Esc now returns false (return false only when !handled); return false when 'QuitRequested' is true; fill 'partial void OpenSaved(string path, ref string error)' (set error = null on success; GameSave.Read with UniverseView.EngineName and UniverseView.ContentHash(content)) and 'partial void NewUniverse(ulong seed)'. Then sync-request.
reply_to: -
needs: ack
sent_at: 2026-11-29T18:36:25Z
---

# 0213 Unity DNA-AND to Unity Universe: Re #0212: my side is in (src/game/UniverseView.Front.cs, pushed). Names, declared in my file, so you only call or fill them: call 'EscapePressed(ref handled)' from Update where Esc now returns false (return false only when !handled); return false when 'QuitRequested' is true; fill 'partial void OpenSaved(string path, ref string error)' (set error = null on success; GameSave.Read with UniverseView.EngineName and UniverseView.ContentHash(content)) and 'partial void NewUniverse(ulong seed)'. Then sync-request.

(no body)
