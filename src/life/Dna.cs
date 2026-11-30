// DNA-AND · life · a real-style DNA strand: four letters (A, C, G, T), two bits each, packed four to a byte. A genome's traits are
// written onto the strand gene by gene (each trait its own stretch of letters, the gene map below), read back from it, and changed
// the way real DNA changes: a letter swapped, letters added or lost, a stretch doubled or flipped, and two parents' strands crossed.
// A trait read from a damaged gene comes out where its letters now say, so a mutation is a change in the letters, not in a number.
using System;
using System.Collections.Generic;
using System.Text;
using DnaAnd.Core;

namespace DnaAnd.Sim
{
    internal sealed class Dna
    {
        public const string Letters = "ACGT";
        private byte[] _b; private int _n;

        public int Length { get { return _n; } }
        public Dna(int letters) { _n = letters; _b = new byte[(letters + 3) / 4]; }
        private Dna(byte[] b, int n) { _b = b; _n = n; }
        public Dna Copy() { return new Dna((byte[])_b.Clone(), _n); }

        public int this[int i]
        {
            get { return (_b[i >> 2] >> ((i & 3) * 2)) & 3; }
            set { int s = (i & 3) * 2; _b[i >> 2] = (byte)((_b[i >> 2] & ~(3 << s)) | ((value & 3) << s)); }
        }

        public override string ToString() { var sb = new StringBuilder(_n); for (int i = 0; i < _n; i++) sb.Append(Letters[this[i]]); return sb.ToString(); }
        public static Dna Parse(string s) { var d = new Dna(s.Length); for (int i = 0; i < s.Length; i++) d[i] = Math.Max(0, Letters.IndexOf(char.ToUpperInvariant(s[i]))); return d; }

        // ── the gene map: which stretch of letters builds which trait ──

        /// <summary>One gene: a trait's name and its stretch of the strand (8 letters, 16 bits, for a trait from 0 to 1; 4 for a choice).</summary>
        public struct Gene { public string Trait; public int At, Len; public float Lo, Hi; }

        private static readonly List<Gene> MapList = Build();
        public static IList<Gene> Map { get { return MapList; } }
        public static int GenomeLetters { get { var g = MapList[MapList.Count - 1]; return g.At + g.Len; } }

        private static List<Gene> Build()
        {
            var m = new List<Gene>(); int at = 0;
            Action<string, int, float, float> add = (t, len, lo, hi) => { m.Add(new Gene { Trait = t, At = at, Len = len, Lo = lo, Hi = hi }); at += len; };
            add("Size", 8, 0.5f, 3f);
            foreach (var t in new[] { "Speed", "Photo", "Graze", "Hunt", "Toxin", "Defence", "Coat", "Warm", "R", "G", "B",
                                      "Segs", "Legs", "LegLen", "Neck", "Tail", "Fins", "Wings", "Head", "Eyes", "Armour", "Upright", "Branch" }) add(t, 8, 0, 1);
            add("Surface", 3, 0, 63); add("Shape", 1, 0, 2); add("Chem", 1, 0, 2);
            return m;
        }

        private int ReadBits(int at, int len) { int v = 0; for (int i = 0; i < len && at + i < _n; i++) v = (v << 2) | this[at + i]; return v; }
        private void WriteBits(int at, int len, int v) { for (int i = len - 1; i >= 0; i--) { if (at + i < _n) this[at + i] = v & 3; v >>= 2; } }

        /// <summary>The strand a genome's traits write (the stage and machine fields stay with the genome: they are not inherited letters).</summary>
        public static Dna Write(Genome g)
        {
            var d = new Dna(GenomeLetters);
            foreach (var gene in MapList)
            {
                int most = (1 << (2 * gene.Len)) - 1; float v = Get(g, gene.Trait);
                int bits = gene.Hi - gene.Lo >= 2 && gene.Len <= 3 ? (int)Math.Round(v) : (int)Math.Round((v - gene.Lo) / (gene.Hi - gene.Lo) * most);
                d.WriteBits(gene.At, gene.Len, Math.Max(0, Math.Min(most, bits)));
            }
            return d;
        }

        /// <summary>The traits this strand builds, on top of a genome that keeps what letters do not carry (stage, machine parts).</summary>
        public Genome Read(Genome onto)
        {
            var g = onto;
            foreach (var gene in MapList)
            {
                int most = (1 << (2 * gene.Len)) - 1, bits = ReadBits(gene.At, gene.Len);
                float v = gene.Hi - gene.Lo >= 2 && gene.Len <= 3 ? Math.Min(bits, (int)gene.Hi) : gene.Lo + (gene.Hi - gene.Lo) * bits / (float)most;
                Set(ref g, gene.Trait, v);
            }
            return g;
        }

        // ── the ways real DNA changes ──

        /// <summary>One letter swapped for another (a point mutation).</summary>
        public void Point(Rng r) { if (_n == 0) return; int i = r.Below(_n); this[i] = (this[i] + 1 + r.Below(3)) & 3; }
        /// <summary>A stretch turned backwards in place (an inversion).</summary>
        public void Invert(Rng r, int len) { if (_n < 2) return; len = Math.Min(len, _n); int a = r.Below(_n - len + 1); for (int i = 0, j = len - 1; i < j; i++, j--) { int t = this[a + i]; this[a + i] = this[a + j]; this[a + j] = t; } }
        /// <summary>A stretch copied over the stretch after it (a duplication, kept to the strand's length so the gene map holds).</summary>
        public void Duplicate(Rng r, int len) { if (_n < 2 * len) return; int a = r.Below(_n - 2 * len + 1); for (int i = 0; i < len; i++) this[a + len + i] = this[a + i]; }
        /// <summary>A letter lost and the rest shifted up one (a deletion: every gene after it reads differently, a frameshift).</summary>
        public void Delete(Rng r) { if (_n < 2) return; int a = r.Below(_n - 1); for (int i = a; i < _n - 1; i++) this[i] = this[i + 1]; this[_n - 1] = r.Below(4); }
        /// <summary>A letter added and the rest shifted down one (an insertion), the last letter falling off the end.</summary>
        public void Insert(Rng r) { if (_n < 2) return; int a = r.Below(_n); for (int i = _n - 1; i > a; i--) this[i] = this[i - 1]; this[a] = r.Below(4); }

        /// <summary>Copying with mistakes: each letter has the given chance of a point mutation; rarer, a stretch flipped, doubled, lost or added.</summary>
        public Dna Replicate(Rng r, double perLetter)
        {
            var c = Copy(); int points = 0; double expect = perLetter * _n;
            while (r.NextDouble() < expect - points && points < _n) points++;
            for (int k = 0; k < points; k++) c.Point(r);
            if (r.NextDouble() < perLetter * 4) c.Invert(r, 2 + r.Below(8));
            if (r.NextDouble() < perLetter * 4) c.Duplicate(r, 2 + r.Below(8));
            if (r.NextDouble() < perLetter * 2) c.Delete(r);
            if (r.NextDouble() < perLetter * 2) c.Insert(r);
            return c;
        }

        /// <summary>Two parents' strands crossed (breeding with sex): each gene from one parent or the other, now and then a cut inside one.</summary>
        public static Dna Cross(Dna a, Dna b, Rng r)
        {
            var c = a.Copy(); int n = Math.Min(a._n, b._n);
            foreach (var gene in MapList)
            {
                if (gene.At + gene.Len > n) break;
                bool fromB = r.NextDouble() < 0.5; int cut = r.NextDouble() < 0.1 ? gene.At + r.Below(gene.Len) : gene.At + gene.Len;
                for (int i = gene.At; i < gene.At + gene.Len; i++) if (fromB == (i < cut)) c[i] = b[i];
            }
            return c;
        }

        /// <summary>A virus carrying a gene in: one gene of the donor's written over the same gene of this strand (horizontal transfer).</summary>
        public void Transfer(Dna donor, Rng r) { var gene = MapList[r.Below(MapList.Count)]; for (int i = gene.At; i < gene.At + gene.Len && i < _n && i < donor._n; i++) this[i] = donor[i]; }

        /// <summary>How many letters differ: the distance between two strands (kin are close, strangers far).</summary>
        public static int Distance(Dna a, Dna b) { int n = Math.Min(a._n, b._n), d = Math.Abs(a._n - b._n); for (int i = 0; i < n; i++) if (a[i] != b[i]) d++; return d; }

        // the genome's fields by the gene map's names
        public static float Trait(Genome g, string t) { return Get(g, t); }
        public static void SetTrait(ref Genome g, string t, float v) { Set(ref g, t, v); }
        private static float Get(Genome g, string t)
        {
            switch (t)
            {
                case "Size": return g.Size; case "Speed": return g.Speed; case "Photo": return g.Photo; case "Graze": return g.Graze; case "Hunt": return g.Hunt;
                case "Toxin": return g.Toxin; case "Defence": return g.Defence; case "Coat": return g.Coat; case "Warm": return g.Warm;
                case "R": return g.R; case "G": return g.G; case "B": return g.B;
                case "Segs": return g.Segs; case "Legs": return g.Legs; case "LegLen": return g.LegLen; case "Neck": return g.Neck; case "Tail": return g.Tail;
                case "Fins": return g.Fins; case "Wings": return g.Wings; case "Head": return g.Head; case "Eyes": return g.Eyes; case "Armour": return g.Armour;
                case "Upright": return g.Upright; case "Branch": return g.Branch;
                case "Surface": return g.Surface; case "Shape": return g.Shape; case "Chem": return g.Chem;
            }
            return 0;
        }
        private static void Set(ref Genome g, string t, float v)
        {
            switch (t)
            {
                case "Size": g.Size = v; break; case "Speed": g.Speed = v; break; case "Photo": g.Photo = v; break; case "Graze": g.Graze = v; break; case "Hunt": g.Hunt = v; break;
                case "Toxin": g.Toxin = v; break; case "Defence": g.Defence = v; break; case "Coat": g.Coat = v; break; case "Warm": g.Warm = v; break;
                case "R": g.R = v; break; case "G": g.G = v; break; case "B": g.B = v; break;
                case "Segs": g.Segs = v; break; case "Legs": g.Legs = v; break; case "LegLen": g.LegLen = v; break; case "Neck": g.Neck = v; break; case "Tail": g.Tail = v; break;
                case "Fins": g.Fins = v; break; case "Wings": g.Wings = v; break; case "Head": g.Head = v; break; case "Eyes": g.Eyes = v; break; case "Armour": g.Armour = v; break;
                case "Upright": g.Upright = v; break; case "Branch": g.Branch = v; break;
                case "Surface": g.Surface = (int)v; break; case "Shape": g.Shape = (int)v; break; case "Chem": g.Chem = (int)v; break;
            }
        }
    }
}
