// The guard (owner: Stringer · Manager). Node 22, no dependencies.
//   node .claude/hooks/guard.mjs queue   queue + area coverage + turned-down check; prints "fine"
//   node .claude/hooks/guard.mjs sizes   warns when an always-read file is over its limit
//   node .claude/hooks/guard.mjs check   both (SessionStart)
//   hook  PreToolUse (Bash|PowerShell): blocks unsafe git; exit 2 = blocked, reason on stderr
//   post  PostToolUse (Edit|Write|...): re-checks the queue when queue/specs/design change
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, readdirSync, statSync } from 'node:fs';
import { homedir } from 'node:os';
import { dirname, join, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const ROOT = resolve(dirname(fileURLToPath(import.meta.url)), '..', '..');
const COVERED = ['Game/Assets/', 'Game/Packages/', 'Game/ProjectSettings/', 'tools/'];
const read = p => readFileSync(join(ROOT, p), 'utf8');
const lines = p => read(p).split('\n').length;

function globToRegex(g) {
  const re = g.replace(/[.+^${}()|[\]\\]/g, '\\$&').replace(/\*\*/g, '\u0000').replace(/\*/g, '[^/]*')
    .replace(/\?/g, '[^/]').replace(/\u0000/g, '.*');
  return new RegExp(`^${re}$`);
}

function turnedDown() {
  // design/concept.md "## Turned down": lines "- keyword: what was turned down"
  const m = read('design/concept.md').match(/^## Turned down[^\n]*\n([\s\S]*?)(?=^## |(?![\s\S]))/m);
  if (!m) return [];
  return m[1].split('\n').map(l => l.match(/^-\s*([^:(]+):/)?.[1]?.trim().toLowerCase()).filter(Boolean);
}

function checkQueue() {
  const problems = [];
  let q;
  try { q = JSON.parse(read('queue.json')); } catch (e) { return [`queue.json does not parse: ${e.message}`]; }
  const areas = q.areas ?? {};
  const items = q.items ?? [];
  const ids = new Set();
  for (const it of items) {
    if (!it.id || ids.has(it.id)) problems.push(`item id missing or duplicate: ${it.id}`);
    ids.add(it.id);
    for (const a of it.areas ?? []) if (!areas[a]) problems.push(`${it.id}: unknown area "${a}"`);
    if (!it.areas?.length) problems.push(`${it.id}: no areas`);
    if (!it.spec) problems.push(`${it.id}: no spec path`);
    else if (!existsSync(join(ROOT, it.spec))) problems.push(`${it.id}: spec ${it.spec} not found`);
  }
  // Two unmerged, assigned items may not hold one area unless files_checked says why.
  const held = new Map();
  for (const it of items.filter(i => i.assigned && !i.merged)) {
    for (const a of it.areas ?? []) {
      const other = held.get(a);
      if (other && !it.files_checked && !other.files_checked) problems.push(`area "${a}" held by both ${other.id} and ${it.id}`);
      held.set(a, it);
    }
  }
  // Every file under the covered folders is in exactly one area.
  const res = Object.entries(areas).map(([name, a]) => [name, (a.paths ?? []).map(globToRegex)]);
  let files = [];
  try {
    files = execFileSync('git', ['ls-files', '-co', '--exclude-standard'], { cwd: ROOT, encoding: 'utf8' })
      .split('\n').filter(f => f && COVERED.some(c => f.startsWith(c)) && !f.endsWith('.gitkeep'));
  } catch { problems.push('git ls-files failed'); }
  for (const f of files) {
    const hits = res.filter(([, rx]) => rx.some(r => r.test(f))).map(([n]) => n);
    if (hits.length === 0) problems.push(`no area covers ${f}`);
    else if (hits.length > 1) problems.push(`${f} is in several areas: ${hits.join(', ')}`);
  }
  // No spec mentions a turned-down idea outside "Not in scope".
  const banned = turnedDown();
  if (banned.length && existsSync(join(ROOT, 'specs'))) {
    for (const s of readdirSync(join(ROOT, 'specs')).filter(f => f.endsWith('.md') && !f.startsWith('_'))) {
      const text = read(`specs/${s}`).replace(/^## Not in scope[\s\S]*?(?=^## |(?![\s\S]))/m, '').toLowerCase();
      for (const b of banned) if (text.includes(b)) problems.push(`specs/${s} mentions turned-down "${b}" outside Not in scope`);
    }
  }
  if (items.length > 60) problems.push(`queue has ${items.length} items (limit 60): move shipped ones out`);
  return problems;
}

function checkSizes() {
  const warn = [];
  const limits = [['CLAUDE.md', 150, 'Stringer · Manager'], ['PRODUCTION.md', 80, 'Stringer · Manager'],
    ['Game/CLAUDE.md', 100, 'Stringer · Manager']];
  for (const [f, max, owner] of limits) if (existsSync(join(ROOT, f)) && lines(f) > max) warn.push(`${f}: ${lines(f)} lines (limit ${max}); ${owner} trims it`);
  if (existsSync(join(ROOT, 'specs'))) for (const s of readdirSync(join(ROOT, 'specs')).filter(f => f.endsWith('.md'))) {
    if (lines(`specs/${s}`) > 80) warn.push(`specs/${s}: ${lines(`specs/${s}`)} lines (limit 80); Stringer · Manager trims it`);
  }
  const mem = join(homedir(), '.claude', 'projects', ROOT.replace(/[:\\/]/g, '-'), 'memory');
  if (existsSync(mem)) {
    const bytes = readdirSync(mem).reduce((n, f) => n + statSync(join(mem, f)).size, 0);
    if (bytes > 20 * 1024) warn.push(`memory: ${Math.round(bytes / 1024)} KB (limit 20 KB); Stringer · Tidy or Manager merges it`);
  }
  return warn;
}

function blockedGit(cmd) {
  // Check each git command on its own, so flags of other commands (rm -f, branch names in text) don't count.
  for (const seg of cmd.split(/;|&&|\|\||\||\n/)) {
    const c = ` ${seg.replace(/\s+/g, ' ')} `;
    const git = c.match(/\bgit((?: -[cC] \S+)*) (\S+)(.*)$/);
    if (!git) continue;
    const [, pre, sub, rest] = git;
    if (/--no-verify\b/.test(c)) return 'Never skip hooks (--no-verify).';
    if (/core\.hooksPath/.test(pre)) return 'Never override hooks on the command line.';
    if (sub === 'commit' && /\s-n\b/.test(rest)) return 'Never skip hooks (--no-verify).';
    if (sub === 'push') {
      if (/(\s--force\b|\s-f\b|--force-with-lease|\s\+\S)/.test(rest)) return 'Never force-push. Fetch and rebase instead.';
      if (/(\s--delete\b|\s-d\b|\s:\S)/.test(rest)) return 'Never delete remote branches.';
      const parts = rest.trim().split(' ').filter(p => p && !p.startsWith('-'));
      if (parts.length >= 2 && !/^(main|HEAD:main|main:main|refs\/heads\/main)$/.test(parts[1])) return `Pushes go to main only (got "${parts[1]}").`;
    }
    if (sub === 'branch' && /\s-(d|D)\b|--delete\b/.test(rest)) return 'Never delete branches (one branch: main).';
    if (sub === 'config' && /core\.hooksPath/.test(rest) && !/core\.hooksPath tools\/githooks/.test(rest) && !/--get/.test(rest)) return 'core.hooksPath must stay tools/githooks.';
  }
  return null;
}

function readStdin() { try { return JSON.parse(readFileSync(0, 'utf8') || '{}'); } catch { return {}; } }

const mode = process.argv[2] ?? 'check';
if (mode === 'queue' || mode === 'check') {
  const p = checkQueue();
  const w = mode === 'check' ? checkSizes() : [];
  for (const x of w) console.log(`size warning: ${x}`);
  if (p.length) { console.log(p.map(x => `problem: ${x}`).join('\n')); process.exit(mode === 'queue' ? 1 : 0); }
  console.log('fine');
} else if (mode === 'sizes') {
  const w = checkSizes();
  console.log(w.length ? w.map(x => `size warning: ${x}`).join('\n') : 'fine');
} else if (mode === 'hook') {
  const input = readStdin();
  const reason = blockedGit(input?.tool_input?.command ?? '');
  if (reason) { console.error(`guard: ${reason}`); process.exit(2); }
} else if (mode === 'post') {
  const input = readStdin();
  const f = (input?.tool_input?.file_path ?? '').replace(/\\/g, '/');
  if (/(queue\.json|\/specs\/|design\/concept\.md)$|\/specs\//.test(f)) {
    const p = checkQueue();
    if (p.length) { console.error(`guard (queue):\n${p.join('\n')}`); process.exit(2); }
  }
} else {
  console.error(`unknown mode ${mode}`);
  process.exit(1);
}
