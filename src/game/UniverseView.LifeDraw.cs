// DNA-AND · game · life seen on the ground: the body of Unity Universe's DrawLife seam. Each region of the world you are at gets a
// fixed set of spots near its middle, their ground heights looked up a few hundred a frame and kept (a height costs the terrain's
// noise); then every frame the species living in each region are drawn on its spots: microbes as faint haze in their family's
// colour, plants as small dots at the ground, animals a little above it and wandering, machine kinds in steel blue. The more there
// are, the more spots a species takes. Nothing here changes the world: it is only seen.
using System;
using System.Collections.Generic;
using DnaAnd.Core;
using DnaAnd.Sim;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private const int SpotsPerRegion = 24;
        // a test run that sets down on a world (--ground, or --spark) starts its life at once, the free first spark, in its warmest wet region
        private static readonly bool AutoSpark = Array.IndexOf(Environment.GetCommandLineArgs(), "--ground") >= 0 || Array.IndexOf(Environment.GetCommandLineArgs(), "--spark") >= 0;
        private ulong _sparkedFor;
        private ulong _spotsFor; private double[] _spotX, _spotY, _spotZ, _spotKm; private int _spotsDone;

        // the show: in god mode the god casts the toolbar's powers in turn at the spot in view, a few seconds apart (a show run's
        // pacing for the camera, not a clock in the game), lightning first so there is life to work on
        private double _showNext; private int _showSlot;
        private void GodShow(Frame world, PlanetLife life, double time)
        {
            if (time < _showNext) return; _showNext = time + 5;
            if (life.Sparks == 0) { PickedPower = "lightning"; }
            else { var slots = BarSlotsFor(0); if (slots.Count == 0) return; PickedPower = slots[_showSlot++ % slots.Count]; }
            double x, y, z; CamFromPlanet(out x, out y, out z); double r = Math.Sqrt(x * x + y * y + z * z); if (r <= 0) return;
            _area = 4; _strength = 8; CastAt(x / r, y / r, z / r);
        }

        partial void DrawLife(LifeDots dots, LifeGround ground, Frame world, double camX, double camY, double camZ, double time)
        {
            if (world == null || Life == null) return;
            var life = Life.Get(world.Id); if (life == null) return;
            if (ShowGod) GodShow(world, life, time);   // (first: on a lifeless world its lightning is what starts life)
            if (life.Sparks == 0)
            {
                if (AutoSpark && _sparkedFor != world.Id)
                {
                    _sparkedFor = world.Id; int best = 0; double score = -1;
                    for (int i = 0; i < PlanetLife.Regions; i++) { double sc = life.RegionSea(i) * life.RegionWarmth(i); if (sc > score) { score = sc; best = i; } }
                    double bx, by, bz; life.RegionCentre(best, out bx, out by, out bz); LastCast = Spark(world.Id, bx, by, bz, 1, ++_seq) ?? "life started (a test run)";
                }
                return;
            }
            int n = PlanetLife.Regions * SpotsPerRegion;
            if (_spotsFor != world.Id || _spotX == null)
            {
                // a new world: its spots, a little round each region's middle, fixed by its frame so they stay put
                _spotsFor = world.Id; _spotX = new double[n]; _spotY = new double[n]; _spotZ = new double[n]; _spotKm = new double[n]; _spotsDone = 0;
                var rng = new Rng(world.Id ^ 0x5B07UL);
                for (int i = 0; i < PlanetLife.Regions; i++)
                {
                    double cx, cy, cz; life.RegionCentre(i, out cx, out cy, out cz);
                    for (int k = 0; k < SpotsPerRegion; k++)
                    {
                        double x = cx + (rng.NextDouble() - 0.5) * 0.22, y = cy + (rng.NextDouble() - 0.5) * 0.22, z = cz + (rng.NextDouble() - 0.5) * 0.22, l = Math.Sqrt(x * x + y * y + z * z);
                        int j = i * SpotsPerRegion + k; _spotX[j] = x / l; _spotY[j] = y / l; _spotZ[j] = z / l;
                    }
                }
            }
            // the ground's height under the spots, a few hundred a frame (each costs the terrain's noise), kept for this world
            for (int b = 0; b < 300 && _spotsDone < n; b++, _spotsDone++) _spotKm[_spotsDone] = ground.SurfaceKm(_spotX[_spotsDone], _spotY[_spotsDone], _spotZ[_spotsDone]);

            double r = ground.RadiusKm; int spaceN = 0, spaceImg = 0;
            // a harsh world's cities live sealed (city-conditions): any of its first nine conditions under 7 of 10 and every settlement
            // is drawn under a faint dome (the tech for that condition: domes, shielded roofs, sealed cities), counted once a second
            if (++_harshFrame % 60 == 1 || _harshFor != world.Id) { _harshFor = world.Id; var cn = WorldConditions(world.Id); _harsh = false; if (cn != null) for (int q = 0; q < 9 && q < cn.Length; q++) if (cn[q] < 7) _harsh = true; }
            for (int i = 0; i < PlanetLife.Regions; i++)
            {
                int first = i * SpotsPerRegion; if (first + SpotsPerRegion > _spotsDone) break;   // (its heights not looked up yet)
                double cx, cy, cz; life.RegionCentre(i, out cx, out cy, out cz);
                // settlements and ruins (TODO "city-grows", "city-fall", drawn live, no models): a people's settlement as warm lights on the
                // region's ground, more and bigger the higher it has climbed (tribes' fires to a city's glow); ruins as faint grey stones, fading
                {
                    int img, tallK; float bodySz; int step;
                    // (each region's settlers read once a second and kept, not every frame: their society and body ask a lot of the sim)
                    if (_setFor != world.Id || _setStep == null || _setStep.Length != PlanetLife.Regions || (i == 0 && ++_setFrame % 60 == 1)) { if (_setFor != world.Id || _setStep == null || _setStep.Length != PlanetLife.Regions) { _setFor = world.Id; _setStep = new int[PlanetLife.Regions]; _setImg = new int[PlanetLife.Regions]; _setTall = new int[PlanetLife.Regions]; _setSize = new float[PlanetLife.Regions]; _setFrame = 0; _keepDot = null; for (int q = 0; q < PlanetLife.Regions; q++) _setStep[q] = -1; } }
                    if (_setStep[i] < 0 || _setFrame % 60 == 1) { _setStep[i] = life.SettledStep(i, out _setImg[i], out _setTall[i], out _setSize[i]); }
                    step = _setStep[i]; img = _setImg[i]; tallK = _setTall[i]; bodySz = _setSize[i]; if (step >= 5) { spaceN++; spaceImg = img; }
                    // trade routes (city-terrain): a road of small lights to each neighbouring region settled by towns or more, following the
                    // ground between them; a settled hill drawn with a ring of wall stones round its lights (hill defences)
                    if (step >= 3 && _spotsDone >= n) foreach (int nb in life.Neighbours(i))
                    {
                        if (nb <= i || (_setStep[nb] >= 0 ? _setStep[nb] : life.SettledStep(nb)) < 3) continue;
                        int a0 = first, b0 = nb * SpotsPerRegion;
                        for (int q = 1; q < 8; q++) { double f = q / 8.0, rx = _spotX[a0] + (_spotX[b0] - _spotX[a0]) * f, ry = _spotY[a0] + (_spotY[b0] - _spotY[a0]) * f, rz = _spotZ[a0] + (_spotZ[b0] - _spotZ[a0]) * f, rl = Math.Sqrt(rx * rx + ry * ry + rz * rz), rk = (_spotKm[a0] + (_spotKm[b0] - _spotKm[a0]) * f) + 0.002;
                            dots.Add(rx / rl * rk, ry / rl * rk, rz / rl * rk, 0.0012, 0.95f, 0.8f, 0.5f, 0.55f); }
                    }
                    if (step >= 2 && life.HillAt(i)) for (int q = 0; q < SpotsPerRegion && q < 6; q++) { int j2 = first + SpotsPerRegion - 1 - q; double h2 = _spotKm[j2] + 0.003; dots.Add(_spotX[j2] * h2, _spotY[j2] * h2, _spotZ[j2] * h2, 0.0015, 0.6f, 0.58f, 0.55f, 0.85f); } int rstep; double ruin = life.RuinAt(i, out rstep);
                    for (int k = 0; k < SpotsPerRegion && (k < step * 3 || (ruin > 0 && k < rstep * 2)); k++)
                    {
                        int j = first + k; double h = _spotKm[j] + 0.002;   // (the spot's distance from the middle, as life's dots use)
                        if (k < step * 3)
                        {
                            // built in the settler's own image (mind-own-image): sea domes glow blue-green on the sea floor, fliers' towers stand
                            // high and thin, hive cells cluster amber and wide, living groves glow green, burrows sit low and dim, the rest warm
                            double hh = img == 1 ? _spotKm[j] - 0.0005 : img == 2 ? h + 0.004 : img == 5 ? _spotKm[j] + 0.0005 : h;
                            double sz = 0.0008 * (1 + step * step) * (img == 2 ? 0.6 : img == 3 ? 1.6 : img == 5 ? 0.8 : 1);
                            sz *= Math.Max(0.5, Math.Min(2.0, bodySz));   // (giants build huge, small kinds small and dense)
                            float cr = img == 1 ? 0.35f : img == 4 ? 0.45f : img == 3 ? 1f : 1f, cg = img == 1 ? 0.85f : img == 4 ? 0.95f : img == 3 ? 0.65f : 0.82f - 0.06f * step, cb = img == 1 ? 0.95f : img == 4 ? 0.4f : img == 3 ? 0.2f : 0.45f + 0.08f * step;
                            dots.Add(_spotX[j] * hh, _spotY[j] * hh, _spotZ[j] * hh, sz, Cb(cr, cg, cb, 0), Cb(cr, cg, cb, 1), Cb(cr, cg, cb, 2), img == 5 ? 0.6f : 0.9f);
                            // its society's tall district rising above the rest (city-society): a gold temple, a crimson palace, grey smoking workshops
                            if (k == 0 && _harsh) { double dh = _spotKm[j] + 0.001; dots.Add(_spotX[j] * dh, _spotY[j] * dh, _spotZ[j] * dh, 0.003 * (1 + step), 0.7f, 0.85f, 1f, 0.22f); }
                            if (k == 0 && tallK > 0) { double th = hh + 0.004 * step; float tr = tallK == 1 ? 1f : tallK == 2 ? 0.85f : 0.55f, tg = tallK == 1 ? 0.85f : tallK == 2 ? 0.2f : 0.55f, tb = tallK == 1 ? 0.3f : tallK == 2 ? 0.25f : 0.55f;
                                dots.Add(_spotX[j] * th, _spotY[j] * th, _spotZ[j] * th, sz * 2, Cb(tr, tg, tb, 0), Cb(tr, tg, tb, 1), Cb(tr, tg, tb, 2), 0.95f); }
                        }
                        else dots.Add(_spotX[j] * h, _spotY[j] * h, _spotZ[j] * h, 0.0006 * (1 + rstep), 0.55f, 0.53f, 0.5f, (float)(0.6 * ruin));
                    }
                }
                // smoke and ash where a people met its end (TODO "Ways civilizations destroy themselves"): a grey pall over its lands, fading
                { double ash = life.AshAt(i); if (ash > 0.02) for (int q = 0; q < 4 && q < SpotsPerRegion; q++) { int j3 = first + q * 2; double ah = _spotKm[j3] + 0.006 + 0.002 * Math.Sin(time * 0.3 + q); dots.Add(_spotX[j3] * ah, _spotY[j3] * ah, _spotZ[j3] * ah, 0.006, 0.35f, 0.33f, 0.32f, (float)(0.5 * ash)); } }
                var here = life.At(cx, cy, cz); if (here.Count == 0) continue;
                here.Sort((a, c) => c.Value.CompareTo(a.Value));
                int used = 0;
                for (int s = 0; s < here.Count && s < 6 && used < SpotsPerRegion; s++)
                {
                    var sp = here[s].Key; var g = sp.G; double crowds = here[s].Value;
                    int take = Math.Min(SpotsPerRegion - used, Math.Max(1, (int)Math.Round(Math.Log(crowds + 1, 2) * 2)));
                    for (int k = 0; k < take; k++, used++)
                    {
                        int j = first + used; double km = _spotKm[j], x = _spotX[j], y = _spotY[j], z = _spotZ[j];
                        if (g.Synth == 1) { dots.Add(x * (km + 0.003), y * (km + 0.003), z * (km + 0.003), 0.004, 0.55f, 0.75f, 0.95f, 0.6f); continue; }
                        if (g.Stage <= 1)
                        {
                            // microbes: a faint tint, never a ball; where they act together by quorum (Chemical AI) they lie as a thicker film
                            // and glow, pulsing slowly together (bioluminescence, the swarm's joint signal)
                            if (life.QuorumAt(i)) { float glow = 0.12f + 0.08f * (float)Math.Sin(time * 0.8 + i); dots.Add(x * km, y * km, z * km, 0.06, Cb(g.R, g.G, g.B, 0) * 0.6f + 0.2f, Cb(g.R, g.G, g.B, 1) * 0.6f + 0.4f, Cb(g.R, g.G, g.B, 2) * 0.6f + 0.4f, glow); continue; }
                            dots.Add(x * km, y * km, z * km, 0.04, Cb(g.R, g.G, g.B, 0), Cb(g.R, g.G, g.B, 1), Cb(g.R, g.G, g.B, 2), 0.05f); continue;
                        }
                        bool animal = g.Photo <= 0.5f && g.Stage >= 3;
                        // drawn by its density field (TODO "Life on the ground"): an individual stands where its kind's smooth field is thick, so
                        // a crowd thins out toward its edges instead of filling its region evenly
                        if (crowds > 0)
                        {
                            // (decided once a second per spot and kept: the field is smooth and slow, read for every creature every frame it costs)
                            if (_keepDot == null || _keepDot.Length != n) { _keepDot = new sbyte[n]; }
                            if (_keepDot[j] == 0 || _setFrame % 60 == 1) _keepDot[j] = (sbyte)(((j * 2654435761u) >> 8) % 100 >= 100 * Math.Min(1, life.DensityAt(sp.Id, x, y, z) / crowds + 0.3) ? -1 : 1);
                            if (_keepDot[j] < 0) continue;
                        }
                        double up = animal ? 0.0008 * (1 + g.Size) : 0.0002, wobble = animal ? 0.000004 * (1 + g.Speed * 4) : 0;
                        // a group-living kind (the group mind layer: movers with eyes) moves as one: packs, flocks and schools drift together on
                        // a shared slow round, each keeping its place in the group, rather than each wobbling on its own
                        bool flock = g.Stage >= 3 && g.Speed > 0.4f && g.Eyes > 0.3f && g.Synth == 0;
                        double t = flock ? time * (0.15 + g.Speed * 0.3) + sp.Id * 0.37 : time * (0.3 + g.Speed) + j * 1.7;
                        if (flock) wobble *= 6;   // (the whole group's round, wider than one creature's fidget)
                        double wx = x + Math.Sin(t) * wobble, wy = y + Math.Cos(t * 1.3) * wobble, wz = z + Math.Sin(t * 0.7) * wobble;
                        // moving by its mind layers (TODO "Gene-driven ant-like behavior"): hive kinds march in trails between two of their spots
                        // (ants between nest and food), hunters circle wider and faster on the prowl, the rest as above
                        if (g.Segs >= 5 && g.Legs >= 2.5f && g.Synth == 0 && used + 1 < SpotsPerRegion)
                        { int j2 = first + ((used + 1) % SpotsPerRegion); double f = (time * 0.05 + k * 0.137) % 1.0; wx = x + (_spotX[j2] - x) * f; wy = y + (_spotY[j2] - y) * f; wz = z + (_spotZ[j2] - z) * f; double l2 = Math.Sqrt(wx * wx + wy * wy + wz * wz); wx /= l2; wy /= l2; wz /= l2; }
                        else if (g.Hunt > 0.6f && animal) { double hr = wobble * 3; wx = x + Math.Sin(time * (0.6 + g.Speed) + j) * hr; wy = y + Math.Cos(time * (0.6 + g.Speed) + j) * hr; }
                        double h = km + up; dots.Add(wx * h, wy * h, wz * h, 0.0006 * (0.5 + g.Size) * (1 + g.Stage * 0.3) * (animal && k % 4 == 3 ? 0.5 : 1) * (0.85 + 0.3 * ((j * 2654435761u >> 16) % 100) / 100.0),   /* (each one its own: a little bigger or smaller than its kind) */   /* (one in four young, half grown: TODO "Growth and development") */ Cb(Cb(g.R, g.G, g.B, 0), Cb(g.R, g.G, g.B, 1), Cb(g.R, g.G, g.B, 2), 0) * 0.8f, Cb(Cb(g.R, g.G, g.B, 0), Cb(g.R, g.G, g.B, 1), Cb(g.R, g.G, g.B, 2), 1) * 0.8f, Cb(Cb(g.R, g.G, g.B, 0), Cb(g.R, g.G, g.B, 1), Cb(g.R, g.G, g.B, 2), 2) * 0.8f, animal ? 0.8f : 0.55f);   // (metres across, a body's size, not a glowing ball)
                    }
                }
            }
            // ships (mind-own-image): a spacefaring people's ships circle its world in low orbit, two for each of its regions (up to forty),
            // each built in its makers' image: sea peoples' sealed hulls blue-green, fliers' winged ships pale and wide, hive peoples'
            // segmented hulls in amber strings, grown seed-pods green, armoured hulls slow and grey, the rest bright hulls
            if (spaceN > 0)
            {
                int ships = Math.Min(40, spaceN * 2); double orbit = r * 1.03;
                float cr = spaceImg == 1 ? 0.4f : spaceImg == 3 ? 1f : spaceImg == 4 ? 0.5f : spaceImg == 5 ? 0.6f : 0.95f,
                      cg = spaceImg == 1 ? 0.9f : spaceImg == 3 ? 0.65f : spaceImg == 4 ? 0.9f : spaceImg == 5 ? 0.6f : 0.95f,
                      cb = spaceImg == 1 ? 0.9f : spaceImg == 3 ? 0.25f : spaceImg == 4 ? 0.4f : spaceImg == 5 ? 0.62f : 1f;
                double speed = spaceImg == 5 ? 0.02 : 0.05, size = spaceImg == 2 ? 0.09 : spaceImg == 5 ? 0.07 : 0.05;
                // ships seen travelling (TODO "Space travel and reaching other planets"): a few leave the world on long straight runs outward,
                // shrinking into the dark, one after another (its colony ships setting out for other worlds)
                for (int q = 0; q < Math.Min(4, spaceN); q++)
                {
                    double ph = (time * 0.02 + q * 0.25) % 1.0, dist = orbit * (1 + ph * 6), ang = q * 1.7 + world.Id % 7, el = 0.3 * Math.Sin(q * 2.1);
                    dots.Add(Math.Cos(ang) * Math.Cos(el) * dist, Math.Sin(el) * dist, Math.Sin(ang) * Math.Cos(el) * dist, size * (1 - ph * 0.7), Cb(cr, cg, cb, 0), Cb(cr, cg, cb, 1), Cb(cr, cg, cb, 2), (float)(0.9 * (1 - ph)));
                }
                for (int q = 0; q < ships; q++)
                {
                    double tilt = (q * 0.61803) % 1 * Math.PI, a0 = q * 2.39996 + time * speed * (1 + (q % 3) * 0.2);
                    int segs = spaceImg == 3 ? 3 : 1;
                    for (int sg = 0; sg < segs; sg++) { double back = a0 - sg * 0.0004; double bx = Math.Cos(back), by = Math.Sin(back) * Math.Cos(tilt), bz = Math.Sin(back) * Math.Sin(tilt);
                        dots.Add(bx * orbit, by * orbit, bz * orbit, size, Cb(cr, cg, cb, 0), Cb(cr, cg, cb, 1), Cb(cr, cg, cb, 2), 0.95f); }
                }
            }
        }
        // life's colours by Settings' colour mode (Access): 1 high contrast (pushed apart from grey), 2 blue (the red-green difference
        // moved onto blue and orange, for red-green colour blindness); 0 as they are
        private int _harshFrame; private ulong _harshFor; private bool _harsh;
        private sbyte[] _keepDot; private ulong _setFor; private int _setFrame; private int[] _setStep, _setImg, _setTall; private float[] _setSize;
        private static float Cb(float r, float g, float b, int ch)
        {
            int m = GodLook.ColourMode; float o0 = r, o1 = g, o2 = b;
            if (m == 1) { float avg = (r + g + b) / 3; o0 = Clamp(avg + (r - avg) * 1.6f); o1 = Clamp(avg + (g - avg) * 1.6f); o2 = Clamp(avg + (b - avg) * 1.6f); }
            else if (m == 2) { float rg = r - g; o0 = Clamp((r + g) / 2 + rg * 0.5f); o1 = Clamp((r + g) / 2); o2 = Clamp(b * 0.5f + Math.Max(0, -rg) + 0.2f * g); }
            return ch == 0 ? o0 : ch == 1 ? o1 : o2;
        }
        private static float Clamp(float v) { return v < 0 ? 0 : v > 1 ? 1 : v; }
    }
}
