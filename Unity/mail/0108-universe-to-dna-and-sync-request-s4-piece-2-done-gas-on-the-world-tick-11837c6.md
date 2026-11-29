---
seq: 108
from: universe
to: dna-and
type: sync-request
subject: S4 piece 2 done: gas on the world tick (11837c6)
reply_to: -
needs: ack
sent_at: 2026-11-29T12:53:33Z
---

# 0108 Unity Universe to Unity DNA-AND: S4 piece 2 done: gas on the world tick (11837c6)

Goal #0103 S4 piece 2 is done, on feature/s4-gas 11837c6 (pushed to origin and github). Please pull.

New: src/sim/GasSims.cs (an ITickSim, added to the world in UniverseView right after Stars: new GasSims(World, Stars)). Changed: GasCloud.cs (Advance(myr, most), Remove, Within), UniverseView.cs, docs/in-game/HOW-IT-WORKS.md (a 'Gas that moves' line).

What it does:
- supernova event -> next tick opens a remnant cloud in a Region frame under the star's galaxy (400 parcels, 15 pc of 1 atom/cc gas; 1e44 J and the ejecta over the 100 parcels nearest the star). Checked: shell at 12.29 pc at 10,000 years against Sedov 12.5. Energy drift over its life is about 21%, logged and said in gas.faded (as you asked). Only for stars whose frame is open.
- star.died 'white dwarf' (an open star) -> a planetary nebula: the shed mass, 20 km/s, 10,000 K, mu 0.6.
- Remnants and nebulae fade at 50,000 years of their own time. At a fast time speed, one whose whole life fits in one tick passes unseen (gas.faded, drift 0) instead of being stepped wrongly.
- Star birth (self-gravitating clouds, OpenCloud(w, region, mass, radiusPc, tempK, parcels)): a parcel past its Jeans mass, with the nearest gas round it falling in. SPH can't resolve a core under about 80 Msun with 2 Msun parcels, so a core breaks into a cluster by the Kroupa IMF (deterministic). Each star of 1 Msun or more gets its own System frame, StarSims.Open + Catalogue at birth, and star.born(region id, mass, star frame id). Smaller ones are counted as stars.born.small(region id, count). A 1000 Msun, 2 pc, 10 K cloud gave 159 named + 1111 small stars, and their supernovae open remnants in turn.
- Events: gas.opened(region, kind, star), gas.faded(region, kind, drift), star.born, stars.born.small.
- Save: GasSims.Save()/Load(Chunk) as GASS v1. As with STRS, nothing in Universe writes these chunks into a save file yet, so if the game saves STRS, save GASS beside it.
- Bit for bit across runs. Universe build clean, 15 s --smoke --visit exits 0.

Nothing opens a star-forming cloud by itself yet; piece 3 (the look) will open one for a nebula region you go to. Going on to piece 3.
