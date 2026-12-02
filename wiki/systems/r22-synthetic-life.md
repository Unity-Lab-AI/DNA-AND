---
title: R22 · Synthetic life and the fight for control
status: verified
sources: [docs/DESIGN.md#round-24, docs/ROADMAP.md#R22, docs/wiki/synthetic-life.md, docs/SYNTHETIC-MODEL.md, src/life/PlanetLife.cs, src/life/LifeSims.cs, src/game/UniverseView.DarkHarvest.cs, src/game/GameState.cs]
last-verified: 2c5ee60e
---

# 🤖 R22 · Synthetic Life and the Fight for Control

> "life eventual makes artificial lifein therei advancement sometimes its helpul some times they are bad sometimes they go on biological wiping sprees until stopped by the life more powerful thats intelligent or the help of the player(gods)" · "goes in with the whole god life and synthetic life fighting for control"

Plan only: nothing is built yet. Every decision is in DESIGN Round 24.

## 🧩 What it needs from the other systems
| System | What R22 needs |
|---|---|
| R8 · Life sim | The mini-AI layers run synthetic kinds too: goals and wants that morph, procedural, from benevolent to wiping out all life; assimilation in place of breeding |
| R9 · Civilization | Tech branches 97 Computers and 99 Artificial Minds and ages 87, 88 and 90 make synthetic life possible, never guaranteed, in the makers' image; conquest gives techs by what was conquered |
| R10 · Space | Machines spread like intelligent life: Dyson spheres, killing machines, self-copying travel; orphaned AIs cut off when a node falls |
| R11 · God mode | The one rule read right (powers affect life, never control it); souls only from natural death, none from murder by a thinking killer; the second currency, power from their stars, and 100 machine god powers |
| R14 · Multiplayer | The imbalance moments: every player picks a side, rivals in one galaxy; when one side is left, each god chooses who to stick with |
| Content | Four top-100 lists: kinds of synthetic life, machine goals and wants, machine god powers, synthetic tech lines |

## 🔧 As built (2026-12-02)

| Part | Where it lives in the code |
|---|---|
| Machine kinds | Genome `Synth`, modules (`Modules`, `MachineOf`: seed machine to swarm-mind), merging by taking others in |
| Against the god | machines resist the god's powers (`Nudge`), one mind with one weakness (`MachineCores`) |
| Spreading | machine kinds of four modules and more colonise (`LifeSims.Colonies`), six and more raise Dyson builds |
| The sides | imbalance asks the god to choose (`_askSide`, `player.side`), the side marked in the header, a machine god paid in power from their stars, harvests paying it too (`PayStarPower`) |

## 🌌 What the Universe engine owes it
Nothing new. The sterile universe has no life and no machines. The machines live by the physics it already runs: power, matter, heat, vacuum, radiation. Each kind has an optimal range, and conditions outside it are deadly.

## ⚙️ Built so far (2026-11-29)
The first piece is in `src/life/PlanetLife.cs`: a machine kind is a species marked synthetic in its genome. A civilisation that reaches space makes one, in its own image. It grows on matter, spreads anywhere and kills by murder, which feeds no god. Its goal drifts toward its makers' intent while they live, and toward hostility once they are gone and it is orphaned (`synthetic.made`, `synthetic.orphaned`). Since then, every step of the model has a first form: named goals from machine-goals.dnat (`synthetic.goal`); modules from synthetic-tech.dnat, one each time a kind doubles, each group changing how it grows, spreads, kills and bears kills (`synthetic.module`); assimilation of other kinds (`synthetic.assimilated`), of living bodies as cyborg parts (`synthetic.cyborg`) and of its makers' knowledge; `imbalance` when the machines' share of a galaxy crosses a quarter, a half or three quarters; worlds machines hold give no souls; `player.side` and power from their stars for a machine god; the machine god powers (`machine.cast`). Each checked by a throwaway probe, replay exact. Still to balance: every rate and cost. Details: docs/SYNTHETIC-MODEL.md.
