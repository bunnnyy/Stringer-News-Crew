// Git hook gate. Called by tools/githooks/{pre-commit,pre-merge-commit,pre-push}.
// pre-commit / pre-merge-commit: staged game code must match the last full-suite pass.
// pre-push: only fast-forward pushes to main; no deletes.
import { readFileSync } from 'node:fs';
import { CODE_PATHS, codeHash, git, readPass } from '../lib.mjs';

const hook = process.argv[2];
const fail = msg => { console.error(`[${hook}] ${msg}`); process.exit(1); };

if (hook === 'pre-commit' || hook === 'pre-merge-commit') {
  const staged = git(['diff', '--cached', '--name-only', '--', ...CODE_PATHS]);
  if (!staged) process.exit(0); // no game code in this commit (pipeline files, docs)
  const pass = readPass();
  const hash = codeHash('index');
  if (!pass || pass.hash !== hash) {
    fail('Game code differs from the last full-suite pass. Run `node tools/run-tests.mjs --full` ' +
      '(or `node tools/ship.mjs`) on exactly this code, stage nothing else afterwards, then commit.');
  }
  process.exit(0);
}

if (hook === 'pre-push') {
  const ZERO = /^0+$/;
  const lines = readFileSync(0, 'utf8').split('\n').filter(Boolean);
  for (const line of lines) {
    const [, localSha, remoteRef, remoteSha] = line.split(' ');
    if (remoteRef !== 'refs/heads/main') fail(`Pushes go to main only (got ${remoteRef}).`);
    if (ZERO.test(localSha)) fail('Deleting a remote branch is not allowed.');
    if (!ZERO.test(remoteSha)) {
      try { git(['merge-base', '--is-ancestor', remoteSha, localSha]); }
      catch { fail('Not a fast-forward. Never force-push; fetch and rebase your local work instead.'); }
    }
  }
  process.exit(0);
}

fail(`unknown hook ${hook}`);
