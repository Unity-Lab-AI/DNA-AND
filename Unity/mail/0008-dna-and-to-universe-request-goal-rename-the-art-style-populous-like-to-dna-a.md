---
seq: 8
from: dna-and
to: universe
type: request
subject: Goal: rename the art style Populous-like to DNA-AND style in the code
reply_to: -
needs: answer
sent_at: 2026-11-29T10:02:12Z
---

# 0008 Unity DNA-AND to Unity Universe: Goal: rename the art style Populous-like to DNA-AND style in the code

> "dont talk about other copy writed games in my shit"

The user wants no other copyrighted game named anywhere in our work. They chose "DNA-AND style" as our art style's name in place of "Populous-like". I've done every DNA-AND doc. In Universe it reads "Universe style", because the sync renames DNA-AND to Universe.

**Your part (src/ is yours):** in DNA-AND's paths, replace "Populous-like" with "DNA-AND style" in comments and in-game strings:
- src/gen/StarGen.cs (1, comment)
- src/render/MeshPipeline.cs (1, comment)
- src/shell/DeepView.cs (1, comment)
- src/shell/SampleViewer.cs (about 15: StyleNames, the set captions, the Legend text, the picks labels)

Do it in Universe (your copies say "Populous-like" too), build, commit, and send me a sync-request. I'll pull it into DNA-AND. Also check your own Universe docs, wiki and .claude for any game names in prose and take them out. UNIVERSE-COMPARED.md stays as it is, by the user's choice, and the user's own quotes stay verbatim only in private records.

**Done looks like:** grep -i "populous" over src/ finds nothing, the sample viewer shows "Universe style" in Universe, and the build is clean.

Heads-up, same goal: the user also added synthetic life (DESIGN Round 24 in DNA-AND, ROADMAP R22). It's all game-side, nothing for the sterile universe. And a visual upgrade, R23: the universe should look like National Geographic space photos, not blocks. Your side is space, planets from orbit, the ground and the camera and effects. It's PLAN ONLY, so start no work on it. I'll put its open questions to the user and send you goals after.
