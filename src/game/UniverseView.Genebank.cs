// DNA-AND · game · the Genebank on this computer: kinds the god keeps (from the gene map), their strands in saves/genebank.txt, one a
// line; the Genebank meteorite brings a kept one into a world. The shared Genebank goes through the board's side car: each kept kind is
// handed to it (a line starting "genebank", with this universe's best score so the service can pick the week's top players), and any
// genomes it brings back, written one a line to saves/genebank-online.txt in the same form, join the meteorite's list after your own.
using System;
using System.IO;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        private static string GenebankFile { get { return Path.Combine(SavesDir, "genebank.txt"); } }

        private string KeepInGenebank()
        {
            var sp = _geneKind; if (sp == null) return "scan a kind first (Gene scan)";
            try
            {
                Directory.CreateDirectory(SavesDir);
                string strand = DnaAnd.Sim.Dna.Write(sp.G).ToString();
                string name = DnaAnd.Sim.PlanetLife.StageOf(sp) + " (kind " + sp.Id + ")";
                File.AppendAllText(GenebankFile, name + "\t" + strand + Environment.NewLine);
                SendToSidecar(new[] { "genebank", name, strand, World != null ? World.Seed.ToString("X") : "", Game != null ? Game.Score.Total.ToString("R", System.Globalization.CultureInfo.InvariantCulture) : "0" });
                return "kept in your Genebank: " + name;
            }
            catch (Exception e) { return "couldn't keep it: " + e.Message; }
        }

        /// <summary>Which kept genome the next meteorite brings (TODO "Bringing a Genebank genome into a world by meteorite": choosing which):
        /// counted from the newest, 0 the newest; stepped by a click on the gene map's Genebank line.</summary>
        private static int _genebankPick;
        private static DnaAnd.Sim.Genome? GenebankNewest()
        {
            try
            {
                var lines = GenebankLines(); if (lines.Length == 0) return null;
                int skip = lines.Length > 0 ? _genebankPick % Math.Max(1, lines.Length) : 0;
                for (int i = lines.Length - 1; i >= 0; i--)
                {
                    if (skip-- > 0) continue;
                    var f = lines[i].Split('\t'); if (f.Length < 2 || f[1].Length < 8) continue;
                    return DnaAnd.Sim.Dna.Parse(f[1]).Read(new DnaAnd.Sim.Genome { Size = 0.3f, Speed = 0.1f, Graze = 0.7f, R = 0.6f, G = 0.6f, B = 0.6f });
                }
            }
            catch { }
            return null;
        }
        private static string GenebankOnlineFile { get { return Path.Combine(SavesDir, "genebank-online.txt"); } }
        /// <summary>Every genome the meteorite can bring: the online ones first (so counted from the end, your own come first), then your own.</summary>
        private static string[] GenebankLines()
        {
            var o = new System.Collections.Generic.List<string>();
            try { if (File.Exists(GenebankOnlineFile)) o.AddRange(File.ReadAllLines(GenebankOnlineFile)); } catch { }
            try { if (File.Exists(GenebankFile)) o.AddRange(File.ReadAllLines(GenebankFile)); } catch { }
            o.RemoveAll(l => l.Trim().Length == 0); return o.ToArray();
        }
        private static int GenebankCount() { return GenebankLines().Length; }
    }
}
