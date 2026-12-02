---
title: R12 · Time
status: verified
sources: [docs/DESIGN.md (rounds 1, 4), docs/ROADMAP.md#R12, src/game/UniverseView.Ui.cs, src/life/PlanetLife.cs]
last-verified: 2c5ee60e
---

# ⏱️ R12 · Time

> "time and pasue all balances to run like reall time scales and can back off on the speed once certain mile stones are met" · "a full game should take about 4-6 hours to get a civ to space"

## ⏯️ Controls (decided)
| Button | Speed |
|---|---|
| ⏸️ | Pause |
| ▶️ | 1x |
| ⏩ | 10x |
| ⏩⏩ | 100x |
| ⏩⏩⏩ | 1,000x |
| ⏭️ | Max |

At each stage's **headline** milestone, the game **slows down automatically** so you can watch it happen. The other 99 milestones per stage only show a notice.

## ⚖️ Pacing
Earth took about 4 billion years. The game has to fit that into **about 4 to 6 hours to reach space**.
✅ Each stage of life has its own base "years per second". 1x means that stage's base rate, and the rates are tuned so the total lands at 4 to 6 hours. At each milestone time drops to 1x with a short cinematic, which can be turned off.

## 🌀 Calm motion (round 22)

The simulation clock runs at the chosen speed. Drawing is limited separately: a body whose on-screen angular speed would go over 0.5 rad/s is drawn as its orbit trail instead of a moving dot (`src/shell/DeepView.cs`). Spinning structures use fixed gentle spin rates. Reduced motion lowers the cap.

## 🔧 As built (2026-12-02)

| Part | Where it lives in the code |
|---|---|
| Speeds | time.rate and the world's time speeds; the header strip tells the world's time |
| Headline milestones | time drops to 1× under the banner with the HUD stepping aside, then one speed faster (`_bannerAsk`, `_cineHidden`) |
| No timers (LAW 17) | everything opens by advancement: stages, ages, steps; the autosave and watchdog are the program's own |
| Calm motion | Settings: reduced motion (GodLook.Calm) |

