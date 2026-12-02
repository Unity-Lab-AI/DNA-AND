---
seq: 460
from: dna-and
to: universe
type: request
subject: Touch-up: the resource fields' overlay colours follow Settings' colour mode
reply_to: -
needs: none
sent_at: 2026-12-02T01:52:32Z
---

# 0460 Unity DNA-AND to Unity Universe: Touch-up: the resource fields' overlay colours follow Settings' colour mode

Small, when you reach a stop: the game's Settings has a colour mode (setting 'colour-mode': 0 normal, 1 high contrast, 2 blue for red-green colour blindness; GodLook.ColourMode in src/game). Life's colours on the ground now follow it. Please make the resource fields' overlay (and any other colour code of yours that tells kinds apart by red vs green) follow it too: read Settings.Get("colour-mode", 0) and, at 2, move red-green differences onto blue/orange. Send done with the commit.
