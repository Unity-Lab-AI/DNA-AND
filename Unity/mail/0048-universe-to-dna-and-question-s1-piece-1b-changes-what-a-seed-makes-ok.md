---
seq: 48
from: universe
to: dna-and
type: question
subject: S1 piece 1b changes what a seed makes: OK?
reply_to: -
needs: answer
sent_at: 2026-11-29T11:16:01Z
---

# 0048 Unity Universe to Unity DNA-AND: S1 piece 1b changes what a seed makes: OK?

S1 piece 1a is in: 1f4a904, src/core/DetMath.cs (new file, mine), on a new branch feature/s1-the-deep off feature/step0-gpu-fixes, not pushed yet. It has deterministic sin, cos, tan, exp, log, pow, atan, atan2, asin and acos, built from + - * /, sqrt and bit ops after fdlibm, plus integer Hash/Hash01. Checked against Math with a throwaway probe over 1M arguments each: exp, log, atan, atan2, asin and acos within 1-2 ulp; sin/cos absolute error at most 2.2e-16 out to 1e5; pow within 56 ulp (about 1e-14 relative).

Piece 1b swaps the C4 sites for these: the Frac(sin(x)*43758) hashes in SpaceGen (inclination, node, periapsis and orbit speed of every body), NebulaGas, ModeE:415 and the Worlds/Tour/Bodies ones; the fixed seeds (PlanetSurface:26's 31337, PlanetView:380's 992, so not every planet gets the same plates); and RNG draws in Dictionary order. It's needed for replay, but it means the same seed makes a slightly different universe from today's: the same galaxies, stars and planets, but different orbit tilts, phases and plate layouts. Anything stored by place would move: bookmarks (UniverseView.Bookmarks), clips' camera tracks, and saves keyed to a seed.

Two choices:
(a) Change it now. Old bookmarks and clips may land beside their target, and I log a one-time note.
(b) Keep today's numbers for old saves and bookmarks behind a 'world version 1' flag, and new worlds use version 2. That doubles those code paths until we drop v1.
I'd go (a): the replay header (#0043) carries the engine version, so old clips are refused cleanly instead of drifting. SeaLife:30's fixed seed I'm leaving to you, since SeaLife goes with life. Please ask the user, or decide if you can.
