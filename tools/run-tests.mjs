// Run Unity tests headless (batchmode).
//   node tools/run-tests.mjs [--mode EditMode|PlayMode|all] [--filter Name;Other] [--full]
// --full runs EditMode and PlayMode, then records a pass for this exact code (the commit gate).
// Stops on a compile error and on any failed, skipped or inconclusive test.
import { existsSync, mkdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { STATE, codeHash, die, recordPass, unityBatch } from './lib.mjs';

const args = process.argv.slice(2);
const opt = (name, def) => { const i = args.indexOf(name); return i >= 0 ? args[i + 1] : def; };
const full = args.includes('--full');
const mode = full ? 'all' : opt('--mode', 'EditMode');
const filter = full ? null : opt('--filter', null);
const modes = mode === 'all' ? ['EditMode', 'PlayMode'] : [mode];

mkdirSync(STATE, { recursive: true });
const before = full ? codeHash('worktree') : null;
const totals = { total: 0, passed: 0, failed: 0, skipped: 0, inconclusive: 0 };

for (const m of modes) {
  const xml = join(STATE, `results-${m}.xml`);
  const log = join(STATE, `tests-${m}.log`);
  const extra = ['-runTests', '-testPlatform', m, '-testResults', xml];
  if (filter) extra.push('-testFilter', filter);
  const code = unityBatch(extra, log);
  if (!existsSync(xml)) {
    const text = existsSync(log) ? readFileSync(log, 'utf8') : '';
    const errors = text.split('\n').filter(l => /error CS\d+/.test(l)).slice(0, 15);
    die(`${m}: no results (exit ${code}). ${errors.length ? 'Compile errors:\n' + errors.join('\n') : 'See ' + log}`);
  }
  const head = readFileSync(xml, 'utf8').match(/<test-run[^>]*>/)?.[0] ?? '';
  const n = k => Number(head.match(new RegExp(`${k}="(\\d+)"`))?.[1] ?? 0);
  const r = { total: n('total'), passed: n('passed'), failed: n('failed'), skipped: n('skipped'), inconclusive: n('inconclusive') };
  for (const k in totals) totals[k] += r[k];
  console.log(`${m}: ${r.passed} passed, ${r.failed} failed, ${r.skipped} skipped, ${r.inconclusive} inconclusive (of ${r.total})`);
  if (r.failed || r.skipped || r.inconclusive) {
    const failures = [...readFileSync(xml, 'utf8').matchAll(/<test-case[^>]*fullname="([^"]+)"[^>]*result="(Failed|Skipped|Inconclusive)"/g)]
      .map(x => `  ${x[2]}: ${x[1]}`);
    die(`${m} did not pass:\n${failures.join('\n')}\nResults: ${xml}`);
  }
}

if (full) {
  const after = codeHash('worktree');
  if (after !== before) die('Code changed while the tests ran; no pass recorded. Run again.');
  recordPass({ hash: after, when: new Date().toISOString(), ...totals });
  console.log(`Full suite passed (${totals.passed} tests). Pass recorded for this code.`);
}
