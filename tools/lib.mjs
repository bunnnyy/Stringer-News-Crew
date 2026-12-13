// Shared helpers for the repo tools. Node 22, no dependencies.
import { execFileSync, spawnSync } from 'node:child_process';
import { createHash } from 'node:crypto';
import { existsSync, mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

export const ROOT = resolve(dirname(fileURLToPath(import.meta.url)), '..');
export const GAME = join(ROOT, 'Game');
export const UNITY_VERSION = '6000.3.28f1';
export const UNITY_EXE = `C:\\Program Files\\Unity\\Hub\\Editor\\${UNITY_VERSION}\\Editor\\Unity.exe`;
export const STATE = join(ROOT, 'tools', '_state');
export const CODE_PATHS = ['Game/Assets', 'Game/Packages', 'Game/ProjectSettings'];

export function git(args, opts = {}) {
  return execFileSync('git', args, { cwd: ROOT, encoding: 'utf8', maxBuffer: 64 << 20, ...opts }).trim();
}

export function die(msg) {
  console.error(msg);
  process.exit(1);
}

/** Hash of the game code as git would store it, from the index or the working tree. */
export function codeHash(from = 'worktree') {
  let lines;
  if (from === 'index') {
    lines = git(['ls-files', '-s', '--', ...CODE_PATHS]).split('\n').filter(Boolean)
      .map(l => { const [meta, path] = l.split('\t'); return `${path} ${meta.split(' ')[1]}`; });
  } else {
    const files = git(['ls-files', '-co', '--exclude-standard', '--', ...CODE_PATHS])
      .split('\n').filter(Boolean).filter(f => existsSync(join(ROOT, f)));
    const shas = files.length
      ? git(['hash-object', '--stdin-paths'], { input: files.join('\n') }).split('\n') : [];
    lines = files.map((f, i) => `${f} ${shas[i]}`);
  }
  lines.sort();
  return createHash('sha256').update(lines.join('\n')).digest('hex');
}

export function readPass() {
  const f = join(STATE, 'last-pass.json');
  return existsSync(f) ? JSON.parse(readFileSync(f, 'utf8')) : null;
}

export function recordPass(info) {
  mkdirSync(STATE, { recursive: true });
  writeFileSync(join(STATE, 'last-pass.json'), JSON.stringify(info, null, 2) + '\n');
}

/** True when some Unity editor process has this project open (Unity then locks it). */
export function editorHasProjectOpen() {
  const ps = spawnSync('powershell', ['-NoProfile', '-Command',
    "Get-CimInstance Win32_Process -Filter \"Name='Unity.exe'\" | ForEach-Object { $_.CommandLine }"],
    { encoding: 'utf8' });
  const want = GAME.toLowerCase().replace(/\\/g, '/');
  return (ps.stdout || '').split('\n').some(l => l.toLowerCase().replace(/\\\\?/g, '/').includes(want));
}

export function today() {
  const d = new Date();
  const p = n => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${p(d.getMonth() + 1)}-${p(d.getDate())}`;
}

/** Run Unity in batchmode; returns the exit code. Never opens a window. */
export function unityBatch(args, logFile) {
  if (!existsSync(UNITY_EXE)) die(`Unity ${UNITY_VERSION} not found at ${UNITY_EXE}`);
  if (editorHasProjectOpen()) die('An editor has Game/ open, so Unity has locked it. Ask the user to close it, then retry.');
  const r = spawnSync(UNITY_EXE, ['-batchmode', '-projectPath', GAME, '-logFile', logFile, ...args],
    { stdio: 'inherit' });
  return r.status ?? 1;
}
