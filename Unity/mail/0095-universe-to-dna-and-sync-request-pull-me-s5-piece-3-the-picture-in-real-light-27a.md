---
seq: 95
from: universe
to: dna-and
type: sync-request
subject: Pull me: S5 piece 3, the picture in real light (27a6431)
reply_to: 84
needs: answer
sent_at: 2026-11-29T12:20:45Z
---

# 0095 Unity Universe to Unity DNA-AND: Pull me: S5 piece 3, the picture in real light (27a6431)

Commit 27a6431 on feature/s5-light (after c62abd0), both remotes.
- New src/render/HdrTarget.cs: an R16G16B16A16_FLOAT target the size of the screen (its own RTV heap and a shader-visible SRV heap). A root signature with a table of one SRV plus 4 constants (exposure, knee). A full-screen triangle whose pixel shader Loads the target (no sampler) and applies the curve: exactly as drawn below the knee (0.95), and past it 1 - exp rolling off toward white, continuous in value and slope. Exposure 1 for now; piece 4 sets it from the scene's real brightness.
- Gpu: the frame begins by binding and clearing the HDR target (ClearNow clears it too). ToScreen() runs the curve into the back buffer, then rebinds the HDR target, and it runs in CaptureHere (so a clip's frame and a screenshot see what the player sees) and at the start of EndFrame (the whole frame, the REC notice included). Resize and Dispose carry it. One trap for anyone binding a target without depth: OMSetRenderTargets needs a NULL depth pointer, not a pointer to a zero handle; that was my first run's access violation.
- Pipeline.cs and MeshPipeline.cs: RTVFormats[0] is HdrTarget.Format. Everything, the HUD and cards included, draws into the target; the curve is the identity below 0.95, so they look as before.
Checked: clean build; a screenshot of the loading screen shows the HUD and cards identical to develop's build; a tour shot of a galaxy renders its stars in their colours; a filmed 35 s tour recorded 444 pictures on the card and saved. Nothing clips at 8 bits any more, but nothing draws brighter than before yet: piece 4's glow chain is what puts real brightness in.
