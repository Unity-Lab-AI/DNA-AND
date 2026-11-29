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

        partial void GameAttach()
        {
            Game = new GameState(World, _content, ZoomLog);
            Life = new LifeSims(Planets);
            Life.Hook(f => { var b = World.Get(f); return b != null && b.Parent != null ? b.Parent.Id : 0UL; },
                      p => { var gr = _ground; return (x, y, z) => gr.GroundAt(x, y, z); });   // (opened as the view opens the world you are at: that ground)
            World.AddSim(Life);
            AddHud();
            Life.HearPowers(World.Events, _content);
            PlanetLife.LoadMachineGoals(_content); PlanetLife.LoadTech(_content);                            // (the machine goals a machine kind's mind holds)                          // (the life nudges: bloom, blight, plague, cure...)
            if (!World.Commands.Knows("player.side")) World.Commands.Register("player.side", (c, ev) => { Game.SetSide((int)c.Args[1].L); ev.Emit(c.Tick, "player.sided", WorldValue.Of(c.Args[0].L), WorldValue.Of(c.Args[1].L)); return null; }, WorldValue.Kinds.Long, WorldValue.Kinds.Long);
            foreach (var p in _content.OfKind("machine-powers.dnat", "machine-power"))
            {
                double amt, cost; var fs = System.Globalization.NumberStyles.Float; var ci = System.Globalization.CultureInfo.InvariantCulture;
                if (double.TryParse(p.Get("machine-amount", ""), fs, ci, out amt) && double.TryParse(p.Get("cost", ""), fs, ci, out cost))
                { _machinePowers[p.Id] = new KeyValuePair<string, double>(p.Get("machine-effect", "none"), amt); _machineCost[p.Id] = Powers.TierCost((int)Math.Round(cost)); }   // (a machine power's cost is a tier: the same climb as the god's powers)
            }
            if (!World.Commands.Knows("machine.cast")) World.Commands.Register("machine.cast", ApplyMachine, WorldValue.Kinds.Text, WorldValue.Kinds.Id, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Long);
            if (!World.Commands.Knows("harvest.reap")) World.Commands.Register("harvest.reap", ApplyReap, WorldValue.Kinds.Id, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Long);
            if (!World.Commands.Knows("life.spark")) World.Commands.Register("life.spark", ApplySpark, WorldValue.Kinds.Id, WorldValue.Kinds.Double, WorldValue.Kinds.Double, WorldValue.Kinds.Double);
        }

        /// <summary>The god's lightning on a world: asks for the first life (or more life) at a spot on an open world, as the command
        /// life.spark for the world's tick (docs/COMMANDS-AND-EVENTS.md). The first spark on a world is free; each after it is the
        /// lightning power, checked and paid here (Powers), before the command goes in. Null when it went in, otherwise why not.</summary>
        public string Spark(ulong body, double x, double y, double z, int player, long seq)
        {
            var life = Life != null ? Life.Get(body) : null;
            if (life == null) return "there is no open world there for life";
            if (life.Sparks > 0)
            {
                string why = Game.Powers.WhyNot("lightning", 1, 1, Game.StageReached, Game.Souls);
                if (why != null) return why;
                if (!Game.Powers.Charge("lightning", 1, 1, Game.StageReached, Game.Souls)) return "the lightning could not be paid for";
            }
            World.Commands.Add(new Command { Tick = World.Tick, Player = player, Seq = seq, Kind = "life.spark",
                Args = new[] { WorldValue.OfId(body), WorldValue.Of(x), WorldValue.Of(y), WorldValue.Of(z) } });
            return null;
        }

        // life.spark on the world's tick: the first cells at that spot, of the chemistry it allows; heard as life.sparked
        private string ApplySpark(Command c, WorldEvents events)
        {
            ulong body = c.Args[0].Id; var life = Life.Get(body);
            if (life == null) return "that world is not open";
            life.EventTick = c.Tick;
            if (!life.Spark(c.Args[1].D, c.Args[2].D, c.Args[3].D)) return "no life could start there";
            events.Emit(c.Tick, "life.sparked", WorldValue.OfId(body), WorldValue.Of((long)PlanetLife.RegionAt(c.Args[1].D, c.Args[2].D, c.Args[3].D)));
            return null;
        }

        /// <summary>The god reaping by hand on an open world: the command harvest.reap for the world's tick. It costs nothing; its deaths
        /// pay souls. Null when it went in, otherwise why not.</summary>
        public string Reap(ulong body, double x, double y, double z, int area, int player, long seq)
        {
            if (Life == null || Life.Get(body) == null) return "there is no open world there to reap";
            World.Commands.Add(new Command { Tick = World.Tick, Player = player, Seq = seq, Kind = "harvest.reap",
                Args = new[] { WorldValue.OfId(body), WorldValue.Of(x), WorldValue.Of(y), WorldValue.Of(z), WorldValue.Of((long)area) } });
            return null;
        }

        private string ApplyReap(Command c, WorldEvents events)
        {
            var life = Life.Get(c.Args[0].Id);
            if (life == null) return "that world is not open";
            life.EventTick = c.Tick;
            life.Reap(c.Args[1].D, c.Args[2].D, c.Args[3].D, (int)Math.Max(1, Math.Min(8, c.Args[4].L)));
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
            World.Commands.Add(new Command { Tick = World.Tick, Player = player, Seq = seq, Kind = "machine.cast",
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

        // the HUD (docs/UI-DESIGN.md: Where, Time, Purse), top left on the view's widget root, read live each frame; widgets the
        // player will move, hide and save into a layout once the layout files come
        private void AddHud()
        {
            Func<string, Func<string>, DnaAnd.Platform.TextWidget> row = null; float y = 24;
            row = (id, src) => { var t = new DnaAnd.Platform.TextWidget { Id = id, Anchor = DnaAnd.Platform.Anchor.TopLeft, OffsetX = 24, OffsetY = y, Source = src, SizePx = 22, BackA = 0.45f, Pad = 6 }; y += 34; Ui.Add(t); return t; };
            row("hud.where", () => "Where: " + Title);
            row("hud.time", () => "Time: " + Big(World.Years) + " years");
            row("hud.purse", () => Game.Side == 1 ? "Power from their stars: " + Big(Game.StarPower) : "Souls: " + Big(Game.Souls.Purse));
            row("hud.life", LifeHere);
            row("hud.stage", () => { var s = Game.Milestones.StageInfo(Game.StageReached); return "Stage " + Game.StageReached + (s != null ? ": " + s.Name : ""); });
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
        private string LifeHere()
        {
            if (_wBody == null || _planet < 0 || Life == null) return "Life here: not on a world";
            var life = Life.Get(_wBody.Id); if (life == null) return "Life here: not on a world";
            if (life.Sparks == 0) return "Life here: none yet (strike with lightning: the first spark is free)";
            double x, y, z; CamFromPlanet(out x, out y, out z); double r = Math.Sqrt(x * x + y * y + z * z); if (r <= 0) return "Life here: -";
            var here = life.At(x / r, y / r, z / r); int kinds = 0, machines = 0, top = -1, chem = 0; double most = 0;
            foreach (var kv in here) { if (kv.Key.G.Synth == 1) { machines++; continue; } kinds++; if (kv.Key.G.Stage > top) top = kv.Key.G.Stage; if (kv.Value > most) { most = kv.Value; chem = kv.Key.G.Chem; } }
            if (kinds == 0 && machines == 0) return "Life here: none (" + life.Alive + " kinds elsewhere on this world)";
            string t = "Life here: " + kinds + (kinds == 1 ? " kind" : " kinds");
            if (kinds > 0) t += ", up to " + PlanetLife.StageNames[top] + ", mostly " + PlanetLife.ChemNames[chem];
            if (machines > 0) t += "; " + machines + " machine " + (machines == 1 ? "kind" : "kinds");
            return t;
        }
    }
}
