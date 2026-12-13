// Render a mockup HTML page to PNG with headless Edge (or Chrome). No window opens.
//   node mockups/_kit/render.mjs <page.html> [out.png] [--size 1920x1080]
// Default output: the page path with .png. Fonts and images load from disk.
import { spawnSync } from 'node:child_process';
import { existsSync, mkdtempSync, rmSync, statSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';

const args = process.argv.slice(2);
const size = (() => { const i = args.indexOf('--size'); return i >= 0 ? args.splice(i, 2)[1] : '1920x1080'; })();
const [page, outArg] = args;
if (!page || !existsSync(page)) { console.error('Usage: node mockups/_kit/render.mjs <page.html> [out.png] [--size WxH]'); process.exit(1); }
const out = resolve(outArg ?? page.replace(/\.html?$/i, '.png'));
const [w, h] = size.split('x');

const browsers = [
  'C:\\Program Files (x86)\\Microsoft\\Edge\\Application\\msedge.exe',
  'C:\\Program Files\\Microsoft\\Edge\\Application\\msedge.exe',
  'C:\\Program Files\\Google\\Chrome\\Application\\chrome.exe',
];
const browser = browsers.find(existsSync);
if (!browser) { console.error('No Edge or Chrome found.'); process.exit(1); }

const profile = mkdtempSync(join(tmpdir(), 'mockup-render-'));
const r = spawnSync(browser, [
  '--headless=new', '--disable-gpu', '--hide-scrollbars', '--no-first-run', '--no-default-browser-check',
  '--allow-file-access-from-files', `--user-data-dir=${profile}`, '--virtual-time-budget=3000',
  `--window-size=${w},${h}`, '--force-device-scale-factor=1', `--screenshot=${out}`,
  pathToFileURL(resolve(page)).href,
], { encoding: 'utf8', timeout: 60000 });
try { rmSync(profile, { recursive: true, force: true }); } catch { /* browser may still hold it */ }

if (!existsSync(out) || statSync(out).size === 0) { console.error(`Render failed.\n${r.stderr ?? ''}`); process.exit(1); }
console.log(out);
