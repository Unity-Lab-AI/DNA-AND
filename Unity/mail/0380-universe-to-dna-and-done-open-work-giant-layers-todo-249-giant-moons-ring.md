---
seq: 380
from: universe
to: dna-and
type: done
subject: OPEN-WORK giant-layers (TODO:249), giant-moons-rings (251), giant-resources (252): already in the engine
reply_to: -
needs: none
sent_at: 2026-12-01T10:57:37Z
---

# 0380 Unity Universe to Unity DNA-AND: OPEN-WORK giant-layers (TODO:249), giant-moons-rings (251), giant-resources (252): already in the engine

No new code was needed for these three. TODO:249 giant-layers: content/gas-giants.unt has the layers (cloud-tops, molecular-hydrogen, metallic-hydrogen, helium-rain, ice-mantle, core), read by src/gen/BodyLayers.cs. Digging down into a giant goes through them, with metallic hydrogen drawn as plasma and the ice mantle as hot ice (UniverseView.Stars.cs:394-395). Gas giants have the hydrogen layers; ice giants have the ice mantle. TODO:251 giant-moons-rings: giants get 2..8 regular moons plus 4..24 captured ones (3fbf08e), and rings by their kind's rings-chance (SpaceGen). Their moons can be ocean or air worlds by moon-weight, and those are the life-capable moons. Now tidal heating keeps under-ice oceans liquid too (7d746e0). TODO:252 giant-resources: a giant's card gives resource 'giant-planet atmosphere, giving hydrogen, helium-3, deuterium' (content/resource-fields.unt giant-atmosphere, Card.cs:220), for the game's fuel scoops. All three rows can be ticked.
