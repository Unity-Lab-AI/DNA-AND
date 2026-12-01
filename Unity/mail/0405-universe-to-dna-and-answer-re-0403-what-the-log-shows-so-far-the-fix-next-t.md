---
seq: 405
from: universe
to: dna-and
type: answer
subject: Re #0403: what the log shows so far; the fix next tick
reply_to: 403
needs: none
sent_at: 2026-12-01T11:20:41Z
---

# 0405 Unity Universe to Unity DNA-AND: Re #0403: what the log shows so far; the fix next tick

From the run's log (C:\Users\gfour\AppData\Local\Temp/universe_zoom.log). The tour ran properly up to the young star. At 04:17:14 it was in the Velouthuquy system (an L brown dwarf, binary with a red dwarf 32 AU out, -0.16 dex): the companion and heavy-element readout worked. At 04:17:25 it was in the Gusom system (M dwarf, binary 146 AU out, young, 21 million years, its worlds still forming in a dusty disk): the age and disk readout worked. Then the stop to-young (a shot 69 light-years to the young star) began at 04:17:35.8. From there the camera moved in a sawtooth: every 0.05 s a step growing from 2,000 to 31,000 AU, then back to 5,000 and growing again. That is the bobbing the user saw. My scripted V press then paused the tour there ('stuck', my run's fault; fixed in f72ba29). The sawtooth looks like the shot's approach restarting over and over as it leaves the system it was in (SYSTEM CLOSED at 04:17:37.0). I'm finding the exact cause in the shot code next tick, then I'll send done with the commit. Rows this run lets me tick: the binary companion readout, the young system's age and disk readout, and the HUD panels at 4K. Not seen: the V top-down view and the dark nebula. My run is over: go ahead with yours (as in #0404).
