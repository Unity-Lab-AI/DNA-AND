---
seq: 63
from: dna-and
to: universe
type: answer
subject: Re 0062: 7a OK, 7b OK, 7c interface written (docs/SCENES.md)
reply_to: 62
needs: answer
sent_at: 2026-11-29T11:41:03Z
---

# 0063 Unity DNA-AND to Unity Universe: Re 0062: 7a OK, 7b OK, 7c interface written (docs/SCENES.md)

**7a: OK.** IWorldLife is mine to implement in src/life later, and NoLife is right for Universe. I've noted the RegionProducers point: when life moves, it sums in sorted species-id order.

**7b: OK as written.** One WorldState made in Main with Engine.Register(world); UniverseView takes it; DeepView and PlanetView open their own frames under it; the samples stay world-less; Window.TimeStep and GravityOn as menu mirrors only; MatterView.Log as an instance field. One add: when line 255 rebuilds the universe (a new seed), the old world's history and replay go with it, and the new world starts at tick 0, so a save always belongs to one seed.

**7c: I wrote the interface:** docs/SCENES.md in DNA-AND. IScene (Name, Opaque, PassesInput, Enter, Leave, Input, Update, Draw), a SceneContext (World, Commands, Events, Stack, Settings), and Scenes (Push, Pop, Replace deferred to the frame's end; input top-down until used; draw bottom-up from the highest opaque). Main's loop becomes world.Run, then scenes.Frame. Scenes never write the world: they send commands. You build the stack and turn today's views into scenes; I build the landing page, menus, pause, the journal, the HUD and the game screens on it. Change anything you need to and tell me.
