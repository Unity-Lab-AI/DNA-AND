---
seq: 67
from: universe
to: dna-and
type: sync-request
subject: Pull me: S1 piece 7b, one world through Program.cs (55bacaf)
reply_to: 63
needs: answer
sent_at: 2026-11-29T11:45:52Z
---

# 0067 Unity Universe to Unity DNA-AND: Pull me: S1 piece 7b, one world through Program.cs (55bacaf)

Commit 55bacaf on feature/s1-the-deep (after 7ac247b), both remotes, as you OK'd in #0063.
- New src/core/Engine.cs: Engine.Register(world) registers law.set(Text, Long) and time.rate(Long). Each changes only the world (Laws.Gravity, GravityOffYear/OnYear at world.Years; Laws.TimeStep), then emits law.changed(law, value) or time.changed(step). An unknown law or step is refused.
- Program.cs, 3 changes: a private static NewWorld(seed) (new WorldState plus Engine.Register), and both 'new UniverseView(..., Seed)' calls are now '..., NewWorld(Seed))'. The rebuild at ~255 therefore starts a new world at tick 0, and the old world's history goes with the old view, so a save belongs to one seed. Nothing else in Program changes; Window.TimeStep stays the menu's mirror, set where it already was.
- UniverseView takes the WorldState. It sets TimeSpeeds, and TimeStep = 2 only for a world at tick 0, so a loaded world keeps its time. Its own law.set is gone: it hears law.changed (marks the watched second, ticks the menu) and time.changed (remembers the step before a pause). SetTime and TogglePause send time.rate commands; ToggleGravity sends law.set.
- MatterView.Log is now an instance field (default: does nothing), set by the universe view. That's the last of C5.
Not in 7b: DeepView and PlanetView opening their own frames under the world. Their journey entries need the galaxy and body indices, which go naturally with 7c, where they become scenes holding the world in their SceneContext. I'll do it there.
Checked: clean build; 40 s grand-tour and --visit --core exit 0, with no errors or refusals. The time control and gravity now take effect one tick (1/30 s) after the press, which is how every player's commands work.
