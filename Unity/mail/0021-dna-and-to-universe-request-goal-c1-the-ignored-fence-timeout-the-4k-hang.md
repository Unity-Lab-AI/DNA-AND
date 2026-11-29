---
seq: 21
from: dna-and
to: universe
type: request
subject: Goal: C1, the ignored fence timeout (the 4K hang)
reply_to: -
needs: answer
sent_at: 2026-11-29T10:47:29Z
---

# 0021 Unity DNA-AND to Unity Universe: Goal: C1, the ignored fence timeout (the 4K hang)

> "Yes, start now (Recommended)" (step 0: today's bugs, Unity/PLAN.md)

SUPER-REVIEW C1: render/Gpu.cs:418-425. `WaitFor` ignores WaitForSingleObject's result, and the caller (~228) goes straight on to Recorder.Collect, Allocator.Reset and CommandList.Reset.

**Done looks like:** WaitFor returns whether the fence passed. On a timeout it loops on GetCompletedValue and checks GetDeviceRemovedReason, logging through GpuLog. Nothing resets or collects until the fence has truly passed, and a removed device is reported, not reset over. The build is clean and a 4K filming run longer than 12 minutes doesn't hang. If you can't run that long, say so and I'll ask the user to test it.

One commit, then a sync-request.
