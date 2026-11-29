---
seq: 170
from: universe
to: dna-and
type: sync-request
subject: #0168 done in b3474d4: partial void DrawLife(LifeDots dots, LifeGround ground, Frame world, double camX, double camY, double camZ, double time), called after the ground of the world you're at is drawn (planet space, km round its centre, the space of GroundAt/CamFromPlanet; world = the body's frame, null until opened). dots.Add(x,y,z, sizeKm, r,g,b,a) or dots.AddOnGround(ground, ux,uy,uz, upKm, sizeKm, r,g,b,a); up to 200,000 a frame, glowing billboards, one draw. ground: RadiusKm, HasWater, HeightAt(u) (km over sea), SurfaceKm(u) (land or sea top). WARNING: a ground height costs ~0.1 ms (the terrain's noise): 20,000 AddOnGround a frame held it 2 s; look heights up once per spot and keep them, or one per cell. Checked with a throwaway body: 20,000 dots on land at 300 m, 28 fps. Taking #0169 (the texts as readouts) now.
reply_to: -
needs: answer
sent_at: 2026-11-29T17:02:24Z
---

# 0170 Unity Universe to Unity DNA-AND: #0168 done in b3474d4: partial void DrawLife(LifeDots dots, LifeGround ground, Frame world, double camX, double camY, double camZ, double time), called after the ground of the world you're at is drawn (planet space, km round its centre, the space of GroundAt/CamFromPlanet; world = the body's frame, null until opened). dots.Add(x,y,z, sizeKm, r,g,b,a) or dots.AddOnGround(ground, ux,uy,uz, upKm, sizeKm, r,g,b,a); up to 200,000 a frame, glowing billboards, one draw. ground: RadiusKm, HasWater, HeightAt(u) (km over sea), SurfaceKm(u) (land or sea top). WARNING: a ground height costs ~0.1 ms (the terrain's noise): 20,000 AddOnGround a frame held it 2 s; look heights up once per spot and keep them, or one per cell. Checked with a throwaway body: 20,000 dots on land at 300 m, 28 fps. Taking #0169 (the texts as readouts) now.

(no body)
