// DNA-AND · simulation · one planet's life, all of it: a planet starts dead. A lightning strike (or the spark of life)
// at a spot makes the first cells there, and every strike starts its own family tree. Life then spreads region by region
// across the seas and land, breeds with mutation into new species, and the ones that fit each place win.
// What you see up close is drawn from this: the species of that spot, from that planet's own history.
using System;
using System.Collections.Generic;
using DnaAnd.Core;

namespace DnaAnd.Sim
{
    internal sealed class Species
    {
        public int Id, Parent, Root;            // Root: which spark of life it comes from
        public Genome G; public double Born;    // years since the planet's first spark
        public double Total;                    // how many there are on the whole planet (in crowds)
        public bool Extinct;
        public double Spoke = -1;               // when its line first reached communication (years), or -1
        public int Steps;                       // how many new species its line has made since it reached its stage: its advancement
    }

    internal sealed class PlanetLife : IWorldLife
    {
        public const int Regions = PlanetRegions.Count;           // the 100 rule: 100 regions spread evenly over the planet (the engine's, PlanetRegions)
        /// <summary>The planet's regions, which life lives in: the engine's ground, measured once for this world.</summary>
        public readonly PlanetRegions Grid;
        public readonly Dictionary<int, Species> All = new Dictionary<int, Species>();   // the living species
        /// <summary>The lineage store: every species that died out, kept with its parent and its genome, so the tree of life,
        /// the wiki and the Genebank never lose it (docs/LIFE-MODEL.md 5).</summary>
        public readonly Dictionary<int, Species> Extinct = new Dictionary<int, Species>();
        /// <summary>Where this planet's life reports to the game (docs/COMMANDS-AND-EVENTS.md 3): set when the planet runs on the one
        /// world, null otherwise. Events go out for the world tick in <see cref="EventTick"/> under the planet's own frame.</summary>
        public WorldEvents Events { get; set; } public ulong Frame { get; set; } public long EventTick { get; set; }
        // the ids of a region's species in a fixed order, so sums over them come out the same on every machine and every replay
        private static List<int> Sorted(Dictionary<int, double> cell) { var l = new List<int>(cell.Keys); l.Sort(); return l; }
        private double _maxLand = -1;
        private bool Mountains(int a, int b)
        {
            if (Grid == null || Grid.Land == null) return false;
            if (_maxLand < 0) { _maxLand = 0; foreach (double v in Grid.Land) _maxLand = Math.Max(_maxLand, v); }
            return _maxLand > 0 && Math.Abs(Grid.Land[a] - Grid.Land[b]) > 0.35 * _maxLand;
        }
        /// <summary>A hill region (city-terrain: hills get defences): its ground among the top two fifths of the world's heights.</summary>
        /// <summary>Microbes there acting together by quorum (more than 50 crowds of cells): films, glowing, joint attacks (drawn so).</summary>
        public bool QuorumAt(int i) { return _quorum != null && i >= 0 && i < _quorum.Length && _quorum[i]; }
        public bool HillAt(int i) { if (Grid == null || Grid.Land == null || i < 0 || i >= Grid.Land.Length) return false; if (_maxLand < 0) { _maxLand = 0; foreach (double v in Grid.Land) _maxLand = Math.Max(_maxLand, v); } return _maxLand > 0 && Grid.Land[i] > 0.6 * _maxLand; }
        /// <summary>Trade routes (city-terrain): roads between neighbouring regions both settled by towns or more, and hill forts: settled
        /// hill regions walled for defence. Counted for the Census.</summary>
        public void Roads(out int routes, out int forts)
        {
            routes = 0; forts = 0;
            for (int i = 0; i < _cells.Length; i++) { int si = SettledStep(i); if (si >= 2 && HillAt(i)) forts++; if (si < 3) continue; foreach (int j in Near[i]) if (j > i && SettledStep(j) >= 3) routes++; }
        }
        private bool cell2Has(int region, int id) { return region >= 0 && region < _cells.Length && _cells[region].ContainsKey(id); }
        private static List<int> Sorted(IEnumerable<int> keys) { var l = new List<int>(keys); l.Sort(); return l; }
        public int Climbs;                                         // how many lineages have climbed a step
        public int EverLived { get { return _nextId - 1; } }
        public double Years;                                       // since the first spark
        public int Sparks;                                         // how many times life has been started
        /// <summary>The god's Souls on this planet. Living things give them off; powers spend them.</summary>
        public double Souls;
        /// <summary>How much of the star's harmful radiation reaches the ground (0 to 1), set from the planet's magnetic shield. Water shields sea life.</summary>
        public double Radiation = 0.25;
        /// <summary>A burst of extra radiation at the ground (times the background): new kinds' strands copied with more mistakes.</summary>
        public double Burst;
        /// <summary>Set from the planet's air: how much warmer or colder the world is than Earth's 15 °C, and the oxygen in the air.</summary>
        public double WarmerK, Oxygen = 0.21;
        /// <summary>The regions' weather, set by the planet's weather each step: rain (1 = average) and ice cover (0 to 1).</summary>
        public PlanetWeather Weather;
        /// <summary>The world's regions (for smooth fields over them).</summary>
        public PlanetRegions RegionMap;
        // where each kind lives as a smooth wavelet field over the world (TODO "Life on the ground: where each species lives (population
        // density) as wavelet fields per planet"): its crowds by region, made smooth by the weather's own CDF 9/7 field, remade when the
        // life's cover changes (CoverVersion)
        private readonly Dictionary<int, WeatherField> _density = new Dictionary<int, WeatherField>(); private int _densityAt = -1;
        /// <summary>How many crowds of a kind live at a spot (a unit direction), read from its smooth field; 0 where it isn't.</summary>
        public double DensityAt(int species, double x, double y, double z)
        {
            if (RegionMap == null) { lock (Gate) { double n; return _cells[RegionAt(x, y, z)].TryGetValue(species, out n) ? n : 0; } }
            lock (Gate)
            {
                if (_densityAt != CoverVersion) { _density.Clear(); _densityAt = CoverVersion; }
                WeatherField f;
                if (!_density.TryGetValue(species, out f)) { var per = new double[_cells.Length]; for (int i = 0; i < per.Length; i++) { double n; _cells[i].TryGetValue(species, out n); per[i] = n; } _density[species] = f = WeatherField.From(RegionMap, per); }
                return Math.Max(0, f.At(x, y, z));
            }
        }
        public double RegionY(int i) { return PY[i]; }
        public int[] Neighbours(int i) { return Near[i]; }
        public void RegionCentre(int i, out double x, out double y, out double z) { Centre(i, out x, out y, out z); }
        /// <summary>Plant-like life in a region (crowds).</summary>
        /// <summary>How much of the ground at a spot its life covers (0 to 1) and in what colour: the colour of what lives there, mixed by
        /// how many there are, never green by default (the creator: "if plant like life what ever color ofr needs it needs it s posible for
        /// life to encompass a planet and change its color like plant life does on earth but that goes for all types of similar life").
        /// What lives fixed on the ground and spreads over it covers it (plant-like, mats, fungus-like, crusts: whatever feeds where it
        /// stands); a few crowds tint it, a hundred cover it whole. Machine kinds cover in their own colour too.</summary>
        /// <summary>The surface temperature of this world's star (kelvin); the Sun's until the engine says (the creator: "yeah make sure stars light is a factor").</summary>
        public double StarK = 5772;
        /// <summary>Light-eating life drifts toward the colour its star's light makes best: under a cool red star dark, almost black, to
        /// catch every bit of weak red light; under a hot blue-white star pale, reflecting what it cannot use; under a sun-like star the
        /// genes choose (never green by default).</summary>
        private void StarColour(ref Genome g)
        {
            if (g.Photo <= 0.5f) return;
            float tr, tg, tb, pull;
            if (StarK < 4000) { tr = 0.12f; tg = 0.07f; tb = 0.12f; pull = 0.35f; }
            else if (StarK > 7500) { tr = 0.85f; tg = 0.85f; tb = 0.9f; pull = 0.3f; }
            else return;
            g.R += (tr - g.R) * pull; g.G += (tg - g.G) * pull; g.B += (tb - g.B) * pull;
        }

        public float CoverAt(double x, double y, double z, out float r, out float g, out float b)
        {
            r = g = b = 0; if (Sparks == 0) return 0;
            double w = 0, sr = 0, sg = 0, sb = 0;
            lock (Gate)
                foreach (var kv in _cells[RegionAt(x, y, z)])
                {
                    var sp = All[kv.Key]; double k = kv.Value * Math.Max(0.1, 1 - sp.G.Speed) * (0.3 + sp.G.Photo + sp.G.Branch * 0.5);   // (what stays put and spreads covers most)
                    sr += sp.G.R * k; sg += sp.G.G * k; sb += sp.G.B * k; w += k;
                }
            if (w <= 0) return 0;
            r = (float)(sr / w); g = (float)(sg / w); b = (float)(sb / w);
            return (float)Math.Min(1, Math.Log10(1 + w) / 2);                                   // (1 crowd tints a little, about a hundred cover the ground)
        }

        public double RegionProducers(int i) { double p = 0; var c = _cells[i]; foreach (int id in Sorted(c)) if (All[id].G.Photo > 0.5f) p += c[id]; return p; }
        /// <summary>The surface (soil, river mud), set by the planet each step.</summary>
        public PlanetSurface Surface;
        public double RegionWarmth(int i) { return _warm[i]; }
        public double RegionSea(int i) { return _wet[i]; }
        /// <summary>Plant-like life and early microbes on the whole planet (crowds), for the air.</summary>
        public double Producers, Microbes;
        /// <summary>How much life (not machines) there is on the planet, in crowds, as of the last step.</summary>
        public double LifeCrowds { get; private set; }
        public const double LightningCost = 4;                     // Lightning is tier 4: tier x area (one strike) x strength (1)
        /// <summary>Living things give off Souls slowly: this many a year for every crowd of life (a starting value, to be balanced).</summary>
        public const double SoulsPerCrowdYear = 5e-11;
        private readonly Dictionary<int, double>[] _cells = new Dictionary<int, double>[Regions];   // species -> crowds, per region
        private readonly double[] _warm, _wet, _light;                 // (the regions' own, from Grid)
        private static readonly double[] PX = PlanetRegions.PX, PY = PlanetRegions.PY, PZ = PlanetRegions.PZ;
        private static readonly int[][] Near = PlanetRegions.Near;     // each region's six nearest neighbours

        private readonly Rng _rng;
        private int _nextId = 1;
        public int Alive { get; private set; }
        /// <summary>Recovery after a mass extinction (TODO "extinct-recovery"): the most kinds alive the world has had lately, fading toward
        /// today's; while far fewer live than that, the survivors spread into the emptied world faster (up to three times).</summary>
        private double _peakAlive;
        public double Recovery { get { return Alive <= 0 || _peakAlive < 4 || Alive >= _peakAlive * 0.5 ? 1 : Math.Min(3, _peakAlive / Alive * 0.5 + 0.5); } }
        /// <summary>Each step of life's ladder as the stage it is among the game's 100 (content/game/stages.dnat): self-copying molecules,
        /// the first common ancestor, many-celled life, nerves, backbone beginnings (the first brains), big brains, language.</summary>
        public static readonly int[] GameStage = { 9, 11, 31, 38, 46, 85, 89 };
        private int _topGame;
        /// <summary>A kind's stage on the game's 100 (docs/wiki/stages-of-life.md): between its code stage's number and the next, by the steps its
        /// line has taken toward the next climb; a speaking people from 89 by its ages (two a step) and its travel (to 100).</summary>
        public int GameStageOf(Species s)
        {
            int st = Math.Max(0, Math.Min(GameStage.Length - 1, s.G.Stage));
            if (s.Spoke >= 0) return Math.Min(100, GameStage[GameStage.Length - 1] + CivStep(s) * 2 + TravelStep(s) / 10);
            int a = GameStage[st], b = st + 1 < GameStage.Length ? GameStage[st + 1] : 100;
            double frac = StageSteps[st] > 0 ? Math.Min(1, Math.Max(0, s.Steps) / (double)StageSteps[st]) : 0;
            return Math.Min(b - 1, a + (int)((b - a) * frac));
        }
        public static readonly string[] StageNames = { "replicators (virus-like)", "single cells", "many-celled life", "nerves", "brains", "big-brained hunters", "communication" };
        /// <summary>The highest stage any living species has reached on the planet.</summary>
        public int TopStage { get; private set; }
        private const double Room = 200;          // how many crowds of life a region can hold
        private const int MaxPerRegion = 100;     // the 100 rule: up to 100 species groups in a region, each standing for many close real species
        // No stage clock (LAW 17, DESIGN 775: "By advancement only"): a line climbs to the next stage only by advancing, when it has
        // made this many new species since it reached its own stage, never because time passed. Starting values, to be balanced.
        //                                     replicators  cells  many-celled  nerves  brains  big-brained  communication
        /// <summary>Cells take a nucleus halfway up their climb (the creator: "when u start u just have viruses that evolve cells and nucleuses
        /// and all the way up the chain of life"): a single-celled line is plain cells for its first half, cells with a nucleus after,
        /// and only those climb to many-celled life (its climb needs all its steps).</summary>
        public const int NucleusAt = 20;
        public static bool HasNucleus(Species s) { return s.G.Stage >= 2 || (s.G.Stage == 1 && s.Steps >= NucleusAt); }
        // the first steps of their own (TODO "RNA gives way to DNA", "protocells", "chromosomes"): replicators start as bare copying RNA
        // strands, gather in bubbles (protocells) at their 4th step, and hand their code to DNA read into proteins at their 8th; cells
        // join their genes into chromosomes at their 10th step, before the nucleus (NucleusAt)
        public const int ProtocellAt = 4, DnaAt = 8, ChromosomesAt = 10;
        public static string StageOf(Species s)
        {
            if (s.G.Synth == 0 && s.G.Stage == 0) return s.Steps < ProtocellAt ? "RNA world: bare copying strands" : s.Steps < DnaAt ? "protocells: copying strands in bubbles" : "replicators of DNA and proteins (virus-like)";
            if (s.G.Synth == 0 && s.G.Stage == 1 && s.Steps >= ChromosomesAt && s.Steps < NucleusAt) return "single cells with chromosomes";
            return s.G.Stage == 1 && s.Steps >= NucleusAt ? "cells with a nucleus" : StageNames[Math.Max(0, Math.Min(StageNames.Length - 1, s.G.Stage))];
        }
        public static readonly int[] StageSteps = { 12,          40,    16,          16,     30,     10,          0 };
        /// <summary>After communication, an intelligent species goes step by step: it lives wild on the land, then forms tribes,
        /// then villages, towns and cities, then goes into space. Each step comes with its line's own advancing (new species made
        /// since it began to speak), never with time.</summary>
        public static readonly string[] CivSteps = { "living wild on the land", "tribes", "villages", "towns", "cities", "into space" };
        public const int StepsPerCivStep = 4;
        /// <summary>A spacefaring kind's step on the 100-step travel ladder (content/game/travel.dnat): 0 until it reaches space, then one
        /// more for every step of its line after that (helped by the god's miracles as every step is), up to 100.</summary>
        /// <summary>How deep a thinking kind can mine (km), by how far it has climbed (TODO "deposit-depth: deeper deposits need better
        /// mining tech; placers and surface ores come first"): wild life none, tribes the surface (placers, 10 m), villages 50 m, towns
        /// 200 m, cities 1 km, in space 3 km and more with each step of the travel ladder.</summary>
        public double MiningKm(Species s) { if (s.Spoke < 0) return 0; int c = CivStep(s); return c == 0 ? 0 : c == 1 ? 0.01 : c == 2 ? 0.05 : c == 3 ? 0.2 : c == 4 ? 1 : 3 + TravelStep(s) * 0.1; }
        /// <summary>One step of mining (TODO "field-deplete"): in every region where thinking life lives and digs, it works the deposits
        /// there (Unity Universe's PlanetWeather.Mine), the deeper its reach and the bigger its crowds the faster; where a region's deposits
        /// are worked out its miners move on, a share of each going to the region where its kind is strongest. Returns the share of the
        /// worked regions with deposits still left (1: none worked yet; 0: all worked out), for how much the mines bring up.</summary>
        public double MineStep()
        {
            if (Weather == null || RegionMap == null) return 1;
            double left = 0; int worked = 0;
            lock (Gate)
                for (int i = 0; i < _cells.Length; i++)
                {
                    double crowd = 0, reach = 0;
                    foreach (var kv in _cells[i]) { var sp = All[kv.Key]; double r = MiningKm(sp); if (r > 0) { crowd += kv.Value; reach = Math.Max(reach, r); } }
                    if (crowd <= 0) continue;
                    double x, y, z; Centre(i, out x, out y, out z);
                    Weather.Mine(RegionMap, x, y, z, 0.02, 0.0004 * Math.Min(10, 1 + Math.Log10(1 + reach * 100)) * Math.Min(1, crowd / Room));
                    double m = Weather.Mined != null ? Weather.Mined[i] : 0; left += 1 - m; worked++;
                    if (m < 1) continue;
                    // worked out: its miners move on (5% a step) to where their kind is strongest elsewhere
                    foreach (int id in new List<int>(_cells[i].Keys))
                    {
                        if (MiningKm(All[id]) <= 0) continue;
                        int best = -1; double most = 0;
                        for (int j = 0; j < _cells.Length; j++) { if (j == i || (Weather.Mined != null && Weather.Mined[j] >= 1)) continue; double n; if (_cells[j].TryGetValue(id, out n) && n > most) { most = n; best = j; } }
                        if (best < 0) foreach (int j in Near[i]) if (Weather.Mined == null || Weather.Mined[j] < 1) { best = j; break; }
                        if (best < 0) continue;
                        double go = _cells[i][id] * 0.05; _cells[i][id] -= go; double had; _cells[best].TryGetValue(id, out had); _cells[best][id] = had + go;
                    }
                }
            return worked == 0 ? 1 : left / worked;
        }
        /// <summary>How big a thinking kind's power is on the Kardashev scale (TODO "tech-kardashev"), from its place on the 100-step travel
        /// ladder (content/game/travel.dnat): under 1 before space, Type I (its world's power) from the first steps out, Type II (its star's:
        /// star-lifting, Dyson swarms and spheres) from step 39, Type III (its galaxy's) from step 75, the galaxy settled; 0 for wild life.</summary>
        public double Kardashev(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1) return 0; int ts = TravelStep(s), c = CivStep(s);
            if (ts <= 0) return 0.2 + 0.15 * c;                                     // (tribes 0.35 ... cities 0.8)
            if (ts < 39) return 1 + (ts - 1) / 38.0;
            if (ts < 75) return 2 + (ts - 39) / 36.0;
            return 3;
        }
        /// <summary>The ways of getting about in their invented order (content/game/transport.dnat): walking, pack animals and riding, carts,
        /// ships, railways, cars, aeroplanes and jets, then rockets (the creator: "dont forget animal hubandry trains cars and ariplanes then
        /// spaceships").</summary>
        public static readonly List<string> Transport = new List<string>();
        /// <summary>The 100 kinds of society (content/game/society.dnat), by their group (how they're ruled, trade, live together, believe,
        /// keep order), each group in its historical order.</summary>
        public static readonly Dictionary<string, List<string>> Society = new Dictionary<string, List<string>>();
        /// <summary>The 100 tech branches in their 10 families (content/game/tech.dnat), each family in order: each needs the one before it.</summary>
        public static readonly Dictionary<string, List<string>> TechTree = new Dictionary<string, List<string>>();
        /// <summary>The 100 customs and the 100 ways of speaking and writing (content/game/customs.dnat, languages.dnat), in their order.</summary>
        public static readonly List<string> Customs = new List<string>(), Writing = new List<string>();
        /// <summary>The 100 governments (content/game/governments.dnat) in their historical order.</summary>
        public static readonly List<string> Governments = new List<string>();
        /// <summary>The 100 harvest steps, one per age (content/game/ages.dnat "harvest:"), and which are the big jumps ("jump: yes").</summary>
        /// <summary>Every station, ship and megastructure kind of content/space-tech.dnat: (kind, name), habitats and ships then megastructures.</summary>
        public static readonly List<string[]> SpaceTech = new List<string[]>();
        /// <summary>What this world's peoples have built in space (TODO "tech-ladder": each built thing kept as an object of its own; "tech-seed"):
        /// each kind of station, ship and megastructure by name with how many stand. Ships and stations open along the travel ladder's first
        /// 60 steps in their order, megastructures from step 39 (Type II) to 100; each opened kind is built once, then more as the people
        /// grows. Kept in the save.</summary>
        public readonly SortedDictionary<string, int> Built = new SortedDictionary<string, int>();
        private void BuildInSpace(double years)
        {
            if (SpaceTech.Count == 0 || years <= 0) return; int ts = 0; double crowds = 0;
            foreach (var sp in All.Values) if (sp.G.Synth == 0 && sp.Spoke >= 0) { int t = TravelStep(sp); if (t > ts) { ts = t; crowds = sp.Total; } }
            if (ts <= 0) return;
            int small = 0, mega = 0; foreach (var e in SpaceTech) if (e[0] == "mega") mega++; else small++;
            int si = 0, mi = 0;
            foreach (var e in SpaceTech)
            {
                bool isMega = e[0] == "mega"; int idx = isMega ? mi++ : si++;
                int opens = isMega ? 39 + (int)(61.0 * idx / Math.Max(1, mega)) : 1 + (int)(59.0 * idx / Math.Max(1, small));
                if (ts < opens) continue;
                int had; Built.TryGetValue(e[1], out had);
                int want = isMega ? 1 + (ts - opens) / 20 : 1 + (int)Math.Min(1000, Math.Log10(1 + crowds) * (ts - opens + 1));
                if (want > had && _rng.NextDouble() < 1 - Math.Exp(-years / 500.0)) { Built[e[1]] = had + 1; if (had == 0) LastEnding = "First " + e[1].ToLowerInvariant() + " built in space here"; }
            }
        }
        public static readonly List<string> HarvestSteps = new List<string>(); public static readonly List<bool> HarvestJumps = new List<bool>();
        /// <summary>A thinking people's harvest step (0-99) by how far it has climbed, as its other ladders are (TODO "Endgame": the 100 harvest
        /// steps, one per age); -1 for wild life.</summary>
        public int HarvestStepOf(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1 || HarvestSteps.Count == 0) return -1;
            int into = (CivSteps.Length - 1) * StepsPerCivStep; double p = Math.Min(1, (Math.Max(0, s.Steps) + TravelStep(s) * 0.6) / Math.Max(1, into + 40));
            return Math.Max(0, Math.Min(HarvestSteps.Count - 1, (int)Math.Ceiling(HarvestSteps.Count * p) - 1));
        }
        /// <summary>How hard a people harvests life at its step: a little more each age, and a quarter more again for each big jump behind it.</summary>
        public static double HarvestWeight(int step)
        {
            if (step < 0) return 1; double w = 1 + step / 50.0; for (int q = 0; q <= step && q < HarvestJumps.Count; q++) if (HarvestJumps[q]) w *= 1.25; return w;
        }
        /// <summary>The 100 kinds of conflict (content/game/wars.dnat), raids and feuds first; and the last war fought on this world, told.</summary>
        public static readonly List<string> Wars = new List<string>();
        /// <summary>The 100 tamed kinds of content/game/domesticated.dnat (dog, sheep, goat...), for naming what a people keeps.</summary>
        public static readonly List<string> Tamed = new List<string>();
        /// <summary>The 100-step grouping ladder (content/game/groups.dnat, the wiki's groups-and-flocking): lone individual ... universe-spanning life.</summary>
        public static readonly List<string> GroupSteps = new List<string>();
        /// <summary>Where a kind stands on the grouping ladder (TODO "All things flock together"): each kind its own path: the lone (1-10) by how far
        /// it has climbed, the group-living (11-20), the hives (21-30), the thinking through their ages (31-60) and up the travel ladder (61-100).</summary>
        public int GroupStep(Species s)
        {
            var g = s.G; if (g.Synth == 1) return 0;
            if (s.Spoke >= 0) { int t = TravelStep(s); return t > 0 ? Math.Min(100, 61 + (int)(t * 0.39)) : Math.Min(60, 31 + CivStep(s) * 6); }
            if (g.Stage >= 3 && g.Segs >= 5 && g.Legs >= 2.5f) return 21 + Math.Min(9, g.Stage + (int)(g.Head * 4));
            if (g.Stage >= 3 && g.Speed > 0.4f && g.Eyes > 0.3f) return 11 + Math.Min(9, g.Stage + (int)(g.Head * 4));
            return 1 + Math.Min(9, g.Stage * 2);
        }
        public string GroupStepName(Species s) { int k = GroupStep(s); return k <= 0 ? null : k <= GroupSteps.Count ? "step " + k + ", " + GroupSteps[k - 1].ToLowerInvariant() : "step " + k; }
        /// <summary>Kinds kept by a thinking people (TODO "Mixed-species groups and subjugation": "one species can subjegate another in ever way
        /// possible"): herds, mounts, workers and slaves, by the kept kind's id; each named after a tamed kind of the list by its body.</summary>
        public readonly Dictionary<int, string> Kept = new Dictionary<int, string>();
        /// <summary>content/cities.dnat by kind: settlement sizes, layouts, districts, infrastructure and building materials, each in its order.</summary>
        public static readonly Dictionary<string, List<string>> City = new Dictionary<string, List<string>>();
        /// <summary>A thinking people's greatest settlement (TODO "city-grows", "city-age", "city-society"): its size by how far it has climbed
        /// (camp, hamlet, village ... metropolis, ecumenopolis, arcology), its layout its own, its materials and infrastructure by its age, and
        /// its districts those its age has opened, its society raising some above the rest (temples where the divine rules, a palace where
        /// kings do, factories where its trade is industrial).</summary>
        /// <summary>How a people's body shapes what it makes (its cities, clothing, tools and ships, LAW 14): read from its genes.</summary>
        public static string OwnImage(Genome g)
        {
            if (g.Fins > 0.6f && g.Legs < 0.5f) return "being of the sea, it builds in domes and grown reefs on the sea floor, its tools worked by fins and mouths, its ships sealed water-filled hulls";
            if (g.Wings > 0.6f) return "being fliers, it builds towers and cliff roosts with doors high up and no stairs, its tools light, its ships winged and open to the wind";
            if (g.Segs >= 5 && g.Legs >= 2.5f) return "being many-legged and segmented, it builds hive cities of joined cells, its tools held by many limbs at once, its ships segmented hulls";
            if (g.Branch > 0.5f && g.Photo > 0.5f) return "being plant-like, it grows its cities as living groves turned to the light, its tools grown not made, its ships seed-pods";
            if (g.Armour > 0.6f && g.Speed < 0.3f) return "being slow and shelled, it builds low thick-walled burrows into the ground, its tools heavy, its ships armoured and slow";
            if (g.Upright > 0.6f) return "being upright on two legs, it builds walls and roofs at its own height with stairs and hands' work, its ships hulls with seats";
            return "built to its own body: doors and roads sized to its " + (g.Legs >= 1.5f ? "four-footed gait" : "stride") + ", its tools to its " + (g.Head > 0.6f ? "big-headed reach" : "grip");
        }
        public string SettlementOf(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1 || City.Count == 0) return null;
            int into = (CivSteps.Length - 1) * StepsPerCivStep; double p = Math.Min(1, (Math.Max(0, s.Steps) + TravelStep(s) * 0.5) / Math.Max(1, into + 40));
            Func<string, int> at = k => { List<string> l; return City.TryGetValue(k, out l) && l.Count > 0 ? Math.Max(0, Math.Min(l.Count - 1, (int)Math.Ceiling(l.Count * p) - 1)) : -1; };
            Func<string, int, string> get = (k, i) => i < 0 ? null : City[k][i];
            ulong h = (ulong)(s.Root * 2654435761L) ^ 0x51ED27UL;
            var o = new List<string>();
            o.Add("its greatest settlement is a " + (get("settlement", at("settlement")) ?? "camp"));
            List<string> lay; if (City.TryGetValue("layout", out lay) && lay.Count > 0) o.Add("laid out " + lay[(int)(h % (ulong)lay.Count)]);
            string mat = get("material", at("material")); if (mat != null) o.Add("built of " + mat);
            List<string> ds; if (City.TryGetValue("district", out ds) && ds.Count > 0)
            {
                int n = Math.Max(1, (int)Math.Ceiling(ds.Count * p)); var open = ds.GetRange(0, Math.Min(n, ds.Count));
                string rule = string.Join(" ", SocietyOf(s).ToArray()) + " " + (GovernmentOf(s) ?? "");
                int tk = TallOf(s); string tall = tk == 1 ? "temple" : tk == 2 ? "palace" : tk == 3 ? "workshops" : null;
                o.Add("its districts " + string.Join(", ", open.ToArray()) + (tall != null && open.Exists(d => d.Contains(tall)) ? " (its " + tall + " rising above the rest)" : ""));
            }
            string inf = get("infra", at("infra")); if (inf != null) o.Add("its newest work " + inf);
            // its own image (TODO "city-own-image", "mind-own-image", "tech-own-image", LAW 14): what it builds follows its own body plan
            o.Add(OwnImage(s.G));
            // on a harsh world its cities need the tech for each harsh condition (TODO "city-conditions"): domes, shielded roofs, floating platforms...
            var cn = LifeSims.ConditionsOf != null ? LifeSims.ConditionsOf(Frame) : null;
            if (cn != null) { var need = new List<string>(); for (int q = 0; q < cn.Length && q < 9 && q < LifeSims.ConditionTech.Length; q++) if (cn[q] < 7) need.Add(LifeSims.ConditionTech[q]); if (need.Count > 0) o.Add("its cities live by " + string.Join(", ", need.ToArray())); }
            return string.Join("; ", o.ToArray());
        }
        public string LastWar { get; internal set; }
        /// <summary>A thinking kind's government (TODO "Politics"): one of the newest few open to it by how far it has climbed (no republic
        /// among tribes), which one its own; it changes as the people climbs or falls (an end met drops it back).</summary>
        public string GovernmentOf(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1 || Governments.Count == 0 || CivStep(s) < 2) return null;
            int into = (CivSteps.Length - 1) * StepsPerCivStep; double p = Math.Min(1, (Math.Max(0, s.Steps) + TravelStep(s) * 0.5) / Math.Max(1, into));
            int open = Math.Max(1, (int)Math.Ceiling(Governments.Count * p)), lo = Math.Max(0, open - 8);
            int rev; _revolutions.TryGetValue(s.Id, out rev);
            ulong h = (ulong)(s.Root * 2654435761L) ^ ((ulong)s.Id * 0x9E3779B1UL) ^ ((ulong)rev * 0x51ED27UL); return Governments[lo + (int)(h % (ulong)(open - lo))];
        }
        // politics acting (TODO "Politics"): a people's government is harsh (rule by force), free (rule by its people) or neither. Harsh ones
        // meet their ends half again as often and fall to revolutions (a new government); free peoples meet them less, and two free peoples
        // sharing a region are allies, not at war. Revolutions kept by kind (a new government each).
        private readonly Dictionary<int, int> _revolutions = new Dictionary<int, int>();
        public int Revolutions { get; private set; }
        /// <summary>What a people's society raises above its cities (city-society): 1 temples (the divine rule), 2 palaces (kings), 3
        /// workshops and factories (industrial trade), 0 none. It acts on the people too (MeetEndings, BurnCoal).</summary>
        public int TallOf(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1) return 0;
            string rule = string.Join(" ", SocietyOf(s).ToArray()) + " " + (GovernmentOf(s) ?? "");
            return rule.Contains("divine") || rule.Contains("theocra") || rule.Contains("church") || rule.Contains("priest") ? 1 : rule.Contains("king") || rule.Contains("monarch") || rule.Contains("emper") ? 2 : rule.Contains("industr") || rule.Contains("capital") || rule.Contains("factor") ? 3 : 0;
        }
        // the society acting on its ends' odds: a faithful people holds together a little better, a court of kings a little worse, an
        // industrial people's machines and smoke make its ends likelier still
        // the people's own tech on its ends' odds (TODO "Ways civilizations destroy themselves"): the more it knows, the more ways it has
        // to end itself, up to half again as likely
        private double TechOdds(Species s) { string nw; return 1 + Math.Min(0.5, TechKnown(s, out nw) / 200.0); }
        /// <summary>Smoke and ash where a people met its end (drawn on the world), 0..1 per region, fading over a thousand years or so.</summary>
        private double[] _ash;
        public double AshAt(int i) { return _ash != null && i >= 0 && i < _ash.Length ? _ash[i] : 0; }
        private double SocietyOdds(Species s) { int t = TallOf(s); return t == 1 ? 0.9 : t == 2 ? 1.1 : t == 3 ? 1.25 : 1; }
        public int GovKind(Species s)
        {
            string g = GovernmentOf(s); if (g == null) return 0;
            foreach (var w in new[] { "despot", "tyrann", "absolute", "junta", "totalitarian", "one-party", "warrior", "failed", "puppet", "empire", "satrapy", "big-man", "military", "dictator" }) if (g.Contains(w)) return -1;
            foreach (var w in new[] { "democra", "republic", "assembly", "council", "union", "commonwealth", "consensus", "parliament", "constitutional" }) if (g.Contains(w)) return 1;
            return 0;
        }
        /// <summary>A thinking kind's culture (TODO "Tribes and culture"): how it speaks and writes (the newest way open to it by its climb)
        /// and three customs of its own among those open to it, picked by the people itself so peoples differ.</summary>
        public string CultureOf(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1) return null;
            int into = (CivSteps.Length - 1) * StepsPerCivStep; double p = Math.Min(1, (Math.Max(0, s.Steps) + TravelStep(s) * 0.5) / Math.Max(1, into));
            var o = new List<string>();
            if (Writing.Count > 0) o.Add("speaks and writes by " + Writing[Math.Max(0, Math.Min(Writing.Count - 1, (int)Math.Ceiling(Writing.Count * p) - 1))]);
            if (Customs.Count > 0)
            {
                int open = Math.Max(3, (int)Math.Ceiling(Customs.Count * p)); var picked = new List<string>(); ulong h = (ulong)(s.Root * 2654435761L) ^ 0x9E3779B97F4A7C15UL;
                for (int k = 0; k < 3 && picked.Count < open; k++) { h ^= h >> 29; h *= 0xBF58476D1CE4E5B9UL; string c = Customs[(int)(h % (ulong)Math.Min(open, Customs.Count))]; if (!picked.Contains(c)) picked.Add(c); }
                // invented on top of the real ones (TODO "Procedural generator that invents new entries on top of the real ones"): a people
                // half way up its ages makes a custom of its own, a blend of two real ones, named for it
                if (p >= 0.5 && Customs.Count >= 2) { h ^= h >> 31; int c1 = (int)(h % (ulong)Customs.Count), c2 = (int)((h >> 17) % (ulong)Customs.Count); if (c2 == c1) c2 = (c1 + 1) % Customs.Count; picked.Add("its own " + Coin(s.Root * 31 + 7, 2).ToLowerInvariant() + " custom (" + Customs[c1] + " blended with " + Customs[c2] + ")"); }
                o.Add("keeps " + string.Join(", ", picked.ToArray()));
            }
            return string.Join("; ", o.ToArray());
        }
        /// <summary>What a thinking kind knows of the tech tree (TODO "Technology tree", "100 tech branches in 10 families"): in every family
        /// the first so many branches (never one without the one before it), more as it climbs the ages and the travel ladder, its own
        /// leaning putting it ahead in some families and behind in others. Returns how many it knows and its newest branch.</summary>
        /// <summary>How many of each tech family's branches a people knows, in content order (the tech tree panel): family, known, of.</summary>
        /// <summary>The family of tech the god has chosen for a people (the tech tree panel: click a family), by its line; each helping
        /// miracle (inspiration, wisdom...) on that people then leans it toward that family, up to two fifths further along it (TODO
        /// "Technology tree": the god's nudges choosing branches).</summary>
        public readonly Dictionary<int, string> Favoured = new Dictionary<int, string>();
        private readonly Dictionary<int, double> _favourPush = new Dictionary<int, double>();
        private double FavourLean(int root, string family) { string f; double p; return Favoured.TryGetValue(root, out f) && f == family && _favourPush.TryGetValue(root, out p) ? Math.Min(0.4, p * 0.05) : 0; }
        public List<Tuple<string, int, int>> TechByFamily(Species s)
        {
            var o = new List<Tuple<string, int, int>>(); if (s.Spoke < 0 || s.G.Synth == 1) return o;
            int into = (CivSteps.Length - 1) * StepsPerCivStep; double p = Math.Min(1, (Math.Max(0, s.Steps) + TravelStep(s) * 0.6) / Math.Max(1, into + 40));
            foreach (var kv in TechTree)
            {
                ulong h = (ulong)(s.Root * 2654435761L) ^ (ulong)kv.Key.GetHashCode(); double lean = ((h >> 7) % 5) / 10.0 - 0.2 + FavourLean(s.Root, kv.Key);
                int k = Math.Max(0, Math.Min(kv.Value.Count, (int)Math.Floor(kv.Value.Count * Math.Min(1, Math.Max(0, p + lean * p)))));
                o.Add(Tuple.Create(kv.Key, k, kv.Value.Count));
            }
            return o;
        }
        public int TechKnown(Species s, out string newest)
        {
            newest = null; if (s.Spoke < 0 || s.G.Synth == 1) return 0;
            int into = (CivSteps.Length - 1) * StepsPerCivStep; double p = Math.Min(1, (Math.Max(0, s.Steps) + TravelStep(s) * 0.6) / Math.Max(1, into + 40));
            int n = 0, bestAt = -1;
            foreach (var kv in TechTree)
            {
                ulong h = (ulong)(s.Root * 2654435761L) ^ (ulong)kv.Key.GetHashCode(); double lean = ((h >> 7) % 5) / 10.0 - 0.2 + FavourLean(s.Root, kv.Key);   // (-0.2 .. +0.2)
                int k = Math.Max(0, Math.Min(kv.Value.Count, (int)Math.Floor(kv.Value.Count * Math.Min(1, Math.Max(0, p + lean * p)))));
                n += k; if (k > 0 && k - 1 > bestAt) { bestAt = k - 1; newest = kv.Value[k - 1] + " (" + kv.Key.ToLowerInvariant() + ")"; }
            }
            return n;
        }
        /// <summary>A thinking kind's society (TODO "100 kinds of society"): from each group, one of the kinds open to it by how far it has
        /// climbed (the later ones only to the later ages), which one picked by the people itself (its line and kind), so peoples differ.</summary>
        public List<string> SocietyOf(Species s)
        {
            var o = new List<string>(); if (s.Spoke < 0 || s.G.Synth == 1) return o;
            int into = (CivSteps.Length - 1) * StepsPerCivStep; double p = Math.Min(1, (Math.Max(0, s.Steps) + TravelStep(s) * 0.5) / Math.Max(1, into));
            foreach (var kv in Society)
            {
                int open = Math.Max(1, (int)Math.Ceiling(kv.Value.Count * p)), lo = Math.Max(0, open - 6);   // (the newest few open to it, not the oldest)
                int rev; _revolutions.TryGetValue(s.Id, out rev);   // (a revolution or reform remakes its society too)
                ulong h = (ulong)(s.Root * 2654435761L) ^ ((ulong)s.Id * 40503UL) ^ (ulong)kv.Key.GetHashCode() ^ ((ulong)rev * 0x9E37UL);
                o.Add(kv.Key.ToLowerInvariant().Replace("how they're ", "").Replace("how they ", "").Replace("what they ", "") + ": " + kv.Value[lo + (int)(h % (ulong)(open - lo))].ToLowerInvariant());
            }
            return o;
        }
        /// <summary>The newest way a thinking kind gets about: climbed in order through the ages (tribes to cities), rockets and on once in space.</summary>
        public string TransportOf(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1 || Transport.Count == 0) return null;
            int rocket = Transport.FindIndex(t => t.Contains("rocket")); if (rocket < 0) rocket = Transport.Count - 1;
            if (TravelStep(s) > 0) return Transport[Math.Min(Transport.Count - 1, rocket + TravelStep(s) / 10)];
            int into = (CivSteps.Length - 1) * StepsPerCivStep;
            return Transport[Math.Max(0, Math.Min(rocket - 1, (int)((long)Math.Max(0, s.Steps) * rocket / Math.Max(1, into))))];
        }
        /// <summary>The forces of nature a thinking people has mastered, in the order they are climbed (TODO "physics-tech"): fire and chemistry
        /// (electromagnetism) as tribes and villages, electricity and magnetism as towns and cities, fission and fusion (the strong force) once in
        /// space, mastery of gravity for travel between the stars (from step 26 of the travel ladder, the first star reached).</summary>
        public string ForcesOf(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1) return null; int c = CivStep(s), t = TravelStep(s);
            if (t >= 26) return "gravity mastered for travel between the stars (and fission, fusion, electricity, fire)";
            if (t > 0) return "fission and fusion, the strong force (and electricity, fire)";
            if (c >= 3) return "electricity and magnetism (and fire and chemistry)";
            if (c >= 1) return "fire and chemistry";
            return null;
        }
        public double KardashevHere() { double best = 0; lock (Gate) foreach (var sp in All.Values) best = Math.Max(best, Kardashev(sp)); return best; }
        public double MiningKmHere() { double best = 0; lock (Gate) foreach (var sp in All.Values) best = Math.Max(best, MiningKm(sp)); return best; }
        /// <summary>The biome at a spot (TODO "Biomes: deserts, grasslands, forests, tundra, reefs, deep sea and the rest, set by heat, water and
        /// light"): from the region's warmth, wetness, light and the life living there (no life, bare ground or empty sea: worlds start dead).</summary>
        public string BiomeAt(double x, double y, double z)
        {
            int i = RegionAt(x, y, z); double warm = WarmthAt(i), wet = _wet[i], plants = 0, big = 0;
            lock (Gate) foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Photo > 0.5f) { plants += kv.Value; if (g.Branch > 0.6f && g.Stage >= 2) big += kv.Value; } }
            bool icy = Weather != null && Weather.Ice != null && Weather.Ice[i] > 0.5;
            if (wet > 0.8) return plants > 5 && warm > 0.6 && _light[i] > 0.5 ? "reef" : plants > 1 ? "living sea" : "deep, empty sea";
            if (icy) return "ice";
            if (plants < 0.5) return wet < 0.2 ? "bare desert" : "bare ground";
            if (warm < 0.3) return "tundra";
            if (wet < 0.25) return "desert life";
            if (wet > 0.6) return big > 1 ? (warm > 0.6 ? "rainforest" : "swamp forest") : "marsh";
            return big > 1 ? "forest" : "grassland";
        }
        public int TravelStep(Species s) { int into = (CivSteps.Length - 1) * StepsPerCivStep; return s.Spoke < 0 || s.Steps < into ? 0 : Math.Min(100, 1 + s.Steps - into); }
        public int CivStep(Species s) { return s.Spoke < 0 ? 0 : Math.Min(CivSteps.Length - 1, s.Steps / StepsPerCivStep); }
        /// <summary>The planet's base time speed (years each real second at the first of the player's speeds): the player picks the
        /// speed; it is never stretched to fit a stage (DESIGN 775). A starting value, to be balanced.</summary>
        public double YearsPerSecond { get { return 1e6; } }
        private double _stageReached;                // when the planet's current top stage was first reached

        /// <summary>Builds the regions from the planet's own ground: how warm, how wet (sea or land) and how lit each one is.</summary>
        public PlanetLife(Func<double, double, double, double> groundAt, ulong seed)
        {
            _rng = new Rng(seed ^ 0x11FEUL);
            // each region measured over its whole area (the engine's PlanetRegions: 4,000 spots spread over the planet)
            Grid = new PlanetRegions(groundAt); _wet = Grid.Wet; _warm = Grid.Warm; _light = Grid.Light;
            for (int i = 0; i < Regions; i++) _cells[i] = new Dictionary<int, double>();
        }

        private static void Centre(int i, out double x, out double y, out double z) { x = PX[i]; y = PY[i]; z = PZ[i]; }

        /// <summary>The region holding a unit direction: the one whose point is nearest.</summary>
        public static int RegionAt(double x, double y, double z) { return PlanetRegions.RegionAt(x, y, z); }

        /// <summary>Lightning (or the spark of life) at a spot: the first cells of a new family tree, if the place can hold life.
        /// The first spark on a planet is free; every one after costs Souls. Returns a plain reason when it does not work.</summary>
        public string Strike(double x, double y, double z)
        {
            bool free = Sparks == 0;
            if (!free && Souls < LightningCost) return "not enough souls: lightning costs " + LightningCost + ", you have " + Souls.ToString("0.0");
            int i = RegionAt(x, y, z);
            if (!free) Souls -= LightningCost;
            Spark(x, y, z);
            string kind = ChemNames[ChemFor(i)];
            return (free ? "life has begun here (the first spark is free)" : "life has begun here (" + LightningCost + " souls)") + ": " + kind;
        }

        /// <summary>Settlers from another world: a thinking kind's colony lands in a random region (its own genes, its climb kept).</summary>
        /// <summary>Life from the Genebank (a kept genome, brought by the Genebank meteorite): a new line of it where it lands, its first crowd.</summary>
        /// <summary>A Dark Harvest at work (the game's): a share of every thinking people's crowds dies, each death paying as deaths do.</summary>
        public void HarvestPeoples(double share)
        {
            lock (Gate) foreach (var cell in _cells) foreach (int id in Sorted(cell)) { var sp = All[id]; if (sp.Spoke < 0 || sp.G.Synth == 1) continue; double was = cell[id], n = was * (1 - share); Died(id, was - n); cell[id] = n; }
        }
        /// <summary>One Dark Harvest method at work, killing its own way (TODO "Build the Dark Harvest system": each method's own way of
        /// killing): beasts set on the world (stampedes, man-eaters, culls, burnt habitats) kill the wild animals twice as hard and the
        /// peoples among them; plagues, blights and foul water kill hardest where crowds are thickest; wars, sieges, massacres and games
        /// kill the peoples, a doomsday weapon all life a little too; laws, purges and slavery fall hardest on the kept and subjugated;
        /// the rest on the peoples evenly. Every death pays as deaths do.</summary>
        public double HarvestBy(string method, double share)
        {
            string m = method.ToLowerInvariant(); Func<string[], bool> any = ws => { foreach (var w in ws) if (m.Contains(w)) return true; return false; };
            bool beasts = any(new[] { "animal", "stampede", "man-eater", "beast", "hunting", "cull", "waterhole", "habitat", "blood sport" });
            bool plague = any(new[] { "plague", "disease", "blight", "dirty water", "medicine", "mind-rot", "spread" });
            double killed = 0; bool doom = any(new[] { "doomsday" }); bool laws = any(new[] { "law", "purge", "trial", "slavery", "persecution" });
            lock (Gate)
            {
                double most = 1; if (plague) { most = 0; foreach (var cell in _cells) { double t = 0; foreach (var v in cell.Values) t += v; most = Math.Max(most, t); } }
                foreach (var cell in _cells)
                {
                    double crowd = 0; if (plague) foreach (var v in cell.Values) crowd += v;
                    foreach (int id in Sorted(cell))
                    {
                        var sp = All[id]; if (sp.G.Synth == 1) continue; bool people = sp.Spoke >= 0; double k;
                        if (beasts) k = people ? share : sp.G.Stage >= 3 ? share * 2 : 0;
                        else if (doom) k = people ? share * 2 : share * 0.5;
                        else if (!people) continue;
                        else if (plague) k = share * 2 * (most > 0 ? crowd / most : 1);
                        else if (laws) k = Kept.ContainsKey(id) ? share * 3 : share * 0.5;
                        else k = share;
                        if (k <= 0) continue; double was = cell[id], n = was * (1 - Math.Min(0.5, k)); Died(id, was - n); cell[id] = n; killed += was - n;
                    }
                }
            }
            return killed;
        }
        public void SeedWith(double x, double y, double z, Genome g)
        {
            lock (Gate) { int i = RegionAt(x, y, z), id = _nextId++; All.Add(id, new Species { Id = id, Parent = 0, Root = id, G = g, Born = Years }); _cells[i][id] = 1; Sparks++; }
        }
        /// <summary>A battle at a landing (War across galaxies): a share of a kind's crowds everywhere dies, paying souls as deaths do.</summary>
        /// <summary>A nudge brought about on a people (TODO "100 nudges": each nudge's own effect), by what it says: a revolution, a ruler
        /// toppled or an empire broken gives it a new government and society; a nation or faith split makes part of it a people of its
        /// own; a war started, a holy war or a broken army costs it a tenth of its crowds; a weapons race stopped or its tech wrecked sets it
        /// back a step; peace, union, a prophet, a crowned ruler, love or fear of the god lift it a step. Returns what happened.</summary>
        public string NudgeEffect(Species s, string name)
        {
            string n = name.ToLowerInvariant(); Func<string[], bool> any = ws => { foreach (var w in ws) if (n.Contains(w)) return true; return false; };
            lock (Gate)
            {
                if (any(new[] { "split a nation", "split a religion", "break an empire" }))
                {
                    for (int i = 0; i < _cells.Length; i++) { double c; if (!_cells[i].TryGetValue(s.Id, out c) || c < 1) continue; int nid = _nextId++; All.Add(nid, new Species { Id = nid, Parent = s.Id, Root = nid, G = s.G, Born = Years, Steps = s.Steps, Spoke = Years }); _cells[i].Remove(s.Id); _cells[i][nid] = c; LastEnding = "Kind " + s.Id + " split: kind " + nid + " a people of its own"; return "part of it splits away as kind " + nid; }
                    return "it would split, but it holds only one land";
                }
                if (any(new[] { "revolution", "topple", "tyrant fall", "turn a prophet into a tyrant" })) { int rv; _revolutions.TryGetValue(s.Id, out rv); _revolutions[s.Id] = rv + 1; Revolutions++; return "a new government: " + (GovernmentOf(s) ?? "none yet"); }
                if (any(new[] { "start a war", "holy war", "break an army", "sink a fleet", "drown an invasion", "drag on" }) && !any(new[] { "end a", "stop" }))
                { foreach (var cell in _cells) { double was; if (!cell.TryGetValue(s.Id, out was)) continue; double m = was * 0.9; Died(s.Id, was - m); cell[s.Id] = m; } return "war costs it a tenth of its people"; }
                if (any(new[] { "stop an arms race", "wreck their", "weapons tech" })) { s.Steps = Math.Max(0, s.Steps - 1); return "it falls back a step"; }
                s.Steps++; return "it takes a step";
            }
        }
        public void Battle(int id, double share) { lock (Gate) foreach (var cell in _cells) { double was; if (!cell.TryGetValue(id, out was)) continue; double n = was * (1 - share); Died(id, was - n); cell[id] = n; } }
        /// <summary>The colonies on this world by kind id: which of the 100 kinds of colony each is (a mining outpost, a prison colony...).</summary>
        public readonly SortedDictionary<int, string> Colonies = new SortedDictionary<int, string>();
        /// <summary>The colonies this world's peoples sent out: (home kind, colony world, colony kind), saved (the galactic mind's links).</summary>
        public readonly List<long[]> ColonyLinks = new List<long[]>();
        /// <summary>Colonists of this world waiting for worlds not yet open: (kind, travel step), a few kept, saved.</summary>
        public readonly List<long[]> Outbound = new List<long[]>();
        public int Colonise(Species from)
        {
            lock (Gate)
            {
                int i = _rng.Below(_cells.Length), id = _nextId++;
                All.Add(id, new Species { Id = id, Parent = 0, Root = id, G = from.G, Born = Years, Steps = from.Steps, Spoke = from.G.Synth == 1 ? -1 : Years });   // (a machine colony stays a machine kind)
                _cells[i][id] = 1; if (Sparks == 0) Sparks = 1; return id;
            }
        }
        /// <summary>The planet template the god has chosen to seed this world as (TODO "Unlockable other planet templates": choosing a template
        /// for a new world): the first life sparked here is shaped for it, then it lives as it can. Null: as the spot allows.</summary>
        public string SeedTemplate;
        private static Genome ShapeFor(Genome g, string t)
        {
            if (string.IsNullOrEmpty(t)) return g; t = t.ToLowerInvariant();
            if (t.Contains("ocean") || t.Contains("water")) { g.Fins = Math.Max(g.Fins, 0.5f); }
            if (t.Contains("desert") || t.Contains("dry")) { g.Coat = Math.Max(g.Coat, 0.6f); g.Warm = Math.Max(g.Warm, 0.75f); }
            if (t.Contains("ice") || t.Contains("frozen") || t.Contains("cold")) { g.Warm = Math.Min(g.Warm, 0.15f); g.Coat = Math.Max(g.Coat, 0.5f); }
            if (t.Contains("jungle") || t.Contains("forest")) g.Photo = Math.Max(g.Photo, 0.4f);
            if (t.Contains("volcan") || t.Contains("lava")) g.Warm = Math.Max(g.Warm, 0.9f);
            if (t.Contains("tidally")) g.Warm = 0.5f;
            return g;
        }
        public bool Spark(double x, double y, double z, bool hotWater = false)
        {
            int i = RegionAt(x, y, z);
            // no spot is too dry or too cold for every kind of life: the first cells take the chemistry the spot allows (DESIGN 776)
            var g = new Genome { Chem = ChemFor(i), Stage = 0, Size = 0.3f, Speed = 0.1f, Photo = 0.1f, Graze = 0.7f, Hunt = 0, Toxin = 0, Defence = 0.05f, Coat = 0.1f, Warm = (float)WarmthAt(i),
                Surface = _rng.Below(64), Shape = 0, R = _rng.Range(0.3f, 1f), G = _rng.Range(0.3f, 1f), B = _rng.Range(0.3f, 1f) };
            g = ShapeFor(g, SeedTemplate);   // (shaped for the template the god chose)
            int id = _nextId++;
            All.Add(id, new Species { Id = id, Parent = 0, Root = id, G = g, Born = Years });
            _cells[i][id] = hotWater ? 5 : 1;                                      // (at hot water, vents or springs: life starts best, more of it at once)
            if (hotWater) { var hg = All[id].G; hg.Warm = Math.Max(hg.Warm, 0.8f); All[id].G = hg; }   // (and its first cells like the heat)
            Sparks++;
            return true;
        }

        /// <summary>A region's food web for one step: what there is to eat, and how hard each kind is being eaten.</summary>
        private struct Web
        {
            public double Nutrients;   // nutrients left for each plant-like living thing, once the region's crowd shares them
            public double Plants;      // 0..1: how much plant-like life a grazer finds
            public double Prey;        // 0..1: how much animal life a hunter finds
            public double Hunters;     // 0..1: how many hunters a top hunter finds to eat
            public double Grazed;      // how hard plant-like life is being grazed (per thousand years)
            public double Hunted;      // how hard animal life is being hunted (per thousand years)
            /// <summary>A region nobody lives in yet: all its nutrients, nothing to graze or hunt, nothing eating.</summary>
            public static Web Open(double nutrients) { return new Web { Nutrients = nutrients, Plants = 0.3, Prey = 0.2 }; }
        }

        // the nutrients a region holds: water and warmth wash minerals loose; deep cold or dry ground holds little
        private double Nutrients(int i) { return Math.Max(0.05, Math.Min(1.5, (0.2 + _wet[i] * 0.5 + _warm[i] * 0.4 + (Weather != null ? Weather.Upwelling[i] : 0) + (Surface != null ? (_wet[i] > 0.6 ? Surface.RiverMud[i] : Math.Min(0.3, Surface.SoilM[i] / 10)) : 0)) * GodGround(i))); }   // soil on land, river mud in the sea   // upwelling currents add more
        // the god's own changes to the ground and sea (Unity Universe's PlanetWeather): fertile soil and minerals feed life, salt starves
        // it (except in the sea), the sea's soup of organics feeds the first life
        // death feeds life (TODO "Death feeds life: what dies is eaten by scavengers and rotted by fungi and bacteria back into nutrients"):
        // the world's recent dead rot back into its soil and sea, fading as they are used
        private double _deadLately;
        /// <summary>The world's recyclers (TODO "fungi-recyclers": fungi rot what dies and return it to the soil; without them dead matter piles
        /// up): rot-eaters are kinds that eat no light, barely move and graze what lies about (fungi, rot microbes); 0.1 with none, up to 1
        /// with plenty. The dead feed the soil at that share, and pile up (rot slower) without them.</summary>
        public double RotShare { get; private set; }
        private bool[] _fungiNet; private double[] _plantGuard, _forest, _soilFert; private bool[] _pollinated, _fruited, _mixedHerd, _farmed, _bloomPoison, _hiveHere, _fixers, _cleaners, _quorum; private double[] _plankton, _hosts, _insideParasites;
        /// <summary>Chalk and glass laid on the sea floor by dead drifting protists (TODO "protist-rock"), in the world's own measure; saved.</summary>
        public double Chalk { get; private set; }
        private readonly HashSet<float> _farmers = new HashSet<float>();   // (the farming peoples' genome marks, for their own food)
        private bool CivStepOfGenome(Genome g) { return _farmers.Contains(g.R + g.G * 7 + g.B * 49 + g.Head); }
        public int FarmedRegions { get { int n = 0; if (_farmed != null) foreach (bool b in _farmed) if (b) n++; return n; } }
        /// <summary>Coal laid down (TODO "plant-forests": forests buried become coal), in the world's own measure: a full forest region laying
        /// one part a million years; what its thinking life can later mine and burn.</summary>
        public double Coal { get; private set; }
        /// <summary>Coal burned this step (plant-forests: thinking life mines and burns the coal): a people of cities or more digs a
        /// thousandth of what is left each thousand years; the view adds it to the air as carbon dioxide (and the air warms).</summary>
        public double CoalBurned { get; private set; }
        public double CoalBurnedAll { get; private set; }
        private void BurnCoal(double years)
        {
            CoalBurned = 0; if (Coal <= 0 || years <= 0) return;
            int top = 0; foreach (var sp in All.Values) if (sp.G.Synth == 0 && sp.Spoke >= 0) top = Math.Max(top, CivStep(sp));
            if (top < 4) return;
            bool industry = false; foreach (var sp in All.Values) if (sp.G.Synth == 0 && sp.Spoke >= 0 && CivStep(sp) >= 4 && TallOf(sp) == 3) { industry = true; break; }
            double take = Coal * Math.Min(0.5, 1e-6 * years * (top - 3) * (industry ? 2 : 1));   // (an industrial people burns twice as much) Coal -= take; CoalBurned = take; CoalBurnedAll += take;
        }
        private void LayCoal(double years) { if (_forest == null) return; double f = 0; foreach (double v in _forest) f += v; Coal += f * years / 1e6; if (_plankton != null) { double p = 0; foreach (double v in _plankton) p += v; Chalk += p * years / 1e6; } }   // (regions where root-partner fungi branch through the ground)
        public int FungalNetRegions { get { int n = 0; if (_fungiNet != null) foreach (bool b in _fungiNet) if (b) n++; return n; } }
        private void CountRotters()
        {
            double rot = 0; foreach (var cell in _cells) foreach (var kv in cell) { var g = All[kv.Key].G; if (g.Synth == 0 && g.Photo < 0.3f && g.Speed < 0.15f && g.Graze > 0.5f) rot += kv.Value; }
            RotShare = Math.Min(1, 0.1 + rot / 200.0);
            if (_fungiNet == null || _fungiNet.Length != _cells.Length) _fungiNet = new bool[_cells.Length];
            if (_plantGuard == null || _plantGuard.Length != _cells.Length) _plantGuard = new double[_cells.Length];
            if (_forest == null || _forest.Length != _cells.Length) _forest = new double[_cells.Length];
            if (_pollinated == null || _pollinated.Length != _cells.Length) _pollinated = new bool[_cells.Length];
            if (_fruited == null || _fruited.Length != _cells.Length) _fruited = new bool[_cells.Length];
            if (_mixedHerd == null || _mixedHerd.Length != _cells.Length) _mixedHerd = new bool[_cells.Length];
            if (_farmed == null || _farmed.Length != _cells.Length) _farmed = new bool[_cells.Length];
            if (_plankton == null || _plankton.Length != _cells.Length) { _plankton = new double[_cells.Length]; _hosts = new double[_cells.Length]; _insideParasites = new double[_cells.Length]; _fixers = new bool[_cells.Length]; _cleaners = new bool[_cells.Length]; _quorum = new bool[_cells.Length]; _bloomPoison = new bool[_cells.Length]; _hiveHere = new bool[_cells.Length]; }
            for (int i = 0; i < _cells.Length; i++)
            {
                double pl = 0, poison = 0; bool hive = false;
                foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Synth == 1) continue; if (g.Stage <= 1 && _wet[i] >= 0.6 && g.Photo > 0.4f) { pl += kv.Value; poison += kv.Value * g.Toxin; } if (g.Segs >= 5 && g.Legs >= 2.5f && g.Stage >= 3) hive = true; }
                double hosts = 0; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Stage >= 1 && g.Synth == 0) hosts += kv.Value; } _hosts[i] = hosts;
                // a people of tribes and up keeps the animals that share its regions (herded, ridden, worked, enslaved): the kept multiply under
                // its care, a fifth better, and serve it; another thinking kind of a weaker people is subjugated as its workers
                {
                    int top = 0; foreach (var kv in _cells[i]) { var sp = All[kv.Key]; if (sp.G.Synth == 0 && sp.Spoke >= 0) top = Math.Max(top, CivStep(sp)); }
                    if (top >= 1) foreach (var kv in _cells[i]) { var sp = All[kv.Key]; if (sp.G.Synth == 1 || sp.G.Stage < 3 || (sp.Spoke >= 0 && CivStep(sp) >= top)) continue; if (!Kept.ContainsKey(kv.Key)) Kept[kv.Key] = (sp.Spoke >= 0 ? "subjugated people" : Tamed.Count > 0 ? Tamed[(int)((uint)(kv.Key * 2654435761L) % (uint)Tamed.Count)] + "-like" : "kept") + " (" + KeptUse(sp.G, sp.Spoke >= 0) + ")"; }
                }
                // revolts (TODO "Mixed-species groups and subjugation"): a subjugated people that outnumbers its masters in a region rises and
                // throws them off: no longer kept, the masters there cut down by a third
                {
                    double masters = 0; int topId = -1, topStep = -1; foreach (var kv in _cells[i]) { var sp = All[kv.Key]; if (sp.G.Synth == 0 && sp.Spoke >= 0 && !Kept.ContainsKey(kv.Key)) { int c = CivStep(sp); masters += kv.Value; if (c > topStep) { topStep = c; topId = kv.Key; } } }
                    foreach (int kid in Sorted(_cells[i])) { string kept; if (!Kept.TryGetValue(kid, out kept) || !kept.StartsWith("subjugated") || _cells[i][kid] <= masters || topId < 0) continue;
                        Kept.Remove(kid); double was = _cells[i][topId], cut = was / 3; _cells[i][topId] = was - cut; Died(topId, cut); LastWar = "kind " + kid + " rose against its masters (kind " + topId + ") and threw them off"; break; }
                }
                { double par = 0; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Stage == 1 && g.Hunt > 0.5f && g.Synth == 0) par += kv.Value; } _insideParasites[i] = Math.Min(1, par / 50.0); }
                { bool fx = false, cl = false; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Synth == 1) continue; if (g.Stage == 1 && g.Photo < 0.3f && g.Graze > 0.4f && _wet[i] < 0.6 && kv.Value > 1) fx = true; if (g.Stage >= 3 && g.Size < 0.6f && g.Fins > 0.5f && g.Hunt < 0.4f && kv.Value > 0.5) cl = true; } _fixers[i] = fx; _cleaners[i] = cl; double cells = 0; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Stage <= 1 && g.Synth == 0) cells += kv.Value; } _quorum[i] = cells > 50; }
                _plankton[i] = Math.Min(1, pl / 100.0); _bloomPoison[i] = pl > 120 && poison / Math.Max(1, pl) > 0.5; _hiveHere[i] = hive;
            }
            _farmers.Clear();
            for (int i = 0; i < _cells.Length; i++) { bool f = false; foreach (var kv in _cells[i]) { var sp = All[kv.Key]; if (sp.G.Synth == 0 && CivStep(sp) >= 2) { f = true; _farmers.Add(sp.G.R + sp.G.G * 7 + sp.G.B * 49 + sp.G.Head); } } _farmed[i] = f; }
            for (int i = 0; i < _cells.Length; i++) { bool p = false; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Wings > 0.5f && g.Size < 1f && g.Graze > 0.4f && g.Synth == 0 && kv.Value > 0.5) { p = true; break; } } _pollinated[i] = p; }
            // fruit (TODO "plant-partners"): walking grazers of middle size carry seeds in their guts; where they live, fruit pays
            for (int i = 0; i < _cells.Length; i++) { bool f = false; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Synth == 0 && g.Stage >= 3 && g.Legs >= 0.5f && g.Size >= 0.6f && g.Size <= 2f && g.Graze > 0.5f && kv.Value > 0.5) { f = true; break; } } _fruited[i] = f; }
            // mixed groups among the wild (TODO "Mixed-species groups"): two or more wild grazing kinds sharing a region herd together, more
            // eyes against hunters (as zebra, wildebeest and antelope do)
            for (int i = 0; i < _cells.Length; i++) { int kinds = 0; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Synth == 0 && g.Stage >= 3 && g.Graze > 0.5f && All[kv.Key].Spoke < 0 && kv.Value > 0.5) kinds++; } _mixedHerd[i] = kinds >= 2; }
            // the soil's richness for plants (LISTS 47, its soil named by SoilOf): loam and black earth rich, laterite, desert soil and permafrost poor
            if (_soilFert == null || _soilFert.Length != _cells.Length) _soilFert = new double[_cells.Length];
            for (int i = 0; i < _cells.Length; i++) { string so = SoilOf(i); string sk = so == null ? "" : so.ToLowerInvariant(); _soilFert[i] = sk.StartsWith("loam") || sk.StartsWith("chernozem") || sk.StartsWith("volcanic") ? 1.15 : sk.StartsWith("laterite") || sk.StartsWith("desert") || sk.StartsWith("permafrost") ? 0.85 : 1; }
            for (int i = 0; i < _cells.Length; i++) { double big = 0; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Photo > 0.5f && g.Branch > 0.6f && g.Stage >= 2 && g.Synth == 0) big += kv.Value; } _forest[i] = Math.Min(1, big / 100.0); }
            for (int i = 0; i < _cells.Length; i++) { double sum = 0, n = 0; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Photo > 0.5f && g.Synth == 0) { sum += kv.Value * (g.Armour + g.Toxin) / 2; n += kv.Value; } } _plantGuard[i] = n > 0 ? sum / n : 0; }
            for (int i = 0; i < _cells.Length; i++) { bool net = false; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Synth == 0 && g.Photo < 0.3f && g.Speed < 0.15f && g.Branch > 0.4f && kv.Value > 0.5) { net = true; break; } } _fungiNet[i] = net; }
        }
        private double GodGround(int i)
        {
            if (Weather == null || Weather.Fertile == null) return 1;
            double f = 1 + 0.6 * Weather.Fertile[i] + 0.3 * Weather.Minerals[i] - (_wet[i] > 0.6 ? 0 : 0.7 * Weather.Salt[i]);
            if (Weather.Soup != null) f += 0.8 * Weather.Soup[i];
            f += Math.Min(0.4, 0.05 * Math.Log10(1 + _deadLately)) * RotShare;   // (only as fast as the rot-eaters can return it)
            if (_forest != null && i < _forest.Length) f += 0.25 * _forest[i];   // (a forest makes its own soil, TODO "plant-forests")
            return Math.Max(0.1, f);
        }

        // how fast it is eaten: plant-like life by grazers, animal life by hunters; defences, speed, armour and a tough coat help
        private static double Eaten(Genome g, Web w)
        {
            double guard = (1 - g.Defence * 0.5) * (1 - g.Coat * 0.3) * (1 - g.Armour * 0.4) * (1 - g.Speed * 0.3);
            string look = LookOf(g); if (look == "warning colours") guard *= 0.7; else if (look == "camouflage") guard *= 0.85; else if (look == "mimicry") guard *= 0.85;   // (TODO "Camouflage, mimicry and warning colours")
            return (w.Grazed * g.Photo + w.Hunted * (1 - g.Photo) * (1 - g.Hunt * 0.5)) * guard;
        }

        /// <summary>The kinds of life by what they are made of (Genome.Chem).</summary>
        public static readonly string[] ChemNames = { "carbon life in water", "a cold life of ammonia and methane seas", "a life of rock and heat" };
        // the chemistry a spot allows its first cells: water and carbon where it is wet and mild, a cold chemistry where it is frozen,
        // rock and heat where it is dry
        /// <summary>Where each chemistry of life could live on this world (TODO "Habitable means carbon-based"): habitable is only where carbon
        /// life has liquid water and mildness; the cold ammonia-and-methane life and the life of rock and heat have zones of their own.</summary>
        public string Zones()
        {
            var n = new int[ChemNames.Length]; for (int i = 0; i < _cells.Length; i++) n[ChemFor(i)]++;
            return "habitable (carbon life in water) in " + n[0] + " of " + _cells.Length + " regions; " + ChemNames[1] + " in " + n[1] + "; " + ChemNames[2] + " in " + n[2];
        }
        /// <summary>The climate types (content/earth.dnat @climate-type, the Köppen classes), in content order.</summary>
        public static readonly List<string> ClimateTypes = new List<string>();
        /// <summary>A region's climate type by its warmth and wetness (LISTS 50): hot and wet rainforest down to the ice cap.</summary>
        public string ClimateOf(int i)
        {
            if (ClimateTypes.Count == 0) return null; double w = _warm[i], d = _wet[i];
            string key = w > 0.8 ? (d > 0.7 ? "rainforest" : d > 0.5 ? "monsoon" : d > 0.3 ? "savanna" : "hot desert") : w > 0.6 ? (d > 0.6 ? "humid subtropical" : d > 0.4 ? "mediterranean" : d > 0.25 ? "steppe" : "hot desert")
                : w > 0.4 ? (d > 0.5 ? "oceanic" : d > 0.3 ? "humid continental" : "cold desert") : w > 0.25 ? "subarctic" : w > 0.12 ? "tundra" : "ice cap";
            foreach (var c in ClimateTypes) if (c.ToLowerInvariant().StartsWith(key)) return c;
            return null;
        }
        /// <summary>The soil types (content/earth.dnat @soil-type), in content order.</summary>
        public static readonly List<string> SoilTypes = new List<string>();
        /// <summary>A region's soil by its warmth, wetness and life (LISTS 47): permafrost in the cold, desert soil where dry, laterite in hot
        /// wet lands, peat in cold wet ones, black earth under grassland life, loam under forest, the rest sandy, silty or clay by wetness.</summary>
        private readonly HashSet<int> _volcanic = new HashSet<int>();
        /// <summary>A great eruption's region: its soil volcanic from now on, rich for plants (the ash weathering into andosol).</summary>
        public void MarkVolcanic(double x, double y, double z) { _volcanic.Add(RegionAt(x, y, z)); }
        public string SoilOf(int i)
        {
            if (SoilTypes.Count == 0) return null;
            if (_volcanic.Contains(i)) foreach (var c in SoilTypes) if (c.ToLowerInvariant().StartsWith("volcanic")) return c; double w = _warm[i], d = _wet[i]; double f = _forest != null && i < _forest.Length ? _forest[i] : 0;
            string key = w < 0.15 ? "permafrost" : d < 0.25 ? "desert" : w > 0.75 && d > 0.6 ? "laterite" : w < 0.4 && d > 0.7 ? "peat" : f > 0.4 ? "loam" : RegionProducers(i) > 5 && d < 0.5 ? "chernozem" : d > 0.65 ? "clay" : d > 0.45 ? "silty" : "sandy";
            foreach (var c in SoilTypes) if (c.ToLowerInvariant().StartsWith(key)) return c;
            return null;
        }
        public string Soils()
        {
            var n = new Dictionary<string, int>(); for (int i = 0; i < _cells.Length; i++) { var c = SoilOf(i); if (c == null) continue; int k; n.TryGetValue(c, out k); n[c] = k + 1; }
            var l = new List<KeyValuePair<string, int>>(n); l.Sort((x, y) => y.Value.CompareTo(x.Value)); var o = new List<string>(); foreach (var kv in l) o.Add(kv.Key + " " + kv.Value); return string.Join(", ", o.ToArray());
        }
        /// <summary>The climates a world holds, the commonest first, with how many regions each.</summary>
        public string Climates()
        {
            var n = new Dictionary<string, int>(); for (int i = 0; i < _cells.Length; i++) { var c = ClimateOf(i); if (c == null) continue; int k; n.TryGetValue(c, out k); n[c] = k + 1; }
            var l = new List<KeyValuePair<string, int>>(n); l.Sort((x, y) => y.Value.CompareTo(x.Value));
            var o = new List<string>(); foreach (var kv in l) o.Add(kv.Key + " " + kv.Value); return string.Join(", ", o.ToArray());
        }
        private int ChemFor(int i) { return _wet[i] < 0.35 ? 2 : _warm[i] < 0.25 ? 1 : 0; }
        // a region's nutrients for a chemistry: carbon life's own (Nutrients), the cold kind's from cold seas, the rock kind's from dry warm ground
        private double ChemNutrients(int i, int chem)
        {
            if (chem == 1) return Math.Max(0.05, Math.Min(1, 0.2 + _wet[i] * 0.5 + (1 - _warm[i]) * 0.4));
            if (chem == 2) return Math.Max(0.05, Math.Min(1, 0.2 + (1 - _wet[i]) * 0.5 + _warm[i] * 0.4));
            return Nutrients(i);
        }

        // a region's warmth as life feels it: from its weather when the world has weather, otherwise from its ground; the first cells
        // are born suited to it and are judged by it
        private double WarmthAt(int i) { return Weather != null ? 0.62 + (Weather.TempC[i] - 15) / 40.0 : _warm[i] + WarmerK / 60.0; }

        /// <summary>How well a kind could live anywhere on this world (the best region's fit, 0 to about 1): a harsh world needs more tech to settle.</summary>
        public double BestFit(Genome g) { double best = 0; lock (Gate) for (int i = 0; i < _cells.Length; i++) best = Math.Max(best, Fit(g, i, Web.Open(Nutrients(i)))); return best; }
        private double Fit(Genome g, int i, Web w)
        {
            // other chemistries take the region's crowding as carbon life does, from their own nutrients
            if (g.Chem != 0) { double own = Nutrients(i); w.Nutrients = own > 0 ? w.Nutrients / own * ChemNutrients(i, g.Chem) : ChemNutrients(i, g.Chem); }
            double warmth = WarmthAt(i);
            double heat = 1 - Math.Abs(warmth - g.Warm) * 1.2;   // (life bears about 33 C either side of what suits it best: its climate may change under it)
            // food: light and nutrients for plant-like life, plant-like life for grazers, other animals for hunters
            double food = g.Photo * _light[i] * (0.4 + w.Nutrients) + g.Graze * (0.3 * w.Nutrients + 0.9 * w.Plants) + g.Hunt * 1.1 * w.Prey
                + (g.Hunt > 0.6f && g.Size > 2f ? 0.4 * w.Hunters : 0)                                        // (top hunters eat the hunters)
                + (g.Hunt > 0.3f && g.Hunt <= 0.6f && g.Stage >= 3 ? Math.Min(0.4, 0.06 * Math.Log10(1 + _deadLately)) : 0);   // (scavengers eat the dead)
            // the other real ways to get energy (TODO "Metabolism and energy"): single cells in the deep sea live off the vents' chemicals with no
            // light at all; and with little oxygen in the air, cells that don't eat light ferment what they find
            if (g.Stage <= 1) { if (_wet[i] > 0.8) food += (1 - g.Photo) * 0.25; if (Oxygen < 0.05) food += (1 - g.Photo) * 0.1 * (1 - Oxygen / 0.05); }
            double wet = Weather != null && _wet[i] < 0.6 ? Math.Min(1, _wet[i] * Weather.Rain[i]) : _wet[i];   // on land, rain decides how wet it is
            double water = g.Chem == 2 ? 1 : 0.3 + g.Coat * 0.7 + (0.7 - g.Coat * 0.7) * wet;   // (rock-and-heat life needs no water)   // the wetter the region, the less a tough coat is needed              // dry land needs a tough coat
            double shield = 1 - Radiation * 0.7 * (1 - _wet[i]);                     // without a magnetic shield, life on dry land is burned by the star
            double ice = Weather != null && g.Chem != 1 ? 1 - Weather.Ice[i] * (_wet[i] > 0.6 ? 0.4 : 0.85) : 1;   // (the cold kind lives in the ice)          // ice: hard on land, sea life lives on under it
            double breath = g.Stage >= 3 ? Math.Min(1, 0.05 + Oxygen / 0.02) : 1;      // animals with nerves and more need oxygen in the air
            double salt = Weather != null && Weather.Salt != null && _wet[i] < 0.6 ? 1 - Weather.Salt[i] * (1 - g.Coat) * 0.8 : 1;   // homeostasis: salt draws the water out of a body on land, a tough coat holds it in
            double flood = Weather != null && Weather.Flood != null && _wet[i] < 0.6 ? 1 - Weather.Flood[i] * (1 - g.Fins) * 0.7 : 1;   // a flood on land drowns what can't swim
            // root-partner fungi (TODO "fungi-networks", "fungi-land"): where they branch through the ground, plants are linked and fed by them,
            // a fifth better (and on land, where the first plants needed them, a third)
            double partners = g.Photo > 0.5f && g.Synth == 0 && _fungiNet != null && i < _fungiNet.Length && _fungiNet[i] ? (_wet[i] < 0.6 ? 1.33 : 1.2) : 1;
            // plant defences (TODO "plant-defense": thorns, poisons, bark): grazing animals find less to eat where the plants are armed, and an
            // armed plant grows a little slower for what its arms cost it
            double guard = _plantGuard != null && i < _plantGuard.Length ? _plantGuard[i] : 0, arms = 1;
            if (g.Photo > 0.5f && g.Synth == 0)
            {
                // plant-defense: arms cost growth, but less where the fungal net carries chemical warnings (a plant arms when its neighbours
                // are bitten, not always); and grazers eat kind by kind, so a plant softer than its region's average is eaten more, a harder one less
                double own = (g.Armour + g.Toxin) / 2; bool warned = _fungiNet != null && i < _fungiNet.Length && _fungiNet[i];
                arms = 1 - (warned ? 0.075 : 0.15) * own;
                if (_plantGuard != null && i < _plantGuard.Length) arms *= 1 + 0.2 * Math.Max(-1, Math.Min(1, own - _plantGuard[i]));
                // its way of making food suits its climate (TODO "plant-climate"): CAM in hot dry places, C4 in hot ones, C3 in mild damp ones
                string path = PhotoPath(g); bool hot = _warm[i] > 0.7, dry = _wet[i] < 0.3;
                arms *= path == "CAM" ? (hot && dry ? 1.3 : 0.9) : path == "C4" ? (hot ? 1.15 : 0.95) : (hot && dry ? 0.85 : 1.05);
                // pollinators (TODO "plant-partners"): where small fliers feed among them, plants set more seed
                // onto land (TODO "plant-land"): algae (single cells) stay by water; a plant without a seed's tough coat needs the wet
                if (_wet[i] < 0.6) { if (g.Stage <= 1) arms *= 0.5; if (_wet[i] < 0.3 && g.Coat < 0.4f) arms *= 0.7; }
                if (_pollinated != null && i < _pollinated.Length && _pollinated[i]) arms *= 1.15;
                if (_soilFert != null && i < _soilFert.Length) arms *= _soilFert[i];   // (its soil, rich or poor)
                // fruit: a soft, unpoisoned plant's seeds ride in the grazers that eat its fruit, an eighth better where they walk
                if (_fruited != null && i < _fruited.Length && _fruited[i] && g.Stage >= 2 && g.Toxin < 0.3f) arms *= 1.125;
                // farmed (TODO "plant-farming"): where a people of villages or more lives, its fields are sown and bred, a quarter better
                if (_farmed != null && i < _farmed.Length && _farmed[i]) arms *= 1.25;
            }
            else if (g.Synth == 0 && _farmed != null && i < _farmed.Length && _farmed[i] && CivStepOfGenome(g)) arms *= 1.2;   // (a farming people eats from its fields)
            else if (g.Wings > 0.5f && g.Size < 1f && g.Graze > 0.4f && g.Synth == 0 && _forest != null && i < _forest.Length)
                arms *= 1 + 0.3 * Math.Min(1, _forest[i] + 0.3);   // (and the pollinators are fed by the flowers: the two evolve together)
            else if (g.Stage >= 3 && g.Graze > 0.5f && g.Synth == 0)
            {
                arms = 1 - 0.5 * guard * (1 - g.Defence);
                if (g.Legs >= 0.5f && g.Size >= 0.6f && g.Size <= 2f && _fruited != null && i < _fruited.Length && _fruited[i]) arms *= 1.08;   // (and fed by the fruit it spreads)
                if (_mixedHerd != null && i < _mixedHerd.Length && _mixedHerd[i]) arms *= 1.1;   // (a mixed herd: safer among others' eyes)
            }
            // the micro world's own rules
            // a virus has no cells of its own: it copies only inside hosts, so where there are none it cannot grow (TODO "virus-not-alive")
            if (g.Stage == 0 && g.Synth == 0 && _hosts != null && i < _hosts.Length) arms *= Math.Min(1, _hosts[i] / 20.0);
            // parasites inside (TODO "Parasitism", "bacteria-partners"): single cells that hunt live in the animals of their region, draining them a
            // little (less with defences) and fed well on them
            if (_insideParasites != null && i < _insideParasites.Length)
            {
                if (g.Stage >= 3 && g.Synth == 0) arms *= 1 - 0.12 * _insideParasites[i] * (1 - g.Defence);
                else if (g.Stage == 1 && g.Hunt > 0.5f && g.Synth == 0 && _hosts != null && _hosts[i] > 20) arms *= 1.3;
            }
            // more partners (TODO "Mutualism"): nitrogen fixers, single cells in the soil, feed the plants round them; cleaners, small swimmers,
            // tend the big animals of the sea, both better for it
            if (g.Photo > 0.5f && g.Synth == 0 && _fixers != null && i < _fixers.Length && _fixers[i]) arms *= 1.15;
            if (g.Stage >= 3 && g.Size > 2f && _wet[i] >= 0.6 && g.Synth == 0 && _cleaners != null && i < _cleaners.Length && _cleaners[i]) arms *= 1.08;
            if (g.Stage >= 3 && g.Size < 0.6f && g.Fins > 0.5f && g.Hunt < 0.4f && _wet[i] >= 0.6 && g.Synth == 0) arms *= 1.1;
            // partners inside: animals living among rot-eating microbes carry them as gut partners, a little better fed (TODO "bacteria-partners")
            if (g.Stage >= 3 && g.Synth == 0 && RotShare > 0.3) arms *= 1.05;
            // the great oxidation (TODO "bacteria-oxygen"): as light-eaters fill the air with oxygen, the old cells that never met it (no light, no coat) are poisoned
            if (g.Stage <= 1 && g.Synth == 0 && g.Photo < 0.3f && g.Coat < 0.3f && Oxygen > 0.02) arms *= Math.Max(0.4, 1 - 2.5 * Oxygen);
            // the mind layers acting (TODO "Group AI", "Hive AI"): a group hunts and guards together, a hive packs a colony close
            if (g.Stage >= 3 && g.Speed > 0.4f && g.Eyes > 0.3f && g.Synth == 0) arms *= 1.1;
            if (g.Stage >= 3 && g.Segs >= 5 && g.Legs >= 2.5f && g.Synth == 0) arms *= 1.15;
            bool extreme = _warm[i] > 0.85 || _warm[i] < 0.15 || _wet[i] < 0.1 || (Weather != null && Weather.Salt != null && i < Weather.Salt.Length && Weather.Salt[i] > 0.5);
            if (g.Stage <= 1 && g.Synth == 0 && extreme) arms *= g.Coat > 0.5f ? 1.4 : 0.8;
            // quorum sensing (TODO "Chemical AI for brainless life"): past a crowd, single cells act together (a film, glowing, a joint attack)
            if (g.Stage <= 1 && g.Synth == 0 && _quorum != null && i < _quorum.Length && _quorum[i]) arms *= 1.2;   // (tough single cells, archaea, fill the worst places first: TODO "archaea-extremes")
            if (g.Stage >= 3 && g.Synth == 0 && _wet[i] >= 0.6 && _plankton != null && i < _plankton.Length)
                arms *= 1 + 0.3 * _plankton[i] - (_bloomPoison != null && _bloomPoison[i] ? 0.4 : 0);   // (drifting protists feed the sea; a poisonous bloom kills: TODO "protist-food")
            { var castes = CastesOf(g); if (castes != null) arms *= 1 + 0.05 * castes.Count; }   // (castes: the work divided, the colony does better, more with each caste)
            if (g.Photo < 0.3f && g.Speed < 0.15f && g.Graze > 0.5f && g.Synth == 0 && _farmed != null && i < _farmed.Length && (_farmed[i] || (_hiveHere != null && _hiveHere[i]))) arms *= 1.25;   // (fungi farmed by thinking peoples and by hive insects: TODO "fungi-farming")
            // warm and cold bodies: a warm-blooded body eats a tenth more but the cold hurts it far less
            if (WarmBlooded(g)) { arms *= 0.9; if (_warm[i] < 0.35) arms *= 1.5; }
            else if (g.Stage >= 3 && g.Synth == 0 && WarmthAt(i) < 0.3) arms = Math.Max(arms, 0.5);   // (seasons: cold-blooded life sleeps through the cold, hibernating, not dying of it)
            return Math.Max(0, heat) * food * water * shield * breath * ice * Math.Max(0, salt) * Math.Max(0, flood) * partners * arms;
        }

        /// <summary>One step of the planet's life: growth, competition, spread to neighbours, new species. <paramref name="years"/> long.</summary>
        /// <summary>Held while the life is stepped or read: the world steps it on its own thread while the screen reads it.</summary>
        public readonly object Gate = new object();
        /// <summary>Kinds a god has steadied (Steady genes): their new kinds keep their parent's letters.</summary>
        public readonly HashSet<int> Steady = new HashSet<int>();
        /// <summary>Regions a god has made sanctuaries: no miracle's kill and no disaster reaches them.</summary>
        public readonly HashSet<int> Shielded = new HashSet<int>();
        /// <summary>Changes when the life's cover on the ground may look different (every 20 steps), so the ground's colour is read again.</summary>
        public int CoverVersion { get; private set; }
        private int _coverSteps;
        public void Step(double years) { lock (Gate) { StepLocked(years); CountRotters(); _deadLately *= Math.Exp(-years / 2000.0 * RotShare); } if (Sparks > 0 && ++_coverSteps % 20 == 0) CoverVersion++; }
        private void StepLocked(double years)
        {
            if (Sparks == 0) { Years += years; return; }
            Years += years; _drifted.Clear(); _took.Clear();
            ClimateShock(years); NaturalDisasters(years); Fossils(years); MachineCores(); if (_soaked != null) { double dry = Math.Exp(-years / 300.0); for (int q = 0; q < _soaked.Length; q++) _soaked[q] *= dry; } FarmBreed(years); ArmsRace(years); Meetings(years); BuildInSpace(years); StageSteps100(); PeoplePowers(years); GroupEvents(); PeopleGoals(years); Crowding(years); MeetEndings(years); LayCoal(years); BurnCoal(years);
            var add = new List<KeyValuePair<int, KeyValuePair<int, double>>>();
            for (int i = 0; i < _cells.Length; i++)
            {
                var cell = _cells[i]; if (cell.Count == 0) continue;
                var keys = Sorted(cell);
                // the food web of this region: how much plant-like life there is to graze, how much animal life to hunt,
                // and how hard each is being eaten
                double pm = 0, gm = 0, am = 0, hm = 0;
                foreach (int id in keys)
                {
                    var g0 = All[id].G; double n0 = cell[id]; if (g0.Synth == 1) continue;
                    pm += n0 * g0.Photo; gm += n0 * g0.Graze; hm += n0 * g0.Hunt; am += n0 * (1 - g0.Photo);
                }
                var web = new Web { Nutrients = Nutrients(i) * Room / (pm + Room), Plants = pm / (pm + gm + 1), Prey = am / (am + 10 * hm + 1), Hunters = hm / (hm + 1),   // (energy lost at each step, TODO "Trophic levels": a hunter needs ten times its crowd in prey)
                   
                    Grazed = 0.5 * gm / (pm + gm + 1), Hunted = 0.6 * hm / (am + hm + 1) };
                // thinking life harvests for its god (the creator: "later on u get the intelligent sure intelligences using their powers to harvest
                // life for you"): where a thinking kind lives, its hunting, farming and herding take a share of the other life there, and those
                // deaths pay souls as any natural death does; the more of them, the more they take (up to a twentieth a thousand years)
                // war: where thinking kinds of different lines share a region (settlers from other worlds and galaxies among them), each wears the
                // others down; the one with more crowds and stronger armour loses less (TODO "War across galaxies")
                {
                    var lines = new Dictionary<int, double>(); foreach (int wid in keys) { var ws = All[wid]; if (ws.Spoke >= 0 && ws.G.Synth == 0 && cell.ContainsKey(wid)) { double h; lines.TryGetValue(ws.Root, out h); lines[ws.Root] = h + cell[wid]; } }
                    bool allies = true; foreach (int wid in keys) { var ws = All[wid]; if (ws.Spoke >= 0 && ws.G.Synth == 0 && cell.ContainsKey(wid) && GovKind(ws) <= 0) { allies = false; break; } }   // (free peoples together are allies)
                    if (lines.Count >= 2 && !allies)
                    {
                        double total = 0; foreach (var v in lines.Values) total += v; string wk = "";
                        // what kind of war it is: by how far its fighters have climbed (raids among tribes ... wars between the stars)
                        if (Wars.Count > 0)
                        {
                            int top = 0, into = (CivSteps.Length - 1) * StepsPerCivStep + 40, first = -1, second = -1; foreach (int wid in keys) { var ws = All[wid]; if (ws.Spoke < 0 || ws.G.Synth == 1 || !cell.ContainsKey(wid)) continue; top = Math.Max(top, Math.Max(0, ws.Steps) + TravelStep(ws) / 2); if (first < 0) first = ws.Root; else if (ws.Root != first && second < 0) second = ws.Root; }
                            int wi = Math.Max(0, Math.Min(Wars.Count - 1, Wars.Count * top / Math.Max(1, into)));
                            LastWar = "line " + first + " against line " + second + ": " + Wars[wi]; wk = Wars[wi].ToLowerInvariant();
                        }
                        foreach (int wid in keys)
                        {
                            var ws = All[wid]; if (ws.Spoke < 0 || ws.G.Synth == 1 || !cell.ContainsKey(wid)) continue;
                            double enemy = total - lines[ws.Root], loss = Math.Min(0.4, 0.04 * (years / 1000.0) * (enemy / Math.Max(1, total)) * (1 - 0.5 * ws.G.Armour));
                            // who wins (TODO "War": tech and government in who wins): a people knowing more tech than the best of its foes loses
                            // less (up to half), a harsh rule throws its people at the war (loses a fifth less)
                            // and the war's kind acts its own way: a siege is hard on attackers where the defenders hold
                            // a walled hill; a blockade starves the side with the fewer crowds; a world or star war is fought everywhere at once
                            { string nw; int mine = TechKnown(ws, out nw), best = 0; foreach (int eid in keys) { var es = All[eid]; if (es.Root == ws.Root || es.Spoke < 0 || es.G.Synth == 1 || !cell.ContainsKey(eid)) continue; string n2; best = Math.Max(best, TechKnown(es, out n2)); }
                              if (mine > best) loss *= Math.Max(0.5, 1 - 0.02 * (mine - best)); else if (best > mine) loss *= Math.Min(1.5, 1 + 0.02 * (best - mine)); }
                            if (GovKind(ws) < 0) loss *= 0.8;
                            // conquest acting in its wars (TODO "Species AI"): a people set on conquest fights to win, losing a fifth less, and
                            // its foes a fifth more
                            if (GoalOf(ws) == "conquer") loss *= 0.8;
                            { bool facing = false; foreach (int eid in keys) { var es = All[eid]; if (es.Root != ws.Root && es.Spoke >= 0 && es.G.Synth == 0 && cell.ContainsKey(eid) && GoalOf(es) == "conquer") { facing = true; break; } } if (facing) loss *= 1.2; }
                            if (wk.Contains("siege") && HillAt(i)) loss *= lines[ws.Root] >= total / 2 ? 0.6 : 1.3;
                            if (wk.Contains("blockade") && lines[ws.Root] < total / 2) loss *= 1.4;
                            if (wk.Contains("world") || wk.Contains("star") || wk.Contains("total")) loss *= 1.5;
                            double was = cell[wid], take = was * loss; if (take > 0) { cell[wid] = was - take; Died(wid, take); }
                        }
                    }
                }
                double thinkers = 0; foreach (int tid in keys) { var tg = All[tid]; if (tg.Spoke >= 0 && tg.G.Synth == 0) thinkers += cell[tid]; }
                if (thinkers > 0)
                {
                    int hs = -1; foreach (int tid in keys) { var tg = All[tid]; if (tg.Spoke >= 0 && tg.G.Synth == 0) hs = Math.Max(hs, HarvestStepOf(tg)); }
                    double share = Math.Min(0.5, 0.05 * (years / 1000.0) * Math.Min(1, thinkers / 10) * HarvestWeight(hs));   // (harder at each harvest step, the big jumps most)
                    foreach (int oid in keys) { var og = All[oid]; if (og.Spoke >= 0 || og.G.Synth == 1 || !cell.ContainsKey(oid)) continue; double was = cell[oid], take = was * share; if (take <= 0) continue; cell[oid] = was - take; Died(oid, take); }
                }
                double viruses = 0; foreach (int vid in keys) { var vg = All[vid].G; if (vg.Stage == 0 && vg.Synth == 0) viruses += cell[vid]; }   // (the replicators here: the viruses of the region's life)
                foreach (int id in keys)
                {
                    if (!cell.ContainsKey(id)) continue;                                // (killed by a machine kind earlier this step)
                    var sp = All[id]; double n = cell[id]; double n0 = n;
                    if (sp.G.Synth == 1) { StepMachine(sp, i, cell, years, add); continue; }
                    double f = Fit(sp.G, i, web);
                    // grows where it finds food and fits the conditions, and is eaten by what grazes or hunts it; rates are per thousand years, worked out exactly for any step
                    double kyr = years / 1000.0, care = sp.G.Stage >= 3 ? Math.Min(1, (sp.G.Size / 3 + sp.G.Head) / 2) : 0, r = -0.02 * Math.Min(1, 50 / Math.Max(1, LifespanYears(sp.G))) + (sp.G.Stage >= 3 && sp.G.Synth == 0 ? (WarmBlooded(sp.G) ? -0.01 : 0.01) : 0) + (f * (Kept.ContainsKey(id) ? 1.2 : 1) * 0.6 * (1.15 - 0.3 * care) - 0.08 - Eaten(sp.G, web) * (1 - 0.4 * care)) * (sp.G.Stage <= 1 && sp.G.Synth == 0 ? 2 : 1);   // (single cells split fast: booms when there is food, crashes when it runs out, TODO "bacteria-fast")
                    // parental care (TODO "Parental care: from none (millions of eggs) to long care (few young), set by the genes"): big-bodied,
                    // big-headed kinds raise fewer young but lose far fewer of them; small simple ones breed fast and lose most
                    // plagues: viruses spread fastest through crowded kinds; a kind's defences (immunity) slow them ("dense populations let viruses spread fast; immunity, isolation and medicine slow them")
                    // succession (TODO "Succession: bare rock, then lichen and moss, grass, bushes, forest; after a fire or flood it starts again"): on
                    // ground with few producers yet, the light-eaters come first and grow fast; grazers and hunters wait until there is green to eat
                    if (sp.G.Stage >= 2)
                    {
                        double prod = 0; foreach (int pid in keys) if (cell.ContainsKey(pid) && All[pid].G.Photo > 0.5f) prod += cell[pid];
                        if (prod < 2) r += sp.G.Photo > 0.5f ? 0.05 : -0.04;
                    }
                    // invasive (TODO "Invasive species: life carried to a new place can take over where nothing eats it"): a kind newly arrived from
                    // elsewhere (settlers, life lured or migrating, a crowd that just spread in: still a small crowd here) where no hunter lives grows unchecked
                    if (n < 1 && sp.G.Stage >= 2 && web.Hunted < 0.05 && Sorted(cell).Count > 1) r += 0.05;
                    // one niche, one kind (TODO "Niches: each species fills its own way of living; two cannot share one for long"): a kind living the
                    // same way as a bigger crowd beside it (the same stage, eating the same way) slowly loses out to it
                    foreach (int oid in keys)
                    {
                        if (oid == id || !cell.ContainsKey(oid)) continue; var og = All[oid].G;
                        if (og.Stage == sp.G.Stage && og.Synth == sp.G.Synth && Math.Abs(og.Photo - sp.G.Photo) < 0.15 && Math.Abs(og.Graze - sp.G.Graze) < 0.15 && Math.Abs(og.Hunt - sp.G.Hunt) < 0.15 && cell[oid] > n * 1.5) { r -= 0.03; break; }
                    }
                    // amensalism (-/0, TODO "a mould's poison killing bacteria"): a poisonous many-celled kind beside single cells harms them for nothing
                    if (sp.G.Stage <= 1 && sp.G.Synth == 0) foreach (int oid in keys) { if (oid != id && cell.ContainsKey(oid) && All[oid].G.Stage >= 2 && All[oid].G.Toxin > 0.5f) { r -= 0.03 * (1 - sp.G.Defence); break; } }
                    // partnerships (TODO "Mutualism", "Parasitism"): a plant-like kind and a winged grazer sharing a region help each other (pollinator
                    // and flower, +/+); a small hunter on a big kind lives off it slowly, a long drain unlike a hunter's quick kill (+/-)
                    if (sp.G.Stage >= 2 && sp.G.Synth == 0)
                    {
                        bool plant = sp.G.Photo > 0.5f, flier = sp.G.Wings > 0.4f && sp.G.Graze > 0.4f, small = sp.G.Hunt > 0.5f && sp.G.Size < 0.8f;
                        foreach (int oid in keys)
                        {
                            if (oid == id || !cell.ContainsKey(oid)) continue; var og = All[oid].G; if (og.Synth == 1 || og.Stage < 2) continue;
                            if ((plant && og.Wings > 0.4f && og.Graze > 0.4f) || (flier && og.Photo > 0.5f)) { r += 0.03; break; }
                            if (plant && sp.G.Branch < 0.3f && sp.G.Size < 1f && og.Photo > 0.5f && og.Branch > 0.6f) { r += 0.02; break; }   // commensal (+/0): small plants growing on big branching ones, the tree untouched
                            if (small && og.Size > 1.6f) { r += 0.02; break; }                                         // the parasite gains
                            if (og.Hunt > 0.5f && og.Size < 0.8f && sp.G.Size > 1.6f) { r -= 0.02 * (1 - sp.G.Defence); break; }   // the host is drained
                        }
                    }
                    // towns and cities grow along coasts and rivers (TODO "city-terrain"): a thinking kind does best where land meets water
                    if (sp.Spoke >= 0) r += 0.06 * Math.Max(0, 1 - Math.Abs(_wet[i] - 0.5) * 2) + (Surface != null && Surface.RiverMud != null ? Math.Min(0.04, Surface.RiverMud[i]) : 0);
                    if (viruses > 0 && sp.G.Stage > 0 && sp.G.Synth == 0) { double fit = 0; foreach (int vid in keys) { if (!cell.ContainsKey(vid)) continue; var vg = All[vid].G; if (vg.Stage == 0 && vg.Synth == 0 && Math.Abs(vg.Surface - sp.G.Surface) <= 3) fit += cell[vid]; } if (fit > 0) r -= 0.05 * Math.Log10(1 + fit) * Math.Min(1, n / 20) * (1 - sp.G.Defence) * (sp.Spoke >= 0 && CivStep(sp) >= 3 ? 0.33 : 1); }   // (only the viruses whose spikes fit its surface infect it, TODO "virus-host-range"; a people of towns and up has medicine, a third the plague, "virus-plagues")
                    n *= Math.Exp(Math.Max(-4, Math.Min(4, r * kyr)));
                    if (All.Count == 1 && n < 0.5) n = 0.5;                            // the only life on the world: one long step of hard times can't wipe it out at once (a god's kill or a disaster still can)
                    if (n < 0.05)
                    {
                        // a keystone lost (TODO "Keystone species: some species hold a whole system together; lose them and it collapses"): when the
                        // region's biggest producer dies out there, the life that leaned on it crashes too
                        bool keystone = sp.G.Photo > 0.5f && sp.G.Synth == 0; if (keystone) foreach (int kid in keys) if (kid != id && cell.ContainsKey(kid) && All[kid].G.Photo > 0.5f && cell[kid] > n0) { keystone = false; break; }
                        cell.Remove(id);
                        if (keystone && n0 > 2) foreach (int kid in new List<int>(cell.Keys)) { if (All[kid].G.Photo > 0.5f || All[kid].G.Synth == 1) continue; double was = cell[kid], take = was * 0.3; cell[kid] = was - take; Died(kid, take); }
                        continue;
                    }
                    cell[id] = n;
                    // a hive grown past half its region's room swarms (TODO "Hive AI": swarming): a share flies off to found a colony next door
                    if (sp.G.Stage >= 3 && sp.G.Segs >= 5 && sp.G.Legs >= 2.5f && sp.G.Synth == 0 && n > Room * 0.5)
                    { int sw = Neighbour(i); double go = n * 0.2; cell[id] = n - go; double had; _cells[sw].TryGetValue(id, out had); _cells[sw][id] = had + go; n = cell[id]; }
                    // spreading: a share drifts into a neighbouring region, faster in water
                    if (_rng.NextDouble() < 1 - Math.Exp(-kyr * 0.6 * (0.5 + _wet[i] + (sp.G.Photo < 0.3f && sp.G.Speed < 0.15f && sp.G.Graze > 0.5f && sp.G.Synth == 0 ? 0.6 : sp.G.Speed)) * Recovery * (GoalOf(sp) == "spread" ? 1.5 : 1) * (sp.Spoke >= 0 && sp.G.Synth == 0 ? 1 + 0.3 * CivStep(sp) : 1)))   // (a people's reach grows with its transport: pack animals, carts, ships, railways, cars, aeroplanes: TODO "animal husbandry, trains, cars and aeroplanes")   // (fungi spread by spores on wind and water, and their mycelium through the ground: as far as a fast animal, TODO "fungi-spread")   // (faster into a world emptied by a mass extinction)
                    {
                        int j = Neighbour(i);
                        // response to the world round it (TODO "Response to stimuli: moving toward food and light, away from poison and danger"): a
                        // kind that moves (or senses: eyes) heads for the neighbouring region that suits it best, not a random one
                        if (sp.G.Speed > 0.4f || sp.G.Eyes > 0.4f) { double bf = -1; foreach (int k2 in Near[i]) { double f2 = Fit(sp.G, k2, Web.Open(Nutrients(k2))); if (f2 > bf) { bf = f2; j = k2; } } }
                        if (Fit(sp.G, j, Web.Open(Nutrients(j))) >= 0.12)              // spreads only where the nutrients and conditions suit it
                        {
                            // across a barrier (sea to land, land to sea: their wetness far apart), the few that cross are cut off from their kind
                            // and, now and then, become a new kind there (allopatric speciation, TODO "Speciation: groups cut off by seas,
                            // mountains or distance become new species")
                            int sid = id;
                            bool apart = !cell2Has(j, id); if (apart) foreach (int nb in Near[j]) if (nb != i && cell2Has(nb, id)) { apart = false; break; }   // (reaching a region with none of its kind round it: cut off by distance)
                            bool range = Mountains(i, j);   // (a mountain range between them: a big jump in the ground's height)
                            if (sp.G.Synth == 0 && ((Math.Abs(_wet[i] - _wet[j]) > 0.45 && _rng.NextDouble() < 0.25) || ((apart || range) && _rng.NextDouble() < 0.1)))   // (across a barrier, or far from its own: TODO "Speciation")
                            {
                                var ng = Dna.Write(Genome.Mutate(sp.G, _rng, 2)).Replicate(_rng, 0.01).Read(sp.G); sid = _nextId++;
                                All.Add(sid, new Species { Id = sid, Parent = id, Root = sp.Root, G = ng, Born = Years, Steps = sp.Steps + 1, Spoke = sp.Spoke });
                                if (Events != null) Events.Emit(EventTick, "species.new", WorldValue.OfId(Frame), WorldValue.Of((long)sid), WorldValue.Of((long)id));
                            }
                            add.Add(new KeyValuePair<int, KeyValuePair<int, double>>(j, new KeyValuePair<int, double>(sid, Math.Min(n * 0.2, 1))));
                        }
                        // (a spread that fails leaves the species free to speciate below: it used to skip that)
                    }
                    // a new species: copies drift far enough from the parent (about once in two million years per region)
                    if (n > 2 && _rng.NextDouble() < (1 - Math.Exp(-kyr * 0.0005)) / keys.Count)
                    {
                        var g = Genome.Mutate(sp.G, _rng, sp.G.Stage == 0 ? 9 : 3);       // the traits drift a little... (viruses, RNA copiers, three times as fast: TODO "virus-mutation")
                        var strand = Steady.Contains(id) ? Dna.Write(g) : Dna.Write(g).Replicate(_rng, 0.005 * (1 + Math.Min(20, Burst)) * (1 + Math.Min(4, 2 / Math.Max(0.5, n))));   // (genetic drift: a small group's letters change more by chance)
                        if (g.Stage >= 2 && _rng.NextDouble() < 0.2)                       // many-celled life breeds with two parents: now and then the new kind's strand is crossed with a close kind's living here
                            foreach (int mid in cell.Keys) { var m = All[mid]; if (mid != id && m.G.Stage == g.Stage && m.G.Synth == g.Synth && Dna.Distance(strand, Dna.Write(m.G)) < 60) { strand = Dna.Cross(strand, Dna.Write(m.G), _rng); break; } }
                        if (g.Stage == 1 && g.Synth == 0 && _rng.NextDouble() < 0.3)    // single cells trade genes sideways with another kind of cells here (TODO "bacteria-gene-swap")
                            foreach (int bid in cell.Keys) { var b = All[bid]; if (bid != id && b.G.Stage == 1 && b.G.Synth == 0) { strand.Transfer(Dna.Write(b.G), _rng); break; } }
                        if (_rng.NextDouble() < 0.1)                                      // now and then a virus living here has carried a gene in
                            foreach (int vid in cell.Keys) { var v = All[vid]; if (v.G.Stage == 0 && vid != id) { strand.Transfer(Dna.Write(v.G), _rng); break; } }
                        g = strand.Read(g);
                        // now and then a lineage climbs one step up the ladder of life; never skipping a step
                        int steps = sp.Steps + 1;                                         // this new species is one more step of its line
                        if (g.Stage < StageNames.Length - 1 && steps >= StageSteps[g.Stage] && _rng.NextDouble() < 0.2 * (g.Stage >= 3 && (g.Photo > 0.5f || g.Speed < 0.1f) ? 0.2 : 1))   // (any line can climb to a mind, TODO "mind-any-line": animals most often; light-eaters and rooted networks, plants and fungi, a fifth as often past nerves)
                        { g.Stage++; g.Size = Math.Min(3f, g.Size * 1.6f); Climbs++; steps = 0; }   // a climb starts the count again
                        g.R = Math.Max(0.1f, Math.Min(1, sp.G.R + _rng.Range(-0.2f, 0.2f))); g.G = Math.Max(0.1f, Math.Min(1, sp.G.G + _rng.Range(-0.2f, 0.2f))); g.B = Math.Max(0.1f, Math.Min(1, sp.G.B + _rng.Range(-0.2f, 0.2f)));
                        StarColour(ref g);
                        if (g.Stage >= 3)                                                 // sexual selection: mates choose, so the lines with nerves and more grow bolder colours and displays, line by line
                        { Func<float, float> bold = v => Math.Max(0.05f, Math.Min(1f, 0.5f + (v - 0.5f) * 1.06f)); g.R = bold(g.R); g.G = bold(g.G); g.B = bold(g.B); g.Tail = Math.Min(1f, g.Tail + 0.01f); }                                                // (light-eating life takes the colour its star's light gives it)
                        int nid = _nextId++;
                        if (Events != null) Events.Emit(EventTick, "species.new", WorldValue.OfId(Frame), WorldValue.Of((long)nid), WorldValue.Of((long)id));
                        All.Add(nid, new Species { Id = nid, Parent = id, Root = sp.Root, G = g, Born = Years, Steps = steps, Spoke = sp.G.Stage >= StageNames.Length - 1 ? sp.Spoke : g.Stage >= StageNames.Length - 1 ? Years : -1 });
                        add.Add(new KeyValuePair<int, KeyValuePair<int, double>>(i, new KeyValuePair<int, double>(nid, n * 0.1)));
                    }
                }
            }
            // competition: a region holds only so much of each way of living. Each stage competes with its own kind
            // (cells with cells, animals with animals), so new kinds of life find room beside the old instead of being crowded out.
            var totals = new double[StageNames.Length];
            for (int i = 0; i < _cells.Length; i++)
            {
                var cell = _cells[i]; if (cell.Count == 0) continue;
                Array.Clear(totals, 0, totals.Length);
                foreach (int id in Sorted(cell)) if (All[id].G.Synth != 1) totals[All[id].G.Stage] += cell[id];
                bool over = false; foreach (double t in totals) if (t > Room) over = true;
                if (!over) continue;
                var ids = Sorted(cell);
                foreach (int id in ids)
                {
                    if (All[id].G.Synth == 1) continue; double t = totals[All[id].G.Stage]; if (t <= Room) continue;
                    double nn = cell[id] * Room / t; if (nn < 0.05) cell.Remove(id); else cell[id] = nn;
                }
            }
            foreach (var a in add)
            {
                var cell = _cells[a.Key];
                double have; cell.TryGetValue(a.Value.Key, out have);
                cell[a.Value.Key] = have + a.Value.Value;
                if (cell.Count > MaxPerRegion)
                {
                    int least = -1; double ln = double.MaxValue;
                    foreach (int id in Sorted(cell)) if (cell[id] < ln) { ln = cell[id]; least = id; }
                    cell.Remove(least);
                }
            }
            // totals and extinctions
            foreach (var sp in All.Values) sp.Total = 0;
            foreach (var cell in _cells) foreach (int id in Sorted(cell)) All[id].Total += cell[id];
            int before = TopStage;
            Alive = 0; TopStage = 0; double crowds = 0; Machines = 0;
            var gone = new List<int>();
            var order = new List<int>(All.Keys); order.Sort();
            foreach (int sid in order) { var sp = All[sid]; sp.Extinct = sp.Total <= 0; if (sp.Extinct) gone.Add(sp.Id); else { Alive++; if (sp.G.Synth == 1) { Machines += sp.Total; continue; } crowds += sp.Total; if (sp.G.Stage > TopStage) TopStage = sp.G.Stage; } }
            foreach (int id in gone) { Extinct[id] = All[id]; All.Remove(id); if (Events != null) Events.Emit(EventTick, "species.extinct", WorldValue.OfId(Frame), WorldValue.Of((long)id)); }
            LifeCrowds = crowds;
            _peakAlive = Math.Max(Alive, _peakAlive + (Alive - _peakAlive) * Math.Min(1, years / 5e6));   // (the peak fades to today's over some millions of years)
            MakeMachines();
            Producers = 0; Microbes = 0; foreach (int sid in order) { Species sp; if (!All.TryGetValue(sid, out sp)) continue; if (sp.G.Photo > 0.5f) Producers += sp.Total; if (sp.G.Stage <= 1) Microbes += sp.Total; }
            if (TopStage > before) _stageReached = Years;
            if (Events != null)
            {
                // a new stage of life on this world (the game's milestones and powers hear it), and the census (the score hears it)
                // every one of the 100 stages, not 7 (TODO "The life sim runs all 100 stages, not 7"): each kind's game stage climbs between its
                // code stage's number and the next as its line takes the steps toward it; speaking peoples climb 89 to 100 by their ages and travel
                int topGame = 0; foreach (var sp in All.Values) if (sp.G.Synth == 0) topGame = Math.Max(topGame, GameStageOf(sp));
                for (int gs = _topGame + 1; gs <= topGame; gs++) Events.Emit(EventTick, "stage.reached", WorldValue.OfId(Frame), WorldValue.Of((long)gs));
                if (topGame > _topGame) _topGame = topGame;
                Events.Emit(EventTick, "life.census", WorldValue.OfId(Frame), WorldValue.Of(crowds), WorldValue.Of((long)Alive));
                if (Machines > 0) Events.Emit(EventTick, "synthetic.census", WorldValue.OfId(Frame), WorldValue.Of(Machines), WorldValue.Of(years));
            }
            Souls += crowds * SoulsPerCrowdYear * years;
        }

        /// <summary>The whole life of this planet as a save chunk ("LIFE"): its clock, its species and where each one lives.
        /// The regions' warmth, wetness and light are not saved; they come from the planet's own ground.</summary>
        public Chunk Save()
        {
            var ms = new System.IO.MemoryStream(); var o = new System.IO.BinaryWriter(ms);
            o.Write(Years); o.Write(Sparks); o.Write(Souls); o.Write(Climbs); o.Write(_nextId); o.Write(_stageReached);
            foreach (var u in _rng.State) o.Write(u);
            o.Write(All.Count);
            foreach (var sp in All.Values)
            {
                o.Write(sp.Id); o.Write(sp.Parent); o.Write(sp.Root); o.Write(sp.Born); o.Write(sp.Total); o.Write(sp.Spoke); o.Write(sp.Steps);
                SaveFile.WriteFields(o, sp.G);
            }
            o.Write(_cells.Length);
            foreach (var cell in _cells) { o.Write(cell.Count); foreach (var kv in cell) { o.Write(kv.Key); o.Write(kv.Value); } }
            o.Write(Extinct.Count);
            foreach (var sp in Extinct.Values) { o.Write(sp.Id); o.Write(sp.Parent); o.Write(sp.Root); o.Write(sp.Born); o.Write(sp.Spoke); SaveFile.WriteFields(o, sp.G); }
            o.Write(_peakAlive); o.Write(FossilsFound); o.Write(_shockWarm); o.Write(_shockO2);   // (version 4: recovery's peak, fossils found, the climate life knows)
            o.Write(_civWas != null); if (_civWas != null) for (int i = 0; i < _civWas.Length; i++) { o.Write(_civWas[i]); o.Write(_ruin[i]); o.Write(_ruinStep[i]); }   // (version 5: ruins)
            o.Write(RuinsResettled);
            o.Write(Coal);   // (version 6: the coal laid down)
            o.Write(Chalk);  // (version 7: the chalk)
            o.Write(_topGame);  // (version 8: the highest of the 100 stages told)
            o.Write(LastEnding ?? ""); o.Write(CoalBurnedAll); o.Write(_revolutions.Count); foreach (var kv in _revolutions) { o.Write(kv.Key); o.Write(kv.Value); } o.Write(Revolutions);   // (version 9: the last end, coal burned, revolutions)
            o.Write(Built.Count); foreach (var kv in Built) { o.Write(kv.Key); o.Write(kv.Value); }   // (version 10: what stands in space)
            o.Write(Colonies.Count); foreach (var kv in Colonies) { o.Write(kv.Key); o.Write(kv.Value); }   // (version 11: the colonies' kinds, the god's chosen tech families)
            o.Write(_volcanic.Count); foreach (int v in _volcanic) o.Write(v);   // (version 12: the volcanic soils)
            o.Write(ColonyLinks.Count); foreach (var cl in ColonyLinks) { o.Write(cl[0]); o.Write(cl[1]); o.Write(cl[2]); }   // (version 13: the colony links)
            o.Write(Outbound.Count); foreach (var ob in Outbound) { o.Write(ob[0]); o.Write(ob[1]); }   // (version 14: colonists waiting for worlds not yet open)
            o.Write(Favoured.Count); foreach (var kv in Favoured) { o.Write(kv.Key); o.Write(kv.Value); double fp; _favourPush.TryGetValue(kv.Key, out fp); o.Write(fp); }
            o.Flush();
            return new Chunk { Name = "LIFE", Version = 14, Data = ms.ToArray() };
        }

        /// <summary>Puts back the life saved by <see cref="Save"/>, on the same planet.</summary>
        public void Load(Chunk c)
        {
            if (c.Name != "LIFE" || c.Version > 14) throw new System.IO.InvalidDataException("not a life chunk this game can read");
            var r = new System.IO.BinaryReader(new System.IO.MemoryStream(c.Data));
            Years = r.ReadDouble(); Sparks = r.ReadInt32(); Souls = r.ReadDouble(); Climbs = r.ReadInt32(); _nextId = r.ReadInt32(); _stageReached = r.ReadDouble();
            _rng.SetState(new[] { r.ReadUInt64(), r.ReadUInt64(), r.ReadUInt64(), r.ReadUInt64() });
            All.Clear();
            int n = r.ReadInt32();
            for (int i = 0; i < n; i++)
            {
                var sp = new Species { Id = r.ReadInt32(), Parent = r.ReadInt32(), Root = r.ReadInt32(), Born = r.ReadDouble(), Total = r.ReadDouble(), Spoke = r.ReadDouble() };
                if (c.Version >= 3) sp.Steps = r.ReadInt32();
                sp.G = SaveFile.ReadFields<Genome>(r);
                All[sp.Id] = sp;
            }
            int regions = r.ReadInt32();
            if (regions != _cells.Length) throw new System.IO.InvalidDataException("this life was saved on a planet with " + regions + " regions");
            for (int i = 0; i < regions; i++) { _cells[i].Clear(); int m = r.ReadInt32(); for (int k = 0; k < m; k++) { int id = r.ReadInt32(); _cells[i][id] = r.ReadDouble(); } }
            Extinct.Clear();
            if (c.Version >= 2) { int e = r.ReadInt32(); for (int i = 0; i < e; i++) { var sp = new Species { Id = r.ReadInt32(), Parent = r.ReadInt32(), Root = r.ReadInt32(), Born = r.ReadDouble(), Spoke = r.ReadDouble(), Extinct = true }; sp.G = SaveFile.ReadFields<Genome>(r); Extinct[sp.Id] = sp; } }
            if (c.Version >= 4) { _peakAlive = r.ReadDouble(); FossilsFound = r.ReadInt32(); _shockWarm = r.ReadDouble(); _shockO2 = r.ReadDouble(); }
            else { _peakAlive = 0; FossilsFound = 0; _shockWarm = double.NaN; _shockO2 = double.NaN; }
            _civWas = null; _ruin = null; _ruinStep = null; RuinsResettled = 0;
            if (c.Version >= 5)
            {
                if (r.ReadBoolean()) { _civWas = new int[_cells.Length]; _ruin = new double[_cells.Length]; _ruinStep = new int[_cells.Length]; for (int i = 0; i < _cells.Length; i++) { _civWas[i] = r.ReadInt32(); _ruin[i] = r.ReadDouble(); _ruinStep[i] = r.ReadInt32(); } }
                RuinsResettled = r.ReadInt32();
            }
            Coal = c.Version >= 6 ? r.ReadDouble() : 0; Chalk = c.Version >= 7 ? r.ReadDouble() : 0; _topGame = c.Version >= 8 ? r.ReadInt32() : 0;
            if (c.Version >= 9) { string le = r.ReadString(); LastEnding = le.Length > 0 ? le : null; CoalBurnedAll = r.ReadDouble(); _revolutions.Clear(); int nr = r.ReadInt32(); for (int q = 0; q < nr; q++) { int k = r.ReadInt32(); _revolutions[k] = r.ReadInt32(); } Revolutions = r.ReadInt32(); }
            Built.Clear(); if (c.Version >= 10) { int nb = r.ReadInt32(); for (int q = 0; q < nb; q++) { string k = r.ReadString(); Built[k] = r.ReadInt32(); } }
            Colonies.Clear(); Favoured.Clear(); _favourPush.Clear();
            if (c.Version >= 11) { int nc = r.ReadInt32(); for (int q = 0; q < nc; q++) { int k = r.ReadInt32(); Colonies[k] = r.ReadString(); } _volcanic.Clear(); if (c.Version >= 12) { int nv = r.ReadInt32(); for (int q = 0; q < nv; q++) _volcanic.Add(r.ReadInt32()); } ColonyLinks.Clear(); if (c.Version >= 13) { int nl2 = r.ReadInt32(); for (int q = 0; q < nl2; q++) ColonyLinks.Add(new[] { r.ReadInt64(), r.ReadInt64(), r.ReadInt64() }); } Outbound.Clear(); if (c.Version >= 14) { int no = r.ReadInt32(); for (int q = 0; q < no; q++) Outbound.Add(new[] { r.ReadInt64(), r.ReadInt64() }); } int nf = r.ReadInt32(); for (int q = 0; q < nf; q++) { int k = r.ReadInt32(); Favoured[k] = r.ReadString(); _favourPush[k] = r.ReadDouble(); } }
            Alive = 0; TopStage = 0;
            foreach (var sp in All.Values) { Alive++; if (sp.G.Stage > TopStage) TopStage = sp.G.Stage; }
        }

        /// <summary>A disaster at a spot (a great eruption or quake): kills a share of the life in that region and half that in
        /// its neighbours. A share of a half or more also darkens and cools the whole world, so everywhere loses some.</summary>
        public void Disaster(double x, double y, double z, double share)
        {
            int i = RegionAt(x, y, z);
            Kill(i, share);
            foreach (int j in Near[i]) Kill(j, share * 0.5);
            if (share >= 0.5) for (int k = 0; k < _cells.Length; k++) Kill(k, 0.15);
        }

        // the real causes of mass extinctions besides impacts (TODO "extinct-triggers"): the world warming or cooling fast (a supervolcano's
        // years of dark, a runaway greenhouse, an ice age: whatever moves the air's warmth) and the oxygen falling fast. Life adapts to a slow
        // change; a change of more than a few degrees within some thousands of years kills a share of every region, and oxygen lost fast
        // suffocates animals (nerves and up)
        // fossils (TODO "extinct-fossils"): every kind that died out leaves its fossils in the rock; a thinking kind that digs (any mining
        // reach) finds them, the more the deeper it digs and the more life has died out, and each find teaches it: a step up its ladder
        public int FossilsFound { get; private set; }
        private void Fossils(double years)
        {
            if (Extinct.Count == 0) return;
            double richness = Math.Log(1 + Extinct.Count);
            foreach (int id in Sorted(All.Keys))
            {
                var sp = All[id]; double reach = MiningKm(sp); if (reach <= 0) continue;
                if (_rng.NextDouble() < 1 - Math.Exp(-years / 200000.0 * richness * Math.Min(3, 1 + Math.Log10(1 + reach * 100)))) { sp.Steps++; FossilsFound++; }
            }
        }

        // thinking species as a cause of mass extinction (TODO "extinct-triggers"): where a civilisation lives it takes the land, hunts and
        // spreads its own (habitat loss, overhunting, invasives), so the wild kinds in its regions dwindle: more the higher it has climbed
        // (towns and up; cities and space the most) and the more of the region it fills; plants and microbes far less than animals
        // the ways civilisations destroy themselves (TODO "Ways civilizations destroy themselves", content/game/endings.dnat, the 100): a
        // people of towns or more can meet one of them, the likelier the higher it has climbed (towns 1%, cities 2%, space 3% a thousand
        // years); most of its people die and it slides back two steps of its ladder (collapse is real: it has to climb again); gone into
        // space, one time in five it ends altogether. The last end met is told in the Census
        public static readonly List<string> Endings = new List<string>();
        /// <summary>The signs of a mind in their order (content/life/intelligent.dnat @sign: tool use, tool making, self-recognition...).</summary>
        public static readonly List<string> SignNames = new List<string>();
        /// <summary>What died-out real life a kind has come to look like again (TODO "extinct-seeds": evolution can make dinosaur-like,
        /// trilobite-like or mammoth-like life again, in new forms): read from its body plan, or null. A new line, never the old one.</summary>
        /// <summary>Where a kind sits on the real tree of animals (TODO "animal-tree": phylum, then class, then order, from content/life/animals.dnat),
        /// read from its body plan; null for what is not an animal (plants, microbes, machines). A guide to its shape, not its line: its line is its own.</summary>
        /// <summary>How a plant makes its food (TODO "plant-climate"): CAM (stores the day's carbon by night: a tough coat and warmth),
        /// C4 (warmth-loving grasses), else C3; null for what makes no food from light.</summary>
        /// <summary>A kind's optimal and deadly ranges (TODO "Optimal and deadly ranges for every intelligent and synthetic kind"): the warmth
        /// it likes best from its genes, how wide it is comfortable (a tough coat widens it), and where it dies; machines best cold and in vacuum,
        /// deadly only where they melt. "with enough tech u can live anyehre": a people beyond its range lives there by the tech for each condition.</summary>
        public static string RangesOf(Genome g)
        {
            if (g.Synth == 1) return "best cold and airless, in the dark between worlds (-200 to 40 C); deadly only above about 600 C, where its parts melt";
            double best = -30 + g.Warm * 110, half = 12 + g.Coat * 25;          // (warmth 0 to 1: about -30 to 80 C at its best)
            return "lives best at " + Math.Round(best - half / 2) + " to " + Math.Round(best + half / 2) + " C; deadly below " + Math.Round(best - half * 1.5) + " or above " + Math.Round(best + half * 1.5) + " C" + (g.Stage >= 3 ? ", oxygen " + (g.Stage >= 3 ? "needed" : "") : "");
        }
        /// <summary>A kind's lifespan in years from its genes (TODO "Lifespan and ageing": every species its own, old age always comes): single cells
        /// hours to days, small animals a few years, the big and big-brained up to two centuries, the branching plants longest.</summary>
        public static double LifespanYears(Genome g)
        {
            if (g.Synth == 1) return 0;
            if (g.Stage <= 1) return 0.01;
            double y = 1 + 12 * g.Size * g.Size + 40 * g.Head * g.Size;
            if (g.Photo > 0.5f) y *= 1 + 10 * g.Branch;                         // (trees outlive everything)
            return Math.Min(5000, y);
        }
        /// <summary>Warm-blooded (TODO "Warm and cold bodies"): an animal with an insulating coat makes its own heat: it needs more food but lives in the cold.</summary>
        public static bool WarmBlooded(Genome g) { return g.Stage >= 3 && g.Coat > 0.4f && g.Synth == 0 && g.Photo <= 0.5f; }
        /// <summary>How a kind breeds and grows up (TODO "Reproduction", "Life cycles"), from its genes: cells split, fungi spore, plants seed
        /// (a seed's coat) or spore, cold-blooded animals lay eggs (winged many-legged ones through larvae to adults), warm-blooded ones bear live young.</summary>
        public static string BreedingOf(Genome g)
        {
            if (g.Synth == 1) return "built by its makers";
            if (g.Stage == 0) return "copied inside its hosts";
            if (g.Stage <= 1) return "splits in two";
            if (g.Photo > 0.5f) return g.Coat > 0.4f ? "seeds, seedlings grown to plants" : "spores, drifting to new ground";
            if (g.Photo < 0.3f && g.Speed < 0.15f && g.Graze > 0.5f) return "spores on the wind and water";
            if (g.Stage < 3) return "buds and splits";
            if (g.Segs >= 5 && g.Legs >= 2.5f && g.Wings > 0.5f) return "eggs, larvae, then a change into the winged adult";
            if (WarmBlooded(g)) return "live young, cared for";
            return "eggs";
        }
        /// <summary>A kind's body systems from its genes (TODO "Body systems from the genes").</summary>
        /// <summary>An animal's body plan from its genes (animals.dnat rule animal-body-plan): symmetry, germ layers, body cavity,
        /// segments, skeleton, limbs, eyes, skin. Null for machines, plants and life below animals.</summary>
        public static string BodyPlanOf(Genome g)
        {
            if (g.Synth == 1 || g.Stage < 2 || g.Photo > 0.5f) return null;
            var o = new List<string>();
            bool radial = g.Speed < 0.15f && g.Legs < 0.5f && g.Segs <= 1;
            o.Add(radial ? "round (radial)" : "two-sided");
            o.Add(radial ? "two layers" : "three layers");
            o.Add(radial || g.Size < 0.6f ? "no body cavity" : "a body cavity");
            o.Add(g.Segs >= 2 ? Math.Round(g.Segs) + " segments" : "unsegmented");
            o.Add(g.Armour > 0.5f && g.Segs >= 4 ? "a skeleton outside" : g.Stage >= 3 && g.Size >= 0.8f ? "bones inside" : g.Armour > 0.4f ? "a shell" : "soft, no skeleton");
            o.Add(g.Legs >= 0.5f ? Math.Round(g.Legs * 2) + " legs" : g.Fins > 0.5f ? "fins" : "no limbs");
            if (g.Wings > 0.6f) o.Add("wings");
            o.Add(g.Eyes >= 0.5f ? Math.Round(g.Eyes) + " eyes" : "no eyes");
            o.Add(g.Coat > 0.7f ? "fur or feathers" : g.Armour > 0.6f ? "scales or plates" : "bare skin");
            return string.Join(", ", o.ToArray());
        }
        public static string BodySystemsOf(Genome g)
        {
            if (g.Synth == 1 || g.Stage < 3) return null;
            var o = new List<string>();
            o.Add(g.Fins > 0.6f && g.Legs < 0.5f ? "gills" : g.Size < 0.4f ? "breathing through its skin" : "lungs");
            o.Add("a heart and blood"); o.Add(g.Armour > 0.5f && g.Segs >= 4 ? "a shell outside (no bones)" : "a skeleton inside");
            o.Add(g.Head > 0.5f ? "a brain" : "nerves"); o.Add(g.Photo > 0.5f ? "leaves for food" : g.Hunt > 0.6f ? "a hunter's short gut" : "a long gut for plants");
            return string.Join(", ", o.ToArray());
        }
        /// <summary>How a kind keeps from being eaten by its looks (TODO "Camouflage, mimicry and warning colours"): poison worn as bright
        /// warning colours, bright without the poison as mimicry of the poisonous, slow and soft as camouflage; else none.</summary>
        public static string LookOf(Genome g)
        {
            if (g.Synth == 1 || g.Stage < 2) return null;
            float bright = Math.Max(g.R, Math.Max(g.G, g.B)) - Math.Min(g.R, Math.Min(g.G, g.B));
            if (g.Toxin > 0.6f && bright > 0.4f) return "warning colours";
            if (g.Toxin < 0.3f && bright > 0.55f && g.Stage >= 3) return "mimicry";
            if (g.Speed < 0.3f && g.Armour < 0.3f && g.Stage >= 3) return "camouflage";
            return null;
        }
        /// <summary>A kind's ways (TODO "Behaviour", "Learning and memory", "Signals", "Kin and helping"), read from its genes and mind layers.</summary>
        public static string WaysOf(Genome g)
        {
            if (g.Synth == 1 || g.Stage < 3) return null;
            var o = new List<string>();
            if (g.Hunt > 0.6f && g.Speed > 0.4f && g.Eyes > 0.3f) o.Add("hunts together"); else if (g.Hunt > 0.6f) o.Add("hunts alone, holding a territory");
            if (g.Speed > 0.6f || g.Wings > 0.6f) o.Add("migrates with the seasons");
            if (!WarmBlooded(g)) o.Add("sleeps through the cold"); else o.Add("sleeps by night");
            if (g.Stage >= 3) o.Add(g.Wings > 0.5f ? "courts by display" : g.Head > 0.5f ? "courts by song or gifts" : "courts by scent");
            if (WarmBlooded(g) || g.Branch > 0.3f) o.Add("builds nests");
            o.Add(g.Head > 0.7f ? "teaches its young, keeping ways as culture" : g.Head > 0.4f ? "learns and remembers" : "lives by habit");
            var sig = new List<string>(); if (g.Head > 0.5f) sig.Add("calls and song"); if (g.Eyes > 0.5f) sig.Add("colour"); if (g.Segs >= 5) sig.Add("scents (pheromones)"); if (g.Segs >= 5 && g.Wings > 0.5f) sig.Add("dances"); if (g.Fins > 0.6f && g.Size < 1) sig.Add("light"); if (sig.Count == 0) sig.Add("scents");
            o.Add("signals by " + string.Join(", ", sig.ToArray()));
            if (g.Segs >= 5 && g.Legs >= 2.5f) o.Add("lives for its colony, workers that do not breed"); else if (g.Speed > 0.4f && g.Eyes > 0.3f) o.Add("helps its kin");
            return string.Join("; ", o.ToArray());
        }
        public static string PhotoPath(Genome g) { if (g.Photo <= 0.5f || g.Synth == 1) return null; return g.Warm > 0.6f && g.Coat > 0.6f ? "CAM" : g.Warm > 0.65f ? "C4" : "C3"; }
        /// <summary>Below the order (animals.dnat rule animal-tree): an invented family, genus and species name for a kind, made
        /// from its line. Kinds from one root share a family, a parent's genus carries to its close daughters, the species is its own.</summary>
        public static string FullName(Species s)
        {
            if (s == null || (TaxonOf(s.G) == null && KingdomOf(s.G) == null)) return null;   // (every kingdom: animals, plants, fungi, cells, viruses)
            // real plus invented: one line in three of a kingdom with real seeds takes a real genus name from its list (content/life/*.dnat)
            string genus = Coin(s.Parent * 104729 + s.Root, 3), kg = KingdomOf(s.G) ?? (TaxonOf(s.G) != null ? "animals" : null); List<string> real;
            if (kg != null && RealGenera.TryGetValue(kg.Split(' ')[0], out real) && real.Count > 0 && ((uint)s.Root * 2654435761u >> 7) % 3 == 0) genus = real[(int)(((uint)s.Root * 40503u) % (uint)real.Count)];
            return "family " + Coin(s.Root * 7919 + 13, 3) + "idae, " + genus + " " + Coin(s.Id * 15485863 + 7, 2).ToLowerInvariant() + "is";
        }
        /// <summary>Real genus (and family) names per kingdom from the seeded lists (fungi, archaea, protists, viruses), loaded with the content.</summary>
        public static readonly Dictionary<string, List<string>> RealGenera = new Dictionary<string, List<string>>();
        private static string Coin(int seed, int syl)
        {
            string[] on = { "b", "c", "d", "g", "k", "l", "m", "n", "p", "r", "s", "t", "v", "x", "z", "th", "ph", "ch" }, nu = { "a", "e", "i", "o", "u", "ae", "y" };
            uint h = (uint)seed * 2654435761u; var b = new System.Text.StringBuilder();
            for (int k = 0; k < syl; k++) { h ^= h >> 13; h *= 0x5bd1e995; b.Append(on[h % on.Length]); h ^= h >> 15; b.Append(nu[h % nu.Length]); }
            b[0] = char.ToUpperInvariant(b[0]); return b.ToString();
        }
        /// <summary>Where a plant, fungus or single cell sits on its own tree (the tree of life's other kingdoms, content/life/plants.dnat,
        /// fungi.dnat, bacteria.dnat): kingdom > group, from its genes. Null for animals and machines (TaxonOf places animals).</summary>
        public static string KingdomOf(Genome g)
        {
            if (g.Synth == 1) return null;
            if (g.Stage == 0) return "viruses > " + (g.Coat > 0.4f ? "enveloped viruses" : "bare viruses");
            if (g.Stage <= 1) return g.Photo > 0.5f ? "single cells > algae and light-eaters" : g.Warm > 0.8f || g.Chem != 0 ? "archaea > lovers of the extremes" : "bacteria > " + (g.Hunt > 0.5f ? "hunting cells" : "eaters of what is round them");
            if (g.Photo > 0.5f) return "plants > " + (g.Stage < 2 ? "green algae" : g.Coat < 0.3f ? "mosses and liverworts" : g.Branch < 0.4f ? "ferns" : g.Coat < 0.6f ? "conifers and cycads" : "flowering plants");
            if (g.Photo < 0.3f && g.Speed < 0.15f) return "fungi > " + (g.Branch > 0.6f ? "mushroom-makers" : g.Graze > 0.5f ? "moulds" : "yeasts");
            return null;
        }
        public static string TaxonOf(Genome g)
        {
            if (g.Synth == 1 || g.Stage < 2 || g.Photo > 0.5f) return null;
            if (g.Stage == 2) return g.Speed < 0.1f ? "sponges" : "cnidarians";
            bool fins = g.Fins > 0.6f && g.Legs < 0.5f, wings = g.Wings > 0.6f, warm = g.Warm > 0.55f;
            if (g.Segs >= 4 && g.Legs >= 1 && g.Armour > 0.3f)
            {
                if (wings) return "arthropods > insects > " + (g.Armour > 0.6f ? "beetles" : g.Wings > 0.85f ? "dragonflies" : g.Hunt > 0.6f ? "mantises" : "butterflies and moths");
                if (g.Fins > 0.4f) return "arthropods > crustaceans > " + (g.Size > 1.5f ? "lobsters and crayfish" : g.Speed < 0.2f ? "barnacles" : "crabs");
                if (g.Segs >= 6) return "arthropods > myriapods";
                return "arthropods > arachnids > " + (g.Tail > 0.5f ? "scorpions" : g.Hunt > 0.5f ? "spiders" : "mites and ticks");
            }
            if (g.Shape == 2 || (g.Armour > 0.5f && g.Legs < 0.5f && g.Speed < 0.3f)) return "mollusks > " + (g.Hunt > 0.6f && g.Speed > 0.5f ? (g.Shape == 2 ? "nautiluses" : "octopuses") : g.Fins > 0.4f ? "clams and mussels" : "snails and slugs");
            if (g.Legs < 0.5f && !fins && !wings) return g.Segs >= 4 ? "segmented worms > " + (g.Hunt > 0.5f ? "bristle worms" : "earthworms") : g.Segs >= 2 ? "roundworms" : "flatworms";
            // the backboned
            if (fins) return "chordates > " + (g.Armour > 0.5f ? "cartilaginous fish" : g.Neck > 0.5f || g.Legs > 0.2f ? "lobe-finned fish" : "ray-finned fish");
            if (wings) return "chordates > birds > " + (g.Hunt > 0.6f ? "birds of prey" : g.Size < 0.6f ? "hummingbirds and swifts" : g.Fins > 0.3f ? "waterfowl" : "perching birds");
            if (g.Fins > 0.3f && g.Legs >= 1) return "chordates > amphibians";
            if (!warm) return "chordates > reptiles";
            return "chordates > mammals > " + (g.Wings > 0.3f ? "bats" : g.Fins > 0.4f ? "whales and hoofed kin" : g.Upright > 0.5f && g.Head > 0.5f ? "primates" : g.Size > 2.5f ? "elephants" : g.Hunt > 0.6f ? "carnivores" : g.Size < 0.5f ? "rodents" : "hoofed and grazing kin");
        }
        /// <summary>The layers of mini mind a kind runs on (TODO "Layered mini AIs"; each appears only when evolution builds the brain or bond it
        /// needs): chemical (every living kind: drawn to food, away from poison), individual (nerves: the selfish gene, eat, flee, breed before death),
        /// group (movers with eyes: pack, flock, school), hive (segmented many-legged kinds living as one colony), species (a speaking kind: its
        /// people plans as one), galactic mind (a Type III people). Bigger steers smaller.</summary>
        public static List<string> MindLayers(Species s, double kardashev)
        {
            var o = new List<string>(); var g = s.G; if (g.Synth == 1) { o.Add("machine mind"); return o; }
            o.Add("chemical");
            if (g.Stage >= 3) o.Add("individual");
            if (g.Stage >= 3 && g.Speed > 0.4f && g.Eyes > 0.3f) o.Add("group");
            if (g.Stage >= 3 && g.Segs >= 5 && g.Legs >= 2.5f) o.Add("hive");
            if (s.Spoke >= 0) o.Add("species");
            if (kardashev >= 3) o.Add("galactic mind");
            return o;
        }
        public static string LookAlike(Genome g)
        {
            if (g.Synth == 1 || g.Stage < 3) return null;
            bool swims = g.Fins > 0.6f && g.Legs < 0.5f, flies = g.Wings > 0.6f, big = g.Size > 2.2f;
            if (g.Shape == 2 && g.Armour > 0.5f) return "ammonite-like";
            if (!flies && g.Segs >= 5 && g.Armour > 0.5f && g.Legs > 0.5f) return g.Fins > 0.4f ? "trilobite-like" : "sea-scorpion-like";
            if (flies && g.Segs >= 4 && g.Legs > 2) return "giant-insect-like";
            if (flies && big) return "pterosaur-like";
            if (swims && big) return g.Neck > 0.6f ? "plesiosaur-like" : g.Hunt > 0.6f ? "megalodon-like" : "ichthyosaur-like";
            if (big && g.Neck > 0.7f && g.Legs >= 1.5f) return "sauropod-like";
            if (big && g.Upright > 0.6f && g.Hunt > 0.5f) return "theropod-like (dinosaur-like)";
            if (big && g.Armour > 0.6f && g.Tail > 0.5f) return "ankylosaur-like (dinosaur-like)";
            if (big && g.Warm < 0.3f && g.Legs >= 1.5f) return "mammoth-like";
            if (g.Size > 1.6f && g.Upright > 0.6f && !flies && g.Hunt > 0.5f && g.Legs < 1.5f) return "terror-bird-like";
            return null;
        }
        /// <summary>The signs of a mind a kind has earned (TODO "mind-signs-ladder"), one by one as its line climbs: brains earn the first
        /// three by their steps, big-brained hunters the rest; all of them together are the climb into communication (the thinking steps).</summary>
        public static int Signs(Species s)
        {
            int n = SignNames.Count > 0 ? SignNames.Count : 10, last = StageNames.Length - 1;
            if (s.G.Synth == 1 || s.G.Stage < last - 2) return 0;
            if (s.G.Stage >= last || s.Spoke >= 0) return n;
            int first = Math.Min(3, n);
            if (s.G.Stage == last - 2) return Math.Min(first, first * s.Steps / Math.Max(1, StageSteps[last - 2]));
            return Math.Min(n - 1, first + (n - first) * s.Steps / Math.Max(1, StageSteps[last - 1]));
        }
        public string LastEnding { get; internal set; }
        private void MeetEndings(double years)
        {
            if (_ash != null) { double f = Math.Exp(-years / 1000.0); for (int q = 0; q < _ash.Length; q++) _ash[q] *= f; }
            foreach (int id in Sorted(All.Keys))
            {
                var sp = All[id]; if (sp.G.Synth == 1 || sp.Spoke < 0) continue; int c = CivStep(sp); if (c < 2) continue;
                int gk = GovKind(sp);
                if (gk < 0 && _rng.NextDouble() < 1 - Math.Exp(-years / 1000.0 * 0.02))   // (a harsh rule falls to revolution)
                { string was = GovernmentOf(sp); int rv; _revolutions.TryGetValue(id, out rv); _revolutions[id] = rv + 1; Revolutions++; LastEnding = "Kind " + id + " rose in revolution: its " + was + " fell, now a " + GovernmentOf(sp); }
                if (c < 3) continue;
                if (_rng.NextDouble() >= 1 - Math.Exp(-years / 1000.0 * 0.01 * (c - 2) * (gk < 0 ? 1.5 : gk > 0 ? 0.7 : 1) * SocietyOdds(sp) * TechOdds(sp))) continue;
                string how = Endings.Count > 0 ? Endings[_rng.Below(Endings.Count)] : "it destroyed itself";
                string h = how.ToLowerInvariant(); Func<string[], bool> any = ws => { foreach (var w in ws) if (h.Contains(w)) return true; return false; };
                bool machines = any(new[] { "machine", "robot", "grey goo", "upload", "merging minds", "computer plague" });
                bool gone = c >= CivSteps.Length - 1 && _rng.NextDouble() < (machines ? 0.6 : 0.2);   // (machines rising end their makers more often)
                // each end's own toll on the world besides its people: the great weapons and accidents on all life, a plague on the other
                // animals, a ruined world (its air, water, soil, seas, forests, climate) on every region
                if (any(new[] { "nuclear", "chemical", "reactor", "weapon of the stars", "particle", "black hole", "star tampering", "dyson", "wormhole" })) GlobalKill(0.15);
                else if (any(new[] { "plague", "lab leak", "gene weapon", "immunity", "antibiotic" }))
                    foreach (var cell in _cells) foreach (int o in Sorted(cell)) { if (o == id || All[o].G.Stage < 3 || All[o].G.Synth == 1) continue; double w0 = cell[o], n0 = w0 * 0.85; Died(o, w0 - n0); cell[o] = n0; }
                else if (any(new[] { "warming", "cooling", "poison", "famine", "seas", "deforest", "desert", "pollinator", "invasive", "soil", "waste", "stripped", "rising seas" })) GlobalKill(0.08);
                if (_ash == null || _ash.Length != _cells.Length) _ash = new double[_cells.Length];
                for (int q = 0; q < _cells.Length; q++) if (_cells[q].ContainsKey(id)) _ash[q] = 1;   // (its lands left in smoke and ash)
                foreach (var cell in _cells) { double was; if (!cell.TryGetValue(id, out was)) continue; double n = gone ? 0 : was * 0.2; Died(id, was - n); if (n < 0.01) cell.Remove(id); else cell[id] = n; }
                sp.Steps = Math.Max(0, sp.Steps - 2 * StepsPerCivStep);
                LastEnding = "Kind " + id + (gone ? " ended altogether: " : " fell back two ages: ") + how;
            }
        }

        /// <summary>What a speaking people goes after as one (TODO "Species AI": the species choosing as one), by its society and government:
        /// "spread" (trade, merchants, explorers, nomads), "conquer" (empire, conquest, war), else "build"; a galactic mind (Type III) builds
        /// twice as fast. Kept per kind, chosen once.</summary>
        public string GoalOf(Species s)
        {
            if (s.Spoke < 0 || s.G.Synth == 1) return null; string g; int age = CivStep(s);
            if (_goals.TryGetValue(s.Id, out g) && _goalAge.ContainsKey(s.Id) && _goalAge[s.Id] == age) return g;   // (its goal rethought as it climbs to each new age)
            string rule = (string.Join(" ", SocietyOf(s).ToArray()) + " " + (GovernmentOf(s) ?? "")).ToLowerInvariant();
            g = rule.Contains("trade") || rule.Contains("merchant") || rule.Contains("explor") || rule.Contains("nomad") ? "spread" : rule.Contains("empire") || rule.Contains("conquest") || rule.Contains("war") || rule.Contains("sword") ? "conquer" : "build";
            _goals[s.Id] = g; _goalAge[s.Id] = age; return g;
        }
        private readonly Dictionary<int, string> _goals = new Dictionary<int, string>(); private readonly Dictionary<int, int> _goalAge = new Dictionary<int, int>();
        // one mind, one weakness (TODO "Each side's strengths and weaknesses"): a machine kind is one mind with a core, its strongest region;
        // smash the core below a quarter of its best and the whole kind falters, half of it gone everywhere at once (life, many minds, has no such core)
        private readonly Dictionary<int, double> _coreBest = new Dictionary<int, double>();
        // plant-farming: a farming people breeds its farmed plants (Selective Breeding, from villages on): bigger, softer, less poisoned; and,
        // in its last ages, engineers them (Genetic Engineering): tougher coats for dry ground and food from light pushed up. A farmed plant
        // is one living mostly in that people's fields.
        // arms races (TODO "Convergence and arms races"): where hunters and prey share regions each side's traits push the other's over
        // time: prey hunted hard grow defence and speed, hunters facing armoured, fast prey grow hunting and speed; hosts crowded by
        // parasites grow tougher coats. Slow: a hundredth of a step each thousand years, never past a trait's top.
        // peoples meeting (TODO "Tribes and culture": tribes meeting and trading, culture passing between peoples): where two thinking
        // peoples of different lines share a region and neither is under a harsh rule (free peoples as allies; others trade between their battles)
        // they trade, and the one further behind learns from the other: a step up its ladder now and then, its culture borrowed. Peoples
        // under a harsh rule trade nothing. A tribe within a kind splits off as its own people (PeopleGoals: rebels and splits).
        public int Trades { get; private set; }
        private void Meetings(double years)
        {
            if (years <= 0) return; double p = 1 - Math.Exp(-years / 5000.0);
            for (int i = 0; i < _cells.Length; i++)
            {
                Species a = null, b = null; foreach (int id in Sorted(_cells[i])) { var sp = All[id]; if (sp.Spoke < 0 || sp.G.Synth == 1 || _cells[i][id] < 0.5) continue; if (a == null) a = sp; else if (sp.Root != a.Root) { b = sp; break; } }
                if (b == null) continue; int ga = GovKind(a), gb = GovKind(b); if (ga < 0 || gb < 0) continue;   // (a harsh rule makes war, not trade)
                if (_rng.NextDouble() >= p) continue;
                var low = a.Steps < b.Steps ? a : b; var high = low == a ? b : a; if (high.Steps > low.Steps) low.Steps++; Trades++;
                LastEnding = "Kind " + low.Id + " traded with kind " + high.Id + " and learned from it";
            }
        }
        // each stage its own real step (TODO "The life sim runs all 100 stages"): as a kind's line passes a stage of the 100 (GameStageOf) its body
        // takes that stage's change, once: early photosynthesis and chloroplasts its food from light, swallowed partners and the nucleus a bigger
        // cell, sex a wider defence, colonies and cell jobs segments and branching, left and right speed, nerves a head, the gut its feeding,
        // eyes, shells and skeletons armour, jointed legs, a backbone size; past those each stage a little more head (brains growing)
        private readonly Dictionary<int, int> _stagePassed = new Dictionary<int, int>();
        private double[] _soaked;   // how soaked each region is by the god's water, drying over a few hundred years
        // peoples using powers of their own (TODO "Tech like god powers within physics": "they just have to obey physics they dont have
        // omnipresence"): a people of cities or more works its tech on its own lands only, now and then: rain-making and crop science growing
        // its fields' plants a tenth, and its weapons cutting down peoples of other lines in the lands it shares with them by a tenth
        private void PeoplePowers(double years)
        {
            if (years <= 0) return; double p = 1 - Math.Exp(-years / 2000.0);
            foreach (int id in Sorted(All.Keys))
            {
                var sp = All[id]; if (sp.Spoke < 0 || sp.G.Synth == 1 || CivStep(sp) < 4 || _rng.NextDouble() >= p) continue;
                bool used = false;
                for (int i = 0; i < _cells.Length; i++)
                {
                    double mine; if (!_cells[i].TryGetValue(id, out mine) || mine < 0.5) continue;
                    foreach (int o in Sorted(_cells[i]))
                    {
                        var og = All[o]; if (og.G.Synth == 1) continue;
                        if (og.G.Photo > 0.5f) { _cells[i][o] = Math.Min(Room, _cells[i][o] * 1.1); used = true; }   // (its rain-making and crop science)
                        else if (og.Spoke >= 0 && og.Root != sp.Root && GovKind(sp) <= 0) { double w = _cells[i][o], n = w * 0.9; Died(o, w - n); _cells[i][o] = n; used = true; }   // (its weapons; a free people holds them back)
                    }
                }
                if (used) LastEnding = "Kind " + id + " worked its tech on its lands: rain for its fields" + (GovKind(sp) <= 0 ? ", its weapons on its neighbours" : "");
            }
        }
        // the grouping ladder as events (TODO "All things flock together": groups merging and splitting, each kind's steps one by one as
        // events): a kind climbing a step of the 100 is told ("kind 12 became a pack"); and two kinds of one line sharing a region, both
        // group-living and alike in body, merge into one group there, the smaller joining the larger (a split is the rebels' and splits')
        private readonly Dictionary<int, int> _groupAt = new Dictionary<int, int>();
        public int Merges { get; private set; }
        private void GroupEvents()
        {
            foreach (int id in Sorted(All.Keys))
            {
                var sp = All[id]; if (sp.G.Synth == 1) continue; int k = GroupStep(sp), was;
                if (_groupAt.TryGetValue(id, out was) && k > was) { string nm = GroupStepName(sp); if (nm != null) LastEnding = "Kind " + id + " climbed the grouping ladder: " + nm; }
                _groupAt[id] = k;
            }
            for (int i = 0; i < _cells.Length; i++)
            {
                var ids = Sorted(_cells[i]);
                for (int a = 0; a < ids.Count; a++) for (int b = a + 1; b < ids.Count; b++)
                {
                    Species x, y; if (!All.TryGetValue(ids[a], out x) || !All.TryGetValue(ids[b], out y) || x.Root != y.Root || x.G.Synth == 1 || y.G.Synth == 1) continue;
                    if (!_cells[i].ContainsKey(ids[a]) || !_cells[i].ContainsKey(ids[b])) continue;
                    if (GroupStep(x) < 11 || GroupStep(y) < 11 || Math.Abs(x.G.Size - y.G.Size) > 0.1f || Math.Abs(x.G.Speed - y.G.Speed) > 0.1f || Math.Abs(x.G.Hunt - y.G.Hunt) > 0.1f) continue;
                    int big = _cells[i][ids[a]] >= _cells[i][ids[b]] ? ids[a] : ids[b], small = big == ids[a] ? ids[b] : ids[a];
                    _cells[i][big] += _cells[i][small]; _cells[i].Remove(small); Merges++; LastEnding = "Kind " + small + "'s group merged into kind " + big + "'s in region " + i;
                }
            }
        }
        private void StageSteps100()
        {
            foreach (int id in Sorted(All.Keys))
            {
                var sp = All[id]; if (sp.G.Synth == 1) continue; int now = GameStageOf(sp), was;
                if (!_stagePassed.TryGetValue(id, out was)) { _stagePassed[id] = now; continue; }   // (a kind's first look: its body already has what came before)
                if (now <= was) continue; var g = sp.G;
                for (int st = was + 1; st <= now; st++)
                    switch (st)
                    {
                        case 19: case 26: if (g.Photo > 0.3f) g.Photo = Math.Min(1f, g.Photo + 0.15f); break;
                        case 23: case 25: g.Size = Math.Min(3f, g.Size * 1.15f); break;
                        case 27: g.Defence = Math.Min(1f, g.Defence + 0.05f); break;
                        case 30: g.Segs = Math.Max(g.Segs, 2); break;
                        case 32: g.Branch = Math.Min(1f, g.Branch + 0.1f); break;
                        case 37: g.Speed = Math.Min(1f, g.Speed + 0.1f); break;
                        case 38: g.Head = Math.Min(1f, g.Head + 0.1f); break;
                        case 39: if (g.Photo <= 0.5f) { if (g.Hunt > g.Graze) g.Hunt = Math.Min(1f, g.Hunt + 0.05f); else g.Graze = Math.Min(1f, g.Graze + 0.05f); } break;
                        case 40: if (g.Photo <= 0.5f) g.Eyes = Math.Max(g.Eyes, 1); break;
                        case 42: g.Armour = Math.Min(1f, g.Armour + 0.15f); break;
                        case 43: if (g.Photo <= 0.5f) g.Legs = Math.Max(g.Legs, 1f); break;
                        case 46: g.Size = Math.Min(3f, g.Size + 0.2f); break;
                        default: if (st > 46 && st < 89 && g.Photo <= 0.5f) g.Head = Math.Min(1f, g.Head + 0.005f); break;
                    }
                sp.G = g; _stagePassed[id] = now;
            }
        }
        private void ArmsRace(double years)
        {
            if (years <= 0) return; float k = (float)Math.Min(0.02, years * 1e-5);
            var hunted = new Dictionary<int, double>(); var guard = new Dictionary<int, double>(); var own = new Dictionary<int, double>();
            for (int i = 0; i < _cells.Length; i++)
            {
                double hun = 0, prey = 0, def = 0; foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Synth == 1 || g.Stage < 3) continue; if (g.Hunt > 0.5f) hun += kv.Value; else { prey += kv.Value; def += kv.Value * (g.Defence + g.Armour + g.Speed) / 3; } }
                if (hun <= 0 || prey <= 0) continue; double press = hun / (hun + prey), dv = def / prey;
                foreach (var kv in _cells[i]) { var g = All[kv.Key].G; if (g.Synth == 1 || g.Stage < 3) continue; double w; own.TryGetValue(kv.Key, out w); own[kv.Key] = w + kv.Value;
                    if (g.Hunt > 0.5f) { guard.TryGetValue(kv.Key, out w); guard[kv.Key] = w + kv.Value * dv; } else { hunted.TryGetValue(kv.Key, out w); hunted[kv.Key] = w + kv.Value * press; } }
            }
            foreach (int id in Sorted(own.Keys))
            {
                var sp = All[id]; var g = sp.G; double all = own[id]; if (all <= 0) continue; double v;
                if (hunted.TryGetValue(id, out v) && v / all > 0.3) { g.Defence = Math.Min(1f, g.Defence + k); g.Speed = Math.Min(1f, g.Speed + k * 0.5f); }
                if (guard.TryGetValue(id, out v) && v / all > 0.4) { g.Hunt = Math.Min(1f, g.Hunt + k * 0.5f); g.Speed = Math.Min(1f, g.Speed + k); }
                if (_insideParasites != null) { double par = 0, n = 0; for (int i = 0; i < _cells.Length && i < _insideParasites.Length; i++) { double c; if (_cells[i].TryGetValue(id, out c)) { par += c * _insideParasites[i]; n += c; } } if (n > 0 && par / n > 0.3) g.Coat = Math.Min(1f, g.Coat + k * 0.5f); }
                sp.G = g;
            }
        }
        private void FarmBreed(double years)
        {
            if (_farmed == null || years <= 0) return;
            int top = 0; foreach (var sp in All.Values) if (sp.G.Synth == 0 && sp.Spoke >= 0) top = Math.Max(top, CivStep(sp));
            if (top < 2) return; bool engineer = top >= CivSteps.Length - 3; float k = (float)Math.Min(0.05, years * 1e-4);
            foreach (int id in Sorted(All.Keys))
            {
                var sp = All[id]; if (sp.G.Synth == 1 || sp.G.Photo <= 0.5f) continue;
                double inF = 0, all = 0; for (int i = 0; i < _cells.Length; i++) { double n; if (!_cells[i].TryGetValue(id, out n)) continue; all += n; if (i < _farmed.Length && _farmed[i]) inF += n; }
                if (all <= 0 || inF / all < 0.5) continue;
                var g = sp.G; g.Size = Math.Min(3f, g.Size + k); g.Toxin = Math.Max(0f, g.Toxin - k); g.Armour = Math.Max(0f, g.Armour - k * 0.5f);
                if (engineer) { g.Coat = Math.Min(1f, g.Coat + k); g.Photo = Math.Min(1f, g.Photo + k * 0.5f); }
                sp.G = g; Kept[id] = engineer ? "engineered crop" : "bred crop";
            }
        }
        private void MachineCores()
        {
            foreach (int id in Sorted(All.Keys))
            {
                var sp = All[id]; if (sp.G.Synth != 1) continue;
                double core = 0; foreach (var cell in _cells) { double n; if (cell.TryGetValue(id, out n) && n > core) core = n; }
                double best; _coreBest.TryGetValue(id, out best);
                if (core > best) { _coreBest[id] = core; continue; }
                if (best > 4 && core < best * 0.25)
                {
                    foreach (var cell in _cells) { double n; if (!cell.TryGetValue(id, out n)) continue; double m = n * 0.5; Died(id, n - m); cell[id] = m; }
                    _coreBest[id] = core * 0.5; LastEnding = "Machine kind " + id + "'s core was smashed: the one mind faltered everywhere at once";
                }
            }
        }
        private void PeopleGoals(double years)
        {
            foreach (int id in Sorted(All.Keys))
            {
                var sp = All[id];
                // bigger steers smaller, and members can rebel or split off (TODO "Bigger steers smaller"): a subjugated people rises and
                // frees itself (1% a thousand years), and a great people's far-flung part splits away as a people of its own (half that)
                if (Kept.ContainsKey(id) && sp.Spoke >= 0 && _rng.NextDouble() < 1 - Math.Exp(-years / 100000.0)) { Kept.Remove(id); LastEnding = "Kind " + id + " rose against its masters and freed itself"; }
                if (sp.Spoke >= 0 && sp.G.Synth == 0 && CivStep(sp) >= 2 && _rng.NextDouble() < 1 - Math.Exp(-years / 200000.0))
                {
                    int bestR = -1; double most = 0; for (int q = 0; q < _cells.Length; q++) { double n; if (_cells[q].TryGetValue(id, out n) && n > most) { most = n; bestR = q; } }
                    if (bestR >= 0) foreach (int q in Near[bestR]) { double n; if (!_cells[q].TryGetValue(id, out n) || n < 1) continue; int nid = _nextId++; All.Add(nid, new Species { Id = nid, Parent = id, Root = sp.Root, G = sp.G, Born = Years, Steps = sp.Steps, Spoke = Years }); _cells[q].Remove(id); _cells[q][nid] = n; LastEnding = "Part of kind " + id + " split away as a people of its own (kind " + nid + ")"; break; }
                }
                string g = GoalOf(sp); if (g != "build") continue;
                double rate = years / 20000.0 * (Kardashev(sp) >= 3 ? 2 : 1);   // (a builder people's works carry it up its ladder; a galactic mind twice as fast)
                if (_rng.NextDouble() < 1 - Math.Exp(-rate)) sp.Steps++;
            }
        }

        private int[] _civWas, _ruinStep; private double[] _ruin;
        /// <summary>Regions holding the ruins of a fallen civilisation now, and how many ruins have been settled again.</summary>
        public int Ruins { get { int n = 0; if (_ruin != null) foreach (double v in _ruin) if (v > 0) n++; return n; } }
        public int RuinsResettled { get; private set; }
        /// <summary>For drawing (Unity Universe's view): the highest civilisation step living in a region (0 none, 1 tribes ... 5 into space), and
        /// a region's ruins (0 none to 1 fresh) with the step of the people who left them.</summary>
        /// <summary>Which of OwnImage's shapes a body builds in: 1 sea domes, 2 fliers' towers, 3 hive cells, 4 living groves, 5 burrows,
        /// 6 upright walls, 0 its own sizing (mind-own-image: the settlement drawn from the settler's body).</summary>
        /// <summary>A people's clothing and tools, made from its own body (mind-own-image, LAW 14): what it wears covers what its body
        /// lacks and leaves free what it uses, and its tools fit the limbs and senses it has.</summary>
        public static string MakesOf(Genome g)
        {
            if (g.Synth == 1) return null;
            var wear = new List<string>();
            if (g.Fins > 0.6f && g.Legs < 0.5f) wear.Add("sleek wraps that leave its fins free in the water");
            else if (g.Wings > 0.6f) wear.Add("light harness that leaves its wings free");
            else if (g.Coat > 0.7f) wear.Add("little but straps and ornament over its own fur");
            else if (g.Armour > 0.6f) wear.Add("paint and carvings on its own shell");
            else wear.Add(g.Legs >= 1.5f ? "blankets over four-footed backs" : "cloth cut to its upright frame");
            if (g.Tail > 0.7f) wear.Add("a sleeve for its tail");
            var tools = new List<string>();
            int limbs = (int)Math.Round(g.Legs * 2);
            if (g.Upright > 0.6f) tools.Add("hand tools held in freed fore-limbs");
            else if (g.Segs >= 5 && g.Legs >= 2.5f) tools.Add("tools worked by many limbs at once");
            else if (g.Fins > 0.6f) tools.Add("tools held in mouths and worked by fins");
            else if (g.Neck > 0.7f) tools.Add("tools gripped in the jaw at a long neck's reach");
            else tools.Add(limbs >= 4 ? "tools strapped to its feet" : "tools worked by mouth");
            if (g.Eyes >= 2) tools.Add("lenses for each of its " + Math.Round(g.Eyes) + " eyes");
            else if (g.Eyes < 0.5f) tools.Add("tools read by touch and sound, not sight");
            if (g.Size >= 2f) tools.Add("all made big"); else if (g.Size < 0.6f) tools.Add("all made small and fine");
            return "it wears " + string.Join(" and ", wear.ToArray()) + "; it makes " + string.Join(", ", tools.ToArray());
        }
        /// <summary>A hive's castes (TODO "Colonies with castes that do not breed"): one queen breeds, workers that do not breed feed the
        /// colony, and its genes add soldiers (armour), foragers (wings) and nurses (a big colony): null for kinds not of the hive layer.</summary>
        public static List<string> CastesOf(Genome g)
        {
            if (g.Synth == 1 || g.Stage < 3 || g.Segs < 5 || g.Legs < 2.5f) return null;
            var c = new List<string> { "a queen who alone breeds", "workers who never breed" };
            if (g.Armour > 0.4f) c.Add("soldiers"); if (g.Wings > 0.4f) c.Add("winged foragers"); if (g.Size < 0.8f) c.Add("nurses");
            return c;
        }
        /// <summary>How a kind grows from small to adult (TODO "Growth and development"), its body built step by step from its genes:
        /// cells just split; many-celled life from a seed or spore, animals from an egg or womb through an embryo and a young stage (a
        /// larva that changes its body when many-legged and segmented) to an adult, each stage a share of its lifespan.</summary>
        public static string GrowthOf(Genome g)
        {
            if (g.Synth == 1) return null;
            if (g.Stage <= 1) return "splits in two, each half grown again at once";
            if (g.Photo > 0.5f) return "from a " + (g.Coat > 0.4f ? "seed" : "spore") + " sprouts, grows " + (g.Branch > 0.6f ? "tall and branching" : "low") + " to its full size";
            double life = Math.Max(0.02, LifespanYears(g)); bool warm = WarmBlooded(g), larva = g.Segs >= 5 && g.Legs >= 2.5f;
            string start = warm && g.Size >= 1f ? "is carried in the womb as an embryo" : "hatches from an egg";
            string young = larva ? "a larva that later rebuilds its whole body (metamorphosis)" : g.Fins > 0.6f ? "a small young swimmer" : "a small young copy of its parents";
            double grown = life * (warm ? 0.15 : 0.1);
            return start + ", lives as " + young + ", and is grown in about " + (grown < 1 ? Math.Max(1, Math.Round(grown * 365)) + " days" : Math.Round(grown) + " years") + (warm && g.Head > 0.6f ? ", raised by its parents" : "");
        }
        /// <summary>What a kept kind is used for (TODO "Mixed-species groups and subjugation", the creator: "one species can subjegate another
        /// in ever way possible this is a 18 plus game"): by its body. A subjugated people labours, and serves its masters' beds; animals big
        /// grazers are mounts and haulers, hunters war beasts, small ones food.</summary>
        public static string KeptUse(Genome g, bool people)
        {
            if (people) return g.Size >= 1.5f ? "labour and war" : "labour, servants and sex";
            if (g.Hunt > 0.6f) return "war and the hunt";
            if (g.Graze > 0.5f && g.Size >= 1.2f) return g.Speed > 0.5f ? "mounts" : "hauling and ploughing";
            if (g.Wings > 0.6f) return "messengers";
            return "food";
        }
        /// <summary>What a kind senses the world by, from its genes (TODO "Response to stimuli"): cells taste their water (chemotaxis) and
        /// light-eaters turn to the light (phototropism); animals have eyes by their eye genes, smell, ears on big heads, a lateral line
        /// and electric sense in finned swimmers, whiskers and touch on the slow.</summary>
        public static string SensesOf(Genome g)
        {
            if (g.Synth == 1) return "sensors";
            var o = new List<string>();
            if (g.Photo > 0.5f) o.Add("turning to the light"); if (g.Stage <= 1) o.Add("tasting the water round it (chemotaxis)");
            if (g.Stage >= 2 && g.Photo <= 0.5f) { o.Add("smell"); if (g.Eyes >= 0.5f) o.Add(Math.Round(g.Eyes) + " eyes"); else o.Add("light-feeling skin"); }
            if (g.Stage >= 3 && g.Head > 0.4f) o.Add("ears"); if (g.Fins > 0.6f && g.Stage >= 3) o.Add("a lateral line and an electric sense");
            if (g.Speed < 0.3f && g.Stage >= 2 && g.Photo <= 0.5f) o.Add("touch and whiskers");
            return string.Join(", ", o.ToArray());
        }
        /// <summary>What one of a kind wants in its life (TODO "Individual AI": the selfish gene, more food, more done, breeding before death):
        /// its food, its safety, a mate in time, its place in its group; and that death comes, at its lifespan.</summary>
        public static string WantsOf(Genome g)
        {
            if (g.Synth == 1) return "more energy and more of itself";
            if (g.Stage <= 1) return "food from the water round it, and to split before it is eaten";
            var o = new List<string>();
            o.Add(g.Photo > 0.5f ? "light and room to grow" : g.Hunt > 0.6f ? "prey to catch" : "food to graze");
            if (g.Stage >= 3 && g.Hunt < 0.6f) o.Add("to keep clear of hunters");
            double ly = LifespanYears(g); o.Add("a mate before it dies" + (ly > 0 ? (ly < 1 ? " (within days)" : " (within about " + Math.Round(ly) + " years)") : ""));
            if (g.Stage >= 3 && g.Speed > 0.4f && g.Eyes > 0.3f) o.Add("its place in its group");
            return string.Join(", ", o.ToArray()) + "; death always comes";
        }
        /// <summary>A died-out kind's fossil, made from its genes (TODO "Fossil & ruin generator"): what stone keeps of it (shell, bone, a
        /// print of a soft body, a mat of cells), its size and shape, and the rock it lies in by the way it lived.</summary>
        public static string FossilOf(Species s)
        {
            var g = s.G; if (g.Synth == 1) return "rusted parts of a machine kind";
            string what = g.Stage <= 1 ? "layered mats of cells (stromatolites)" : g.Photo > 0.5f ? (g.Branch > 0.6f ? "petrified trunks and leaf prints" : "leaf and frond prints")
                : g.Armour > 0.5f ? (g.Segs >= 4 ? "segmented shells" : "shells") : g.Stage >= 3 && g.Size >= 0.8f ? "bones" + (g.Legs >= 1 ? " and footprints" : "") : "prints of a soft body";
            string size = g.Size >= 2f ? "huge" : g.Size >= 1f ? "large" : g.Size >= 0.5f ? "small" : "tiny";
            string rock = g.Fins > 0.6f || g.Stage <= 1 ? "sea-floor limestone" : g.Photo > 0.5f ? "coal seams and shale" : "river mudstone";
            return size + " " + what + (g.Wings > 0.6f ? " with wing bones" : "") + " in " + rock;
        }
        /// <summary>A kind's best and deadly ends on the world conditions besides warmth (TODO "Optimal and deadly ranges for every
        /// intelligent and synthetic kind": the ten conditions per kind), from its body: gravity by its size (big bodies crushed by heavy
        /// worlds, fliers grounded), air by its breathing (thinking and fast bodies need oxygen, cells none), radiation by its coat, water by
        /// its fins and coat, day length by its eyes. Machines: best airless, cold and dry, deadly only where they melt or rust.</summary>
        public static string ConditionRangesOf(Genome g)
        {
            if (g.Synth == 1) return "gravity any; air none best, wet air rusts it; radiation shielded; water deadly in floods; dark or light alike";
            var o = new List<string>();
            o.Add("gravity best " + (g.Size >= 2 ? "light (it is heavy), deadly past twice Earth's" : g.Wings > 0.6f ? "light, a flier grounded past 1.5 Earth's" : "Earth's, deadly past three times"));
            o.Add(g.Stage <= 1 ? "air: needs none" : "air best with oxygen near Earth's, deadly " + (g.Stage >= 3 ? "below a tenth of it" : "with none"));
            o.Add("radiation " + (g.Coat > 0.6f ? "borne well (its tough coat)" : "deadly in strong light from space"));
            o.Add("water " + (g.Fins > 0.6f ? "it must live in" : g.Coat > 0.6f ? "little needed" : "needed close by"));
            o.Add("day length " + (g.Eyes >= 2 ? "any (its many eyes see in the dark)" : g.Photo > 0.5f ? "long light days best" : "Earth-like best"));
            return string.Join("; ", o.ToArray());
        }
        public static int ImageKind(Genome g)
        {
            if (g.Fins > 0.6f && g.Legs < 0.5f) return 1; if (g.Wings > 0.6f) return 2; if (g.Segs >= 5 && g.Legs >= 2.5f) return 3;
            if (g.Branch > 0.5f && g.Photo > 0.5f) return 4; if (g.Armour > 0.6f && g.Speed < 0.3f) return 5; if (g.Upright > 0.6f) return 6; return 0;
        }
        public int SettledStep(int region, out int image) { int t; return SettledStep(region, out image, out t); }
        public int SettledStep(int region, out int image, out int tall) { float sz; return SettledStep(region, out image, out tall, out sz); }
        public int SettledStep(int region, out int image, out int tall, out float size)
        {
            int top = 0; image = 0; tall = 0; size = 1; lock (Gate) { if (region < 0 || region >= _cells.Length) return 0; foreach (var kv in _cells[region]) { var sp = All[kv.Key]; if (sp.G.Synth == 0 && sp.Spoke >= 0) { int c = CivStep(sp); if (c >= top) { top = c; image = ImageKind(sp.G); tall = c >= 2 ? TallOf(sp) : 0; size = sp.G.Size; } } } }
            return top;
        }
        public int SettledStep(int region)
        {
            int top = 0; lock (Gate) { if (region < 0 || region >= _cells.Length) return 0; foreach (var kv in _cells[region]) { var sp = All[kv.Key]; if (sp.G.Synth == 0 && sp.Spoke >= 0) top = Math.Max(top, CivStep(sp)); } }
            return top;
        }
        public double RuinAt(int region, out int step) { step = _ruinStep != null && region >= 0 && region < _ruinStep.Length ? _ruinStep[region] : 0; return _ruin != null && region >= 0 && region < _ruin.Length ? _ruin[region] : 0; }
        private void Crowding(double years)
        {
            double k = Math.Min(1, years / 1000.0);
            if (_civWas == null) { _civWas = new int[_cells.Length]; _ruin = new double[_cells.Length]; _ruinStep = new int[_cells.Length]; }
            for (int i = 0; i < _cells.Length; i++)
            {
                var cell = _cells[i];
                double civ = 0; int top = 0, settled = 0, biggest = -1; double most = 0;
                foreach (var kv in cell) { var sp = All[kv.Key]; int c = sp.G.Synth == 0 ? CivStep(sp) : 0; settled = Math.Max(settled, c); if (c >= 2 && kv.Value > most) { most = kv.Value; biggest = kv.Key; } if (c >= 3) { civ += kv.Value; top = Math.Max(top, c); } }
                // ruins (TODO "city-fall"): a region where villages or more stood and no thinking life is left keeps their ruins, fading over
                // some thousands of years (the grander, the longer); a people settling there finds them and learns from them (a step up)
                if (settled >= 2)
                {
                    if (_ruin[i] > 0 && biggest >= 0) { All[biggest].Steps++; _ruin[i] = 0; RuinsResettled++; }
                    _civWas[i] = Math.Max(_civWas[i], settled);
                }
                else if (_civWas[i] >= 2) { _ruin[i] = 1; _ruinStep[i] = _civWas[i]; _civWas[i] = 0; }
                if (_ruin[i] > 0) { _ruin[i] *= Math.Exp(-years / (1500.0 * _ruinStep[i])); if (_ruin[i] < 0.05) _ruin[i] = 0; }
                if (civ <= 0) continue;
                double press = Math.Min(1, civ / Room) * (top - 2) * 0.02 * k;               // (towns 2%, cities 4%, space 6% a thousand years, in a full region)
                foreach (int id in Sorted(cell))
                {
                    var sp = All[id]; if (sp.Spoke >= 0 || sp.G.Synth == 1) continue;
                    double share = press * (sp.G.Stage >= 3 ? 1 : 0.2), was = cell[id], n = was * (1 - share);
                    if (n < was) { Died(id, was - n); if (n < 0.01) cell.Remove(id); else cell[id] = n; }
                }
            }
        }

        private double _shockWarm = double.NaN, _shockO2 = double.NaN;
        /// <summary>The natural disasters (content/earth.dnat @disaster, the earth-science seeds): names kept in content order.</summary>
        public static readonly List<string> Disasters = new List<string>();
        // natural disasters (LISTS 51): now and then one strikes a region, picked by its weather (drought and deadly heat where it is hot and
        // dry, blizzards where cold, floods where wet, the rest anywhere), cutting the land life there by a fifth; the sea's life is spared
        private void NaturalDisasters(double years)
        {
            if (Disasters.Count == 0 || years <= 0 || _rng.NextDouble() >= 1 - Math.Exp(-years / 3000.0)) return;
            int i = _rng.Below(_cells.Length); var fit = new List<string>();
            foreach (var d in Disasters)
            {
                string n = d.ToLowerInvariant();
                if ((n.Contains("drought") || n.Contains("heat") || n.Contains("wildfire")) && !(_warm[i] > 0.6 && _wet[i] < 0.4)) continue;
                if (n.Contains("blizzard") && _warm[i] > 0.35) continue;
                if ((n.Contains("flood") || n.Contains("tsunami") || n.Contains("hurricane")) && _wet[i] < 0.5) continue;
                if (n.Contains("impact") || n.Contains("solar")) continue;   // (the great ones are the god's and the sky's, not the weather's)
                fit.Add(d);
            }
            if (fit.Count == 0) return; string what = fit[_rng.Below(fit.Count)];
            foreach (int id in Sorted(_cells[i])) { var g = All[id].G; if (g.Synth == 1 || g.Fins > 0.6f) continue; double was = _cells[i][id], n = was * 0.8; Died(id, was - n); _cells[i][id] = n; }
            LastEnding = what + " struck region " + i;
        }
        private void ClimateShock(double years)
        {
            if (double.IsNaN(_shockWarm)) { _shockWarm = WarmerK; _shockO2 = Oxygen; return; }
            double k = Math.Min(1, years / 5000.0);                                  // (the baseline life is used to: the last few thousand years)
            double dT = Math.Abs(WarmerK - _shockWarm), dO = _shockO2 > 0.01 ? Math.Max(0, (_shockO2 - Oxygen) / _shockO2) : 0;
            if (dT > 4) GlobalKill(Math.Min(0.8, (dT - 4) / 20 * k));   // (k: the step's share of the few thousand years, so the toll is the same however time is stepped)
            if (dO > 0.3)
                foreach (var cell in _cells) foreach (int id in Sorted(cell)) if (All[id].G.Stage >= 3 && All[id].G.Synth == 0)
                { double was = cell[id], n = was * (1 - Math.Min(0.9, (dO - 0.3) * 2 * k)); Died(id, was - n); cell[id] = n; }
            _shockWarm += (WarmerK - _shockWarm) * k; _shockO2 += (Oxygen - _shockO2) * k;
        }

        /// <summary>A disaster for the whole world (a great impact): every region loses this share of its life.</summary>
        public void GlobalKill(double share) { GlobalKill(share, true); }
        /// <summary>As GlobalKill; <paramref name="spareDeepMicrobes"/> false: nothing is spared (the planet's own star exploding).</summary>
        public void GlobalKill(double share, bool spareDeepMicrobes)
        {
            for (int k = 0; k < _cells.Length; k++)
            {
                // microbes deep in the rock and at sea-floor vents ride out even the worst: a few of each stay alive
                var cell = _cells[k]; var ids = Sorted(cell);
                foreach (int id in ids)
                {
                    double was = cell[id], n = was * (1 - share);
                    if (spareDeepMicrobes && All[id].G.Stage <= 1) n = Math.Max(n, Math.Min(was, 0.1));
                    Died(id, was - Math.Max(0, n < 0.05 ? 0 : n));
                    if (n < 0.05) cell.Remove(id); else cell[id] = n;
                }
            }
        }

        /// <summary>A god's nudge to life (the life nudges in powers.dnat): "grow" multiplies, "kill" takes a share of, the chosen kind of
        /// life (all, plants, grazers, hunters) in the region at the spot and, with area 2 or more, half as much in each ring round it.
        /// Kills are natural deaths (a disaster set off by a god), so they pay souls.</summary>
        public void Nudge(double x, double y, double z, int area, string effect, string who, double amount)
        {
            if (amount <= 0 || (effect != "grow" && effect != "kill" && effect != "advance" && effect != "carry-genes" && effect != "gene" && effect != "mutate" && effect != "steady" && effect != "split" && effect != "merge" && effect != "shield" && effect != "lure" && effect != "scare" && effect != "migrate" && effect != "retreat")) return;
            lock (Gate) NudgeLocked(x, y, z, area, effect, who, amount);
        }
        private void NudgeLocked(double x, double y, double z, int area, string effect, string who, double amount)
        {
            int i = RegionAt(x, y, z); var done = new HashSet<int> { i }; var ring = new List<int> { i }; double a = amount; var helped = new HashSet<int>();
            for (int r = 1; r <= Math.Max(1, area) && ring.Count > 0; r++)
            {
                foreach (int k in ring)
                {
                    var cell = _cells[k];
                    // the god moves the world, never the people (the creator: "a rain shower could water crops in the summers and also flood if
                    // too many showers"): water on a region adds up; past a soaking it floods, drowning a fifth of its land life and its fields
                    if (effect == "grow" && who == "plants")
                    {
                        if (_soaked == null || _soaked.Length != _cells.Length) _soaked = new double[_cells.Length];
                        _soaked[k] += a;
                        if (_soaked[k] > 1)
                        { foreach (int fid in Sorted(cell)) { var fg = All[fid].G; if (fg.Synth == 1 || fg.Fins > 0.6f || fg.Stage <= 1) continue; double w0 = cell[fid], n0 = w0 * 0.8; Died(fid, w0 - n0); cell[fid] = n0; } LastEnding = "Too much rain: a flood drowned the land life and fields of region " + k; continue; }
                    }
                    foreach (int id in Sorted(cell))
                    {
                        var g = All[id].G;
                        bool fits = who == "thinking" ? All[id].Spoke >= 0 : who == "plants" ? g.Photo > 0.5f : who == "grazers" ? g.Graze > 0.5f && g.Photo <= 0.5f : who == "hunters" ? g.Hunt > 0.5f : true;
                        if (!fits) continue;
                        // advanced machines sense the god's hand and resist it (TODO "Machines starve and resist gods"): the more modules, the likelier
                        if (g.Synth == 1 && _rng.NextDouble() < Math.Min(0.9, 0.15 * Modules(g, null))) continue;
                        if (effect == "retreat") { if (helped.Add(id) && All[id].Spoke >= 0) All[id].Steps = Math.Max(0, All[id].Steps - Math.Max(1, (int)Math.Round(a))); continue; }   // a dark age: a thinking kind slips back a step
                        if (effect == "lure" || effect == "scare" || effect == "migrate")    // life moved: drawn in from the rings round, driven out to them, or sent off far
                        {
                            if (!helped.Add(id) || g.Synth == 1) continue;
                            double move = cell[id] * Math.Min(0.8, 0.3 * a);
                            if (effect == "lure") { foreach (int j in Near[k]) { double there; if (_cells[j].TryGetValue(id, out there)) { double t = there * Math.Min(0.8, 0.3 * a); _cells[j][id] = there - t; cell[id] += t; } } continue; }
                            if (move <= 0) continue; cell[id] -= move;
                            if (effect == "scare") { var nb = Near[k]; foreach (int j in nb) { double there; _cells[j].TryGetValue(id, out there); _cells[j][id] = there + move / nb.Length; } }
                            else { int far = _rng.Below(_cells.Length); double there; _cells[far].TryGetValue(id, out there); _cells[far][id] = there + move; }
                            continue;
                        }
                        if (effect == "shield") { Shielded.Add(k); continue; }             // a sanctuary: this region no longer feels the god's other miracles or disasters
                        if (effect == "steady") { if (helped.Add(id)) Steady.Add(id); continue; }   // its copies keep their letters (no strand mistakes when it branches)
                        if (effect == "split")                                              // a group branches off as a new kind, half the crowd going with it
                        {
                            if (!helped.Add(id) || cell[id] < 1 || g.Synth == 1) continue;
                            var ng = Dna.Write(Genome.Mutate(g, _rng, 4)).Replicate(_rng, 0.02).Read(g); int nid = _nextId++;
                            All.Add(nid, new Species { Id = nid, Parent = id, Root = All[id].Root, G = ng, Born = Years, Steps = All[id].Steps + 1, Spoke = All[id].Spoke });
                            if (Events != null) Events.Emit(EventTick, "species.new", WorldValue.OfId(Frame), WorldValue.Of((long)nid), WorldValue.Of((long)id));
                            double half = cell[id] * 0.5; cell[id] = half; cell[nid] = half; continue;
                        }
                        if (effect == "merge")                                              // two close kinds interbreed into one: their strands crossed, their crowds together
                        {
                            if (!helped.Add(id) || !cell.ContainsKey(id) || g.Synth == 1) continue;
                            foreach (int o in Sorted(cell))
                            {
                                if (o == id || !helped.Add(o)) continue; var og = All[o].G; if (og.Stage != g.Stage || og.Synth != g.Synth) continue;
                                All[id].G = Dna.Cross(Dna.Write(g), Dna.Write(og), _rng).Read(g); cell[id] += cell[o]; cell.Remove(o); break;
                            }
                            continue;
                        }
                        if (effect == "gene" || effect == "mutate")                        // the gene miracles: "different outcomes good and bad"
                        {
                            if (!helped.Add(id) || g.Synth == 1) continue;
                            var ng = g;
                            if (effect == "mutate") ng = Dna.Write(g).Replicate(_rng, Math.Min(0.2, 0.01 * a)).Read(g);
                            else { float v = Dna.Trait(g, who), d = (float)(0.1 * a) * (_rng.NextDouble() < 0.25 ? -1 : 1); Dna.SetTrait(ref ng, who, Math.Max(who == "Size" ? 0.5f : 0f, Math.Min(who == "Size" ? 3f : 1f, v + d))); }
                            All[id].G = ng; continue;
                        }
                        if (effect == "carry-genes")                                       // a virus moves genes between the kinds living here: each takes one gene from another, good or bad ("different outcomes good and bad")
                        {
                            if (cell.Count < 2 || !helped.Add(id)) continue;
                            int other = -1, pick = _rng.Below(cell.Count - 1), n = 0; foreach (int o in cell.Keys) if (o != id && n++ == pick) { other = o; break; }
                            if (other < 0 || All[other].G.Synth != g.Synth) continue;
                            var strand = Dna.Write(g); strand.Transfer(Dna.Write(All[other].G), _rng); All[id].G = strand.Read(g);
                            continue;
                        }
                        if (effect == "advance")                                           // the helping miracles (inspiration, wisdom, a golden age...): a thinking kind climbs its steps
                        {
                            // the Spark of Mind (who: minds) works only on a kind already close to a mind: one with brains (the stage below the
                            // big-brained) is tipped over, its head grown and its line counted as speaking from now; one already thinking climbs
                            if (who == "minds" && All[id].Spoke < 0 && g.Stage == StageNames.Length - 2 && helped.Add(id))
                            { var ng = g; ng.Stage = StageNames.Length - 1; ng.Head = Math.Max(ng.Head, 0.8f); All[id].G = ng; All[id].Spoke = Years; continue; }
                            if (All[id].Spoke >= 0 && helped.Add(id)) { All[id].Steps += Math.Max(1, (int)Math.Round(a)); int rt = All[id].Root; if (Favoured.ContainsKey(rt)) { double pp; _favourPush.TryGetValue(rt, out pp); _favourPush[rt] = pp + Math.Max(1, a); } }   // (and toward the family the god chose)
                            continue;
                        }
                        double was = cell[id];
                        if (effect == "grow") cell[id] = Math.Min(Room, was * (1 + Math.Min(4, a)));
                        if (effect == "grow" && All[id].Spoke >= 0 && helped.Add(id)) All[id].Steps++;   // a thinking kind the god helps climbs its steps sooner (wild, tribes, villages... space): "its all based on how the god helps the life to evolve if ur on it you can get there quicker"
                        else if (Shielded.Contains(k)) continue;
                        else { double n = was * (1 - Math.Min(1, a)); Died(id, was - (n < 0.05 ? 0 : n)); if (n < 0.05) cell.Remove(id); else cell[id] = n; }
                    }
                }
                var next = new List<int>(); foreach (int k in ring) foreach (int j in Near[k]) if (done.Add(j)) next.Add(j);
                next.Sort(); ring = next; a *= 0.5;
            }
        }

        /// <summary>The machine goals and wants (content/game/machine-goals.dnat), in content order, with how hostile to life each is
        /// (its group's: guarding life 0, serving 0.1, its own 0.5, against life 1). Loaded once by the game; empty, kinds hold no named goal.</summary>
        public static string[] MachineGoals = new string[0];
        public static double[] MachineGoalHostility = new double[0];
        public static void LoadMachineGoals(ContentLibrary content)
        {
            var ids = new List<string>(); var hs = new List<double>(); double h;
            foreach (var e in content.OfKind("machine-goals.dnat", "machine-goal"))
                if (double.TryParse(e.Get("hostility", ""), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out h)) { ids.Add(e.Id); hs.Add(h); }
            MachineGoals = ids.ToArray(); MachineGoalHostility = hs.ToArray();
        }

        /// <summary>The synthetic tech lines (content/game/synthetic-tech.dnat), in content order, and each one's group: the modules a
        /// machine kind can hold. Body: it bears the god's kills better; Power: it grows faster; Spread: it spreads faster; Against life:
        /// it kills harder; Mind: its mind holds its makers' intent longer.</summary>
        public static string[] Tech = new string[0];
        public static string[] TechGroup = new string[0];
        public static void LoadTech(ContentLibrary content)
        {
            var ids = new List<string>(); var gs = new List<string>();
            foreach (var e in content.OfKind("synthetic-tech.dnat", "synthetic-tech")) { ids.Add(e.Id); gs.Add(e.Get("group", "")); if (ids.Count == 128) break; }
            Tech = ids.ToArray(); TechGroup = gs.ToArray();
        }
        private static bool Has(Genome g, int k) { int b = 1 << (k & 31); switch (k >> 5) { case 0: return (g.ModsA & b) != 0; case 1: return (g.ModsB & b) != 0; case 2: return (g.ModsC & b) != 0; default: return (g.ModsD & b) != 0; } }
        private static Genome Give(Genome g, int k) { int b = 1 << (k & 31); switch (k >> 5) { case 0: g.ModsA |= b; break; case 1: g.ModsB |= b; break; case 2: g.ModsC |= b; break; default: g.ModsD |= b; break; } return g; }
        /// <summary>A machine kind made from its modules (TODO "Tech & machine generator"): each group of its parts with how many and the first
        /// few by name, its body following what it holds (a crawler of a few parts, a walker and builder of many, a swarm-mind past thirty).</summary>
        public static string MachineOf(Genome g)
        {
            if (g.Synth != 1) return null; var groups = new SortedDictionary<string, List<string>>();
            for (int k = 0; k < Tech.Length; k++) if (Has(g, k)) { List<string> l; if (!groups.TryGetValue(TechGroup[k], out l)) groups[TechGroup[k]] = l = new List<string>(); l.Add(Tech[k].Replace('-', ' ')); }
            int n = Modules(g, null); var o = new List<string>();
            foreach (var kv in groups) o.Add(kv.Key.ToLowerInvariant() + ": " + string.Join(", ", kv.Value.GetRange(0, Math.Min(3, kv.Value.Count)).ToArray()) + (kv.Value.Count > 3 ? " +" + (kv.Value.Count - 3) : ""));
            string body = n >= 30 ? "a swarm-mind of countless parts" : n >= 12 ? "a walker and builder of many parts" : n >= 4 ? "a crawler of a few parts" : "a seed machine of one or two parts";
            return body + " (" + n + " modules)" + (o.Count > 0 ? "; " + string.Join("; ", o.ToArray()) : "");
        }
        internal static int Modules(Genome g, string group) { int n = 0; for (int k = 0; k < Tech.Length; k++) if (Has(g, k) && (group == null || TechGroup[k] == group)) n++; return n; }

        // a machine kind upgrades by its own growth: one module each time its numbers double past ten crowds (advancement, not a clock),
        // a weapon more likely the more hostile it is, the rest by its makers' image and chance
        private Genome Upgrade(Species sp, Genome g)
        {
            if (Tech.Length == 0) return g;
            int have = Modules(g, null), want = sp.Total < 10 ? 1 : 1 + (int)Math.Floor(Math.Log(sp.Total / 10) / Math.Log(2));
            if (All.ContainsKey(g.Maker) && All[g.Maker].G.Synth != 1) want += 2;     // (its makers' knowledge, while it answers to them)
            while (have < Math.Min(want, Tech.Length))
            {
                var free = new List<int>(); for (int k = 0; k < Tech.Length; k++) if (!Has(g, k)) free.Add(k);
                var weapons = free.FindAll(k => TechGroup[k] == "Against life");
                var from = weapons.Count > 0 && _rng.NextDouble() < g.Hostile ? weapons : free;
                int pick = from[_rng.Below(from.Count)];
                g = Give(g, pick); have++;
                if (Events != null) Events.Emit(EventTick, "synthetic.module", WorldValue.OfId(Frame), WorldValue.Of((long)sp.Id), WorldValue.Of(Tech[pick]));
            }
            return g;
        }

        // the goal a machine mind holds most: one of those whose hostility is nearest its own, the same one while it stays among them
        private int GoalFor(Genome g)
        {
            if (MachineGoals.Length == 0) return 0;
            double best = double.MaxValue; foreach (double h in MachineGoalHostility) best = Math.Min(best, Math.Abs(h - g.Hostile));
            if (g.Goal > 0 && g.Goal <= MachineGoals.Length && Math.Abs(MachineGoalHostility[g.Goal - 1] - g.Hostile) <= best + 1e-9) return g.Goal;
            var near = new List<int>(); for (int k = 0; k < MachineGoals.Length; k++) if (Math.Abs(MachineGoalHostility[k] - g.Hostile) <= best + 1e-9) near.Add(k);
            return near[_rng.Below(near.Count)] + 1;
        }

        /// <summary>How much synthetic life there is on the planet (crowds of machines), apart from life's own count.</summary>
        public double Machines { get; private set; }

        // a machine kind's step: it grows on matter and power, not food (space is its home, so it spreads anywhere); every life it
        // kills is murder, which feeds no god; its one goal weight drifts toward its makers' intent while they live, toward its own
        // (rising hostility) once they are gone and it is orphaned (docs/SYNTHETIC-MODEL.md 2, 3, 6)
        private readonly HashSet<int> _drifted = new HashSet<int>();
        private readonly HashSet<long> _took = new HashSet<long>();      // (assimilation told once a step for each pair, not per region)

        // two machine kinds in one region fight (docs/SYNTHETIC-MODEL.md 4): its strength is its crowds there times its modules. Three
        // times the other's or more and it takes it in at once: its crowds, its modules and some of its goals (hostility halfway toward
        // the taken kind's). Closer than that, it is a war: each loses a share by the other's strength. Machines killing machines feed no god.
        private void Assimilate(Species sp, Dictionary<int, double> cell, double kyr)
        {
            foreach (int id in Sorted(cell))
            {
                if (id == sp.Id || !cell.ContainsKey(id) || !cell.ContainsKey(sp.Id)) continue;
                var other = All[id]; if (other.G.Synth != 1) continue;
                double mine = cell[sp.Id] * (1 + Modules(sp.G, null)), theirs = cell[id] * (1 + Modules(other.G, null));
                if (mine >= 3 * theirs)
                {
                    var g = sp.G; g.ModsA |= other.G.ModsA; g.ModsB |= other.G.ModsB; g.ModsC |= other.G.ModsC; g.ModsD |= other.G.ModsD; g.Hostile = (g.Hostile + other.G.Hostile) / 2; sp.G = g;
                    cell[sp.Id] = Math.Min(Room, cell[sp.Id] + cell[id]); cell.Remove(id);
                    if (Events != null && _took.Add(((long)sp.Id << 32) | (uint)id)) Events.Emit(EventTick, "synthetic.assimilated", WorldValue.OfId(Frame), WorldValue.Of((long)sp.Id), WorldValue.Of((long)id));
                }
                else if (theirs < 3 * mine)
                {
                    double t = mine + theirs, lose = Math.Min(0.9, 0.2 * kyr);
                    _cause = "murder";
                    try
                    {
                        double a = cell[sp.Id] * (1 - lose * theirs / t), b = cell[id] * (1 - lose * mine / t);
                        Died(sp.Id, cell[sp.Id] - a); Died(id, cell[id] - b);
                        if (a < 0.05) cell.Remove(sp.Id); else cell[sp.Id] = a;
                        if (b < 0.05) cell.Remove(id); else cell[id] = b;
                    }
                    finally { _cause = "disaster"; }
                }
            }
        }
        private void StepMachine(Species sp, int i, Dictionary<int, double> cell, double years, List<KeyValuePair<int, KeyValuePair<int, double>>> add)
        {
            double kyr = years / 1000.0; var g = sp.G;
            if (_drifted.Add(sp.Id))                                       // (its mind drifts once a step, however many regions it holds)
            {
            bool linked = All.ContainsKey(g.Maker) && All[g.Maker].G.Synth != 1;
            if (!linked && g.Orphan == 0) { g.Orphan = 1; if (Events != null) Events.Emit(EventTick, "synthetic.orphaned", WorldValue.OfId(Frame), WorldValue.Of((long)sp.Id)); }
            double toward = linked ? 0.1 : 1.0, rate = (linked ? 0.01 : 0.03) / (1 + 0.5 * Modules(g, "Mind"));
            g.Hostile = (float)(toward + (g.Hostile - toward) * Math.Exp(-rate * kyr));
            g = Upgrade(sp, g);
            int goal = GoalFor(g);
            if (goal != g.Goal) { g.Goal = goal; if (Events != null && goal > 0) Events.Emit(EventTick, "synthetic.goal", WorldValue.OfId(Frame), WorldValue.Of((long)sp.Id), WorldValue.Of(MachineGoals[goal - 1])); }
            sp.G = g;
            }
            double grow = (0.1 + 0.03 * Modules(g, "Power")) * (g.Cyborg == 1 ? 0.5 + 0.5 * Nutrients(i) : 1);   // (a cyborg kind needs some food too)
            double n = Math.Min(Room, cell[sp.Id] * Math.Exp(Math.Min(4, grow * kyr)));
            cell[sp.Id] = n;
            double share = Math.Min(0.9, g.Hostile * g.Hostile * 0.05 * (1 + 0.25 * Modules(g, "Against life")) * kyr * Math.Min(1, n / 10));
            if (share > 0.001)
            {
                _cause = "murder";
                try { foreach (int id in Sorted(cell)) { if (id == sp.Id || All[id].G.Synth == 1) continue; double was = cell[id], m = was * (1 - share); Died(id, was - (m < 0.05 ? 0 : m)); if (m < 0.05) cell.Remove(id); else cell[id] = m; } }
                finally { _cause = "disaster"; }
            }
            if (g.Hostile > 0.5)
            {
                // a hostile kind takes living bodies in (animals with nerves and more): they become its cyborg parts, gone from life
                double took = 0;
                _cause = "murder";
                try
                {
                    foreach (int id in Sorted(cell))
                    {
                        if (id == sp.Id || All[id].G.Synth == 1 || All[id].G.Stage < 3) continue;
                        double was = cell[id], m = was * (1 - Math.Min(0.5, (g.Hostile - 0.5) * 0.1 * kyr));
                        Died(id, was - (m < 0.05 ? 0 : m)); took += was - (m < 0.05 ? 0 : m);
                        if (m < 0.05) cell.Remove(id); else cell[id] = m;
                    }
                }
                finally { _cause = "disaster"; }
                if (took > 0)
                {
                    cell[sp.Id] = Math.Min(Room, cell[sp.Id] + took * 0.5);
                    if (g.Cyborg == 0) { g.Cyborg = 1; sp.G = g; if (Events != null) Events.Emit(EventTick, "synthetic.cyborg", WorldValue.OfId(Frame), WorldValue.Of((long)sp.Id)); }
                }
            }
            Assimilate(sp, cell, kyr);
            if (!cell.ContainsKey(sp.Id)) return;                              // (it was taken in itself)
            n = cell[sp.Id];
            if (_rng.NextDouble() < 1 - Math.Exp(-kyr * (0.1 + 0.05 * Modules(g, "Spread"))))
                add.Add(new KeyValuePair<int, KeyValuePair<int, double>>(Neighbour(i), new KeyValuePair<int, double>(sp.Id, Math.Min(n * 0.2, 1))));
        }

        // a species whose line reaches the last step of civilisation (into space) makes its first machine kind, once, in its own image
        // and where most of it lives: by advancement, never by a clock (docs/SYNTHETIC-MODEL.md 8.1)
        private void MakeMachines()
        {
            var made = new HashSet<int>();
            foreach (var sp in All.Values) if (sp.G.Synth == 1) made.Add(sp.Root);              // (one machine kind per civilisation: per family line)
            foreach (var sp in Extinct.Values) if (sp.G.Synth == 1) made.Add(sp.Root);
            var order = new List<int>(All.Keys); order.Sort();
            foreach (int sid in order)
            {
                var sp = All[sid];
                if (sp.G.Synth == 1 || made.Contains(sp.Root) || CivStep(sp) < CivSteps.Length - 1) continue;
                int best = -1; double most = 0;
                for (int k = 0; k < _cells.Length; k++) { double c; if (_cells[k].TryGetValue(sid, out c) && c > most) { most = c; best = k; } }
                if (best < 0) continue;
                var g = sp.G; g.Synth = 1; g.Maker = sid; g.Orphan = 0; g.Hostile = 0.1f; g.Photo = 0; g.Graze = 0; g.Hunt = 0;
                int nid = _nextId++;
                All.Add(nid, new Species { Id = nid, Parent = sid, Root = sp.Root, G = g, Born = Years, Spoke = -1 });
                _cells[best][nid] = 1;
                made.Add(sp.Root);
                if (Events != null) Events.Emit(EventTick, "synthetic.made", WorldValue.OfId(Frame), WorldValue.Of((long)nid), WorldValue.Of((long)sid));
            }
        }

        /// <summary>A machine god's power on the machine kinds at a spot and in rings round it (content/game/machine-powers.dnat):
        /// "grow" multiplies them, "module" gives each a new module, "rouse" pushes their minds toward their own goals, "kill" sets them
        /// on the life round them (murder: no souls). Halves each ring out, as the god's other powers do.</summary>
        public void MachineNudge(double x, double y, double z, int area, string effect, double amount)
        {
            int i = RegionAt(x, y, z); var done = new HashSet<int> { i }; var ring = new List<int> { i }; double a = amount;
            var moduled = new HashSet<int>();
            for (int r = 1; r <= Math.Max(1, area) && ring.Count > 0; r++)
            {
                foreach (int k in ring)
                {
                    var cell = _cells[k];
                    foreach (int id in Sorted(cell))
                    {
                        if (!cell.ContainsKey(id)) continue;
                        var sp = All[id];
                        if (sp.G.Synth != 1) continue;
                        if (effect == "grow") cell[id] = Math.Min(Room, cell[id] * (1 + Math.Min(4, a)));
                        else if (effect == "rouse") { var g = sp.G; g.Hostile = (float)Math.Min(1, g.Hostile + a); sp.G = g; }
                        else if (effect == "module" && moduled.Add(id) && Tech.Length > 0)
                        {
                            var g = sp.G; var free = new List<int>(); for (int t = 0; t < Tech.Length; t++) if (!Has(g, t)) free.Add(t);
                            if (free.Count > 0) { int pick = free[_rng.Below(free.Count)]; sp.G = Give(g, pick); if (Events != null) Events.Emit(EventTick, "synthetic.module", WorldValue.OfId(Frame), WorldValue.Of((long)id), WorldValue.Of(Tech[pick])); }
                        }
                        else if (effect == "kill")
                        {
                            _cause = "murder";
                            try { foreach (int o in Sorted(cell)) { if (All[o].G.Synth == 1) continue; double was = cell[o], m = was * (1 - Math.Min(1, a)); Died(o, was - (m < 0.05 ? 0 : m)); if (m < 0.05) cell.Remove(o); else cell[o] = m; } }
                            finally { _cause = "disaster"; }
                        }
                    }
                }
                var next = new List<int>(); foreach (int k in ring) foreach (int j in Near[k]) if (done.Add(j)) next.Add(j);
                next.Sort(); ring = next; a *= 0.5;
            }
        }

        private string _cause = "disaster";                                     // what the deaths Kill causes are told as

        /// <summary>The god reaping by hand (harvest.reap): everything living in the region at that spot dies, and with area 2 or more
        /// half of what lives in the regions round it, each ring out halving again. Reaped deaths pay souls (DESIGN Round 24).</summary>
        public void Reap(double x, double y, double z, int area)
        {
            _cause = "reaped";
            try
            {
                int i = RegionAt(x, y, z); var done = new HashSet<int> { i }; var ring = new List<int> { i }; double share = 1;
                for (int a = 1; a <= Math.Max(1, area) && ring.Count > 0; a++)
                {
                    foreach (int k in ring) Kill(k, share);
                    var next = new List<int>(); foreach (int k in ring) foreach (int j in Near[k]) if (done.Add(j)) next.Add(j);
                    next.Sort(); ring = next; share *= 0.5;
                }
            }
            finally { _cause = "disaster"; }
        }

        private void Kill(int i, double share)
        {
            if (Shielded.Contains(i)) return;                                   // (a sanctuary: no disaster reaches it)
            var cell = _cells[i]; var ids = Sorted(cell);
            foreach (int id in ids)
            {
                double s = All[id].G.Synth == 1 ? share / (1 + 0.3 * Modules(All[id].G, "Body")) : share;   // (armour, self-repair: machines bear it better)
                double was = cell[id], n = was * (1 - s);
                if (All[id].G.Stage <= 1) n = Math.Max(n, Math.Min(was, 0.1));   // microbes deep in the rock and at vents ride it out
                Died(id, was - (n < 0.05 ? 0 : n));
                if (n < 0.05) cell.Remove(id); else cell[id] = n;
            }
        }

        // the life a disaster kills, told to the game as natural death (crowds rounded to whole deaths of a crowd each)
        private void Died(int species, double crowds)
        {
            _deadLately += Math.Max(0, crowds);                                          // (what dies feeds the rot-eaters and the soil: see GodGround)
            if (Events == null || crowds <= 0) return;
            long n = (long)Math.Round(crowds);                                            // a crowd's death pays as one natural death (to be balanced)
            string cause = _cause != "murder" && Machines > LifeCrowds ? "held-by-machines" : _cause;   // (a world the machines hold gives off no souls)
            if (n > 0) Events.Count(EventTick, "death", n, WorldValue.OfId(Frame), WorldValue.Of((long)species), WorldValue.Of(cause));
        }

        /// <summary>The system this planet's star is: when it dies the planet's life dies with it.</summary>
        public ulong SystemFrame { get; set; }
        /// <summary>Hears the world: its star's death (star.died or supernova on this planet's System frame) ends almost all its life
        /// (the deep microbes may ride out a white dwarf's slow end, never a supernova). Natural death, so it pays the god.</summary>
        // (heard as the tick ends, so its deaths are counted on the next tick: the one the world opens next)
        public void HearStar(WorldEvents events)
        {
            events.Hear("supernova", e => { if (e.Args.Length > 0 && e.Args[0].Kind == WorldValue.Kinds.Id && e.Args[0].Id == SystemFrame) { EventTick = e.Tick + 1; GlobalKill(1.0, false); } });
            events.Hear("star.died", e => { if (e.Args.Length > 0 && e.Args[0].Kind == WorldValue.Kinds.Id && e.Args[0].Id == SystemFrame) { EventTick = e.Tick + 1; GlobalKill(0.999); } });
        }

        private int Neighbour(int i) { return Near[i][_rng.Below(6)]; }

        /// <summary>The species living at a spot, most numerous first, with how many crowds of each.</summary>
        public List<KeyValuePair<Species, double>> At(double x, double y, double z)
        {
            var list = new List<KeyValuePair<Species, double>>();
            lock (Gate) foreach (var kv in _cells[RegionAt(x, y, z)]) list.Add(new KeyValuePair<Species, double>(All[kv.Key], kv.Value));
            list.Sort((a, b) => b.Value.CompareTo(a.Value));
            return list;
        }

        /// <summary>The highest stage reached by the species living at a spot (-1 if none).</summary>
        public int StageAt(double x, double y, double z)
        {
            int best = -1; foreach (var kv in _cells[RegionAt(x, y, z)]) best = Math.Max(best, All[kv.Key].G.Stage);
            return best;
        }

        /// <summary>How many of the planet's regions hold any life.</summary>
        public int RegionsWithLife() { int n = 0; foreach (var c in _cells) if (c.Count > 0) n++; return n; }
        public int RegionCount { get { return _cells.Length; } }
    }
}
