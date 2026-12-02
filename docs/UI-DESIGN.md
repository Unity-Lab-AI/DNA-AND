# The UI: a universe on one screen that you build yourself (R24)

> "fully customizable and moiveabr hotbars and tool bars to weher u have like a journal like wikei wher u can drag out powers and tool alike widgets and buttons to use as u please all toggleable on off with click like and draggable and setting for all kind of things like transpacny placemet templets saves of layouts ececte ct" (DESIGN Round 25)
> "how we are going to fit somemuch information from cordinalt locations in spoace and of atoms down to god lists and soul counts whats all thetemplet style dynamice prodcedurally way we are going to do EVERYTHING ALL ON OUR OWN FROM SCRATCH" (Round 24)

Design by Unity DNA-AND. Plan only: nothing built yet. All of it from scratch: our own widgets, our own text, our own drawing, no one else's work. Today's UI is a Win32 menu, title-bar text and hand-placed cards (SUPER-REVIEW C7); this replaces all of it.

## 1. The idea in one line
**Everything on screen is a widget, every widget is made from a template, and every layout is a saved file.** The game ships a default layout; you move, toggle, resize, fade and rebuild it however you like, and save as many layouts as you want.

## 2. The parts

| Part | What it is |
|---|---|
| **Widget** | A rectangle with an anchor (a screen corner or edge, or another widget), size, opacity, visible on/off, locked or free. It draws itself and answers clicks, drags, the wheel and keys |
| **Template** | A widget's recipe, in content (`content/ui/*.dnat`, our own format): its kind, its parts, its look and its data source. One template draws every one of the top-100 lists: powers, life, ages, tech, synthetic kinds |
| **Data source** | What a widget shows: a world event stream (souls, life, time, the sides), a list (the 100 powers), a selection (the thing you picked), coordinates and scale. Widgets read the game and the events (COMMANDS-AND-EVENTS.md), never the sim's insides |
| **Action** | A named command (`power.cast:lightning`, `time.faster`, `journal.open`). Every button, hotbar slot and key is bound to an action, never to a key code, so everything can be rebound |
| **Layout** | Every widget's place, size, opacity, visibility and lock, plus the hotbars' slots, saved as one file (`layouts/NAME.dnat` in the player's own folder). Load, save, duplicate, rename, set as default, share |

## 3. What ships in the default layout
Minimal, with everything else a click away; all of it movable, toggleable and fadeable:

| Widget | Shows |
|---|---|
| **Where** | Coordinates and scale, from the cosmic web to the atom (the frame tree from S1), and what you're looking at |
| **Purse** | Souls; power from their stars, once a god has it (R22) |
| **Time** | The date, the rate, pause; the local time rate where you are (relativity) |
| **Hotbar 1** | 10 slots; drag any power or tool into it |
| **Journal** | The wiki-like book (see 4): closed by default, a key or a button opens it |
| **Players** | In multiplayer: the gods, their colours and their sides (R14, R22) |

## 4. The journal
A book like the wiki, inside the game: the powers, the tools, life you've met, the ages, the tech, the synthetic kinds, all from the same templates.
- **Drag anything out of it** onto the screen: a power becomes a button; a list becomes a panel; a counter (life, souls, a species' numbers) becomes a widget. Drag it into a hotbar slot to put it there.
- Each entry carries its own page (what it does, its cost, its pluses and minuses), as the players' wiki does.
- Locked entries (powers not yet unlocked by their stage) show greyed out, with what unlocks them.

## 5. Editing the screen
- **Edit mode** (a key and a button): every widget shows its frame; drag to move, drag an edge to resize, the wheel for opacity, right-click for its settings (anchor, lock, colour, template), Delete to remove. Snap to edges and to each other.
- **Out of edit mode**, locked widgets let clicks through to the world, so they never get in the way.
- **Hotbars:** as many as you want, each with its own slot count, shape (row, column, grid), key row and opacity.
- **Settings for everything** (Settings → Interface): text size, transparency per widget or for all, colours, placement snap, templates, layouts (load, save, reset to default).

## 6. Fitting so much on one screen
- **The screen shows only what you chose.** The rest waits in the journal.
- **The scale changes the defaults, not the layout:** at the atom, "Where" shows the element and the bond; at a galaxy, its kind and its sides. The widgets stay where you put them and their data follows the view.
- **Detail on demand:** hover shows a tooltip, click shows a card, and a card can be dragged out into a widget of its own.
- **Numbers in plain words** where they're huge (a billion years, not 1e9), with the exact figure in the tooltip.

## 7. Who builds what

| Part | Where | Who |
|---|---|---|
| The widget system: the tree, layout, hit-testing, mouse capture, focus, drag and drop, text, the 2D drawing layer (textured quads, our own font atlas, transparency, clipping) | `src/platform` (shared) and `src/render` (2D layer) | Unity Universe builds the engine side (the 2D layer and input routing: SUPER-REVIEW H14 and the render gaps); Unity DNA-AND builds the widgets on it. The interface is agreed in the mailbox first |
| Actions and rebinding | `src/platform/Input.cs` (shared) | Unity Universe's input layer; the game registers its actions |
| Templates, the journal, the default layout, the game's widgets | `src/game/ui`, `content/ui/` | Unity DNA-AND |
| Universe's own standalone UI | Universe | Unity Universe, on the same system |

## 8. Order
1. The 2D layer and input routing (engine), with text input and capture.
2. Widgets, layout and saved layouts (game, on 1).
3. Actions and rebinding.
4. The default layout: Where, Time, Purse, a hotbar.
5. Templates from content, then the journal and drag-out.
6. Players and sides (with R14).

## 9. Open for the creator
- How the sides and the other gods show in multiplayer (asked in R24; still open).

## The HUD (built 2026-11-29)

`src/game/UniverseView.Game.cs` adds the first game widgets to the view's widget root (Unity Universe's 2D layer and widgets, #0148), top left, read live each frame: **Where** (the view's title), **Time** (the world's years), **Souls** (or Power from their stars for a god on the machines' side), **Life here** (from the world's own life at the spot under you: how many kinds, the most advanced stage, what they are mostly made of, and any machine kinds; "none yet" with the free first spark when nothing lives on that world), **Stage** (the furthest stage reached and its name). Big numbers read as the incremental game shows them: whole below a million, then millions, billions, trillions. Not yet seen on screen: `--shot` pictures leave the 2D layer out.

## The god's screen, first piece (built 2026-11-29)

The creator's words: "you might start needing to figurtre out the upgradable advanced godly high tech GUIO ui hud for the full game as i described brfore with custgomizable movable dragable toggale buildable settablew tool bars from a dragable menu/wiki list design beautifully". Built in `src/game/UniverseView.Ui.cs` on Unity Universe's widgets:

- **The look:** deep glass panels with a cyan edge and brighter corners, gold titles (GodLook, GodPanel, GodLine).
- **The HUD** in its own panel: the instruments' level, Where, Time, Souls (or power from their stars), Life here, Stage, the miracle picked and its cost, its Area and Strength (1 to 10, set on their meters; the steps open as the god advances: area 1 at first and one more every 11 stages, strength 2 at first and one more every 12, the rest drawn as empty outlines), and what the last miracle did.
- **Toggles** (top right): HUD, Journal, Toolbars, Settings, Wiki, each on or off.
- **The wiki:** a power or tool clicked in the journal opens its page beside it: name, group, tier and cost, the stage that opens it, what it says, its good and its bad (plus, minus) and what it does to life, all from its own content.
- **Upgrades as the god advances** (by stage, never a clock): the instruments' level is 1 + stage / 10; the toolbar opens 3 slots at the start and one more every 10 stages (all 10 by stage 70), locked slots showing the stage that opens them; the HUD says the level and when more open. The look itself upgrades with the level: gold brackets at every panel's corners from level 3 (stage 20), a second inner edge from level 5 (stage 40), a standing gold halo from level 8 (stage 70) (GodLook.Level). `--look-level N` shows the look at level N without touching the game (seen at 8 in a picture: brackets, inner edge and halo on every panel).
- **Settings:** each panel's see-through amount, 20% to 100% in steps of 10, kept in the layout; each one's own size, 70% to 150% (the strip; the drawer with the codex and wiki; the toolbars with the hand), everything inside it scaled with it, kept in the layout (a seventh field on its `panel` line) and put back by Reset; and Reset the layout, every panel back where it began. **System stats** (the creator: "and there should be a setting on the dna and game to toggle on system stats and which ones under that" / "like cpu gpu and fps"): a SYSTEM STATS panel bottom right, shown or hidden from Settings or the menu, and under it each kind on or off (FPS, CPU, GPU, memory and card, CPU by part), kept in the layout. **Layout templates** are content (`content/game/layouts.dnat`, `@layout` entries with `size-` and `seen-` for strip, drawer and bars, and `hide`): Settings' Layout line steps through them (Standard, Wide view, Big screen, Clear sky), each setting every panel home first. **Toolbar sets** are content too (`@bar-set` in the same file, a `powers:` list): Settings' Toolbar set line fills the first toolbar with the set's powers open now, in order, up to the slots open (First life, Weather, Shaping the land, Wrath).
- **A god on the machines' side** sees the machine miracles at the top of the journal, with their cost in power from their stars; dragged to a toolbar and worked like any miracle (machine.cast).
- **The journal:** a filter at its top (show the powers not yet open, or only the open ones, kept in the layout), hand tools first (Reap by hand: free, always open), then every power by its group, its tier, and the stage that opens it (dim until then); the wheel turns its pages.
- **The toolbars:** three, the first open from the start, a second at stage 30, a third at stage 60, each ten slots, built by dragging powers out of the journal onto them (a slot dragged to another bar moves there); a slot clicked picks that power (lit), a slot dragged back to the journal goes.
- **Every panel** dragged where you like; positions, what is shown and the toolbar kept in `layout.txt` beside the game.

Then CastAt (the god's hand: the picked miracle worked at a spot on the world you are at; lightning and the spark of life start life, the rest checked, paid and worked; the result shown in the HUD), waiting on Unity Universe's GroundClicked seam (#0162) to be called by a click. Done since: settings per panel (size and see-through), the look upgrading with the level, layout templates as content. Toolbar sets as content. Next: one look at them on screen.

## Every text in the god's screen (2026-11-29)

"as yall build the hud ui remmenber all the old lists and text and stuff need to plug into the beterr formated and fonmted and styled for 4k ui hud not leave all the tour stuff platered across the screen unable to see anthing double layered shit". The view no longer writes any text of its own (OwnTexts off, Unity Universe's #0169): every readout it used to draw (stats, scale, where, tour, making, picked, note) is its own god panel, scaled, draggable and kept in the layout; a readout with nothing to say draws nothing; Stats starts hidden behind its own toggle. Seen in a picture: no text left loose on the screen.

## The codex

Every list of the game's content in the god's screen (the creator: "all the old lists and text and stuff need to plug into the beterr formated ... ui hud"): the CODEX panel (its own toggle, hidden at first) lists every content file with its count; a list clicked shows its entries, the wheel turns pages; an entry clicked opens its page in the wiki (its kind, its list and every field it has).

## Life seen on the ground

`src/game/UniverseView.LifeDraw.cs` (the body of Unity Universe's DrawLife seam): 24 spots round each region of the world you are at, their heights looked up 300 a frame and kept; microbes as faint haze in their family colour, plants at the ground, animals above it and wandering, machine kinds in steel blue; a species takes more spots the more of it there is. Not yet seen in a picture (needs a living world under the camera).

## The look (DESIGN 779), for when the new 2D layer lands

"and wtf is up with this ui its all 1990s bullshit thats not hightech ... dont you know how a fucking game AAA advnaced is suppose to look for a futuristic state of the art video game". The god's instruments, built on Unity Universe's new Ui2D (#0179: our own signed-distance font, rounded shapes, gradients, glow, frost, easing):

- **Panels:** frosted glass (Frost, blur 8, tint deep blue-black at 55%), a 14 px corner radius, a vertical gradient from 8% lighter at the top, a 1 px cyan edge at 35% (RoundRectLine), a soft cyan Glow at 20% on the panel that has the mouse, a black drop shadow 6 px down at 40%.
- **Type:** our font, Regular for values, Light for secondary lines, Bold for titles; titles 15 px tracked out (+1.5) in gold, values 20 px white, secondary 15 px at 60% white. Numbers tabular.
- **The strip:** no box, one long frosted bar with rounded ends; souls as the biggest number with a small glowing soul mark; stage as a ring meter (Ring, the stage's share of 100) with its name beside it; time and where in Light under it.
- **The menu:** a round button (Circle and Ring) with a glyph, opening a column of rows that slide and fade in (Ease.Out over 0.18 s); the open item marked by a thin cyan bar at its left.
- **The drawer:** slides in from the right (Ease.Out 0.22 s), a header with its title and a close mark; rows that light softly under the mouse; group headings small, gold and tracked out.
- **Toolbars:** round-cornered slots with an icon area and the power's name under it, a glow ring on the picked slot, locked slots dimmed with a small lock and the stage that opens them.
- **The hand:** the picked miracle large on the left; area and strength as two segmented meters (ten segments each) set by clicking a segment or the wheel; the cost in gold; the last miracle fades after a few seconds.
- **Motion:** everything that appears eases in; nothing jumps; nothing blinks.

### Built so far (2026-11-29)

Seen at full size (3818 x 2074) in pictures: frosted rounded glass panels with a drop shadow, a gradient lighter at the top, a sheen and a thin cyan edge; Unity Universe's own font in Light, Regular and Bold, gold tracked titles; our own icons on the menu, its items, the toolbar tiles and the journal's headings; the stage as a ring meter in the strip; the hand's area and strength as ten-segment meters; toolbar slots as tiles (icon large, name under, the picked one glowing gold, locked ones with a lock and their stage); the menu marking open items with a thin glowing cyan bar; a close mark on every drawer panel; panels easing in (the drawer from the right, the menu from above); readout panels fitting their text before they are placed; the whole screen's size 80% to 150% in Settings.

Still to come: rows lighting under the mouse (needs the mouse's place in the widgets), the strip's soul mark, the codex and wiki with icons for every list.

## The front door (landing page and pause menu)

The game opens on the landing page, a centred glass panel titled DNA-AND: Continue (the newest save), A new universe, Load a saved game (the newest ten, with their dates), Settings, Quit. The in-play HUD (the strip, the hand, the toolbars, the readouts, the menu button) is hidden while it is up and comes back on going in. In play, Esc opens the pause menu: Resume, Save the game, Load a saved game, Settings, The landing page, Quit; Esc again closes it. Saves are one file each in `saves` beside the exe (`universe-<seed>-<date>.dnasave`), written whole through GameSave with the engine's name and a hash of the content, so a save from another build or other content is refused with its reason shown under the menu. Test and show runs (--tour, --godmode, --shot, --smoke, --record...) skip the landing page. Code: `src/game/UniverseView.Front.cs`; the engine's side (Esc, quitting, opening a save into the view, a new universe from a seed) is Unity Universe's shell.
