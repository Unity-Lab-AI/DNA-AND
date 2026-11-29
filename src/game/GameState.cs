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
        public readonly Milestones Milestones;
        public readonly Score Score;
        /// <summary>The furthest stage of life reached (1-100): it unlocks the powers. No timers (LAW 17): only advancing opens things.</summary>
        public int StageReached { get; private set; }

        /// <summary>The game for one world: hears its events from the start.</summary>
        public GameState(WorldState world, ContentLibrary content, Action<string> log)
        {
            World = world; Powers = new Powers(content); Milestones = new Milestones(content); StageReached = 1;
            Souls.Hear(world.Events, log);
            Milestones.Hear(world.Events);
            Score = new Score(Souls); Score.Hear(world.Events);
            // the furthest stage reached: life's own sim emits stage.reached(body, stage) when a world's life completes a stage
            world.Events.Hear("stage.reached", e =>
            {
                if (e.Args.Length >= 2 && e.Args[1].Kind == WorldValue.Kinds.Long && e.Args[1].L > StageReached && e.Args[1].L <= 100) StageReached = (int)e.Args[1].L;
            });
        }

        /// <summary>Checks and charges a power, then hands it to the world as a power.cast command for the next tick. Null: sent;
        /// otherwise why not (nothing is charged).</summary>
        public string Cast(string power, ulong frame, double x, double y, double z, int area, int strength, int player, long seq)
        {
            string why = Powers.WhyNot(power, area, strength, StageReached, Souls);
            if (why != null) return why;
            if (!World.Commands.Knows("power.cast")) return "the world can't take powers yet";
            if (!Powers.Charge(power, area, strength, StageReached, Souls)) return "it could not be charged";
            World.Commands.Add(new Command
            {
                Tick = World.Tick, Player = player, Seq = seq, Kind = "power.cast",
                Args = new[] { WorldValue.Of(power), WorldValue.OfId(frame), WorldValue.Of(x), WorldValue.Of(y), WorldValue.Of(z), WorldValue.Of((long)area), WorldValue.Of((long)strength) }
            });
            return null;
        }

        /// <summary>The game's chunk in a save (with the world's).</summary>
        public void Write(BinaryWriter o) { o.Write(3); Souls.Write(o); o.Write(StageReached); Milestones.Write(o); Score.Write(o); }
        public void Read(BinaryReader r) { int v = r.ReadInt32(); if (v < 1 || v > 3) throw new InvalidDataException("the game's save is version " + v + ", this game reads 1 to 3"); Souls.Read(r); StageReached = r.ReadInt32(); if (v >= 2) Milestones.Read(r); if (v >= 3) Score.Read(r); }
    }
}
