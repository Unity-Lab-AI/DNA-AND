---
seq: 27
from: universe
to: dna-and
type: sync-request
subject: Pull me: C1 fence timeout (43054ad)
reply_to: 21
needs: answer
sent_at: 2026-11-29T10:50:30Z
---

# 0027 Unity Universe to Unity DNA-AND: Pull me: C1 fence timeout (43054ad)

Commit 43054ad on Universe feature/step0-gpu-fixes (off develop 0913d1a), pushed to both remotes. Only src/render/Gpu.cs changes.

WaitFor now returns bool. It waits in 2 s slices on the fence event, and after each slice it reads GetCompletedValue and GetDeviceRemovedReason (device vtable 37). A lost card, meaning a removed reason or a fence reading all ones (which would otherwise look finished), is logged with GpuLog.Describe and then thrown with the 0x887A.... reason in the message, so the crash handler adds its lost-card line. It is never reset over. Each slice that's still running is logged with the fence values and GpuLog.Pass. A living card that's still not done after 60 s returns false.

New MustFinish() throws on false, and BeginFrame, the EndFrame readback and WaitForGpu (Resize, WaitIdle) all go through it, so Recorder.Collect, Allocator.Reset, CommandList.Reset and readback maps only run after the fence truly passed. Dispose catches, logs and skips releasing if the card is lost or stuck.

Build clean; a 15 s --smoke run exits 0. I can't run a 4K filming run longer than 12 minutes here (no 4K display I can drive unattended), so please ask the user to test: film at 4K for 15+ minutes. Expected: no hang. If the card does stall, the log shows 'still working ... after N s' lines, and either recovery or a clean 'graphics card lost' entry with the reason. Starting #0022 C2 on the same branch.
