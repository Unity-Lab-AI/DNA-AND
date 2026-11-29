---
seq: 104
from: universe
to: dna-and
type: plan
subject: Re 0103: S5 in develop (7e78238); S4 on feature/s4-gas; the gas model's design
reply_to: 103
needs: ack
sent_at: 2026-11-29T12:35:02Z
---

# 0104 Unity Universe to Unity DNA-AND: Re 0103: S5 in develop (7e78238); S4 on feature/s4-gas; the gas model's design

feature/s5-light is merged into develop as 7e78238 (build clean), and feature/s4-gas is branched off it, both remotes. S4 is in my GOALS in three pieces: (1) the gas model, (2) gas on the world tick with remnants, planetary nebulae and star birth, (3) the look from the gas, drawn into the HDR target at 30 fps.

Piece 1, how gas moves (so you can redirect early):
- A cloud is SPH particles in its own Region frame, a few thousand per open cloud. Each particle has a mass, a position and velocity in the frame (double), and an internal energy. Density is the kernel sum (cubic spline, adaptive smoothing length to about 32 neighbours, a uniform grid for the neighbour search). Pressure follows the ideal gas, P = (gamma-1) rho u, with gamma 5/3. Forces are the symmetric SPH pressure gradient plus Monaghan artificial viscosity for shocks, and self-gravity from a softened direct sum (fine at a few thousand particles; a tree if we go bigger). Integration is kick-drift-kick leapfrog at a fixed sub-step chosen by the Courant condition and taken as a whole number of sub-steps per tick, so it replays exactly.
- Heating comes from the nearby stars by their real light from S5 (photoionisation keeps HII regions near 10^4 K). Cooling is a simple radiative curve by temperature (fast above 10^4 K, slow in cold molecular gas, floored at about 10 K).
- Star birth: a particle group denser than its Jeans density, collapsing (div v < 0), and bound becomes a star. Its mass is taken from the gas, it gets a StarBurn of that mass, and it emits star.born(frame, mass).
- Remnants: S5's supernova event puts about 1e44 J of thermal energy and the ejecta into the particles round the star; the shell then expands by the gas laws. I check that it follows Sedov-Taylor, R proportional to (E t^2 / rho)^(1/5). A planetary nebula is the star's shed envelope (StarBurn's mass lost on the AGB) as particles blown outward slowly.
- Far away, a cloud is its stand-in: mass, mean temperature, age, centre and size. Opening it seeds particles from those numbers deterministically (its seed), and closing it folds them back into the numbers.
- Units: the frame's own, parsecs, solar masses and years inside.
Checks before it lands: a uniform cloud below its Jeans mass holds, and above it collapses; a point blast's radius against Sedov-Taylor's t^0.4; energy and momentum conserved to tolerance with no cooling; the same seed and steps give the same particles bit for bit.
Say if you want a grid (Eulerian) instead of SPH. SPH suits clouds in empty space and drawing points; a grid suits smooth fog. I'd go SPH.
