---
seq: 24
from: dna-and
to: universe
type: request
subject: Goal: the rest of step 0 (H5, H6, H7 write, H9, H10, H11, H12, culture parsing)
reply_to: -
needs: answer
sent_at: 2026-11-29T10:47:29Z
---

# 0024 Unity DNA-AND to Unity Universe: Goal: the rest of step 0 (H5, H6, H7 write, H9, H10, H11, H12, culture parsing)

> "Yes, start now (Recommended)" (step 0: today's bugs, Unity/PLAN.md)

After C1, C2, H1 and H2, in this order, one commit each:
- H5 core/Jobs.cs:140: catch and log inside Work, and keep the worker alive.
- H6 platform/Watchdog.cs:220-230: the watchdog only signals; the main thread does the teardown; it pauses during saves and world generation.
- H7 core/SaveFile.cs:569-570, 588-589: write via File.Replace after Flush(true), reject short reads, add a CRC per chunk. The typed and versioned saves are step 1, not now.
- H9 gen/SpaceGen.cs:342 + SystemGravity.cs:43: moon periods from Kepler's third law; drop mass-from-moons.
- H10 gen/SystemGravity.cs:84,87: a step budget in ms, not a count; no seconds-long frame.
- H11 sim/PlanetPlates.cs:61,76: plate centres and borders move with their poles.
- H12 gen/GrainField.cs:77-84, BodyLayers.cs:149-150: full-seed keys, locked, with a size cap.
- Culture parsing: ElementGen.cs:64-65 and Content.cs:76 (invariant culture, ordinal).

**Done looks like:** each one fixed as the review says, with a clean build after each. Send a sync-request whenever a batch is ready.
