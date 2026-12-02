// DNA-AND · game · the Dark Harvest (content/game/dark-harvest.dnat, docs/wiki/dark-harvest.md): 100 methods, each appearing at an age
// of civilisation and pushed by the miracles it lists; cast one of them on a world whose greatest people has reached the method's age and
// the method takes hold there. While it holds, it takes a small share of the world's thinking peoples each time the god looks (about a
// second of play), and every death pays souls as deaths do. The Census names the harvests under way.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private sealed class Harvest { public string Id, Name; public int Age; public List<string> PushedBy = new List<string>(); }
        private List<Harvest> _harvests;
        private readonly Dictionary<ulong, List<string>> _harvesting = new Dictionary<ulong, List<string>>();
        private int _harvestFrame; private bool _harvestsRead;

        private void LoadHarvests()
        {
            _harvests = new List<Harvest>();
            var byName = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var p in _content.OfKind("powers.dnat", "power")) byName[p.Get("name", p.Id)] = p.Id;
            foreach (var e in _content.OfKind("dark-harvest.dnat", "harvest"))
            {
                var h = new Harvest { Id = e.Id, Name = e.Get("name", e.Id) };
                var am = Regex.Match(e.Get("appears", ""), @"Age\s+(\d+)"); h.Age = am.Success ? int.Parse(am.Groups[1].Value) : 1;
                foreach (Match m in Regex.Matches(e.Get("pushed-by", ""), @"([A-Za-z][A-Za-z '\-]*?)\s*\(\d+\)")) { string id; if (byName.TryGetValue(m.Groups[1].Value.Trim(), out id)) h.PushedBy.Add(id); }
                _harvests.Add(h);
            }
        }

        // the greatest people's age of civilisation, 1-100: its climb through the ages and the travel ladder
        private static int AgeOf(DnaAnd.Sim.PlanetLife life, DnaAnd.Sim.Species sp)
        {
            int into = (DnaAnd.Sim.PlanetLife.CivSteps.Length - 1) * DnaAnd.Sim.PlanetLife.StepsPerCivStep;
            return Math.Max(1, Math.Min(100, (int)(100.0 * (Math.Max(0, sp.Steps) + life.TravelStep(sp) * 0.5) / Math.Max(1, into + 40))));
        }

        private string HarvestCast(string power, ulong body)
        {
            if (_harvests == null) LoadHarvests();
            var life = Life != null ? Life.Get(body) : null; if (life == null) return null;
            DnaAnd.Sim.Species people = null; lock (life.Gate) foreach (var sp in life.All.Values) if (sp.Spoke >= 0 && sp.G.Synth == 0 && (people == null || sp.Steps > people.Steps)) people = sp;
            if (people == null) return null;
            int age = AgeOf(life, people); string said = null;
            List<string> on; if (!_harvesting.TryGetValue(body, out on)) _harvesting[body] = on = new List<string>();
            foreach (var h in _harvests) if (h.PushedBy.Contains(power) && h.Age <= age && !on.Contains(h.Name)) { on.Add(h.Name); Game.Milestones.Counts["harvest:" + body + ":" + h.Name] = 1; said = "Dark harvest: " + h.Name.ToLowerInvariant() + " takes hold"; }
            return said;
        }

        private void RunHarvests()
        {
            if (++_harvestFrame % 60 != 0 || Life == null || Game == null) return;
            if (!_harvestsRead) { _harvestsRead = true; foreach (var kv in Game.Milestones.Counts) if (kv.Key.StartsWith("harvest:")) { var f = kv.Key.Split(new[] { ':' }, 3); ulong b; if (f.Length == 3 && ulong.TryParse(f[1], out b)) { List<string> on; if (!_harvesting.TryGetValue(b, out on)) _harvesting[b] = on = new List<string>(); if (!on.Contains(f[2])) on.Add(f[2]); } } }   // (from the save)
            foreach (var kv in _harvesting)
            {
                if (kv.Value.Count == 0) continue; var life = Life.Get(kv.Key); if (life == null) continue;
                double dead = 0; foreach (string method in kv.Value) dead += life.HarvestBy(method, 0.002);   // (each method killing its own way)
                Game.PayStarPower((long)Math.Round(dead * 1));   // (the machine god's path: a harvest pays power from their stars, a unit a crowd)
            }
        }
        internal List<string> HarvestsOn(ulong body) { List<string> on; return _harvesting.TryGetValue(body, out on) ? on : null; }
    }
}
