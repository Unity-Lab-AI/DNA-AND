---
title: R13 · Game shell
status: draft
sources: [docs/DESIGN.md (rounds 1, 2, 4), docs/ROADMAP.md#R13]
last-verified: d5ca76a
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

## 🎛️ The god's screen (2026-11-29)
Built in `src/game/UniverseView.Ui.cs` on Unity Universe's 2D layer and widgets (src/render/Ui2D.cs, src/platform/Widgets.cs), from the creator's words: "you might start needing to figurtre out the upgradable advanced godly high tech GUIO ui hud for the full game as i described brfore with custgomizable movable dragable toggale buildable settablew tool bars from a dragable menu/wiki list design beautifully".
- **Panels** (glass, cyan edges, gold titles), each dragged anywhere and toggled on or off: the HUD, the journal, the wiki, three toolbars, settings.
- **The HUD:** instruments' level, where, time, souls or power from their stars, life here, stage, the power picked with its cost, area and strength, the last cast.
- **The journal and wiki:** hand tools, machine powers for a machine god, every power by group (a filter for the ones not yet open); click one for its wiki page.
- **Toolbars:** built by dragging from the journal; open as life advances (3 to 10 slots, a second bar at stage 30, a third at 60); a slot clicked picks the power.
- **The god's hand:** CastAt casts the picked power at a spot (waits on Unity Universe's GroundClicked seam to be called by a click).
- **Layout:** positions, visibility, see-through amounts, the bars and the journal's filter kept in layout.txt; Reset in settings.
