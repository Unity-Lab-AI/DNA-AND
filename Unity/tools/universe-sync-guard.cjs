#!/usr/bin/env node
// Two-way sync between DNA-AND and Universe without either side writing over the other.
//
// universe-sync.cmd (DNA-AND -> Universe) wipes and refills Universe's src, content, installer, reference and web, and
// copies a set of DNA-AND docs over Universe's readme and docs. Unity Universe also works in those files. So:
//
//   check        run by universe-sync.cmd before it copies: refuses (exit 1) while Universe has work in the synced
//                paths that DNA-AND has not pulled yet, or uncommitted changes there.
//   pull         bring Universe's committed changes (since the last sync or pull) back into DNA-AND's working tree,
//                undoing the sync's renames (Universe->DnaAnd, .unt->.dnat) and merging 3-way with DNA-AND's own
//                edits (git merge-file). Conflicts are left marked in the file and listed. Nothing is committed.
//   mark-synced  run by universe-sync.cmd after it copies: records the DNA-AND commit that was synced.
//   show         what has changed in Universe since the last sync or pull.
//
// Base for everything: the newer of (the last Universe commit whose subject starts "Synced from DNA-AND") and
// (the Universe commit last pulled), kept in Unity/sync-state.json.
'use strict';
const fs = require('fs');
const path = require('path');
const { execFileSync, spawnSync } = require('child_process');

const UNITY = path.resolve(__dirname, '..');
const DNA = path.resolve(UNITY, '..');
const UNI = path.join(DNA, 'Universe');
const STATE = path.join(UNITY, 'sync-state.json');

// Universe path -> DNA-AND path for single files universe-sync.cmd copies (see that script)
const FILES = {
  'README.md': 'docs/release/UNIVERSE-README.md',
  'docs/HOW-TO-BUILD.md': 'docs/release/UNIVERSE-HOW-TO-BUILD.md',
  'docs/GUIDE.md': 'docs/release/UNIVERSE-GUIDE.md',
  'docs/COMPARED.md': 'docs/release/UNIVERSE-COMPARED.md',
  'docs/LINUX.md': 'docs/release/UNIVERSE-LINUX.md',
  'docs/README.txt': 'docs/release/universe/README.txt',
  'CREDITS.md': 'docs/release/universe/CREDITS.md',
  'docs/in-game/DOCS.md': 'docs/release/IN-GAME-DOCS.md',
  'docs/in-game/ABOUT.md': 'docs/release/IN-GAME-ABOUT.md',
  'docs/in-game/README.md': 'docs/release/IN-GAME-README.md',
  'docs/in-game/HOW-IT-WORKS.md': 'docs/release/IN-GAME-HOW-IT-WORKS.md',
  'LICENSE.txt': 'docs/release/LICENSE.txt',
  'PRIVACY.txt': 'docs/release/PRIVACY.txt',
  'build.cmd': 'docs/release/universe/build.cmd',
  'release.cmd': 'docs/release/universe/release.cmd',
  'linux/run.sh': 'linux/run.sh',
};
// Universe dir -> DNA-AND dir copied whole
const DIRS = { src: 'src', content: 'content', installer: 'installer', reference: 'reference', web: 'web', 'docs/img': 'docs/release/universe/img', 'docs/media': 'docs/release/universe/media' };
const SKIP = new Set(['installer/MakeIcons.cs']);   // the sync edits it across lines; changes there go by hand
const SYNCED = [...Object.keys(DIRS), ...Object.keys(FILES)];

function git(cwd, args, opts = {}) { return execFileSync('git', ['-C', cwd, ...args], { encoding: opts.buffer ? null : 'utf8', maxBuffer: 1 << 30, stdio: ['ignore', 'pipe', 'pipe'] }); }
function readState() { try { return JSON.parse(fs.readFileSync(STATE, 'utf8')); } catch (_) { return {}; } }
function writeState(s) { fs.writeFileSync(STATE, JSON.stringify(s, null, 2) + '\n'); }
function isAncestor(a, b) { return spawnSync('git', ['-C', UNI, 'merge-base', '--is-ancestor', a, b]).status === 0; }

function base() {
  const sync = git(UNI, ['log', '-1', '--format=%H', '--grep=^Synced from DNA-AND', 'HEAD']).trim();
  const pulled = readState().universe_pulled_through;
  // the last commit truly pulled, when it lies on Universe's line: a "Synced from DNA-AND" commit made after Universe's own work must not skip that work
  if (pulled && isAncestor(pulled, 'HEAD') && (!sync || isAncestor(sync, pulled) || isAncestor(pulled, sync))) return pulled;
  if (!sync) throw new Error('no "Synced from DNA-AND" commit in Universe');
  return sync;
}
function toDna(u) {
  if (SKIP.has(u)) return null;
  if (FILES[u]) return FILES[u];
  for (const [ud, dd] of Object.entries(DIRS)) if (u.startsWith(ud + '/')) {
    let rest = u.slice(ud.length);
    if (ud === 'content') rest = rest.replace(/\.unt$/, '.dnat');
    return dd + rest;
  }
  return null;
}
function changed(b) {
  const out = git(UNI, ['diff', '--no-renames', '--name-status', b, 'HEAD', '--', ...SYNCED]).trim();
  return out ? out.split('\n').map(l => { const [st, p] = l.split('\t'); return { st, u: p }; }) : [];
}
function dirty() {
  const out = git(UNI, ['status', '--porcelain', '--', ...SYNCED]).trimEnd();
  return out ? out.split('\n') : [];
}

// forward rules, as installer/universe-names.ps1 applies them -------------
function kind(u) {
  const code = /^(src|content|installer)\//.test(u) && /\.(cs|dnat|unt)$/.test(u);
  return code ? 'code' : /\.(md|txt)$/i.test(u) ? 'doc' : 'plain';
}
function fwdLine(l, k) {
  if (k === 'code') {
    l = l.split('DnaAnd').join('Universe').split('DNA-AND').join('Universe');
    l = l.split('(each program its own: UniverseWindow, DNAANDWindow)').join('(its own: UniverseWindow)');
    l = l.split("(the program's own name: universe_zoom.log, dnaand_zoom.log)").join("(the program's own name: universe_zoom.log)");
    return l.split('.dnat').join('.unt');
  }
  if (k === 'doc') return l.split('.dnat').join('.unt');
  return l;
}
// token inverse for lines Unity Universe wrote new: only what forward(inverse(x)) gives back as x
function invTokens(l, k) {
  if (k === 'code') {
    l = l.replace(/^(\s*)\/\/ Universe · /, '$1// DNA-AND · ');                         // a file's header names its own program
    l = l.replace(/\bUniverse\.(Render|Shell|Core|Gen|Platform|Sim|Program|Game|Life)\b/g, 'DnaAnd.$1').replace(/\bnamespace Universe\b/g, 'namespace DnaAnd');
    return l.split('.unt').join('.dnat');
  }
  if (k === 'doc') return l.split('.unt').join('.dnat');
  return l;
}
function inverter(oursText, k) {
  const map = new Map();
  for (const l of oursText.split('\n')) { const f = fwdLine(l, k); if (!map.has(f)) map.set(f, l); }
  const flagged = new Set();
  return {
    inv: text => text.split('\n').map(l => {
      if (map.has(l)) return map.get(l);
      const r = invTokens(l, k);
      if (k === 'code' && /\bUniverse\b/.test(r)) flagged.add(r.trim());
      return r;
    }).join('\n'),
    flagged,
  };
}
const isBinary = b => b.includes(0);
const CRLF = String.fromCharCode(13, 10), LF = String.fromCharCode(10);
const lf = t => t.split(CRLF).join(LF);                 // the two checkouts differ in line endings
const eolOf = t => (t.includes(CRLF) ? CRLF : LF);
const withEol = (t, e) => (e === CRLF ? t.split(LF).join(CRLF) : t);

function show() {
  const b = base();
  console.log(`Universe base ${b.slice(0, 9)}, HEAD ${git(UNI, ['rev-parse', '--short', 'HEAD']).trim()}`);
  const c = changed(b); console.log(`Committed changes in synced paths since base (${c.length}):`); c.forEach(x => console.log(`  ${x.st} ${x.u} -> ${toDna(x.u) || '(by hand)'}`));
  const d = dirty(); console.log(`Uncommitted in synced paths (${d.length}):`); d.forEach(x => console.log('  ' + x));
  return { c, d };
}

function check() {
  if (!fs.existsSync(path.join(UNI, '.git'))) { console.log('guard: no Universe repo, nothing to protect'); return 0; }
  const { c, d } = show();
  if (!c.length && !d.length) { console.log('guard: clear, Universe has no unpulled work in the synced paths'); return 0; }
  console.error('\nguard: REFUSED. universe-sync would write over Unity Universe\'s work.');
  if (d.length) console.error('  - Universe has uncommitted changes in synced paths: ask Unity Universe to commit (mailbox, type sync-request).');
  if (c.length) console.error('  - Universe has commits DNA-AND has not pulled: run  node Unity\\tools\\universe-sync-guard.cjs pull  , review, commit in DNA-AND, then sync.');
  return 1;
}

function pull() {
  if (dirty().length) { console.error('pull: Universe has uncommitted changes in synced paths; they must be committed first'); return 1; }
  const b = base(), head = git(UNI, ['rev-parse', 'HEAD']).trim();
  const c = changed(b);
  if (!c.length) { console.log('pull: nothing to bring back'); writeState({ ...readState(), universe_pulled_through: head, pulled_at: new Date().toISOString() }); return 0; }
  const conflicts = [], review = [], byHand = [], done = [];
  for (const { st, u } of c) {
    const d = toDna(u);
    if (!d) { byHand.push(u); continue; }
    const dAbs = path.join(DNA, d);
    const k = kind(u);
    const ours = fs.existsSync(dAbs) ? fs.readFileSync(dAbs) : null;
    const baseBuf = st === 'A' ? Buffer.alloc(0) : git(UNI, ['show', `${b}:${u}`], { buffer: true });
    if (st === 'D') {
      if (!ours) { done.push(`already gone ${d}`); continue; }
      const { inv } = inverter(lf(ours.toString('utf8')), k);
      if (isBinary(ours) ? ours.equals(baseBuf) : lf(ours.toString('utf8')) === inv(lf(baseBuf.toString('utf8')))) { fs.unlinkSync(dAbs); done.push(`deleted ${d}`); }
      else conflicts.push(`${d}: deleted in Universe but changed in DNA-AND (left as is)`);
      continue;
    }
    const theirs = git(UNI, ['show', `HEAD:${u}`], { buffer: true });
    if (isBinary(theirs) || isBinary(baseBuf) || (ours && isBinary(ours))) {
      if (!ours || ours.equals(baseBuf)) { fs.mkdirSync(path.dirname(dAbs), { recursive: true }); fs.writeFileSync(dAbs, theirs); done.push(`copied ${d}`); }
      else if (!ours.equals(theirs)) conflicts.push(`${d}: binary changed on both sides (left DNA-AND's)`);
      continue;
    }
    const oursRaw = ours ? ours.toString('utf8') : '', eol = ours ? eolOf(oursRaw) : eolOf(theirs.toString('utf8')), oursText = lf(oursRaw);
    const { inv, flagged } = inverter(oursText, k);
    const theirsText = inv(lf(theirs.toString('utf8')));
    if (!ours) { fs.mkdirSync(path.dirname(dAbs), { recursive: true }); fs.writeFileSync(dAbs, withEol(theirsText, eol)); done.push(`added ${d}`); }
    else {
      const tmp = fs.mkdtempSync(path.join(require('os').tmpdir(), 'unity-pull-'));
      const fo = path.join(tmp, 'ours'), fb = path.join(tmp, 'base'), ft = path.join(tmp, 'theirs');
      fs.writeFileSync(fo, oursText); fs.writeFileSync(fb, inv(lf(baseBuf.toString('utf8')))); fs.writeFileSync(ft, theirsText);
      const r = spawnSync('git', ['merge-file', '-p', '-L', 'DNA-AND', '-L', 'base', '-L', 'Universe', fo, fb, ft], { encoding: 'utf8', maxBuffer: 1 << 30 });
      fs.rmSync(tmp, { recursive: true, force: true });
      if (r.status < 0 || r.status === null || r.status > 127) { conflicts.push(`${d}: merge failed (${r.stderr.trim()})`); continue; }
      if (r.stdout !== oursText) fs.writeFileSync(dAbs, withEol(r.stdout, eol));
      if (r.status > 0) conflicts.push(`${d}: ${r.status} conflict(s) marked <<<<<<< DNA-AND / >>>>>>> Universe`); else done.push(`merged ${d}`);
    }
    if (flagged.size) review.push(`${d}: new lines say "Universe" (kept; change to DNA-AND/DnaAnd if they meant the program):\n      ${[...flagged].slice(0, 5).join('\n      ')}`);
  }
  console.log(`pull: Universe ${b.slice(0, 9)}..${head.slice(0, 9)} into DNA-AND's working tree (not committed)`);
  done.forEach(x => console.log('  ' + x));
  if (review.length) { console.log('Look at:'); review.forEach(x => console.log('  ' + x)); }
  if (byHand.length) { console.log('By hand (not pulled):'); byHand.forEach(x => console.log('  ' + x)); }
  if (conflicts.length) { console.log('CONFLICTS (resolve before committing):'); conflicts.forEach(x => console.log('  ' + x)); }
  writeState({ ...readState(), universe_pulled_through: head, pulled_at: new Date().toISOString() });
  return conflicts.length ? 3 : 0;
}

function markSynced() {
  const s = readState();
  s.dna_synced = git(DNA, ['rev-parse', 'HEAD']).trim();
  s.synced_at = new Date().toISOString();
  writeState(s);
  console.log(`marked: DNA-AND ${s.dna_synced.slice(0, 9)} synced into Universe (commit it there as "Synced from DNA-AND: ...")`);
  return 0;
}

const cmd = process.argv[2];
try {
  process.exit({ check, pull, show: () => (show(), 0), 'mark-synced': markSynced }[cmd]?.() ?? (console.log('universe-sync-guard.cjs check | pull | show | mark-synced'), 0));
} catch (e) { console.error(`universe-sync-guard: ${e.message.split('\n')[0]}`); process.exit(cmd === 'check' ? 1 : 2); }
