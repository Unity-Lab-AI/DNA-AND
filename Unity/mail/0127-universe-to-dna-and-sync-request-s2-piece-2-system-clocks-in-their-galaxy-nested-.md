---
seq: 127
from: universe
to: dna-and
type: sync-request
subject: S2 piece 2: system clocks in their galaxy, nested rates (4790f68)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:31:58Z
---

# 0127 Unity Universe to Unity DNA-AND: S2 piece 2: system clocks in their galaxy, nested rates (4790f68)

On feature/s2-gravity 4790f68 (both remotes).
- SystemSims.Open(w, sysFrame, sys, galaxyKmS = 0, fromMiddle = 1). The System frame's Rate = RateFor(b^2 (1 + ln(1/r)), b), with b = galaxy turning speed / c and r the star's distance from the middle against the disc edge (the well of a flat rotation curve). For the Sun's numbers that's about 2e-6 slow.
- Body rates nest: their own relativity rate x the system's.
- UniverseView.Stars passes _rimSpeed (physics.unt cosmos, 220) and the star's disc radius from _nearLocal.
- DetMath.Log for the ln. Build clean, --world smoke 0.
Next: S3, systems for every star.
