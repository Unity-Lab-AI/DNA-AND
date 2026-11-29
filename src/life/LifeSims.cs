// DNA-AND · simulation · the life of every open world, on the one world: each world PlanetSims keeps open gets its own
// PlanetLife, stepped by the tick after the world's ground, by the years that world itself lived (its own clock). Its
// events (species, stages, census, deaths) go out on the world's events under the world's frame, and its star's death
// ends it. Saved with the world (LIFS), so a replay is exact in life too.
using System;
using System.Collections.Generic;
using DnaAnd.Core;

namespace DnaAnd.Sim
{
    internal sealed class LifeSims : ISavedSim
    {
        private sealed class Lives { public PlanetLife Life; public double Stepped; public ulong System; }
        private readonly PlanetSims _worlds;
        private readonly SortedDictionary<ulong, Lives> _lives = new SortedDictionary<ulong, Lives>();
        private readonly Dictionary<ulong, Chunk> _waiting = new Dictionary<ulong, Chunk>();

        /// <summary>Life riding on <paramref name="worlds"/>: add it to the world after them.</summary>
        public LifeSims(PlanetSims worlds) { _worlds = worlds; }

        public PlanetLife Get(ulong frame) { Lives l; return _lives.TryGetValue(frame, out l) ? l.Life : null; }
        /// <summary>Opens and lets go of life as the worlds open and close: <paramref name="systemOf"/> gives a world's star system
        /// frame, <paramref name="groundOf"/> its ground. Add this to the world after its PlanetSims.</summary>
        public void Hook(Func<ulong, ulong> systemOf, Func<PlanetWorld, Func<double, double, double, double>> groundOf)
        {
            _worlds.Opened = (w, p) => Open(w, p, systemOf(p.Frame), groundOf(p));
            _worlds.Closed = f => Close(f);
        }


        /// <summary>Gives an open world its life (dead until the first spark), heard by the game, ending with its star.</summary>
        public PlanetLife Open(WorldState w, PlanetWorld world, ulong systemFrame, Func<double, double, double, double> groundAt)
        {
            Lives l;
            if (_lives.TryGetValue(world.Frame, out l)) return l.Life;
            var life = new PlanetLife(groundAt, world.Spec.Seed ^ 0x4C494645UL) { Events = w.Events, Frame = world.Frame, SystemFrame = systemFrame, EventTick = w.Tick };
            l = new Lives { Life = life, Stepped = world.Lived, System = systemFrame };
            Chunk saved;
            if (_waiting.TryGetValue(world.Frame, out saved)) { ReadInto(l, saved); _waiting.Remove(world.Frame); }
            life.Weather = world.Weather; life.Surface = world.Surface;   // (the world's own weather and ground feed it: upwelling, soil, river mud)
            life.HearStar(w.Events);
            world.Life = life;
            _lives[world.Frame] = l;
            return life;
        }

        /// <summary>Lets a world's life go (with the world, when it closes); it is kept for the save until then.</summary>
        public void Close(ulong frame) { _lives.Remove(frame); _waiting.Remove(frame); }

        public void Tick(WorldState w, long tick, double years)
        {
            foreach (var kv in _lives)
            {
                var world = _worlds.Get(kv.Key); var l = kv.Value;
                if (world == null) continue;                                 // its world is closed: its life waits with it
                double lived = world.Lived - l.Stepped;
                if (lived <= 0) continue;
                l.Life.EventTick = tick; l.Life.Step(lived); l.Stepped = world.Lived;
                l.Life.EventTick = tick + 1;                                 // (what hits it after its step, a disaster heard at the tick's end, is told on the next tick)
            }
        }

        /// <summary>Every world's life, in frame order ("LIFS" v1): frame, star system, years stepped, its LIFE chunk.</summary>
        public Chunk Save()
        {
            var ms = new System.IO.MemoryStream(); var o = new System.IO.BinaryWriter(ms);
            o.Write(_lives.Count + _waiting.Count);
            foreach (var kv in _lives) Write(o, kv.Key, kv.Value.System, kv.Value.Stepped, kv.Value.Life.Save());
            foreach (var kv in new SortedDictionary<ulong, Chunk>(_waiting)) { o.Write(kv.Key); Raw(o, kv.Value); }
            o.Flush();
            return new Chunk { Name = "LIFS", Version = 1, Data = ms.ToArray() };
        }

        public void Load(Chunk c)
        {
            if (c.Name != "LIFS" || c.Version > 1) throw new System.IO.InvalidDataException("not a worlds' life chunk this game can read");
            var r = new System.IO.BinaryReader(new System.IO.MemoryStream(c.Data));
            _lives.Clear(); _waiting.Clear();
            int n = r.ReadInt32();
            for (int i = 0; i < n; i++) { ulong f = r.ReadUInt64(); _waiting[f] = ReadRaw(r); }   // given back as each world opens
        }

        // a waiting world's life: system, years stepped, then its LIFE chunk
        private static void Write(System.IO.BinaryWriter o, ulong frame, ulong system, double stepped, Chunk life)
        {
            o.Write(frame);
            var ms = new System.IO.MemoryStream(); var b = new System.IO.BinaryWriter(ms);
            b.Write(system); b.Write(stepped); b.Write(life.Version); b.Write(life.Data.Length); b.Write(life.Data); b.Flush();
            Raw(o, new Chunk { Name = "LIFW", Version = 1, Data = ms.ToArray() });
        }
        private static void Raw(System.IO.BinaryWriter o, Chunk c) { o.Write(c.Data.Length); o.Write(c.Data); }
        private static Chunk ReadRaw(System.IO.BinaryReader r) { int n = r.ReadInt32(); return new Chunk { Name = "LIFW", Version = 1, Data = r.ReadBytes(n) }; }
        private static void ReadInto(Lives l, Chunk c)
        {
            var r = new System.IO.BinaryReader(new System.IO.MemoryStream(c.Data));
            l.System = r.ReadUInt64(); l.Stepped = r.ReadDouble();
            uint v = r.ReadUInt32(); int n = r.ReadInt32();
            l.Life.Load(new Chunk { Name = "LIFE", Version = v, Data = r.ReadBytes(n) });
            l.Life.SystemFrame = l.System;
        }
    }
}
