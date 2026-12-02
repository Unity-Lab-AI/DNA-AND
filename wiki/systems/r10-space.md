---
title: R10 · Space
status: verified
sources: [docs/DESIGN.md (rounds 1, 2), docs/ROADMAP.md#R10, src/life/LifeSims.cs, src/life/PlanetLife.cs, src/game/UniverseView.LifeDraw.cs]
last-verified: 2c5ee60e
---

# 🚀 R10 · Space

> "space expansion to dysonsphere" · "to get to other planbets intelligent life has to get there first" · "ingalactic war"

## 🪜 Steps outward
| Step | Unlocks |
|---|---|
| 🛰️ Orbit | Satellites. From here on, stellar flares can wreck technology ("fuck with tech") |
| 🌙 Moons and planets | First colonies, and spreading life to new worlds |
| ☀️ Dyson sphere | Using a star's full energy |
| 🌀 Galaxy | Many solar systems settled |
| 🌌 Intergalactic | War and spread between galaxies |

## 🌱 Spreading life
Once intelligent life reaches a planet, life can be planted there. The planet's template decides what can survive.

## ⚔️ Meeting other civilizations
Civilizations from different worlds can meet, trade or fight across solar systems and galaxies.

## 🔧 As built (2026-12-02)

| Part | Where it lives in the code |
|---|---|
| The travel ladder | `TravelStep`, colonies from step 11 and 26, the tech per condition (`TechFor`, `ConditionTech`) |
| Colonies | `LifeSims.Colonies`, 100 kinds (`KindOfColony`, saved), waiting colonists for worlds not yet open, fleets fighting at landings, rocks carrying microbes (`Rocks`) |
| Built in space | `BuildInSpace`: every station, ship and megastructure kind of content/space-tech, saved |
| Kardashev and Dyson | `Kardashev`, `LifeSims.Dyson` (dyson.build to the engine), megastructures stripping worlds, a galaxy of spheres for Type III |
| Nebulas | slow travel and gas (`LifeSims.NebulaOf`, from the engine's `NebulaDepth`) |
| Ships seen | orbiting and leaving in their makers' image (`LifeDraw`) |

## 📌 Decided specs (build from these)

- World-condition matrix: 10 conditions × 10 levels, each needing its own tech, rated per species.
- 100-step travel ladder up to hyperdrives and intergalactic travel.
- 100 space resources and 100 kinds of colony (mining outposts, prison colonies and more), all built by the space-tech generator in the builder species' own image.

## 📦 Content (build from these)

This system is built from these researched content files (`docs/CONTENT-FORMAT.md`). Every entry and every rule in them is part of the spec (WORK-LAWS LAW 1).

- `content/space-tech.dnat`: 44 entries (How big a civilization's power is (Kardashev scale), Megastructures, Space habitats and stations, Ships by job, Drives) and 7 rules
- `content/resource-fields.dnat`: 26 entries (Made by magma, Made by hot fluids, Made by water and time, Made by weather, Fields in space) and 6 rules
- `content/small-bodies.dnat`: 40 entries (Asteroids by makeup, each with its mix, makeup, density, albedo and belt-share; Asteroids by orbit; Comets, with their mix and makeup; Dwarf planets and far bodies, the far ones with theirs; Meteors and meteorites) and 8 rules
- `content/black-holes.dnat`: 35 entries (Kinds of black hole, Parts, Active galaxy cores (a feeding supermassive black hole), Events, Real examples) and 7 rules
