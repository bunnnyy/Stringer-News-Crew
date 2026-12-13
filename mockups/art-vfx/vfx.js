// Effects sheet for Painted Blocks: six effects in three ways of building them.
// <canvas class="fx" data-fx="fire|smoke|steam|flare|glass|coplights" data-style="sprite|poly|painted" data-frame="0..3">
(function () {
  const N = 64;
  const rng = (s) => () => ((s = (s * 1664525 + 1013904223) >>> 0) / 4294967296);
  const hash = (i, j) => { const s = Math.sin(i * 127.1 + j * 311.7) * 43758.5453; return s - Math.floor(s); };
  const noise = (x, y) => { const i = Math.floor(x), j = Math.floor(y), fx = x - i, fy = y - j, a = hash(i, j), b = hash(i + 1, j), c = hash(i, j + 1), d = hash(i + 1, j + 1);
    const ux = fx * fx * (3 - 2 * fx), uy = fy * fy * (3 - 2 * fy); return a + (b - a) * ux + (c - a) * uy + (a - b - c + d) * ux * uy; };
  const FIRE = ['#3e1612', '#8e2e24', '#d0502a', '#f0962f', '#ffd28a', '#fff2d6'], GREY = ['#1c1a1e', '#2e2b30', '#46424a', '#5e5a62', '#7a767e'], WHITE = ['#5e5a62', '#8a868e', '#b0acb4', '#d4d0d6', '#ece8ee'];
  function scene(g, fx) { // a little night context: sky, asphalt, a lamp-lit wall edge
    const gr = g.createLinearGradient(0, 0, 0, N); gr.addColorStop(0, '#120f18'); gr.addColorStop(1, '#221d2a'); g.fillStyle = gr; g.fillRect(0, 0, N, N);
    g.fillStyle = '#1a191d'; g.fillRect(0, 52, N, 12); g.fillStyle = '#242327'; for (let x = 0; x < N; x += 5) g.fillRect(x, 53 + (x % 3), 2, 1);
    if (fx === 'steam') { g.fillStyle = '#0e0d10'; g.beginPath(); g.ellipse(32, 54, 9, 2.5, 0, 0, Math.PI * 2); g.fill();
      g.fillStyle = '#e2761c'; g.fillRect(29, 38, 6, 16); g.fillStyle = '#e6e0d2'; g.fillRect(29, 42, 6, 3); g.fillRect(29, 48, 6, 3); }
    if (fx === 'fire') { g.fillStyle = '#0c0b0d'; g.beginPath(); g.ellipse(32, 52, 12, 5, 0, 0, Math.PI * 2); g.fill(); g.fillStyle = '#1e1c20'; g.beginPath(); g.ellipse(32, 52, 5, 2, 0, 0, Math.PI * 2); g.fill(); }
    if (fx === 'flare') { g.fillStyle = '#b03028'; g.fillRect(18, 50, 16, 3); }
    if (fx === 'glass') { g.fillStyle = '#2a2830'; g.fillRect(6, 8, 22, 30); g.fillStyle = '#0e141a'; g.fillRect(8, 10, 18, 26); }
    if (fx === 'coplights') { g.fillStyle = '#0c0d14'; g.fillRect(18, 40, 30, 10); g.fillRect(22, 34, 20, 7); g.fillStyle = '#050608'; g.fillRect(20, 48, 6, 4); g.fillRect(40, 48, 6, 4); g.fillStyle = '#2a2a30'; g.fillRect(24, 33, 16, 2); }
  }
  const px = (g, c, x, y, w = 1, h = 1) => { g.fillStyle = c; g.fillRect(Math.round(x), Math.round(y), w, h); };
  const glow = (g, x, y, r, col, a) => { g.save(); g.globalCompositeOperation = 'lighter'; const gr = g.createRadialGradient(x, y, 0, x, y, r);
    gr.addColorStop(0, `rgba(${col},${a})`); gr.addColorStop(1, `rgba(${col},0)`); g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2); g.restore(); };
  const stepGlow = (g, x, y, r, col, a) => { for (let k = 3; k >= 1; k--) { g.save(); g.globalAlpha = a * (4 - k) / 6; g.fillStyle = `rgb(${col})`; g.beginPath(); g.arc(x, y, r * k / 3, 0, Math.PI * 2); g.fill(); g.restore(); } };
  const tri = (g, c, x, y, s, a) => { g.fillStyle = c; g.beginPath(); for (let i = 0; i < 3; i++) { const t = a + i * 2.094; g.lineTo(x + Math.cos(t) * s, y + Math.sin(t) * s); } g.closePath(); g.fill(); };
  const hexa = (g, cl, cd, x, y, s, a) => { g.fillStyle = cd; g.beginPath(); for (let i = 0; i < 6; i++) { const t = a + i * 1.047; g.lineTo(x + Math.cos(t) * s, y + Math.sin(t) * s); } g.closePath(); g.fill();
    g.fillStyle = cl; g.beginPath(); g.moveTo(x, y); for (let i = -1; i < 2; i++) { const t = a + i * 1.047; g.lineTo(x + Math.cos(t) * s, y + Math.sin(t) * s); } g.closePath(); g.fill(); };
  function draw(cv) {
    const fx = cv.dataset.fx, st = cv.dataset.style, fr = +(cv.dataset.frame || 0); cv.width = N; cv.height = N; const g = cv.getContext('2d'); g.imageSmoothingEnabled = false;
    scene(g, fx); const R = rng(7 + fr * 31 + fx.length);
    if (fx === 'fire' || fx === 'smoke' || fx === 'steam') { const isFire = fx === 'fire', pal = fx === 'steam' ? WHITE : GREY, base = fx === 'steam' ? 40 : 50;
      // smoke / steam column
      if (st === 'sprite') for (let i = 0; i < 9; i++) { const y = (isFire ? 30 : base) - i * 5 - fr * 1.2, x = 32 + Math.sin(i * 0.9 + fr) * (2 + i * 0.8), r = 3 + i * 0.9;
          for (let k = 0; k < 3; k++) { g.fillStyle = pal[[1, 2, 3][k]]; g.beginPath(); g.arc(x + k * 0.8, y - k * 0.8, r - k * 1.2, 0, Math.PI * 2); g.fill(); } }
      if (st === 'poly') for (let i = 0; i < 12; i++) { const y = (isFire ? 30 : base) - i * 4 - fr * 1.2, x = 32 + Math.sin(i * 1.3 + fr) * (2 + i * 0.7) + (R() - 0.5) * 4;
          hexa(g, pal[3], pal[1 + (i % 2)], x, y, 2.5 + i * 0.6, R() * 3); }
      if (st === 'painted') { const img = g.getImageData(0, 0, N, N), d = img.data;
        for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const top = isFire ? 30 : base, h = top - y; if (h < 0) continue;
          const wdt = 3 + h * 0.45, cxp = 32 + Math.sin(y * 0.15 + fr) * h * 0.08, dx = Math.abs(x - cxp) / wdt; if (dx > 1.3) continue;
          const n = noise(x * 0.18, (y + fr * 4) * 0.18), a = Math.max(0, (1 - dx) * 0.8 + (n - 0.5) * 0.9) * Math.min(1, (60 - h) / 30) * 0.85; if (a <= 0) continue;
          const c = fx === 'steam' ? [214, 210, 218] : [80, 76, 86], i = (y * N + x) * 4; for (let k = 0; k < 3; k++) d[i + k] = d[i + k] * (1 - a) + c[k] * a; }
        g.putImageData(img, 0, 0); }
      if (isFire) { // the fire itself
        if (st === 'sprite') { const tongues = [[32, 0, 14], [26, 1.5, 10], [38, 2.2, 11], [30, 3.1, 7], [35, 4, 8]];
          for (const [x0, ph, h0] of tongues) { const h = h0 + Math.sin(fr * 1.7 + ph) * 3;
            for (let k = 0; k < 4; k++) { const hh = h * (1 - k * 0.22), w = (4.5 - k) * 1.1; g.fillStyle = FIRE[1 + k]; g.beginPath();
              g.moveTo(x0 - w, 52); g.quadraticCurveTo(x0 - w, 52 - hh * 0.6, x0 + Math.sin(fr + ph) * 1.5, 52 - hh); g.quadraticCurveTo(x0 + w, 52 - hh * 0.6, x0 + w, 52); g.closePath(); g.fill(); } }
          for (let i = 0; i < 6; i++) px(g, FIRE[4], 24 + R() * 16, 26 - R() * 14 - fr * 2); stepGlow(g, 32, 46, 16, '240,120,40', 0.35); }
        if (st === 'poly') { for (let i = 0; i < 26; i++) { const life = (i / 26 + fr * 0.08) % 1, y = 52 - life * 26, x = 32 + (R() - 0.5) * 18 * (1 - life * 0.6), s = 4.5 * (1 - life) + 1;
            tri(g, FIRE[Math.max(1, 5 - Math.floor(life * 5))], x, y, s, R() * 6); } glow(g, 32, 46, 18, '240,130,50', 0.45); }
        if (st === 'painted') { glow(g, 32, 44, 22, '220,90,40', 0.7); glow(g, 32, 46, 12, '255,180,90', 0.8); glow(g, 32, 48, 6, '255,240,210', 0.9);
          const img = g.getImageData(0, 0, N, N), d = img.data; for (let y = 22; y < 53; y++) for (let x = 14; x < 50; x++) { const h = 52 - y, wdt = 12 - h * 0.32; if (wdt <= 0 || h > 21 - (Math.abs(x - 32) < 3 ? 6 : 0)) continue;
            const n = noise(x * 0.25, (y + fr * 5) * 0.22), v = (1 - Math.abs(x - 32) / wdt) + (n - 0.5) * 1.1 - h * 0.022; if (v < 0.25) continue;
            const c = v > 0.9 ? [255, 232, 180] : v > 0.65 ? [248, 170, 70] : v > 0.45 ? [226, 100, 40] : [150, 46, 30], i = (y * N + x) * 4, a = Math.min(1, (v - 0.25) * 3);
            for (let k = 0; k < 3; k++) d[i + k] = d[i + k] * (1 - a) + c[k] * a; } g.putImageData(img, 0, 0); } } }
    if (fx === 'flare') { const sx = 34, sy = 50;
      if (st === 'sprite') { stepGlow(g, sx, sy, 22, '220,50,40', 0.55); px(g, '#ffe2c0', sx - 1, sy - 2, 3, 3); for (let i = 0; i < 14; i++) { const a = -Math.PI * (0.15 + R() * 0.7), r = 3 + R() * 14;
          px(g, i % 3 ? '#ffb070' : '#fff2d6', sx + Math.cos(a) * r, sy + Math.sin(a) * r); } }
      if (st === 'poly') { g.save(); g.globalAlpha = 0.35; g.fillStyle = '#d83a2c'; g.beginPath(); for (let i = 0; i < 8; i++) { const t = i * 0.785; g.lineTo(sx + Math.cos(t) * 20, sy + Math.sin(t) * 9); } g.closePath(); g.fill(); g.restore();
        for (let i = 0; i < 10; i++) { const a = -Math.PI * (0.15 + R() * 0.7), r = 3 + R() * 14; tri(g, i % 2 ? '#ff9a5a' : '#fff2d6', sx + Math.cos(a) * r, sy + Math.sin(a) * r, 1.6, R() * 6); } px(g, '#ffe2c0', sx - 1, sy - 2, 3, 3); }
      if (st === 'painted') { glow(g, sx, sy, 26, '220,50,40', 0.8); glow(g, sx, sy, 8, '255,220,190', 1); g.strokeStyle = 'rgba(255,190,140,.8)'; g.lineWidth = 1;
        for (let i = 0; i < 8; i++) { const a = -Math.PI * (0.15 + R() * 0.7), r = 4 + R() * 12; g.beginPath(); g.moveTo(sx + Math.cos(a) * r, sy + Math.sin(a) * r); g.lineTo(sx + Math.cos(a) * (r + 4), sy + Math.sin(a) * (r + 4)); g.stroke(); } } }
    if (fx === 'glass') { const ox = 17, oy = 24;
      for (let i = 0; i < 18; i++) { const a = R() * Math.PI * 2 - 0.4, r = 4 + R() * 26 + fr * 2, x = ox + Math.cos(a) * r * 1.1 + 8, y = oy + Math.sin(a) * r * 0.7 + R() * 10;
        if (st === 'sprite') px(g, i % 3 ? '#9fb3c0' : '#e8f4f8', x, y, 1 + (i % 2), 1);
        if (st === 'poly') { tri(g, i % 3 ? '#5d7a88' : '#c8dce6', x, y, 1.5 + R() * 2.5, R() * 6); }
        if (st === 'painted') { g.strokeStyle = i % 3 ? 'rgba(150,180,196,.7)' : 'rgba(240,250,255,.9)'; g.beginPath(); g.moveTo(x, y); g.lineTo(x - Math.cos(a) * 4, y - Math.sin(a) * 3); g.stroke(); if (i % 4 === 0) glow(g, x, y, 3, '230,245,255', 0.8); } }
      if (st !== 'painted') for (let i = 0; i < 10; i++) px(g, '#7a8e98', 34 + R() * 26, 52 + R() * 3, 1, 1); }
    if (fx === 'coplights') { const phase = fr % 2;
      const cone = (x, col, on) => { if (st === 'sprite') { for (let k = 3; k >= 1; k--) { g.save(); g.globalAlpha = (on ? 0.22 : 0.08) * (4 - k) / 2; g.fillStyle = `rgb(${col})`; g.beginPath(); g.moveTo(x, 33); g.lineTo(x - 26 * k / 3 - 4, 4); g.lineTo(x + 26 * k / 3 - 14, 4); g.closePath(); g.fill(); g.restore(); } px(g, `rgb(${col})`, x - 3, 32, 6, 2); }
        if (st === 'poly') { g.save(); g.globalAlpha = on ? 0.4 : 0.12; g.fillStyle = `rgb(${col})`; g.beginPath(); g.moveTo(x, 33); g.lineTo(x - 24, 2); g.lineTo(x - 4, 2); g.closePath(); g.fill(); g.restore(); px(g, `rgb(${col})`, x - 3, 32, 6, 2); }
        if (st === 'painted') { glow(g, x, 32, on ? 30 : 14, col, on ? 0.7 : 0.25); glow(g, x - 10, 12, on ? 22 : 10, col, on ? 0.25 : 0.08); } };
      cone(28, '200,56,58', phase === 0); cone(38, '63,114,201', phase === 1); }
    // the game's finish: reduced levels; sprites hard (no dither), others with the fine dither
    const BY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5], img = g.getImageData(0, 0, N, N), d = img.data, q = 255 / (st === 'sprite' ? 9 : 15);
    for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const i = (y * N + x) * 4, t = st === 'sprite' ? 0 : (BY[(y & 3) * 4 + (x & 3)] / 16 - 0.47) * q;
      for (let k = 0; k < 3; k++) d[i + k] = Math.round((d[i + k] + t) / q) * q; }
    g.putImageData(img, 0, 0);
  }
  document.querySelectorAll('canvas.fx').forEach(draw);
})();
