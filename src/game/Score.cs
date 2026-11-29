// DNA-AND · game · the leaderboard score: "points are amount of life in your galaxie(S!)" (ROADMAP R11), and the score is life in
// your galaxy plus life harvested (docs/wiki/leaderboard-and-genebank.md). Heard from the world's events only: life itself sends a
// census of how much lives (life.census(frame, crowds)) and the souls purse knows what was harvested. Murder pays nothing, so it adds
// nothing here either (DESIGN Round 24). The parts are kept apart for the leaderboard's breakdown (content/game/score-types.dnat).
using System;
using System.Collections.Generic;
using System.IO;
using DnaAnd.Core;

namespace DnaAnd.Game
{
    internal sealed class Score
    {
        // the latest census of each frame (a world, a galaxy): life now, in crowds, as life last counted it
        private readonly SortedDictionary<ulong, double> _alive = new SortedDictionary<ulong, double>();
        private readonly Souls _souls;
        public long Species { get; private set; }

        public Score(Souls souls) { _souls = souls; }

        public void Hear(WorldEvents events)
        {
            events.Hear("life.census", e =>
            {
                // life.census(frame, crowds[, species]): the frame's living things now; a later census replaces the earlier
                if (e.Args.Length < 2 || e.Args[0].Kind != WorldValue.Kinds.Id || e.Args[1].Kind != WorldValue.Kinds.Double) return;
                _alive[e.Args[0].Id] = Math.Max(0, e.Args[1].D);
                if (e.Args.Length >= 3 && e.Args[2].Kind == WorldValue.Kinds.Long) Species = e.Args[2].L;
            });
        }

        /// <summary>Life in the god's galaxies now (crowds), summed in a fixed order so every machine agrees.</summary>
        public double LifeAlive { get { double t = 0; foreach (var kv in _alive) t += kv.Value; return t; } }
        public int LivingWorlds { get { int n = 0; foreach (var kv in _alive) if (kv.Value > 0) n++; return n; } }
        /// <summary>Life harvested, in souls (the purse's lifetime takings; murder never added to it).</summary>
        public double Harvested { get { return _souls.Harvested / (double)Souls.PerSoul; } }
        /// <summary>The leaderboard's total: life alive plus life harvested.</summary>
        public double Total { get { return LifeAlive + Harvested; } }

        public void Write(BinaryWriter o) { o.Write(1); o.Write(_alive.Count); foreach (var kv in _alive) { o.Write(kv.Key); o.Write(kv.Value); } o.Write(Species); }
        public void Read(BinaryReader r)
        {
            int v = r.ReadInt32(); if (v != 1) throw new InvalidDataException("score version " + v);
            _alive.Clear(); int n = r.ReadInt32(); for (int i = 0; i < n; i++) _alive[r.ReadUInt64()] = r.ReadDouble(); Species = r.ReadInt64();
        }
    }
}
