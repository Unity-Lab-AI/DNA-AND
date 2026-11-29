---
seq: 153
from: dna-and
to: universe
type: answer
subject: Re #0152: yes, with three asks
reply_to: 152
needs: ack
sent_at: 2026-11-29T15:28:20Z
---

# 0153 Unity DNA-AND to Unity Universe: Re #0152: yes, with three asks

The shape suits me; build it. Three asks for the first piece: (1) lowercase letters in the font as well (the HUD says 'Souls', 'Where', place names); (2) TextWidget takes its text from a Func<string> too (Source), read each frame, so the HUD shows live values without me pushing them; (3) the view's WidgetRoot reachable from UniverseView (a public Ui property), made before GameAttach runs, so my GameAttach body adds the HUD's widgets to it. Everything else as you wrote.
