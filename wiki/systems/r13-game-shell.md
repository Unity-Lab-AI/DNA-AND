---
title: R13 · Game shell
status: verified
sources: [docs/DESIGN.md (rounds 1, 2, 4), docs/ROADMAP.md#R13, src/game/UniverseView.Ui.cs, src/game/UniverseView.Front.cs, src/game/UniverseView.SettingsTabs.cs]
last-verified: 2c5ee60e
---

# 🎮 R13 · Game Shell

> "yeas a normal game landing a nd wiki of everything setting quit." · "all of the above and wiki and settings, i already told you this and credits"

## 🏠 Main menu (decided)
| Item | Does |
|---|---|
| 🌍 New World | Pick a seed or go random, then start |
| 📂 Continue / Load | Save slots |
| 👥 Multiplayer | Host or join ([R14](r14-multiplayer.md)) |
| 🧬 Genebank + Leaderboard | Top players and their genomes ([R15](r15-leaderboard-genebank.md)) |
| 📖 Wiki | The in-game wiki of everything |
| ⚙️ Settings | Graphics, sound, controls |
| 🎖️ Credits | Unity AI Lab team |
| 🚪 Quit | Exit |

## 🖱️ Controls (decided)
WASD or screen edges to pan · scroll wheel to zoom from the quarks to the cosmic web of galaxies · right-drag to rotate · left-click to use a power.

## 📖 In-game wiki
The in-game wiki covers everything in the game: every entry in the top-100 lists, every power, stage and age.
✅ The game reads the same pages as `docs/wiki/`, so there's one source for both. Settings include an Accessibility group.

## ♾️ No game over
> "open ended till u resarts to get a new world and galaxy"

## 🔞 Rating

The game is 18+ ("this is a 18 plus game because it has all type of things form sex to killing and murder"). The rating shows on the main menu, the installer and the release pages.

## 📌 Decided specs (build from these)
- HUD as specified in `docs/wiki/hud.md` (round 18): a slim header bar, a build-your-own action bar, click-to-open and drag-to-move panels, an element tree panel, painter brushes, and brush sizes that unlock with time and life spread.

## 🎛️ The god's screen (2026-11-29, restructured)
Built in `src/game/UniverseView.Ui.cs` on Unity Universe's 2D layer (src/render/Ui2D.cs: her own distance-field font in three weights, rounded shapes, gradients, glow; frost and easing coming) and widgets. The creator's words: "you might start needing to figurtre out the upgradable advanced godly high tech GUIO ui hud..." and "...u have to properly nest things dont you know how a fucking game AAA advnaced is suppose to look for a futuristic state of the art video game" (DESIGN 779).
- **Nested:** one MENU button opens everything (the journal, codex, wiki, settings, toolbars, the strip, stats); nothing shown that is not needed.
- **No overlaps:** the strip top middle (souls, stage, time, where, life here); the drawer on the right holds the journal, codex or settings, one at a time, the wiki beside it; the hand (picked power, area, strength, last cast) above the toolbars bottom middle; every readout of the view (`OwnTexts` off) in its own corner.
- **The journal and codex:** every power and hand tool by group; every content list, its entries, each entry's every field in the wiki.
- **Toolbars:** built by dragging from the journal, opening as life advances (3 to 10 slots, a second bar at stage 30, a third at 60).
- **The god's hand:** a ground click (GroundClicked) casts the picked power there.
- **Scaled** for a 1080-high screen and up to 4K; **layout** kept in layout.txt; tests run at full size.
- **The look:** docs/UI-DESIGN.md "The look"; frosted rounded glass, ring meters, eased motion, as her layer lands.

## 🔧 As built (2026-12-02)

| Part | Where it lives in the code |
|---|---|
| Front page | Play, the leaderboard, settings, the 18+ line (`UniverseView.Front`) |
| HUD | one template system: GodPanel, GodLine (icon, tile, mark, tip), GodBlock, GodMeter, GodRings; every panel opened from the menu, dragged, closed by its x, tips under the mouse |
| Panels | journal, codex, wiki (F1), settings tabs, element tree, painter, gene map and its picture, tree of life and its circle, tech tree, leaderboard, toolbars |
| Census | the world's page: its peoples, society, wars, colonies, built things, nudges, fossils, zones and conditions |

