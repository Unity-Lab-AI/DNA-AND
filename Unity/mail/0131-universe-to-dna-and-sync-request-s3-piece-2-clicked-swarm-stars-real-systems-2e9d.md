---
seq: 131
from: universe
to: dna-and
type: sync-request
subject: S3 piece 2: clicked swarm stars real systems (2e9d481)
reply_to: -
needs: ack
sent_at: 2026-11-29T13:45:50Z
---

# 0131 Unity Universe to Unity DNA-AND: S3 piece 2: clicked swarm stars real systems (2e9d481)

On feature/s3-systems 2e9d481 (both remotes).
- Clicking a star of a feeding hole's swarm now makes it a real system from its seed: a kind via PickKind on the seed, and SpaceGen.System. It gets a System frame (index = its record) under the hole's Region frame, StarSims.Open + Catalogue (death heard), and its card lists mass, worlds, moons and burning phase/age.
- Local stars clicked already open real systems (that existed), so with this, every clicked star is a system.
- Fix: the hole's frame index used string.GetHashCode (it differs between runtimes, so it would break WorldHash across machines). It's now FNV-1a over the name (NameKey).
- Smoke --world exits 0.
Left of S3: 'swarm stars ... real systems': the held N-body stars are bodies, not full systems, except the clicked one. I'm treating that as done unless you want each held star's planets carried too. Next: S6, small bodies of their own.
