// DNA-AND · game · the painter's tools: seven brushes, each a miracle in the hand, at the hand's area (the brush size, opening
// as life spreads) and strength. Element: minerals of the element picked on the element tree; water; heat (fire); cold; gene
// (a burst of radiation, raising the mutation rate); power: the last miracle picked on a toolbar; harvest (reap, souls in).
using System;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private GodPanel _painter;
        private string _brush, _lastBarPower;
        private static readonly string[] BrushIds = { "element", "water", "heat", "cold", "gene", "power", "harvest" };
        private static readonly string[] BrushNames = { "Element", "Water", "Heat", "Cold", "Gene", "Power", "Harvest" };

        // the miracle a brush paints with (null: none yet, the power brush before any toolbar pick)
        private string BrushPower(string brush)
        {
            switch (brush)
            {
                case "element": return "minerals";
                case "water": return "water";
                case "heat": return "fire";
                case "cold": return "cold";
                case "gene": return "radiation-burst";
                case "power": return _lastBarPower;
                case "harvest": return "reap";
            }
            return null;
        }

        private void AddPainter()
        {
            _painter = Ui.Add(new GodPanel { Id = "painter", Title = "PAINTER: the brushes", Anchor = DnaAnd.Platform.Anchor.BottomLeft, OffsetX = 16, OffsetY = -16, Width = 300, Height = 34 + BrushIds.Length * 32 + 56, Draggable = true, Visible = false });
            for (int i = 0; i < BrushIds.Length; i++)
            {
                int k = i; string id = BrushIds[i];
                var l = _painter.Add(new GodLine { Id = "painter." + id, Icon = () => "power", Source = () => BrushNames[k] + BrushNote(id), OffsetX = 8, OffsetY = 34 + k * 32, Width = 284, SizePx = 17 });
                l.Clicked = w => PickBrush(id);
                var lit = l; Ui.Add(new GodTicker { Tick = () => { lit.Lit = _brush == id && PickedPower != null && PickedPower == BrushPower(id); } });
            }
            _painter.Add(new GodLine { Source = () => "Size: the hand's Area (" + _area + " of " + AreaOpen + " open)", OffsetX = 8, OffsetY = 34 + BrushIds.Length * 32 + 4, Width = 284, SizePx = 14, Dim = true });
            _painter.Add(new GodLine { Source = () => "Click or drag on the ground to paint", OffsetX = 8, OffsetY = 34 + BrushIds.Length * 32 + 26, Width = 284, SizePx = 14, Dim = true });
            var cx = _painter.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 300 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); cx.Clicked = w => _painter.Visible = false;
            Ui.Add(new GodTicker { Tick = () => { if (PickedPower != null && PickedPower != BrushPower(_brush ?? "")) _lastBarPower = PickedPower; } });   // (the power brush follows the toolbar)
        }

        private bool BrushInHand { get { return _brush != null && PickedPower != null && PickedPower == BrushPower(_brush); } }
        // with a brush in hand a left drag on the ground is a stroke: the view sends a spot at every step and each is painted (cast and paid)
        partial void GroundPaintWanted(ref bool yes) { if (BrushInHand) yes = true; }
        partial void GroundPainted(double x, double y, double z)
        {
            if (_brush == "element" && _elementPicked >= 0 && _elementPicked < _elementList.Count && Locked(_elementList[_elementPicked])) { LastCast = _elementList[_elementPicked].Get("name", "") + " is locked: " + LockWhy(_elementList[_elementPicked]); return; }
            CastAt(x, y, z);
        }

        // what the brush in hand lays besides its miracle: the element brush, the symbol of the element picked on the element tree
        private string BrushWhat() { return _brush == "element" && BrushInHand && _elementPicked >= 0 && _elementPicked < _elementList.Count && !Locked(_elementList[_elementPicked]) ? _elementList[_elementPicked].Get("symbol", null) : null; }
        // the lab-made elements (93 and up) open only once a civilisation has made one: a thinking kind gone into space (the nuclear age)
        private bool _labMade;
        private static string LockWhy(DnaAnd.Core.ContentEntry e)
        {
            int z; int.TryParse(e.Get("number", "0"), out z);
            return z >= 93 ? "made only in a lab, until a civilisation makes one" : z == 12 ? "until life makes food from light" : z == 20 ? "until life grows shells or bones" : z == 26 ? "until life has blood"
                : z == 11 || z == 17 || z == 19 ? "until life has nerves" : z == 1 || z == 6 || z == 7 || z == 8 || z == 15 || z == 16 ? "until life begins" : "until a people mines and works it";
        }
        private bool Locked(DnaAnd.Core.ContentEntry e)
        {
            int z; if (!int.TryParse(e.Get("number", "0"), out z) || Game.Free) return false;
            if (z < 93) return Life == null || !Life.ElementUsed(z);   // (each element opens once living things first use it)
            if (!_labMade && Life != null && Life.AnyCivAt(5)) _labMade = true;   // (once made, they stay open)
            return !_labMade;
        }

        private string BrushNote(string id)
        {
            if (id == "element") return _elementPicked >= 0 && _elementPicked < _elementList.Count ? ": " + _elementList[_elementPicked].Get("name", "") + (Locked(_elementList[_elementPicked]) ? " (locked: " + LockWhy(_elementList[_elementPicked]) + ")" : "") : ": pick one on the element tree";
            if (id == "power") return _lastBarPower != null ? ": " + PowerName(_lastBarPower) : ": pick one on a toolbar";
            string p = BrushPower(id); return p != null ? "  (" + PowerName(p) + ")" : "";
        }

        private void PickBrush(string id)
        {
            string p = BrushPower(id);
            if (p == null) { LastCast = id == "power" ? "pick a miracle on a toolbar first" : "nothing to paint with yet"; return; }
            if (_brush == id && PickedPower == p) { _brush = null; PickedPower = null; RebuildBarLit(); return; }   // (picked again: put down)
            _brush = id; PickedPower = p; RebuildBarLit();
        }
    }
}
