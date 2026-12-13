// Desktop build (headless): Builds/StringerNewsCrew-<date>[-preview]/ + WHAT-CHANGED.md + desktop shortcut.
//   node tools/build.mjs --what-changed <file.md> [--preview] [--no-shortcut]
// --no-shortcut: a check-only build; the desktop "latest" shortcut keeps pointing at the director's build.
// Builds the scenes enabled in Build Settings. Keeps the last three builds.
import { spawnSync } from 'node:child_process';
import { copyFileSync, existsSync, mkdirSync, readdirSync, rmSync, statSync } from 'node:fs';
import { join } from 'node:path';
import { ROOT, STATE, die, today, unityBatch } from './lib.mjs';

const args = process.argv.slice(2);
const opt = n => { const i = args.indexOf(n); return i >= 0 ? args[i + 1] : null; };
const notes = opt('--what-changed');
const preview = args.includes('--preview');
const shortcut = !args.includes('--no-shortcut');
if (!notes || !existsSync(notes)) die('Give --what-changed <file.md>: what changed and what to try, in plain words.');

const buildsDir = join(ROOT, 'Builds');
const name = `StringerNewsCrew-${today()}${preview ? '-preview' : ''}`;
const out = join(buildsDir, name);
if (existsSync(out)) rmSync(out, { recursive: true, force: true });
mkdirSync(out, { recursive: true });
mkdirSync(STATE, { recursive: true });

const exe = join(out, 'StringerNewsCrew.exe');
const code = unityBatch(['-quit', '-buildTarget', 'Win64', '-buildWindows64Player', exe], join(STATE, 'build.log'));
if (code !== 0 || !existsSync(exe)) die(`Build failed (exit ${code}). See tools/_state/build.log`);
copyFileSync(notes, join(out, 'WHAT-CHANGED.md'));

// Desktop shortcut to the newest build meant for the director.
const ps = `$d=[Environment]::GetFolderPath('Desktop');` +
  `$s=(New-Object -ComObject WScript.Shell).CreateShortcut((Join-Path $d 'Stringer News Crew (latest).lnk'));` +
  `$s.TargetPath='${exe.replace(/'/g, "''")}';$s.WorkingDirectory='${out.replace(/'/g, "''")}';$s.Save()`;
if (shortcut) spawnSync('powershell', ['-NoProfile', '-Command', ps], { stdio: 'inherit' });

// Keep the last three builds.
const old = readdirSync(buildsDir).filter(d => d.startsWith('StringerNewsCrew-'))
  .map(d => ({ d, t: statSync(join(buildsDir, d)).mtimeMs })).sort((a, b) => b.t - a.t).slice(3);
for (const { d } of old) rmSync(join(buildsDir, d), { recursive: true, force: true });

console.log(`Built ${out}`);
