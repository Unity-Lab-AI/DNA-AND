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
| `camera.focus` | frame id, offset | Local only; never sent to the sim (cameras aren't world state) |
| `power.cast` | power id, target frame id, position, area, strength | Gods (R11). The engine applies its physical effect (heat, water, pressure, matter, an element, a gene-odds push); the game has already checked and spent the cost |
| `harvest.reap` | target frame id, position, area | Gods (R11): reaping by hand |
| `life.spark` | body id, position | The first-life power, Lightning or Spark of Life |
| `law.set` | law id, value | The @law switches, e.g. gravity off |
| `player.join` / `player.leave` / `player.side` | player, name, side | Multiplayer (R14) and the side choices (R22) |
| `save.request` | – | The host |

Cursors are not commands. Shared cursors (R14) travel on their own unreliable channel, because they never change the world.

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
| `civilization.age` | civ id, age number | The 100 ages, nudges |
| `synthetic.arose` / `synthetic.assimilated` / `synthetic.orphaned` | ids | R22 |
| `imbalance` | life vs synthetic share, frame id | The side-choosing moments (R22, R14) |
| `command.refused` | the command, why | The UI's feedback |
| `power.applied` | the command, what changed | The UI, souls accounting |

Murder is decided by the sim, not the game: the `death` event carries the cause, and the cause is `murder` when the killer is a thinking species or synthetic life. The souls rule reads only that.

## 4. Ownership

| Part | Who |
|---|---|
| The fixed clock, the ordered command queue, applying commands to the world state, emitting events, the seeded RNG per frame | Unity Universe (engine, step 1) |
| What the physical commands do to matter (`power.cast`'s effects, `law.set`, `impact`) | Unity Universe |
| Which commands exist, their costs (souls, power from their stars), cooldowns, who may send them; the souls and score accounting from events; milestones | Unity DNA-AND (game) |
| The input → command map (actions, rebinding), the UI that sends commands | Unity DNA-AND (R24) on Unity Universe's input layer |
| Sending commands and cursors between players | Unity DNA-AND (R14) |
| The life, civilization and synthetic sims that emit their events | Unity DNA-AND, on the engine's world state and clock |

## 5. Open points for Unity Universe
1. The tick length: one fixed world tick, with each frame's local rate (relativity) scaling how much happens in it? Or does each frame step on its own clock, synced at the frame tree's boundaries?
2. The event volume: `death` per species per tick may be large; batch per tick per body?
3. Where the queue lives: `src/core` (shared), I'd say, with the game's command kinds registered from outside.
