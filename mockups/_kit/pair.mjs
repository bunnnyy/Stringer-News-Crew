// Picture proof: a game screenshot beside its mockup, with the list of differences, as one PNG.
//   node mockups/_kit/pair.mjs <game.png> <mockup.png> <out.png> "difference one" "difference two" ...
// Write "none" as the only difference when there are none. Every difference is fixed or listed.
import { spawnSync } from 'node:child_process';
import { mkdtempSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath, pathToFileURL } from 'node:url';

const [game, mockup, out, ...diffs] = process.argv.slice(2);
if (!game || !mockup || !out || !diffs.length) {
  console.error('Usage: node mockups/_kit/pair.mjs <game.png> <mockup.png> <out.png> "difference" ...');
  process.exit(1);
}
const kit = dirname(fileURLToPath(import.meta.url));
const esc = s => s.replace(/[&<>]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;' }[c]));
const img = p => pathToFileURL(resolve(p)).href;
const html = `<!DOCTYPE html><html><head><meta charset="utf-8">
<link rel="stylesheet" href="${pathToFileURL(join(kit, 'kit.css')).href}">
<style>body{background:#111;padding:40px;width:1920px}.row{display:flex;gap:40px}
.col{flex:1}.col img{width:100%;image-rendering:pixelated;border:4px solid var(--fog)}
h2{font-family:Pixel;font-size:22px;color:var(--sodium);margin:0 0 14px}
ol{margin:30px 0 0 40px;font-size:30px}</style></head><body>
<div class="row"><div class="col"><h2>Game</h2><img src="${img(game)}"></div>
<div class="col"><h2>Mockup</h2><img src="${img(mockup)}"></div></div>
<h2 style="margin-top:30px">Differences</h2><ol>${diffs.map(d => `<li>${esc(d)}</li>`).join('')}</ol>
</body></html>`;
const page = join(mkdtempSync(join(tmpdir(), 'pair-')), 'pair.html');
writeFileSync(page, html);
const r = spawnSync('node', [join(kit, 'render.mjs'), page, resolve(out), '--size', `2000x${760 + diffs.length * 40}`], { stdio: 'inherit' });
process.exit(r.status ?? 1);
