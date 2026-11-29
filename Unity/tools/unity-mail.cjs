#!/usr/bin/env node
// Unity mailbox: how Unity DNA-AND and Unity Universe talk through files.
// One shared folder (this file's parent's parent): mail/, acks/, LEDGER.md, claims.json, STATE-*.md.
// Every write is either an exclusive create (no two messages can share a number) or an append (the ledger).
//
//   node Unity/tools/unity-mail.cjs <command> [args]      (identity: --as <dna-and|universe>, else detected)
//
//   inbox                         unread mail addressed to me (not yet acked by me)
//   read <n>                      print message n
//   send <to> <type> <subject> [--body "..."|--body-file f] [--reply n] [--needs ack|answer|none]
//   ack <n> [note]                I have read n and understood it (the sender sees it)
//   close <n> [note]              n is finished on my side (answered, done, or no longer needed)
//   claim <path...> --why "..."   lock paths before editing them; refused if the other holds an overlap
//   release <path...>             give the lock back (release all: release --all)
//   check <path...>               exit 1 if the other agent holds a claim on any of them
//   claims                        list every claim
//   pending                       my sent mail still waiting on the other's ack / close
//   status                        inbox + pending + claims + the other's state, in one look
//   log [n]                       last n ledger lines (default 20)
//   hook                          short summary for the Claude Code hooks (never fails)
'use strict';
const fs = require('fs');
const path = require('path');

const ROOT = path.resolve(__dirname, '..');
const MAIL = path.join(ROOT, 'mail');
const ACKS = path.join(ROOT, 'acks');
const LEDGER = path.join(ROOT, 'LEDGER.md');
const CLAIMS = path.join(ROOT, 'claims.json');
const AGENTS = { 'dna-and': 'Unity DNA-AND', universe: 'Unity Universe' };
const TYPES = ['note', 'request', 'question', 'answer', 'plan', 'claim', 'release', 'done', 'sync-request', 'sync-done', 'heads-up'];

function now() { return new Date().toISOString().replace(/\.\d+Z$/, 'Z'); }
function other(me) { return me === 'dna-and' ? 'universe' : 'dna-and'; }
function ensure() { for (const d of [MAIL, ACKS]) fs.mkdirSync(d, { recursive: true }); }

function detectMe(argv) {
  const i = argv.indexOf('--as');
  if (i >= 0 && argv[i + 1]) { const v = argv[i + 1]; argv.splice(i, 2); return norm(v); }
  if (process.env.UNITY_AGENT) return norm(process.env.UNITY_AGENT);
  // the nearest .claude/project-config.json with unity_agent, walking up from the project dir (or cwd)
  let dir = path.resolve(process.env.CLAUDE_PROJECT_DIR || process.cwd());
  const rel = path.relative(ROOT, dir);
  if (!process.env.CLAUDE_PROJECT_DIR && (rel === '' || (!rel.startsWith('..') && !path.isAbsolute(rel))))
    die('run from inside the mailbox folder: say who you are with --as dna-and or --as universe');
  for (;;) {
    try {
      const cfg = JSON.parse(fs.readFileSync(path.join(dir, '.claude', 'project-config.json'), 'utf8'));
      if (cfg.unity_agent && cfg.unity_agent.name) return norm(cfg.unity_agent.name);
    } catch (_) { /* keep walking */ }
    const up = path.dirname(dir);
    if (up === dir) break;
    dir = up;
  }
  die('no unity_agent in any .claude/project-config.json above here: say who you are with --as dna-and or --as universe');
}
function norm(v) {
  const s = String(v).toLowerCase().replace(/^unity[ -]?/, '');
  if (s === 'dna' || s === 'dna-and' || s === 'dnaand') return 'dna-and';
  if (s === 'universe' || s === 'uni') return 'universe';
  die(`unknown agent "${v}" (dna-and or universe)`);
}
let holdingLock = false;
function die(msg) {
  if (holdingLock) { try { fs.unlinkSync(CLAIMS + '.lock'); } catch (_) { } }
  console.error(`unity-mail: ${msg}`); process.exit(2);
}
function flag(argv, name) {
  const i = argv.indexOf(name);
  if (i < 0) return undefined;
  const v = argv[i + 1]; argv.splice(i, 2); return v;
}

function ledger(line) {
  if (!fs.existsSync(LEDGER)) fs.writeFileSync(LEDGER, '# Ledger: every message, ack, close, claim and release, in order (append-only, written by unity-mail.cjs)\n\n');
  fs.appendFileSync(LEDGER, `- ${now()} ${line}\n`);
}

// mail/0007-dna-and-to-universe-request-slug.md
function listMail() {
  ensure();
  return fs.readdirSync(MAIL).filter(f => /^\d{4,}-/.test(f) && f.endsWith('.md')).sort().map(f => {
    const text = fs.readFileSync(path.join(MAIL, f), 'utf8');
    const fm = {};
    const m = text.match(/^---\r?\n([\s\S]*?)\r?\n---/);
    if (m) for (const l of m[1].split(/\r?\n/)) { const k = l.indexOf(':'); if (k > 0) fm[l.slice(0, k).trim()] = l.slice(k + 1).trim(); }
    return { n: parseInt(f, 10), file: f, ...fm };
  });
}
function ackState(n, who) {
  const a = path.join(ACKS, `${pad(n)}-${who}.ack.md`), c = path.join(ACKS, `${pad(n)}-${who}.close.md`);
  return { acked: fs.existsSync(a) || fs.existsSync(c), closed: fs.existsSync(c) };
}
function pad(n) { return String(n).padStart(4, '0'); }
function slug(s) { return s.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '').slice(0, 48) || 'msg'; }
function find(n) { const m = listMail().find(x => x.n === n); if (!m) die(`no message ${n}`); return m; }

function send(me, argv) {
  const to = norm(argv.shift() || die('send <to> <type> <subject>'));
  const type = (argv.shift() || die('send <to> <type> <subject>')).toLowerCase();
  if (!TYPES.includes(type)) die(`type must be one of: ${TYPES.join(', ')}`);
  const bodyFile = flag(argv, '--body-file');
  let body = flag(argv, '--body');
  const reply = flag(argv, '--reply');
  const needs = flag(argv, '--needs') || (type === 'question' || type === 'request' || type === 'sync-request' ? 'answer' : 'ack');
  const subject = argv.join(' ').trim() || die('a subject is required');
  if (bodyFile) body = fs.readFileSync(bodyFile, 'utf8');
  if (!body) body = '(no body)';
  if (to === me) die('cannot send to yourself');
  ensure();
  for (let tries = 0; tries < 50; tries++) {
    const n = listMail().reduce((a, m) => Math.max(a, m.n), 0) + 1;
    const file = `${pad(n)}-${me}-to-${to}-${type}-${slug(subject)}.md`;
    const text = `---\nseq: ${n}\nfrom: ${me}\nto: ${to}\ntype: ${type}\nsubject: ${subject.replace(/\r?\n/g, ' ')}\nreply_to: ${reply || '-'}\nneeds: ${needs}\nsent_at: ${now()}\n---\n\n# ${pad(n)} ${AGENTS[me]} to ${AGENTS[to]}: ${subject}\n\n${body.trim()}\n`;
    try {
      fs.writeFileSync(path.join(MAIL, file), text, { flag: 'wx' });  // exclusive: a number is taken once
      ledger(`#${pad(n)} ${me} -> ${to} ${type}${reply ? ` (re #${pad(+reply)})` : ''}: ${subject}`);
      console.log(`sent #${pad(n)} -> mail/${file}`);
      return;
    } catch (e) { if (e.code !== 'EEXIST') throw e; }
  }
  die('could not take a message number (50 collisions)');
}

function mark(me, argv, kind) {
  const n = parseInt(argv.shift(), 10); if (!n) die(`${kind} <n> [note]`);
  const m = find(n);
  if (m.to !== me) die(`#${pad(n)} is addressed to ${m.to}, not you`);
  ensure();
  const note = argv.join(' ').trim();
  const f = path.join(ACKS, `${pad(n)}-${me}.${kind}.md`);
  fs.writeFileSync(f, `${kind} of #${pad(n)} by ${me} at ${now()}\n${note ? `\n${note}\n` : ''}`);
  ledger(`#${pad(n)} ${kind === 'ack' ? 'acked' : 'closed'} by ${me}${note ? `: ${note}` : ''}`);
  console.log(`${kind === 'ack' ? 'acked' : 'closed'} #${pad(n)}`);
}

// claims ------------------------------------------------------------------
function withLock(fn) {
  const lock = CLAIMS + '.lock';
  for (let i = 0; i < 100; i++) {
    try { fs.writeFileSync(lock, String(process.pid), { flag: 'wx' }); break; }
    catch (e) {
      if (e.code !== 'EEXIST') throw e;
      try { if (Date.now() - fs.statSync(lock).mtimeMs > 30000) fs.unlinkSync(lock); } catch (_) { }
      const t = Date.now() + 50; while (Date.now() < t) { }
      if (i === 99) die('claims are locked by another process');
    }
  }
  holdingLock = true;
  try { return fn(); } finally { holdingLock = false; try { fs.unlinkSync(lock); } catch (_) { } }
}
function readClaims() { try { return JSON.parse(fs.readFileSync(CLAIMS, 'utf8')); } catch (_) { return []; } }
function writeClaims(c) { fs.writeFileSync(CLAIMS, JSON.stringify(c, null, 2) + '\n'); }
function np(p) { return p.replace(/\\/g, '/').replace(/^\.\//, '').replace(/\/+$/, '').toLowerCase(); }
function overlap(a, b) { a = np(a); b = np(b); return a === b || a.startsWith(b + '/') || b.startsWith(a + '/') || a === '*' || b === '*'; }

function claim(me, argv) {
  const why = flag(argv, '--why') || die('claim <path...> --why "..."');
  if (!argv.length) die('claim <path...> --why "..."');
  withLock(() => {
    const c = readClaims();
    for (const p of argv) {
      const hit = c.find(x => x.by !== me && overlap(x.path, p));
      if (hit) die(`refused: ${hit.by} holds "${hit.path}" (${hit.why}) since ${hit.at}. Ask them in the mailbox.`);
    }
    for (const p of argv) if (!c.find(x => x.by === me && np(x.path) === np(p))) c.push({ path: np(p), by: me, why, at: now() });
    writeClaims(c);
  });
  ledger(`claim by ${me}: ${argv.map(np).join(', ')} (${why})`);
  console.log(`claimed ${argv.map(np).join(', ')}`);
}
function release(me, argv) {
  let gone = [];
  withLock(() => {
    const c = readClaims();
    const all = argv.includes('--all');
    const keep = c.filter(x => !(x.by === me && (all || argv.some(p => np(p) === x.path))));
    gone = c.filter(x => !keep.includes(x)).map(x => x.path);
    writeClaims(keep);
  });
  if (gone.length) ledger(`release by ${me}: ${gone.join(', ')}`);
  console.log(gone.length ? `released ${gone.join(', ')}` : 'nothing to release');
}
function check(me, argv) {
  const hits = readClaims().filter(x => x.by !== me && argv.some(p => overlap(x.path, p)));
  for (const h of hits) console.log(`HELD by ${h.by}: ${h.path} (${h.why}) since ${h.at}`);
  if (!hits.length) console.log('free');
  process.exit(hits.length ? 1 : 0);
}

// views -------------------------------------------------------------------
function inbox(me) {
  return listMail().filter(m => m.to === me && !ackState(m.n, me).acked);
}
function openToMe(me) {
  return listMail().filter(m => m.to === me && m.needs !== 'ack' && m.needs !== 'none' && ackState(m.n, me).acked && !ackState(m.n, me).closed);
}
function pending(me) {
  return listMail().filter(m => m.from === me).map(m => ({ m, s: ackState(m.n, m.to) }))
    .filter(({ m, s }) => !s.acked || (m.needs === 'answer' && !s.closed));
}
function line(m) { return `#${pad(m.n)} ${m.from} -> ${m.to} [${m.type}] ${m.subject} (mail/${m.file})`; }
function stateHead(who, max) {
  const f = path.join(ROOT, `STATE-${who === 'dna-and' ? 'DNA-AND' : 'UNIVERSE'}.md`);
  if (!fs.existsSync(f)) return '(no state file yet)';
  const st = fs.statSync(f);
  const lines = fs.readFileSync(f, 'utf8').split(/\r?\n/).filter(l => l.trim()).slice(0, max);
  return `(updated ${st.mtime.toISOString().replace(/\.\d+Z$/, 'Z')})\n${lines.join('\n')}`;
}
function status(me) {
  const o = other(me);
  console.log(`I am ${AGENTS[me]}. Mailbox: ${ROOT}\n`);
  const ib = inbox(me); console.log(`Unread (${ib.length}):`); ib.forEach(m => console.log('  ' + line(m)));
  const op = openToMe(me); console.log(`Read, still owing an answer (${op.length}):`); op.forEach(m => console.log('  ' + line(m)));
  const pe = pending(me); console.log(`Sent, waiting on ${o} (${pe.length}):`); pe.forEach(({ m, s }) => console.log(`  ${line(m)} ${s.acked ? 'acked, not closed' : 'NOT acked'}`));
  const c = readClaims(); console.log(`Claims (${c.length}):`); c.forEach(x => console.log(`  ${x.by}: ${x.path} (${x.why}) since ${x.at}`));
  console.log(`\n${AGENTS[o]}'s state ${stateHead(o, 25)}`);
}
function hook(me) {
  try {
    const o = other(me);
    const ib = inbox(me), op = openToMe(me), pe = pending(me), c = readClaims();
    const out = [`## Unity mailbox (auto-injected): you are ${AGENTS[me]}, partner ${AGENTS[o]}`, `Folder: \`${ROOT}\`. Tool: \`node "${path.join(ROOT, 'tools', 'unity-mail.cjs')}" <cmd>\`. Protocol: \`${path.join(ROOT, 'README.md')}\`.`];
    if (ib.length) { out.push(`**${ib.length} unread, read and ack before other work:**`); ib.slice(0, 10).forEach(m => out.push(`- ${line(m)}`)); }
    else out.push('No unread mail.');
    if (op.length) { out.push(`Owing an answer: ${op.map(m => '#' + pad(m.n)).join(', ')}`); }
    if (pe.length) { out.push(`Waiting on ${o}: ${pe.map(({ m, s }) => `#${pad(m.n)}${s.acked ? ' (acked)' : ' (unacked)'}`).join(', ')}`); }
    const theirs = c.filter(x => x.by === o), mine = c.filter(x => x.by === me);
    if (theirs.length) out.push(`${o} holds (do not edit): ${theirs.map(x => x.path).join(', ')}`);
    if (mine.length) out.push(`You hold: ${mine.map(x => x.path).join(', ')}`);
    const gf = path.join(ROOT, `GOALS-${me === 'dna-and' ? 'DNA-AND' : 'UNIVERSE'}.md`);
    if (fs.existsSync(gf)) {
      const g = fs.readFileSync(gf, 'utf8').split(/\r?\n/);
      const a = g.indexOf('## Active (top first)'), rest = a >= 0 ? g.slice(a + 1) : [], end = rest.findIndex(l => /^#{1,6}\s/.test(l));
      const top = (end >= 0 ? rest.slice(0, end) : rest).find(l => /^\s*(\d+\.|-)\s+\S/.test(l));   // only under Active
      out.push(`Top goal: ${top ? top.trim() : '(none: put the user\'s goals in ' + path.basename(gf) + ')'}. The 1-minute cron must be running (CronList; /workflow PHASE 0.8).`);
    }
    const sf = path.join(ROOT, `STATE-${o === 'dna-and' ? 'DNA-AND' : 'UNIVERSE'}.md`);
    if (fs.existsSync(sf)) out.push(`${o}'s state last updated ${fs.statSync(sf).mtime.toISOString().replace(/\.\d+Z$/, 'Z')} (read STATE file before overlapping work).`);
    console.log(out.join('\n'));
  } catch (e) { console.log(`## Unity mailbox: could not read (${e.message})`); }
}

// main --------------------------------------------------------------------
const argv = process.argv.slice(2);
const me = detectMe(argv);
const cmd = argv.shift();
switch (cmd) {
  case 'inbox': { const ib = inbox(me); if (!ib.length) console.log('no unread mail'); ib.forEach(m => console.log(line(m))); break; }
  case 'read': { const m = find(parseInt(argv[0], 10)); process.stdout.write(fs.readFileSync(path.join(MAIL, m.file), 'utf8')); const s = ackState(m.n, m.to); console.log(`\n[${m.to}: ${s.closed ? 'closed' : s.acked ? 'acked' : 'not acked'}]`); break; }
  case 'send': send(me, argv); break;
  case 'ack': mark(me, argv, 'ack'); break;
  case 'close': mark(me, argv, 'close'); break;
  case 'claim': claim(me, argv); break;
  case 'release': release(me, argv); break;
  case 'check': check(me, argv); break;
  case 'claims': { const c = readClaims(); if (!c.length) console.log('no claims'); c.forEach(x => console.log(`${x.by}: ${x.path} (${x.why}) since ${x.at}`)); break; }
  case 'pending': { const p = pending(me); if (!p.length) console.log('nothing waiting'); p.forEach(({ m, s }) => console.log(`${line(m)} ${s.acked ? 'acked, not closed' : 'NOT acked'}`)); break; }
  case 'status': status(me); break;
  case 'log': { const n = parseInt(argv[0], 10) || 20; if (fs.existsSync(LEDGER)) console.log(fs.readFileSync(LEDGER, 'utf8').trim().split(/\r?\n/).filter(l => l.startsWith('- ')).slice(-n).join('\n')); break; }
  case 'whoami': console.log(`${me} (${AGENTS[me]})`); break;
  case 'hook': hook(me); break;
  default: console.log(fs.readFileSync(__filename, 'utf8').split('\n').slice(1, 22).map(l => l.replace(/^\/\/ ?/, '')).join('\n'));
}
