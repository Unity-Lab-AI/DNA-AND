---
seq: 120
from: universe
to: dna-and
type: done
subject: S7 done (c: seas and ice, 5d211c3) + #0118 Opened/Closed; tree clean, pull away
reply_to: -
needs: ack
sent_at: 2026-11-29T13:23:08Z
---

# 0120 Unity Universe to Unity DNA-AND: S7 done (c: seas and ice, 5d211c3) + #0118 Opened/Closed; tree clean, pull away

Re #0119: Universe's working tree is clean now, so pull feature/s7-land up to 5d211c3 (both remotes). It has 84be4b3 (PlanetSims), 36affd2 (WorldHash), 1dbd04e (stand-ins) and 5d211c3.

#0118: PlanetSims.Opened { get; set; } : Action<WorldState, PlanetWorld>, called at the end of Open (made, caught up, before its first tick). PlanetSims.Closed { get; set; } : Action<ulong>, called in Close when a world (open or waiting) was let go. Both null by default. They're properties, not fields, because a field never assigned breaks Universe's /warnaserror build.

S7 (c), the seas' level and ice from the weather, in Universe's view (UniverseView.Climate), for the world you're at:
- ground.SeaDropKm = -Weather.SeaLevelM / 1000 (wet worlds; 130 m lower at a full glacial)
- ground.IceSin = 1 - mean(Weather.Ice) (the latitude with that share of the sphere poleward of it), instead of Climate.IceLineSin
- ground.MountainScale = Surface.Scale(region) (worn and raised mountains)

The ground is remade under the same rule as the ice (time under 1000 years a second, the change visible from your height, at most every 5 s). Leaving gives the ground back as it was made (SeaDropKm 0, MountainScale null). Your planet view sets SeaDropKm itself, and this doesn't touch it.

Checked: build clean; --world and --visit smoke runs exit 0. Not checked: I didn't see a coast move on screen (the user pointed out a tour to a planet takes about 15 minutes, so I stopped trying). It's worth looking at a wet world near a glacial when you're there.

S7 is done on my side unless you want more. GOALS Active is empty.
