// DNA-AND · game · the 100 nudges (content/game/nudges.dnat, docs/wiki/nudges.md): each driven by the miracles it lists (Start a religion:
// Omen and Miracle). Casting all of a nudge's miracles on a world where a thinking people lives brings the nudge about there: the people
// takes a step (its climb pushed that way) and the hand says what came of it. Each nudge once a world.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private sealed class Nudge { public string Id, Name; public List<string> Powers = new List<string>(); }
        private List<Nudge> _nudges;
        private readonly Dictionary<string, HashSet<string>> _nudgeCast = new Dictionary<string, HashSet<string>>();   // "world:nudge" -> miracles cast
        private readonly HashSet<string> _nudgeDone = new HashSet<string>();

        private void LoadNudges()
        {
            _nudges = new List<Nudge>();
            var byName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in _content.OfKind("powers.dnat", "power")) byName[p.Get("name", p.Id)] = p.Id;
            foreach (var e in _content.OfKind("nudges.dnat", "nudge"))
            {
                var n = new Nudge { Id = e.Id, Name = e.Get("name", e.Id) };
                foreach (Match m in Regex.Matches(e.Get("powers", ""), @"([A-Za-z][A-Za-z '\-]*?)\s*\(\d+\)")) { string id; if (byName.TryGetValue(m.Groups[1].Value.Trim(), out id)) n.Powers.Add(id); }
                if (n.Powers.Count > 0) _nudges.Add(n);
            }
        }

        /// <summary>The nudges under way on a world (TODO "100 nudges": its progress shown in the journal): each begun but not yet brought about,
        /// with how many of its miracles are cast, and those brought about there. For the world's Census page.</summary>
        internal List<string> NudgeProgress(ulong body)
        {
            var o = new List<string>(); if (_nudges == null) return o; int done = 0;
            foreach (var n in _nudges)
            {
                string key = body + ":" + n.Id; if (_nudgeDone.Contains(key)) { done++; continue; }
                HashSet<string> cast; if (_nudgeCast.TryGetValue(key, out cast) && cast.Count > 0 && o.Count < 6) o.Add(n.Name + " (" + cast.Count + " of " + n.Powers.Count + " miracles cast)");
            }
            if (done > 0) o.Add(done + " nudges brought about here");
            return o;
        }
        /// <summary>A miracle cast on a world: every nudge it drives there moves on; a nudge whose miracles are all cast comes about. Returns its words, or null.</summary>
        private string NudgeCast(string power, ulong body)
        {
            if (_nudges == null) { LoadNudges(); foreach (var kv in Game.Milestones.Counts) if (kv.Key.StartsWith("nudge:")) _nudgeDone.Add(kv.Key.Substring(6)); }
            var life = Life != null ? Life.Get(body) : null; if (life == null) return null;
            DnaAnd.Sim.Species people = null; lock (life.Gate) foreach (var sp in life.All.Values) if (sp.Spoke >= 0 && sp.G.Synth == 0 && (people == null || sp.Steps > people.Steps)) people = sp;
            if (people == null) return null;
            string said = null;
            foreach (var n in _nudges)
            {
                if (!n.Powers.Contains(power)) continue;
                string key = body + ":" + n.Id; if (_nudgeDone.Contains(key)) continue;
                HashSet<string> cast; if (!_nudgeCast.TryGetValue(key, out cast)) _nudgeCast[key] = cast = new HashSet<string>();
                cast.Add(power);
                if (cast.Count < n.Powers.Count) continue;
                _nudgeDone.Add(key); Game.Milestones.Counts["nudge:" + key] = 1;   // (kept in the save with the milestones)
                said = "Nudge: " + n.Name + " (kind " + people.Id + ": " + life.NudgeEffect(people, n.Name) + ")";   // (each nudge its own effect)
            }
            return said;
        }
    }
}
