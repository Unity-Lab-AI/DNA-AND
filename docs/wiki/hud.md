# 🖥️ The HUD

[🏠 Wiki home](README.md) · [📖 Glossary](glossary.md) · [❓ FAQ](faq.md)

<!-- IMG: docs/img/hud-overview.png | The full game screen: a living planet filling the window, a slim header bar on top, an action bar at the bottom, one panel open and being dragged -->
> 🖼️ *The full game screen: the world fills the window, with a slim header on top and the action bar below* — rendered by the game's own 3D generator

**The world is the screen.** The HUD stays thin and out of the way. Everything else is a panel you open with a click and move wherever you like.

---

## 📐 The layout

```
┌──────────────────────────────────────────────────────────────────┐
│ ⚙️ 📖 │ 👻 Souls │ 🌱 Life │ 🩸 Harvested │ ⏸ ▶ ▶▶ … │ 📅 Date │  ← header
│                                                                  │
│                                                                  │
│                    🌍  THE WORLD (as big as possible)            │
│                                                                  │
│          ┌───────────────┐                                       │
│          │ ⚗️ Element tree │  ← panels: click to open,           │
│          └───────────────┘     click-hold-drag to move           │
│                                                                  │
│       [1][2][3][4][5][6][7][8][9][0][-][=]   🖌️ brush size       │  ← action bar
└──────────────────────────────────────────────────────────────────┘
```

---

## 🔝 The header bar

One slim strip along the top.

| | Item | What it shows / does |
|:-:|---|---|
| ⚙️ | **Settings** | Click to open Settings |
| 📖 | **Wiki** | Click to open the in-game wiki (or press F1) |
| 👻 | **Souls** | Your currency, live |
| 🌱 | **Life** | The amount of life in your galaxy |
| 🩸 | **Harvested** | The amount of life harvested |
| 🏆 | **Score** | Life + harvested, your leaderboard score |
| ⏯️ | **Time** | Pause and the 5 speeds (1×, 10×, 100×, 1,000×, max) |
| 📅 | **Date** | How far your world has come, in years; at a world, its own calendar too: the day of its year, the year there and the season (a world's day is as long as it turns, its year as long as it circles its star) |
| 👥 | **Gods here** | In a shared world: how many gods are playing, and which god you are |

> 🔔 Little [milestone](milestones.md "100 per stage") notices slide in from the header and fade away without stopping time.

---

## 🎛️ The action bar: build your own

A WoW-style action bar along the bottom.

| | |
|--|--|
| 🧩 **Build it yourself** | Drag any unlocked [power](god-powers.md "All 100 powers"), tool or brush onto a slot |
| ⌨️ **Hotkeys** | Each slot has a key, and every key can be rebound |
| ➕ **More bars** | Add extra bars, and place them anywhere |
| 🔒 **Locked** | Slots show a lock until the power's stage is reached: no timers, only advancement |
| 💸 **Cost** | Hover a slot to see its soul cost at your current brush size |

---

## 🪟 Panels: click to open, click-hold-drag to move

Every panel works the same way:

| Do this | It does |
|---|---|
| 🖱️ **Click** its line in the menu (top left) | Opens the panel; the menu lists every panel, and under **Cards** every card the view shows (what you picked, the scale, the tour...) |
| ✋ **Click, hold, drag** any part of it | Moves it anywhere (a miracle or a toolbar slot drags itself instead) |
| ❌ **Click** the x at its top right | Closes it (every panel has one); open it again from the menu |
| 📌 | The game remembers where you left each panel |

**Panels** (all in the menu, top left): the journal of miracles, the codex of every list, the wiki, settings, the toolbars and the hand, the strip, the element tree, the gene map, the tree of life, the painter, system stats; and under **Cards** the view's own cards (what you picked, the scale, the tour, where you are, the making, notes). The leaderboard is on the landing page. *Coming:* species, civilizations and milestones panels, the Genebank online, multiplayer.

---

## ⚗️ The element tree

The full periodic table as a panel. Pick any of the [118 elements](elements.md "The full periodic table") and paint it into the world. Lab-made elements (93+) appear once a civilization first creates them.

---

## 🖌️ Painter tools

Shape the world like a painter. Pick a tool, pick a brush, and paint.

| Tool | Paints |
|---|---|
| ⚗️ **Element brush** | Any element from the element tree |
| 💧 **Water brush** | Water, from a puddle to a sea |
| 🔥 **Heat brush** | Warmth (Fire) |
| ❄️ **Cold brush** | Cold |
| 🧬 **Gene brush** | Add genes to the life you paint over |
| ⚡ **Power brush** | Any power on your action bar, over an area |
| 🩸 **Harvest brush** | Reap souls from what you paint over |

### 📏 Brush sizes grow as life spreads

| | |
|--|--|
| 🔓 **Bigger brushes unlock** | As time goes on and life spreads through your galaxy |
| 🌍 **Bigger reach** | Harvesting and powers cover bigger areas with bigger brushes, from one pond to a continent to a whole planet |
| 💸 **Bigger cost** | Cost = tier × area × strength, so a bigger brush costs more souls |
| 🎚️ **Strength** | A second slider sets how strong each stroke is |
| 🔒 **Opened by advancing** | Area starts at 1 and opens one more step every 11 stages; strength starts at 2 and opens one more every 12. No god starts with the biggest, strongest powers |

---

## 🎛️ Make the screen yours (Settings)

| | |
|--|--|
| 👁️ **See-through** | Each panel from 20% to 100% seen |
| 📏 **Size** | The strip, the drawer and the toolbars each from 70% to 150%, and the whole screen 80% to 150% |
| 🗂️ **Layout** | Click to step through ready layouts: Standard, Wide view, Big screen, Clear sky |
| 🧰 **Toolbar set** | Click to fill your first toolbar with a ready set of powers: First life, Weather, Shaping the land, Wrath (only the powers you have opened) |
| 💰 **What a miracle costs** | Every miracle in the journal shows its cost in souls at the area and strength you have set; the hand shows the picked one's |
| 📊 **System stats** | Shown or hidden (also from the menu), bottom right; under it each kind on or off: FPS, CPU, GPU, memory and card, CPU by part |
| ↩️ **Reset** | Every panel back where it began |

### 🧪 The element tree

From the menu, **Element tree: the periodic table** opens every one of the 118 elements in its place on the table (the two rare-earth rows below it; the ones made only in the lab are faint). Click one to read its card: its name and number, its family, whether it is a solid, liquid or gas at room warmth, where in the universe it was forged, and what it does in the game. Drag the panel anywhere; the close mark puts it away.

Rest the mouse on a menu item, an element or a close button and a small tip says what it does.

From the menu, **Tech tree: the greatest people's 100 branches** shows the thinking people of the world you're at: its ten tech families, each a bar of how many branches it knows and its newest. When it learns a new branch, the god's line says so: *Discovery: kind 12 learned the wheel*. Click a family to choose it for that people (a star marks it): from then on your helping miracles, inspiration, wisdom and the rest, lean it further along that family.

### 🧬 The gene map

Cast **Gene scan** on a world's life, then open **Gene map** from the menu: every trait of that kind is a bar (how big, how fast, how much of its food comes from light, how much it hunts, its poison and defence, its legs, wings, eyes and armour...), with the real genes that build each one beside it.

### 🌳 The tree of life

**Tree of life: this world** in the menu lists every line of life on the world you are at: how many of its kinds are alive and how many died out, the furthest it climbed, and since when. A line marked **†** has died out, and it is gone for good: new life may come to look like it, but it is a new line.

### 🖌️ The painter

From the menu, **Painter: the brushes** opens seven brushes: **Element** (minerals into the ground; the element you picked on the element tree is named), **Water**, **Heat** (fire), **Cold**, **Gene** (a burst of radiation: more mutation), **Power** (the last miracle you picked on a toolbar) and **Harvest** (reap, souls in). Pick a brush and click the ground, or hold the left button and drag across it, to paint (each step of a stroke is cast and paid; the view holds still while you paint); the brush is as wide as the hand's **Area**, which opens wider as life spreads. Pick it again to put it down.

### ✨ Your instruments grow with you

Every ten stages of life your instruments rise a level: more toolbar slots open, and the panels themselves grow grander: gold corner marks at level 3, a second inner edge at level 5, a gold glow at level 8. Never by a clock: only by how far life has come.

---

## 🔗 See also

[Controls](controls.md "Mouse, keys, and zooming from the cosmic web to the quarks") · [Menus & Settings](menus-and-settings.md "Main menu, saving and settings") · [Miracles](god-powers.md "All 100 miracles, pluses and minuses") · [Elements](elements.md "All 118 elements and what they do") · [Souls & Harvesting](souls-and-harvesting.md "The currency of a god") · [🏠 Wiki home](README.md)
