// DNA-AND · game · the gene map: every trait of a kind of life drawn as a bar, with the real genes that build it beside it
// (content/game/genes.dnat "builds:"). The kind shown is the last one the Gene scan miracle read on a world.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private GodPanel _geneMap, _genePic;
        private DnaAnd.Sim.Species _geneKind;
        private Dictionary<string, List<string>> _genesFor; private string _geneNote = "";

        // each trait's range, for its bar (the rest are 0 to 1); the machine fields are not shown
        private static readonly Dictionary<string, float[]> TraitRange = new Dictionary<string, float[]>
        {
            { "Size", new[] { 0.5f, 3f } }, { "Segs", new[] { 1f, 7f } }, { "Legs", new[] { 0f, 4f } }, { "Eyes", new[] { 0f, 4f } },
            { "Stage", new[] { 0f, 5f } }, { "Shape", new[] { 0f, 2f } }, { "Surface", new[] { 0f, 63f } }, { "Chem", new[] { 0f, 3f } },
        };
        private static readonly HashSet<string> NotTraits = new HashSet<string> { "Synth", "Hostile", "Maker", "Orphan", "ModsA", "ModsB", "ModsC", "ModsD", "Cyborg", "Goal", "R", "G", "B" };

        private void AddGeneMap()
        {
            _geneMap = Ui.Add(new GodPanel { Id = "genemap", Title = "GENE MAP", Anchor = DnaAnd.Platform.Anchor.Left, OffsetX = 340, Width = 560, Height = 120, Draggable = true, Visible = false });
            _geneMap.Add(new GodBlock { Source = () => "\n" + GeneMapText(), OffsetX = 4, OffsetY = 30, SizePx = 14, MinW = 420, MaxW = 760 });
            _geneNote = ""; _geneMap.Add(new GodLine { Source = () => "Keep this kind in your Genebank   (" + GenebankCount() + " kept)" + (_geneNote.Length > 0 ? ": " + _geneNote : ""), Icon = () => "journal", OffsetX = 8, OffsetY = 30, Width = 440, SizePx = 14 }).Clicked = w => _geneNote = KeepInGenebank();
            _geneMap.Add(new GodLine { Source = () => GenebankCount() == 0 ? "" : "The meteorite brings kept genome " + (_genebankPick % Math.Max(1, GenebankCount()) + 1) + " of " + GenebankCount() + " (newest first; click for the next)", OffsetX = 8, OffsetY = 6, Width = 280, SizePx = 13 }).Clicked = w => _genebankPick++;
            var cx = _geneMap.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 560 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); cx.Clicked = w => _geneMap.Visible = false;
            _geneMap.Add(new GodLine { Source = () => "Its genes as a picture", Icon = () => "codex", OffsetX = 300, OffsetY = 6, Width = 200, SizePx = 14 }).Clicked = w => _genePic.Visible = !_genePic.Visible;
            // the gene map drawn as a picture (TODO "Visual gene map"): every trait one spoke round the circle, out as far as its value runs in
            // its range, the spokes' ends joined into the kind's own shape, in the kind's own colour
            _genePic = Ui.Add(new GodPanel { Id = "genepic", Title = "GENES AS A PICTURE", Anchor = DnaAnd.Platform.Anchor.Centre, Width = 320, Height = 340, Draggable = true, Visible = false });
            _genePic.Add(new GodRings { Nodes = GeneShape, Size = 300, Top = 32 });
            var px = _genePic.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 320 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); px.Clicked = w => _genePic.Visible = false;
        }

        private List<float[]> GeneShape()
        {
            var sp = _geneKind; if (sp == null) return null; object g = sp.G; var vals = new List<float>();
            foreach (var f in typeof(DnaAnd.Sim.Genome).GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                if (NotTraits.Contains(f.Name) || (f.FieldType != typeof(float) && f.FieldType != typeof(int))) continue;
                double v = Convert.ToDouble(f.GetValue(g)); float[] rg; if (!TraitRange.TryGetValue(f.Name, out rg)) rg = new[] { 0f, 1f };
                vals.Add((float)Math.Max(0.05, Math.Min(1, (v - rg[0]) / Math.Max(1e-6, rg[1] - rg[0]))));
            }
            var o = new List<float[]>(); int n = vals.Count; if (n == 0) return o;
            for (int i = 0; i < n; i++) { float a = (float)(2 * Math.PI * i / n), pa = (float)(2 * Math.PI * ((i + n - 1) % n) / n); o.Add(new[] { a, vals[i], pa, vals[(i + n - 1) % n], sp.G.R, sp.G.G, sp.G.B, 1f }); o.Add(new[] { a, vals[i], a, 0f, 0.5f, 0.6f, 0.7f, 0.25f }); }
            return o;
        }

        private string GeneMapText()
        {
            var sp = _geneKind;
            if (sp == null) return "Cast Gene scan on a world's life: its kind's genes are mapped here.";
            if (_genesFor == null)
            {
                _genesFor = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                foreach (var e in _content.OfKind("genes.dnat", "gene"))
                    foreach (var t in e.Get("builds", "").Split(','))
                    {
                        string k = t.Trim(); if (k.Length == 0) continue;
                        if (k == "G" || k == "B") k = "R";                                // (colour: R, G and B together)
                        List<string> l; if (!_genesFor.TryGetValue(k, out l)) _genesFor[k] = l = new List<string>(); l.Add(e.Get("symbol", e.Get("name", e.Id)));
                    }
            }
            object g = sp.G; var sb = new StringBuilder();
            string like = DnaAnd.Sim.PlanetLife.LookAlike(sp.G), taxon = DnaAnd.Sim.PlanetLife.TaxonOf(sp.G);
            if (taxon != null) sb.Append("On the tree of animals: ").Append(taxon).Append('\n'); { string fn = DnaAnd.Sim.PlanetLife.FullName(sp); if (fn != null) sb.Append("Named: ").Append(fn).Append('\n'); }
            { var lifeHere = Life != null && _wBody != null ? Life.Get(_wBody.Id) : null; double kd = lifeHere != null ? lifeHere.Kardashev(sp) : 0;
              sb.Append("Its mind: ").Append(string.Join(" > ", DnaAnd.Sim.PlanetLife.MindLayers(sp, kd).ToArray())).Append('\n');
              if (lifeHere != null && sp.Spoke >= 0) { string newest; int known = lifeHere.TechKnown(sp, out newest); string cu = lifeHere.CultureOf(sp);
                  sb.Append("Its skills: ").Append(known).Append(" learned").Append(newest != null ? ", newest " + newest : "").Append(cu != null ? "; culture " + cu : "").Append('\n'); }
              string gs = lifeHere != null ? lifeHere.GroupStepName(sp) : null; if (gs != null) sb.Append("On the grouping ladder: ").Append(gs).Append('\n'); }
            sb.Append("Its range: ").Append(DnaAnd.Sim.PlanetLife.RangesOf(sp.G)).Append('\n'); sb.Append("Its other ranges: ").Append(DnaAnd.Sim.PlanetLife.ConditionRangesOf(sp.G)).Append('\n');
            sb.Append("Breeds by ").Append(DnaAnd.Sim.PlanetLife.BreedingOf(sp.G)).Append('\n');
            { string lk = DnaAnd.Sim.PlanetLife.LookOf(sp.G), wy = DnaAnd.Sim.PlanetLife.WaysOf(sp.G);
              if (lk != null) sb.Append("Keeps from being eaten by ").Append(lk).Append('\n');
              if (wy != null) sb.Append("Its ways: ").Append(wy).Append('\n'); }
            if (sp.Spoke >= 0) { string mk = DnaAnd.Sim.PlanetLife.MakesOf(sp.G); if (mk != null) sb.Append("Its make: ").Append(mk).Append('\n'); }
            { var cs = DnaAnd.Sim.PlanetLife.CastesOf(sp.G); if (cs != null) sb.Append("Its colony: ").Append(string.Join(", ", cs.ToArray())).Append('\n'); }
            { string gr = DnaAnd.Sim.PlanetLife.GrowthOf(sp.G); if (gr != null) sb.Append("It grows: ").Append(gr).Append('\n'); }
            { string mo = DnaAnd.Sim.PlanetLife.MachineOf(sp.G); if (mo != null) sb.Append("Its make: ").Append(mo).Append('\n'); }
            sb.Append("Each one wants: ").Append(DnaAnd.Sim.PlanetLife.WantsOf(sp.G)).Append('\n');
            { string se = DnaAnd.Sim.PlanetLife.SensesOf(sp.G); if (se.Length > 0) sb.Append("Its senses: ").Append(se).Append('\n'); }
            { string bp = DnaAnd.Sim.PlanetLife.BodyPlanOf(sp.G); if (bp != null) sb.Append("Body plan: ").Append(bp).Append('\n'); }
            { string bs = DnaAnd.Sim.PlanetLife.BodySystemsOf(sp.G); if (bs != null) sb.Append("Its body: ").Append(bs).Append('\n'); }
            { double ly = DnaAnd.Sim.PlanetLife.LifespanYears(sp.G); if (ly > 0) sb.Append("Lives about ").Append(ly < 1 ? "a few days" : Math.Round(ly) + " years").Append(DnaAnd.Sim.PlanetLife.WarmBlooded(sp.G) ? ", warm-blooded" : sp.G.Stage >= 3 ? ", cold-blooded" : "").Append('\n'); }
            string pp = DnaAnd.Sim.PlanetLife.PhotoPath(sp.G);
            if (pp != null) sb.Append("Makes its food by ").Append(pp).Append(pp == "CAM" ? " (hot dry places)" : pp == "C4" ? " (hot grasslands)" : " (mild damp places)").Append('\n');
            sb.Append("Kind ").Append(sp.Id).Append(": ").Append(DnaAnd.Sim.PlanetLife.StageOf(sp)).Append(like != null ? ", " + like + " (a new line in an old shape)" : "").Append('\n');
            foreach (var f in typeof(DnaAnd.Sim.Genome).GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                if (NotTraits.Contains(f.Name) || (f.FieldType != typeof(float) && f.FieldType != typeof(int))) continue;
                double v = Convert.ToDouble(f.GetValue(g)); float[] rg; if (!TraitRange.TryGetValue(f.Name, out rg)) rg = new[] { 0f, 1f };
                int n = (int)Math.Round(10 * Math.Max(0, Math.Min(1, (v - rg[0]) / Math.Max(1e-6, rg[1] - rg[0]))));
                List<string> genes; string by = _genesFor.TryGetValue(f.Name, out genes) ? "  " + string.Join(", ", genes.GetRange(0, Math.Min(4, genes.Count)).ToArray()) + (genes.Count > 4 ? " +" + (genes.Count - 4) : "") : "";
                sb.Append(f.Name.PadRight(9)).Append(new string('#', n)).Append(new string('.', 10 - n)).Append(' ').Append(v.ToString(f.FieldType == typeof(int) ? "0" : "0.00")).Append(by).Append('\n');
            }
            int signs = DnaAnd.Sim.PlanetLife.Signs(sp); var sn = DnaAnd.Sim.PlanetLife.SignNames;
            if (signs > 0) sb.Append("Signs of a mind (").Append(signs).Append(" of ").Append(sn.Count > 0 ? sn.Count : 10).Append("): ").Append(sn.Count > 0 ? string.Join(", ", sn.GetRange(0, Math.Min(signs, sn.Count)).ToArray()) : "").Append("\n");
            List<string> mut; if (_genesFor.TryGetValue("mutation rate", out mut)) sb.Append("Its mutation rate is set by ").Append(string.Join(", ", mut.ToArray()));
            return sb.ToString().TrimEnd();
        }
    }
}
