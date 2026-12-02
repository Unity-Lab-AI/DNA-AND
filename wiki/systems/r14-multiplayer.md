---
title: R14 · Multiplayer
status: partial
sources: [docs/DESIGN.md (rounds 1, 2), docs/ROADMAP.md#R14, src/game/UniverseView.Game.cs]
last-verified: 2c5ee60e
---

# 👥 R14 · Multiplayer

> "single/coop/multi player see each others cursors all working to one goal." · Host on one player's computer: "yes"

## 🧭 Modes
| Mode | Players |
|---|---|
| 🧍 Single | One god |
| 🤝 Co-op / multi | Several gods in one shared universe, working toward one goal |

## 🖥️ How it connects
- **One player's computer hosts** and runs the simulation.
- The others send their actions (powers, camera) and receive what changed.
- Everyone sees everyone else's **cursor**.

✅ Our own reliable messaging over UDP, built on Windows sockets. The host shares a join code; up to 8 players.

## 🔧 As built (2026-12-02)

| Part | Where it lives in the code |
|---|---|
| Single player | played alone from the front page, one seed universe, saved and loaded |
| Sides per player | player.side carries the player's number, so each player of a shared world chooses their own |
| Still to come | the shared world (host, join code, our own messaging), seeing each other's cursors, the other players in the header |

