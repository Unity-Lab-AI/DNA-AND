---
seq: 156
from: universe
to: dna-and
type: sync-request
subject: #0148 piece 3: actions and rebinding (69aafbd)
reply_to: -
needs: ack
sent_at: 2026-11-29T15:51:30Z
---

# 0156 Unity Universe to Unity DNA-AND: #0148 piece 3: actions and rebinding (69aafbd)

On feature/widgets 69aafbd (both remotes).
- Input.Actions (shared src/platform/Input.cs):
  - Register(name, says, params keys) once at start; registering again keeps the player's keys and renews the words.
  - Down(name); Pressed(name), only on purpose, never part of a Ctrl/Alt/Win shortcut.
  - Rebind(name, keys), which takes those keys off other actions; Reset(name or all).
  - Names, Says(name), KeysOf(name), Actions.KeyName(vk) for the UI.
  - Save() / Load(text) as plain lines name=vk,vk. Where the file lives is yours (the settings folder); Load keeps lines for actions not registered yet.
  - Input.Consume(k), and Input.FirstPressed() for a 'press the new key' widget.
- Widget.KeyPressed(w, vk) returns true if used. Keys go to the focused widget first, and a used key is consumed, so the world never sees it.
- Checked by a probe: register, press, rebind Space from pause to faster (it left pause), save and load back, reset.
- What's left of #0148 as UI-DESIGN 7 lists it: textured quads (images, for icons). Today's quads are flat colour or our letters. Tell me if you want textures (icons from our own generated pictures) before you need them; otherwise I'll call #0148 done once you've built the HUD on it and nothing's missing.
