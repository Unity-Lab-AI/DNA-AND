// DNA-AND · game · the game riding the one world: the god's state (souls, powers, milestones, score) hears the world from its
// first tick, and every world the view opens gets its life (LifeSims), stepped on the world after the ground, ending with its
// star. The view's own seam (GameAttach) calls this once, as the world is made.
using System;
using System.Collections.Generic;
using DnaAnd.Core;
using DnaAnd.Game;
using DnaAnd.Sim;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        /// <summary>The god's state for this world.</summary>
        public GameState Game { get; private set; }
        /// <summary>The life of every open world.</summary>
        public LifeSims Life { get; private set; }
        private volatile bool _gameUiWanted;
        partial void BeforeUi() { if (_gameUiWanted) { _gameUiWanted = false; AddGameUi(); } }

        /// <summary>A show run (--godmode): the god with every power, casting through the tour.</summary>
        public static readonly bool ShowGod = Array.IndexOf(Environment.GetCommandLineArgs(), "--godmode") >= 0 || Array.IndexOf(Environment.GetCommandLineArgs(), "--showcase") >= 0;
        /// <summary>The showcase film (--showcase): from the landing page (the seed set, a new universe begun) through the whole tour, the god casting on the surface.</summary>
        public static readonly bool Showcase = Array.IndexOf(Environment.GetCommandLineArgs(), "--showcase") >= 0;

        partial void GameAttach()
        {
            Game = new GameState(World, _content, ZoomLog);
            Life = new LifeSims(Planets);
            Life.Hook(f => { var b = World.Get(f); return b != null && b.Parent != null ? b.Parent.Id : 0UL; },
                      p => { var gr = _ground; return (x, y, z) => gr.GroundAt(x, y, z); });   // (opened as the view opens the world you are at: that ground)
            World.AddSim(Life);
            _gameUiWanted = true;                                                 // (built by the drawing thread before its next layout, never while it draws: BeforeUi)
            Life.HearPowers(World.Events, _content);
            PlanetLife.LoadMachineGoals(_content); PlanetLife.LoadTech(_content);                            // (the machine goals a machine kind's mind holds)                          // (the life nudges: bloom, blight, plague, cure...)
            if (!World.Commands.Knows("player.side")) World.Commands.Register("player.side", (c, ev) => { int who = (int)c.Args[0].L, side = (int)c.Args[1].L; GodSides[who] = side; if (who == MyGod) Game.SetSide(side); ev.Emit(c.Tick, "player.sided", WorldValue.Of(c.Args[0].L), WorldValue.Of(c.Args[1].L)); return null; }, WorldValue.Kinds.Long, WorldValue.Kinds.Long);
            foreach (var p in _content.OfKind("machine-powers.dnat", "machine-power"))
            {
                double amt, cost; var fs = System.Globalization.NumberStyles.Float; var ci = System.Globalization.CultureInfo.InvariantCulture;
                if (double.TryParse(p.Get("machine-amount", ""), fs, ci, out amt) && double.TryParse(p.Get("cost", ""), fs, ci, out cost))
                { _machinePowers[p.Id] = new KeyValuePair<string, double>(p.Get("machine-effect", "none"), amt); _machineCost[p.Id] = Powers.TierCost((int)Math.Round(cost)); }   // (a machine power's cost is a tier: the same climb as the god's powers)
            }
            if (!World.Commands.Knows("machine.cast")) World.Commands.Register("machine.cast", ApplyMachine, WorldValue.Kinds.Text, WorldValue.Kinds.Id, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Long);
            if (!World.Commands.Knows("harvest.reap")) World.Commands.Register("harvest.reap", ApplyReap, WorldValue.Kinds.Id, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Long);
            // a meteorite that carries life (the genebank meteorite, life seed: Unity Universe's life.seeded): life starts where it lands, as a spark does
            World.Events.Hear("life.seeded", e =>
            {
                if (e.Args.Length < 4) return; var life = Life.Get(e.Args[0].Id); if (life == null) return;
                life.EventTick = e.Tick + 1;
                var kept = GenebankNewest();   // (the Genebank on this computer: the newest kept genome comes in the meteorite, if any is kept)
                if (kept.HasValue) { life.SeedWith(e.Args[1].D, e.Args[2].D, e.Args[3].D, kept.Value); World.Events.Emit(e.Tick + 1, "life.sparked", WorldValue.OfId(e.Args[0].Id), WorldValue.Of((long)PlanetLife.RegionAt(e.Args[1].D, e.Args[2].D, e.Args[3].D))); return; }
                if (life.Spark(e.Args[1].D, e.Args[2].D, e.Args[3].D)) World.Events.Emit(e.Tick + 1, "life.sparked", WorldValue.OfId(e.Args[0].Id), WorldValue.Of((long)PlanetLife.RegionAt(e.Args[1].D, e.Args[2].D, e.Args[3].D)));
            });
            DnaAnd.Sim.LifeSims.ConditionsOf = WorldConditions;
            DnaAnd.Sim.LifeSims.NebulaOf = NebulaDepth;   // (how deep a system sits in a nebula, from the engine: 0 clear space to 1 a thick cloud's heart)
            if (!World.Commands.Knows("life.spark")) World.Commands.Register("life.spark", ApplySpark, WorldValue.Kinds.Id, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Text);   // (the last: the hot water there, if any: PlanetTerrain.Springs)
        }

        /// <summary>The god's lightning on a world: asks for the first life (or more life) at a spot on an open world, as the command
        /// life.spark for the world's tick (docs/COMMANDS-AND-EVENTS.md). The first spark on a world is free; each after it is the
        /// lightning power, checked and paid here (Powers), before the command goes in. Null when it went in, otherwise why not.</summary>
        public string Spark(ulong body, double x, double y, double z, int player, long seq)
        {
            var life = Life != null ? Life.Get(body) : null;
            if (life == null) return "there is no open world there for life";
            if (life.Sparks == 0) life.SeedTemplate = _seedAs;   // (a new world's first life shaped for the template the god chose)
            if (life.Sparks > 0 && !Game.Free)
            {
                string why = Game.Powers.WhyNot("lightning", 1, 1, Game.StageReached, Game.Souls);
                if (why != null) return why;
                if (!Game.Powers.Charge("lightning", 1, 1, Game.StageReached, Game.Souls)) return "the lightning could not be paid for";
            }
            AddShared(new Command { Tick = World.Tick, Player = player, Seq = seq, Kind = "life.spark",
                Args = new[] { WorldValue.OfId(body), WorldValue.Of(x), WorldValue.Of(y), WorldValue.Of(z), WorldValue.Of(HotWaterAt(x, y, z) ?? "") } });
            return null;
        }

        // the hot water at a spot of the world you are at (Unity Universe's PlanetTerrain.Springs: vents, black smokers, hot springs,
        // geysers), or null: where life starts best
        private string HotWaterAt(double x, double y, double z) { try { return _ground != null ? _ground.Springs(x, y, z) : null; } catch { return null; } }

        // life.spark on the world's tick: the first cells at that spot, of the chemistry it allows; heard as life.sparked
        private string ApplySpark(Command c, WorldEvents events)
        {
            ulong body = c.Args[0].Id; var life = Life.Get(body);
            if (life == null) return "that world is not open";
            life.EventTick = c.Tick;
            if (!life.Spark(c.Args[1].D, c.Args[2].D, c.Args[3].D, (c.Args[4].S ?? "").Length > 0)) return "no life could start there";
            events.Emit(c.Tick, "life.sparked.at", WorldValue.OfId(body), WorldValue.Of(c.Args[1].D), WorldValue.Of(c.Args[2].D), WorldValue.Of(c.Args[3].D));   // (seen: the spark of light where life begins)
            events.Emit(c.Tick, "life.sparked", WorldValue.OfId(body), WorldValue.Of((long)PlanetLife.RegionAt(c.Args[1].D, c.Args[2].D, c.Args[3].D)));
            return null;
        }

        /// <summary>The god reaping by hand on an open world: the command harvest.reap for the world's tick. It costs nothing; its deaths
        /// pay souls. Null when it went in, otherwise why not.</summary>
        public string Reap(ulong body, double x, double y, double z, int area, int player, long seq)
        {
            if (Life == null || Life.Get(body) == null) return "there is no open world there to reap";
            AddShared(new Command { Tick = World.Tick, Player = player, Seq = seq, Kind = "harvest.reap",
                Args = new[] { WorldValue.OfId(body), WorldValue.Of(x), WorldValue.Of(y), WorldValue.Of(z), WorldValue.Of((long)area) } });
            return null;
        }

        private string ApplyReap(Command c, WorldEvents events)
        {
            var life = Life.Get(c.Args[0].Id);
            if (life == null) return "that world is not open";
            life.EventTick = c.Tick;
            life.Reap(c.Args[1].D, c.Args[2].D, c.Args[3].D, (int)Math.Max(1, Math.Min(8, c.Args[4].L)));
            events.Emit(c.Tick, "harvest.reaped", WorldValue.OfId(c.Args[0].Id), WorldValue.Of(c.Args[1].D), WorldValue.Of(c.Args[2].D), WorldValue.Of(c.Args[3].D), WorldValue.Of(c.Args[4].L), WorldValue.Of(5L));   // (seen: Unity Universe draws the reaping)
            return null;
        }

        private readonly Dictionary<string, KeyValuePair<string, double>> _machinePowers = new Dictionary<string, KeyValuePair<string, double>>(StringComparer.Ordinal);
        private readonly Dictionary<string, long> _machineCost = new Dictionary<string, long>(StringComparer.Ordinal);

        /// <summary>A machine god's power (content/game/machine-powers.dnat) on an open world: only a god on the machines' side, paid
        /// from power from their stars before the command goes in (machine.cast, for the world's tick). Null when it went in, else why not.</summary>
        public string CastMachine(string power, ulong body, double x, double y, double z, int area, int player, long seq)
        {
            if (Game.Side != 1) return "only a god on the machines' side has machine powers";
            long cost; if (!_machineCost.TryGetValue(power ?? "", out cost)) return "there is no machine power called " + power;
            if (Life == null || Life.Get(body) == null) return "there is no open world there";
            if (!Game.SpendStarPower(cost)) return "not enough power from their stars: it costs " + (cost / DnaAnd.Game.Souls.PerSoul);
            AddShared(new Command { Tick = World.Tick, Player = player, Seq = seq, Kind = "machine.cast",
                Args = new[] { WorldValue.Of(power), WorldValue.OfId(body), WorldValue.Of(x), WorldValue.Of(y), WorldValue.Of(z), WorldValue.Of((long)area) } });
            return null;
        }

        private string ApplyMachine(Command c, WorldEvents events)
        {
            KeyValuePair<string, double> fx; var life = Life.Get(c.Args[1].Id);
            if (life == null) return "that world is not open";
            if (!_machinePowers.TryGetValue(c.Args[0].S, out fx)) return "no such machine power";
            life.EventTick = c.Tick;
            life.MachineNudge(c.Args[2].D, c.Args[3].D, c.Args[4].D, (int)Math.Max(1, Math.Min(8, c.Args[5].L)), fx.Key, fx.Value);
            events.Emit(c.Tick, "machine.applied", WorldValue.Of(c.Args[0].S), WorldValue.OfId(c.Args[1].Id));
            return null;
        }

        // big numbers as the incremental game shows them: whole below a million, then millions, billions, trillions...
        private static string Big(double v)
        {
            string[] names = { "", " million", " billion", " trillion", " quadrillion", " quintillion" };
            double a = Math.Abs(v); int k = 0; if (a < 1e6) return Math.Round(v).ToString("#,0", System.Globalization.CultureInfo.InvariantCulture);
            a /= 1e3; while (a >= 1e3 && k < names.Length - 1) { a /= 1e3; k++; }
            return (v < 0 ? "-" : "") + a.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + names[k];
        }

        // what lives where you stand, from the world's own life (LifeSims): how many kinds, the most advanced, what they are made of
        // life's voice in the song (Universe's GameSong): on a world with life, each octave carries the crowds of a stage of life, the
        // simplest life the broadest octave, thinking life the finest; mixed with the place's own song, never louder than it
        partial void GameSong(double[] co)
        {
            if (co == null || _wBody == null || _planet < 0 || Life == null) return; var life = Life.Get(_wBody.Id); if (life == null || life.Sparks == 0) return;
            var byStage = new double[co.Length];
            lock (life.Gate) foreach (var sp in life.All.Values) if (sp.G.Synth == 0) { int o = Math.Min(co.Length - 1, sp.G.Stage + (sp.Spoke >= 0 ? 1 : 0)); byStage[o] += sp.Total; }
            for (int o = 0; o < co.Length; o++) co[o] = Math.Max(-1, Math.Min(1, co[o] * 0.6 + 0.4 * Math.Min(1, Math.Log10(1 + byStage[o]) / 3)));
        }

        private List<string> _travel;
        private string TravelName(int step)
        {
            if (_travel == null) { _travel = new List<string>(); foreach (var e in _content.OfKind("travel.dnat", "travel")) _travel.Add(e.Name); }
            return step >= 1 && step <= _travel.Count ? _travel[step - 1] : "step " + step;
        }
        private string LifeHere()
        {
            if (_wBody == null || _planet < 0 || Life == null) return "Life here: not on a world";
            var life = Life.Get(_wBody.Id); if (life == null) return "Life here: not on a world";
            if (life.Sparks == 0) return "Life here: none yet (strike with lightning: the first spark is free)";
            double x, y, z; CamFromPlanet(out x, out y, out z); double r = Math.Sqrt(x * x + y * y + z * z); if (r <= 0) return "Life here: -";
            var here = life.At(x / r, y / r, z / r); int kinds = 0, machines = 0, top = -1, chem = 0; double most = 0; Species topSp = null;
            foreach (var kv in here) { if (kv.Key.G.Synth == 1) { machines++; continue; } kinds++; if (kv.Key.G.Stage > top || (kv.Key.G.Stage == top && topSp != null && kv.Key.Steps > topSp.Steps)) { top = kv.Key.G.Stage; topSp = kv.Key; } if (kv.Value > most) { most = kv.Value; chem = kv.Key.G.Chem; } }
            if (kinds == 0 && machines == 0) return "Life here: none (" + life.Alive + " kinds elsewhere on this world)";
            string t = "Life here: " + kinds + (kinds == 1 ? " kind" : " kinds");
            t += " (" + life.BiomeAt(x / r, y / r, z / r) + ")";
            if (kinds > 0) t += ", up to " + PlanetLife.StageOf(topSp) + ", mostly " + PlanetLife.ChemNames[chem];
            if (machines > 0) t += "; " + machines + " machine " + (machines == 1 ? "kind" : "kinds");
            if (topSp != null) { int ts = life.TravelStep(topSp); if (ts > 0) t += "; travel " + ts + "/100: " + TravelName(ts); }
            return t;
        }
    }
}
