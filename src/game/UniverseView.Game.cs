// DNA-AND · game · the game riding the one world: the god's state (souls, powers, milestones, score) hears the world from its
// first tick, and every world the view opens gets its life (LifeSims), stepped on the world after the ground, ending with its
// star. The view's own seam (GameAttach) calls this once, as the world is made.
using System;
using DnaAnd.Game;
using DnaAnd.Sim;

namespace DnaAnd.Shell
{
    internal sealed partial class UniverseView
    {
        /// <summary>The god's state for this world.</summary>
        public GameState Game { get; private set; }
        /// <summary>The life of every open world.</summary>
        public LifeSims Life { get; private set; }

        partial void GameAttach()
        {
            Game = new GameState(World, _content, ZoomLog);
            Life = new LifeSims(Planets);
            Life.Hook(f => { var b = World.Get(f); return b != null && b.Parent != null ? b.Parent.Id : 0UL; },
                      p => { var gr = _ground; return (x, y, z) => gr.GroundAt(x, y, z); });   // (opened as the view opens the world you are at: that ground)
            World.AddSim(Life);
        }
    }
}
