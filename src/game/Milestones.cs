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
            _content = content;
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

        // ── the milestone generator: each stage's 100 milestones built from the top-100 lists, 10 from each of 10 families
        // (docs/wiki/milestones.md: "new kinds, body parts, senses, abilities, moving, eating, breathing and skin, defenses, behaviors and
        // groups, places reached"); the 100th is the stage's headline. The same stage gives the same hundred every game. ──
        private static readonly string[][] Families =
        {
            new[] { "new kinds", "order", "family" },          // a new kind of life (the animal orders and plant families)
            new[] { "body parts", "organ", "body-plan" },
            new[] { "senses", "gene:Eyes" },
            new[] { "abilities", "gene" },
            new[] { "moving", "moving" },
            new[] { "eating", "eating", "role" },
            new[] { "breathing and skin", "breathing", "covering" },
            new[] { "defenses", "defence" },
            new[] { "behaviors and groups", "behavior", "partnership" },
            new[] { "places reached", "template" },
        };
        private readonly Dictionary<string, List<string>> _pool = new Dictionary<string, List<string>>();
        private readonly ContentLibrary _content;
        private List<string> Pool(string[] fam)
        {
            List<string> l; if (_pool.TryGetValue(fam[0], out l)) return l; l = new List<string>();
            foreach (var e in _content.Entries)
                for (int k = 1; k < fam.Length; k++)
                {
                    string kind = fam[k], want = null; int c = kind.IndexOf(':'); if (c > 0) { want = kind.Substring(c + 1); kind = kind.Substring(0, c); }
                    if (e.Kind == kind && (want == null || e.Get("builds", "") == want)) l.Add(e.Name);
                }
            l.Sort(StringComparer.Ordinal); _pool[fam[0]] = l; return l;
        }
        /// <summary>The 100 milestones of a stage: 99 from the ten families (10 each, the last family 9), then the stage's headline.</summary>
        public List<string> Generate(int stage)
        {
            var o = new List<string>();
            for (int f = 0; f < Families.Length; f++)
            {
                var pool = Pool(Families[f]); int take = f == Families.Length - 1 ? 9 : 10;
                for (int i = 0; i < take; i++)
                {
                    string what = pool.Count > 0 ? pool[(stage * 37 + f * 11 + i * 7) % pool.Count] : "something new";
                    o.Add(Families[f][0] == "places reached" ? "Life reaches a " + what : "First " + what.ToLowerInvariant() + " (" + Families[f][0] + ")");
                }
            }
            Stage st; o.Add(_stages.TryGetValue(stage, out st) ? st.Headline : "stage " + stage);
            return o;
        }

        /// <summary>How far each family has come on each stage (stage * 100 + family): the 99 milestones reached, kept in the save.</summary>
        public readonly Dictionary<int, int> Steps = new Dictionary<int, int>();
        /// <summary>Milestones for every stage of life (TODO "100 per stage (10,000)"): see First below.</summary>
        private readonly HashSet<string> _worldStages = new HashSet<string>();
        private readonly Dictionary<int, int> _worldsAt = new Dictionary<int, int>();
        // a stage's milestones 1-99 are the firsts life makes while the game is at it (docs/wiki/milestones.md: 10 families of 10:
        // new kinds, body parts, senses, abilities, moving, eating, breathing and skin, places, behaviours and groups, defences),
        // each first once a game; 100 is the stage's headline. Kept as "stage:family:what".
        private readonly HashSet<string> _firstsSeen = new HashSet<string>();
        public int First(int stage, string family, string what)
        {
            if (stage < 1 || stage > 100 || !_firstsSeen.Add(family + ":" + what)) return 0;
            int n; _worldsAt.TryGetValue(stage, out n); if (n >= 99) return 0;
            _worldsAt[stage] = n + 1; _worldStages.Add(stage + ":" + family + ":" + what); LastFirst = "Milestone " + (n + 1) + " of stage " + stage + ": first " + what; return n + 1;
        }
        public string LastFirst { get; private set; }
        public int StageMilestones(int stage) { int n; return _worldsAt.TryGetValue(stage, out n) ? Math.Min(100, n) : 0; }
        public int AllMilestones { get { int t = 0; foreach (var kv in _worldsAt) t += Math.Min(100, kv.Value); return t; } }
        public IList<Reached> All { get { return _reached.AsReadOnly(); } }
        public bool HasReached(int stage) { return _have.Contains(stage); }
        public Stage StageInfo(int n) { Stage s; return _stages.TryGetValue(n, out s) ? s : null; }

        public void Write(BinaryWriter o)
        {
            o.Write(3); o.Write(_reached.Count); foreach (var r in _reached) { o.Write(r.Stage); o.Write(r.Tick); }
            o.Write(Counts.Count); foreach (var kv in Counts) { o.Write(kv.Key); o.Write(kv.Value); }
            var keys = new List<int>(Steps.Keys); keys.Sort(); o.Write(keys.Count); foreach (var k in keys) { o.Write(k); o.Write(Steps[k]); }
            var ws = new List<string>(_worldStages); ws.Sort(StringComparer.Ordinal); o.Write(ws.Count); foreach (var w in ws) o.Write(w);   // (version 3: the worlds at each stage)
        }
        public void Read(BinaryReader r)
        {
            int v = r.ReadInt32(); if (v < 1 || v > 3) throw new InvalidDataException("milestones version " + v);
            _reached.Clear(); _have.Clear(); Counts.Clear(); Steps.Clear();
            int n = r.ReadInt32(); for (int i = 0; i < n; i++) { var x = new Reached { Stage = r.ReadInt32(), Tick = r.ReadInt64() }; _reached.Add(x); _have.Add(x.Stage); }
            int c = r.ReadInt32(); for (int i = 0; i < c; i++) Counts[r.ReadString()] = r.ReadInt64();
            if (v >= 2) { int m = r.ReadInt32(); for (int i = 0; i < m; i++) { int k = r.ReadInt32(); Steps[k] = r.ReadInt32(); } }
            _worldStages.Clear(); _worldsAt.Clear(); _firstsSeen.Clear();
            if (v >= 3) { int w = r.ReadInt32(); for (int i = 0; i < w; i++) { string key = r.ReadString(); _worldStages.Add(key); { int c2 = key.IndexOf(':'); if (c2 >= 0) _firstsSeen.Add(key.Substring(c2 + 1)); } int st; if (int.TryParse(key.Substring(0, Math.Max(0, key.IndexOf(':'))), out st)) { int wn; _worldsAt.TryGetValue(st, out wn); _worldsAt[st] = wn + 1; } } }
        }
    }
}
