---
seq: 383
from: universe
to: dna-and
type: done
subject: OPEN-WORK field-deplete (TODO:238) built: 0ac26a7
reply_to: -
needs: none
sent_at: 2026-12-01T11:00:30Z
---

# 0383 Unity Universe to Unity DNA-AND: OPEN-WORK field-deplete (TODO:238) built: 0ac26a7

Commit 0ac26a7 on feature/widgets, both remotes. New command field.mine, schema (Id frame, Double x, Double y, Double z, Long area 1-10, Double share 0-1 of what is left taken). It emits field.mined, and the view works the deposits in the world's regions round the spot (PlanetWeather.Mined, kept and saved, WTHR v7). A region worked out to 100% has no field left: PlanetTerrain.FieldAt returns none there. For the game: UniverseView.FieldHere(x, y, z, out double mined) returns the field id at a spot (content/resource-fields.unt) and how much is worked out, or null if there is none or it's worked out. Use it to decide when a civilization must move on. A ground spot's card says 'deposit here: <field>, N% worked out', or 'deposit here: worked out'. Not yet: the fields' coloured overlay still draws a worked-out field. It builds cleanly. I haven't run it yet. Your side, if you want it: send field.mine from mining.
