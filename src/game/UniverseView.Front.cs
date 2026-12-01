// DNA-AND · game · the front door: the landing page the game opens on (continue, a new universe, load, settings, quit) and the
// pause menu Esc opens in play (resume, save, load, settings, the landing page, quit). Saves go to "saves" beside the exe, one
// file each, written whole through GameSave. Test and show runs (--tour, --godmode, --shot, --smoke...) skip the landing page.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using DnaAnd.Core;
using DnaAnd.Game;
using DnaAnd.Platform;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {

        private static readonly string[] SkipFront = { "--tour", "--godmode", "--shot", "--smoke", "--ground", "--record", "--spark", "--ui-test", "--clip-frames", "--play" };
        private static readonly bool FrontDoor = Environment.GetCommandLineArgs().Contains("--front") || Environment.GetCommandLineArgs().Contains("--showcase") || !Environment.GetCommandLineArgs().Any(a => Array.IndexOf(SkipFront, a) >= 0);
        private static string SavesDir { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saves"); } }

        private TextBoxWidget _seedBox; private static bool _goIn;
        private ulong? SeedTyped() { return _seedBox != null ? DnaAnd.Core.SeedText.Parse(_seedBox.Text) : null; }   // (a number, or any words: "blue dawn" is always the same universe)
        private void NewFromBox() { _goIn = true; NewUniverse(SeedTyped() ?? NewSeed()); }  private static bool _showEntered; private static readonly ulong ShowSeed = NewSeed(); private GodPanel _credits; private GodPanel _landing, _pause, _loadList; private string _frontNote;
        private readonly List<Widget> _inPlay = new List<Widget>();

        private void AddFront()
        {
            var C = DnaAnd.Platform.Anchor.Centre;
            _inPlay.AddRange(new Widget[] { _hudPanel, _hand, _menu }); _inPlay.AddRange(_bars); _inPlay.AddRange(_readoutPanels);
            _inPlay.Add(_menuButton);

            _landing = Ui.Add(new GodPanel { Id = "landing", Title = "DNA-AND", Anchor = C, Width = 560, Height = 10, Visible = false });
            _landing.Add(new GodLine { Source = () => "A universe of your making   ·   18+: this is an 18 plus game", OffsetX = 12, OffsetY = 36, Width = 536, SizePx = 18, Dim = true });
            _landing.Add(new GodLine { Id = "landing.seed", Icon = () => "sides", Source = () => "Seed", OffsetX = 12, OffsetY = 66, Width = 100, SizePx = 20 });
            _seedBox = _landing.Add(new TextBoxWidget { Placeholder = "random (type a number or any words)", MaxLength = 40, SizePx = 20, OffsetX = 120, OffsetY = 64, Width = 420 });   // (the player types a seed, or leaves it for a random one)
            _seedBox.Submitted = t => NewFromBox();
            float y = 110;
            Action<GodPanel, string, string, Func<string>, Func<bool>, Action> item = (p, id, icon, label, dim, act) =>
            {
                var l = p.Add(new GodLine { Id = p.Id + "." + id, Icon = () => icon, Source = label, OffsetX = 12, OffsetY = y, Width = p.Width - 24, SizePx = 24 });
                l.Clicked = w => { if (dim == null || !dim()) act(); }; y += 44;
            };
            item(_landing, "continue", "power", () => Newest() != null ? "Continue   " + Path.GetFileNameWithoutExtension(Newest()) : "Continue   (no saved game yet)", () => Newest() == null, () => Open(Newest()));
            item(_landing, "new", "making", () => "A new universe" + (SeedTyped().HasValue ? "   from seed " + DnaAnd.Core.SeedText.Words(SeedTyped().Value, _seedBox.Text) : "   (a random seed)"), null, NewFromBox);
            item(_landing, "galaxy", "galaxy", () => "Your galaxy: " + new[] { "Small", "Medium", "Large", "Massive" }[DnaAnd.Platform.Window.GalaxySize] + "   (click to change)", null, () => DnaAnd.Platform.Settings.Set("galaxy-size", (DnaAnd.Platform.Window.GalaxySize + 1) % 4));
            item(_landing, "load", "journal", () => "Load a saved game", () => Saves().Count == 0, () => ShowLoads(_landing));
            item(_landing, "board", "credits", () => "Leaderboard   (your best universes)", null, () => { _board.Visible = !_board.Visible; });
            item(_landing, "wiki", "wiki", () => "Wiki and codex: every list", null, () => { _codex.Visible = !_codex.Visible; _wiki.Visible = _codex.Visible; });
            item(_landing, "settings", "settings", () => "Settings", null, () => { _settings.Visible = !_settings.Visible; });
            item(_landing, "credits", "credits", () => "Credits", null, () => { _credits.Visible = !_credits.Visible; });
            item(_landing, "quit", "close", () => "Quit", null, () => QuitRequested = true);
            AddBoard();
            _credits = Ui.Add(new GodPanel { Id = "credits", Title = "CREDITS", Anchor = C, OffsetY = 0, Width = 520, Height = 250, Visible = false, Draggable = true });
            string[] cr = { "Made by the Unity AI Lab team", "GFourteen (Gee): co-founder, engineer, financial advisor", "SpongeBong (Sponge / hackall360): co-founder, engineer, ethical hacker, sys admin",
                            "Alfreddo: engineer, agentic systems, researcher", "Red: engineer, security, sys admin", "unityailab.com  ·  git.unityailab.com" };
            for (int c = 0; c < cr.Length; c++) { int cc = c; _credits.Add(new GodLine { Source = () => cr[cc], OffsetX = 12, OffsetY = 36 + c * 30, Width = 496, SizePx = c == 0 ? 18 : 16, Dim = c == 0 || c == cr.Length - 1 }); }
            var cx = _credits.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 520 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); cx.Clicked = w => _credits.Visible = false;
            _landing.Add(new GodLine { Source = () => _frontNote ?? "", OffsetX = 12, OffsetY = y + 6, Width = 536, SizePx = 16, Dim = true });
            _landing.Height = y + 40;

            y = 40;
            _pause = Ui.Add(new GodPanel { Id = "pause", Title = "PAUSED", Anchor = C, Width = 480, Height = 10, Visible = false });
            item(_pause, "resume", "power", () => "Resume", null, () => { _pause.Visible = false; _loadList.Visible = false; });
            item(_pause, "save", "journal", () => "Save the game", null, () => { _frontNote = Save(); });
            item(_pause, "load", "codex", () => "Load a saved game", () => Saves().Count == 0, () => ShowLoads(_pause));
            item(_pause, "settings", "settings", () => "Settings", null, () => { _settings.Visible = !_settings.Visible; });
            item(_pause, "landing", "menu", () => "The landing page", null, () => { _pause.Visible = false; ShowLanding(); });
            item(_pause, "quit", "close", () => "Quit", null, () => QuitRequested = true);
            _pause.Add(new GodLine { Source = () => _frontNote ?? "", OffsetX = 12, OffsetY = y + 6, Width = 456, SizePx = 16, Dim = true });
            _pause.Height = y + 40;

            _loadList = Ui.Add(new GodPanel { Id = "loads", Title = "SAVED GAMES", Anchor = C, OffsetX = 560, Width = 460, Height = 10, Visible = false });

            Ui.Add(new GodTicker { Tick = AutoSave });
            Ui.Add(new GodTicker { Tick = () => { float k = GodLook.Base; _seedBox.OffsetX = 120 * k; _seedBox.OffsetY = 64 * k; _seedBox.Width = 420 * k; _seedBox.SizePx = 20 * k; _seedBox.Height = 32 * k; } });   // (the seed box sized with the screen, as the god's widgets are)
            Ui.Add(new GodTicker { Tick = () => { if (_landing.Visible || _pause.Visible) foreach (var w in _inPlay) if (w.Visible && (_landing.Visible || w == _menu)) w.Visible = false; } });   // (nothing of play shows over the landing page, whatever a saved layout says)
            // --open <ids>: panels opened at the start (for a picture of them: --ui-test --shot), e.g. --open menu,elements,painter,genemap
            { var av = Environment.GetCommandLineArgs(); int oi = Array.IndexOf(av, "--open");
              if (oi >= 0 && oi + 1 < av.Length) { var ids = new HashSet<string>(av[oi + 1].Split(','), StringComparer.OrdinalIgnoreCase); bool once = false;
                Ui.Add(new GodTicker { Tick = () => { if (once) return; once = true; foreach (var w in new Widget[] { _menu, _elements, _painter, _geneMap, _tree, _settings, _board, _journal, _codex, _wiki, _sysStats }) if (w != null && ids.Contains(w.Id)) w.Visible = true; } }); } }
            if (Showcase) Ui.Add(new GodTicker { Tick = DirectShowcase });
            if (_goIn) { _goIn = false; Enter(); if (Showcase) { ShowClock.Restart(); StartTour("grand-tour"); } } else if (FrontDoor) ShowLanding();
        }

        // Esc in play: the pause menu opens (or closes); on the landing page Esc does nothing (Quit is there to leave)
        partial void EscapePressed(ref bool handled)
        {
            handled = true;
            if (_landing.Visible) { _loadList.Visible = false; return; }
            _pause.Visible = !_pause.Visible; _loadList.Visible = false; _frontNote = null;
        }

        // the showcase film: the landing page held, the seed typed in, A new universe lit and taken, then the grand tour with the
        // god at work (DirectShow and GodShow), and at the tour's end the program closes so the clip is whole
        private readonly System.Diagnostics.Stopwatch _showcase = System.Diagnostics.Stopwatch.StartNew();
        private void DirectShowcase()
        {
            double t = _showcase.Elapsed.TotalSeconds; if (Loading) { _showcase.Restart(); return; }
            if (!_showEntered)
            {
                string seed = ShowSeed.ToString();
                if (t < 3) _seedBox.Text = "";
                else if (t < 3 + seed.Length * 0.18) _seedBox.Text = seed.Substring(0, (int)((t - 3) / 0.18));
                else _seedBox.Text = seed;
                var nw = _landing.Children.OfType<GodLine>().FirstOrDefault(l => l.Id == "landing.new"); if (nw != null) nw.Lit = t > 3 + seed.Length * 0.18 + 1.5;
                if (t > 3 + seed.Length * 0.18 + 3) { _showEntered = true; _goIn = true; NewUniverse(ShowSeed); }   // (a new universe from the typed seed: the program makes it between frames, and the new view goes on below)
                return;
            }
            if (!Touring && !TourPaused && !Loading) QuitRequested = true;
            else if (TourFinished) QuitRequested = true;
        }

        private void ShowLanding()
        {
            foreach (var w in _inPlay) w.Visible = false;
            _journal.Visible = _wiki.Visible = _codex.Visible = _settings.Visible = false;
            _frontNote = null; _landing.Visible = true; Attract = true;
        }

        private void Enter()
        {
            _landing.Visible = false; _loadList.Visible = false; _pause.Visible = false; Attract = false;
            _hudPanel.Visible = true; _hand.Visible = true; _bars[0].Visible = true;
            _menuButton.Visible = true;
            foreach (var r in _readoutPanels) r.Visible = r.Id != "readout.stats";
            RebuildBar();
        }

        private void Open(string path)
        {
            if (path == null) return;
            string error = null; _goIn = true; OpenSaved(path, ref error);
            if (error != null) { _goIn = false; _frontNote = "Couldn't open " + Path.GetFileNameWithoutExtension(path) + ": " + error; }
        }

        private void ShowLoads(GodPanel from)
        {
            foreach (var c in new List<Widget>(_loadList.Children)) _loadList.Remove(c); float y = 40;
            foreach (var f in Saves().Take(10))
            {
                string path = f; var l = _loadList.Add(new GodLine { Source = () => Path.GetFileNameWithoutExtension(path) + "   " + File.GetLastWriteTime(path).ToString("yyyy-MM-dd HH:mm"), OffsetX = 12, OffsetY = y, Width = 436, SizePx = 18 });
                l.Clicked = w => Open(path); y += 34;
            }
            _loadList.Height = y + 12; _loadList.Visible = !_loadList.Visible;
        }

        // autosave: the program's own, never the game's (LAW 17 allows it): every ten minutes of play and at every headline milestone, each
        // a new file (unlimited slots, as the TODO asks); never on the landing page, the pause menu or a test or show run
        private static readonly System.Diagnostics.Stopwatch AutoClock = System.Diagnostics.Stopwatch.StartNew();
        private double _autoAt = 600; private volatile bool _autoMilestone, _autoHeard;
        private void AutoSave()
        {
            if (!_autoHeard && Game != null) { _autoHeard = true; Game.Milestones.HeadlineReached += (st, h) => { _autoMilestone = true; }; }
            if (ShowGod || !FrontDoor || (_landing != null && _landing.Visible) || (_pause != null && _pause.Visible) || (AutoClock.Elapsed.TotalSeconds < _autoAt && !_autoMilestone)) return;
            _autoAt = AutoClock.Elapsed.TotalSeconds + 600; _autoMilestone = false;
            Save(Path.Combine(SavesDir, "autosave-" + World.Seed.ToString("X") + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".dnasave"));
        }

        private string Save() { return Save(Path.Combine(SavesDir, "universe-" + World.Seed.ToString("X") + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".dnasave")); }
        private string Save(string path)
        {
            try
            {
                Directory.CreateDirectory(SavesDir);
                var chunks = World.Sims.OfType<ISavedSim>().Select(s => s.Save()).ToList();
                GameSave.Write(path, World, Game, chunks, EngineName, ContentHash(_content)); RecordScore();
                return "Saved: " + Path.GetFileNameWithoutExtension(path);
            }
            catch (Exception e) { return "Couldn't save: " + e.Message; }
        }

        private static List<string> Saves()
        {
            if (!Directory.Exists(SavesDir)) return new List<string>();
            return Directory.GetFiles(SavesDir, "*.dnasave").OrderByDescending(File.GetLastWriteTimeUtc).ToList();
        }
        private static string Newest() { var s = Saves(); return s.Count > 0 ? s[0] : null; }
        private static ulong NewSeed() { var b = Guid.NewGuid().ToByteArray(); return BitConverter.ToUInt64(b, 0); }

        /// <summary>The engine's name a save carries (a save from another build is refused, as a replay is).</summary>
        internal static string EngineName { get { return "DNA-AND " + typeof(UniverseView).Assembly.GetName().Version; } }
        /// <summary>The content a save was made against: a hash over every content file's bytes, in order.</summary>
        internal static ulong ContentHash(ContentLibrary content)
        {
            ulong h = 0x5DA7A5DUL;
            foreach (var f in content.Files.OrderBy(x => x, StringComparer.Ordinal))
            {
                foreach (char c in f) h = DetMath.Hash(h, c);
                if (File.Exists(f)) foreach (byte b in File.ReadAllBytes(f)) h = DetMath.Hash(h, b);
            }
            return h;
        }
    }
}
