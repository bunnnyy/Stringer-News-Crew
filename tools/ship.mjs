// The daily ship (headless). One tested commit, fast-forward push to main, then the desktop build.
//   node tools/ship.mjs --message "<summary>" --what-changed <file.md> [--no-build]
// Before running: finish or set aside unfinished work (git stash push -- <paths>), update docs/PROGRESS.md.
import { spawnSync } from 'node:child_process';
import { existsSync, readFileSync, writeFileSync } from 'node:fs';
import { join } from 'node:path';
import { GAME, codeHash, die, git, readPass, today } from './lib.mjs';

const args = process.argv.slice(2);
const opt = n => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : null; };
const message = opt('--message');
const notes = opt('--what-changed');
if (!message) die('Give --message "<what this ship contains>".');
if (!args.includes('--no-build') && (!notes || !existsSync(notes))) die('Give --what-changed <file.md>.');

if (git(['rev-parse', '--abbrev-ref', 'HEAD']) !== 'main') die('Ship from main only.');
git(['fetch', 'origin', 'main']);
try { git(['merge-base', '--is-ancestor', 'origin/main', 'HEAD']); }
catch { die('origin/main has commits you do not have. Rebase onto it first (never force-push).'); }

// Stamp the version with today's date.
const settings = join(GAME, 'ProjectSettings', 'ProjectSettings.asset');
const version = today().replace(/-/g, '.');
writeFileSync(settings, readFileSync(settings, 'utf8').replace(/^(\s*bundleVersion:).*$/m, `$1 ${version}`));

// Full suite on exactly what will be committed.
git(['add', '-A']);
const run = spawnSync('node', [join('tools', 'run-tests.mjs'), '--full'], { stdio: 'inherit', cwd: join(GAME, '..') });
if (run.status !== 0) die('Full suite failed: nothing committed. Changes stay staged.');
if (readPass()?.hash !== codeHash('index')) die('Staged code differs from what was tested. Run ship again.');

const trailer = '\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>';
git(['commit', '-m', `Ship ${today()}: ${message}${trailer}`], { stdio: 'inherit' });
git(['push', 'origin', 'main'], { stdio: 'inherit' });
const commit = git(['rev-parse', '--short', 'HEAD']);
console.log(`Shipped ${commit} (version ${version}).`);

if (!args.includes('--no-build')) {
  const b = spawnSync('node', [join('tools', 'build.mjs'), '--what-changed', notes], { stdio: 'inherit', cwd: join(GAME, '..') });
  if (b.status !== 0) die(`Shipped ${commit}, but the desktop build failed.`);
}
