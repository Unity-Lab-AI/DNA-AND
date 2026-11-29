// DNA-AND · game · milestones: the game's record of what the world has done, heard from its events and never read from its insides
// (docs/COMMANDS-AND-EVENTS.md). Each stage of life's headline milestone (content/game/stages.dnat) is kept with the world tick it
// came at, and the great events of the universe (stars born and dead, supernovae, life arising) are counted for the wiki, the journal
// and achievements. Milestones never pay souls (DESIGN B3) and nothing waits on a clock (LAW 17): they come only by advancing.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using DnaAnd.Core;

namespace DnaAnd.Game
{
    internal sealed class Milestones
    {
        internal sealed class Stage { public int Number; public string Name, Headline; }
        /// <summary>One milestone reached: which stage, its headline, and the world tick it came at.</summary>
        internal struct Reached { public int Stage; public long Tick; }

        private readonly Dictionary<int, Stage> _stages = new Dictionary<int, Stage>();
        private readonly List<Reached> _reached = new List<Reached>();
        private readonly HashSet<int> _have = new HashSet<int>();
        /// <summary>Counts of the universe's great events, by event kind (star.born, star.died, supernova, life.arose...).</summary>
        public readonly SortedDictionary<string, long> Counts = new SortedDictionary<string, long>(StringComparer.Ordinal);
        /// <summary>A headline milestone just reached (for the UI's notice and the stage's one power): stage number, headline.</summary>
        public event Action<int, string> HeadlineReached;

        private static readonly string[] Counted = { "star.born", "stars.born.small", "star.died", "supernova", "life.arose", "species.new", "species.extinct", "gas.opened" };

        public Milestones(ContentLibrary content)
        {
            foreach (var e in content.OfKind("stages.dnat", "stage"))
            {
                int n; if (!int.TryParse(e.Get("number", ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out n) || n < 1 || n > 100) continue;
                _stages[n] = new Stage { Number = n, Name = e.Name, Headline = e.Get("headline", e.Name) };
            }
        }

        public void Hear(WorldEvents events)
        {
            events.Hear("stage.reached", e =>
            {
                // stage.reached(body, stage): a stage counts once, the first time any world reaches it
                if (e.Args.Length < 2 || e.Args[1].Kind != WorldValue.Kinds.Long) return;
                int s = (int)e.Args[1].L; if (s < 1 || s > 100 || !_have.Add(s)) return;
                _reached.Add(new Reached { Stage = s, Tick = e.Tick });
                Stage st; var h = HeadlineReached; if (h != null) h(s, _stages.TryGetValue(s, out st) ? st.Headline : "stage " + s);
            });
            foreach (var k in Counted)
            {
                string kind = k;
                events.Hear(kind, e =>
                {
                    // counted events carry their own count last when they're tallies (stars.born.small); one otherwise
                    long add = 1; if (e.Args.Length > 0 && kind == "stars.born.small" && e.Args[e.Args.Length - 1].Kind == WorldValue.Kinds.Long) add = e.Args[e.Args.Length - 1].L;
                    long have; Counts.TryGetValue(kind, out have); Counts[kind] = have + add;
                });
            }
        }

        public IList<Reached> All { get { return _reached.AsReadOnly(); } }
        public bool HasReached(int stage) { return _have.Contains(stage); }
        public Stage StageInfo(int n) { Stage s; return _stages.TryGetValue(n, out s) ? s : null; }

        public void Write(BinaryWriter o)
        {
            o.Write(1); o.Write(_reached.Count); foreach (var r in _reached) { o.Write(r.Stage); o.Write(r.Tick); }
            o.Write(Counts.Count); foreach (var kv in Counts) { o.Write(kv.Key); o.Write(kv.Value); }
        }
        public void Read(BinaryReader r)
        {
            int v = r.ReadInt32(); if (v != 1) throw new InvalidDataException("milestones version " + v);
            _reached.Clear(); _have.Clear(); Counts.Clear();
            int n = r.ReadInt32(); for (int i = 0; i < n; i++) { var x = new Reached { Stage = r.ReadInt32(), Tick = r.ReadInt64() }; _reached.Add(x); _have.Add(x.Stage); }
            int c = r.ReadInt32(); for (int i = 0; i < c; i++) Counts[r.ReadString()] = r.ReadInt64();
        }
    }
}
