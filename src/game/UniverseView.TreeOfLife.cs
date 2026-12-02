// DNA-AND · game · the tree of life of the world you are at: every line (all the kinds from one first spark or arrival), its kinds
// alive and died out, the furthest stage it reached. A line with none left is marked died out (†) and stays so: kinds are never
// numbered again, so a dead line never returns as itself (new life may come to look like it, but it is a new line).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private GodPanel _tree, _rings; private int _treeScope; private bool _ringsGenes;   // (scope: 0 this world, 1 its solar system, 2 its galaxy, 3 every open world)   // (the circle by heredity, or by genes: the gene tree)   // 0 this world, 1 its star system, 2 every open world

        private void AddTreeOfLife()
        {
            _tree = Ui.Add(new GodPanel { Id = "treeoflife", Title = "TREE OF LIFE: this world", Anchor = DnaAnd.Platform.Anchor.Left, OffsetX = 340, OffsetY = 60, Width = 520, Height = 120, Draggable = true, Visible = false });
            _tree.Add(new GodLine { Source = () => "Sorted by: " + (_treeScope == 0 ? "this world" : _treeScope == 1 ? "its solar system" : _treeScope == 2 ? "its galaxy" : "every open world") + "   (click to change)", OffsetX = 8, OffsetY = 30, Width = 460, SizePx = 14 }).Clicked = w => _treeScope = (_treeScope + 1) % 4;
            _tree.Add(new GodLine { Source = () => "The circle of heredity: every kind from its parent   (click to open)", OffsetX = 8, OffsetY = 56, Width = 460, SizePx = 14 }).Clicked = w => _rings.Visible = !_rings.Visible;
            _tree.Add(new GodBlock { Source = TreeText, Top = 84, SizePx = 14, MinW = 420, MaxW = 700 });
            // the circular family tree (heredity): the first sparks at the middle, each kind further out the later it was born, at an angle
            // its line keeps, joined to its parent; alive in its own colours, died-out kinds faint grey (kept forever)
            _rings = Ui.Add(new GodPanel { Id = "heredity", Title = "THE CIRCLE OF HEREDITY", Anchor = DnaAnd.Platform.Anchor.Centre, Width = 320, Height = 370, Draggable = true, Visible = false });
            _rings.Add(new GodRings { Nodes = HeredityNodes, Size = 300, Top = 62 });
            _rings.Add(new GodLine { Source = () => (_ringsGenes ? "By genes: the gene tree" : "By heredity: the family tree") + "   (click to switch)", OffsetX = 8, OffsetY = 32, Width = 300, SizePx = 14 }).Clicked = w => _ringsGenes = !_ringsGenes;
            var rx = _rings.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 320 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); rx.Clicked = w => _rings.Visible = false;
            var cx = _tree.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 520 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); cx.Clicked = w => _tree.Visible = false;
        }

        private List<float[]> HeredityNodes()
        {
            var life = Life != null && _wBody != null ? Life.Get(_wBody.Id) : null; if (life == null || life.Sparks == 0) return null;
            var all = new Dictionary<int, DnaAnd.Sim.Species>(); var alive = new HashSet<int>();
            lock (life.Gate) { foreach (var sp in life.Extinct.Values) all[sp.Id] = sp; foreach (var sp in life.All.Values) { all[sp.Id] = sp; alive.Add(sp.Id); } }
            double span = Math.Max(1, life.Years); var roots = all.Values.Select(sp => sp.Root).Distinct().OrderBy(x => x).ToList();
            Func<DnaAnd.Sim.Species, float> ang = sp => (float)(2 * Math.PI * (roots.IndexOf(sp.Root) + ((sp.Id * 0.618034) % 1.0) * 0.9) / Math.Max(1, roots.Count));
            Func<DnaAnd.Sim.Species, float> rad = sp => (float)Math.Min(1, 0.08 + 0.92 * sp.Born / span);
            if (_ringsGenes)
            {
                // the gene tree: a kind's angle from its way of living (light-eater, grazer, hunter) and body (slow or fast), its distance out
                // from how far its body has climbed (cells at the middle, big-brained at the rim): like kinds sit together, whatever their line
                ang = sp => (float)Math.Atan2(sp.G.Hunt - sp.G.Photo * 0.8 + (sp.G.Speed - 0.5) * 0.3, sp.G.Graze - 0.5 + (sp.G.Size - 1) * 0.2);
                rad = sp => (float)Math.Min(1, 0.08 + 0.92 * (sp.G.Stage + Math.Min(1, sp.G.Head)) / 7.0);
            }
            var o = new List<float[]>();
            foreach (var sp in all.Values.OrderByDescending(x => x.Born).Take(400))
            {
                if (sp.G.Synth == 1) continue; DnaAnd.Sim.Species par; bool hasP = all.TryGetValue(sp.Parent, out par);
                bool on = alive.Contains(sp.Id); var g = sp.G;
                o.Add(new[] { ang(sp), rad(sp), hasP ? ang(par) : ang(sp), hasP ? rad(par) : 0f, on ? g.R : 0.5f, on ? g.G : 0.5f, on ? g.B : 0.5f, on ? 1f : 0.3f });
            }
            return o;
        }

        private sealed class Line { public int Root, Alive, Gone, Stage; public double Born; }

        private string TreeText()
        {
            var here = Life != null && _wBody != null && _planet >= 0 ? Life.Get(_wBody.Id) : null;
            if (here == null || here.Sparks == 0) return "No life on this world yet.";
            var lives = new List<DnaAnd.Sim.PlanetLife>(); ulong sys = 0;
            foreach (var w in Life.Worlds()) if (w.Item1 == _wBody.Id) sys = w.Item3;
            // a world's galaxy: the one its star system sat in when it was opened (kept by the engine with the system's place)
            Func<ulong, double> galaxy = f => { double[] at; return _nebAt2.TryGetValue(f, out at) ? at[3] : -1; }; double gal = galaxy(sys);
            foreach (var w in Life.Worlds()) if (_treeScope == 3 || (_treeScope == 2 && gal >= 0 && galaxy(w.Item3) == gal) || (_treeScope >= 1 && w.Item3 == sys) || w.Item1 == _wBody.Id) lives.Add(w.Item2);
            var lines = new Dictionary<int, Line>();
            // every rank tracked (to species, real plus invented): how many of each the scope holds, to 100 each
            var ranks = new HashSet<string>[6]; for (int q = 0; q < 6; q++) ranks[q] = new HashSet<string>();
            var kingdoms = new HashSet<string>(); var groups = new HashSet<string>();
            Action<DnaAnd.Sim.Species, bool> add = (sp, alive) =>
            {
                if (sp.G.Synth == 1) return;
                Line l; if (!lines.TryGetValue(sp.Root, out l)) lines[sp.Root] = l = new Line { Root = sp.Root, Born = sp.Born };
                if (alive) l.Alive++; else l.Gone++; l.Stage = Math.Max(l.Stage, sp.G.Stage); l.Born = Math.Min(l.Born, sp.Born);
            };
            foreach (var life in lives) lock (life.Gate)
            {
                foreach (var sp in life.All.Values) add(sp, true); foreach (var sp in life.Extinct.Values) add(sp, false);
                foreach (var sp in life.All.Values)
                {
                    { string kg = DnaAnd.Sim.PlanetLife.KingdomOf(sp.G); if (kg != null) { var kp = kg.Split(new[] { " > " }, StringSplitOptions.None); kingdoms.Add(kp[0]); groups.Add(kg); } }
                    string tx = DnaAnd.Sim.PlanetLife.TaxonOf(sp.G), fn = DnaAnd.Sim.PlanetLife.FullName(sp);
                    if (tx != null) { var parts = tx.Split(new[] { " > " }, StringSplitOptions.None); for (int q = 0; q < parts.Length && q < 3; q++) ranks[q].Add(parts[q]); }
                    if (fn != null) { var f = fn.Split(','); ranks[3].Add(f[0]); string gsp = f.Length > 1 ? f[1].Trim() : fn; ranks[4].Add(gsp.Split(' ')[0]); ranks[5].Add(gsp); }
                }
            }
            var names = DnaAnd.Sim.PlanetLife.StageNames; var sb = new StringBuilder();
            int dead = lines.Values.Count(l => l.Alive == 0);
            sb.Append(lines.Count).Append(" lines, ").Append(dead).Append(" died out (†: gone for good)\n");
            string[] rn = { "phyla", "classes", "orders", "families", "genera", "species" };
            sb.Append("Ranked (animals' phyla, classes, orders; every kingdom's families, genera, species): "); for (int q = 0; q < 6; q++) sb.Append(q > 0 ? ", " : "").Append(Math.Min(100, ranks[q].Count)).Append(" of 100 ").Append(rn[q]); sb.Append('\n');
            if (groups.Count > 0) sb.Append("Other kingdoms: ").Append(kingdoms.Count).Append(" kingdoms, ").Append(groups.Count).Append(" groups (").Append(string.Join(", ", groups.Take(6).ToArray())).Append(groups.Count > 6 ? "..." : "").Append(")\n");
            foreach (var l in lines.Values.OrderByDescending(l => l.Alive > 0).ThenByDescending(l => l.Stage).ThenBy(l => l.Born).Take(16))
                sb.Append(l.Alive == 0 ? "† " : "  ").Append("Line ").Append(l.Root).Append(": ").Append(names[Math.Max(0, Math.Min(names.Length - 1, l.Stage))])
                  .Append(", ").Append(l.Alive).Append(" kinds alive, ").Append(l.Gone).Append(" died out, from ").Append(Big((long)l.Born)).Append(" years\n");
            if (lines.Count > 16) sb.Append("... and ").Append(lines.Count - 16).Append(" more lines");
            return sb.ToString().TrimEnd();
        }
    }
}
