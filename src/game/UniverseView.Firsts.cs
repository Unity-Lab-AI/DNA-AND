// DNA-AND · game · the firsts life makes, each a milestone of the stage the game is at (docs/wiki/milestones.md: 10 families of 10,
// fitted to the stage by what life has actually done): read from the open world's kinds about once a second, never from a clock.
using System;
using System.Collections.Generic;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private int _firstsFrame;
        private void ScanFirsts()
        {
            if (++_firstsFrame % 60 != 0 || Life == null || Game == null || _wBody == null) return;
            var life = Life.Get(_wBody.Id); if (life == null || life.Sparks == 0) return;
            var found = new List<KeyValuePair<string, string>>();
            Action<string, string> add = (fam, what) => found.Add(new KeyValuePair<string, string>(fam, what));
            lock (life.Gate)
                foreach (var sp in life.All.Values)
                {
                    var g = sp.G; if (g.Synth == 1) { add("New kinds", "machine kind"); continue; }
                    string tax = DnaAnd.Sim.PlanetLife.TaxonOf(g), like = DnaAnd.Sim.PlanetLife.LookAlike(g), path = DnaAnd.Sim.PlanetLife.PhotoPath(g);
                    if (tax != null) add("New kinds", tax.Replace(" > ", ", "));
                    if (like != null) add("New kinds", like + " kind");
                    { string fn = DnaAnd.Sim.PlanetLife.FullName(sp); if (fn != null) add("New kinds", fn.Substring(0, fn.IndexOf(',') > 0 ? fn.IndexOf(',') : fn.Length)); }   // (invented ones: the families this world makes up)
                    if (g.Legs >= 0.8f) add("Body parts", "legs");
                    if (g.Wings > 0.6f) add("Body parts", "wings");
                    if (g.Fins > 0.6f) add("Body parts", "fins");
                    if (g.Neck > 0.7f) add("Body parts", "long neck");
                    if (g.Tail > 0.7f) add("Body parts", "long tail");
                    if (g.Eyes >= 0.5f) add("Senses", "eyes");
                    if (g.Eyes >= 2) add("Senses", "many eyes");
                    if (g.Head > 0.6f) add("Abilities", "big brain");
                    var names = DnaAnd.Sim.PlanetLife.SignNames; int signs = Math.Min(DnaAnd.Sim.PlanetLife.Signs(sp), names.Count);
                    for (int k = 0; k < signs; k++) add("Abilities", names[k]);
                    if (g.Speed > 0.7f) add("Ways of moving", "fast mover");
                    if (g.Wings > 0.8f) add("Ways of moving", "flight");
                    if (g.Upright > 0.6f) add("Ways of moving", "walking upright");
                    if (path != null) add("Ways of eating", "food from light (" + path + ")");
                    if (g.Hunt > 0.6f) add("Ways of eating", "hunter");
                    if (g.Graze > 0.6f && g.Stage >= 3) add("Ways of eating", "grazer");
                    if (g.Stage >= 3 && life.Oxygen > 0.05) add("Breathing and skin", "air breathing");
                    if (g.Coat > 0.7f) add("Breathing and skin", "tough skin");
                    if (g.Armour > 0.6f) add("Defenses", "armour");
                    if (g.Toxin > 0.6f) add("Defenses", "poison");
                    foreach (var layer in DnaAnd.Sim.PlanetLife.MindLayers(sp, life.Kardashev(sp))) if (layer != "chemical" && layer != "individual") add("Behaviors and groups", layer + " life");
                    if (sp.Spoke >= 0) add("Behaviors and groups", DnaAnd.Sim.PlanetLife.CivSteps[Math.Min(DnaAnd.Sim.PlanetLife.CivSteps.Length - 1, life.CivStep(sp))]);
                }
            int regions = life.RegionsWithLife();
            if (regions >= 10) add("Places reached", "ten regions");
            if (regions >= 50) add("Places reached", "half the world");
            if (regions >= DnaAnd.Sim.PlanetLife.Regions) add("Places reached", "the whole world");
            foreach (var f in found) if (Game.Milestones.First(Game.StageReached, f.Key, f.Value) > 0) LastCast = Game.Milestones.LastFirst;
        }
    }
}
