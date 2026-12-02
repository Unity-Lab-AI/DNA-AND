// DNA-AND · game · the god's screen (docs/UI-DESIGN.md), on Unity Universe's widgets: every part is a panel you drag where you
// like and toggle on or off; the journal lists every power by its group (a menu and a wiki list), and toolbars are built by
// dragging powers out of it onto them; a slot clicked picks that power, a slot dragged off its bar goes. Where everything is, what
// is shown and what each bar holds is kept in layout.txt beside the game, so the screen comes back as you left it.
using System;
using System.Collections.Generic;
using System.IO;
using DnaAnd.Game;
using DnaAnd.Platform;
using DnaAnd.Render;

namespace DnaAnd.Shell
{
    // the look: deep glass, a cyan edge with brighter corners, a gold title (the god's own instruments)
    internal static class GodLook
    {
        public const float BackR = 0.015f, BackG = 0.03f, BackB = 0.07f, BackA = 0.78f;
        // the edge and highlight colour, by Settings' colour mode (Access): 0 cyan, 1 high contrast (yellow), 2 blue for red-green colour blindness
        private static readonly float[,] Edges = { { 0.25f, 0.85f, 1.0f }, { 1.0f, 0.92f, 0.2f }, { 0.35f, 0.6f, 1.0f } };
        public static int ColourMode { get { return Math.Max(0, Math.Min(2, DnaAnd.Platform.Settings.Get("colour-mode", 0))); } }
        public static float EdgeR { get { return Edges[ColourMode, 0]; } }
        public static float EdgeG { get { return Edges[ColourMode, 1]; } }
        public static float EdgeB { get { return Edges[ColourMode, 2]; } }
        /// <summary>Reduced motion (Settings, Access): panels open in place, nothing slides.</summary>
        public static bool Calm { get { return DnaAnd.Platform.Settings.Get("reduced-motion", false); } }
        /// <summary>The draggable panel a widget sits in, or null: a press on any of its lines or text drags the panel (the creator: "i cant move any of them").</summary>
        public static GodPanel PanelOf(Widget w) { for (var p = w.Parent; p != null; p = p.Parent) { var g = p as GodPanel; if (g != null) return g.Draggable ? g : null; } return null; }
        public const float GoldR = 1.0f, GoldG = 0.82f, GoldB = 0.38f;
        /// <summary>The screen's scale: everything is laid out for a screen 1080 pixels high and grows or shrinks with the real one.</summary>
        public static float S = 1;
        /// <summary>The player's own size for the whole screen, 0.8 to 1.5 (Settings), on top of the screen's scale.</summary>
        public static float UserScale = 1;
        /// <summary>The screen's scale before a panel's own size (S is this times the panel being laid out or drawn).</summary>
        public static float Base = 1;
        /// <summary>The instruments' level (1 + stage / 10): the look itself upgrades as the god advances, never by a clock.</summary>
        public static int Level = 1;
        public static void Frame(Ui2D ui, float x, float y, float w, float h, float a, float glow)
        {
            float sc = S, r = 14 * sc;
            ui.Glow(x, y + 6 * sc, w, h, r, 18 * sc, 0, 0, 0, 0.4f * a);                                          // drop shadow
            if (glow > 1) ui.Glow(x, y, w, h, r, 12 * sc, EdgeR, EdgeG, EdgeB, 0.22f * a);                          // lit: a soft cyan halo
            ui.Frost(x, y, w, h, r, 10 * sc, BackR, BackG, BackB, 0.5f * a);                                       // frosted: the picture behind, blurred
            ui.Gradient(x, y, w, h, r, 0.06f, 0.11f, 0.19f, 0.55f * a, BackR, BackG, BackB, 0.6f * a);                // deep glass, lighter at the top
            ui.Gradient(x + 2 * sc, y + 2 * sc, w - 4 * sc, Math.Min(h * 0.4f, 60 * sc), r - 2 * sc, 1, 1, 1, 0.06f * a, 1, 1, 1, 0);   // the sheen
            ui.RoundRectLine(x, y, w, h, r, 1.2f * sc, EdgeR, EdgeG, EdgeB, 0.38f * a * Math.Min(1.6f, glow));      // the cyan edge
            if (Level >= 3)                                                                                        // level 3: gold brackets at the corners
            {
                float L = Math.Min(28 * sc, Math.Min(w, h) * 0.3f), t = 2 * sc, ga = 0.75f * a;
                ui.Quad(x, y, L, t, GoldR, GoldG, GoldB, ga); ui.Quad(x, y, t, L, GoldR, GoldG, GoldB, ga);
                ui.Quad(x + w - L, y, L, t, GoldR, GoldG, GoldB, ga); ui.Quad(x + w - t, y, t, L, GoldR, GoldG, GoldB, ga);
                ui.Quad(x, y + h - t, L, t, GoldR, GoldG, GoldB, ga); ui.Quad(x, y + h - L, t, L, GoldR, GoldG, GoldB, ga);
                ui.Quad(x + w - L, y + h - t, L, t, GoldR, GoldG, GoldB, ga); ui.Quad(x + w - t, y + h - L, t, L, GoldR, GoldG, GoldB, ga);
            }
            if (Level >= 5) ui.RoundRectLine(x + 4 * sc, y + 4 * sc, w - 8 * sc, h - 8 * sc, r - 4 * sc, 1f * sc, EdgeR, EdgeG, EdgeB, 0.18f * a);   // level 5: a second, inner edge
            if (Level >= 8 && glow <= 1) ui.Glow(x, y, w, h, r, 10 * sc, GoldR, GoldG, GoldB, 0.1f * a);                // level 8: a standing gold halo
        }
    }

    /// <summary>A panel of the god's screen: a framed window with a gold title, dragged by its body, its children laid inside it.</summary>
    internal sealed class GodPanel : Widget
    {
        public string Title = "";
        /// <summary>Set by its readout: nothing to say now, so neither the panel nor its frame is drawn.</summary>
        public bool Empty;
        /// <summary>Called as it is dragged (the layout is kept).</summary>
        public Action Moved;
        // its place and size at a 1080-high screen (the layout keeps these), scaled to the real screen each frame
        public float BaseX, BaseY, BaseW, BaseH; private bool _based;
        /// <summary>How far it slides in from when it opens (pixels at 1080 high): the drawer from the right, the menu from above.</summary>
        public float SlideX, SlideY;
        /// <summary>Its own size, 0.7 to 1.5 (Settings), on top of the screen's: everything inside it grows or shrinks with it.</summary>
        public float SizeK = 1;
        private float _shown = 1; private bool _wasVisible = true;
        private static readonly System.Diagnostics.Stopwatch Clock = System.Diagnostics.Stopwatch.StartNew(); private double _last;
        public void SetBase(float x, float y) { Based(); BaseX = x; BaseY = y; }
        private void Based() { if (_based) return; _based = true; BaseX = OffsetX; BaseY = OffsetY; BaseW = Width; BaseH = Height; }
        internal override void DragBy(float dx, float dy) { Based(); BaseX += dx / GodLook.Base; BaseY += dy / GodLook.Base; base.DragBy(dx, dy); if (Moved != null) Moved(); }
        protected override void Measure(Ui2D ui)
        {
            Based();
            if (Parent != null && Parent.Parent == null && Parent.Height > 0) GodLook.Base = Math.Max(0.4f, Math.Min(4f, Parent.Height / 1080f * GodLook.UserScale));
            GodLook.S = GodLook.Base * SizeK; float sc = GodLook.S; OffsetX = BaseX * GodLook.Base; OffsetY = BaseY * GodLook.Base;
            foreach (var c in Children) { var blk = c as GodBlock; if (blk != null) { float bw, bh; blk.SizeFor(ui, out bw, out bh); BaseW = bw / sc + 24; BaseH = bh / sc + 40; Empty = blk.IsEmpty; } }   // (a readout panel fits its text before it is placed)
            Width = BaseW * sc; Height = BaseH * sc;
            // never past the screen's edges: wherever its anchor, size or a drag puts it, it is pulled back inside (16 px margin)
            if (Parent != null && Parent.Parent == null && Parent.Width > 0 && Parent.Height > 0)
            {
                float pw = Parent.Width, ph = Parent.Height, m = 16 * sc, ax = 0, ay = 0;
                switch (Anchor) { case DnaAnd.Platform.Anchor.Top: ax = (pw - Width) / 2; break; case DnaAnd.Platform.Anchor.TopRight: ax = pw - Width; break; case DnaAnd.Platform.Anchor.Left: ay = (ph - Height) / 2; break; case DnaAnd.Platform.Anchor.Centre: ax = (pw - Width) / 2; ay = (ph - Height) / 2; break; case DnaAnd.Platform.Anchor.Right: ax = pw - Width; ay = (ph - Height) / 2; break; case DnaAnd.Platform.Anchor.BottomLeft: ay = ph - Height; break; case DnaAnd.Platform.Anchor.Bottom: ax = (pw - Width) / 2; ay = ph - Height; break; case DnaAnd.Platform.Anchor.BottomRight: ax = pw - Width; ay = ph - Height; break; }
                if (Width > pw - 2 * m) Width = pw - 2 * m; if (Height > ph - 2 * m) Height = ph - 2 * m;
                float x = ax + OffsetX, y = ay + OffsetY;
                if (x < m) OffsetX += m - x; if (x + Width > pw - m) OffsetX -= x + Width - (pw - m);
                if (y < m) OffsetY += m - y; if (y + Height > ph - m) OffsetY -= y + Height - (ph - m);
            }
            // opening eases it in (DESIGN 779: nothing jumps)
            double now = Clock.Elapsed.TotalSeconds, dt = Math.Min(0.1, now - _last); _last = now;
            if (Visible && !_wasVisible) _shown = 0; _wasVisible = Visible;
            if (Visible && _shown < 1) _shown = GodLook.Calm ? 1 : Ease.Toward(_shown, 1, 5f, dt);
            float e = 1 - Ease.Out(_shown); OffsetX += SlideX * sc * e; OffsetY += SlideY * sc * e;
        }
        protected override void Draw(Ui2D ui, float alpha)
        {
            GodLook.S = GodLook.Base * SizeK;                                    // (its children are drawn at its own size)
            if (Empty) return;
            GodLook.Frame(ui, X, Y, Width, Height, alpha, 1);
            if (Title.Length > 0) ui.Text(X + 12 * GodLook.S, Y + 8 * GodLook.S, Title, 15 * GodLook.S, GodLook.GoldR, GodLook.GoldG, GodLook.GoldB, alpha, UiWeight.Bold, 1.5f * GodLook.S);
        }
        protected override bool HitsSelf { get { return true; } }
    }

    /// <summary>A line inside a panel: text read live, a button when clicked, a power when dragged (Tag holds what it stands for).</summary>
    internal sealed class GodLine : Widget
    {
        private bool _fwd, _fwdSet;   // (not draggable itself: a drag on it moves its panel)
        internal override void DragBy(float dx, float dy) { if (_fwd) { var p = GodLook.PanelOf(this); if (p != null) p.DragBy(dx, dy); return; } base.DragBy(dx, dy); }
        private void Forward() { if (_fwdSet) return; _fwdSet = true; if (!Draggable && GodLook.PanelOf(this) != null) { Draggable = true; _fwd = true; } }
        public Func<string> Source; public float SizePx = 18; public bool Dim, Lit; public string Tag = "";
        /// <summary>An icon drawn at its left (a name from UiFont.IconNames), or null; read each frame.</summary>
        public Func<string> Icon;
        /// <summary>Drawn as a tile: a rounded square, its icon large in the middle, its name small under it (a toolbar slot).</summary>
        public bool Tile;
        /// <summary>Marked: a thin cyan bar at its left (an open item in the menu).</summary>
        public Func<bool> Marked;
        public float HomeX, HomeY;                                                // where it goes back to after a drag
        /// <summary>Goes back home whenever nothing is being dragged (a power or slot let go where nothing takes it).</summary>
        public bool Snaps;
        public static Func<bool> MouseHeld = () => false;
        /// <summary>A tooltip: shown in a small box under the line while the mouse is over it (TODO "Elements into the in-game wiki": tooltips throughout).</summary>
        public Func<string> Tip;
        private string _now = ""; private bool _based; private float _bx, _by, _bw, _bs;
        /// <summary>Its place down its panel set anew (at the base scale), e.g. when a tab lays out only its own lines.</summary>
        public void Rebase(float y) { if (!_based) { _based = true; _bx = OffsetX; _bw = Width; _bs = SizePx; } _by = y; }
        protected override void Measure(Ui2D ui)
        {
            Forward();
            string s = ""; if (Source != null) { try { s = Source() ?? ""; } catch { s = "?"; } }
            if (!_based) { _based = true; _bx = OffsetX; _by = OffsetY; _bw = Width; _bs = SizePx; }
            float sc = GodLook.S;
            // its place at the real screen's scale; a line being dragged keeps where the mouse put it until it is let go
            if (!(Draggable && MouseHeld()) || !Snaps) { OffsetX = _bx * sc; OffsetY = _by * sc; }
            Width = _bw > 0 ? _bw * sc : ui.Measure(s, _bs * sc) + 16 * sc; Height = (_bs + 8) * sc;
            if (!Tile && _bw > 0 && s.Length > 4 && ui.Measure(s, _bs * sc) > Width - 16 * sc)   // (too long for its place: cut, never spilling past its panel)
            { int n = s.Length; while (n > 4 && ui.Measure(s.Substring(0, n), _bs * sc) > Width - 30 * sc) n--; s = s.Substring(0, n).TrimEnd() + "..."; }
            _now = s;
        }
        private void DrawTile(Ui2D ui, float alpha, float sc)
        {
            float r = 10 * sc;
            if (Lit) ui.Glow(X, Y, Width, Height, r, 12 * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.35f * alpha);
            else if (Hovered && !Dim) ui.Glow(X, Y, Width, Height, r, 8 * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.2f * alpha);
            ui.Gradient(X, Y, Width, Height, r, 1, 1, 1, (Dim ? 0.03f : 0.08f) * alpha, 1, 1, 1, (Dim ? 0.01f : 0.03f) * alpha);
            ui.RoundRectLine(X, Y, Width, Height, r, 1.2f * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, (Lit ? 0.9f : Dim ? 0.15f : 0.35f) * alpha);
            string icon = Icon != null ? Icon() : null; float isz = Height * 0.5f;
            if (!string.IsNullOrEmpty(icon)) ui.Icon(icon, X + (Width - isz) * 0.5f, Y + 5 * sc, isz, Lit ? GodLook.GoldR : GodLook.EdgeR, Lit ? GodLook.GoldG : GodLook.EdgeG, Lit ? GodLook.GoldB : GodLook.EdgeB, alpha * (Dim ? 0.45f : 1f));
            string nm = _now; float ts = 12 * sc; while (nm.Length > 3 && ui.Measure(nm, ts) > Width - 8 * sc) nm = nm.Substring(0, nm.Length - 1);   // (cut to the tile at its own small size)
            if (nm.Length < _now.Length) nm = nm.Substring(0, Math.Max(1, nm.Length - 1)) + ".";
            if (!string.IsNullOrEmpty(nm)) { float tw = ui.Measure(nm, ts); ui.Text(X + (Width - tw) * 0.5f, Y + Height - ts * 1.45f, nm, ts, 0.85f, 0.95f, 1f, alpha * (Dim ? 0.45f : 1f), Lit ? UiWeight.Bold : UiWeight.Regular); }
        }
        protected override void Draw(Ui2D ui, float alpha)
        {
            float sc = GodLook.S;
            if (Tile) { DrawTile(ui, alpha, sc); return; }
            if (Marked != null && Marked()) { ui.Glow(X - 6 * sc, Y + 4 * sc, 3 * sc, Height - 8 * sc, 1.5f * sc, 6 * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.4f * alpha); ui.RoundRect(X - 6 * sc, Y + 4 * sc, 3 * sc, Height - 8 * sc, 1.5f * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, alpha); }
            if (Lit) { ui.Glow(X, Y, Width, Height, 8 * sc, 10 * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.25f * alpha); ui.RoundRect(X, Y, Width, Height, 8 * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.16f * alpha); ui.RoundRectLine(X, Y, Width, Height, 8 * sc, 1.2f * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.7f * alpha); }
            else if (Hovered && (Clicked != null || Draggable)) { ui.RoundRect(X, Y, Width, Height, 8 * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.12f * alpha); ui.RoundRectLine(X, Y, Width, Height, 8 * sc, 1f * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.45f * alpha); }   // (lit under the mouse)
            else if (Focused || Draggable) ui.RoundRect(X, Y, Width, Height, 8 * sc, 1, 1, 1, (Focused ? 0.08f : 0.035f) * alpha);
            float k = Dim ? 0.68f : 1;
            float tx = X + 8 * sc; string icon = Icon != null ? Icon() : null;
            if (!string.IsNullOrEmpty(icon)) { float isz = Height - 6 * sc; if (ui.Icon(icon, X + 4 * sc, Y + 3 * sc, isz, Lit ? GodLook.GoldR : GodLook.EdgeR, Lit ? GodLook.GoldG : GodLook.EdgeG, Lit ? GodLook.GoldB : GodLook.EdgeB, alpha * (Dim ? 0.5f : 1f))) tx = X + isz + 10 * sc; }
            ui.Text(tx, Y + 4 * sc, _now, _bs * sc, 0.85f * k, 0.95f * k, 1f * k, alpha, Lit ? UiWeight.Bold : UiWeight.Regular);
            if (Hovered && (Tip != null || Tag == "close"))
            {
                string t = null; try { t = Tip != null ? Tip() : "Close"; } catch { } if (string.IsNullOrEmpty(t)) return;
                float ts = 13 * sc, tw = ui.Measure(t, ts) + 16 * sc, th = ts + 12 * sc, bx = X, by = Y + Height + 4 * sc;
                ui.RoundRect(bx, by, tw, th, 6 * sc, 0.03f, 0.05f, 0.09f, 0.92f * alpha); ui.RoundRectLine(bx, by, tw, th, 6 * sc, 1f * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.6f * alpha);
                ui.Text(bx + 8 * sc, by + 6 * sc, t, ts, 0.9f, 0.97f, 1f, alpha, UiWeight.Regular);
            }
        }
        protected override bool HitsSelf { get { return true; } }
    }

    /// <summary>A block of lines read live (several lines split on newlines), sized to its text: a readout the view hands the game.</summary>
    internal sealed class GodBlock : Widget
    {
        private bool _fwd, _fwdSet;   // (not draggable itself: a drag on it moves its panel)
        internal override void DragBy(float dx, float dy) { if (_fwd) { var p = GodLook.PanelOf(this); if (p != null) p.DragBy(dx, dy); return; } base.DragBy(dx, dy); }
        private void Forward() { if (_fwdSet) return; _fwdSet = true; if (!Draggable && GodLook.PanelOf(this) != null) { Draggable = true; _fwd = true; } }
        public bool IsEmpty { get; private set; }
        /// <summary>The size its text needs now (read here first, by its panel, so the panel is placed for it).</summary>
        public void SizeFor(Ui2D ui, out float w, out float h)
        {
            string s = ""; if (Source != null) { try { s = Source() ?? ""; } catch { s = "?"; } }
            IsEmpty = s.Trim().Length == 0; var lines = Wrap(ui, s.Split(new[] { (char)10 }, StringSplitOptions.None));
            float sc = GodLook.S; w = MinW * sc; foreach (var l in lines) w = Math.Max(w, ui.Measure(l, SizePx * sc) + 20 * sc);
            h = (lines.Length * (SizePx + 6) + 10) * sc;
        }
        public Func<string> Source; public float SizePx = 16; public float MinW = 160; public float Top = 30;   // (Top: how far down its panel it starts)
        /// <summary>The widest a line may run (at 1080 high) before it is wrapped at a space: no readout runs across the screen.</summary>
        public float MaxW = 640;
        private string[] Wrap(Ui2D ui, string[] lines)
        {
            float sc = GodLook.S, max = MaxW * sc - 20 * sc, px = SizePx * sc; var o = new System.Collections.Generic.List<string>();
            foreach (var l in lines)
            {
                if (ui.Measure(l, px) <= max) { o.Add(l); continue; }
                string cur = ""; foreach (var word in l.Split(' ')) { string t = cur.Length == 0 ? word : cur + " " + word; if (cur.Length > 0 && ui.Measure(t, px) > max) { o.Add(cur); cur = "   " + word; } else cur = t; }
                if (cur.Length > 0) o.Add(cur);
            }
            return o.ToArray();
        }
        private string[] _lines = new string[0];
        protected override void Measure(Ui2D ui)
        {
            Forward();
            string s = ""; if (Source != null) { try { s = Source() ?? ""; } catch { s = "?"; } }
            _lines = Wrap(ui, s.Split(new[] { (char)10 }, StringSplitOptions.None));
            float sc = GodLook.S, w = MinW * sc; foreach (var l in _lines) w = Math.Max(w, ui.Measure(l, SizePx * sc) + 20 * sc);
            OffsetX = 4 * sc; OffsetY = Top * sc;                                 // (its place in its panel, scaled with the screen)
            Width = w; Height = (_lines.Length * (SizePx + 6) + 10) * sc;
            var panel = Parent as GodPanel; if (panel != null) { panel.Empty = s.Trim().Length == 0; panel.BaseW = Width / sc + 24; panel.BaseH = Height / sc + Top + 10; }
        }
        protected override void Draw(Ui2D ui, float alpha)
        {
            float sc = GodLook.S, y = Y + 4 * sc;
            foreach (var l in _lines) { ui.Text(X + 8 * sc, y, l, SizePx * sc, 0.85f, 0.95f, 1f, alpha); y += (SizePx + 6) * sc; }
        }
    }

    /// <summary>A circle drawn live (the tree of life's heredity rings): each node an angle, a distance out from the middle (0..1), its
    /// parent's angle and distance, a colour and how lit; lines from parent to child, a dot at each.</summary>
    internal sealed class GodRings : Widget
    {
        public Func<List<float[]>> Nodes; public float Size = 300, Top = 30;
        protected override void Measure(Ui2D ui) { float sc = GodLook.S; OffsetX = 10 * sc; OffsetY = Top * sc; Width = Height = Size * sc; }
        protected override void Draw(Ui2D ui, float alpha)
        {
            List<float[]> nodes = null; try { nodes = Nodes != null ? Nodes() : null; } catch { } if (nodes == null) return;
            float cx = X + Width * 0.5f, cy = Y + Height * 0.5f, rr = Width * 0.47f, sc = GodLook.S;
            for (int k = 1; k <= 4; k++) ui.Circle(cx, cy, rr * k / 4f, 1, 1, 1, 0.025f * alpha);
            foreach (var n in nodes)
            {
                float x = cx + (float)Math.Cos(n[0]) * n[1] * rr, y = cy + (float)Math.Sin(n[0]) * n[1] * rr, px = cx + (float)Math.Cos(n[2]) * n[3] * rr, py = cy + (float)Math.Sin(n[2]) * n[3] * rr;
                ui.Line(px, py, x, y, 1f * sc, n[4], n[5], n[6], n[7] * 0.6f * alpha);
                ui.Circle(x, y, 2.5f * sc, n[4], n[5], n[6], n[7] * alpha);
            }
        }
    }

    /// <summary>A meter of ten segments: a label, the segments lit up to its value; a segment clicked sets it, the wheel steps it.</summary>
    internal sealed class GodMeter : Widget
    {
        public string Label = ""; public Func<int> Value; public Action<int> Set; public int Most = 10;
        /// <summary>How many of its steps are open now (the rest drawn locked); null: all.</summary>
        public Func<int> Open;
        private bool _based; private float _bx, _by, _bw;
        protected override void Measure(Ui2D ui)
        {
            if (!_based) { _based = true; _bx = OffsetX; _by = OffsetY; _bw = Width; }
            float sc = GodLook.S; OffsetX = _bx * sc; OffsetY = _by * sc; Width = _bw * sc; Height = 30 * sc;
        }
        protected override void Draw(Ui2D ui, float alpha)
        {
            float sc = GodLook.S, lw = 96 * sc; int v = Value != null ? Value() : 0;
            ui.Text(X, Y + 4 * sc, Label + " " + v, 17 * sc, 0.85f, 0.95f, 1f, alpha);
            float segW = (Width - lw) / Most;
            for (int i = 0; i < Most; i++)
            {
                bool on = i < v, locked = Open != null && i >= Open(); float x = X + lw + i * segW;
                if (locked) { ui.RoundRectLine(x + 1 * sc, Y + 6 * sc, segW - 3 * sc, 18 * sc, 2 * sc, 1f * sc, 1, 1, 1, 0.12f * alpha); continue; }   // (not open yet: an empty outline)
                ui.Quad(x + 1 * sc, Y + 6 * sc, segW - 3 * sc, 18 * sc, on ? GodLook.EdgeR : 1f, on ? GodLook.EdgeG : 1f, on ? GodLook.EdgeB : 1f, (on ? 0.75f : 0.12f) * alpha);
            }
        }
        protected override bool HitsSelf { get { return true; } }
        /// <summary>Its segments as clickable pieces (a widget's click has no place in it).</summary>
        public void MakeSegments() { for (int i = 0; i < Most; i++) { int n = i + 1; var g = Add(new GodSeg { Index = i }); g.Clicked = w => { if (Set != null) Set(n); }; g.Wheeled = (w, d) => { if (Set != null && Value != null) Set(Math.Max(1, Math.Min(Most, Value() + (int)Math.Round(d)))); }; } }
    }

    /// <summary>Ticks each frame and draws nothing: the show run's director.</summary>
    internal sealed class GodTicker : Widget
    {
        public Action Tick;
        protected override void Measure(Ui2D ui) { Width = 0; Height = 0; if (Tick != null) Tick(); }
    }

    /// <summary>A ring meter: how far round it is lit (0 to 1), a number in its middle.</summary>
    internal sealed class GodRing : Widget
    {
        public Func<float> Share; public Func<string> Middle; private bool _based; private float _bx, _by, _bs;
        protected override void Measure(Ui2D ui)
        {
            if (!_based) { _based = true; _bx = OffsetX; _by = OffsetY; _bs = Width; }
            float sc = GodLook.S; OffsetX = _bx * sc; OffsetY = _by * sc; Width = Height = _bs * sc;
        }
        protected override void Draw(Ui2D ui, float alpha)
        {
            float sc = GodLook.S, r = Width * 0.5f - 4 * sc, cx = X + Width * 0.5f, cy = Y + Height * 0.5f, f = Share != null ? Math.Max(0, Math.Min(1, Share())) : 0;
            ui.Ring(cx, cy, r, 5 * sc, 1, 1, 1, 0.12f * alpha);
            if (f > 0) { ui.Ring(cx, cy, r, 7 * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, 0.3f * alpha, 0, f); ui.Ring(cx, cy, r, 4 * sc, GodLook.EdgeR, GodLook.EdgeG, GodLook.EdgeB, alpha, 0, f); }
            string m = Middle != null ? Middle() : ""; float size = 22 * sc, w = ui.Measure(m, size, UiWeight.Bold);
            ui.Text(cx - w * 0.5f, cy - size * 0.55f, m, size, 1, 1, 1, alpha, UiWeight.Bold);
        }
    }

    /// <summary>One segment of a meter: it only takes the click; the meter draws it.</summary>
    internal sealed class GodSeg : Widget
    {
        public int Index;
        protected override void Measure(Ui2D ui)
        {
            var m = Parent as GodMeter; if (m == null) return; float sc = GodLook.S, lw = 96 * sc, segW = (m.Width - lw) / m.Most;
            OffsetX = lw + Index * segW; OffsetY = 0; Width = segW; Height = m.Height;
        }
        protected override bool HitsSelf { get { return true; } }
    }

    internal sealed partial class UniverseView
    {
        private readonly List<GodPanel> _readoutPanels = new List<GodPanel>();
        // every panel the god can open (the creator: "none of the panels and card are correct i cant move any of them and ssomer done have an x
        // to close em ans where are they in the journal to re open them"): each drags (by any part), each has an x, and each is listed in
        // the menu to open again: the instruments first, then the view's cards (readouts) under "Cards"
        private static readonly HashSet<string> NotClosable = new HashSet<string> { "landing", "pause", "loads", "banner", "hand", "menubutton", "side", "hud", "bar", "bar2", "bar3", "menu" };
        private void OrganisePanels()
        {
            foreach (var w in new List<Widget>(Ui.Root.Children))
            {
                var p = w as GodPanel; if (p == null || NotClosable.Contains(p.Id ?? "")) continue;
                p.Draggable = true;
                bool hasX = false; foreach (var c in p.Children) { var l = c as GodLine; if (l != null && l.Tag == "close") hasX = true; }
                if (!hasX) { var pp = p; var x = p.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", Anchor = DnaAnd.Platform.Anchor.TopRight, OffsetX = -38, OffsetY = 6, Width = 34, SizePx = 20 }); x.Clicked = c => { pp.Visible = false; SaveLayout(); }; var xx = x; Ui.Add(new GodTicker { Tick = () => xx.Visible = !pp.Empty }); }   // (an empty card draws no frame, so no x either)
            }
            // the cards in the menu, to open again
            float y = _menu.Height;
            _menu.Add(new GodLine { Source = () => "Cards", OffsetX = 8, OffsetY = y, Width = 314, SizePx = 14, Dim = true }); y += 24;
            foreach (var rp in _readoutPanels)
            {
                var r = rp; string name = (r.Title ?? r.Id).ToLowerInvariant(); name = name.Length > 0 ? char.ToUpperInvariant(name[0]) + name.Substring(1) : name;
                var l = _menu.Add(new GodLine { Id = "menu." + r.Id, Icon = () => "codex", Marked = () => r.Visible, Source = () => name, OffsetX = 8, OffsetY = y, Width = 314, SizePx = 16 });
                l.Clicked = c => { r.Visible = !r.Visible; SaveLayout(); }; y += 28;
            }
            _menu.Height = _menu.BaseH = y + 10;
        }
        /// <summary>A readout the view hands the game, as its own god panel (glass, gold title, scaled, draggable, toggleable, kept in the
        /// layout): the view stops drawing it itself, so nothing lies twice or under the panels.</summary>
        private GodPanel AddReadout(string id, string title, Func<string> text, DnaAnd.Platform.Anchor anchor, float x, float y)
        {
            var p = Ui.Add(new GodPanel { Id = "readout." + id, Title = title, Anchor = anchor, OffsetX = x, OffsetY = y, Width = 200, Height = 60, Draggable = true });
            p.Add(new GodBlock { Source = text, OffsetX = 4, OffsetY = 30, MaxW = id == "tour" ? 390 : 640 });   // (the tour's caption, bottom-left, stays clear of the toolbars in the middle)
            p.Moved = SaveLayout; _readoutPanels.Add(p); return p;
        }
        private GodPanel _hudPanel, _journal, _settings, _wiki, _codex;
        private DnaAnd.Core.ContentEntry _wikiEntry;                         // a codex entry shown in the wiki (else a power or tool)
        private string _codexFile; private int _codexFrom;
        private string _wikiOf;
        /// <summary>The toolbars: the first open from the start, a second at stage 30, a third at stage 60 (the instruments upgrading).</summary>
        public const int Bars = 3;
        private readonly GodPanel[] _bars = new GodPanel[Bars];
        private readonly List<string>[] _barSlots = { new List<string>(), new List<string>(), new List<string>() };
        private List<string> BarSlotsFor(int b) { return _barSlots[b]; }

        // the show's director (--godmode): every panel opened when it is used and closed after, a power dragged from the journal onto
        // the toolbar and picked, its wiki page read, the codex and settings looked at, a panel moved and put back, the toolbars
        // switched off and on; between the steps the scene is left clear. A 64-second loop over the whole tour.
        internal static readonly System.Diagnostics.Stopwatch ShowClock = System.Diagnostics.Stopwatch.StartNew();
        private int _showStep = -1, _showPower;
        private static readonly string[] ShowPowers = { "storm", "rain", "wind", "snow", "earthquake", "volcano", "meteor", "comet" };
        private void DirectShow()
        {
            if (_landing != null && _landing.Visible) return; double t = ShowClock.Elapsed.TotalSeconds % 64; int step = (int)(t / 4);
            float move = (float)Math.Sin(Math.Min(1, Math.Max(0, (t - 44) / 4)) * Math.PI) * 220;   // (the strip slid down and back, 44 to 48 s)
            _hudPanel.SetBase(0, 12 + move);
            if (step == _showStep) return; _showStep = step;
            switch (step)
            {
                case 0: _menu.Visible = true; break;                                              // the menu opens
                case 1: _menu.Visible = false; Drawer(_journal); break;                           // the journal, from the menu
                case 2:                                                                           // a power dragged onto the toolbar, picked
                {
                    string pw = ShowPowers[_showPower++ % ShowPowers.Length];
                    if (Game.Powers.Get(pw) != null) { while (_barSlots[0].Count > SlotsOpen) _barSlots[0].RemoveAt(_barSlots[0].Count - 1); if (!_barSlots[0].Contains(pw)) { if (_barSlots[0].Count >= SlotsOpen) _barSlots[0][SlotsOpen - 1] = pw; else _barSlots[0].Add(pw); } PickedPower = pw; RebuildBar(); }   // (into the last open slot, where it is seen)
                    break;
                }
                case 3: ShowWiki(PickedPower ?? "lightning"); break;                               // its wiki page
                case 5: _wiki.Visible = false; _journal.Visible = false; break;                   // both closed: the scene clear
                case 7: Drawer(_codex); break;                                                    // the codex
                case 8: foreach (var e in _content.Entries) if (e.File.Replace((char)92, (char)47).EndsWith("game/powers.dnat")) { _codexFile = e.File; break; } _codexFrom = 0; BuildCodex(); break;
                case 9: _codex.Visible = false; _codexFile = null; BuildCodex(); break;
                case 10: Drawer(_settings); break;                                                // the settings
                case 11: _settings.Visible = false; break;
                case 13: foreach (var b in _bars) b.Visible = false; _hand.Visible = false; break; // the toolbars switched off...
                case 14: _bars[0].Visible = true; _hand.Visible = true; RebuildBar(); break;      // ...and on
            }
        }
        private bool BarOpen(int b) { return Game.StageReached >= b * 30; }
        private int OpenBars() { int n = 0; for (int b = 0; b < Bars; b++) if (BarOpen(b)) n++; return n; }
        /// <summary>The power the god has picked from a toolbar (its id), or null.</summary>
        public string PickedPower { get; private set; }
        private string LayoutPath { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "layout.txt"); } }
        public const int BarSlots = 10;
        /// <summary>The god's instruments upgrade as life advances (by stage, never a clock): 3 toolbar slots at the start, one more every
        /// 10 stages, all 10 by stage 70.</summary>
        public int SlotsOpen { get { return Math.Min(BarSlots, 3 + Game.StageReached / 10); } }
        public int InstrumentLevel { get { return 1 + Game.StageReached / 10; } }
        /// <summary>The powers' reach and force open as the god advances (by stage, never a clock), not the biggest from the start:
        /// area 1 at first and one more step every 11 stages (all 10 by stage 99); strength 2 at first, one more every 12 (10 by 96).</summary>
        private string _seedAs;   // the planet template the next world's first life is shaped for (null: by its spot)
        public int AreaOpen { get { return Math.Min(Powers.MaxStep, 1 + Game.StageReached / 11); } }
        public int StrengthOpen { get { return Math.Min(Powers.MaxStep, 2 + Game.StageReached / 12); } }

        private void AddGameUi()
        {
            GodLine.MouseHeld = () => Ui.Holding;
            int lookAt = Array.IndexOf(Environment.GetCommandLineArgs(), "--look-level"), lookLevel = 0;   // (--look-level N: a check of the look at level N, the game itself untouched)
            if (lookAt >= 0 && lookAt + 1 < Environment.GetCommandLineArgs().Length) int.TryParse(Environment.GetCommandLineArgs()[lookAt + 1], out lookLevel);
            Ui.Add(new GodTicker { Tick = () => GodLook.Level = lookLevel > 0 ? lookLevel : InstrumentLevel });   // (first, so every panel is framed at the level reached)
            var TL = DnaAnd.Platform.Anchor.TopLeft; var T = DnaAnd.Platform.Anchor.Top; var TR = DnaAnd.Platform.Anchor.TopRight;
            var BL = DnaAnd.Platform.Anchor.BottomLeft; var B = DnaAnd.Platform.Anchor.Bottom;

            // ── the strip (top middle): only what a god needs at a glance ──
            _hudPanel = Ui.Add(new GodPanel { Id = "hud", Anchor = T, OffsetY = 12, Width = 960, Height = 116, Draggable = true });
            _hudPanel.Add(new GodRing { Share = () => Game.StageReached / 100f, Middle = () => Game.StageReached.ToString(), OffsetX = 8, OffsetY = 6, Width = 80 });
            _hudPanel.Add(new GodLine { Id = "hud.main", Icon = () => Game.Side == 1 ? "power" : "reap", Source = () => (Game.Side == 1 ? "[Machines] Power from their stars " + Big(Game.StarPower) : (_sideAsked ? "[Life] " : "") + "Souls " + Big(Game.Souls.Purse)) + "     " + StageName().TrimStart(':', ' ') + "     " + YearsWords() + (_net != null && _net.Me > 0 ? "     " + GodsHere() : ""), OffsetX = 96, OffsetY = 8, Width = 852, SizePx = 22 });
            _hudPanel.Add(new GodLine { Id = "hud.where", Source = () => PlaceLine(), OffsetX = 96, OffsetY = 38, Width = 852, SizePx = 16, Dim = true });
            _hudPanel.Add(new GodLine { Id = "hud.life", Source = LifeHere, OffsetX = 96, OffsetY = 62, Width = 852, SizePx = 16, Dim = true });
            // time controls (the header bar's "time controls"): slower, pause, faster, and the speed now
            _hudPanel.Add(new GodLine { Id = "hud.time", Source = () => TimeWords(), OffsetX = 640, OffsetY = 86, Width = 200, SizePx = 16, Dim = true });
            _hudPanel.Add(new GodLine { Source = () => " <<", OffsetX = 846, OffsetY = 84, Width = 34, SizePx = 16 }).Clicked = w => TimeRate(Math.Max(1, World.Laws.TimeStep - 1));
            _hudPanel.Add(new GodLine { Source = () => World.Laws.TimeStep == 0 ? " >" : " ||", OffsetX = 882, OffsetY = 84, Width = 30, SizePx = 16 }).Clicked = w => { if (World.Laws.TimeStep == 0) TimeRate(_pausedFrom > 0 ? _pausedFrom : 2); else { _pausedFrom = World.Laws.TimeStep; TimeRate(0); } };
            _hudPanel.Add(new GodLine { Source = () => " >>", OffsetX = 914, OffsetY = 84, Width = 34, SizePx = 16 }).Clicked = w => TimeRate(Math.Min(World.TimeSpeeds.Length - 1, World.Laws.TimeStep + 1));
            _hudPanel.Add(new GodLine { Id = "hud.score", Source = () => "Score " + Big((long)Game.Score.Total) + "   (life in your galaxies " + Big((long)Game.Score.LifeAlive) + " + harvested " + Big((long)Game.Score.Harvested) + ")   " + Big(Game.Score.Species) + " kinds alive", OffsetX = 96, OffsetY = 86, Width = 540, SizePx = 16, Dim = true });   // (the leaderboard's score: "life in your galaxy and life \"havested\"")

            // ── the menu: one button, everything else inside it ──
            var menuButton = _menuButton = Ui.Add(new GodPanel { Id = "menubutton", Anchor = TL, OffsetX = 16, OffsetY = 12, Width = 170, Height = 52 });
            var menuLabel = menuButton.Add(new GodLine { Icon = () => _menu != null && _menu.Visible ? "close" : "menu", Source = () => _menu != null && _menu.Visible ? "CLOSE" : "MENU", OffsetX = 10, OffsetY = 10, Width = 150, SizePx = 22 });
            _menu = Ui.Add(new GodPanel { Id = "menu", Title = "THE GOD'S INSTRUMENTS", Anchor = TL, OffsetX = 16, OffsetY = 72, Width = 330, Height = 10, Visible = false, SlideY = -24 });
            menuLabel.Clicked = w => { _menu.Visible = !_menu.Visible; };
            float my = 34;
            Action<string, Func<string>, Action> item = (id, label, act) => { string ic = id == "bars" ? "toolbars" : id == "elements" ? "codex" : id == "painter" ? "power" : id == "genes" ? "journal" : id == "tree" ? "codex" : id; Func<Widget> of = () => id == "journal" ? _journal : id == "codex" ? _codex : id == "wiki" ? _wiki : id == "settings" ? _settings : id == "bars" ? _bars[0] : id == "strip" ? (Widget)_hudPanel : id == "elements" ? _elements : id == "painter" ? _painter : id == "genes" ? _geneMap : id == "tree" ? _tree : _sysStats; var l = _menu.Add(new GodLine { Id = "menu." + id, Icon = () => ic, Marked = () => { var o = of(); return o != null && o.Visible; }, Source = label, OffsetX = 8, OffsetY = my, Width = 314, SizePx = 18 }); l.Clicked = w => { act(); SaveLayout(); }; l.Tip = () => { var o = of(); return (o != null && o.Visible ? "Click to close" : "Click to open") + "; drag its title bar to move it, its x closes it"; }; my += 32; };
            item("journal", () => Open(_journal) + "Journal: the miracles", () => Drawer(_journal));
            item("codex", () => Open(_codex) + "Codex: every list", () => Drawer(_codex));
            item("wiki", () => Open(_wiki) + "Wiki", () => { _wiki.Visible = !_wiki.Visible; });
            item("settings", () => Open(_settings) + "Settings", () => Drawer(_settings));
            item("bars", () => Open(_bars[0]) + "Toolbars and the hand", () => { _bars[0].Visible = !_bars[0].Visible; _hand.Visible = _bars[0].Visible; RebuildBar(); });
            item("strip", () => Open(_hudPanel) + "The strip", () => { _hudPanel.Visible = !_hudPanel.Visible; });
            item("elements", () => "Element tree: the periodic table", () => { _elements.Visible = !_elements.Visible; });
            item("nethost", () => _net == null ? "Play together: host (copies the join code)" : _net.Status, () => { LastCast = NetHost(); });
            item("netjoin", () => _net == null ? "Play together: join (the code you copied)" : "Playing together", () => { LastCast = NetJoin(); });
            item("techtree", () => "Tech tree: the greatest people's 100 branches", () => { _techPanel.Visible = !_techPanel.Visible; });
            item("genes", () => "Gene map: the last kind scanned", () => { _geneMap.Visible = !_geneMap.Visible; });
            item("tree", () => "Tree of life: this world", () => { _tree.Visible = !_tree.Visible; });
            item("painter", () => "Painter: the brushes", () => { _painter.Visible = !_painter.Visible; });
            item("stats", () => "System stats", () => { _sysStats.Visible = !_sysStats.Visible; });
            _menu.Add(new GodLine { Source = () => "Instruments level " + InstrumentLevel + (SlotsOpen < BarSlots ? ", more at stage " + (InstrumentLevel * 10) : ""), OffsetX = 8, OffsetY = my + 6, Width = 314, SizePx = 14, Dim = true });
            _menu.Add(new GodLine { Source = () => "Milestones: " + Big(Game.Milestones.AllMilestones) + " of 10,000 (stage " + Game.StageReached + ": " + Game.Milestones.StageMilestones(Game.StageReached) + " of 100)", OffsetX = 8, OffsetY = my + 50, Width = 314, SizePx = 14, Dim = true });
            { var tl = _menu.Add(new GodLine { Source = () => "Worlds you can seed: " + Game.Templates.OpenCount(Game.StageReached) + " of " + Game.Templates.All.Count + (_seedAs != null ? "; seed as " + _seedAs : ""), OffsetX = 8, OffsetY = my + 28, Width = 314, SizePx = 14, Dim = true });
              tl.Tip = () => "Click to choose the template your next world's first life is shaped for";
              tl.Clicked = w => { var open = Game.Templates.All.FindAll(t => Game.Templates.IsOpen(t, Game.StageReached)); if (open.Count == 0) return; int at = _seedAs == null ? -1 : open.FindIndex(t => t.Name == _seedAs); _seedAs = at + 1 >= open.Count ? null : open[at + 1].Name;
                  if (Life != null && _wBody != null) { var lf = Life.Get(_wBody.Id); if (lf != null) lf.SeedTemplate = _seedAs; } LastCast = _seedAs == null ? "Your next life is shaped by its spot" : "Your next life will be shaped for a " + _seedAs + " world"; }; }
            _menu.Height = my + 84;

            // ── the drawer (right): the journal, the codex or the settings, one at a time; the wiki beside it ──
            _journal = Ui.Add(new GodPanel { Id = "journal", Title = "JOURNAL: the god's miracles", Anchor = TR, OffsetX = -16, OffsetY = 116, Width = 440, Height = 760, Draggable = true, Visible = false, SlideX = 80 });
            _journal.Accepts = w => w is GodLine && ((GodLine)w).Tag.StartsWith("slot:");     // a slot dragged back to the journal goes from its bar
            _journal.Dropped = w => RemoveSlot((GodLine)w);
            _wiki = Ui.Add(new GodPanel { Id = "wiki", Title = "WIKI", Anchor = TR, OffsetX = -472, OffsetY = 116, Width = 440, Height = 12 * 28 + 44, Draggable = true, Visible = false, SlideX = 80 });
            for (int k = 0; k < 12; k++) { int kk = k; _wiki.Add(new GodLine { Source = () => WikiLine(kk), OffsetX = 6, OffsetY = 34 + k * 28, Width = 428, SizePx = 16, Dim = kk == 1 }).Clicked = w => WikiClicked(kk); }
            _wiki.Wheeled = (w, notches) => { if (_page != null) _pageFrom = Math.Max(0, _pageFrom - (int)Math.Round(notches) * 4); };
            BuildJournal(0);
            _codex = Ui.Add(new GodPanel { Id = "codex", Title = "CODEX: every list", Anchor = TR, OffsetX = -16, OffsetY = 116, Width = 440, Height = 760, Draggable = true, Visible = false, SlideX = 80 });
            _codex.Wheeled = (w, notches) => { _codexFrom = Math.Max(0, _codexFrom - (int)Math.Round(notches) * 6); BuildCodex(); };
            BuildCodex();
            _settings = Ui.Add(new GodPanel { Id = "settings", Title = "SETTINGS", Anchor = TR, OffsetX = -16, OffsetY = 116, Width = 440, Height = 40 + 19 * 32, Draggable = true, Visible = false, SlideX = 80 });

            // each drawer panel has a close mark in its corner
            foreach (var dp in new[] { _journal, _codex, _settings, _wiki }) { var d = dp; var x = d.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = d.Width - 40, OffsetY = 6, Width = 34, SizePx = 20 }); x.Clicked = w => { d.Visible = false; SaveLayout(); }; }

            // ── the hand (bottom middle, above the toolbars): the power picked, its area and strength, what the last cast did ──
            _hand = Ui.Add(new GodPanel { Id = "hand", Anchor = B, OffsetY = -16 - Bars * 52, Width = BarSlots * 104 + 12, Height = 64, Draggable = true });
            _hand.Add(new GodLine { Id = "hand.power", Source = () => PickedPower == null ? "Pick a miracle on a toolbar (drag one from the journal)" : PowerName(PickedPower) + (IsTool(PickedPower) || Game.Free ? "   free" + (Game.Free && !IsTool(PickedPower) ? " (god mode)" : "") : IsMachinePower(PickedPower) ? "   " + Big(_machineCost[PickedPower.Substring(3)]) + " power" : "   " + Big(Game.Powers.Cost(PickedPower, _area, _strength)) + " souls"), OffsetX = 10, OffsetY = 6, Width = 560, SizePx = 18 });
            _hand.Add(new GodLine { Id = "hand.cast", Source = CastLine, OffsetX = 10, OffsetY = 34, Width = 560, SizePx = 14, Dim = true });
            Action<float, Func<string>, Action, Action> knob = (x, src, less, more) =>
            {
                _hand.Add(new GodLine { Source = src, OffsetX = x, OffsetY = 18, Width = 176, SizePx = 18 });
                var a = _hand.Add(new GodLine { Source = () => " -", OffsetX = x + 178, OffsetY = 18, Width = 40, SizePx = 18 }); a.Clicked = w => less();
                var b = _hand.Add(new GodLine { Source = () => " +", OffsetX = x + 222, OffsetY = 18, Width = 40, SizePx = 18 }); b.Clicked = w => more();
            };
            Func<float, string, Func<int>, Action<int>, GodMeter> meter = (x, label, get, set) =>
            {
                var m = _hand.Add(new GodMeter { Label = label, Value = get, Set = set, Most = Powers.MaxStep, OffsetX = x, OffsetY = 18, Width = 250 });
                m.MakeSegments(); m.Wheeled = (w, n) => m.Set(Math.Max(1, Math.Min(Powers.MaxStep, m.Value() + (int)Math.Round(n))));
                return m;
            };
            meter(520, "Area", () => _area = Math.Min(_area, AreaOpen), v => _area = Math.Max(1, Math.Min(AreaOpen, v))).Open = () => AreaOpen;
            meter(790, "Strength", () => _strength = Math.Min(_strength, StrengthOpen), v => _strength = Math.Max(1, Math.Min(StrengthOpen, v))).Open = () => StrengthOpen;

            // ── the toolbars (bottom middle), stacked ──
            for (int b = 0; b < Bars; b++)
            {
                int bi = b;
                var bar = _bars[b] = Ui.Add(new GodPanel { Id = b == 0 ? "bar" : "bar" + (b + 1), Title = "", Anchor = B, OffsetX = 0, OffsetY = -16 - b * 100, Width = BarSlots * 104 + 12, Height = 92, Draggable = true });
                bar.Accepts = w => w is GodLine && (((GodLine)w).Tag.StartsWith("power:") || ((GodLine)w).Tag.StartsWith("slot:"));
                bar.Dropped = w => { var l = (GodLine)w; if (l.Tag.StartsWith("power:")) AddSlot(bi, l.Tag.Substring(6)); else if (l.Tag.StartsWith("slot:")) MoveSlot(l, bi); l.OffsetX = l.HomeX; l.OffsetY = l.HomeY; };
            }

            // ── system stats (bottom right, clear of the drawer and the toolbars): the frames a second, the processor, the card, memory and detail, each shown or not ──
            _sysStats = Ui.Add(new GodPanel { Id = "sysstats", Title = "SYSTEM STATS", Anchor = DnaAnd.Platform.Anchor.BottomRight, OffsetX = -16, OffsetY = -16, Width = 300, Height = 60, Draggable = true, Visible = false });
            _sysStats.Add(new GodBlock { Source = SysStatsText, OffsetX = 4, OffsetY = 30, SizePx = 15, MinW = 220, MaxW = 520 });
            // subtitles (Settings, Access): what is heard, written above the toolbars while the sound is on
            { var sub = Ui.Add(new GodPanel { Id = "subtitles", Anchor = B, OffsetY = -16 - Bars * 52 - 80, Width = 620, Height = 40, Visible = false });
              sub.Add(new GodLine { Source = SubtitleText, OffsetX = 10, OffsetY = 8, Width = 600, SizePx = 16, Dim = true });
              Ui.Add(new GodTicker { Tick = () => sub.Visible = DnaAnd.Platform.Settings.Get("subtitles", false) && DnaAnd.Platform.Sound.On && (_landing == null || !_landing.Visible) }); }
            AddElementTree(); AddTechPanel(); AddNet(); AddPainter(); AddGeneMap(); AddTreeOfLife(); Ui.Add(new GodTicker { Tick = ScanFirsts }); Ui.Add(new GodTicker { Tick = RunHarvests });

            // ── settings: each panel's see-through amount, and reset ──
            float sy = 34;
            foreach (var target in new GodPanel[] { _hudPanel, _journal, _bars[0] })
            {
                var t = target; string name = t.Id == "hud" ? "The strip" : t.Id == "journal" ? "The drawer" : "The toolbars";
                _settings.Add(new GodLine { Source = () => name + ": " + (int)Math.Round(t.Alpha * 100) + "% seen", OffsetX = 8, OffsetY = sy, Width = 300 });
                var less = _settings.Add(new GodLine { Source = () => " -", OffsetX = 316, OffsetY = sy, Width = 52 }); less.Clicked = w => { t.Alpha = Math.Max(0.2f, t.Alpha - 0.1f); if (t == _journal) _codex.Alpha = _settings.Alpha = t.Alpha; SaveLayout(); };
                var more = _settings.Add(new GodLine { Source = () => " +", OffsetX = 374, OffsetY = sy, Width = 52 }); more.Clicked = w => { t.Alpha = Math.Min(1f, t.Alpha + 0.1f); if (t == _journal) _codex.Alpha = _settings.Alpha = t.Alpha; SaveLayout(); };
                sy += 32;
            }
            // each one's own size, 70% to 150%
            foreach (var target in new GodPanel[] { _hudPanel, _journal, _bars[0] })
            {
                var t = target; string name = t.Id == "hud" ? "The strip" : t.Id == "journal" ? "The drawer" : "The toolbars";
                Func<GodPanel[]> group = () => t == _journal ? new[] { _journal, _codex, _wiki } : t == _bars[0] ? new[] { _bars[0], _bars[1], _bars[2], _hand } : new[] { t };
                Action<float> step = d => { foreach (var g in group()) g.SizeK = (float)Math.Round(Math.Max(0.7f, Math.Min(1.5f, t.SizeK + d)), 1); SaveLayout(); };
                _settings.Add(new GodLine { Source = () => name + ": size " + (int)Math.Round(t.SizeK * 100) + "%", OffsetX = 8, OffsetY = sy, Width = 300 });
                var less = _settings.Add(new GodLine { Source = () => " -", OffsetX = 316, OffsetY = sy, Width = 52 }); less.Clicked = w => step(-0.1f);
                var more = _settings.Add(new GodLine { Source = () => " +", OffsetX = 374, OffsetY = sy, Width = 52 }); more.Clicked = w => step(0.1f);
                sy += 32;
            }

            // the whole screen's size
            _settings.Add(new GodLine { Source = () => "Size of the screen: " + (int)Math.Round(GodLook.UserScale * 100) + "%", OffsetX = 8, OffsetY = sy, Width = 300 });
            { var less = _settings.Add(new GodLine { Source = () => " -", OffsetX = 316, OffsetY = sy, Width = 52 }); less.Clicked = w => { GodLook.UserScale = Math.Max(0.8f, GodLook.UserScale - 0.1f); SaveLayout(); };
              var more = _settings.Add(new GodLine { Source = () => " +", OffsetX = 374, OffsetY = sy, Width = 52 }); more.Clicked = w => { GodLook.UserScale = Math.Min(1.5f, GodLook.UserScale + 0.1f); SaveLayout(); }; }
            sy += 32;

            // ── the view's readouts, each in its own place, none over another ──
            OwnTexts = false;
            var places = new Dictionary<string, object[]> { { "tour", new object[] { BL, 16f, -16f } }, { "making", new object[] { T, 0f, 140f } }, { "note", new object[] { BL, 16f, -150f } },
                { "picked", new object[] { DnaAnd.Platform.Anchor.Left, 16f, 0f } }, { "scale", new object[] { DnaAnd.Platform.Anchor.TopRight, -16f, 12f } }, { "stats", new object[] { BL, 16f, -360f } }, { "where", new object[] { TL, 16f, 600f } } };
            foreach (var ro in Readouts)
            {
                object[] at; if (!places.TryGetValue(ro.Id, out at)) at = new object[] { BL, 16f, -200f };
                var rp = AddReadout(ro.Id, (ro.Title ?? ro.Id).ToUpperInvariant(), ro.Text, (DnaAnd.Platform.Anchor)at[0], (float)at[1], (float)at[2]);
                if (ro.Id == "stats" || ro.Id == "where") rp.Visible = false;   // (stats behind the menu; where is in the strip)
            }

            // a layout template from the content (content/game/layouts.dnat), the next one each click
            _settings.Add(new GodLine { Source = () => "Layout: " + (_layoutName ?? "your own") + "   (click: the next template)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => NextLayout();
            sy += 32;
            _settings.Add(new GodLine { Source = () => "Toolbar set: " + (_barSetName ?? "your own") + "   (click: the next set)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => NextBarSet();
            sy += 32;
            _settings.Add(new GodLine { Source = () => "System stats: " + (_sysStats.Visible ? "shown" : "hidden") + "   (click)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => { _sysStats.Visible = !_sysStats.Visible; SaveLayout(); };
            sy += 32;
            for (int k = 0; k < StatKinds.Length; k++)
            {
                int kk = k;
                _settings.Add(new GodLine { Source = () => "      " + StatKinds[kk] + ": " + (_statOn[kk] ? "on" : "off"), OffsetX = 8, OffsetY = sy, Width = 424, Dim = !_sysStats.Visible }).Clicked = w => { _statOn[kk] = !_statOn[kk]; SaveLayout(); };
                sy += 32;
            }
            _settings.Add(new GodLine { Source = () => _rebind >= 0 ? "Press the key for slot " + (_rebind + 1) + " of " + _barKeys.Length + "   (Esc: stop)" : "Toolbar keys: " + KeyNames() + "   (click to rebind)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => { _rebind = 0; };
            sy += 32;
            // ── graphics and controls: the engine's own switches (the same as the window's menus) ──
            Action<string, string, bool, string> flip = (key, label, def, why) => { _settings.Add(new GodLine { Source = () => label + ": " + (DnaAnd.Platform.Settings.Get(key, def) ? "on" : "off") + "   (" + why + ")", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => { DnaAnd.Platform.Settings.Set(key, !DnaAnd.Platform.Settings.Get(key, def)); MenuChanged = true; }; sy += 32; };
            flip("always-day", "Graphics, always day", true, "click: no night on the worlds");
            flip("show-waypoints", "Graphics, waypoints", true, "click: the bookmarks' marks in the sky");
            _settings.Add(new GodLine { Source = () => "Graphics, card use: " + (int)Math.Round(DnaAnd.Platform.Window.GpuUse * 100) + "%   (how hard the graphics card works)", OffsetX = 8, OffsetY = sy, Width = 300 });
            { Action<int> gpu = d => { int v = Math.Max(10, Math.Min(90, (int)Math.Round(DnaAnd.Platform.Window.GpuUse * 100) + d)); DnaAnd.Platform.Window.GpuUse = v / 100.0; DnaAnd.Platform.Settings.Set("gpu-use", v); };
              _settings.Add(new GodLine { Source = () => " -", OffsetX = 316, OffsetY = sy, Width = 52 }).Clicked = w => gpu(-10);
              _settings.Add(new GodLine { Source = () => " +", OffsetX = 374, OffsetY = sy, Width = 52 }).Clicked = w => gpu(10); }
            sy += 32;
            { Func<int> at = () => { var p = DnaAnd.Platform.Window.ScalePercents; int pc = (int)Math.Round(DnaAnd.Platform.Window.ChosenScale * 100), best = 0; for (int i = 1; i < p.Length; i++) if (Math.Abs(p[i] - pc) < Math.Abs(p[best] - pc)) best = i; return best; };
              _settings.Add(new GodLine { Source = () => "Graphics, render scale: " + (int)Math.Round(DnaAnd.Platform.Window.ChosenScale * 100) + "%   (lower: faster; higher: sharper)", OffsetX = 8, OffsetY = sy, Width = 300 });
              _settings.Add(new GodLine { Source = () => " -", OffsetX = 316, OffsetY = sy, Width = 52 }).Clicked = w => { int i = at(); if (i > 0) DnaAnd.Platform.Window.Ask(DnaAnd.Platform.Window.CmdScaleBase + i - 1); };
              _settings.Add(new GodLine { Source = () => " +", OffsetX = 374, OffsetY = sy, Width = 52 }).Clicked = w => { int i = at(); if (i < DnaAnd.Platform.Window.ScalePercents.Length - 1) DnaAnd.Platform.Window.Ask(DnaAnd.Platform.Window.CmdScaleBase + i + 1); };
              sy += 32; }
            _settings.Add(new GodLine { Source = () => "Graphics, full screen: " + (DnaAnd.Platform.Window.IsFullScreen ? "on" : "off") + "   (click)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => DnaAnd.Platform.Window.Ask(DnaAnd.Platform.Window.CmdFullScreen);
            sy += 32;
            _settings.Add(new GodLine { Source = () => "Accessibility, colours: " + new[] { "normal (cyan)", "high contrast (yellow)", "blue (for red-green colour blindness)" }[GodLook.ColourMode] + "   (click: the next)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => DnaAnd.Platform.Settings.Set("colour-mode", (GodLook.ColourMode + 1) % 3);
            sy += 32;
            flip("subtitles", "Accessibility, subtitles", false, "click: what the sound is, written above the toolbars");
            flip("reduced-motion", "Accessibility, reduced motion", false, "click: panels open in place, nothing slides in");
            _settings.Add(new GodLine { Source = () => "Accessibility, text size: the Screen tab's Size of the screen (80 to 150%)", OffsetX = 8, OffsetY = sy, Width = 424, Dim = true });
            sy += 32;
            flip("invert-left-right", "Controls, invert left-right drag", false, "click");
            flip("invert-up-down", "Controls, invert up-down drag", false, "click");
            _settings.Add(new GodLine { Source = () => "Controls, drag speed: " + DnaAnd.Platform.Window.DragSpeed + " of 10", OffsetX = 8, OffsetY = sy, Width = 300 });
            _settings.Add(new GodLine { Source = () => " -", OffsetX = 316, OffsetY = sy, Width = 52 }).Clicked = w => DnaAnd.Platform.Settings.Set("drag-speed", Math.Max(1, DnaAnd.Platform.Window.DragSpeed - 1));
            _settings.Add(new GodLine { Source = () => " +", OffsetX = 374, OffsetY = sy, Width = 52 }).Clicked = w => DnaAnd.Platform.Settings.Set("drag-speed", Math.Min(10, DnaAnd.Platform.Window.DragSpeed + 1));
            sy += 32;
            _settings.Add(new GodLine { Source = () => "Online: not yet (scores are kept on this computer: the landing page's Leaderboard)", OffsetX = 8, OffsetY = sy, Width = 424, Dim = true });
            sy += 32;
            _settings.Add(new GodLine { Source = () => "Edge pan: " + (DnaAnd.Platform.Settings.Get("edge-pan", true) ? "on" : "off") + "   (click: the mouse at the screen's edge moves the view)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => DnaAnd.Platform.Settings.Set("edge-pan", !DnaAnd.Platform.Settings.Get("edge-pan", true));
            sy += 32;
            _settings.Add(new GodLine { Source = () => "Sound: " + (DnaAnd.Platform.Sound.On ? "on" : "off") + "   (click, or N: the universe and its life sing)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => DnaAnd.Platform.Sound.Toggle();
            sy += 32;
            _settings.Add(new GodLine { Source = () => "Milestone banners: " + (_milestoneBanners ? "on" : "off") + "   (click)", OffsetX = 8, OffsetY = sy, Width = 424 }).Clicked = w => { _milestoneBanners = !_milestoneBanners; SaveLayout(); };
            sy += 32;
            _settings.Height = Math.Max(_settings.Height, sy + 32 + 40);   // (tall enough for every line)
            var reset = _settings.Add(new GodLine { Source = () => "Reset the layout (every panel back where it began)", OffsetX = 8, OffsetY = sy, Width = 424 });
            var homes = _homes; foreach (var w in new Widget[] { _hudPanel, _journal, _wiki, _settings, _codex, _hand }) homes[w] = new[] { w.OffsetX, w.OffsetY }; foreach (var w in _bars) homes[w] = new[] { w.OffsetX, w.OffsetY };
            reset.Clicked = w => { foreach (var kv in homes) { ((GodPanel)kv.Key).SetBase(kv.Value[0], kv.Value[1]); ((GodPanel)kv.Key).SizeK = 1; kv.Key.Alpha = 1; } SaveLayout(); };
            SettingsTabs();
            OrganisePanels();
            LoadLayout();
            if (ShowGod) Ui.Add(new GodTicker { Tick = DirectShow });
            if (ShowGod) { Game.GodMode(); _barSlots[0].Clear(); foreach (var pw in new[] { "lightning", "reap", "bloom", "plague", "fire", "cure", "fertility", "blight" }) if (Game.Powers.Get(pw) != null || IsTool(pw)) _barSlots[0].Add(pw); }
            BuildJournal(0);                                                   // (again, with the layout's filter)
            RebuildBar();
            foreach (var bar in _bars) bar.Moved = SaveLayout;
            // the world's events come on the world's thread: they only ask, and the screen rebuilds on its own thread before it lays out
            // (rebuilt from the world's thread, a panel's list changed while it was being drawn: "Collection was modified")
            World.Events.Hear("player.sided", e => { _rebuildJournal = true; });
            int seenStage = Game.StageReached; World.Events.Hear("stage.reached", e => { if (Game.StageReached / 10 != seenStage / 10) { seenStage = Game.StageReached; _rebuildBars = true; } });
            Ui.Add(new GodTicker { Tick = () => { if (_rebuildBars) { _rebuildBars = false; RebuildBar(); _rebuildJournal = true; } if (_rebuildJournal) { _rebuildJournal = false; BuildJournal(_journalFrom); } } });
            AddSideChoice();
            // the 99 milestones reached by what life does: each new kind counts in every family whose trait it shows strongly (a new kind,
            // a body part, a sense, an ability, a way of moving, eating, breathing and skin, a defence, a behaviour, a new place), each family
            // stepping one milestone a time; a small notice in the hand, the headline keeps its banner
            World.Events.Hear("species.new", e =>
            {
                if (e.Args.Length < 2) return; var life = Life != null ? Life.Get(e.Args[0].Id) : null; if (life == null) return;
                DnaAnd.Sim.Species sp; if (!life.All.TryGetValue((int)e.Args[1].L, out sp)) return; var g = sp.G;
                bool[] shows = { true, g.Segs > 0.5f || g.Neck > 0.5f || g.Tail > 0.5f, g.Eyes > 0.5f, g.Size > 2f || g.Head > 0.5f, g.Speed > 0.5f || g.Legs > 0.5f || g.Fins > 0.5f || g.Wings > 0.5f,
                                 g.Hunt > 0.5f || g.Graze > 0.5f || g.Photo > 0.5f, g.Coat > 0.5f || g.Armour > 0.5f, g.Toxin > 0.5f || g.Defence > 0.5f, g.Upright > 0.5f || sp.Spoke >= 0, life.RegionsWithLife() > _placesSeen };
                if (shows[9]) _placesSeen = life.RegionsWithLife();
                int st = Math.Max(1, Game.StageReached); var list = Game.Milestones.Generate(st);
                for (int f = 0; f < 10; f++)
                {
                    if (!shows[f]) continue; int key = st * 100 + f, have; Game.Milestones.Steps.TryGetValue(key, out have);
                    int most = f == 9 ? 9 : 10; if (have >= most) continue; Game.Milestones.Steps[key] = have + 1;
                    string m = list[f * 10 + have]; _milestoneNote = "Milestone: " + m;
                }
                if (_milestoneNote != null) { LastCast = _milestoneNote; _milestoneNote = null; }
            });
            // a headline milestone reached: a banner across the top for a few seconds (the screen tidying itself, not a game clock); can be turned off
            _banner = Ui.Add(new GodPanel { Id = "banner", Title = "MILESTONE", Anchor = T, OffsetY = 140, Width = 760, Height = 70, Visible = false });
            _banner.Add(new GodLine { Source = () => _bannerText ?? "", OffsetX = 12, OffsetY = 34, Width = 736, SizePx = 20 });
            Game.Milestones.HeadlineReached += (st, h) => { _bannerText = "Stage " + st + ": " + h; _bannerAsk = true; };
            Ui.Add(new GodTicker { Tick = () =>
            {
                if (_bannerAsk)                                                   // a headline: time drops to 1x while it is shown ("Drops to 1x ... Can be turned off")
                {
                    _bannerAsk = false; _bannerAt = DateTime.UtcNow; _banner.Visible = _milestoneBanners;
                    if (_milestoneBanners && !ShowGod) { _rateBefore = World.Laws.TimeStep; TimeRate(1); }
                    // the short cinematic: the HUD steps aside so the world fills the screen under the banner, and comes back after
                    if (_milestoneBanners) { _cineHidden.Clear(); foreach (var pnl in new GodPanel[] { _hudPanel, _hand, _menu, _journal, _codex, _sysStats }) if (pnl != null && pnl.Visible) { pnl.Visible = false; _cineHidden.Add(pnl); } }
                }
                if (_banner.Visible && (DateTime.UtcNow - _bannerAt).TotalSeconds > 8)
                {
                    foreach (var pnl in _cineHidden) pnl.Visible = true; _cineHidden.Clear();   // (the HUD back after the cinematic)
                    _banner.Visible = false;                                          // then the speed jumps: one step faster than before ("Automatic speed jumps at headline milestones only")
                    if (_rateBefore >= 0) { TimeRate(Math.Min(World.TimeSpeeds.Length - 1, Math.Max(1, _rateBefore) + 1)); _rateBefore = -1; }
                }
            } });
            _hudPanel.Moved = _journal.Moved = _wiki.Moved = _codex.Moved = _settings.Moved = _hand.Moved = SaveLayout;
            AddFront();
        }

        private readonly List<GodPanel> _cineHidden = new List<GodPanel>();
        private GodPanel _menu, _hand, _menuButton, _sysStats, _banner;
        private int _rateBefore = -1;
        private int _pausedFrom;
        private string TimeWords()
        {
            int k = World.Laws.TimeStep; if (k == 0) return "paused";
            double ys = World.TimeSpeeds[Math.Min(k, World.TimeSpeeds.Length - 1)];            // years a second
            double sec = ys * 31557600;
            return sec < 120 ? Math.Round(sec) + " s a second" : sec < 7200 ? Math.Round(sec / 60) + " min a second" : sec < 172800 ? Math.Round(sec / 3600) + " h a second" : ys < 1 ? Math.Round(sec / 86400) + " days a second" : Big(ys) + " years a second";
        }
        private void TimeRate(int step) { World.Commands.Add(new DnaAnd.Core.Command { Tick = World.Tick, Player = 1, Seq = ++_seq, Kind = "time.rate", Args = new[] { DnaAnd.Core.WorldValue.Of((long)step) } }); }
        private int _placesSeen; private string _milestoneNote;
        private volatile string _bannerText; private volatile bool _bannerAsk; private DateTime _bannerAt; private bool _milestoneBanners = true;
        // the side choice (the creator: "option 1, wehn ever one side is left after both being in play u get the option as a god to choose
        // which side u want to stick with"): once life and the machines have both been in a galaxy and the machines come to hold most of it,
        // the god is asked, once, which side to stay with; heard on the world's thread, shown on the screen's
        private GodPanel _sideAsk; private volatile bool _askSide; private bool _bothSeen, _sideAsked;
        private void AddSideChoice()
        {
            _sideAsk = Ui.Add(new GodPanel { Id = "side", Title = "THE MACHINES HOLD YOUR GALAXY", Anchor = DnaAnd.Platform.Anchor.Centre, Width = 560, Height = 170, Visible = false });
            _sideAsk.Add(new GodLine { Source = () => "Life and the machines were both here; now the machines hold most of it. Which side do you stay with?", OffsetX = 10, OffsetY = 36, Width = 540, SizePx = 15, Dim = true });
            _sideAsk.Add(new GodLine { Icon = () => "life-nudges", Source = () => "Stay with life (souls from its deaths)", OffsetX = 10, OffsetY = 70, Width = 540, SizePx = 18 }).Clicked = w => ChooseSide(0);
            _sideAsk.Add(new GodLine { Icon = () => "power", Source = () => "Side with the machines (power from their stars)", OffsetX = 10, OffsetY = 104, Width = 540, SizePx = 18 }).Clicked = w => ChooseSide(1);
            World.Events.Hear("imbalance", e => { double share = e.Args.Length > 1 ? e.Args[1].D : 0; if (share > 0 && share < 1) _bothSeen = true; if (_bothSeen && share >= 0.75 && !_sideAsked && Game.Side == 0) { _sideAsked = true; _askSide = true; } });
            Ui.Add(new GodTicker { Tick = () => { if (_askSide) { _askSide = false; _sideAsk.Visible = true; } } });
        }
        /// <summary>This computer's god in a shared world (1 when playing alone or hosting).</summary>
        private int MyGod { get { return _net != null && _net.Me > 0 ? _net.Me : 1; } }
        /// <summary>Each god's side as they chose it (player number -> 0 life, 1 the machines), heard from the player.side commands.</summary>
        private readonly Dictionary<int, int> GodSides = new Dictionary<int, int>();
        /// <summary>The header's line for a shared world: how many gods, which one you are, and how many have sided with the machines.</summary>
        private string GodsHere()
        {
            int n = _net.Cursors.Count + 1, machines = 0; foreach (var kv in GodSides) if (kv.Value == 1) machines++;
            return "Gods here " + n + " (you are god " + MyGod + ")" + (machines > 0 ? ", " + machines + " with the machines" : "");
        }
        private void ChooseSide(int side)
        {
            var c = new DnaAnd.Core.Command { Tick = World.Tick, Player = MyGod, Seq = ++_seq, Kind = "player.side", Args = new[] { DnaAnd.Core.WorldValue.Of((long)MyGod), DnaAnd.Core.WorldValue.Of((long)side) } };
            World.Commands.Add(c); if (DnaAnd.Game.GameState.Shared != null) DnaAnd.Game.GameState.Shared(c);   // (each god of a shared world chooses their own side, and the others hear it)
            _sideAsk.Visible = false; LastCast = side == 1 ? "you side with the machines" : "you stay with life";
        }
        /// <summary>The first toolbar's keys, slot by slot: 1 to 0, then - and = (rebindable: the "keys" line of layout.txt, virtual-key codes).</summary>
        private readonly int[] _barKeys = { '1', '2', '3', '4', '5', '6', '7', '8', '9', '0', 0xBD, 0xBB };
        /// <summary>A key on the first toolbar's slots picks (or, pressed again, puts down) that slot's miracle; true when one was taken.</summary>
        partial void GameKeys(DnaAnd.Platform.Input input, ref bool handled) { _netMx = input.MouseX; _netMy = input.MouseY; if (_bars[0] != null && (_landing == null || !_landing.Visible) && BarKeys(input)) handled = true; }   // (the view's own keys wait: with Shift the numbers stay the bookmarks')
        private int _rebind = -1;                                               // the slot being rebound (Settings), or -1
        private string KeyNames() { var o = new List<string>(); foreach (int k in _barKeys) o.Add(k == 0 ? "-" : k == 0xBD ? "-" : k == 0xBB ? "=" : k >= 0x70 && k <= 0x87 ? "F" + (k - 0x6F) : ((char)k).ToString()); return string.Join(" ", o.ToArray()); }
        internal bool BarKeys(DnaAnd.Platform.Input input)
        {
            if (_rebind >= 0)                                                     // rebinding: the next key pressed is this slot's, then the next slot's
            {
                if (input.WasPressed(0x1B)) { _rebind = -1; SaveLayout(); return true; }
                for (int k = 8; k < 256; k++) if (k != 0x10 && k != 0x11 && k != 0x12 && input.WasPressed(k)) { _barKeys[_rebind++] = k; if (_rebind >= _barKeys.Length) { _rebind = -1; SaveLayout(); } return true; }
                return true;
            }
            if (input.WasPressed(0x70) && Array.IndexOf(_barKeys, 0x70) < 0) { _wiki.Visible = !_wiki.Visible; SaveLayout(); return true; }   // F1: the wiki, open or closed (unless F1 is bound to a slot)
            if (input.IsDown(0x10) || input.IsDown(0x11) || input.IsDown(0x12)) return false;            // (with Shift, Ctrl or Alt the keys are the view's)
            for (int i = 0; i < _barKeys.Length && i < BarSlots; i++)
            {
                if (_barKeys[i] == 0 || !input.WasPressed(_barKeys[i])) continue;
                if (i >= SlotsOpen || i >= _barSlots[0].Count) return true;                              // (a locked or empty slot: the key is still the bar's)
                string pid = _barSlots[0][i]; PickedPower = PickedPower == pid ? null : pid; RebuildBarLit(); return true;
            }
            return false;
        }
        // the strip's time: on a world with life, how long its life has lived (the world keeps its own time); else the universe's clock
        private string YearsWords()
        {
            var life = Life != null && _wBody != null && _planet >= 0 ? Life.Get(_wBody.Id) : null;
            if (life != null && life.Sparks > 0) return Big(life.Years) + " years of life" + DateWords();
            return Big(World.Years) + " years" + DateWords();
        }
        // the date on the world you are at, by its own calendar: its day of its own year (its days as long as it turns, its year as
        // long as it goes round its star), the year since time began there, and the season (by the north)
        private string DateWords()
        {
            var w = _wWorld; if (w == null || w.Spec == null || _planet < 0 || w.Spec.DayHours <= 0 || w.Spec.YearDays <= 0) return "";
            double earthDays = World.YearsToDraw * 365.25, yearsThere = earthDays / w.Spec.YearDays;
            if (double.IsNaN(yearsThere) || double.IsInfinity(yearsThere) || yearsThere > 1e15) return "";
            double daysAYear = w.Spec.YearDays * 24 / w.Spec.DayHours, f = yearsThere - Math.Floor(yearsThere);
            string[] seasons = { "spring", "summer", "autumn", "winter" };
            string season = Math.Abs(w.Spec.TiltDeg) < 3 ? "no seasons" : seasons[Math.Min(3, (int)(f * 4))];
            return "  ·  day " + Big((long)(f * daysAYear) + 1) + " of " + Big((long)Math.Max(1, Math.Round(daysAYear))) + ", year " + Big((long)Math.Floor(yearsThere) + 1) + " (" + season + ")";
        }
        private volatile bool _rebuildBars, _rebuildJournal;
        // the system stats, each kind shown or not (Settings, kept in the layout)
        private static readonly string[] StatKinds = { "FPS", "CPU", "GPU", "Memory and card", "CPU by part" };
        private readonly bool[] _statOn = { true, true, true, false, false };
        private string SysStatsText()
        {
            var o = new List<string>();
            if (_statOn[0]) o.Add(DnaAnd.Platform.Window.Fps.ToString("0") + " FPS" + (DnaAnd.Platform.Window.Fps > 0 ? ", " + (1000 / DnaAnd.Platform.Window.Fps).ToString("0.0") + " ms a frame" : ""));
            foreach (var l in DnaAnd.Platform.Stats.Lines)
            {
                bool part = l.StartsWith("CPU by") || l.StartsWith("CPU parts"), cpu = !part && l.StartsWith("CPU "), gpu = l.StartsWith("GPU ");
                if ((cpu && _statOn[1]) || (gpu && _statOn[2]) || (part && _statOn[4]) || (!cpu && !gpu && !part && _statOn[3])) o.Add(l);
            }
            return string.Join(((char)10).ToString(), o.ToArray());
        }
        private readonly Dictionary<Widget, float[]> _homes = new Dictionary<Widget, float[]>();
        private string _layoutName; private int _layoutAt = -1;
        private string _barSetName; private int _barSetAt = -1;
        // the next toolbar set from the content: the first toolbar filled with its powers that are open now, in its order
        private void NextBarSet()
        {
            var all = new List<DnaAnd.Core.ContentEntry>(_content.OfKind("layouts.dnat", "bar-set")); if (all.Count == 0) return;
            _barSetAt = (_barSetAt + 1) % all.Count; var e = all[_barSetAt]; _barSetName = e.Name;
            _barSlots[0].Clear();
            foreach (var raw in e.Get("powers", "").Split(','))
            {
                string id = raw.Trim(); if (id.Length == 0 || _barSlots[0].Count >= SlotsOpen || _barSlots[0].Contains(id)) continue;
                var p = Game.Powers.Get(id); if (IsTool(id) || (p != null && p.UnlocksAtStage <= Game.StageReached)) _barSlots[0].Add(id);
            }
            if (PickedPower != null && !_barSlots[0].Contains(PickedPower) && !_barSlots[1].Contains(PickedPower) && !_barSlots[2].Contains(PickedPower)) PickedPower = null;
            RebuildBar(); SaveLayout();
        }
        // the next layout template: every panel home, then the template's sizes, how much is seen and what is hidden
        private void NextLayout()
        {
            var all = new List<DnaAnd.Core.ContentEntry>(_content.OfKind("layouts.dnat", "layout")); if (all.Count == 0) return;
            _layoutAt = (_layoutAt + 1) % all.Count; var e = all[_layoutAt]; _layoutName = e.Name;
            var ci = System.Globalization.CultureInfo.InvariantCulture;
            foreach (var kv in _homes) { var gp = (GodPanel)kv.Key; gp.SetBase(kv.Value[0], kv.Value[1]); gp.SizeK = 1; gp.Alpha = 1; }
            var groups = new Dictionary<string, GodPanel[]> { { "strip", new[] { _hudPanel } }, { "drawer", new[] { _journal, _codex, _wiki, _settings } }, { "bars", new[] { _bars[0], _bars[1], _bars[2], _hand } } };
            foreach (var g in groups)
            {
                float v;
                if (float.TryParse(e.Get("size-" + g.Key, "1"), System.Globalization.NumberStyles.Float, ci, out v)) foreach (var p in g.Value) p.SizeK = Math.Max(0.7f, Math.Min(1.5f, v));
                if (float.TryParse(e.Get("seen-" + g.Key, "1"), System.Globalization.NumberStyles.Float, ci, out v)) foreach (var p in g.Value) p.Alpha = Math.Max(0.2f, Math.Min(1f, v));
            }
            var hide = new List<string>(e.Get("hide", "").Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries));
            _hudPanel.Visible = !hide.Contains("strip");
            if (hide.Contains("bars")) { _bars[0].Visible = false; _hand.Visible = false; } else if (!_bars[0].Visible) { _bars[0].Visible = true; _hand.Visible = true; }
            RebuildBar(); SaveLayout();
        }
        private static string Open(Widget w) { return ""; }   // (an open item is marked by its cyan bar, not by text)
        // the strip's where: the window title's place alone (no app name, no clock, no help after it)
        private string PlaceLine() { string t = Title ?? ""; int a = t.IndexOf(" · "); if (a >= 0 && t.StartsWith("DNA-AND")) t = t.Substring(a + 3); int b = t.IndexOf(" · "); return b >= 0 ? t.Substring(0, b) : t; }
        private string StageName() { var s = Game.Milestones.StageInfo(Game.StageReached); return s != null ? ": " + s.Name : ""; }
        // the drawer holds one panel at a time: opening one closes the others
        private void Drawer(GodPanel p)
        {
            bool open = !p.Visible;
            foreach (var d in new[] { _journal, _codex, _settings }) d.Visible = false;
            p.Visible = open;
        }

        // the journal's page: groups in content order, a page of powers at a time, turned by the wheel over it
        private int _journalFrom;
        private bool _showLocked = true;                                       // the journal's filter: powers not yet open shown (dim) or hidden
        private void BuildJournal(int from)
        {
            foreach (var c in new List<Widget>(_journal.Children)) if (!(c is GodLine && ((GodLine)c).Tag == "close")) _journal.Remove(c);
            _journalFrom = Math.Max(0, Math.Min(from, Math.Max(0, Game.Powers.All.Count - 1)));
            float y = 34; string group = null; int shown = 0;
            var filter = _journal.Add(new GodLine { Source = () => "Miracles not yet open: " + (_showLocked ? "shown" : "hidden"), OffsetX = 6, OffsetY = y, Width = 408, SizePx = 16 });
            filter.Clicked = w => { _showLocked = !_showLocked; BuildJournal(0); SaveLayout(); }; y += 26;
            if (_journalFrom == 0)
            {
                _journal.Add(new GodLine { Source = () => "Hand tools", OffsetX = 6, OffsetY = y, Width = 408, SizePx = 16, Dim = true }); y += 24;
                foreach (var t in HandTools) { var tl = t; var line = _journal.Add(new GodLine { Id = "journal." + tl[0], Tag = "power:" + tl[0], Icon = () => "reap", Source = () => tl[1] + "  free", OffsetX = 14, OffsetY = y, Width = 396, Draggable = true, Snaps = true }); line.HomeX = line.OffsetX; line.HomeY = line.OffsetY; line.Clicked = w => ShowWiki(tl[0]); y += 26; }
            }
            if (_journalFrom == 0 && Game.Side == 1)
            {
                _journal.Add(new GodLine { Source = () => "Machine god miracles (paid in power from their stars)", OffsetX = 6, OffsetY = y, Width = 408, SizePx = 16, Dim = true }); y += 24;
                foreach (var e in _content.OfKind("machine-powers.dnat", "machine-power"))
                {
                    if (!_machineCost.ContainsKey(e.Id) || y > _journal.Height / 2) continue;
                    string mid = "mp." + e.Id; var ml = _journal.Add(new GodLine { Id = "journal." + mid, Tag = "power:" + mid, Icon = () => IconOf(mid), Source = () => PowerName(mid) + "  " + Big(_machineCost[mid.Substring(3)]), OffsetX = 14, OffsetY = y, Width = 396, Draggable = true, Snaps = true });
                    ml.HomeX = ml.OffsetX; ml.HomeY = ml.OffsetY; y += 26;
                }
            }
            for (int i = _journalFrom; i < Game.Powers.All.Count && y < _journal.Height - 30; i++)
            {
                var p = Game.Powers.All[i]; string g = GroupOf(p.Id);
                if (g != group) { group = g; string gg = g; _journal.Add(new GodLine { Icon = () => GroupIcon(gg), Source = () => gg, OffsetX = 6, OffsetY = y, Width = 408, SizePx = 16, Dim = true }); y += 24; }
                var pid = p.Id; bool open = p.UnlocksAtStage <= Game.StageReached;
                if (!open && !_showLocked) continue;
                var line = _journal.Add(new GodLine { Id = "journal." + pid, Tag = "power:" + pid, Icon = () => IconOf(pid), Source = () => PowerName(pid) + "  " + Big(Game.Powers.Cost(pid, _area, _strength)) + " souls" + (Game.Powers.Get(pid).UnlocksAtStage > Game.StageReached ? "  (stage " + Game.Powers.Get(pid).UnlocksAtStage + ")" : ""), OffsetX = 14, OffsetY = y, Width = 396, Dim = !open, Draggable = true, Snaps = true });
                line.HomeX = line.OffsetX; line.HomeY = line.OffsetY; line.Clicked = w => ShowWiki(pid); y += 26; shown++;
            }
            _journal.Add(new GodLine { Source = () => "wheel: more  (" + (_journalFrom + 1) + " of " + Game.Powers.All.Count + ")", OffsetX = 6, OffsetY = _journal.Height - 28, Width = 408, SizePx = 14, Dim = true });
            _journal.Wheeled = (w, notches) => BuildJournal(_journalFrom - (int)Math.Round(notches) * 6);
        }

        private void AddSlot(int b, string power)
        {
            if ((Game.Powers.Get(power) == null && !IsTool(power) && !IsMachinePower(power)) || !BarOpen(b) || _barSlots[b].Contains(power) || _barSlots[b].Count >= SlotsOpen) return;
            _barSlots[b].Add(power); RebuildBar(); SaveLayout();
        }
        // a slot's tag is slot:<bar>:<power>
        private void RemoveSlot(GodLine slot)
        {
            var f = slot.Tag.Split(':'); int b = int.Parse(f[1]); string power = f[2];
            _barSlots[b].Remove(power); if (PickedPower == power) PickedPower = null; RebuildBar(); SaveLayout();
        }
        private void MoveSlot(GodLine slot, int to)
        {
            var f = slot.Tag.Split(':'); int from = int.Parse(f[1]); string power = f[2];
            if (from == to || !BarOpen(to) || _barSlots[to].Contains(power) || _barSlots[to].Count >= SlotsOpen) return;
            _barSlots[from].Remove(power); _barSlots[to].Add(power); RebuildBar(); SaveLayout();
        }
        private void RebuildBar()
        {
            for (int b = 0; b < Bars; b++)
            {
                var bar = _bars[b];
                foreach (var c in new List<Widget>(bar.Children)) bar.Remove(c);
                if (b > 0) bar.Visible = _bars[0].Visible && BarOpen(b);
                if (_hand != null) _hand.SetBase(0, -16 - OpenBars() * 100);   // (the hand sits just above the open toolbars)
                for (int i = 0; i < BarSlots; i++)
                {
                    float x = 6 + i * 104;
                    if (i >= SlotsOpen) { int at = (i - 2) * 10; bar.Add(new GodLine { Tile = true, Icon = () => "lock", Source = () => "stage " + at, OffsetX = x, OffsetY = 6, Width = 100, SizePx = 72, Dim = true }); continue; }
                    if (i >= _barSlots[b].Count) { bar.Add(new GodLine { Tile = true, Source = () => "", OffsetX = x, OffsetY = 6, Width = 100, SizePx = 72, Dim = true }); continue; }
                    string pid = _barSlots[b][i];
                    var sl = bar.Add(new GodLine { Id = "slot." + b + "." + pid, Tag = "slot:" + b + ":" + pid, Source = () => PowerName(pid), Icon = () => IconOf(pid), Tile = true, OffsetX = x, OffsetY = 6, Width = 100, SizePx = 72, Draggable = true, Snaps = true });
                    sl.HomeX = sl.OffsetX; sl.HomeY = sl.OffsetY;
                    sl.Clicked = w => { PickedPower = PickedPower == pid ? null : pid; RebuildBarLit(); };
                }
            }
            RebuildBarLit();
        }
        private void RebuildBarLit() { foreach (var bar in _bars) foreach (var c in bar.Children) { var l = c as GodLine; if (l != null) l.Lit = PickedPower != null && l.Tag.StartsWith("slot:") && l.Tag.EndsWith(":" + PickedPower); } }

        // the god's hand tools, beside the powers: free, always open
        private static readonly string[][] HandTools = { new[] { "reap", "Reap by hand" } };
        private static bool IsTool(string id) { foreach (var t in HandTools) if (t[0] == id) return true; return false; }
        private bool IsMachinePower(string id) { return id != null && id.StartsWith("mp.") && _machineCost.ContainsKey(id.Substring(3)); }
        private long _seq;
        private int _area = 1, _strength = 2;                                 // the picked power's area and strength, 1 to 10 (set in the HUD)
        /// <summary>The last thing the god's hand did, or why it could not (shown in the HUD).</summary>
        public string LastCast { get { return _lastCast; } private set { _lastCast = value; _lastCastAt = DateTime.UtcNow; } }
        private string _lastCast; private DateTime _lastCastAt;
        // the line under the picked power: what the last cast did, for a few seconds (the screen tidying itself, not a game clock)
        private string CastLine() { return _lastCast != null && (DateTime.UtcNow - _lastCastAt).TotalSeconds < 6 ? _lastCast : ""; }

        /// <summary>The god's hand on the ground of the world you are at, at a unit direction from its centre: the power picked on the
        /// toolbar, cast there. Lightning and the spark of life start life (the first spark free); every other power is checked, paid
        /// and handed to the world (power.cast), its life nudges acting at that spot.</summary>
        partial void GroundClicked(double x, double y, double z) { CastAt(x, y, z); }   // (the left click on the ground the widgets did not take)

        public void CastAt(double x, double y, double z)
        {
            if (PickedPower == null) { LastCast = "pick a miracle on the toolbar first"; return; }
            if (_wBody == null || _planet < 0) { LastCast = "you are not at a world"; return; }
            _area = Math.Max(1, Math.Min(_area, AreaOpen)); _strength = Math.Max(1, Math.Min(_strength, StrengthOpen));   // (never past what is open)
            string why;
            if (IsMachinePower(PickedPower)) why = CastMachine(PickedPower.Substring(3), _wBody.Id, x, y, z, _area, 1, ++_seq);
            else if (PickedPower == "reap") why = Reap(_wBody.Id, x, y, z, Math.Min(8, _area + 1), 1, ++_seq);
            else if (PickedPower == "lightning" || PickedPower == "spark-of-life") why = Spark(_wBody.Id, x, y, z, 1, ++_seq);
            else why = Game.Cast(PickedPower, _wBody.Id, x, y, z, _area, _strength, 1, ++_seq, BrushWhat());
            LastCast = why == null ? PowerName(PickedPower) + " cast" : PowerName(PickedPower) + ": " + why;
            if (why == null) { string info = Reading(PickedPower, x, y, z); if (info != null) LastCast = info; }
            if (why == null) { string nd = NudgeCast(PickedPower, _wBody.Id); if (nd != null) LastCast = nd; string dh = HarvestCast(PickedPower, _wBody.Id); if (dh != null) LastCast = dh; }   // (and the Dark Harvest methods it pushes)   // (the 100 nudges: a miracle moves those it drives)   // (the management miracles answer in the hand)
        }

        /// <summary>A world rated on the 10 world conditions (TODO "planet-conditions"), each 0 (deadly) to 10 (like Earth): temperature,
        /// gravity, air pressure, air makeup, radiation, water, day length, surface, magnetic shield, local life.</summary>
        internal int[] WorldConditions(ulong body)
        {
            var w = Planets.Get(body); if (w == null) return null;
            Func<double, double, int> near = (v, best) => (int)Math.Round(10 * Math.Max(0, 1 - Math.Abs(Math.Log(Math.Max(1e-6, v) / best)) / 2.3));
            double tC = w.Air != null ? w.Air.TempK - 273.15 : 15, g = w.Spec.RadiusKm / 6371.0;
            var life = Life.Get(body); double sea = 0; if (w.Weather != null) { int wet = 0; foreach (var r in w.Weather.Rain) if (r > 0.5) wet++; sea = wet / (double)w.Weather.Rain.Length; }
            return new[] { (int)Math.Round(10 * Math.Max(0, 1 - Math.Abs(tC - 15) / 60)), near(g, 1), near(w.Air != null ? w.Air.Pressure : 1, 1), (int)Math.Round(10 * Math.Max(0, 1 - Math.Abs((w.Air != null ? w.Air.O2 : 0) - 0.21) / 0.21)),
                (int)Math.Round(10 * (1 - (life != null ? life.Radiation : 0.25))), (int)Math.Round(10 * Math.Min(1, sea * 1.4)), near(w.Spec.DayHours, 24), (_ground != null && _wBody != null && body == _wBody.Id ? (int)Math.Round(_ground.SurfaceScore()) : 7),   // (the surface rated by Unity Universe's PlanetTerrain.SurfaceScore at the world you are at)
                (int)Math.Round(10 * Math.Min(1, w.Core != null ? w.Core.Field : 0)), life == null || life.Sparks == 0 ? 0 : Math.Min(10, life.Alive / 5) };
        }
        internal static readonly string[] ConditionNames = { "temperature", "gravity", "air pressure", "air makeup", "radiation", "water", "day length", "surface", "magnetic shield", "local life" };

        // the deposit kinds within a mining depth (each kind's typical depth, PlanetTerrain.FieldKind.DepthKm): placers and surface ores first
        private static string Reachable(double km)
        {
            var ok = new List<string>(); int beyond = 0;
            foreach (var f in DnaAnd.Gen.PlanetTerrain.Fields) { if (f.DepthKm <= 0) continue; if (f.DepthKm <= km) ok.Add(f.Name.Replace('-', ' ')); else beyond++; }
            return ok.Count == 0 ? ": no deposit lies that shallow" : ": it reaches " + string.Join(", ", ok.ToArray()) + (beyond > 0 ? " (" + beyond + " kinds lie deeper)" : "");
        }
        // what the management miracles tell the god (census, gene scan, watcher, forecast): read from the world's life at the spot
        private string Reading(string id, double x, double y, double z)
        {
            var life = _wBody != null ? Life.Get(_wBody.Id) : null; if (life == null) return null;
            switch (id)
            {
                case "census": { var c = WorldConditions(_wBody.Id); string cw = ""; var pg = new List<string> { "This world, out of 10 (10: like Earth):" }; { double mk = life.MiningKmHere(); if (mk > 0) pg.Insert(0, "Its thinking life mines to " + (mk < 1 ? Math.Round(mk * 1000) + " m" : mk.ToString("0.#") + " km") + " deep" + Reachable(mk) + (life.FossilsFound > 0 ? "; it has dug up " + Big(life.FossilsFound) + " finds of fossils, learning from each" : life.Extinct.Count > 0 ? "; fossils of " + Big(life.Extinct.Count) + " died-out kinds lie in its rocks" : "")); if (life.LastEnding != null) pg.Insert(0, "Lately: " + life.LastEnding); if (life.LastWar != null) pg.Insert(0, "At war lately: " + life.LastWar); { var hs = HarvestsOn(_wBody.Id); if (hs != null && hs.Count > 0) pg.Insert(0, "Dark harvests under way: " + string.Join(", ", hs.ToArray())); } if (life.Kept.Count > 0) { var kn = new List<string>(); foreach (var kv in life.Kept) if (life.All.ContainsKey(kv.Key) && kn.Count < 6 && !kn.Contains(kv.Value)) kn.Add(kv.Value); if (kn.Count > 0) pg.Insert(0, "Its peoples keep " + life.Kept.Count + " kinds: " + string.Join(", ", kn.ToArray())); } if (life.FarmedRegions > 0) pg.Insert(0, "Its peoples farm " + life.FarmedRegions + " regions"); { var cl = new List<string>(); lock (life.Gate) foreach (var kv in life.Colonies) if (life.All.ContainsKey(kv.Key) && cl.Count < 6) cl.Add(kv.Value.ToLowerInvariant() + " (kind " + kv.Key + ")"); if (cl.Count > 0) pg.Insert(0, "Colonies here: " + string.Join(", ", cl.ToArray())); } pg.Add("Where life could live: " + life.Zones()); { string cl = life.Climates(); if (cl.Length > 0) pg.Add("Its climates (regions): " + cl); } { var pw = Planets.Get(_wBody.Id); if (pw != null && pw.Air != null) { string earthO2 = "", earthCo2 = ""; foreach (var e in _content.OfKind("earth.dnat", "air-gas")) { if (e.Id == "oxygen") earthO2 = e.Get("share", ""); if (e.Id == "carbon-dioxide") earthCo2 = e.Get("share", ""); } pg.Add("Its air: " + pw.Air.Pressure.ToString("0.##") + " bar; oxygen " + (pw.Air.O2 * 100).ToString("0.#") + "%" + (earthO2.Length > 0 ? " (Earth " + earthO2 + ")" : "") + "; carbon dioxide " + (pw.Air.CO2 * 280).ToString("0") + " ppm" + (earthCo2.Length > 0 ? " (Earth " + earthCo2 + ")" : "") + "; methane " + (pw.Air.CH4 * 0.7).ToString("0.#") + " ppm; " + (pw.Air.TempK - 273.15).ToString("0") + " C"); } } { string so = ""; lock (life.Gate) so = life.Soils(); if (so.Length > 0) pg.Add("Its soils (regions): " + so); } { var fs = new List<string>(); lock (life.Gate) foreach (var ex in life.Extinct.Values) { if (fs.Count >= 4) break; string fo = DnaAnd.Sim.PlanetLife.FossilOf(ex); if (!fs.Contains(fo)) fs.Add(fo); } if (fs.Count > 0) pg.Insert(0, "Its rocks hold fossils: " + string.Join("; ", fs.ToArray())); } { var bl = new List<string>(); lock (life.Gate) foreach (var kv in life.Built) bl.Add(kv.Value + " " + kv.Key.ToLowerInvariant()); if (bl.Count > 0) pg.Insert(0, "Built in space here: " + string.Join(", ", bl.ToArray())); } { var np = NudgeProgress(_wBody.Id); if (np.Count > 0) pg.Insert(0, "Your nudges here: " + string.Join("; ", np.ToArray())); } { int rts, frt; life.Roads(out rts, out frt); if (rts > 0 || frt > 0) pg.Insert(0, "Its peoples have " + rts + " trade routes between their towns and " + frt + " walled hill forts"); } if (life.Chalk >= 0.01) pg.Insert(0, "Dead drifting cells have laid " + life.Chalk.ToString(life.Chalk < 10 ? "0.00" : "0") + " parts of chalk on its sea floors"); if (life.Coal >= 0.01) pg.Insert(0, "Its buried forests have laid down " + life.Coal.ToString(life.Coal < 10 ? "0.00" : "0") + " parts of coal" + (life.CoalBurnedAll >= 0.01 ? "; its peoples have burned " + life.CoalBurnedAll.ToString("0.00") + " parts, warming the air" : "")); { var cn = WorldConditions(_wBody.Id); if (cn != null) { var needs = new List<string>(); for (int q = 0; q < cn.Length && q < 9; q++) if (cn[q] < 7) needs.Add(ConditionNames[q] + ": " + DnaAnd.Sim.LifeSims.ConditionTech[q]); if (cn.Length > 9 && cn[9] >= 5) needs.Add(ConditionNames[9] + ": " + DnaAnd.Sim.LifeSims.ConditionTech[9] + " (living settlers only)"); if (needs.Count > 0) pg.Add("To settle here a people needs (travel step " + DnaAnd.Sim.LifeSims.TechFor(cn) + "): " + string.Join("; ", needs.ToArray())); } } { string tr = null; List<string> soc = null; DnaAnd.Sim.Species top = null; double best = -1; lock (life.Gate) foreach (var sp in life.All.Values) { double k2 = life.Kardashev(sp); if (k2 > best && sp.Spoke >= 0) { best = k2; tr = life.TransportOf(sp); soc = life.SocietyOf(sp); top = sp; } } if (tr != null) pg.Insert(0, "Its greatest people gets about by " + tr); if (soc != null && soc.Count > 0) pg.Insert(0, "Its greatest people: " + string.Join("; ", soc.ToArray())); if (top != null) { string st = life.SettlementOf(top); if (st != null) pg.Insert(0, "Its greatest people: " + st); } if (top != null) { string mkOf = DnaAnd.Sim.PlanetLife.MakesOf(top.G); if (mkOf != null) pg.Insert(0, "Its greatest people: " + mkOf); } if (top != null) { string fo = life.ForcesOf(top); if (fo != null) pg.Insert(0, "Its greatest people has mastered " + fo); } if (top != null) { string goal = life.GoalOf(top); if (goal != null) pg.Insert(0, "Its greatest people goes after: " + (goal == "spread" ? "spreading (trade and exploring)" : goal == "conquer" ? "conquest" : "building")); } if (top != null) { int hst = life.HarvestStepOf(top); if (hst >= 0) pg.Insert(0, "Its greatest people's harvest step " + (hst + 1) + " of 100: " + DnaAnd.Sim.PlanetLife.HarvestSteps[hst] + (DnaAnd.Sim.PlanetLife.HarvestJumps[hst] ? " (a big jump)" : "")); } if (top != null) { string gv = life.GovernmentOf(top); if (gv != null) pg.Insert(0, "Its greatest people is governed as a " + gv + (life.GovKind(top) < 0 ? " (a harsh rule: likelier to fall)" : life.GovKind(top) > 0 ? " (a free people: allied with the free)" : "") + (life.Revolutions > 0 ? "; revolutions on this world: " + life.Revolutions : "")); } if (top != null) { string cu = life.CultureOf(top); if (cu != null) pg.Insert(0, "Its greatest people " + cu); } if (top != null) { string nw; int tk = life.TechKnown(top, out nw); if (tk > 0) pg.Insert(0, "Its greatest people knows " + tk + " of the 100 tech branches" + (nw != null ? "; newest: " + nw : "")); } } { double kd = life.KardashevHere(); if (kd > 0) pg.Insert(0, "Its greatest people's power: Kardashev " + kd.ToString("0.0") + (kd >= 3 ? " (Type III: its galaxy's, a Dyson sphere round every star its colonies hold, the colonies one mind)" : kd >= 2 ? " (Type II: its star's, Dyson swarms and spheres)" : kd >= 1 ? " (Type I: its world's)" : " (below Type I)")); } if (life.Ruins > 0 || life.RuinsResettled > 0) pg.Insert(0, "Ruins of fallen peoples stand in " + life.Ruins + " regions" + (life.RuinsResettled > 0 ? "; " + life.RuinsResettled + " settled again, their settlers learning from them" : "")); } if (c != null) for (int q = 0; q < c.Length; q++) { cw += (q == 0 ? "" : ", ") + ConditionNames[q] + " " + c[q]; pg.Add(ConditionNames[q] + ": " + c[q]); } _page = pg.ToArray(); _pageFrom = 0; _wikiEntry = null; _wikiOf = null; _wiki.Visible = true; return "Census: " + Big(life.Alive) + " kinds alive (" + Big((long)life.LifeCrowds) + " crowds); the world: " + cw; }
                case "census-old": return "Census: " + Big(life.Alive) + " kinds alive on this world (" + Big((long)life.LifeCrowds) + " crowds), " + Big(Game.Score.Species) + " in your galaxies; score " + Big((long)Game.Score.Total);
                case "gene-scan": { var here = life.At(x, y, z); if (here.Count == 0) return "Gene scan: nothing lives here"; var sp = here[0].Key; _geneKind = sp; string dna = DnaAnd.Sim.Dna.Write(sp.G).ToString(); return "Gene scan: " + DnaAnd.Sim.PlanetLife.StageOf(sp) + ", " + dna.Substring(0, Math.Min(48, dna.Length)) + "..."; }
                case "watcher": { var here = life.At(x, y, z); if (here.Count == 0) return "Watcher: nothing here to watch"; var sp = here[0].Key; return "Watcher: " + DnaAnd.Sim.PlanetLife.StageOf(sp) + (DnaAnd.Sim.PlanetLife.LookAlike(sp.G) != null ? ", " + DnaAnd.Sim.PlanetLife.LookAlike(sp.G) : "") + (DnaAnd.Sim.PlanetLife.TaxonOf(sp.G) != null ? " [" + DnaAnd.Sim.PlanetLife.TaxonOf(sp.G) + "]" : "") + " (kind " + sp.Id + "): " + life.DensityAt(sp.Id, x, y, z).ToString("0.0") + " crowds here, " + Big((long)sp.Total) + " over the world"; }
                case "scan-world": return null;
                case "forecast": return "Forecast: " + (life.Machines > life.LifeCrowds * 0.5 ? "the machines are rising here" : life.Alive < 3 ? "life is thin here: one disaster could end it" : "no great danger yet");
            }
            return null;
        }

        private void ShowWiki(string id) { _page = null; _wikiOf = id; _wikiEntry = null; _wiki.Visible = true; SaveLayout(); }

        // the codex's page: the lists (content files), or one list's entries; the wheel turns pages
        private void BuildCodex()
        {
            foreach (var c in new List<Widget>(_codex.Children)) if (!(c is GodLine && ((GodLine)c).Tag == "close")) _codex.Remove(c);
            float y = 34; const int Rows = 19;
            if (_codexFile == "pages")                                          // the players' wiki pages (docs/wiki), the same pages the players read
            {
                var bk = _codex.Add(new GodLine { Source = () => "< every list   (the wiki's pages)", OffsetX = 8, OffsetY = y, Width = 424, SizePx = 16, Lit = true });
                bk.Clicked = w => { _codexFile = null; _codexFrom = 0; BuildCodex(); }; y += 30;
                var pages = WikiPages(); _codexFrom = Math.Min(_codexFrom, Math.Max(0, pages.Count - 1));
                for (int i = _codexFrom; i < pages.Count && i < _codexFrom + Rows - 1; i++)
                {
                    string pg = pages[i]; var l = _codex.Add(new GodLine { Source = () => PageTitle(pg), OffsetX = 16, OffsetY = y, Width = 416, SizePx = 16 });
                    l.Clicked = w => { _page = File.ReadAllLines(pg); _pageFile = pg; _pageFrom = 0; _wikiEntry = null; _wikiOf = null; _wiki.Visible = true; }; y += 26;
                }
                _codex.Add(new GodLine { Source = () => "wheel: more  (" + (_codexFrom + 1) + " of " + WikiPages().Count + " pages)", OffsetX = 8, OffsetY = _codex.Height - 28, Width = 424, SizePx = 14, Dim = true });
                return;
            }
            if (_codexFile == null)
            {
                if (_codexFrom == 0) { var ms = _codex.Add(new GodLine { Source = () => "Milestones of stage " + Math.Max(1, Game.StageReached) + " (100)", OffsetX = 8, OffsetY = y, Width = 424, SizePx = 16, Lit = true }); ms.Clicked = w => { var g = Game.Milestones.Generate(Math.Max(1, Game.StageReached)); for (int q = 0; q < g.Count; q++) g[q] = (q + 1) + ". " + g[q]; _page = g.ToArray(); _pageFrom = 0; _wikiEntry = null; _wikiOf = null; _wiki.Visible = true; }; y += 30; }
                if (_codexFrom == 0 && WikiPages().Count > 0) { var wp = _codex.Add(new GodLine { Source = () => "The wiki: " + WikiPages().Count + " pages", OffsetX = 8, OffsetY = y, Width = 424, SizePx = 16, Lit = true }); wp.Clicked = w => { _codexFile = "pages"; _codexFrom = 0; BuildCodex(); }; y += 30; }
                var files = new List<string>(); foreach (var e in _content.Entries) if (!files.Contains(e.File)) files.Add(e.File);
                files.Sort(StringComparer.Ordinal); _codexFrom = Math.Min(_codexFrom, Math.Max(0, files.Count - 1));
                for (int i = _codexFrom; i < files.Count && i < _codexFrom + Rows; i++)
                {
                    string f = files[i]; int count = 0; foreach (var e in _content.Entries) if (e.File == f) count++;
                    var l = _codex.Add(new GodLine { Source = () => CodexName(f) + "  (" + count + ")", OffsetX = 8, OffsetY = y, Width = 424, SizePx = 16 });
                    l.Clicked = w => { _codexFile = f; _codexFrom = 0; BuildCodex(); }; y += 26;
                }
                _codex.Add(new GodLine { Source = () => "wheel: more  (" + (_codexFrom + 1) + " of " + files.Count + " lists)", OffsetX = 8, OffsetY = _codex.Height - 28, Width = 424, SizePx = 14, Dim = true });
                return;
            }
            var back = _codex.Add(new GodLine { Source = () => "< every list   (" + CodexName(_codexFile) + ")", OffsetX = 8, OffsetY = y, Width = 424, SizePx = 16, Lit = true });
            back.Clicked = w => { _codexFile = null; _codexFrom = 0; BuildCodex(); }; y += 30;
            var entries = new List<DnaAnd.Core.ContentEntry>(); foreach (var e in _content.Entries) if (e.File == _codexFile) entries.Add(e);
            _codexFrom = Math.Min(_codexFrom, Math.Max(0, entries.Count - 1));
            for (int i = _codexFrom; i < entries.Count && i < _codexFrom + Rows - 1; i++)
            {
                var en = entries[i];
                var l = _codex.Add(new GodLine { Source = () => en.Name, OffsetX = 16, OffsetY = y, Width = 416, SizePx = 16 });
                l.Clicked = w => { _wikiEntry = en; _wikiOf = null; _wiki.Visible = true; SaveLayout(); }; y += 26;
            }
            _codex.Add(new GodLine { Source = () => "wheel: more  (" + (_codexFrom + 1) + " of " + entries.Count + ")", OffsetX = 8, OffsetY = _codex.Height - 28, Width = 424, SizePx = 14, Dim = true });
        }
        // a list's name in the codex: its file's name, but the god's powers are miracles (the creator: "they are miracles not spells")
        private static string CodexName(string file) { string n = Path.GetFileNameWithoutExtension(file); return n == "powers" ? "miracles" : n == "machine-powers" ? "machine miracles" : n; }

        // one line of the wiki page: its name, its group, then what its content says of it, long lines cut to fit
        // the wiki's pages: docs/wiki beside the game or up to three folders above it (a build's folder)
        private List<string> _wikiPages;
        private List<string> WikiPages()
        {
            if (_wikiPages != null) return _wikiPages; _wikiPages = new List<string>();
            try
            {
                string d = AppDomain.CurrentDomain.BaseDirectory;
                for (int up = 0; up < 4 && d != null; up++, d = Path.GetDirectoryName(d.TrimEnd(Path.DirectorySeparatorChar)))
                { string w = Path.Combine(d, "docs", "wiki"); if (Directory.Exists(w)) { _wikiPages.AddRange(Directory.GetFiles(w, "*.md")); _wikiPages.Sort(StringComparer.OrdinalIgnoreCase); break; } }
            }
            catch { }
            return _wikiPages;
        }
        private static string PageTitle(string file) { try { foreach (var l in File.ReadLines(file)) if (l.StartsWith("# ")) return Plain(l.Substring(2)); } catch { } return Path.GetFileNameWithoutExtension(file); }
        // a markdown line as plain text: no marks, no links' addresses, no picture notes
        private static string Plain(string l)
        {
            l = System.Text.RegularExpressions.Regex.Replace(l, @"\[([^\]]*)\]\([^)]*\)", "$1");
            l = System.Text.RegularExpressions.Regex.Replace(l, @"<!--.*?-->|[*_`#>]|^\s*\|?\s*:?-{2,}.*$", "");
            return l.Replace("|", "  ").Trim();
        }
        private string SubtitleText()
        {
            var life = Life != null && _wBody != null && _planet >= 0 ? Life.Get(_wBody.Id) : null;
            if (life != null && life.Sparks > 0) return "♪ this world sings: its waves, with a voice for each stage of its life (" + life.Alive + " kinds)";
            if (_wBody != null && _planet >= 0) return "♪ this world sings: its own waves, no life yet";
            return "♪ the universe sings: the waves of the place you are in";
        }
        private string[] _page; private int _pageFrom; private string _pageFile;
        // the first wiki page a markdown line links to (a "something.md" link beside the page shown), or null
        private string LinkOf(string raw)
        {
            if (_pageFile == null) return null;
            var m = System.Text.RegularExpressions.Regex.Match(raw ?? "", @"\]\(([^)#\s]+\.md)");
            if (!m.Success) return null; string f = Path.Combine(Path.GetDirectoryName(_pageFile), m.Groups[1].Value);
            return File.Exists(f) ? f : null;
        }
        // a click on the wiki panel's line k: on a page, follow its link
        private void WikiClicked(int k)
        {
            if (_page == null || _wikiEntry != null || _wikiOf != null) return;
            int n = 0;
            for (int i = 0; i < _page.Length; i++) { if (Plain(_page[i]).Length == 0) continue; if (n++ != _pageFrom + k) continue; string to = LinkOf(_page[i]); if (to != null) { _page = File.ReadAllLines(to); _pageFile = to; _pageFrom = 0; } return; }
        }
        private string WikiLine(int k)
        {
            if (_page != null && _wikiEntry == null && _wikiOf == null)
            {
                int n = 0;
                for (int i = 0; i < _page.Length; i++) { string t = Plain(_page[i]); if (t.Length == 0) continue; if (n++ == _pageFrom + k) { bool link = LinkOf(_page[i]) != null; if (link && t.Length > 44) t = t.Substring(0, 43) + "..."; else if (t.Length > 46) t = t.Substring(0, 45) + "..."; return link ? t + " ›" : t; } }   // (a line linking another page: marked, a click opens it)
                return "";
            }
            if (_wikiEntry != null)
            {
                var we = _wikiEntry; var wl = new List<string> { we.Name, we.Kind + " in " + Path.GetFileNameWithoutExtension(we.File) };
                foreach (var kv in we.Props) if (kv.Key != "name") wl.Add(kv.Key + ": " + kv.Value);
                if (k >= wl.Count) return ""; string ln = wl[k]; return ln.Length > 46 ? ln.Substring(0, 45) + "..." : ln;
            }
            if (_wikiOf == null) return k == 0 ? "click a miracle or tool in the journal, or an entry in the codex" : "";
            if (IsTool(_wikiOf))
            {
                string[] t = { PowerName(_wikiOf), "Hand tool", "Free, always open", "Reaps the life at the spot and the rings round it", "Its deaths pay souls: reaping by hand is a big part of the game" };
                return k < t.Length ? t[k] : "";
            }
            DnaAnd.Core.ContentEntry e = null; foreach (var c in _content.OfKind("powers.dnat", "power")) if (c.Id == _wikiOf) { e = c; break; }
            var p = Game.Powers.Get(_wikiOf); if (e == null || p == null) return "";
            var lines = new List<string> { PowerName(_wikiOf), e.Get("group", ""), "Tier " + p.Tier + ", from " + Big(Game.Powers.Cost(_wikiOf, 1, 1)) + " souls",
                p.UnlocksAtStage <= Game.StageReached ? "Open (stage " + p.UnlocksAtStage + ")" : "Opens at stage " + p.UnlocksAtStage };
            if (e.Get("says", "").Length > 0) lines.Add(e.Get("says", ""));
            if (e.Get("plus", "").Length > 0) lines.Add("+ " + e.Get("plus", ""));
            if (e.Get("minus", "").Length > 0) lines.Add("- " + e.Get("minus", ""));
            if (e.Get("life-effect", "").Length > 0) lines.Add("On life: " + e.Get("life-effect", "") + " " + e.Get("life-who", "all") + " by " + e.Get("life-amount", ""));
            if (k >= lines.Count) return "";
            string l = lines[k]; return l.Length > 46 ? l.Substring(0, 45) + "..." : l;
        }

        private string PowerName(string id)
        {
            if (id != null && id.StartsWith("mp.")) { foreach (var e in _content.OfKind("machine-powers.dnat", "machine-power")) if (e.Id == id.Substring(3)) return e.Name; return id.Substring(3); }
            foreach (var t in HandTools) if (t[0] == id) return t[1]; var p = Game.Powers.Get(id); return p != null && !string.IsNullOrEmpty(p.Name) ? p.Name : id;
        }
        private string IconOf(string id)
        {
            if (id == null) return null;
            if (IsTool(id)) return "reap";
            if (id.StartsWith("mp.")) { foreach (var e in _content.OfKind("machine-powers.dnat", "machine-power")) if (e.Id == id.Substring(3)) return e.Get("group", "").ToLowerInvariant(); return "power"; }
            return GroupIcon(GroupOf(id));
        }
        private static string GroupIcon(string g)
        {
            if (g == null) return null;
            if (g.StartsWith("Heat")) return "heat-cold-weather"; if (g.StartsWith("Land")) return "land-and-sea"; if (g.StartsWith("Air")) return "air-and-chemistry";
            if (g.StartsWith("Life")) return "life-nudges"; if (g.StartsWith("Gene")) return "gene-powers"; if (g.StartsWith("Civil")) return "civilization-nudges";
            if (g.StartsWith("Space")) return "space-powers"; if (g.StartsWith("Manage")) return "management"; return null;
        }
        private string GroupOf(string id) { foreach (var e in _content.OfKind("powers.dnat", "power")) if (e.Id == id) return e.Get("group", ""); return ""; }

        // ── the layout file: one panel or bar a line, plain text ──
        private void SaveLayout()
        {
            if (ShowGod) return;                                                // (a show run never writes over the player's layout)
            try
            {
                var lines = new List<string>();
                var all = new List<Widget> { _hudPanel, _journal, _settings, _wiki, _codex, _hand, _sysStats }; all.AddRange(_bars); all.AddRange(_readoutPanels);
                foreach (var w in all)
                { var gp = (GodPanel)w; lines.Add("panel " + w.Id + " " + gp.BaseX.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + " " + gp.BaseY.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + " " + (w.Visible ? 1 : 0) + " " + w.Alpha.ToString("R", System.Globalization.CultureInfo.InvariantCulture) + " " + gp.SizeK.ToString("R", System.Globalization.CultureInfo.InvariantCulture)); }
                lines.Add("journal-locked " + (_showLocked ? 1 : 0));
                { var sb = new System.Text.StringBuilder("stats"); foreach (var b in _statOn) sb.Append(b ? " 1" : " 0"); lines.Add(sb.ToString()); }
                lines.Add("keys " + string.Join(",", Array.ConvertAll(_barKeys, k => k.ToString())));
                lines.Add("banners " + (_milestoneBanners ? 1 : 0));
                lines.Add("size " + GodLook.UserScale.ToString("R", System.Globalization.CultureInfo.InvariantCulture));
                for (int b = 0; b < Bars; b++) lines.Add("bar" + (b == 0 ? "" : (b + 1).ToString()) + " " + string.Join(",", _barSlots[b].ToArray()));
                File.WriteAllLines(LayoutPath, lines.ToArray());
            }
            catch (Exception e) { ZoomLog("layout not saved: " + e.Message); }
        }
        private void LoadLayout()
        {
            try
            {
                if (!File.Exists(LayoutPath)) return;
                var ci = System.Globalization.CultureInfo.InvariantCulture;
                foreach (var line in File.ReadAllLines(LayoutPath))
                {
                    var f = line.Split(' ');
                    if (f.Length >= 5 && f[0] == "panel")
                    {
                        Widget w = f[1] == "hud" ? (Widget)_hudPanel : f[1] == "journal" ? _journal : f[1] == "bar" ? _bars[0] : f[1] == "bar2" ? _bars[1] : f[1] == "bar3" ? _bars[2] : f[1] == "settings" ? _settings : f[1] == "wiki" ? _wiki : f[1] == "menu" ? _menu : f[1] == "codex" ? _codex : f[1] == "hand" ? _hand : f[1] == "sysstats" ? _sysStats : (Widget)_readoutPanels.Find(r => r.Id == f[1]); float v;
                        if (w == null) continue;
                        float bx, by; if (float.TryParse(f[2], System.Globalization.NumberStyles.Float, ci, out bx) && float.TryParse(f[3], System.Globalization.NumberStyles.Float, ci, out by)) ((GodPanel)w).SetBase(bx, by);
                        w.Visible = f[4] != "0";
                        if (f.Length >= 6 && float.TryParse(f[5], System.Globalization.NumberStyles.Float, ci, out v)) w.Alpha = Math.Max(0.2f, Math.Min(1f, v));
                        if (f.Length >= 7 && float.TryParse(f[6], System.Globalization.NumberStyles.Float, ci, out v)) ((GodPanel)w).SizeK = Math.Max(0.7f, Math.Min(1.5f, v));
                    }
                    else if (f.Length >= 2 && f[0] == "keys") { var ks = f[1].Split(','); for (int k = 0; k < ks.Length && k < _barKeys.Length; k++) { int v; if (int.TryParse(ks[k], out v)) _barKeys[k] = v; } }
                    else if (f.Length >= 2 && f[0] == "banners") _milestoneBanners = f[1] != "0";
                    else if (f[0] == "stats") { for (int k = 0; k + 1 < f.Length && k < _statOn.Length; k++) _statOn[k] = f[k + 1] == "1"; }
                    else if (f.Length >= 2 && f[0] == "journal-locked") _showLocked = f[1] != "0";
                    else if (f.Length >= 2 && f[0] == "size") { float us; if (float.TryParse(f[1], System.Globalization.NumberStyles.Float, ci, out us)) GodLook.UserScale = Math.Max(0.8f, Math.Min(1.5f, us)); }
                    else if (f.Length >= 2 && (f[0] == "bar" || f[0] == "bar2" || f[0] == "bar3"))
                    {
                        int b = f[0] == "bar" ? 0 : f[0] == "bar2" ? 1 : 2;
                        foreach (var id in f[1].Split(',')) if (id.Length > 0 && (Game.Powers.Get(id) != null || IsTool(id) || id.StartsWith("mp.")) && !_barSlots[b].Contains(id) && _barSlots[b].Count < BarSlots) _barSlots[b].Add(id);
                    }
                }
            }
            catch (Exception e) { ZoomLog("layout not read: " + e.Message); }
        }
    }
}
