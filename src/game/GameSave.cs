// DNA-AND · game · one whole game in one save file (R13): the world (WRLD), its history as a replay (RPLY), every sim's own chunk
// (stars STRS, gas GASS, and the rest as they come), and the god's own state (GAME), written through SaveFile (v2: a CRC on every
// chunk, written whole). A save belongs to one seed. Reading it back gives the world and the game as they were; the sims' chunks are
// handed back by name for their owners to load. No timers anywhere (LAW 17): saving is the player's choice, autosave the program's.
using System;
using System.Collections.Generic;
using System.IO;
using DnaAnd.Core;

namespace DnaAnd.Game
{
    internal static class GameSave
    {
        /// <summary>Writes the whole game. <paramref name="simChunks"/>: every sim's own save chunk (StarSims.Save(), GasSims.Save()...).</summary>
        public static void Write(string path, WorldState world, GameState game, IEnumerable<Chunk> simChunks, string engine, ulong contentHash)
        {
            if (world == null || game == null) throw new ArgumentNullException(world == null ? "world" : "game");
            var chunks = new List<Chunk> { world.ToChunk(), Replay.Of(world, engine, contentHash).ToChunk() };
            var names = new HashSet<string>(StringComparer.Ordinal) { "WRLD", "RPLY", "GAME" };
            if (simChunks != null)
                foreach (var c in simChunks)
                {
                    if (c == null) continue;
                    if (!names.Add(c.Name)) throw new InvalidOperationException("two chunks named " + c.Name + " in one save");
                    chunks.Add(c);
                }
            var ms = new MemoryStream(); var o = new BinaryWriter(ms); game.Write(o); o.Flush();
            chunks.Add(new Chunk { Name = "GAME", Version = 2, Data = ms.ToArray() });
            SaveFile.Write(path, chunks);
        }

        /// <summary>What a save holds: the world, the god's state, and every other chunk by name (for the sims to load).</summary>
        internal sealed class Loaded
        {
            public WorldState World; public GameState Game; public Replay Replay;
            public readonly Dictionary<string, Chunk> Sims = new Dictionary<string, Chunk>(StringComparer.Ordinal);
        }

        /// <summary>Reads a whole game. <paramref name="register"/> registers the world's command kinds (Engine.Register and the game's),
        /// as for a new world. Refuses a save made by another engine or against other content, as a replay is refused.</summary>
        public static Loaded Read(string path, ContentLibrary content, Action<WorldState> register, string engine, ulong contentHash, Action<string> log)
        {
            var all = SaveFile.Read(path);
            Chunk wrld = null, rply = null, gam = null; var loaded = new Loaded();
            foreach (var c in all)
            {
                if (c.Name == "WRLD") wrld = c; else if (c.Name == "RPLY") rply = c; else if (c.Name == "GAME") gam = c; else loaded.Sims[c.Name] = c;
            }
            if (wrld == null) throw new InvalidDataException("this save has no world in it");
            if (rply != null)
            {
                loaded.Replay = Replay.FromChunk(rply);
                string why = loaded.Replay.Refuses(engine, contentHash);
                if (why != null) throw new InvalidDataException("this save can't be opened here: " + why);
            }
            loaded.World = WorldState.FromChunk(wrld, loaded.Replay != null ? loaded.Replay.Commands : new List<Command>());
            if (register != null) register(loaded.World);
            loaded.Game = new GameState(loaded.World, content, log);
            if (gam != null)
            {
                if (gam.Version > 2) throw new InvalidDataException("this save's game is from a newer program (game version " + gam.Version + ")");
                loaded.Game.Read(new BinaryReader(new MemoryStream(gam.Data)));
            }
            return loaded;
        }
    }
}
