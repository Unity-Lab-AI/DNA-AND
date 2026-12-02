# 🏆 Leaderboard & Genebank

> *Grow the most life. Reap the most life. Leave your genes in other players' worlds.*

[🏠 Wiki home](README.md) · [Souls & Harvesting](souls-and-harvesting.md) · [Genes & DNA](genes-and-dna.md)

---

## 🏆 The Leaderboard

Everyone who plays adds to the leaderboard.

### How your score works

> **Life in your galaxy** ➕ **Life harvested**

| Score part | Grows when… |
|---|---|
| 🌿 **Life in your galaxy** | Your galaxy is full of living things |
| 👻 **Life harvested** | You [harvest](glossary.md#harvest "Reaping living things directly for souls") life, by hand, by disaster, or through your civilizations |

### 💻 Your own board

Until the game goes online, **Leaderboard** on the landing page ranks every universe you have played on this computer by its best score: the score, life, life harvested, kinds of life, the seed and the day. A universe's best is kept each time you save (and at every autosave), in `scores.txt` beside your saves.

<!-- IMG: docs/img/leaderboard.png | The leaderboard screen: ranked player names, life and harvest columns, the top three glowing gold, silver and bronze -->
> 🖼️ *The leaderboard* — rendered by the game's own 3D generator

---

## 🧬 The Genebank

Every player on the leaderboard is listed in the **[Genebank](glossary.md#genebank "The shared library of player genomes")**.

The **top three** can upload a [genome](glossary.md#genome "The full set of DNA instructions for one living thing") from their world for everyone else to use.

🏅 **Genome of the Week:** the top three are locked in once a week. That week's top three get to upload, and their genomes are featured in the Genebank.

---

### 💻 Your own Genebank

Until the game goes online, open the **Gene map** after a **Gene scan** and click **Keep this kind in your Genebank**: its DNA is kept on this computer (`genebank.txt` beside your saves). The **Genebank meteorite** brings the newest kind you kept into the world where it lands.

## ☄️ Bringing a genome into your world

Pick a genome from the Genebank and it arrives in your world by **[meteorite](glossary.md#meteorite "A space rock — and the way Genebank genomes arrive")**, landing in the ocean or on land.

<!-- IMG: docs/img/genebank-meteorite.png | A glowing meteorite streaking down into a shallow sea, a faint helix trail behind it -->
> 🖼️ *A Genebank meteorite falling into a shallow sea* — rendered by the game's own 3D generator

| ✅ Plus | ⚠️ Minus |
|---|---|
| New life, already evolved somewhere else | It can take over as an invasive species |

> 💡 **Tip:** Drop a tough genome on a struggling world and watch it take off — or watch it eat everything. 🦖

---

## 🌐 Being online

The leaderboard and Genebank need an internet connection. The rest of the game doesn't.

---

## 🔌 The board's side car

The online board is a separate little program, the **side car**. Name it on the first line of `saves/board-sidecar.txt`, and the game hands it each new best score: seed, score, life, harvested, kinds and date, on one line.

The side car sends the score wherever it sends: an online board, a file, anything. The game never waits on it, and you can swap in any other program.

It carries the Genebank too. Each kind you keep is handed to it as one line: `genebank`, the kind's name, its DNA, your universe's seed and its best score, so the service can pick the week's top three. Genomes it brings back go in `saves/genebank-online.txt`, one a line (name, a tab, the DNA), and join the meteorite's list after your own.

---

## 🔗 See also

[Souls & Harvesting](souls-and-harvesting.md "The currency of a god") · [Tree of Life](tree-of-life.md "Circular family and gene trees of every species") · [Space & Dyson Spheres](space-and-dyson-spheres.md "Leaving home, Dyson spheres, galactic war") · [Multiplayer](multiplayer.md "Co-op, up to 8 players, shared cursors") · [🏠 Wiki home](README.md)
