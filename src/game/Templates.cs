// DNA-AND · game · planet templates: the 100 kinds of world a god can seed (content/game/planet-templates.dnat). Earth is open from
// the start; every other template opens when the powers its life needs to live there are open (its needs-powers), as the creator
// set: "unlocking powers opf the hununundred or so we have allow u to make life  better able to live depending what type of life it
// is needs diffent things". Nothing is timed: a template opens with the stage that opens its last needed power.
using System;
using System.Collections.Generic;
using DnaAnd.Core;

namespace DnaAnd.Game
{
    internal sealed class PlanetTemplate
    {
        public string Id, Name, Says; public int Number; public readonly List<string> Needs = new List<string>();
    }

    internal sealed class Templates
    {
        public readonly List<PlanetTemplate> All = new List<PlanetTemplate>();
        private readonly Powers _powers;

        public Templates(ContentLibrary content, Powers powers)
        {
            _powers = powers;
            foreach (var e in content.OfKind("planet-templates.dnat", "template"))
            {
                int n; int.TryParse(e.Get("number", "0"), out n);
                var t = new PlanetTemplate { Id = e.Id, Name = e.Name, Says = e.Get("says", ""), Number = n };
                foreach (var p in e.Get("needs-powers", "").Split(',')) { string id = p.Trim(); if (id.Length > 0) t.Needs.Add(id); }
                All.Add(t);
            }
            All.Sort((a, b) => a.Number.CompareTo(b.Number));
        }

        /// <summary>The stage that opens it: the latest stage among the powers it needs (1 for Earth or a template needing none).</summary>
        public int OpensAt(PlanetTemplate t)
        {
            int at = 1;
            foreach (var id in t.Needs) { var p = _powers.Get(id); if (p != null) at = Math.Max(at, p.UnlocksAtStage); }
            return at;
        }

        public bool IsOpen(PlanetTemplate t, int stageReached) { return OpensAt(t) <= stageReached; }

        public int OpenCount(int stageReached) { int n = 0; foreach (var t in All) if (IsOpen(t, stageReached)) n++; return n; }
    }
}
