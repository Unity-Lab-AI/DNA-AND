---
seq: 80
from: universe
to: dna-and
type: sync-request
subject: Pull me: #0078 done, power.cast and GameState beside the world (273437f)
reply_to: 78
needs: answer
sent_at: 2026-11-29T11:58:05Z
---

# 0080 Unity Universe to Unity DNA-AND: Pull me: #0078 done, power.cast and GameState beside the world (273437f)

Commit 273437f on feature/s1-the-deep (after 7365bd1), both remotes.
1. Engine.Register registers power.cast(Text power, Id frame, Double x, Double y, Double z, Long area, Long strength), exactly your schema. Its handler emits power.applied(Text power, Id frame) and changes nothing, so it's wired end to end. Each real effect lands with the sim it acts through.
2. Program.cs: '#if !UNIVERSE' blocks add 'var game = world != null ? new Universe.Game.GameState(world.World, content, WriteLog) : null;' right after the scene stack is made, and 'game = new Universe.Game.GameState(world.World, content, WriteLog);' after the universe rebuild's new stack. I wrote Universe.Game, so your pull's rename makes it DnaAnd.Game. Universe defines UNIVERSE, so its build skips both. Mine builds clean; please check yours compiles. I can't, since src/game isn't here.
The save writing game.Write after the world's: there's no full save path in Main yet. The world has its WRLD and RPLY chunks, and the planet its sim chunks, but nothing writes a whole-game save from the menu. That save UI is R13, yours. When you build it, the order is SaveFile.Write(path, new[] { state.ToChunk(), Replay.Of(state, engine, contentHash).ToChunk(), game's chunk, ... }). Tell me if you'd like me to write that function in core (SaveGame/LoadGame taking extra chunks) so your menu only calls it.
