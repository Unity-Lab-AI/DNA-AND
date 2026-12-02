// DNA-AND · game · the leaderboard on this computer: every universe played here, its best score (life in your galaxies plus life
// harvested), kept in saves/scores.txt and written whenever the game is saved (by hand or by the autosave). The shared online
// board (the side car service) gets each new best score and each kept genome; this is the same score, the same columns, ranked here.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private GodPanel _board;
        private const int BoardRows = 10;
        private static string ScoresFile { get { return Path.Combine(SavesDir, "scores.txt"); } }

        // one line a universe: seed (hex) \t best total \t life alive \t harvested \t kinds \t date (the line of its best total)
        private static List<string[]> ReadScores()
        {
            var o = new List<string[]>();
            try { if (File.Exists(ScoresFile)) foreach (var l in File.ReadAllLines(ScoresFile)) { var f = l.Split('\t'); if (f.Length >= 6) o.Add(f); } } catch { }
            return o;
        }
        private static double Num(string s) { double v; return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : 0; }

        private void RecordScore()
        {
            if (Game == null || World == null) return;
            try
            {
                var all = ReadScores(); string seed = World.Seed.ToString("X"); double total = Game.Score.Total;
                var mine = all.FirstOrDefault(f => f[0] == seed);
                if (mine != null && Num(mine[1]) >= total) return;                        // (only a better score is kept)
                all.RemoveAll(f => f[0] == seed);
                Func<double, string> n = v => v.ToString("R", CultureInfo.InvariantCulture);
                all.Add(new[] { seed, n(total), n(Game.Score.LifeAlive), n(Game.Score.Harvested), Game.Score.Species.ToString(CultureInfo.InvariantCulture), DateTime.Now.ToString("yyyy-MM-dd") });
                Directory.CreateDirectory(SavesDir);
                File.WriteAllLines(ScoresFile, all.OrderByDescending(f => Num(f[1])).Select(f => string.Join("\t", f)).ToArray());
                SendToSidecar(all.First(f => f[0] == seed));
            }
            catch { }                                                                       // (a board that cannot be written never stops a save)
        }

        // the leaderboard service as a swappable side car (TODO "Leaderboard service as a swappable side car": "lets keep it as a side car so if
        // needed we can pop something else in there"): a program of its own, named on the first line of saves/board-sidecar.txt, is handed each
        // new best score as one tab-separated line on its input (seed, total, life, harvested, kinds, date) and left to send it wherever it
        // sends (an online board, a file, anything); the game never waits on it, never fails for it, and any other program can be put in its place
        private static string SidecarFile { get { return Path.Combine(SavesDir, "board-sidecar.txt"); } }
        private static void SendToSidecar(string[] row)
        {
            try
            {
                if (row == null || !File.Exists(SidecarFile)) return; string exe = File.ReadAllLines(SidecarFile).FirstOrDefault(l => l.Trim().Length > 0 && !l.StartsWith("#"));
                if (exe == null || !File.Exists(exe.Trim())) return;
                var pi = new System.Diagnostics.ProcessStartInfo(exe.Trim()) { UseShellExecute = false, RedirectStandardInput = true, CreateNoWindow = true };
                var p = System.Diagnostics.Process.Start(pi); if (p == null) return; p.StandardInput.WriteLine(string.Join("\t", row)); p.StandardInput.Close();
            }
            catch { }
        }

        private void AddBoard()
        {
            _board = Ui.Add(new GodPanel { Id = "board", Title = "LEADERBOARD: on this computer", Anchor = DnaAnd.Platform.Anchor.Centre, OffsetX = 0, Width = 640, Height = 36 + (BoardRows + 2) * 28 + 12, Draggable = true, Visible = false });
            _board.Add(new GodLine { Source = () => "     Score            Life      Harvested    Kinds   Universe", OffsetX = 8, OffsetY = 34, Width = 624, SizePx = 15, Dim = true });
            List<string[]> rows = null; int stamp = -1;
            for (int i = 0; i < BoardRows; i++)
            {
                int k = i;
                _board.Add(new GodLine { Lit = false, Source = () =>
                {
                    if (stamp != Environment.TickCount / 1000) { stamp = Environment.TickCount / 1000; rows = ReadScores(); }   // (read again once a second at most)
                    if (rows == null || k >= rows.Count) return k == 0 && (rows == null || rows.Count == 0) ? "No scores yet: a save keeps your universe's best" : "";
                    var f = rows[k]; ulong sd; string name = ulong.TryParse(f[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out sd) ? DnaAnd.Core.SeedText.Words(sd, null) : f[0];
                    return (k + 1).ToString().PadLeft(2) + ".  " + Big((long)Num(f[1])).PadRight(14) + Big((long)Num(f[2])).PadRight(11) + Big((long)Num(f[3])).PadRight(13) + f[4].PadRight(8) + name + "   " + f[5];
                }, OffsetX = 8, OffsetY = 34 + (k + 1) * 28, Width = 624, SizePx = 15 });
            }
            _board.Add(new GodLine { Source = () => File.Exists(SidecarFile) ? "Scores and kept genomes go to the side car named in saves/board-sidecar.txt" : "Name a side car program in saves/board-sidecar.txt to share scores and genomes online", OffsetX = 8, OffsetY = 34 + (BoardRows + 1) * 28, Width = 624, SizePx = 14, Dim = true });
            var cx = _board.Add(new GodLine { Tag = "close", Icon = () => "close", Source = () => "", OffsetX = 640 - 40, OffsetY = 6, Width = 34, SizePx = 20 }); cx.Clicked = w => _board.Visible = false;
        }
    }
}
