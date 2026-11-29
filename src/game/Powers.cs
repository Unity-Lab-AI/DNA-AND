// DNA-AND · game · the god's powers: what each costs and whether it can be used now (ROADMAP R11, DESIGN rounds 1-4, 24).
// The 100 powers come from content/game/powers.dnat: each has its tier (T1-T100, weakest to strongest), the stage that unlocks it,
// and a cooldown for the strongest twenty. A power's cost is tier x area x strength, paid from the souls purse (Souls). Costs are
// whole millionths of a soul, worked out in whole numbers, so every machine agrees. This only checks and charges: what a power does
// to the world goes to the world as a power.cast command (docs/COMMANDS-AND-EVENTS.md), and the world's own law applies it.
using System;
using System.Collections.Generic;
using System.Globalization;
using DnaAnd.Core;

namespace DnaAnd.Game
{
    internal sealed class Power
    {
        public string Id, Name; public int Number, Tier, UnlocksAtStage; public bool Cooldown;
    }

    internal sealed class Powers
    {
        /// <summary>The souls one tier costs at the smallest area and strength, in millionths. A starting value, to be balanced
        /// (as DESIGN 132's rates are): T1 at the smallest costs one soul.</summary>
        public const long PerTier = Souls.PerSoul;
        /// <summary>Area and strength are steps 1 to 10 (the power's own slider): cost grows with each, so a T50 power over a wide area
        /// at full strength costs 50 x 10 x 10 = 5,000 souls.</summary>
        public const int MaxStep = 10;
        /// <summary>The cooldown of the twenty strongest powers, in world ticks (30 a second): one minute of play. To be balanced.</summary>
        public const long CooldownTicks = 30 * 60;

        private readonly Dictionary<string, Power> _byId = new Dictionary<string, Power>(StringComparer.Ordinal);
        private readonly Dictionary<string, long> _readyAt = new Dictionary<string, long>(StringComparer.Ordinal);
        public readonly List<Power> All = new List<Power>();

        public Powers(ContentLibrary content)
        {
            foreach (var e in content.OfKind("powers.dnat", "power"))
            {
                var p = new Power { Id = e.Id, Name = e.Name, Number = Int(e, "number"), Tier = Int(e, "tier"), UnlocksAtStage = Int(e, "unlocks-at-stage"), Cooldown = e.Get("cooldown", "no") == "yes" };
                if (p.Tier < 1 || p.Tier > 100) continue;                  // a power with no tier can't be priced: left out, not guessed
                _byId[p.Id] = p; All.Add(p);
            }
            All.Sort((a, b) => a.Number.CompareTo(b.Number));
        }
        private static int Int(ContentEntry e, string key) { int v; return int.TryParse(e.Get(key, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : 0; }

        public Power Get(string id) { Power p; return id != null && _byId.TryGetValue(id, out p) ? p : null; }

        /// <summary>What a power costs: tier x area x strength x PerTier, in millionths of a soul. -1: no such power or a step out of range.</summary>
        public long Cost(string id, int area, int strength)
        {
            var p = Get(id);
            if (p == null || area < 1 || area > MaxStep || strength < 1 || strength > MaxStep) return -1;
            return p.Tier * (long)area * strength * PerTier;
        }

        /// <summary>Why a power can't be used now, or null if it can: unknown, not yet unlocked, cooling down, or too dear.</summary>
        public string WhyNot(string id, int area, int strength, int stageReached, long tick, Souls souls)
        {
            var p = Get(id);
            if (p == null) return "no such power";
            if (p.UnlocksAtStage > stageReached) return "unlocks at stage " + p.UnlocksAtStage;
            long ready; if (p.Cooldown && _readyAt.TryGetValue(p.Id, out ready) && tick < ready) return "cooling down for " + ((ready - tick + 29) / 30) + " s";
            long cost = Cost(id, area, strength);
            if (cost < 0) return "area and strength go from 1 to " + MaxStep;
            if (cost > souls.Purse) return "needs " + (cost / Souls.PerSoul) + " souls, the purse holds " + (souls.Purse / Souls.PerSoul);
            return null;
        }

        /// <summary>Charges a power and starts its cooldown. False (and nothing taken): it can't be used now (see WhyNot).</summary>
        public bool Charge(string id, int area, int strength, int stageReached, long tick, Souls souls)
        {
            if (WhyNot(id, area, strength, stageReached, tick, souls) != null) return false;
            var p = Get(id);
            if (!souls.Spend(Cost(id, area, strength))) return false;
            if (p.Cooldown) _readyAt[p.Id] = tick + CooldownTicks;
            return true;
        }
    }
}
