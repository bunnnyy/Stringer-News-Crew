// Prop sheet for Painted Blocks: the props you own, painted in three treatments.
// <canvas class="prop" data-prop="teddy|shoe|carseat|juice|flare|gascan|lighter|handbag|camlight|stand|tape|cassette" data-style="life|bold|worn">
// <canvas class="lineup" data-style=...> = all props at true scale beside an adult (1.8 m). Props only imply a story.
(function () {
  const N = 64;
  const hx = (h) => [parseInt(h.slice(1, 3), 16), parseInt(h.slice(3, 5), 16), parseInt(h.slice(5, 7), 16)];
  const R = (...a) => a.map(hx);
  const C = { brown: R('#3e2a1a', '#5e4028', '#7a5a3a', '#9a7a52', '#b8966a'), tan: R('#6a5a44', '#8a7658', '#a8926e', '#c4ac86', '#dcc8a2'),
    red: R('#3e1612', '#6a221c', '#8e2e24', '#b04030', '#d06a50'), white: R('#8a867e', '#a6a298', '#c2beb2', '#dcd8cc', '#f0ece0'),
    grey: R('#2e2c2a', '#46433f', '#5e5a54', '#78736a', '#98928a'), dark: R('#0e0d0f', '#18161a', '#242126', '#322e34', '#4a4650'),
    orange: R('#5a2a10', '#8a4418', '#b85e20', '#d8802c', '#f0a850'), yellow: R('#5a4a14', '#8a7420', '#b89a30', '#d8bc48', '#f0dc78'),
    blue: R('#142034', '#1e3050', '#2a4470', '#3a5a90', '#5a7ab0'), green: R('#1e2e18', '#2e4426', '#3e5a32', '#567a44', '#7a9e5e'),
    plum: R('#2a1218', '#421c26', '#5a2834', '#743646', '#94505e'), gold: R('#5a4a1a', '#8a7228', '#b09838', '#d0b850', '#ecd880'),
    pink: R('#5a2a34', '#7a3a48', '#9a4e5e', '#b86a78', '#d48e98') };
  const SIZE = { teddy: 0.35, shoe: 0.16, carseat: 0.7, juice: 0.11, flare: 0.3, gascan: 0.45, lighter: 0.08, handbag: 0.6, camlight: 0.14, stand: 1.9, tape: 0.12, cassette: 0.1 };
  function drawProp(g, prop, sty) {
    const bold = sty === 'bold', worn = sty === 'worn', detail = !bold;
    const put = (c, x, y, w = 1, h = 1) => { g.fillStyle = `rgb(${c})`; g.fillRect(Math.round(x), Math.round(y), w, h); };
    const mask = document.createElement('canvas'); mask.width = N; mask.height = N; const mg = mask.getContext('2d');
    const shape = (path, ramp) => { mg.clearRect(0, 0, N, N); mg.fillStyle = '#fff'; mg.beginPath(); path(mg); mg.fill();
      const md = mg.getImageData(0, 0, N, N).data, inside = (x, y) => x >= 0 && y >= 0 && x < N && y < N && md[(y * N + x) * 4 + 3] > 110;
      for (let y = 0; y < N; y++) { let x0 = -1, x1 = -1; for (let x = 0; x < N; x++) if (inside(x, y)) { if (x0 < 0) x0 = x; x1 = x; } if (x0 < 0) continue;
        for (let x = x0; x <= x1; x++) { if (!inside(x, y)) continue; const t = (x - x0) / Math.max(1, x1 - x0);
          let k = bold ? (t < 0.35 ? 1 : t < 0.85 ? 2 : 3) : (t < 0.25 ? 1 : t < 0.75 ? 2 : 3); if (!inside(x, y - 1)) k = Math.min(4, k + 1); if (!inside(x, y + 1)) k = Math.max(0, k - 1);
          put(ramp[k], x, y); } } };
    const poly = (pts) => (c) => { c.moveTo(pts[0][0], pts[0][1]); for (const q of pts.slice(1)) c.lineTo(q[0], q[1]); c.closePath(); };
    const ell = (x, y, rx, ry) => (c) => c.ellipse(x, y, rx, ry, 0, 0, Math.PI * 2);
    const ring = (x, y, r1, r2, a0, a1) => (c) => { c.arc(x, y, r2, a0, a1); c.arc(x, y, r1, a1, a0, true); c.closePath(); };
    const glow = (x, y, r, col, a) => { g.save(); g.globalCompositeOperation = 'lighter'; const gr = g.createRadialGradient(x, y, 0, x, y, r);
      gr.addColorStop(0, `rgba(${col},${a})`); gr.addColorStop(1, `rgba(${col},0)`); g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2); g.restore(); };
    g.fillStyle = 'rgba(0,0,0,.4)'; g.beginPath(); g.ellipse(32, 57, 20, 3, 0, 0, Math.PI * 2); g.fill();
    const P = {
      teddy() { const B = C.brown; shape(ell(23, 52, 6, 4.5), B); shape(ell(41, 52, 6, 4.5), B); shape(ell(32, 43, 11, 12), B); shape(ell(20, 41, 4, 7), B); shape(ell(44, 41, 4, 7), B);
        shape(ell(23, 20, 4, 4), B); shape(ell(41, 20, 4, 4), B); shape(ell(32, 27, 10, 9), B); shape(ell(32, 31, 4.5, 3.2), C.tan);
        if (detail) { shape(ell(32, 46, 5.5, 5.5), C.tan); put(C.tan[3], 23, 20, 2, 2); put(C.tan[3], 40, 20, 2, 2); }
        put(C.dark[0], 28, 26, 2, 2); if (worn) { put(C.dark[3], 35, 25); put(C.dark[3], 37, 27); put(C.dark[3], 36, 26); } else put(C.dark[0], 35, 26, 2, 2); put(C.dark[0], 31, 29, 2, 1); put(C.dark[1], 31, 32, 2, 1);
        if (detail) for (let y = 37; y < 55; y += 2) put(C.brown[0], 32, y); if (worn) { put(C.red[3], 39, 47, 4, 3); put(C.white[4], 39, 47, 4, 1); } },
      shoe() { shape(poly([[12, 54], [52, 54], [54, 49], [12, 49]]), C.white); shape(poly([[14, 49], [48, 49], [52, 45], [45, 39], [32, 37], [24, 31], [15, 33]]), C.red);
        shape(ell(47, 46, 6, 3), C.white); put(C.dark[1], 16, 33, 9, 2); if (detail) { for (let i = 0; i < 3; i++) put(C.white[4], 30 + i * 4, 38 + i, 3, 1); put(C.red[0], 14, 49, 38, 1); for (let x = 14; x < 52; x += 3) put(C.white[1], x, 52); }
        if (worn) { put(C.grey[2], 40, 50, 8, 2); put(C.tan[1], 18, 50, 4, 1); } },
      carseat() { const S = C.grey; shape(poly([[10, 54], [52, 54], [56, 46], [50, 40], [14, 40], [8, 46]]), S); shape(poly([[12, 42], [24, 42], [24, 14], [18, 10], [12, 14]]), S);
        shape(poly([[16, 40], [48, 40], [44, 30], [20, 30]]), C.blue); shape(poly([[15, 32], [22, 32], [22, 16], [15, 18]]), C.blue);
        shape(ring(32, 40, 21, 24, Math.PI * 1.08, Math.PI * 1.92), S); if (detail) { put(C.dark[1], 20, 30, 2, 12); put(C.dark[1], 30, 30, 2, 12); put(C.gold[3], 25, 36, 3, 2); }
        if (worn) { put(C.grey[1], 36, 44, 9, 2); put(C.tan[2], 42, 34, 3, 2); put(C.white[3], 50, 47, 4, 3); } },
      juice() { shape(poly([[22, 54], [38, 54], [38, 22], [22, 22]]), C.yellow); shape(poly([[38, 54], [44, 50], [44, 19], [38, 22]]), C.orange); shape(poly([[22, 22], [38, 22], [44, 19], [28, 19]]), C.white);
        shape(ell(30, 36, 5, 5), C.orange); if (detail) { shape(ell(32, 31, 2.5, 1.5), C.green); put(C.white[4], 24, 46, 12, 2); } shape(poly([[34, 20], [36, 20], [38, 6], [36, 6]]), C.white);
        if (worn) { shape(poly([[22, 54], [38, 54], [38, 49], [22, 50]]), C.orange); put(C.dark[2], 27, 40, 3, 2); } },
      flare() { shape(poly([[10, 50], [14, 54], [48, 30], [44, 26]]), C.red); if (detail) for (let i = 0; i < 4; i++) put(C.white[2], 18 + i * 6, 46 - i * 4, 2, 2);
        shape(ell(46, 28, 3.5, 3.5), C.tan); glow(47, 27, 16, '255,90,50', 0.9); glow(47, 27, 6, '255,230,200', 1); for (let i = 0; i < 6; i++) put([255, 220, 160], 47 + Math.cos(i) * (6 + i), 27 - Math.sin(i * 2) * (4 + i)); },
      gascan() { const Rr = C.red; shape(poly([[14, 54], [48, 54], [50, 22], [44, 16], [18, 16], [12, 22]]), Rr); shape(ring(28, 18, 4, 7, Math.PI, Math.PI * 2), C.dark);
        shape(poly([[46, 18], [52, 8], [56, 10], [50, 20]]), C.yellow); if (detail) { shape(poly([[20, 30], [42, 30], [42, 44], [20, 44]]), C.white); put(C.red[1], 24, 34, 14, 2); put(C.red[1], 24, 38, 10, 2); }
        if (worn) { put(C.dark[2], 16, 48, 10, 3); put(C.orange[2], 40, 50, 5, 2); put(C.dark[1], 30, 24, 2, 4); } },
      lighter() { shape(poly([[24, 54], [40, 54], [40, 24], [24, 24]]), C.blue); shape(poly([[24, 24], [40, 24], [40, 14], [24, 14]]), C.grey); shape(ell(34, 13, 4, 3), C.grey);
        if (detail) { put(C.dark[1], 30, 16, 2, 6); put(C.blue[4], 26, 28, 2, 22); } if (worn) { put(C.white[3], 28, 36, 8, 5); put(C.red[2], 29, 37, 6, 1); put(C.dark[3], 26, 48, 6, 3); } },
      handbag() { const Pl = C.plum; shape(ring(30, 26, 9, 12, Math.PI, Math.PI * 2), Pl); shape(poly([[14, 48], [46, 48], [42, 26], [18, 26]]), Pl); put(C.gold[3], 28, 30, 4, 3);
        shape(poly([[40, 54], [52, 54], [52, 48], [40, 48]]), C.brown); shape(poly([[20, 54], [24, 54], [26, 50], [22, 50]]), C.red); put(C.gold[3], 22, 49, 3, 1);
        shape(ell(54, 52, 2, 1.5), C.grey); put(C.gold[3], 10, 53, 2, 1); put(C.gold[3], 14, 55, 2, 1); if (detail) { put(Pl[0], 18, 38, 24, 1); put(C.white[3], 44, 50, 6, 2); }
        if (worn) { put(C.grey[3], 33, 40, 8, 2); put(C.dark[2], 16, 44, 6, 3); } },
      camlight() { shape(poly([[16, 46], [44, 46], [44, 24], [16, 24]]), C.dark); shape(poly([[44, 46], [50, 42], [50, 21], [44, 24]]), C.dark);
        g.fillStyle = 'rgb(255,236,190)'; g.fillRect(19, 27, 22, 16); glow(30, 35, 22, '255,220,160', 0.55); shape(poly([[26, 54], [34, 54], [34, 46], [26, 46]]), C.grey);
        if (detail) { for (let x = 21; x < 40; x += 4) put([255, 210, 140], x, 29, 2, 12); put(C.grey[3], 18, 25, 4, 1); } if (worn) { put(C.white[3], 46, 30, 3, 8); put(C.dark[4], 17, 44, 10, 1); } },
      stand() { for (const [x0, x1] of [[16, 30], [32, 32], [48, 34]]) shape(poly([[x0 - 1, 56], [x0 + 1, 56], [x1 + 1, 40], [x1 - 1, 40]]), C.dark); shape(poly([[31, 40], [33, 40], [33, 14], [31, 14]]), C.grey);
        shape(poly([[20, 16], [44, 16], [44, 2], [20, 2]]), C.dark); g.fillStyle = 'rgb(255,240,210)'; g.fillRect(22, 4, 20, 10); glow(32, 9, 20, '255,230,190', 0.5);
        if (detail) { put(C.grey[3], 30, 26, 4, 2); for (let x = 24; x < 42; x += 4) put([255, 220, 160], x, 5, 2, 8); } if (worn) { put(C.white[3], 31, 30, 2, 5); put(C.orange[3], 20, 14, 3, 2); } },
      tape() { shape(ell(32, 40, 15, 14), C.grey); shape(ell(32, 40, 6, 6), C.dark); if (detail) { shape(ring(32, 40, 11, 12, 0, Math.PI * 2), C.grey); }
        shape(poly([[44, 46], [50, 46], [52, 56], [46, 56]]), C.grey); if (worn) { put(C.dark[3], 22, 32, 4, 3); put(C.tan[2], 38, 30, 3, 2); } },
      cassette() { shape(poly([[12, 50], [52, 50], [52, 26], [12, 26]]), C.dark); shape(poly([[16, 30], [48, 30], [48, 38], [16, 38]]), C.white);
        put(C.red[3], 16, 32, 32, 2); if (detail) { put(C.dark[3], 18, 35, 18, 1); } shape(ell(24, 43, 4, 3), C.grey); shape(ell(40, 43, 4, 3), C.grey); put(C.dark[0], 23, 42, 2, 2); put(C.dark[0], 39, 42, 2, 2);
        if (worn) { put(C.dark[4], 30, 31, 10, 3); put(C.tan[3], 14, 47, 6, 2); } },
    };
    P[prop]();
    // worn: grime blotches and scratches on every painted pixel; bold: saturate and outline the silhouette
    const img = g.getImageData(0, 0, N, N), d = img.data, solid = (x, y) => x >= 0 && y >= 0 && x < N && y < N && d[(y * N + x) * 4 + 3] > 200 && !(d[(y * N + x) * 4] < 40 && d[(y * N + x) * 4 + 1] < 40 && d[(y * N + x) * 4 + 2] < 40 && d[(y * N + x) * 4 + 3] < 255);
    const hash = (i, j) => { const s = Math.sin(i * 127.1 + j * 311.7 + prop.length * 13) * 43758.5453; return s - Math.floor(s); };
    if (worn || sty === 'life') for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const i = (y * N + x) * 4; if (d[i + 3] < 250) continue;
      const blot = hash(Math.floor(x / 5), Math.floor(y / 5)), sp = hash(x, y); let k = 1;
      if (worn && blot > 0.72) k = 0.68; if (sp > (worn ? 0.93 : 0.97)) k *= 0.6; if (worn && sp < 0.02) k = 1.35; d[i] *= k; d[i + 1] *= k; d[i + 2] *= k; }
    if (bold) { const out = new Uint8ClampedArray(d); for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) { const i = (y * N + x) * 4;
        if (d[i + 3] > 200) { const l = (d[i] + d[i + 1] + d[i + 2]) / 3; for (let c = 0; c < 3; c++) out[i + c] = Math.min(255, l + (d[i + c] - l) * 1.35 + 8); continue; }
        if ([[1, 0], [-1, 0], [0, 1], [0, -1]].some(([a, b]) => { const j = ((y + b) * N + x + a) * 4; return x + a >= 0 && y + b >= 0 && x + a < N && y + b < N && d[j + 3] > 200; })) { out[i] = 14; out[i + 1] = 12; out[i + 2] = 16; out[i + 3] = 255; } }
      d.set(out); }
    g.putImageData(img, 0, 0);
  }
  const BY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
  const finish = (g, w, h) => { const img = g.getImageData(0, 0, w, h), d = img.data, q = 255 / 15;
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) { const i = (y * w + x) * 4; if (d[i + 3] === 0) continue; const k = x / w, t = (BY[(y & 3) * 4 + (x & 3)] / 16 - 0.47) * q;
      d[i] = Math.round((d[i] * (0.92 + 0.2 * k) + t) / q) * q; d[i + 1] = Math.round((d[i + 1] * (0.9 + 0.1 * k) + t) / q) * q; d[i + 2] = Math.round((d[i + 2] * (1.04 - 0.1 * k) + t) / q) * q; }
    g.putImageData(img, 0, 0); };
  document.querySelectorAll('canvas.prop').forEach((cv) => { cv.width = N; cv.height = N; const g = cv.getContext('2d'); drawProp(g, cv.dataset.prop, cv.dataset.style); finish(g, N, N); });
  document.querySelectorAll('canvas.lineup').forEach((cv) => { const W = 480, H = 72, GY = 68, PPM = 28, sty = cv.dataset.style, sc = sty === 'bold' ? 1.3 : 1;
    cv.width = W; cv.height = H; const g = cv.getContext('2d'); g.imageSmoothingEnabled = false;
    g.fillStyle = '#2e2838'; g.fillRect(0, GY, W, 2);
    // an adult for scale (1.8 m), plain silhouette
    g.fillStyle = '#4a4452'; const ph = 1.8 * PPM, px = 20; g.beginPath(); g.ellipse(px, GY - ph + 3.5, 3, 3.5, 0, 0, Math.PI * 2); g.fill(); g.fillRect(px - 5, GY - ph + 8, 10, ph * 0.38); g.fillRect(px - 4, GY - ph * 0.55, 3, ph * 0.55); g.fillRect(px + 1, GY - ph * 0.55, 3, ph * 0.55);
    let x = 44; for (const prop of ['stand', 'carseat', 'handbag', 'gascan', 'teddy', 'flare', 'shoe', 'tape', 'camlight', 'juice', 'cassette', 'lighter']) {
      const o = document.createElement('canvas'); o.width = N; o.height = N; const og = o.getContext('2d'); drawProp(og, prop, sty);
      const od = og.getImageData(0, 0, N, N).data; let x0 = N, y0 = N, x1 = 0, y1 = 0; for (let y = 0; y < N; y++) for (let xx = 0; xx < N; xx++) if (od[(y * N + xx) * 4 + 3] > 200) { x0 = Math.min(x0, xx); y0 = Math.min(y0, y); x1 = Math.max(x1, xx); y1 = Math.max(y1, y); }
      const k = SIZE[prop] * PPM * sc / Math.max(x1 - x0 + 1, y1 - y0 + 1), w = Math.max(1, Math.round((x1 - x0 + 1) * k)), h = Math.max(1, Math.round((y1 - y0 + 1) * k));
      g.drawImage(o, x0, y0, x1 - x0 + 1, y1 - y0 + 1, x, GY - h, w, h); x += w + 10; }
    finish(g, W, H); });
})();
