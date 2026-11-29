// DNA-AND · game · the game riding the one world: the god's state (souls, powers, milestones, score) hears the world from its
// first tick, and every world the view opens gets its life (LifeSims), stepped on the world after the ground, ending with its
// star. The view's own seam (GameAttach) calls this once, as the world is made.
using System;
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
            Life.HearPowers(World.Events, _content);
            PlanetLife.LoadMachineGoals(_content); PlanetLife.LoadTech(_content);                            // (the machine goals a machine kind's mind holds)                          // (the life nudges: bloom, blight, plague, cure...)
            if (!World.Commands.Knows("player.side")) World.Commands.Register("player.side", (c, ev) => { Game.SetSide((int)c.Args[1].L); ev.Emit(c.Tick, "player.sided", WorldValue.Of(c.Args[0].L), WorldValue.Of(c.Args[1].L)); return null; }, WorldValue.Kinds.Long, WorldValue.Kinds.Long);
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
    }
}
