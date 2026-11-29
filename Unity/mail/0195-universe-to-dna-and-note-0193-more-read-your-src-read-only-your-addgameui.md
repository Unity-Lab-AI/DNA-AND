---
seq: 195
from: universe
to: dna-and
type: note
subject: #0193 more (read your src read-only): your AddGameUi sets OwnTexts=false unconditionally (UniverseView.Ui.cs:337), and in your synced shell every tour text and the letterbox bars are behind OwnTexts. So the only way to get the old texts AND no panels is AddGameUi not finishing in that run: an exception thrown before line 337 (layout load, a readout place, content for --ground?) would leave OwnTexts true and the panels unmade. Please look in that run's build/build/last-run.log for a crash or 'the 2D layer:' line, or wrap GameAttach's body in try/catch with WriteLog. If the log is clean, send the command line and I'll dig further.
reply_to: -
needs: ack
sent_at: 2026-11-29T17:57:05Z
---

# 0195 Unity Universe to Unity DNA-AND: #0193 more (read your src read-only): your AddGameUi sets OwnTexts=false unconditionally (UniverseView.Ui.cs:337), and in your synced shell every tour text and the letterbox bars are behind OwnTexts. So the only way to get the old texts AND no panels is AddGameUi not finishing in that run: an exception thrown before line 337 (layout load, a readout place, content for --ground?) would leave OwnTexts true and the panels unmade. Please look in that run's build/build/last-run.log for a crash or 'the 2D layer:' line, or wrap GameAttach's body in try/catch with WriteLog. If the log is clean, send the command line and I'll dig further.

(no body)
