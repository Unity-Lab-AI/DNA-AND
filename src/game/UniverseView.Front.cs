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
        /// <summary>The player asked to leave (the landing page's or the pause menu's Quit): the view's Update returns false on it.</summary>
        public bool QuitRequested { get; private set; }

        // the engine's side of the door (Unity Universe's shell): opening a saved game into the view, and a fresh universe from a seed
        partial void OpenSaved(string path, ref string error);
        partial void NewUniverse(ulong seed);
        partial void EscapePressed(ref bool handled);

        private static readonly string[] SkipFront = { "--tour", "--godmode", "--shot", "--smoke", "--ground", "--record", "--spark", "--ui-test", "--clip-frames", "--play" };
        private static readonly bool FrontDoor = !Environment.GetCommandLineArgs().Any(a => Array.IndexOf(SkipFront, a) >= 0);
        private static string SavesDir { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saves"); } }

        private GodPanel _landing, _pause, _loadList; private string _frontNote;
        private readonly List<Widget> _inPlay = new List<Widget>();

        private void AddFront()
        {
            var C = DnaAnd.Platform.Anchor.Centre;
            _inPlay.AddRange(new Widget[] { _hudPanel, _hand, _menu }); _inPlay.AddRange(_bars); _inPlay.AddRange(_readoutPanels);
            _inPlay.Add(_menuButton);

            _landing = Ui.Add(new GodPanel { Id = "landing", Title = "DNA-AND", Anchor = C, Width = 560, Height = 10, Visible = false });
            _landing.Add(new GodLine { Source = () => "A universe of your making", OffsetX = 12, OffsetY = 36, Width = 536, SizePx = 18, Dim = true });
            float y = 80;
            Action<GodPanel, string, string, Func<string>, Func<bool>, Action> item = (p, id, icon, label, dim, act) =>
            {
                var l = p.Add(new GodLine { Id = p.Id + "." + id, Icon = () => icon, Source = label, OffsetX = 12, OffsetY = y, Width = p.Width - 24, SizePx = 24 });
                l.Clicked = w => { if (dim == null || !dim()) act(); }; y += 44;
            };
            item(_landing, "continue", "power", () => Newest() != null ? "Continue   " + Path.GetFileNameWithoutExtension(Newest()) : "Continue   (no saved game yet)", () => Newest() == null, () => Open(Newest()));
            item(_landing, "new", "making", () => "A new universe", null, () => { NewUniverse(NewSeed()); Enter(); });
            item(_landing, "load", "journal", () => "Load a saved game", () => Saves().Count == 0, () => ShowLoads(_landing));
            item(_landing, "settings", "settings", () => "Settings", null, () => { _settings.Visible = !_settings.Visible; });
            item(_landing, "quit", "close", () => "Quit", null, () => QuitRequested = true);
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

            if (FrontDoor) ShowLanding();
        }

        // Esc in play: the pause menu opens (or closes); on the landing page Esc does nothing (Quit is there to leave)
        partial void EscapePressed(ref bool handled)
        {
            handled = true;
            if (_landing.Visible) { _loadList.Visible = false; return; }
            _pause.Visible = !_pause.Visible; _loadList.Visible = false; _frontNote = null;
        }

        private void ShowLanding()
        {
            foreach (var w in _inPlay) w.Visible = false;
            _journal.Visible = _wiki.Visible = _codex.Visible = _settings.Visible = false;
            _frontNote = null; _landing.Visible = true;
        }

        private void Enter()
        {
            _landing.Visible = false; _loadList.Visible = false; _pause.Visible = false;
            _hudPanel.Visible = true; _hand.Visible = true; _bars[0].Visible = true;
            _menuButton.Visible = true;
            foreach (var r in _readoutPanels) r.Visible = r.Id != "readout.stats";
            RebuildBar();
        }

        private void Open(string path)
        {
            if (path == null) return;
            string error = "opening saved games is not in this build yet"; OpenSaved(path, ref error);
            if (error != null) { _frontNote = "Couldn't open " + Path.GetFileNameWithoutExtension(path) + ": " + error; return; }
            Enter();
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

        private string Save()
        {
            try
            {
                Directory.CreateDirectory(SavesDir);
                string path = Path.Combine(SavesDir, "universe-" + World.Seed.ToString("X") + "-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".dnasave");
                var chunks = World.Sims.OfType<ISavedSim>().Select(s => s.Save()).ToList();
                GameSave.Write(path, World, Game, chunks, EngineName, ContentHash(_content));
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
