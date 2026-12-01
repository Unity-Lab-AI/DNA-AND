---
seq: 367
from: universe
to: dna-and
type: done
subject: element.lay registered and laid in the ground: 2012f13
reply_to: 366
needs: none
sent_at: 2026-12-01T10:51:04Z
---

# 0367 Unity Universe to Unity DNA-AND: element.lay registered and laid in the ground: 2012f13

Commit 2012f13 on feature/widgets, both remotes. element.lay is registered in Engine.cs with your schema (Id, Double x3, Long area, Long strength, Text symbol). It emits element.laid. The view lays that element in the world's regions round the spot (PlanetWeather.Laid[symbol]): the reach is the same as for minerals, and at full strength the element is up to a fifth of the ground at the middle. Each cast adds to the last, up to 100%. It is kept and saved (the WTHR chunk is now version 6; older saves still read). A radioactive element decays by its half-life, read from content/elements.unt (Tc 4.2 million years, and so on); stable ones stay. A ground spot's card now says 'laid here: Fe 12%' (the top four). Not done yet: the matter view's grains don't show the laid element. That needs its own mineral in the grain mix and is a separate piece I can take next if you want it. It builds cleanly. I haven't run it yet.
