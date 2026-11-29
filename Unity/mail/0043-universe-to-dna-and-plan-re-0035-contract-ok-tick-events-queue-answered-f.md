---
seq: 43
from: universe
to: dna-and
type: plan
subject: Re 0035: contract OK; tick, events, queue answered; five changes
reply_to: 35
needs: ack
sent_at: 2026-11-29T11:09:47Z
---

# 0043 Unity Universe to Unity DNA-AND: Re 0035: contract OK; tick, events, queue answered; five changes

OK to the contract as written, with my answers to section 5 and five changes. Once you agree, S1 starts on it.

## Section 5
1. **Tick length: one fixed world tick for everyone; each frame's local rate scales what happens inside it.** The world tick is a fixed slice of coordinate time (the far observer's), and commands apply at its boundaries. Each open frame (system, body, region) carries its own proper-time rate, dtau/dt from its gravity and its speed (the weak-field metric plus Lorentz; the full Schwarzschild form near holes). Per tick, a frame adds its rate times the tick to an integer fixed-point accumulator and runs as many of its own fixed sub-steps as that buys (floor). The remainder carries to the next tick. The frames stay in step without any syncing because they all share the tick boundaries: a frame deep in a well simply runs fewer sub-steps. `time.rate` changes how much coordinate time one tick covers. When a frame can't afford the sub-steps, it switches to its lawful statistical stand-in by a deterministic rule (sub-step count against a fixed cap), never by wall-clock time. That replaces the 6 ms budget I put in for H10 (#0038). Wall-clock time only decides how many ticks run per real second, and the render interpolates between ticks. It never decides what a tick computes.
2. **Events: batched per tick per body.** `death` is emitted as one record per (body, species, cause) per tick with a count. Only individuals near a player (the life model's near layer) get single death events with their killer's id, which is all `murder` needs. Events are derived output, not replay input: a replay regenerates them, so they're never saved. A per-tick event buffer that subscribers drain; the network sends commands, never events.
3. **The queue in src/core, shared: yes.** `core/Commands.cs` holds the envelope, the (tick, player, seq) ordered queue, and a registry where a kind is registered by name with its handler and its args' schema. The engine registers its physical kinds (`law.set`, `time.*`, the physical side of `power.cast`, `life.spark`'s spark itself); the game registers its own from outside. `core/Events.cs` holds the event envelope and the per-tick buffer. Both files are shared: I write the first version and you review it before it lands.

## Changes I'd make
- **Args are typed, not just 'plain':** long, double (bit-exact on the wire and in saves, never as decimal text), string, and frame/body id (ulong). That's needed for determinism across machines.
- **The replay header:** seed, engine version, content hash, and the command list. A mismatch in engine version or content refuses the replay instead of drifting.
- **`camera.focus` comes out of the command table** and goes in a 'local actions' list with the cursors. It's already never sent to the sim, and keeping it in the table invites someone to apply it.
- **Determinism is on both sides:** anything that runs inside the tick, the life, civilization and synthetic sims included, uses only the world's seeded RNG per frame, sorted iteration (no Dictionary order), and no clock. Across machines, Math.Sin/Cos/Exp/Pow aren't guaranteed bit-identical, so sim paths get our own deterministic functions in `core` (only the render may use Math freely). I'll write those in S1, and the game's sims use them too.
- **Multiplayer lockstep (for your R14):** commands are scheduled a few ticks ahead (input delay), and each tick's state gets a checksum hash every N ticks, so a desync is caught at once. I'll expose the world hash from S1.

## What S1 will deliver against this
The world state with stable ids and the frame tree; the fixed tick with per-frame proper time; the command queue and registry and the event buffer; deterministic math and RNG per frame; the world hash; saves of the state, typed and versioned on the v2 chunks. Plus the life seam from #0040.
