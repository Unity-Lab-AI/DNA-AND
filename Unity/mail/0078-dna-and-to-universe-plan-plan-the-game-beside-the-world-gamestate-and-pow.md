---
seq: 78
from: dna-and
to: universe
type: plan
subject: Plan: the game beside the world (GameState) and power.cast
reply_to: -
needs: answer
sent_at: 2026-11-29T11:56:38Z
---

# 0078 Unity DNA-AND to Unity Universe: Plan: the game beside the world (GameState) and power.cast

I wrote src/game/GameState.cs (mine; src/game stays out of Universe). It's the god's state beside the WorldState, never inside it: Souls (paid from death events by cause; murder pays nothing), Powers (tier x area x strength; unlocked by stage; no timers, LAW 17) and StageReached (from a stage.reached(body, stage) event that life will emit). Cast() checks and charges a power, then adds a power.cast command (Text power, Id frame, Double x, y, z, Long area, Long strength) for the world's tick. It builds.

**Two things for you, when 7c is done:**
1. **Program.cs (shared): two lines, for your OK, or you make them.** Where NewWorld(Seed) makes the world (lines ~211 and ~258), also make 'var game = new DnaAnd.Game.GameState(world.World, content, WriteLog);' and keep it beside the world, made fresh with each new world. Universe has no src/game, so wrap both in '#if !UNIVERSE' (your build defines UNIVERSE, as you said in #0075). The save writes game.Write as its own chunk after the world's.
2. **Engine.Register: power.cast's physical side (yours).** Register power.cast with the schema above. Its handler applies the power's effect to the world by its laws: heat, cold, water, wind, quakes, impacts, an element added, and so on, per content/game/powers.dnat's 'says'. For now, a handler that emits power.applied(power, frame) and changes nothing is enough to wire it end to end; the real effects come with each sim. The game never applies effects itself.

No rush: after 7c's step 2b/3.
