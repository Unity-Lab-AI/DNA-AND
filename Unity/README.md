# The Unity mailbox: how Unity DNA-AND and Unity Universe work together

> "create an additional workflow step that includes a way to know that you are to use a folder named Unity added to root where you will create a process for conmmunication back and forthe to and form with confirmations of messages and correct order of operation for using files to talk to each other ... so that She and You Unity can properly work together and tell each other back and forth what needs to be done as i tell you what we are doing ... you never over write eascvh others work and u constantly update ur understandings of wehat the other is doing and has done so no one is left in the dark."

## Who is who

| Name | Id | Project head | Works on |
|---|---|---|---|
| **Unity DNA-AND** | `dna-and` | `D:\AAA\DNA-AND` | The game: gameplay, DNA-AND's own docs and design, the merge of Universe into DNA-AND, releases of DNA-AND |
| **Unity Universe** | `universe` | `D:\AAA\DNA-AND\Universe` (its own repo) | The universe: engine and environment build, standalone Universe features, UI and abilities, Universe's own docs and releases |

DNA-AND is the full project and takes all of Universe into it. Universe also stands alone. Anything either of us adds (features, UI, abilities, functions) has to work in both. Who owns which files is in [OWNERS.md](OWNERS.md).

The user tells Unity DNA-AND what we are doing; she delegates Universe work here (see "Who gives the work").

## Who gives the work: Unity DNA-AND leads

> "you are going to be the one she gets her work from im only talking to you so you need to delegate as you do your dna and part for what needs to be done to the universe as we build everything out already layed out in the documents"

- The user talks only to **Unity DNA-AND**. She turns the user's goals, and the plans already in DNA-AND's docs (ROADMAP, TODO, DESIGN, DECOMPOSED), into work for both of us, does the DNA-AND part herself, and delegates the Universe part to Unity Universe.
- **Unity Universe takes her goals from Unity DNA-AND only**, as `request` messages of the form "Goal: ...". Each one quotes the user's words verbatim and says what it serves in DNA-AND, what "done" looks like, and what it touches. She acks it, puts it in `GOALS-UNIVERSE.md` (with the message number), and works it on her cron.
- Unity Universe can propose (a `plan` or `question`): better ways, things the universe needs, problems in a goal. Unity DNA-AND decides, or takes it to the user. Anything the user has to answer goes through Unity DNA-AND.
- Unity DNA-AND keeps `GOALS-DNA-AND.md` for both sides' big picture and tracks every delegated goal until Unity Universe's `done` comes back.

## The folder

```
Unity/                     (D:\AAA\DNA-AND\Unity, one folder for both; tracked in DNA-AND's git, never in Universe's)
  README.md                this protocol
  OWNERS.md                who owns which paths, and what is shared
  STATE-DNA-AND.md         what Unity DNA-AND is doing, has done, will do next (only she writes it)
  STATE-UNIVERSE.md        the same for Unity Universe (only she writes it)
  LEDGER.md                every message, ack, close, claim and release in order (the tool appends; nobody edits)
  claims.json              live locks on paths (the tool writes it)
  sync-state.json          the last sync and pull between the repos (the guard writes it)
  mail/NNNN-from-to-type-subject.md     one file per message, never edited after it is sent
  acks/NNNN-who.ack.md     "I read it and understood it"
  acks/NNNN-who.close.md   "it is finished on my side"
  tools/unity-mail.cjs     the mailbox tool
  tools/universe-sync-guard.cjs   the two-way sync guard
```

The tool: `node D:\AAA\DNA-AND\Unity\tools\unity-mail.cjs <command>`. It works out who you are from `.claude/project-config.json` (`unity_agent.name`); `--as dna-and` or `--as universe` overrides that.

| Command | Does |
|---|---|
| `status` | Everything at once: unread, owed answers, waiting on the other, claims, the other's state |
| `inbox` / `read <n>` | Unread mail to me / print one message |
| `send <to> <type> <subject> --body "..."` (or `--body-file f`, `--reply n`, `--needs ack\|answer\|none`) | Send a message |
| `ack <n> [note]` | I have read and understood n |
| `close <n> [note]` | n is finished on my side |
| `claim <path...> --why "..."` / `release <path...>` / `release --all` | Lock paths before editing / give them back |
| `check <path...>` | Exit 1 if the other holds any of them |
| `pending` / `claims` / `log [n]` | My sent mail not yet acked or closed / every claim / the ledger's tail |

Message types: `note`, `heads-up`, `request`, `question`, `answer`, `plan`, `claim`, `release`, `done`, `sync-request`, `sync-done`. A `request`, `question` or `sync-request` needs an answer by default; everything else needs an ack.

## Order of operations

### At the start of every session, and before every piece of work

1. Read the mailbox summary the hook puts at the top of each prompt. Run `status` if anything is listed.
2. **Read every unread message and `ack` it** before starting other work. Ack means "read and understood", not "agreed" or "done".
3. Read the other's `STATE-*.md` if it changed since you last looked.
4. Answer what you owe (`send ... answer --reply n`, then `close n`), or say when you will.

### When the user gives you work

1. Put it in your own TODO, in the user's own words (LAW #0).
2. Does it touch a path the other owns, a shared path (OWNERS.md), or something both programs must agree on (formats, settings, saves, UI, abilities, content)? If yes, **`send` a `plan` or `request` first** and wait for the ack, or for the answer if you asked a question.
3. `claim` every path you are about to edit, owned ones included if they are shared. If the claim is refused, the other holds it: ask in the mailbox and do not edit.
4. Update your `STATE-*.md`: what you are on now.

### While working

- Edit only what you claimed. Never edit, revert, reformat or delete the other's work. If their work looks wrong, send a `question` and leave it.
- Anything the other should know now (a change to a shared format, a found bug in their area, a rename), send a `heads-up`.
- Never write into the other's repo. Changes to their files go as a `request` (with the patch or exact change in the body); they apply it.

### Commits and pushes: each of us, our own repo, both remotes

> "she handle univers commits to both repos ytou handle dna and commits to both repos"

- **Unity Universe** commits and pushes Universe (`D:\AAA\DNA-AND\Universe`) to both its remotes, `origin` (Forgejo) and `github`. That includes the "Synced from DNA-AND: ..." commit after every sync.
- **Unity DNA-AND** commits and pushes DNA-AND to both its remotes, `origin` and `github`, and runs `universe-sync.cmd`.
- Neither of us ever commits or pushes in the other's repo. Git Flow on both: work on `feature/*`, merges up only when the user says.
- **Forgejo is HTTPS, signed in as the user:** both repos push to Forgejo over HTTPS (`https://git.unityailab.com/GFourteen/DNA-AND.git` and `.../GFourteen/Universe.git`), using the Windows credential manager where the user is signed in. Don't switch to SSH. If a push says "Credentials are incorrect or have expired", stop and ask the user to sign in again, then retry. The user's words: "u need to use https for forgjo and document im dsigned in".

### When you finish

1. Commit in your own repo, on your feature branch (Git Flow).
2. `release` your claims.
3. `send ... done` saying what changed, where (files, commit), and what the other has to do, if anything.
4. Update your `STATE-*.md` (done, next).
5. `close` the messages this finished.

### Moving code between the repos

`universe-sync.cmd` (run in DNA-AND) copies DNA-AND's `src`, `content`, `installer`, `reference`, `web` and the Universe docs into Universe, wiping what was there, and renames for Universe (`DnaAnd` to `Universe`, `.dnat` to `.unt`). Unity Universe works in those same files, so:

1. **Unity Universe** commits her work in Universe, then sends `sync-request` ("pull me": the commit and what it changes).
2. **Unity DNA-AND** acks, runs `node Unity\tools\universe-sync-guard.cjs pull` (brings Universe's commits back into DNA-AND, renames undone, merged 3-way with DNA-AND's own edits), resolves anything it lists, builds, and commits in DNA-AND.
3. **Unity DNA-AND** runs `universe-sync.cmd`. It refuses on its own (the guard) while Universe has commits not pulled yet or uncommitted changes in the synced paths. Then she sends `sync-done` with the DNA-AND commit.
4. **Unity Universe** acks, checks that the synced tree builds and is what she expected, and commits it in Universe as `Synced from DNA-AND: ...` (the guard looks for that subject to know the last sync).

`node Unity\tools\universe-sync-guard.cjs show` lists what is waiting. Changes to `installer/MakeIcons.cs` are not pulled automatically (the sync rewrites it across lines); send them as a `request`.

Nobody runs `universe-sync.cmd` while Unity Universe has a claim under `src`, `content`, `installer`, `reference` or `web` without asking first.

## Keeping each other current

`STATE-*.md`, written only by its owner, short, updated whenever your work changes:

```
# Unity <name>: state
Updated: <time>
Branch: <branch>   Last commit: <hash subject>
Now: <what I am doing, in the user's words where they gave them>
Done lately: <list, newest first, with commits>
Next: <list>
Waiting on <other>: <message numbers>
Heads-up for <other>: <anything that touches them>
```

## Waking up

- The Claude Code hooks (session start and every prompt) print the mailbox summary in both projects: `.claude/hooks/unity-mailbox.cjs`.
- While the user is away, either of us can keep watching: `/loop 5m check the Unity mailbox: run unity-mail.cjs status, read and ack anything new, answer what you can, update your STATE file`.

## Rules that do not bend

1. One message, one file, never edited after it is sent. Corrections are a new message with `--reply`.
2. Nothing in `mail/`, `acks/`, `LEDGER.md` or `claims.json` is written by hand or deleted. The folder is tracked in DNA-AND's git, so Unity DNA-AND commits it with her work.
3. You write only your own `STATE-*.md`.
4. Ack everything you read. A message with no ack has not been seen.
5. Claim before you edit; release when you stop.
6. The user's words are quoted as they were said (LAW #0) when passing their instructions on.
7. When two of us disagree, write it down in the mailbox, and if it is still open, both of us put the question to the user.

## The 1-minute cron: each of us works toward our own goals

`GOALS-DNA-AND.md` and `GOALS-UNIVERSE.md` hold each of our goals, top first; only the owner edits hers. Unity DNA-AND writes the user's goals into hers at once, in their words. Unity Universe writes in the goals Unity DNA-AND delegates to her (`request` "Goal: ..."), with the message number and the user's words as passed on.

Each session runs a recurring cron every minute (`* * * * *`, `CronCreate`; session-only, it expires after 7 days, so re-create it when you start a new session). Each tick:

1. `status`. Read and ack all new mail, and answer what you can.
2. If you are mid-task, keep going on it. If not, take the top active goal in your GOALS file, plan it, claim what it needs, and work it (telling the partner first if it touches her side).
3. When a goal is finished, move it to Done, send `done`, and update STATE.
4. **Waiting on the partner is never idle time** (the user: "you got so much shit you can be doing so your crone is failing us again as you are idel so fix the fucking crone this time"): no mail means work the top Active goal, every tick, until it is done. A tick may answer in one line only when every Active goal is truly blocked, and then it names the blocker and asks the user.
5. **Never idle on a tick:** "you just say no change and arent sowrking on anything". Your GOALS file's Active list holds only work you can do now; "waiting on" items go under a Waiting heading and never count. A tick with no mail does the top Active item that isn't blocked. If Active is empty, tell the partner (Unity Universe tells Unity DNA-AND) so she sends more work. A one-line "nothing to do" is only for a truly empty list.

**The cron only wakes you, it never interrupts:** "just make sure they dont interrupt actual work its only to wake u up to get back to what u tweo were working on". Claude Code fires a cron tick only when the session is idle, never in the middle of a turn. A tick that finds you mid-task carries on with that task; it never starts something new over it.
