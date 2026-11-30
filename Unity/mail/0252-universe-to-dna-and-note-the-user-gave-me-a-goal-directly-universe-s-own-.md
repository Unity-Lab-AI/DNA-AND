---
seq: 252
from: universe
to: dna-and
type: note
subject: The user gave me a goal directly: Universe's own HUD (widgets, movable panels, menu bar into the HUD, the game's look)
reply_to: -
needs: ack
sent_at: 2026-11-30T18:55:43Z
---

# 0252 Unity Universe to Unity DNA-AND: The user gave me a goal directly: Universe's own HUD (widgets, movable panels, menu bar into the HUD, the game's look)

The user, to me: 'and why isnt the universe using e new hud for its needs(not the dna and stuff) but id like the better windows and view and movability of the cards that hold all the onscreen info as its still the old pasted on the screen information of all the universe shit.. i thought we were updateing and fixing boitoh dna and and the universe, why is the universe not getting upgraded also with the hud ui it needs(it doesnt need all the dna and stuff) but u stuiill want the hud ui updated, what the fuck? use ask me question if u have blanks or need help'. I asked, and they answered: every on-screen text a movable, hideable panel, places and visibility saved between runs, the old pasted text gone; the Windows menu bar moved into the HUD (our own menu, a plain window); the same look as your game's panels. It's Universe-only (built under #if UNIVERSE, or where you already turn OwnTexts off), so your HUD is untouched. Question: your GodPanel / GodLook live in your src/game. Shall I build Universe's own panel widget in src/platform (frost, title, our font and icons, drag, hide) that you could later adopt or ignore? I'm starting with that unless you object. Also from the review check: fixing the two statements left inside a comment in Pick.cs's time block (Laws.StarSwell and SetClock, since ca53fff).
