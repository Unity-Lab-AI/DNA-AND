// DNA-AND · game · the element tree: the periodic table in one panel, opened from the god's menu. Every element of
// content/elements.dnat in its place (the lanthanides and actinides in their two rows below); lab-made ones drawn faint.
// A click on one lights it and its card below says what it is: name, number, its state at room warmth, where it was
// forged and what it does in the game.
using System;
using System.Collections.Generic;
using DnaAnd.Core;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private GodPanel _elements;
        private int _elementPicked = -1;
        private readonly List<ContentEntry> _elementList = new List<ContentEntry>();

        // where element number z sits on the table: its column (0-17) and row (0-6 the periods, 8 and 9 the two rows below)
        private static void TablePlace(int z, out int col, out int row)
        {
            int[] ends = { 2, 10, 18, 36, 54, 86, 118 };
            row = 0; while (row < 6 && z > ends[row]) row++;
            int first = row == 0 ? 1 : ends[row - 1] + 1, i = z - first;
            if (row == 0) { col = z == 1 ? 0 : 17; return; }
            if (row <= 2) { col = i < 2 ? i : i + 10; return; }
            if (row <= 4) { col = i; return; }
            if (i < 2) { col = i; return; }                                       // the two at the period's start
            if (i < 17) { col = i + 1; row += 3; return; }                       // the lanthanides (57-71) or actinides (89-103), in their row below
            col = i - 14;                                                         // hafnium on (or rutherfordium on)
        }

        private void AddElementTree()
        {
            foreach (var e in _content.OfKind("elements.dnat", "element")) _elementList.Add(e);
            const float cell = 34, top = 36, left = 8;
            _elements = Ui.Add(new GodPanel { Id = "elements", Title = "ELEMENTS: the periodic table", Anchor = DnaAnd.Platform.Anchor.Centre, Width = 18 * cell + 16, Height = top + 10 * cell + 120, Draggable = true, Visible = false });
            for (int k = 0; k < _elementList.Count; k++)
            {
                var e = _elementList[k]; int z; if (!int.TryParse(e.Get("number", "0"), out z) || z < 1 || z > 118) continue;
                int col, row; TablePlace(z, out col, out row); int kk = k; string sym = e.Get("symbol", e.Id);
                var l = _elements.Add(new GodLine { Id = "el." + e.Id, Source = () => sym, OffsetX = left + col * cell, OffsetY = top + row * cell, Width = cell - 2, SizePx = 14, Dim = e.Get("origin", "natural") != "natural" });
                l.Clicked = w => { _elementPicked = _elementPicked == kk ? -1 : kk; };
                l.Tip = () => e.Get("name", e.Id) + ", " + e.Get("group", "") + (Locked(e) ? " (locked: " + LockWhy(e) + ")" : "");
                var lit = l; Ui.Add(new GodTicker { Tick = () => lit.Lit = _elementPicked == kk });
            }
            // the card: three plain lines under the table (a text block would size the whole panel to itself)
            for (int ln = 0; ln < 3; ln++) { int l3 = ln; _elements.Add(new GodLine { Source = () => CardLine(l3), OffsetX = 8, OffsetY = top + 10 * cell + 8 + ln * 26, Width = 18 * cell, SizePx = 15, Dim = ln > 0 }); }
            var cx = _elements.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 18 * cell + 16 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); cx.Clicked = w => _elements.Visible = false;
        }

        private string CardLine(int n) { var l = ElementCard().Split('\n'); return n < l.Length ? l[n] : (n == 2 && l.Length > 3 ? l[3] : ""); }
        private string ElementCard()
        {
            if (_elementPicked < 0 || _elementPicked >= _elementList.Count) return "Click an element to read it. Faint ones are made only in the lab.";
            var e = _elementList[_elementPicked];
            return e.Get("name", e.Id) + " (" + e.Get("symbol", "") + "), number " + e.Get("number", "?") + "  ·  " + e.Get("group", "") + ", " + e.Get("state-at-room-temp", "?") + " at room warmth" +
                   "\nForged in: " + e.Get("made-in", "unknown") + "\nIn the game: " + e.Get("in-game", "-") + (Locked(e) ? "\nLocked for the element brush " + LockWhy(e) : "");
        }
    }
}
