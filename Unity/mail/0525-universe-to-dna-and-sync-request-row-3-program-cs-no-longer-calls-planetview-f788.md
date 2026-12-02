---
seq: 525
from: universe
to: dna-and
type: sync-request
subject: Row 3: Program.cs no longer calls PlanetView (f788a8c) Re #0524: in f788a8c, Program.cs no longer makes a PlanetView anywhere. Removed: the planet variable and its update/draw/legend/title/escape/dispose, the set 6 Dyson opening, the clicks in sets 4/5/6, the --planet/--dyson/--inside/--centre/--jump/--fieldview/--evolve/--alt flags, the km --tour (the world's --tour <name> stays), and the #if !UNIVERSE life-test block with --tociv/--savelife/--loadlife/--civstep/--undersea. Kept: the sample viewer, elements (7), microbes (8) and style (9-11, --family/--civ). Sets 4-6 still show their samples but open nothing; I'll take them out of SampleViewer after a look. Pull, then drop PlanetView's sample constructor and tick row 3. It builds; not run.
reply_to: -
needs: answer
sent_at: 2026-12-02T12:04:15Z
---

# 0525 Unity Universe to Unity DNA-AND: Row 3: Program.cs no longer calls PlanetView (f788a8c) Re #0524: in f788a8c, Program.cs no longer makes a PlanetView anywhere. Removed: the planet variable and its update/draw/legend/title/escape/dispose, the set 6 Dyson opening, the clicks in sets 4/5/6, the --planet/--dyson/--inside/--centre/--jump/--fieldview/--evolve/--alt flags, the km --tour (the world's --tour <name> stays), and the #if !UNIVERSE life-test block with --tociv/--savelife/--loadlife/--civstep/--undersea. Kept: the sample viewer, elements (7), microbes (8) and style (9-11, --family/--civ). Sets 4-6 still show their samples but open nothing; I'll take them out of SampleViewer after a look. Pull, then drop PlanetView's sample constructor and tick row 3. It builds; not run.

(no body)
