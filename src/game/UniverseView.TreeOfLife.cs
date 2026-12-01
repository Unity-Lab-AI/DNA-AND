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
        private GodPanel _tree;

        private void AddTreeOfLife()
        {
            _tree = Ui.Add(new GodPanel { Id = "treeoflife", Title = "TREE OF LIFE: this world", Anchor = DnaAnd.Platform.Anchor.Left, OffsetX = 340, OffsetY = 60, Width = 520, Height = 120, Draggable = true, Visible = false });
            _tree.Add(new GodBlock { Source = TreeText, OffsetX = 4, OffsetY = 30, SizePx = 14, MinW = 420, MaxW = 700 });
            var cx = _tree.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 520 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); cx.Clicked = w => _tree.Visible = false;
        }

        private sealed class Line { public int Root, Alive, Gone, Stage; public double Born; }

        private string TreeText()
        {
            var life = Life != null && _wBody != null && _planet >= 0 ? Life.Get(_wBody.Id) : null;
            if (life == null || life.Sparks == 0) return "No life on this world yet.";
            var lines = new Dictionary<int, Line>();
            Action<DnaAnd.Sim.Species, bool> add = (sp, alive) =>
            {
                if (sp.G.Synth == 1) return;
                Line l; if (!lines.TryGetValue(sp.Root, out l)) lines[sp.Root] = l = new Line { Root = sp.Root, Born = sp.Born };
                if (alive) l.Alive++; else l.Gone++; l.Stage = Math.Max(l.Stage, sp.G.Stage); l.Born = Math.Min(l.Born, sp.Born);
            };
            lock (life.Gate) { foreach (var sp in life.All.Values) add(sp, true); foreach (var sp in life.Extinct.Values) add(sp, false); }
            var names = DnaAnd.Sim.PlanetLife.StageNames; var sb = new StringBuilder();
            int dead = lines.Values.Count(l => l.Alive == 0);
            sb.Append(lines.Count).Append(" lines, ").Append(dead).Append(" died out (†: gone for good)\n");
            foreach (var l in lines.Values.OrderByDescending(l => l.Alive > 0).ThenByDescending(l => l.Stage).ThenBy(l => l.Born).Take(16))
                sb.Append(l.Alive == 0 ? "† " : "  ").Append("Line ").Append(l.Root).Append(": ").Append(names[Math.Max(0, Math.Min(names.Length - 1, l.Stage))])
                  .Append(", ").Append(l.Alive).Append(" kinds alive, ").Append(l.Gone).Append(" died out, from ").Append(Big((long)l.Born)).Append(" years\n");
            if (lines.Count > 16) sb.Append("... and ").Append(lines.Count - 16).Append(" more lines");
            return sb.ToString().TrimEnd();
        }
    }
}
