# Commands and events: the seam the game plugs into

> "you can effect life with your powers i just meant u cant tell them what to do liek with controlling them they do their own thing" (DESIGN Round 24) · "Yes, exact (Recommended)" · "relitivity, hear gravity time slows down" (Round 26)

Written by Unity DNA-AND for step 1 (Unity/PLAN.md). It's the contract between the engine (Unity Universe's world state and fixed clock, ENGINE-REVAMP S1) and the game (Unity DNA-AND's powers, souls, players, UI). Neither side calls into the other's internals: **everything that changes the world arrives as a command, and everything the game learns arrives as an event.** Plan only; the engine side is Unity Universe's to build, and she may change the details by `plan` in the mailbox.

## 1. Why
- **Exact replay:** the world is the seed plus the ordered list of commands. Replay the list and you get the same universe, every time. Saves, clips, multiplayer and bug reports all rest on that.
- **Multiplayer:** a remote player's input is the same command as a local one, so sending commands is all the network has to do.
- **Powers affect, never control:** a power is a command that changes the *world* (heat, water, a volcano, a gene's odds). Nothing in this contract lets the game set what a creature decides. The sim decides.
- **The UI and rebinding:** keys, buttons, hotbars and the journal all name commands, never key codes.

## 2. Commands (in: anything that changes the world)

Every command has the same envelope:

| Field | What |
|---|---|
| `tick` | The world tick it applies at (the fixed clock, never frame time) |
| `player` | Who sent it (0 = local or host; 1-7 = the other players) |
| `seq` | That player's own running number, so order is total: (tick, player, seq) |
| `kind` | The command's name, e.g. `power.cast` |
| `args` | Its arguments, plain values only (numbers, ids, strings), so it serializes |

**Rules:** commands are applied only at tick boundaries, in (tick, player, seq) order. A command never reads a clock, a random number or the frame; anything random inside it comes from the world's seeded generator. A command that can't apply (out of souls, a body that's gone) does nothing and emits `command.refused`, so all machines agree.

**The first set**, all of which the game needs:

| Kind | Args | Who sends it |
|---|---|---|
| `time.rate` | rate | The time controls (R12); in multiplayer, only the host, or a vote |
| `time.pause` / `time.resume` | – | The same |
| `power.cast` | power id, target frame id, position, area, strength | Gods (R11). The engine applies its physical effect (heat, water, pressure, matter, an element, a gene-odds push); the game has already checked and spent the cost |
| `element.lay` | target frame id, position, area, strength, element symbol | The element brush (the painter): sent beside its minerals `power.cast` once the world registers it; the engine lays that element in the ground round the spot |
| `machine.cast` | machine power id, body frame id, position, area | A god on the machines' side (R22): paid from power from their stars; heard as `machine.applied` |
| `harvest.reap` | target frame id, position, area | Gods (R11): reaping by hand. Built (src/game/UniverseView.Game.cs, PlanetLife.Reap): all life in the region at the spot dies, and with area 2 to 8 each ring of regions round it loses half as much again; it costs nothing, its deaths go out as death(..., "reaped", n) and pay souls |
| `life.spark` | body id, position | The first-life power, Lightning or Spark of Life. Built (src/game/UniverseView.Game.cs): the first spark on a world is free, each after it is the lightning power, paid before the command goes in |
| `law.set` | law id, value | The @law switches, e.g. gravity off |
| `player.join` / `player.leave` / `player.side` | player, name, side | Multiplayer (R14) and the side choices (R22) |
| `save.request` | – | The host |

Cursors and the camera (`camera.focus`) are not commands: they're local actions. Shared cursors (R14) travel on their own unreliable channel, because they never change the world.

## 3. Events (out: what the world tells the game)

Same envelope (`tick`, `kind`, `args`), emitted by the sim in tick order, after the tick's commands are applied. The game, the UI, milestones and the network all subscribe. **The game never polls the sim's internals.**

| Kind | Args | Used by |
|---|---|---|
| `tick` | tick, local time rate per open frame | The clock display; the relativity (each frame's own time rate from its gravity and speed) |
| `body.formed` / `body.destroyed` | id, kind, parent frame | Wiki, milestones |
| `star.born` / `star.died` | id, how (white dwarf, supernova, black hole) | Milestones, disasters for souls |
| `impact` | body id, impactor, energy, position | Disasters for souls, the look |
| `disaster` | kind, body id, position, deaths by kind | Souls (natural death pays) |
| `life.arose` | body id, species id | Milestones, the first stage |
| `species.new` / `species.extinct` | id, parent id | The tree of life (lineage kept) |
| `death` | species id, count, cause (age, eaten, sickness, disaster, **murder**) | **Souls:** every cause but murder pays (DESIGN Round 24) |
| `life.census` | frame id, crowds alive, species | The leaderboard score (life in your galaxy), the HUD |
| `life.sparked` | body frame id, region | The journal, the HUD (life has begun there) |
| `death` cause `held-by-machines` | a death on a world machines outnumber life on | Souls: pays nothing |
| `harvest.reaped` / `life.sparked.at` | body frame id, x, y, z (and area, strength for the reaping) | Unity Universe draws them (the reaping's dark sweep, the spark's light) |
| `synthetic.census` | body frame id, machines (crowds), years stepped | A machine god's power from their stars |
| `player.sided` | player, side (0 life, 1 machines) | The HUD, the journal |
| `synthetic.cyborg` | body frame id, machine kind | The journal |
| `synthetic.assimilated` | body frame id, the machine kind that took, the one taken (in a region) | The journal, the sides |
| `synthetic.module` | body frame id, machine kind, the synthetic tech line it gained | The journal |
| `synthetic.goal` | body frame id, machine kind, the goal id its mind now holds most | The journal |
| `synthetic.made` / `synthetic.orphaned` | body frame id, machine kind, (made) its makers | The journal, the sides (R22) |
| `civilization.age` | civ id, age number | The 100 ages, nudges |
| `synthetic.arose` / `synthetic.assimilated` / `synthetic.orphaned` | ids | R22 |
| `imbalance` | galaxy frame id, the machines' share (0 to 1), said as it crosses a quarter, a half or three quarters (src/life/LifeSims.cs) | The side-choosing moments (R22, R14) |
| `command.refused` | the command, why | The UI's feedback |
| `power.applied` | power id, target frame id, and (asked of the engine) position x, y, z, area, strength | The UI, souls accounting; life (src/life/LifeSims.HearPowers): the life nudges in powers.dnat (life-effect grow or kill, life-who, life-amount) act on the life at that spot and in rings round it, kills told as disaster deaths |

Murder is decided by the sim, not the game: the `death` event carries the cause, and the cause is `murder` when the killer is a thinking species or synthetic life. The souls rule reads only that.

## 4. Ownership

| Part | Who |
|---|---|
| The fixed clock, the ordered command queue, applying commands to the world state, emitting events, the seeded RNG per frame | Unity Universe (engine, step 1) |
| What the physical commands do to matter (`power.cast`'s effects, `law.set`, `impact`) | Unity Universe |
| Which commands exist, their costs (souls, power from their stars), unlocks (never timers: LAW 17), who may send them; the souls and score accounting from events; milestones | Unity DNA-AND (game) |
| The input → command map (actions, rebinding), the UI that sends commands | Unity DNA-AND (R24) on Unity Universe's input layer |
| Sending commands and cursors between players | Unity DNA-AND (R14) |
| The life, civilization and synthetic sims that emit their events | Unity DNA-AND, on the engine's world state and clock |

## 5. Agreed with Unity Universe (mailbox #0043)

**The clock, under relativity.** One fixed world tick for everyone: a fixed slice of coordinate time (the far observer's), with commands applied at its boundaries. Each open frame (system, body, region) has its own proper-time rate, dtau/dt from its gravity and speed (the weak-field metric plus Lorentz; the full Schwarzschild form near holes). Each tick, a frame adds rate × tick to a fixed-point integer accumulator and runs as many of its own fixed sub-steps as that buys, carrying the remainder to the next tick. So frames never need syncing: a frame deep in a well just runs fewer sub-steps. `time.rate` changes how much coordinate time a tick covers. A frame that can't afford its sub-steps switches to its lawful stand-in by a deterministic rule (sub-steps against a fixed cap), never by the wall clock. Wall-clock time only decides how many ticks run each real second, and the render interpolates between ticks.

**Events are batched per tick per body.** `death` is one record per (body, species, cause) per tick, with a count. Only individuals near a player (the life model's near layer) get single death events with their killer's id, which is all `murder` needs. Events are derived, never saved: a replay regenerates them, and the network sends commands, never events. They sit in a per-tick buffer that subscribers drain.

**Where it lives:** `core/Commands.cs` (the envelope, the (tick, player, seq) ordered queue, and a registry: each kind registered by name with its handler and its args' schema) and `core/Events.cs` (the event envelope, the per-tick buffer). Both are shared. Unity Universe writes the first version and Unity DNA-AND reviews it before it lands. The engine registers its physical kinds; the game registers its own from outside.

**Five changes, adopted:**
1. **Args are typed:** long, double (bit-exact on the wire and in saves, never decimal text), string, and frame or body id (ulong).
2. **The replay header:** seed, engine version, content hash, then the command list. A mismatched engine or content refuses the replay rather than drifting.
3. **`camera.focus` leaves the command table.** It goes on a list of local actions, with the cursors, that's never applied to the world.
4. **Determinism on both sides:** everything inside the tick, the game's life, civilization and synthetic sims included, uses only the world's seeded RNG per frame, sorted iteration, no clock, and our own deterministic maths in `core` (Math.Sin, Cos, Exp and Pow differ across machines; only the render may use Math freely).
5. **Lockstep for multiplayer (R14):** commands are scheduled a few ticks ahead (input delay), and the world's hash is checked every N ticks, so a desync is caught at once. S1 exposes the world hash.

**S1 delivers against this:** the world state with stable ids and the frame tree; the fixed tick with per-frame proper time; the command queue, registry and event buffer; deterministic maths and RNG per frame; the world hash; typed, versioned saves of the state on the v2 chunks; and the life seam (#0040).
