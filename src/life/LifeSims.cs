// DNA-AND · simulation · the life of every open world, on the one world: each world PlanetSims keeps open gets its own
// PlanetLife, stepped by the tick after the world's ground, by the years that world itself lived (its own clock). Its
// events (species, stages, census, deaths) go out on the world's events under the world's frame, and its star's death
// ends it. Saved with the world (LIFS), so a replay is exact in life too.
using System;
using System.Collections.Generic;
using DnaAnd.Core;

namespace DnaAnd.Sim
{
    internal sealed class LifeSims : ISavedSim
    {
        private sealed class Lives { public PlanetLife Life; public double Stepped; public ulong System; }
        private readonly PlanetSims _worlds;
        private readonly SortedDictionary<ulong, Lives> _lives = new SortedDictionary<ulong, Lives>();
        private readonly Dictionary<ulong, Chunk> _waiting = new Dictionary<ulong, Chunk>();

        /// <summary>Life riding on <paramref name="worlds"/>: add it to the world after them.</summary>
        public LifeSims(PlanetSims worlds) { _worlds = worlds; }

        private sealed class Effect { public string Kind, Who; public double Amount; }
        private readonly Dictionary<string, Effect> _effects = new Dictionary<string, Effect>(StringComparer.Ordinal);

        /// <summary>The powers that act on life (life-effect, life-who, life-amount in powers.dnat), heard as power.applied on an open world:
        /// args power id, frame id, and when the engine gives them the spot (x, y, z), area and strength (else the planet's first region,
        /// area 1, strength 5). Strength 1 to 10 scales the amount (5 is as written).</summary>
        public void HearPowers(WorldEvents events, ContentLibrary content)
        {
            PlanetLife.SignNames.Clear(); foreach (var e in content.OfKind("intelligent.dnat", "sign")) PlanetLife.SignNames.Add(e.Get("name", e.Id).ToLowerInvariant());
            PlanetLife.Transport.Clear(); foreach (var e in content.OfKind("transport.dnat", "transport")) PlanetLife.Transport.Add(e.Get("name", e.Id).ToLowerInvariant());   // (in order: walking ... rockets)
            PlanetLife.Society.Clear(); foreach (var e in content.OfKind("society.dnat", "society")) { string g = e.Get("group", ""); List<string> l; if (!PlanetLife.Society.TryGetValue(g, out l)) PlanetLife.Society[g] = l = new List<string>(); l.Add(e.Get("name", e.Id)); }
            PlanetLife.TechTree.Clear(); foreach (var e in content.OfKind("tech.dnat", "tech")) { string g = e.Get("group", ""); List<string> l; if (!PlanetLife.TechTree.TryGetValue(g, out l)) PlanetLife.TechTree[g] = l = new List<string>(); l.Add(e.Get("name", e.Id)); }
            PlanetLife.Customs.Clear(); foreach (var e in content.OfKind("customs.dnat", "custom")) PlanetLife.Customs.Add(e.Get("name", e.Id).ToLowerInvariant());
            ColonyKinds.Clear(); foreach (var e in content.OfKind("colonies.dnat", "colony")) ColonyKinds.Add(e.Get("name", e.Id));   // (the 100 kinds of colony)
            PlanetLife.RealGenera.Clear();
            foreach (var kv in new[] { new[] { "fungi", "fungi.dnat", "genus" }, new[] { "archaea", "archaea.dnat", "genus" }, new[] { "bacteria", "bacteria.dnat", "genus" }, new[] { "plants", "plants.dnat", "genus" }, new[] { "animals", "animals.dnat", "genus" }, new[] { "single", "protists.dnat", "protist" }, new[] { "viruses", "viruses.dnat", "family" } })
            { var l = new List<string>(); foreach (var e in content.OfKind("life/" + kv[1], kv[2])) l.Add(kv[2] == "genus" ? e.Get("name", e.Id).Split(' ')[0] : char.ToUpperInvariant(e.Id[0]) + e.Id.Substring(1).Split('-')[0]); if (l.Count == 0) foreach (var e in content.OfKind(kv[1], kv[2])) l.Add(kv[2] == "genus" ? e.Get("name", e.Id).Split(' ')[0] : char.ToUpperInvariant(e.Id[0]) + e.Id.Substring(1).Split('-')[0]); PlanetLife.RealGenera[kv[0]] = l; }   // (real names for real plus invented)
            PlanetLife.ClimateTypes.Clear(); foreach (var e in content.OfKind("earth.dnat", "climate-type")) PlanetLife.ClimateTypes.Add(e.Get("name", e.Id));
            PlanetLife.SoilTypes.Clear(); foreach (var e in content.OfKind("earth.dnat", "soil-type")) PlanetLife.SoilTypes.Add(e.Get("name", e.Id));
            PlanetLife.Disasters.Clear(); foreach (var e in content.OfKind("earth.dnat", "disaster")) PlanetLife.Disasters.Add(e.Get("name", e.Id));   // (the natural disasters)
            PlanetLife.SpaceTech.Clear(); foreach (var kind in new[] { "habitat", "ship", "mega" }) foreach (var e in content.OfKind("space-tech.dnat", kind)) PlanetLife.SpaceTech.Add(new[] { kind, e.Get("name", e.Id) });   // (every station, ship and megastructure kind)
            PlanetLife.HarvestSteps.Clear(); PlanetLife.HarvestJumps.Clear(); foreach (var e in content.OfKind("ages.dnat", "age")) { PlanetLife.HarvestSteps.Add(e.Get("harvest", e.Get("name", e.Id))); PlanetLife.HarvestJumps.Add(e.Get("jump", "") == "yes"); }   // (the 100 harvest steps)
            PlanetLife.Writing.Clear(); foreach (var e in content.OfKind("languages.dnat", "writing")) PlanetLife.Writing.Add(e.Get("name", e.Id).ToLowerInvariant());
            PlanetLife.Governments.Clear(); foreach (var e in content.OfKind("governments.dnat", "government")) PlanetLife.Governments.Add(e.Get("name", e.Id).ToLowerInvariant());
            PlanetLife.Wars.Clear(); foreach (var e in content.OfKind("wars.dnat", "conflict")) PlanetLife.Wars.Add(e.Get("name", e.Id).ToLowerInvariant());
            foreach (var k in new[] { "settlement", "layout", "district", "infra", "material" }) { var l = new List<string>(); foreach (var e in content.OfKind("cities.dnat", k)) l.Add(e.Get("name", e.Id).ToLowerInvariant()); PlanetLife.City[k] = l; }   // (content/cities.dnat: sizes, layouts, districts, infrastructure, materials, each in order)
            PlanetLife.Tamed.Clear(); foreach (var e in content.OfKind("domesticated.dnat", "tamed")) PlanetLife.Tamed.Add(e.Get("name", e.Id).ToLowerInvariant());
            PlanetLife.GroupSteps.Clear(); foreach (var e in content.OfKind("groups.dnat", "group")) PlanetLife.GroupSteps.Add(e.Get("name", e.Id));   // (the 100-step grouping ladder)
            PlanetLife.Endings.Clear(); foreach (var e in content.OfKind("endings.dnat", "ending")) PlanetLife.Endings.Add(e.Get("name", e.Id) + ": " + e.Get("says", "").ToLowerInvariant());   // (the 100 ways civilisations end)
            var fs = System.Globalization.NumberStyles.Float; var ci = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var p in content.OfKind("powers.dnat", "power"))
            {
                string kind = p.Get("life-effect", ""); double amt;
                if (kind.Length == 0 || !double.TryParse(p.Get("life-amount", "0"), fs, ci, out amt)) continue;
                _effects[p.Id] = new Effect { Kind = kind, Who = p.Get("life-who", "all"), Amount = amt };
            }
            events.Hear("power.applied", e =>
            {
                Effect fx; Lives l;
                if (e.Args.Length < 2 || e.Args[0].Kind != WorldValue.Kinds.Text || !_effects.TryGetValue(e.Args[0].S, out fx)) return;
                if (e.Args[1].Kind != WorldValue.Kinds.Id || !_lives.TryGetValue(e.Args[1].Id, out l)) return;
                double x = 0, y = 1, z = 0; int area = 1; double strength = 5;
                if (e.Args.Length >= 7) { x = e.Args[2].D; y = e.Args[3].D; z = e.Args[4].D; area = (int)e.Args[5].L; strength = e.Args[6].L; }
                l.Life.EventTick = e.Tick + 1;                               // (heard at the tick's end: its deaths are told on the next tick)
                l.Life.Nudge(x, y, z, Math.Max(1, Math.Min(8, area)), fx.Kind, fx.Who, fx.Amount * Math.Max(1, Math.Min(10, strength)) / 5.0);
            });
            // a great eruption (Unity Universe's planet.eruption: frame, VEI, x y z): round it life is buried in ash and lava, and from VEI 7 the
            // ash cools the whole world for years (a volcanic winter), a share of every region's life dying with it; a super-eruption (VEI 8)
            // is one of the real causes of mass extinctions (TODO "Each process changes the others": volcanoes cause die-offs)
            events.Hear("planet.eruption", e =>
            {
                Lives l; if (e.Args.Length < 5 || e.Args[0].Kind != WorldValue.Kinds.Id || !_lives.TryGetValue(e.Args[0].Id, out l)) return;
                double vei = e.Args[1].D; if (vei < 5) return;
                l.Life.EventTick = e.Tick + 1;
                lock (l.Life.Gate)
                {
                    l.Life.Disaster(e.Args[2].D, e.Args[3].D, e.Args[4].D, Math.Min(0.95, 0.15 * (vei - 4)));
                    l.Life.MarkVolcanic(e.Args[2].D, e.Args[3].D, e.Args[4].D);   // (and leaves rich volcanic soil behind)
                    if (vei >= 7) l.Life.GlobalKill(vei >= 8 ? 0.3 : 0.05);
                }
            });
        }

        public PlanetLife Get(ulong frame) { Lives l; return _lives.TryGetValue(frame, out l) ? l.Life : null; }
        /// <summary>Every open world's life with its star system's frame (the tree of life sorted by world, system or all).</summary>
        public List<Tuple<ulong, PlanetLife, ulong>> Worlds() { var o = new List<Tuple<ulong, PlanetLife, ulong>>(); foreach (var kv in _lives) o.Add(Tuple.Create(kv.Key, kv.Value.Life, kv.Value.System)); return o; }
        /// <summary>Whether a thinking kind on any open world has reached this civilisation step (PlanetLife.CivSteps), e.g. 5: into space.</summary>
        /// <summary>Whether living things anywhere have first used element z (TODO "Powers and abilities unlocked by the tech of life": each element
        /// unlocks once living things first use it). Life's own six (H, C, N, O, P, S) with the first life; magnesium with light-eaters (their
        /// green), calcium with shells and bones, iron with blood, sodium, potassium and chlorine with nerves, silicon with glass-shelled cells;
        /// the rest as peoples mine and work them: copper, silver, gold and tin from villages, lead, mercury and zinc from towns, the others to
        /// uranium from cities. Once used, kept open (the one being asked is cached).</summary>
        public bool ElementUsed(int z)
        {
            if (_used.Contains(z)) return true;
            bool any = false, photo = false, hard = false, blood = false, nerves = false, glass = false; int civ = 0;
            foreach (var kv in _lives)
            {
                var life = kv.Value.Life; if (life.Sparks == 0) continue;
                lock (life.Gate) foreach (var sp in life.All.Values)
                {
                    var g = sp.G; if (g.Synth == 1) continue; any = true;
                    if (g.Photo > 0.5f) photo = true; if (g.Armour > 0.4f || (g.Stage >= 3 && g.Size >= 0.8f)) hard = true;
                    if (g.Stage >= 3) { blood = true; nerves = true; } if (g.Stage == 1 && g.Armour > 0.4f) glass = true;
                    if (sp.Spoke >= 0) civ = Math.Max(civ, life.CivStep(sp) + 1);
                }
            }
            bool used = z == 1 || z == 6 || z == 7 || z == 8 || z == 15 || z == 16 ? any : z == 12 ? photo : z == 20 ? hard : z == 26 ? blood || civ >= 3
                : z == 11 || z == 19 || z == 17 ? nerves : z == 14 ? glass || civ >= 3 : z == 29 || z == 47 || z == 79 || z == 50 ? civ >= 3
                : z == 82 || z == 80 || z == 30 ? civ >= 4 : z <= 92 && civ >= 5;
            if (used) _used.Add(z); return used;
        }
        private readonly HashSet<int> _used = new HashSet<int>();
        public bool AnyCivAt(int step)
        {
            foreach (var kv in _lives) { var life = kv.Value.Life; lock (life.Gate) foreach (var sp in life.All.Values) if (sp.G.Synth == 0 && life.CivStep(sp) >= step) return true; }
            return false;
        }
        /// <summary>Opens and lets go of life as the worlds open and close: <paramref name="systemOf"/> gives a world's star system
        /// frame, <paramref name="groundOf"/> its ground. Add this to the world after its PlanetSims.</summary>
        public void Hook(Func<ulong, ulong> systemOf, Func<PlanetWorld, Func<double, double, double, double>> groundOf)
        {
            _worlds.Opened = (w, p) => Open(w, p, systemOf(p.Frame), groundOf(p));
            _worlds.Closed = f => Close(f);
        }


        /// <summary>Gives an open world its life (dead until the first spark), heard by the game, ending with its star.</summary>
        public PlanetLife Open(WorldState w, PlanetWorld world, ulong systemFrame, Func<double, double, double, double> groundAt)
        {
            Lives l;
            if (_lives.TryGetValue(world.Frame, out l)) return l.Life;
            var life = new PlanetLife(groundAt, world.Spec.Seed ^ 0x4C494645UL) { Events = w.Events, Frame = world.Frame, SystemFrame = systemFrame, EventTick = w.Tick, StarK = world.Spec.StarK > 0 ? world.Spec.StarK : 5772 };
            l = new Lives { Life = life, Stepped = world.Lived, System = systemFrame };
            Chunk saved;
            if (_waiting.TryGetValue(world.Frame, out saved)) { ReadInto(l, saved); _waiting.Remove(world.Frame); }
            life.Weather = world.Weather; life.Surface = world.Surface; life.RegionMap = world.Regions;   // (the world's own weather and ground feed it: upwelling, soil, river mud)
            life.HearStar(w.Events);
            world.Life = life;
            _lives[world.Frame] = l;
            // colonies in worlds not open (TODO "Spreading life and colonies"): colonists who set out for worlds beyond the open ones land when
            // a world opens: those of its own system first, then those that cross between the stars (step 26 and on), if they can live there
            foreach (var hv in _lives)   // (each home world keeps its own waiting colonists, saved with it)
            {
                if (hv.Key == world.Frame) continue; var home = hv.Value.Life; bool landed = false;
                lock (home.Gate) for (int q = home.Outbound.Count - 1; q >= 0; q--)
                {
                    var ob = home.Outbound[q]; Species sp; if (!home.All.TryGetValue((int)ob[0], out sp)) { home.Outbound.RemoveAt(q); continue; }
                    if (hv.Value.System != systemFrame && ob[1] < 26) continue; if (life.BestFit(sp.G) < 0.05) continue;
                    int pid = life.Colonise(sp); string pk = KindOfColony(sp, world.Frame, (int)ob[1]); if (pk != null) life.Colonies[pid] = pk; home.Outbound.RemoveAt(q); landed = true; break;
                }
                if (landed) break;
            }
            return life;
        }

        /// <summary>Lets a world's life go (with the world, when it closes); it is kept for the save until then.</summary>
        public void Close(ulong frame) { _lives.Remove(frame); _waiting.Remove(frame); }

        public void Tick(WorldState w, long tick, double years)
        {
            // each world's life steps on its own core (Jobs, one worker a core): a world's step reads only itself and the content lists loaded
            // at start, with its own random numbers, so the worlds can go side by side and still come out the same every run; what reads the
            // world (its radiation) is set first, one world after another, and the steps are counted off after
            var go = new List<Tuple<Lives, double, double>>();
            foreach (var kv in _lives)
            {
                var world = _worlds.Get(kv.Key); var l = kv.Value;
                if (world == null) continue;                                 // its world is closed: its life waits with it
                double lived = world.Lived - l.Stepped;
                if (lived <= 0) continue;
                // what reaches the ground from the star: the magnetic shield's lack, the ozone's lack (a god's flare or ozone), and any burst of
                // radiation (flare, cosmic rays, a supernova near): it burns life on land and, high, raises its mutations
                double core = world.Core != null ? world.Core.Radiation : 0.25, uv = world.Air != null ? 1 - world.Air.Shield : 0, burst = world.Weather != null ? world.Weather.Radiation : 0;
                l.Life.Radiation = Math.Min(1, core * 0.6 + uv * 0.4 + 0.15 * Math.Log10(1 + burst)); l.Life.Burst = burst;
                if (world.Air != null) { l.Life.WarmerK = world.Air.TempK - 288; l.Life.Oxygen = world.Air.O2; }   // (its air's warmth and oxygen, as the world has them now)
                l.Life.EventTick = tick; go.Add(Tuple.Create(l, lived, world.Lived));
            }
            if (go.Count == 1) go[0].Item1.Life.Step(go[0].Item2);
            else if (go.Count > 1) DnaAnd.Core.Jobs.For(go.Count, i => go[i].Item1.Life.Step(go[i].Item2));
            foreach (var g in go)
            {
                g.Item1.Stepped = g.Item3;
                g.Item1.Life.EventTick = tick + 1;                           // (what hits it after its step, a disaster heard at the tick's end, is told on the next tick)
            }
            // mining: a world's thinking life digs what its tech reaches, laying the minerals it brings up into its world's stock (Weather.Minerals),
            // the deeper its reach the more (placers and surface ores first); its colonies spend from that stock
            foreach (var kv in _lives)
            {
                var world = _worlds.Get(kv.Key); if (world == null || world.Weather == null || world.Weather.Minerals == null) continue;
                double reach = kv.Value.Life.MiningKmHere(); if (reach <= 0) continue;
                double add = 0.0005 * Math.Min(10, 1 + Math.Log10(1 + reach * 100)) * kv.Value.Life.MineStep();   // (the mines dig their regions' deposits out; what they bring up falls as those run out)
                for (int q = 0; q < world.Weather.Minerals.Length; q++) world.Weather.Minerals[q] = Math.Min(1, world.Weather.Minerals[q] + add);
            }
            Colonies(); OneMind();
            Dyson(w);
            Balance(w, tick);
        }

        // spacefaring kinds settle other worlds (TODO "Space travel and reaching other planets", "100 kinds of colony"): from travel step 11
        // (a Mars settlement) a kind sends colonists to another open world of its own system, from step 26 (the first star reached) to any
        // open world; rarely each step, and only where it hasn't settled yet
        private readonly HashSet<string> _settled = new HashSet<string>();
        /// <summary>A world's ten conditions, 0 (deadly) to 10 (like Earth), given by the game (UniverseView.WorldConditions); null: not known.</summary>
        public static Func<ulong, int[]> ConditionsOf;
        /// <summary>The tech each condition needs when it is harsh (TODO "World-condition matrix: 10 conditions x 10 levels, each needing its
        /// own tech"), in the order of the ten: temperature, gravity, air pressure, air makeup, radiation, water, day length, surface,
        /// magnetic shield, local life.</summary>
        public static readonly string[] ConditionTech = { "heated and cooled suits and domes", "exosuits and spin habitats", "pressure domes", "sealed air and breathing masks",
            "shielded roofs and buried cities", "ice mining and water recycling", "light farms", "floating platforms and drills", "magnetic shields", "quarantine and vaccines" };
        /// <summary>The travel step a world's conditions need: each condition at 7 or better none; below, ten steps more for every level
        /// worse (from step 11, to 90 at the worst), the harshest deciding. The tenth, local life, is a danger only to living colonists (its
        /// germs): a world thick with life (5 of 10 or more) needs quarantine and vaccines, step 30; machines are immune (see Colonies).</summary>
        public static int TechFor(int[] cond) { int need = 0; for (int i = 0; i < cond.Length && i < 9; i++) if (cond[i] < 7) need = Math.Max(need, Math.Min(90, 11 + (6 - cond[i]) * 10)); return need; }
        private readonly Random _crng = new Random(4242);
        /// <summary>How thick the nebula a star system sits in is, 0 (clear space) to 1 (deep in a dark cloud), by its frame (TODO
        /// "nebula-travel"): set by the game from the engine's nebula lookup; null until there is one (then space is clear).</summary>
        public static Func<ulong, double> NebulaOf;
        /// <summary>Gas gathered from nebulas by spacefaring peoples (nebula-travel: rich in gas resources), in the world's own measure.</summary>
        public double GasGathered { get; private set; }
        // a people's colonies on other worlds (home world, home kind, colony world, colony kind); a galactic mind (the galactic-mind layer,
        // Kardashev 3) thinks as one across them (TODO "Galactic mind AI": its colonies thinking as one across worlds): what any of them has
        // learned (its steps up the ladder) all of them know. Kept for this run (colonies made before a reload go on their own).
        // (each link kept on its home world's life, PlanetLife.ColonyLinks, so it is saved with that world)
        private void OneMind()
        {
            var links = new List<long[]>(); foreach (var kv in _lives) lock (kv.Value.Life.Gate) foreach (var cl in kv.Value.Life.ColonyLinks) links.Add(new[] { (long)kv.Key, cl[0], cl[1], cl[2] });
            foreach (var l in links)
            {
                Lives a, b; if (!_lives.TryGetValue((ulong)l[0], out a) || !_lives.TryGetValue((ulong)l[2], out b)) continue;
                Species ha, cb; lock (a.Life.Gate) a.Life.All.TryGetValue((int)l[1], out ha); lock (b.Life.Gate) b.Life.All.TryGetValue((int)l[3], out cb);
                if (ha == null || cb == null || ha.Spoke < 0 || ha.Extinct || cb.Extinct) continue;
                if (!PlanetLife.MindLayers(ha, a.Life.Kardashev(ha)).Contains("galactic mind") && !PlanetLife.MindLayers(cb, b.Life.Kardashev(cb)).Contains("galactic mind")) continue;
                int st = Math.Max(ha.Steps, cb.Steps); ha.Steps = st; cb.Steps = st;
            }
        }
        /// <summary>Fleets that have fought at a landing (War across galaxies).</summary>
        public int Battles { get; private set; }
        /// <summary>The 100 kinds of colony (content/game/colonies.dnat), in order: a colony's kind is one of those open to its people by
        /// its travel step (the first ones from step 11, all by step 100), picked by the people and the world it lands on.</summary>
        public static readonly List<string> ColonyKinds = new List<string>();
        private static string KindOfColony(Species sp, ulong world, int ts)
        {
            if (ColonyKinds.Count == 0) return null; int open = Math.Max(1, Math.Min(ColonyKinds.Count, ColonyKinds.Count * Math.Max(1, ts) / 100));
            ulong h = (ulong)(sp.Root * 2654435761L) ^ (world * 0x9E3779B97F4A7C15UL); return ColonyKinds[(int)(h % (ulong)open)];
        }
        private void Colonies()
        {
            var all = new List<KeyValuePair<ulong, Lives>>(_lives);
            foreach (var kv in all)
                foreach (var sp in new List<Species>(kv.Value.Life.All.Values))
                {
                    int ts = sp.G.Synth == 1 ? (PlanetLife.Modules(sp.G, null) >= 4 ? 30 : 0) : kv.Value.Life.TravelStep(sp);   // (machine kinds of four modules and more spread between worlds and stars like a people: TODO "Spreading like intelligent life")
                    if (ts < 11 || _crng.NextDouble() > 0.02) continue;
                    var targets = all.FindAll(o => o.Key != kv.Key && (ts >= 26 || o.Value.System == kv.Value.System));
                    if (targets.Count == 0 || _crng.NextDouble() < 0.3)   // (some set out for worlds not yet open, landing when one opens)
                    { var ho = kv.Value.Life; lock (ho.Gate) if (!ho.Outbound.Exists(o => o[0] == sp.Id)) { ho.Outbound.Add(new long[] { sp.Id, ts }); if (ho.Outbound.Count > 8) ho.Outbound.RemoveAt(0); } if (targets.Count == 0) continue; } var to = targets[_crng.Next(targets.Count)];
                    // the tech for the new world's conditions (TODO "tech-conditions"): a world it fits settles from step 11; a hard one (half
                    // fit) needs step 40, domes and suits; a hostile one (barely fit) step 60, sealed cities; none it can't live on at all before step 80
                    double fit = to.Value.Life.BestFit(sp.G); int need = fit >= 0.3 ? 11 : fit >= 0.15 ? 40 : fit >= 0.05 ? 60 : 80;
                    if (ConditionsOf != null) { var cond = ConditionsOf(to.Key); if (cond != null) { need = Math.Max(need, TechFor(cond)); if (cond.Length > 9 && cond[9] >= 5 && sp.G.Synth == 0) need = Math.Max(need, 30); } }   // (native life's germs: quarantine and vaccines for the living)   // (each of the ten conditions its own tech: the creator's choice)
                    if (ts < need) continue;
                    // thick nebulas slow travel (TODO "nebula-travel"): a ship out of or into a thick cloud goes slower, so fewer set out; and
                    // a people in or reaching a nebula gathers its gas (fuel), which spares its home world's minerals
                    double neb = NebulaOf != null ? Math.Max(NebulaOf(kv.Value.System), NebulaOf(to.Value.System)) : 0;
                    if (neb > 0 && _crng.NextDouble() < neb * 0.8) continue;
                    if (neb > 0.2) { GasGathered += neb; _settled.Add(kv.Key + ":" + sp.Root + ">" + to.Key + ":gas"); }
                    // and its resources (TODO "tech-resources"): a colony ship's metal and fuel come from its home world's minerals, each colony
                    // spending a share; a world mined out (minerals all but gone) sends no more until it finds more (a god's minerals miracle)
                    var home = _worlds.Get(kv.Key); if (neb <= 0.2 && home != null && home.Weather != null && home.Weather.Minerals != null)
                    {
                        double have = 0; foreach (var m in home.Weather.Minerals) have += m; have /= home.Weather.Minerals.Length;
                        if (have < -0.9) continue;
                        for (int q = 0; q < home.Weather.Minerals.Length; q++) home.Weather.Minerals[q] = Math.Max(-1, home.Weather.Minerals[q] - 0.02);
                    }
                    if (!_settled.Add(kv.Key + ":" + sp.Root + ">" + to.Key)) continue;
                    // fleets and battles between worlds (TODO "War across galaxies"): colonists landing where a thinking people of another
                    // line already lives come as a fleet, and the two fight at the landing: each loses a share by the other's tech
                    { var there = to.Value.Life; Species foe = null; lock (there.Gate) foreach (var o in there.All.Values) if (o.Spoke >= 0 && o.G.Synth == 0 && !o.Extinct && o.Root != sp.Root) { foe = o; break; }
                      if (foe != null) { string n1, n2; int a = kv.Value.Life.TechKnown(sp, out n1), b = there.TechKnown(foe, out n2); there.Battle(foe.Id, a > b ? 0.3 : 0.1); Battles++;
                          there.LastWar = "a fleet of kind " + sp.Id + " from another world fought kind " + foe.Id + " at its landing" + (a > b ? " and broke it" : ""); if (b > a + 10) continue; } }   // (a far stronger people throws the fleet back)
                    int cid = to.Value.Life.Colonise(sp); lock (kv.Value.Life.Gate) kv.Value.Life.ColonyLinks.Add(new[] { (long)sp.Id, (long)to.Key, (long)cid });
                    { string ck = KindOfColony(sp, to.Key, ts); if (ck != null) lock (to.Value.Life.Gate) to.Value.Life.Colonies[cid] = ck; }   // (each colony one of the 100 kinds)
                }
        }

        // the share of synthetic life against life in each galaxy (its open worlds summed): crossing a quarter, a half or three
        // quarters, up or down, is said as imbalance(galaxy, share), and the players answer with their sides (docs/SYNTHETIC-MODEL.md 7)
        private readonly SortedDictionary<ulong, int> _band = new SortedDictionary<ulong, int>();
        // Dyson builds (TODO "Dyson spheres", "tech-kardashev"): a Type II people raises a swarm round its home star, closing it into a sphere
        // as it climbs to Type III; sent to the engine (Unity Universe's dyson.build: system, completeness 0..1, builder) whenever it has grown
        // by a twentieth, once the world knows the command
        private readonly Dictionary<ulong, double> _dyson = new Dictionary<ulong, double>();
        private long _dysonSeq;
        /// <summary>How many times a megastructure has stripped a world of its system (tech-resources).</summary>
        public int StrippedWorlds { get; private set; }
        private void Dyson(WorldState w)
        {
            if (!w.Commands.Knows("dyson.build")) return;
            foreach (var kv in _lives)
            {
                var life = kv.Value.Life; double k = life.KardashevHere();
                lock (life.Gate) foreach (var sp in life.All.Values) if (sp.G.Synth == 1) { int m = PlanetLife.Modules(sp.G, null); if (m >= 6) k = Math.Max(k, Math.Min(3, 2 + 0.1 * (m - 6))); }   // (machines of six modules and more raise Dyson builds of their own)
                if (k < 2 || life.SystemFrame == 0) continue;
                double c = Math.Min(1, 0.1 + 0.9 * (k - 2)), had; _dyson.TryGetValue(life.SystemFrame, out had);
                if (c < had + 0.05 && !(c >= 1 && had < 1)) continue;
                _dyson[life.SystemFrame] = c;
                // megastructures strip whole planets (TODO "tech-resources"): each twentieth more of the sphere is taken from the worlds of its
                // own system, their minerals cut by a tenth (the barest first emptied), the builder's home spared till last
                {
                    double take = Math.Max(0.05, c - had);
                    foreach (var o in _lives) { if (o.Value.System != kv.Value.System || o.Key == kv.Key) continue; var ow = _worlds.Get(o.Key); if (ow == null || ow.Weather == null || ow.Weather.Minerals == null) continue;
                        for (int q = 0; q < ow.Weather.Minerals.Length; q++) ow.Weather.Minerals[q] = Math.Max(-1, ow.Weather.Minerals[q] - 2 * take); StrippedWorlds++; }
                }
                w.Commands.Add(new Command { Tick = w.Tick, Player = 0, Seq = (1L << 41) + (++_dysonSeq), Kind = "dyson.build",
                    Args = new[] { WorldValue.OfId(life.SystemFrame), WorldValue.Of(c), WorldValue.Of("a Type " + (k >= 3 ? "III" : "II") + " people of world " + kv.Key) } });
            }
        }

        private void Balance(WorldState w, long tick)
        {
            var life = new SortedDictionary<ulong, double>(); var machines = new SortedDictionary<ulong, double>();
            foreach (var kv in _lives)
            {
                var sys = w.Get(kv.Value.System); ulong gal = sys != null && sys.Parent != null ? sys.Parent.Id : kv.Value.System;
                double a; life.TryGetValue(gal, out a); life[gal] = a + kv.Value.Life.LifeCrowds;
                machines.TryGetValue(gal, out a); machines[gal] = a + kv.Value.Life.Machines;
            }
            foreach (var kv in life)
            {
                double m = machines[kv.Key], t = m + kv.Value; if (t <= 0) continue;
                double share = m / t; int band = share >= 0.75 ? 3 : share >= 0.5 ? 2 : share >= 0.25 ? 1 : 0, was;
                _band.TryGetValue(kv.Key, out was);
                if (band != was) { _band[kv.Key] = band; w.Events.Emit(tick, "imbalance", WorldValue.OfId(kv.Key), WorldValue.Of(share)); }
            }
        }

        /// <summary>Every world's life, in frame order ("LIFS" v1): frame, star system, years stepped, its LIFE chunk.</summary>
        public Chunk Save()
        {
            var ms = new System.IO.MemoryStream(); var o = new System.IO.BinaryWriter(ms);
            o.Write(_lives.Count + _waiting.Count);
            foreach (var kv in _lives) Write(o, kv.Key, kv.Value.System, kv.Value.Stepped, kv.Value.Life.Save());
            foreach (var kv in new SortedDictionary<ulong, Chunk>(_waiting)) { o.Write(kv.Key); Raw(o, kv.Value); }
            o.Write(_band.Count); foreach (var kv in _band) { o.Write(kv.Key); o.Write(kv.Value); }
            o.Flush();
            return new Chunk { Name = "LIFS", Version = 2, Data = ms.ToArray() };
        }

        public void Load(Chunk c)
        {
            if (c.Name != "LIFS" || c.Version > 2) throw new System.IO.InvalidDataException("not a worlds' life chunk this game can read");
            var r = new System.IO.BinaryReader(new System.IO.MemoryStream(c.Data));
            _lives.Clear(); _waiting.Clear();
            int n = r.ReadInt32();
            for (int i = 0; i < n; i++) { ulong f = r.ReadUInt64(); _waiting[f] = ReadRaw(r); }   // given back as each world opens
            _band.Clear(); if (c.Version >= 2) { int b = r.ReadInt32(); for (int i = 0; i < b; i++) { ulong g = r.ReadUInt64(); _band[g] = r.ReadInt32(); } }
        }

        // a waiting world's life: system, years stepped, then its LIFE chunk
        private static void Write(System.IO.BinaryWriter o, ulong frame, ulong system, double stepped, Chunk life)
        {
            o.Write(frame);
            var ms = new System.IO.MemoryStream(); var b = new System.IO.BinaryWriter(ms);
            b.Write(system); b.Write(stepped); b.Write(life.Version); b.Write(life.Data.Length); b.Write(life.Data); b.Flush();
            Raw(o, new Chunk { Name = "LIFW", Version = 1, Data = ms.ToArray() });
        }
        private static void Raw(System.IO.BinaryWriter o, Chunk c) { o.Write(c.Data.Length); o.Write(c.Data); }
        private static Chunk ReadRaw(System.IO.BinaryReader r) { int n = r.ReadInt32(); return new Chunk { Name = "LIFW", Version = 1, Data = r.ReadBytes(n) }; }
        private static void ReadInto(Lives l, Chunk c)
        {
            var r = new System.IO.BinaryReader(new System.IO.MemoryStream(c.Data));
            l.System = r.ReadUInt64(); l.Stepped = r.ReadDouble();
            uint v = r.ReadUInt32(); int n = r.ReadInt32();
            l.Life.Load(new Chunk { Name = "LIFE", Version = v, Data = r.ReadBytes(n) });
            l.Life.SystemFrame = l.System;
        }
    }
}
