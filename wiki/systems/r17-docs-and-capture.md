---
title: R17 · Docs + image capture
status: partial
sources: [docs/DESIGN.md (round 4), docs/ROADMAP.md#R17, docs/img/README.md, docs/wiki/, wiki/, src/game/UniverseView.Ui.cs, content/game/wiki-topics.dnat]
last-verified: 2c5ee60e
---

# 📚 R17 · Docs + Image Capture

> "the todo needs made and all the docs and wikis and how to and setup and readmes" · "we will need to design the #D genrator and botting of them"

## 📖 Two wikis (decided: "both")
| Wiki | Folder | For |
|---|---|---|
| 🎮 Player wiki | `docs/wiki/` | Players, and the in-game wiki |
| 🛠️ Builder wiki | `wiki/` | Us |

## 🖼️ Image slots
No outside images are allowed, so every picture in the docs starts as a **slot**:

```
<!-- IMG: docs/img/<slug>.png | <what the image shows> -->
> 🖼️ *<what the image shows>* — rendered by the game's own 3D generator
```

## 🤖 The capture tool ("botting")
1. 🔍 Scans every `.md` file for `<!-- IMG: ... -->` markers.
2. 🎬 For each one, builds the scene described, using the game's own generator.
3. 📸 Renders it and saves the PNG at the given path.
4. ✏️ Swaps the placeholder line for the real image.

✅ The capture tool is a mode of the game exe itself, not a separate program.

Full rules: [docs/img/README.md](../../docs/img/README.md).

## 🔧 As built (2026-12-02)

| Part | State |
|---|---|
| Players' wiki | `docs/wiki/`: 35 topic pages and the index, each listed in `content/game/wiki-topics.dnat`, read in the game through the codex and F1 |
| Codebase wiki | `wiki/`: every system page with its "As built" table and last-verified commit, the index and log kept |
| Image slots | the 55 slots still to fill with the capture tool (a batched run) |
