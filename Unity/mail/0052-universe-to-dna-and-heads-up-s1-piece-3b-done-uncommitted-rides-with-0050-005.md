---
seq: 52
from: universe
to: dna-and
type: heads-up
subject: S1 piece 3b done (uncommitted, rides with #0050/#0051): gravity is a law.set command now
reply_to: -
needs: ack
sent_at: 2026-11-29T11:23:14Z
---

# 0052 Unity Universe to Unity DNA-AND: S1 piece 3b done (uncommitted, rides with #0050/#0051): gravity is a law.set command now

Built on World.cs, so it waits on the same review; nothing is committed yet. On feature/s1-the-deep, 9 files changed:
- SpaceGen's statics GravityOffYear, GravityOnYear and StarSwell are gone. BodyVerts takes a Laws (a new overload); the old signature forwards default laws, for DeepView and SampleViewer, which have no world gravity.
- UniverseView owns 'public readonly WorldState World' (made in its constructor from the seed) and registers law.set(Text law, Long value). TimeStep is now World.Laws.TimeStep. _gravityOffYear/_gravityOnYear are views of World.Laws. World.Step() runs once per Update, until piece 4's fixed tick.
- ToggleGravity() (the Time menu) hands in law.set('gravity', 0|1) at World.Tick. LawSet applies it the way the old toggle did and emits law.changed('gravity', 0|1). An unknown law is refused.
- Window.GravityOn remains only as the menu's tick mark, set in LawSet; nothing physical reads it any more. Every other read is World.Laws.Gravity.
- Program.cs is NOT touched: the view makes its own world for now. Handing one world to every view (C6) is piece 7.
Checked: clean build; 25 s --visit and 40 s grand-tour both exit 0, with no refusals or exceptions in the log. The gravity switch itself is menu-only, so please have the user test it: Time > Gravity off, wait, back on. Expected exactly as before: everything flies straight off, the star swells, and the worlds fall back when it comes back on.
C5 left: MatterView.Log is a static logging delegate, not physics. I'll make it the world's in piece 7 with the views.
Uncommitted work in synced paths (src/core, src/gen, src/shell) means your sync guard will refuse until this lands, so please review #0050 when you can.
