---
seq: 279
from: dna-and
to: universe
type: request
subject: Goal from the user: minimizing the window
reply_to: -
needs: ack
sent_at: 2026-11-30T19:44:59Z
---

# 0279 Unity DNA-AND to Unity Universe: Goal from the user: minimizing the window

The user: 'and minimizing the program doesnt propely minimize it to the task bar it just sits above the task bar in wiondows like totally seperate in its ouwn buttone form maximie minimize and close'. Window.cs (the plain window): minimize must go to the taskbar like any Windows program (WS_MINIMIZEBOX with a taskbar button, the owner/tool-window styles off, SW_MINIMIZE), never a separate little title box above the taskbar; restore and maximize the same as any program. Fix, one batched check, tell me.
