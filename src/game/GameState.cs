// DNA-AND · game · the game beside the world: the god's own state (souls, powers, the stage reached), kept next to the one world
// state (core/World.cs) and never inside it. The world is the sterile universe's and the god's state is the game's: the world tells
// the game what happened through its events, and the game changes the world only by commands (docs/COMMANDS-AND-EVENTS.md).
// It is saved with the world (its own chunk) and made fresh with each new world, so a save belongs to one seed.
using System;
using System.IO;
using DnaAnd.Core;

namespace DnaAnd.Game
{
    internal sealed class GameState
    {
        public readonly WorldState World;
        public readonly Souls Souls = new Souls();
        public readonly Powers Powers;
        /// <summary>The 100 planet templates, each opened by the powers its life needs.</summary>
        public readonly Templates Templates;
        public readonly Milestones Milestones;
        public readonly Score Score;
        /// <summary>The furthest stage of life reached (1-100): it unlocks the powers. No timers (LAW 17): only advancing opens things.</summary>
        public int StageReached { get; private set; }
        /// <summary>God mode, for a show run (--godmode): every stage open and a deep purse. Never in play, never saved over a real game.</summary>
        public void GodMode() { Free = true; }   // (the stage stays where life really is)
        /// <summary>God mode only: powers cost nothing (no souls are made up; the purse shows only what life really pays).</summary>
        public bool Free { get; private set; }
        /// <summary>The side this god plays (docs/SYNTHETIC-MODEL.md 7): 0 life, 1 the machines. Set by player.side when imbalance asks.</summary>
        public int Side { get; private set; }
        /// <summary>A machine god's purse: power from their stars, a share of the energy the machines harvest (whole units, as souls are).</summary>
        public long StarPower { get; private set; }
        /// <summary>Power from their stars a crowd of machines gives a machine god each thousand years, as a crowd of life's deaths gives souls.</summary>
        public const long StarPowerPerCrowdKyr = 1;
        public void SetSide(int side) { Side = side == 1 ? 1 : 0; }
        /// <summary>Spends power from their stars (millionths). False: not enough, and nothing is taken.</summary>
        /// <summary>Power from their stars paid to a machine god for a Dark Harvest's dead (the machine god's path: the machines take what the dead leave).</summary>
        public void PayStarPower(long n) { if (Side == 1 && n > 0) StarPower += n; }
        public bool SpendStarPower(long cost) { if (cost < 0 || StarPower < cost) return false; StarPower -= cost; return true; }

        /// <summary>The game for one world: hears its events from the start.</summary>
        public GameState(WorldState world, ContentLibrary content, Action<string> log)
        {
            World = world; Powers = new Powers(content); Templates = new Templates(content, Powers); Milestones = new Milestones(content); StageReached = 1;
            Souls.Hear(world.Events, log);
            Milestones.Hear(world.Events);
            Score = new Score(Souls); Score.Hear(world.Events);
            // power from their stars: only a god on the machines' side is fed by them (synthetic.census: body, machines, years)
            world.Events.Hear("synthetic.census", e =>
            {
                if (Side != 1 || e.Args.Length < 3 || e.Args[1].Kind != WorldValue.Kinds.Double || e.Args[2].Kind != WorldValue.Kinds.Double) return;
                StarPower += (long)Math.Round(e.Args[1].D * e.Args[2].D / 1000.0 * StarPowerPerCrowdKyr);
            });
            // the furthest stage reached: life's own sim emits stage.reached(body, stage) when a world's life completes a stage
            world.Events.Hear("stage.reached", e =>
            {
                if (e.Args.Length >= 2 && e.Args[1].Kind == WorldValue.Kinds.Long && e.Args[1].L > StageReached && e.Args[1].L <= 100) StageReached = (int)e.Args[1].L;
            });
        }

        /// <summary>Checks and charges a power, then hands it to the world as a power.cast command for the next tick. Null: sent;
        /// otherwise why not (nothing is charged).</summary>
        /// <summary>Called with each command this player makes, so it can be sent to the other players (UniverseView.Net); null alone.</summary>
        public static Action<Command> Shared;
        public string Cast(string power, ulong frame, double x, double y, double z, int area, int strength, int player, long seq, string what = null)
        {
            if (!Free) { string why = Powers.WhyNot(power, area, strength, StageReached, Souls); if (why != null) return why; }   // (free: every power, whatever the stage)
            else if (Powers.Get(power) == null) return "no such power";
            if (!World.Commands.Knows("power.cast")) return "the world can't take powers yet";
            if (!Free && !Powers.Charge(power, area, strength, StageReached, Souls)) return "it could not be charged";
            var cast = new Command
            {
                Tick = World.Tick, Player = player, Seq = seq, Kind = "power.cast",
                Args = new[] { WorldValue.Of(power), WorldValue.OfId(frame), WorldValue.Of(x), WorldValue.Of(y), WorldValue.Of(z), WorldValue.Of((long)area), WorldValue.Of((long)strength) }
            };
            World.Commands.Add(cast); if (Shared != null) Shared(cast);   // (shared with the other players, when playing together)
            if (what != null && World.Commands.Knows("element.lay"))         // (the element brush: that very element laid in the ground, once the world takes it)
                World.Commands.Add(new Command { Tick = World.Tick, Player = player, Seq = seq | (1L << 40), Kind = "element.lay",
                    Args = new[] { WorldValue.OfId(frame), WorldValue.Of(x), WorldValue.Of(y), WorldValue.Of(z), WorldValue.Of((long)area), WorldValue.Of((long)strength), WorldValue.Of(what) } });
            return null;
        }

        /// <summary>The game's chunk in a save (with the world's).</summary>
        public void Write(BinaryWriter o) { o.Write(5); Souls.Write(o); o.Write(StageReached); Milestones.Write(o); Score.Write(o); o.Write(Side); o.Write(StarPower); }
        public void Read(BinaryReader r) { int v = r.ReadInt32(); if (v < 1 || v > 5) throw new InvalidDataException("the game's save is version " + v + ", this game reads 1 to 5"); Souls.Read(r); if (v < 5) Souls.FromMillionths(); StageReached = r.ReadInt32(); if (v >= 2) Milestones.Read(r); if (v >= 3) Score.Read(r); if (v >= 4) { Side = r.ReadInt32(); StarPower = r.ReadInt64(); if (v < 5) StarPower /= 1000000; } }
    }
}
