// DNA-AND · game · souls: what feeds a god (DESIGN Round 24, docs/COMMANDS-AND-EVENTS.md). The game's own, never the universe's.
// It hears the world's death events and pays by their cause: every natural death feeds the god (old age, being eaten, sickness,
// starvation, a disaster, a reaping) and murder (a thinking killer, living or synthetic) feeds nothing. Souls are counted in
// millionths, as whole numbers, so the same events give the same souls on every machine (exact replay). It never changes the world:
// it only listens. Spec: docs/COMMANDS-AND-EVENTS.md 3 (death: body, species, cause, count).
using System;
using System.Collections.Generic;
using System.IO;
using DnaAnd.Core;

namespace DnaAnd.Game
{
    internal sealed class Souls
    {
        /// <summary>Whole souls: the game is incremental, building to billions and trillions of thinking beings (DESIGN 778), so a purse
        /// counts souls one by one, up to nine quintillion, exactly.</summary>
        public const long PerSoul = 1;

        // what one death pays, by its cause, in souls: natural death pays, murder pays nothing (DESIGN Round 24).
        // Starting values, to be balanced (as DESIGN 132's are).
        private static readonly Dictionary<string, long> PayFor = new Dictionary<string, long>(StringComparer.Ordinal)
        {
            { "age", 1 },        // a quiet soul at the end
            { "eaten", 1 },      // the food chain: prey and predator alike
            { "sickness", 1 },
            { "starvation", 1 },
            { "disaster", 1 },   // natural, or set off by a god: still natural death
            { "reaped", 1 },     // reaped by the god's own hand
            { "murder", 0 },           // a thinking killer feeds no god
            { "held-by-machines", 0 }, // a world synthetic life holds gives off no souls (docs/SYNTHETIC-MODEL.md 6)
        };

        /// <summary>The god's purse, in millionths.</summary>
        public long Purse { get; private set; }
        /// <summary>Souls given outright (a show run in god mode only; never in play).</summary>
        public void Grant(long souls) { if (souls > 0) Purse += souls; }
        /// <summary>Everything ever paid in, in millionths (the leaderboard's "life harvested").</summary>
        public long Harvested { get; private set; }
        /// <summary>Deaths that paid nothing (murder), counted for the score's breakdown and the wiki.</summary>
        public long Unpaid { get; private set; }

        /// <summary>Listens to a world's death events. A cause it doesn't know pays nothing and is logged once, so a new cause is seen.</summary>
        public void Hear(WorldEvents events, Action<string> log)
        {
            var told = new HashSet<string>(StringComparer.Ordinal);
            events.Hear("death", e =>
            {
                // death(body, species, cause, count): the cause is the third value, the count the last
                if (e.Args.Length < 4 || e.Args[2].Kind != WorldValue.Kinds.Text || e.Args[e.Args.Length - 1].Kind != WorldValue.Kinds.Long) return;
                string cause = e.Args[2].S; long count = e.Args[e.Args.Length - 1].L;
                long each;
                if (!PayFor.TryGetValue(cause, out each)) { each = 0; if (told.Add(cause) && log != null) log("souls: a death by '" + cause + "' pays nothing (not a known cause)"); }
                Pay(cause, each, count);
            });
        }

        private void Pay(string cause, long each, long count)
        {
            if (count <= 0) return;
            if (each == 0) { Unpaid += count; return; }
            long paid = each * count;
            Purse += paid; Harvested += paid;
        }

        /// <summary>Spends from the purse (a power's cost, in millionths). False: not enough, and nothing is taken.</summary>
        public bool Spend(long cost)
        {
            if (cost < 0 || cost > Purse) return false;
            Purse -= cost; return true;
        }

        public void Write(BinaryWriter o) { o.Write(Purse); o.Write(Harvested); o.Write(Unpaid); }
        /// <summary>A save from before whole souls (GAME v4 and older) counted millionths: brought to whole souls.</summary>
        public void FromMillionths() { Purse /= 1000000; Harvested /= 1000000; }
        public void Read(BinaryReader r) { Purse = r.ReadInt64(); Harvested = r.ReadInt64(); Unpaid = r.ReadInt64(); }
    }
}
