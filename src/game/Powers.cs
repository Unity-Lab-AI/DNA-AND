// DNA-AND · game · the god's powers: what each costs and whether it can be used now (ROADMAP R11, DESIGN rounds 1-4, 24).
// The 100 powers come from content/game/powers.dnat: each has its tier (T1-T100, weakest to strongest) and the stage that unlocks it.
// No cooldowns and no timers (LAW 17, DESIGN 774): a power is held back only by its unlock stage and its cost. A power's cost is
// tier x area x strength, paid from the souls purse (Souls). Costs are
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
        public string Id, Name; public int Number, Tier, UnlocksAtStage;
    }

    internal sealed class Powers
    {
        /// <summary>An incremental climb (DESIGN 778, "its all scaled for game play incrimental build to billions and trilliosn of
        /// itelligent beings"): a tier-1 power at the smallest costs one soul, and each tier costs about 32% more than the one before,
        /// so tier 100 costs a trillion souls (10 to the 12th), before area and strength.</summary>
        public static long TierCost(int tier) { return (long)Math.Round(Math.Pow(10, (Math.Max(1, Math.Min(100, tier)) - 1) * 12.0 / 99.0)) * Souls.PerSoul; }
        /// <summary>Area and strength are steps 1 to 10 (the power's own slider): cost grows with each, up to a hundred times its tier's.</summary>
        public const int MaxStep = 10;
        private readonly Dictionary<string, Power> _byId = new Dictionary<string, Power>(StringComparer.Ordinal);
        public readonly List<Power> All = new List<Power>();

        public Powers(ContentLibrary content)
        {
            foreach (var e in content.OfKind("powers.dnat", "power"))
            {
                var p = new Power { Id = e.Id, Name = e.Name, Number = Int(e, "number"), Tier = Int(e, "tier"), UnlocksAtStage = Int(e, "unlocks-at-stage") };
                if (p.Tier < 1 || p.Tier > 100) continue;                  // a power with no tier can't be priced: left out, not guessed
                _byId[p.Id] = p; All.Add(p);
            }
            All.Sort((a, b) => a.Number.CompareTo(b.Number));
        }
        private static int Int(ContentEntry e, string key) { int v; return int.TryParse(e.Get(key, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? v : 0; }

        public Power Get(string id) { Power p; return id != null && _byId.TryGetValue(id, out p) ? p : null; }

        /// <summary>What a power costs, in souls: its tier's cost x area x strength. -1: no such power or a step out of range.</summary>
        public long Cost(string id, int area, int strength)
        {
            var p = Get(id);
            if (p == null || area < 1 || area > MaxStep || strength < 1 || strength > MaxStep) return -1;
            return TierCost(p.Tier) * area * strength;
        }

        /// <summary>Why a power can't be used now, or null if it can: unknown, not yet unlocked, or too dear. Never "wait": no timers.</summary>
        public string WhyNot(string id, int area, int strength, int stageReached, Souls souls)
        {
            var p = Get(id);
            if (p == null) return "no such power";
            if (p.UnlocksAtStage > stageReached) return "unlocks at stage " + p.UnlocksAtStage;
            long cost = Cost(id, area, strength);
            if (cost < 0) return "area and strength go from 1 to " + MaxStep;
            if (cost > souls.Purse) return "needs " + (cost / Souls.PerSoul) + " souls, the purse holds " + (souls.Purse / Souls.PerSoul);
            return null;
        }

        /// <summary>Charges a power. False (and nothing taken): it can't be used now (see WhyNot).</summary>
        public bool Charge(string id, int area, int strength, int stageReached, Souls souls)
        {
            if (WhyNot(id, area, strength, stageReached, souls) != null) return false;
            return souls.Spend(Cost(id, area, strength));
        }
    }
}
