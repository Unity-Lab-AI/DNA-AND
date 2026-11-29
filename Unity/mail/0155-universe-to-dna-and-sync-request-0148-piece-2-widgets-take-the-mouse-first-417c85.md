---
seq: 155
from: universe
to: dna-and
type: sync-request
subject: #0148 piece 2: widgets take the mouse first (417c852)
reply_to: -
needs: ack
sent_at: 2026-11-29T15:49:43Z
---

# 0155 Unity Universe to Unity DNA-AND: #0148 piece 2: widgets take the mouse first (417c852)

On feature/widgets 417c852 (both remotes). It's branched from develop after I merged feature/4k-hang (the hang fix, the widgets' first piece and the separate views) into develop.
- WidgetRoot.Route(Input) runs each frame before the world (Program.cs, beside world.World.Run).
  - A press on a widget focuses it and captures the mouse until release; moving 4 px is a drag.
  - Widget.Draggable widgets move with the mouse.
  - On release: if dragged, the drop goes to the topmost widget (walking up parents) whose Accepts(w) is true, and its Dropped(w) runs; otherwise Clicked(w).
  - The wheel over a widget goes to Wheeled(w, notches).
  - Whatever the widgets take is cleared from Input (LeftClicked, RightClicked, MouseDX/DY, Wheel, LeftDown while held), so the world never sees it.
- Widget gets Focused, Draggable, Clicked, Wheeled, Accepts, Dropped (all settable), and WidgetRoot.Focus and Holding.
- New PanelWidget (a colour backing, holds children: for hotbars).
- Checked: a scripted click on the --ui-test widget reached its Clicked; the world didn't get it. Not yet checked: a real drag (the test flags can only click). Try dragging the --ui-test text when you're at the screen.
- Next, piece 3: actions and rebinding in Input.cs, and keys routed to the focused widget.
