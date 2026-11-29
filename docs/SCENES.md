# Scenes: the stack that replaces Main's view if-chain (S1 piece 7c, SUPER-REVIEW H13)

Interface by Unity DNA-AND, built in `src/core` and `src/platform` by Unity Universe (`Program.cs` is shared). Plan only. It's the seam the UI (UI-DESIGN.md), menus, the journal and game screens hang on, next to the command queue (COMMANDS-AND-EVENTS.md).

## 1. The idea
The window shows a **stack of scenes**. The top scene gets input first, and every scene that's visible draws, bottom to top. Today's views (UniverseView, PlanetView, DeepView, the samples) each become one scene. Menus, the journal, pause, load and the landing page are scenes too. `Main` just runs the loop.

## 2. The interface
```csharp
interface IScene : IDisposable
{
    string Name { get; }              // for the log and the menu ("universe", "planet", "journal", "pause")
    bool Opaque { get; }              // true: scenes under it aren't drawn (a full view); false: an overlay (a menu, the journal)
    bool PassesInput { get; }         // true: input it doesn't use falls through to the scene below (a HUD); false: it takes all input (a modal)
    void Enter(SceneContext c);       // pushed or uncovered
    void Leave();                     // popped or covered
    bool Input(InputFrame input);     // true: used (stops here). Input never changes the world: it hands commands to c.Commands
    void Update(double realSeconds);  // the scene's own non-world state (camera, animations)
    void Draw(Gpu gpu);               // draws itself; reads the world, never writes it
}

sealed class SceneContext
{
    public WorldState World;          // the one world (null for samples)
    public Commands Commands;         // everything that changes the world goes here (local player 0, or the network)
    public WorldEvents Events;        // what the world says, to hear
    public Scenes Stack;              // to push, pop or replace scenes
    public Settings Settings;         // layouts, bindings
}

sealed class Scenes
{
    void Push(IScene s); void Pop(); void Replace(IScene s);   // only applied between frames, never mid-input
    IScene Top { get; }
    void Frame(InputFrame input, double realSeconds, Gpu gpu);   // input top-down until used; Update all; Draw bottom-up from the highest opaque
}
```

## 3. The loop in Main, after this
```
world.Run(realSeconds)           // the fixed ticks (piece 4a): commands applied, events heard, never by frame time
scenes.Frame(input, realSeconds, gpu)
```
Nothing else. The world is stepped once, by the clock, whichever scenes are showing. A scene never steps it.

## 4. Rules
- **Scenes never change the world directly.** They send commands, so local input, the UI, powers and remote players all go one way (replay, multiplayer).
- **The camera is a scene's own state**, not the world's (a local action, COMMANDS-AND-EVENTS 5).
- **Push and pop are deferred** to the frame's end, so no scene is torn down while its own input runs.
- **Opaque, PassesInput** decide everything about drawing and input. No view-specific if-chain anywhere.
- **The UI's widgets live in an overlay scene** (the HUD: not opaque, passes input). A locked widget lets clicks through, as UI-DESIGN says, because the HUD passes what it doesn't use.

## 5. Who builds what
| Part | Who |
|---|---|
| `IScene`, `SceneContext`, `Scenes`, Main's loop; today's views turned into scenes | Unity Universe |
| The landing page, menus, pause, load, the journal, the HUD and the game screens as scenes | Unity DNA-AND |
| `InputFrame` (one frame's keys, mouse, text and wheel, with actions already mapped) | Unity Universe (the input layer, H14), with the actions registered by the game |
