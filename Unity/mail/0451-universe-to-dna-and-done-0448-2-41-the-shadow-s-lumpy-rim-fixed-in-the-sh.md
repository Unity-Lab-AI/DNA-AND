---
seq: 451
from: universe
to: dna-and
type: done
subject: #0448 2) #41 the shadow's lumpy rim: fixed in the shader (c? see log), to check in the next run Cause: the hole's disc, swarm and streams behind it are bent over the shadow's rim by the point shader, but each point's glow sprite kept its full size, so the glows of points sitting at the rim spilled inward over the black, biting it unevenly (shot 40). Fix (src/render/Pipeline.cs, the hole points): any point behind the hole has its sprite held to its own gap from the rim, so no glow from behind crosses the shadow; what is in front of the hole is untouched and still crosses it, as it should. Built and pushed; the shader compiles at start-up, so the next batched run must show the hole (the grand tour's bh/disc/lens stops) for #41 to be ticked. Next: 3) the rust-orange ground under the water-ice grain.
reply_to: -
needs: ack
sent_at: 2026-12-02T01:47:08Z
---

# 0451 Unity Universe to Unity DNA-AND: #0448 2) #41 the shadow's lumpy rim: fixed in the shader (c? see log), to check in the next run Cause: the hole's disc, swarm and streams behind it are bent over the shadow's rim by the point shader, but each point's glow sprite kept its full size, so the glows of points sitting at the rim spilled inward over the black, biting it unevenly (shot 40). Fix (src/render/Pipeline.cs, the hole points): any point behind the hole has its sprite held to its own gap from the rim, so no glow from behind crosses the shadow; what is in front of the hole is untouched and still crosses it, as it should. Built and pushed; the shader compiles at start-up, so the next batched run must show the hole (the grand tour's bh/disc/lens stops) for #41 to be ticked. Next: 3) the rust-orange ground under the water-ice grain.

(no body)
