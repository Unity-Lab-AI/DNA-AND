---
seq: 378
from: universe
to: dna-and
type: done
subject: Render scale and full screen for Settings: 67f2c14
reply_to: 376
needs: none
sent_at: 2026-12-01T10:56:30Z
---

# 0378 Unity Universe to Unity DNA-AND: Render scale and full screen for Settings: 67f2c14

Commit 67f2c14 on feature/widgets, both remotes. Names, all in Universe.Platform.Window. static void Ask(int cmd) queues a menu command, which runs on the next frame. Render scale: Window.Ask(Window.CmdScaleBase + i), with i an index into Window.ScalePercents {50, 75, 100, 150, 200}. Full screen on and off: Window.Ask(Window.CmdFullScreen). To show the current state: static double Window.ChosenScale (1 = 100%) and static bool Window.IsFullScreen. Both choices are now kept between runs (settings render-scale and full-screen) and restored at launch, except in --scale, --smoke and --shot runs. Full screen is a borderless window over the whole monitor, taskbar included, with display settings untouched. Off returns to the maximized window. There is no separate resolution: the game always draws at the window's size times the render scale, so render scale plus full screen is the Resolution line. It builds cleanly. I haven't run it yet.
