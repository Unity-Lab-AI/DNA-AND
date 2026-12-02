// DNA-AND · game · the tech tree panel: the world's greatest people's 100 tech branches in their 10 families (content/game/tech.dnat),
// each family a bar of how many it knows, its newest named; a discovery said as it comes (TODO "Technology tree").
using System;
using System.Collections.Generic;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private GodPanel _techPanel; private int _techSeen = -1; private ulong _techWorld;

        private void AddTechPanel()
        {
            _techPanel = Ui.Add(new GodPanel { Id = "techtree", Title = "TECH TREE", Anchor = DnaAnd.Platform.Anchor.Centre, Width = 620, Height = 36 + 11 * 26 + 12, Draggable = true, Visible = false });
            for (int q = 0; q < 11; q++) { int qq = q; var ln = _techPanel.Add(new GodLine { Source = () => TechLine(qq), OffsetX = 8, OffsetY = 36 + q * 26, Width = 600, SizePx = 14, Dim = q == 0 }); if (q > 0) { ln.Clicked = w => ChooseFamily(qq - 1); ln.Tip = () => "Click to lean your inspiration toward this family"; } }
            var cx = _techPanel.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 620 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); cx.Clicked = w => _techPanel.Visible = false;
            Ui.Add(new GodTicker { Tick = WatchDiscoveries });
        }

        private DnaAnd.Sim.Species _topCached; private DnaAnd.Sim.PlanetLife _topLife; private int _topAt = -1000;
        private DnaAnd.Sim.Species TopPeople(DnaAnd.Sim.PlanetLife life)
        {
            // (found once a second and kept: every line of the panel asks for it every frame)
            int now = Environment.TickCount / 1000; if (life == _topLife && now == _topAt) return _topCached;
            _topLife = life; _topAt = now; _topCached = FindTop(life); return _topCached;
        }
        private DnaAnd.Sim.Species FindTop(DnaAnd.Sim.PlanetLife life)
        {
            DnaAnd.Sim.Species top = null; double best = -1;
            lock (life.Gate) foreach (var sp in life.All.Values) { if (sp.Spoke < 0 || sp.G.Synth == 1) continue; double k = life.Kardashev(sp) + sp.Steps * 1e-3; if (k > best) { best = k; top = sp; } }
            return top;
        }

        // the god's choice of branches: a click on a family marks it for the greatest people; its helping miracles then lean it that way
        private void ChooseFamily(int f)
        {
            var life = Life != null && _wBody != null ? Life.Get(_wBody.Id) : null; var top = life != null ? TopPeople(life) : null; if (top == null) return;
            var fam = life.TechByFamily(top); if (f < 0 || f >= fam.Count) return;
            lock (life.Gate) life.Favoured[top.Root] = fam[f].Item1;
            LastCast = "Your inspiration will lean kind " + top.Id + " toward " + fam[f].Item1.ToLowerInvariant();
        }
        private string TechLine(int q)
        {
            var life = Life != null && _wBody != null ? Life.Get(_wBody.Id) : null; var top = life != null ? TopPeople(life) : null;
            if (top == null) return q == 0 ? "No thinking people on this world yet: its tech tree opens when one speaks." : "";
            var fam = life.TechByFamily(top);
            if (q == 0) { string nw; return "Kind " + top.Id + " knows " + life.TechKnown(top, out nw) + " of the 100 branches" + (nw != null ? "; newest: " + nw : ""); }
            if (q - 1 >= fam.Count) return "";
            var f = fam[q - 1]; int n = f.Item3 > 0 ? (int)Math.Round(20.0 * f.Item2 / f.Item3) : 0; List<string> l;
            string newest = f.Item2 > 0 && DnaAnd.Sim.PlanetLife.TechTree.TryGetValue(f.Item1, out l) ? l[f.Item2 - 1] : "-";
            string fav; bool chosen = life.Favoured.TryGetValue(top.Root, out fav) && fav == f.Item1;
            return (chosen ? "* " : "  ") + f.Item1.PadRight(22) + new string('#', n) + new string('.', 20 - n) + " " + f.Item2 + "/" + f.Item3 + "  " + newest;
        }

        // a discovery as an event: the greatest people learning a branch is said on the god's line (about once a second, read, no clock)
        private int _techFrame;
        private void WatchDiscoveries()
        {
            if (++_techFrame % 60 != 0 || Life == null || _wBody == null) return;
            var life = Life.Get(_wBody.Id); var top = life != null ? TopPeople(life) : null; if (top == null) return;
            string nw; int k = life.TechKnown(top, out nw);
            if (_techWorld != _wBody.Id) { _techWorld = _wBody.Id; _techSeen = k; return; }
            if (k > _techSeen && _techSeen >= 0 && nw != null) LastCast = "Discovery: kind " + top.Id + " learned " + nw;
            _techSeen = k;
        }
    }
}
