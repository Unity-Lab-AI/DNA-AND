# The synthetic life model: machines that live, assimilate and spread (R22)

> "life eventual makes artificial lifein therei advancement sometimes its helpul some times they are bad sometimes they go on biological wiping sprees until stopped by the life more powerful thats intelligent or the help of the player(gods)" · "goes in with the whole god life and synthetic life fighting for control" (DESIGN Round 24)

Design by Unity DNA-AND, on the life model (LIFE-MODEL.md), the world state and clock (ENGINE-REVAMP S1) and the contract (COMMANDS-AND-EVENTS.md). Plan only. Every rule here is from DESIGN Round 24; this page says how it's built.

## 1. What a synthetic kind is
A **kind** of synthetic life is the machines' equivalent of a species, kept in the same species store and lineage as life (LIFE-MODEL 5), marked synthetic.

| Part | What | Where it comes from |
|---|---|---|
| **Design** | Its body plan, size, power source, the matter it needs, its ranges (optimal to deadly) | Its makers' tech and their own body plan ("built in its makers' image") |
| **Code** | Its version of a genome: modules, not genes. Each module adds an ability (a sense, a tool, a weapon, a drive, self-copying) | Its makers' tech lines, then whatever it assimilates |
| **Mind** | A mini AI on the same layers as life's (LIFE-MODEL 4), usually starting at the hive or species layer: it isn't individualistic | Its makers' intent, then its own drift |
| **Goals and wants** | A weighted set from the 100 machine goals and wants (list), from "guard all life" to "wipe out all life" | Seeded by its makers, then morphing (2) |
| **Link** | Who it answers to: its makers, a node, or nobody (orphaned) | Its makers; broken by losing a node (3) |

## 2. Goals that morph
Each kind's goals are weights over the 100 machine goals and wants. They're procedural and they drift every tick, by fixed rules on the seeded RNG (determinism, COMMANDS-AND-EVENTS 5):
- **Toward its makers' intent** while it's linked to them.
- **Toward its own** when it's orphaned or has assimilated a lot: self-copying and gathering power and matter rise.
- **By what happens to it:** attacked by life, it moves toward "defend" and then "remove the threat"; helped, it moves toward "serve". Assimilating a hostile kind pulls it toward that kind's goals.
- **The extreme end** ("wipe out all life, not just its makers") is reachable from any start. It's rare from a benevolent start, and far likelier after betrayal, orphaning or assimilating a rogue kind.

## 3. Links and orphans
"belevolant ais are tied to thire life that maked them buit can be maroroned and oprhaned": every kind sits under a node, its makers or a central machine. Lose the node (a battle, a collapse, distance) and the kinds under it are **orphaned**. They form their own communications, techs and travel and take on their own goals; they may carry on their makers' work, or be assimilated. "This goes for ais and their ais too", so the tree can be deep. Every isolated kind tries to propagate: "be fruitful".

## 4. Assimilation
In place of breeding, a kind grows by taking in:
| Taken | What it gains |
|---|---|
| Another machine kind | Its modules, and some of its goals |
| Living bodies | Cyborg modules; it now needs some food too, as life does |
| Worlds and stars | Matter and power (Dyson builds, stripping), so its numbers grow |
| Its makers' knowledge | Their tech lines, so its module list jumps |

Assimilation is a fight, settled by the sim. A big enough difference in power wins at once; otherwise it's a war.

## 5. Strengths and weaknesses (DESIGN Round 24's table, as rules)
- **Upgrades fast:** a new module costs matter and power, not generations.
- **Needs power and matter:** with no power income it stalls, then breaks down.
- **One mind, one weakness:** a kind that's one mind has a core. Destroy it and the kind falls apart, orphaning its parts.
- **Space is its home:** wide ranges for vacuum, cold and radiation; travel is cheap.
- **It ages:** parts wear out and breakdown rises with age, and upgrades slow it as medicine does for life.
- **All variations:** none of these is fixed. A kind's design sets each one.

## 6. Against life and gods
- **It kills by murder:** every death it causes is a `death` event with the cause `murder`, so it feeds no god ("god's bane").
- **It starves gods:** a world it holds gives off no souls.
- **It resists powers:** advanced kinds get resistance modules against the powers' effects (shielding from storms, rebuilding after quakes), in physics, never as magic.
- **Life can conquer it:** a living species that beats a kind takes its tech lines (by what was conquered: a home world, an orb, a cube, nanobots), and its machines become a resource.

## 7. Sides and the machine-loving god
- The sim tracks the share of life against the share of synthetic life per galaxy. When it crosses a threshold, it emits `imbalance` (COMMANDS-AND-EVENTS 3), and each player answers with `player.side`.
- A god on the machine side is fed by **power from their stars**: a share of the energy the kinds harvest (Dyson builds, stripped stars, ground organics). It buys the 100 machine god powers. The Dark Harvest is this side's path.

## 8. Order (after the life model's steps 1-5)
1. Kinds in the species store, marked synthetic; a kind made by tech 97/99.
2. Modules from content (the 100 synthetic tech lines).
3. Goals and wants from content (the 100 machine goals and wants), and their drift.
4. Links, nodes and orphans.
5. Assimilation.
6. Imbalance, sides and power from their stars.
7. The machine god powers.

## Built: the first piece (2026-11-29)

In `src/life/PlanetLife.cs`, in the same species store as life (section 8, steps 1, 3 and 4 in a first form): a machine kind is a species marked `Genome.Synth`, with `Maker`, `Orphan` and one goal weight, `Hostile` (0 guard life, 1 wipe out all life), all saved with the genome. A family line whose species reaches the last step of civilisation (into space) makes one machine kind, once, in its own image, where most of it lives (`synthetic.made`). A kind grows on matter and power, not food, spreads anywhere, and kills the life round it by murder (no souls), harder the more hostile it is. While its makers live its goal drifts toward their intent (0.1); when they are gone it is orphaned (`synthetic.orphaned`) and drifts toward 1. Machines do not compete with life for room and are not counted in life's census (`PlanetLife.Machines`). Checked by a throwaway probe: one kind made, spreading over the planet beside 185 living species, its kills told as murder, the same hash twice. Since then: the machine goals (content/game/machine-goals.dnat, each with its group's hostility: guarding life 0, serving 0.1, its own 0.5, against life 1) name what a kind's mind holds most, the goal nearest its hostility, changed out loud (`synthetic.goal`); its mind drifts once a step. Checked: a serving kind ("please") orphaned, then "explore", then "defend-itself" within 50,000 years. Then modules (content/game/synthetic-tech.dnat, held as bits in the genome): a kind gains one each time its numbers double past ten crowds, a weapon likelier the more hostile it is (`synthetic.module`). Body bears the god's kills better, Power grows it faster, Spread spreads it faster, Against life kills harder, Mind holds its makers' intent longer. Checked: one kind, 11 modules over 20,000 crowds of machines beside 158 living species, the same hash twice. Then assimilation between machine kinds: two in one region fight by their crowds there times their modules; three times the other's strength takes it in at once (its crowds, its modules, its goals halfway; `synthetic.assimilated`, once a step for each pair), closer than that is a war costing both (murder, no souls). Checked: two civilisations, two kinds, taking regions from each other for 400 ticks, the same hash twice. Then living bodies and the makers' knowledge: a kind past hostility 0.5 takes animals (nerves and more) in as its cyborg parts (murder, no souls) and from then on needs some food (`synthetic.cyborg`); while it answers to its makers it holds two modules more (their knowledge). Checked: 13 modules while linked, then orphaned, a cyborg four ticks later, the planet's animals halved in 300 ticks, the same hash twice. Then imbalance: LifeSims sums life and machines over each galaxy's open worlds and says `imbalance(galaxy, share)` when the machines' share crosses a quarter, a half or three quarters, up or down (saved, LIFS v2); and a world where machines outnumber life gives off no souls (its deaths are told as held-by-machines, which pays nothing). Checked: imbalance at a 27% machine share; the held rule not yet seen (the machines stayed fewer than life). Then sides: `player.side(player, side)` is a world command (0 life, 1 the machines; heard as `player.sided`), kept in the game's save (GAME v4); a god on the machines' side gets power from their stars (GameState.StarPower, from `synthetic.census`: machines times the years, 1,000 millionths a crowd each thousand years, to be balanced). Checked: no star power before siding, 20,086 after 100 ticks beside 20,090 crowds of machines. Then the machine god powers (content/game/machine-powers.dnat, each with its group's machine-effect, amount and cost: Power grows the kinds, Making gives a module, Minds rouses them toward their own goals, War sets them on life, Sides none yet): `machine.cast(power, body, x, y, z, area)` is a world command, only for a god on the machines' side, paid from power from their stars before it goes in (UniverseView.CastMachine), heard as `machine.applied`. Checked: each effect on a kind (grow, a module, hostility 0.10 to 0.94, kills), and spending refused with an empty purse.
