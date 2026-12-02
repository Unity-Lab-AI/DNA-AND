// DNA-AND · game · the Genebank on this computer: kinds the god keeps (from the gene map), their strands in saves/genebank.txt, one a
// line; the Genebank meteorite brings the newest kept one into a world. The shared online Genebank (the weekly top three) comes later.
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
                File.AppendAllText(GenebankFile, DnaAnd.Sim.PlanetLife.StageOf(sp) + " (kind " + sp.Id + ")\t" + strand + Environment.NewLine);
                return "kept in your Genebank: " + DnaAnd.Sim.PlanetLife.StageOf(sp) + " (kind " + sp.Id + ")";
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
                if (!File.Exists(GenebankFile)) return null;
                var lines = File.ReadAllLines(GenebankFile);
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
        private static int GenebankCount() { try { return File.Exists(GenebankFile) ? File.ReadAllLines(GenebankFile).Length : 0; } catch { return 0; } }
    }
}
