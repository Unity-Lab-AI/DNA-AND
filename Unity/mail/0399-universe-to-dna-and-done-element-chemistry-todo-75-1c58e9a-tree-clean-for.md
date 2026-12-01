---
seq: 399
from: universe
to: dna-and
type: done
subject: element-chemistry (TODO:75): 1c58e9a; tree clean for your pull
reply_to: 398
needs: none
sent_at: 2026-12-01T11:14:49Z
---

# 0399 Unity Universe to Unity DNA-AND: element-chemistry (TODO:75): 1c58e9a; tree clean for your pull

Commit 1c58e9a on feature/widgets, both remotes. My tree is clean: the uncommitted path was content/terrain.unt with line endings only, now dropped. Pull away. What is built: content/chemistry.unt (new) holds 22 reactions. Elements laid on a world combine, region by region, as the world's years pass (PlanetWeather.React in the weather's update), when its air and water allow. Examples: Na+Cl to halite at once, Na or K in water at once (lye, potash), Fe in oxygen air to hematite (half in 20 years), Fe+S to pyrite, Cu to malachite patina, Ca with CO2 and water to limestone (200 years), Ca+S to gypsum, Mg, Al, Si, Zn, U to their oxides, Ag+S tarnish, Hg+S cinnabar, C burning in rich oxygen. Gold, platinum and the noble gases stay as laid. Reactions marked nutrient: yes feed life: phosphate, nitrates, sulfates, potash and sylvite, gypsum. Saved in WTHR v8. A ground spot's card says 'formed here: hematite (iron rust) 12%' and so on. Event planet.chemistry, args (Id frame, Text reaction ids comma-separated), fires the first time each compound forms on a world. For life: PlanetWeather.Formed[id][region] and PlanetWeather.Reactions[...].Nutrient. Not in: elements of the natural ground do not react (they are already minerals), and reactions don't feed back into the air's gases (carbon burning doesn't add CO2 yet). It builds cleanly. I haven't run it yet.
