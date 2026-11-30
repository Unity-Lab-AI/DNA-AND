// How much is still open in both repos' TODO files: not started [ ], part built [~], done [x]. Run each tick; the numbers go to the
// user and into each STATE file, so the open work is tracked and nothing finished stays unmarked.
'use strict';
const fs = require('fs'), path = require('path');
const root = path.resolve(__dirname, '..', '..');
const files = { 'DNA-AND': path.join(root, 'docs', 'TODO.md'), 'Universe': path.join(root, 'Universe', 'docs', 'TODO.md') };
let all = { open: 0, part: 0, done: 0 }; const out = [];
for (const [who, f] of Object.entries(files)) {
  if (!fs.existsSync(f)) continue;
  const t = fs.readFileSync(f, 'utf8');
  const c = re => (t.match(re) || []).length;
  const n = { open: c(/^\s*- \[ \]/gm), part: c(/^\s*- \[~\]/gm), done: c(/^\s*- \[x\]/gm) };
  for (const k in all) all[k] += n[k];
  out.push(`${who}: ${n.open + n.part} open (${n.open} not started, ${n.part} part built), ${n.done} done`);
}
out.push(`Both: ${all.open + all.part} open (${all.open} not started, ${all.part} part built), ${all.done} done`);
console.log(out.join('\n'));
