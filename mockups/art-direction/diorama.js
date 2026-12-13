// Art-direction style frames: a rough city block with the crash as a small isometric diorama, drawn by a tiny software
// renderer (depth buffer, per-pixel hand-painted textures, coloured point lights), then finished per style.
// <canvas class="dio" data-style="painted|bargain|mix"></canvas>. Adults only; props imply the story; no real names.
(function () {
  const W = 640, H = 360, A = 10, B = 11, OX = 292, OY = 132;
  const hx = (h) => [parseInt(h.slice(1, 3), 16), parseInt(h.slice(3, 5), 16), parseInt(h.slice(5, 7), 16)];
  const mix = (a, b, t) => [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t];
  const mul = (a, k) => [a[0] * k, a[1] * k, a[2] * k];
  const hash = (i, j) => { const s = Math.sin(i * 127.1 + j * 311.7) * 43758.5453; return s - Math.floor(s); };
  const noise = (x, y) => { const i = Math.floor(x), j = Math.floor(y), fx = x - i, fy = y - j;
    const a = hash(i, j), b = hash(i + 1, j), c = hash(i, j + 1), d = hash(i + 1, j + 1);
    const ux = fx * fx * (3 - 2 * fx), uy = fy * fy * (3 - 2 * fy); return a + (b - a) * ux + (c - a) * uy + (a - b - c + d) * ux * uy; };
  const STYLES = {
    painted: { // ref 1: chunky hand-painted pixel textures, warm light against a purple night, crisp cel bands
      bg: ['#1a1430', '#1a1430'], amb: [0.5, 0.44, 0.8], li: 1, grain: 0.05, levels: 11, dither: false, desat: 0,
      brick: ['#9a4c34', '#a9583c', '#86412e', '#b8653f'], mortar: '#3b2620', hl: '#d4875a', soot: '#2a1d18', grime: '#4f7a3a',
      brickB: ['#6f6a78', '#7c7686', '#625e6c', '#86808f'], mortarB: '#2e2a36', ghost: '#d9c9a0',
      stone: '#b8ad98', conc: ['#8f8a7c', '#857f71', '#9a9587'], joint: '#4e4a42', asph: ['#2b2b33', '#26262d', '#31313a'],
      line: '#d8b84a', car: '#3f7486', glass: '#16202c', metal: '#1c1820', rust: '#7a3d22', soil: ['#5a3620', '#4a2c1a'],
      gravel: '#6e6a62', pipe: '#7a8a90', lit: '#ffd28a', tv: '#6a9ae6', curtain: '#c8383a', awn: ['#2f7a52', '#e6e0d2'],
      shop: '#c8f0dc', sign: '#f0e6c8', coat: '#2e2a26', jeans: '#2f4a6a', skin: '#a07a5c', hair: '#1d1815', wood: '#7a5232' },
    bargain: { // ref 2: early-2000s mundane realism, washed photo-ish textures, flat light, beige and brown
      bg: ['#2a2622', '#2a2622'], amb: [0.6, 0.58, 0.55], li: 0.7, grain: 0.16, levels: 0, dither: false, desat: 0.3,
      brick: ['#7e5c4a', '#8a6652', '#725444', '#94705a'], mortar: '#5e5046', hl: '#a08068', soot: '#3e342e', grime: '#5e5a42',
      brickB: ['#9c9280', '#a89e8a', '#908674', '#b0a690'], mortarB: '#6e665a', ghost: '#cfc4a8',
      stone: '#b4aa96', conc: ['#a89c84', '#9c9078', '#b0a48c'], joint: '#6e6658', asph: ['#3c3a36', '#36342f', '#43413c'],
      line: '#b8a464', car: '#6e7068', glass: '#2a2e30', metal: '#2a2826', rust: '#6a4a30', soil: ['#5e4a36', '#524030'],
      gravel: '#7e786c', pipe: '#8a8e88', lit: '#e8d4a0', tv: '#8aa0c0', curtain: '#9a5a4a', awn: ['#5e6e52', '#cfc6b0'],
      shop: '#dce8d8', sign: '#e0d8c0', coat: '#4a4038', jeans: '#4a5a6a', skin: '#a8866a', hair: '#3a2e26', wood: '#7a6448' },
    mix: { // both: ref 1's chunky painting and light, ref 2's mundane muted grime and colours
      bg: ['#1c1820', '#1c1820'], amb: [0.48, 0.44, 0.62], li: 0.95, grain: 0.1, levels: 8, dither: true, desat: 0.15,
      brick: ['#844a36', '#925440', '#743f30', '#9e5e42'], mortar: '#3e2e26', hl: '#b87a58', soot: '#2a2220', grime: '#56603e',
      brickB: ['#857c70', '#90877a', '#787066', '#9a9184'], mortarB: '#3c3630', ghost: '#d2c4a0',
      stone: '#b0a690', conc: ['#9a9282', '#8e8676', '#a49c8c'], joint: '#56504a', asph: ['#302f33', '#2a292d', '#363539'],
      line: '#c8ac54', car: '#56707a', glass: '#1a2228', metal: '#211e20', rust: '#74422a', soil: ['#5a3a26', '#4a301e'],
      gravel: '#726c64', pipe: '#808a8a', lit: '#f6cc88', tv: '#7a9ad6', curtain: '#a8443a', awn: ['#3e6e50', '#dcd6c4'],
      shop: '#d0ecd8', sign: '#ece2c4', coat: '#38322c', jeans: '#3a4e64', skin: '#a07c60', hair: '#241e1a', wood: '#7a5a3a' },
  };
  STYLES.ink = Object.assign({}, STYLES.mix, { mode: 'ink', bg: ['#efe4c8', '#efe4c8'], amb: [0.6, 0.56, 0.6], grain: 0.02, levels: 0, desat: 0 });
  STYLES.onebit = Object.assign({}, STYLES.mix, { mode: 'onebit', bg: ['#16141c', '#16141c'], amb: [0.42, 0.42, 0.42], grain: 0.06, levels: 0, desat: 0 });
  STYLES.shadow = Object.assign({}, STYLES.mix, { mode: 'shadow', bg: ['#0a0b14', '#1c1630'], amb: [0.3, 0.3, 0.4], grain: 0, levels: 0, desat: 0, li: 1.25 });
  STYLES.voxel = Object.assign({}, STYLES.mix, { voxel: 0.4, levels: 0, dither: false, desat: 0.05, grain: 0, bg: ['#16131c', '#16131c'], amb: [0.5, 0.46, 0.64] });
  STYLES.facet = Object.assign({}, STYLES.ink, { facet: true });
  STYLES.lowpoly = Object.assign({}, STYLES.mix, { flatpoly: true, facet: true, levels: 0, dither: false, desat: 0.05, grain: 0, bg: ['#1c1820', '#1c1820'], amb: [0.5, 0.46, 0.64] });
  STYLES.paper = Object.assign({}, STYLES.mix, { paper: true, levels: 0, dither: false, desat: 0, grain: 0.07, bg: ['#120f16', '#120f16'], amb: [0.36, 0.32, 0.44], li: 1.4 });
  function draw(cv) {
    const st = {}; const raw = STYLES[cv.dataset.style || 'painted'];
    for (const k in raw) st[k] = typeof raw[k] === 'string' && raw[k][0] === '#' ? hx(raw[k]) : Array.isArray(raw[k]) && typeof raw[k][0] === 'string' ? raw[k].map(hx) : raw[k];
    // district variants: data-district = poor|mid|rich|industrial, data-dmode = upkeep|kit|light
    const dist = cv.dataset.district || 'mid', dmode = cv.dataset.dmode || 'upkeep';
    const D = { g: 1, trash: 6, tags: true, fe: true, lit: 0.35, wall: 'brick', planters: false, lampC: [1, 0.6, 0.24], lampI: 2.6, lampGlow: [255, 170, 70], amb: 1, flood: false, tower: true };
    const T = { upkeep: { poor: { g: 1.7, trash: 12, lit: 0.22, lampI: 0, amb: 0.85 }, rich: { g: 0.2, trash: 0, tags: false, fe: false, lit: 0.55, planters: true, lampC: [1, 0.85, 0.6], lampGlow: [255, 226, 180], brickLight: true, awn: true },
        industrial: { g: 1.3, trash: 3, fe: false, lit: 0.06, wall: 'metal', flood: true, tower: false } },
      kit: { poor: { g: 1.3, trash: 9 }, mid: { wall: 'brownstone', g: 0.8, trash: 3, fe: false }, rich: { wall: 'stucco', g: 0.2, trash: 0, tags: false, fe: false, lit: 0.55, planters: true, awn: true, tower: false },
        industrial: { wall: 'metal', g: 1.3, trash: 3, fe: false, lit: 0.06, flood: true, tower: false } },
      light: { poor: { lampC: [0.55, 0.95, 0.75], lampI: 1.3, lampGlow: [150, 240, 190], amb: 0.7, lit: 0.18 }, rich: { lampC: [1, 0.97, 0.9], lampI: 3.4, lampGlow: [255, 250, 235], amb: 1.3, lit: 0.6, uplights: true },
        industrial: { lampC: [1, 0.72, 0.28], lampI: 2.2, amb: 0.8, lit: 0.05, flood: true } } };
    Object.assign(D, (T[dmode] || {})[dist] || {});
    if (cv.dataset.district) { st.amb = st.amb.map((v) => v * D.amb);
      if (D.brickLight) st.brick = st.brick.map((c) => mix(c, [200, 150, 120], 0.25));
      if (D.awn) st.awn = [hx('#6a2434'), hx('#e6e0d2')]; if (dist === 'rich') st.car = hx('#2a3a5e'); }
    cv.width = W; cv.height = H;
    const col = new Float32Array(W * H * 3), dep = new Float32Array(W * H).fill(-1e9), alb = new Float32Array(W * H * 3), lamp = new Float32Array(W * H * 3), glw = new Float32Array(W * H * 3), em = new Uint8Array(W * H), fid = new Int32Array(W * H).fill(-1); let nid = 0;
    // background: night gradient
    for (let y = 0; y < H; y++) { const c = mix(st.bg[0], st.bg[1], y / H); for (let x = 0; x < W; x++) { const i = (y * W + x) * 3;
      col[i] = c[0]; col[i + 1] = c[1]; col[i + 2] = c[2]; } }
    const S = (x, y, z) => [OX + (x - z) * A, OY + (x + z) * A / 2 - y * B];
    const DZ = A / B;
    const lights = [
      { p: [6.1, 5.9, 5.2], c: D.lampC, i: D.lampI, r: 8 }, { p: [15.2, 1.4, 1.9], c: [0.72, 0.98, 0.85], i: 1.5, r: 4.5 },
      { p: [5.4, 0.35, 11.2], c: [1, 0.22, 0.12], i: 2.2, r: 3.6 }, { p: [11, 0.7, 4.2], c: [1, 0.95, 0.8], i: 1.0, r: 2.6 },
      { p: [3.4, 4.3, 1.5], c: [1, 0.7, 0.35], i: 0.6, r: 2 }, { p: [8.6, 7.3, 1.5], c: [1, 0.7, 0.35], i: 0.6, r: 2 },
      { p: [1.6, 4.4, 11.6], c: [0.45, 0.6, 1], i: 0.5, r: 2 } ];
    if (D.flood) lights.push({ p: [17, 7, 2.2], c: [1, 0.98, 0.92], i: 3.2, r: 10 });
    if (D.uplights) lights.push({ p: [9, 0.6, 3.4], c: [1, 0.95, 0.85], i: 1.4, r: 4 }, { p: [3.4, 0.6, 9], c: [1, 0.95, 0.85], i: 1.4, r: 4 });
    const light = (P, n) => { let r = 0, g = 0, b = 0;
      const sh = n[1] > 0.5 ? 1 : n[0] > 0.5 ? 0.82 : 0.64;
      for (const L of lights) { const dx = L.p[0] - P[0], dy = L.p[1] - P[1], dz = L.p[2] - P[2], d = Math.hypot(dx, dy, dz);
        if (d > L.r) continue; const nd = Math.max(0, (n[0] * dx + n[1] * dy + n[2] * dz) / (d + 1e-4) * 0.75 + 0.25);
        const a = Math.pow(1 - d / L.r, 2) * L.i * nd * st.li; r += L.c[0] * a; g += L.c[1] * a; b += L.c[2] * a; }
      return [st.amb[0] * sh + r, st.amb[1] * sh + g, st.amb[2] * sh + b, r, g, b, sh]; };
    const put = (k, a, L, e) => { alb[k * 3] = a[0]; alb[k * 3 + 1] = a[1]; alb[k * 3 + 2] = a[2]; em[k] = e ? 1 : 0;
      lamp[k * 3] = L ? L[3] : 1; lamp[k * 3 + 1] = L ? L[4] : 1; lamp[k * 3 + 2] = L ? L[5] : 1; fid[k] = nid; };
    const grainy = (c, u, v) => { const k = 1 + (hash(Math.floor(u * 10), Math.floor(v * 10)) - 0.5) * st.grain * 2; return mul(c, k); };
    function face(O, U, V, n, tex) { nid++;
      const p0 = S(...O), pu = S(O[0] + U[0], O[1] + U[1], O[2] + U[2]), pv = S(O[0] + V[0], O[1] + V[1], O[2] + V[2]);
      const su = [pu[0] - p0[0], pu[1] - p0[1]], sv = [pv[0] - p0[0], pv[1] - p0[1]], det = su[0] * sv[1] - su[1] * sv[0];
      if (Math.abs(det) < 1e-6) return;
      const xs = [p0[0], pu[0], pv[0], pu[0] + sv[0]], ys = [p0[1], pu[1], pv[1], pu[1] + sv[1]];
      const lu = Math.hypot(...U), lv = Math.hypot(...V);
      let flatC = null; if (st.flatpoly) { let a = [0, 0, 0], n0 = 0; for (let i = 0; i < 5; i++) for (let j = 0; j < 5; j++) { const uu = (i + 0.5) / 5, vv = (j + 0.5) / 5;
        const t = tex(uu * lu, vv * lv, [O[0] + U[0] * uu + V[0] * vv, O[1] + U[1] * uu + V[1] * vv, O[2] + U[2] * uu + V[2] * vv]); if (t && !t[3]) { a[0] += t[0]; a[1] += t[1]; a[2] += t[2]; n0++; } }
        if (n0) flatC = a.map((v) => v / n0); }
      for (let y = Math.max(0, Math.floor(Math.min(...ys))); y <= Math.min(H - 1, Math.ceil(Math.max(...ys))); y++)
        for (let x = Math.max(0, Math.floor(Math.min(...xs))); x <= Math.min(W - 1, Math.ceil(Math.max(...xs))); x++) {
          const qx = x + 0.5 - p0[0], qy = y + 0.5 - p0[1], u = (qx * sv[1] - qy * sv[0]) / det, v = (su[0] * qy - su[1] * qx) / det;
          if (u < 0 || u > 1 || v < 0 || v > 1) continue;
          const P = [O[0] + U[0] * u + V[0] * v, O[1] + U[1] * u + V[1] * v, O[2] + U[2] * u + V[2] * v];
          const d = P[0] + P[2] + P[1] * DZ, k = y * W + x; if (d < dep[k] - 1e-3) continue;
          let uu = u, vv = v, tint = 1, edgeC = false;
          if (st.voxel) { const c0 = st.voxel, um = u * lu, vm = v * lv, iu = Math.floor(um / c0), iv = Math.floor(vm / c0);
            uu = Math.min(1, (iu + 0.5) * c0 / lu); vv = Math.min(1, (iv + 0.5) * c0 / lv); tint = 0.92 + 0.16 * hash(iu + nid * 7, iv);
            edgeC = um - iu * c0 < 0.05 || vm - iv * c0 < 0.05; }
          if (st.facet) { const c0 = 2.2, um = u * lu, vm = v * lv, iu = Math.floor(um / c0), iv = Math.floor(vm / c0), fu = um / c0 - iu, fv = vm / c0 - iv, tr = fu > fv ? 1 : 0;
            tint = 0.86 + 0.28 * hash(iu * 2 + tr + nid * 5, iv); }
          const Pq = (st.voxel) ? [O[0] + U[0] * uu + V[0] * vv, O[1] + U[1] * uu + V[1] * vv, O[2] + U[2] * uu + V[2] * vv] : P;
          let t = tex(uu * lu, vv * lv, Pq); if (!t) continue;
          if (flatC && !t[3]) t = flatC.slice();
          if (st.paper && !t[3] && (u * lu < 0.06 || (1 - u) * lu < 0.06 || v * lv < 0.06 || (1 - v) * lv < 0.06)) t = [236, 230, 214];
          dep[k] = d;
          let c; if (t[3]) { c = t; put(k, t, null, 1); } else { const L = light(st.facet ? P : Pq, n); let g2 = mul(st.voxel ? t : grainy(t, u * lu + P[0] * 0.37, v * lv + P[2] * 0.41), tint * (edgeC ? 0.78 : 1));
            if (st.facet) { const Lf = light(P, n); L[3] = Lf[3] * tint; L[4] = Lf[4] * tint; L[5] = Lf[5] * tint; }
            c = [g2[0] * L[0], g2[1] * L[1], g2[2] * L[2]]; put(k, g2, L, 0); }
          col[k * 3] = c[0]; col[k * 3 + 1] = c[1]; col[k * 3 + 2] = c[2]; } }
    const box = (x0, x1, y0, y1, z0, z1, top, px, pz) => {
      face([x0, y1, z0], [x1 - x0, 0, 0], [0, 0, z1 - z0], [0, 1, 0], top);
      face([x1, y0, z0], [0, 0, z1 - z0], [0, y1 - y0, 0], [1, 0, 0], px || top);
      face([x0, y0, z1], [x1 - x0, 0, 0], [0, y1 - y0, 0], [0, 0, 1], pz || px || top); };
    const flat = (c) => () => c;
    function sprite(x, y, z, rx, ry, c, hl) { nid++; const [cx, cy] = S(x, y, z), d0 = x + z + y * DZ + 0.3;
      for (let py = Math.floor(cy - ry); py <= cy + ry; py++) for (let px = Math.floor(cx - rx); px <= cx + rx; px++) {
        const dx = (px + 0.5 - cx) / rx, dy = (py + 0.5 - cy) / ry, rr = dx * dx + dy * dy; if (rr > 1 || px < 0 || py < 0 || px >= W || py >= H) continue;
        const k = py * W + px; if (d0 < dep[k]) continue; dep[k] = d0;
        const L = light([x, y, z], [0.4, 0.8, 0.45]); const sh = 1.05 - 0.45 * dy - 0.25 * dx - 0.25 * rr;
        let cc = [c[0] * L[0] * sh, c[1] * L[1] * sh, c[2] * L[2] * sh]; if (hl && dx < -0.2 && dx > -0.6 && dy < -0.3 && dy > -0.7) cc = mul(cc, 1.6);
        col[k * 3] = cc[0]; col[k * 3 + 1] = cc[1]; col[k * 3 + 2] = cc[2]; put(k, mul(c, sh), L, 0); } }
    function glow(x, y, z, r, c, a) { const [cx, cy] = S(x, y, z);
      for (let py = Math.floor(cy - r); py <= cy + r; py++) for (let px = Math.floor(cx - r); px <= cx + r; px++) {
        if (px < 0 || py < 0 || px >= W || py >= H) continue; const d = Math.hypot(px + 0.5 - cx, py + 0.5 - cy) / r; if (d > 1) continue;
        const f = Math.pow(1 - d, 2) * a, k = (py * W + px) * 3; glw[k] += c[0] * f; glw[k + 1] += c[1] * f; glw[k + 2] += c[2] * f; } }

    // ---- textures (u, v in metres on the face; P = world point) ----
    const brick = (u, v, pal, mortar) => { const bw = 0.9, bh = 0.36, row = Math.floor(v / bh), off = row % 2 ? bw / 2 : 0;
      const cc = Math.floor((u + off) / bw), fu = u + off - cc * bw, fv = v - row * bh;
      if (fu < 0.09 || fv < 0.09) return mortar; let c = pal[Math.floor(hash(row, cc) * 4)];
      if (fv > bh - 0.1) c = mix(c, st.hl, pal === st.brick ? 0.45 : 0.25); else if (fu < 0.2) c = mul(c, 0.86);
      if (v < 1.3) c = mix(c, st.soot, Math.min(0.9, (1 - v / 1.3) * 0.55 * D.g));
      const gt = 0.7 + (1 - D.g) * 0.22, n = noise(u * 0.7, v * 0.7); if (n > gt) c = mix(c, st.grime, Math.min(0.7, (n - gt) * 3.2 * D.g));
      if (noise(u * 1.9 + 9, v * 0.4) > 0.78 + (1 - D.g) * 0.2) c = mix(c, st.soot, 0.45 * D.g); return c; };
    const ramp = (a) => a.map(hx), BS = ramp(['#8a6250', '#966c58', '#a27862', '#ae846c']), ST = ramp(['#b8ad98', '#c4b8a2', '#ccc0aa', '#d6cab4']), MT = ramp(['#3e3a3c', '#4a4648', '#5a5658', '#6a6466']);
    const wallA = (u, v) => { if (D.wall === 'brownstone') { const bw = 1.8, bh = 0.6, row = Math.floor(v / bh), off = row % 2 ? bw / 2 : 0, cc = Math.floor((u + off) / bw), fu = u + off - cc * bw, fv = v - row * bh;
        if (Math.abs(v % 3 - 2.9) < 0.12) return mix(st.stone, [255, 255, 255], 0.1); if (fu < 0.06 || fv < 0.06) return mul(BS[0], 0.8);
        let c = BS[Math.floor(hash(row, cc) * 4)]; if (fv > bh - 0.08) c = mix(c, st.hl, 0.3); if (v < 1.3) c = mix(c, st.soot, (1 - v / 1.3) * 0.4 * D.g); return c; }
      if (D.wall === 'stucco') { let c = ST[Math.floor(noise(u * 1.5, v * 1.5) * 3.99)]; if (Math.abs(v % 3 - 2.95) < 0.08 || Math.abs(u % 4) < 0.05) c = mul(c, 0.86); if (v < 0.6) c = mix(c, st.soot, (1 - v / 0.6) * 0.3 * D.g); return c; }
      if (D.wall === 'metal') { let c = MT[Math.floor(u * 4) % 2 ? 1 : 2]; if (Math.floor(u * 4) % 2 && (u * 4) % 1 < 0.2) c = MT[3]; const r = noise(u * 1.2, v * 1.2); if (r > 0.62) c = mix(c, st.rust, Math.min(0.8, (r - 0.62) * 3));
        if (v < 1.3) c = mix(c, st.soot, (1 - v / 1.3) * 0.5); return c; }
      return brick(u, v, st.brick, st.mortar); };
    const windowTex = (u, v, wu, wv, kind) => { // wu, wv = window-local metres (0..1.1, 0..1.6)
      if (wu < 0.08 || wu > 1.02 || wv < 0.08 || wv > 1.52) return st.stone;
      if (kind === 3 && wv < 0.55 && wu > 0.2 && wu < 0.9) return (Math.floor(wv * 10) % 2 ? mul(st.conc[0], 0.9) : st.conc[2]); // AC unit
      if (Math.abs(wu - 0.55) < 0.05 || Math.abs(wv - 0.85) < 0.05) return st.metal;
      if (kind === 0) { if (wu < 0.28 || wu > 0.82) return [...mul(st.curtain, 0.8), 1]; return [...st.lit, 1]; }
      if (kind === 1) return [...mul(st.tv, 0.75 + 0.25 * hash(Math.floor(wv * 4), 1)), 1];
      return (wu + wv * 0.6) % 0.9 < 0.12 ? mix(st.glass, st.pipe, 0.35) : st.glass; };
    const facadeA = (u, v) => { // the tenement along the back right: bodega, door, two floors of windows, fire-escape wall
      if (u > 11.5 && u < 17.5 && v < 3.45) { const su = u - 11.5;
        if (v < 0.3) return st.stone; if (v > 2.65) { if (v > 2.8 && v < 3.3 && su > 0.4 && su < 5.6 && hash(Math.floor(su * 5), 3) > 0.35 && Math.floor(su * 5) % 3 !== 2) return [...mul(st.curtain, 1.1), 1];
          return [...st.sign, 1]; }
        if (su % 2 < 0.12 || v < 0.42) return st.metal;
        if (v < 1.9 && hash(Math.floor(su * 6), Math.floor(v * 5)) > 0.55) return [...mix(st.shop, [[230, 80, 60], [240, 200, 80], [80, 140, 220]][Math.floor(hash(Math.floor(su * 6), 7) * 3)], 0.6), 1];
        return [...st.shop, 1]; }
      if (u > 9 && u < 10.3 && v < 2.4) return v > 1.5 && u > 9.3 && u < 10 ? [...mul(st.lit, 0.5), 1] : mul(st.wood, 0.6);
      for (const [fv, fl] of [[3.7, 0], [6.7, 1]]) { const wv = v - fv;
        for (let k = 0; k < 7; k++) { const wu = u - (0.8 + k * 2.6); if (u > 11 && fl === 0 && k > 3 && k < 7 && false) continue;
          if (wu >= 0 && wu <= 1.1) { if (wv >= 0 && wv <= 1.6) { const r = hash(k, fl); return windowTex(u, v, wu, wv, r < D.lit ? 0 : r < D.lit + 0.1 ? 1 : r < D.lit + 0.27 && D.wall !== 'stucco' ? 3 : 2); }
            if (wv > 1.6 && wv < 1.85) return st.stone;
            if (wv < 0 && wv > -1.3 && hash(Math.floor(wu * 9), k) > 0.55) return mix(brick(u, v, st.brick, st.mortar), st.soot, 0.55 + wv * 0.3); } } }
      return wallA(u, v); };
    const facadeB = (u, v) => { // the older painted wall on the left: ghost ad, tagged shutter, stoop door
      if (D.tags && u > 2.5 && u < 9.5 && v > 3.6 && v < 5.9) { const gu = u - 2.5, gv = v - 3.6;
        if (noise(u * 2, v * 2) > 0.62) return brick(u, v, st.brickB, st.mortarB);
        const letter = gv > 0.6 && gv < 1.7 && Math.floor(gu * 2.2) % 3 !== 2 && hash(Math.floor(gu * 2.2), Math.floor(gv * 3)) > 0.3;
        return letter ? mix(st.curtain, st.ghost, 0.35) : mix(st.ghost, brick(u, v, st.brickB, st.mortarB), 0.25); }
      if (u > 5.5 && u < 10 && v > 0.2 && v < 2.8) { const su = u - 5.5, sv = v - 0.2;
        const tag = D.tags && noise(su * 1.4, sv * 3) > 0.62 && sv < 2 && sv > 0.4 ? [st.curtain, st.tv, st.line, st.awn[0]][Math.floor(noise(su * 0.8 + 3, 1) * 4)] : null;
        if (tag) return tag; return Math.floor(sv * 8) % 2 ? mul(st.conc[1], 0.75) : mul(st.conc[0], 0.85); }
      if (u > 1.2 && u < 2.4 && v < 2.5) return v > 1.4 && v < 2.1 && u > 1.4 && u < 2.2 ? st.glass : mul(st.wood, 0.5);
      if (u > 10.8 && u < 11.9 && v > 3.6 && v < 5.2) return windowTex(u, v, u - 10.8, v - 3.6, 1);
      return D.wall !== 'brick' ? wallA(u + 7, v) : brick(u, v, st.brickB, st.mortarB); };
    const walk = (u, v, P) => { const gx = P[0] / 1.5, gz = P[2] / 1.5, fx = gx - Math.floor(gx), fz = gz - Math.floor(gz);
      const edge = (P[2] > 3.7 && P[2] < 4.01 && P[0] > 3.7) || (P[0] > 3.7 && P[0] < 4.01 && P[2] > 3.7); if (edge) return mul(st.conc[2], 1.12);
      if (fx < 0.05 || fz < 0.05) return st.joint; let c = st.conc[Math.floor(hash(Math.floor(gx), Math.floor(gz)) * 3)];
      if (Math.abs(fx - fz) < 0.03 && hash(Math.floor(gx), Math.floor(gz) + 5) > 0.6) return st.joint;
      if (hash(Math.floor(P[0] * 6), Math.floor(P[2] * 6)) > 0.985) return mul(c, 0.55);
      if (noise(P[0] * 0.8, P[2] * 0.8) > 0.66) c = mix(c, st.soot, 0.35); return c; };
    const road = (u, v, P) => { const x = P[0], z = P[2];
      if (Math.hypot(x - 15, z - 11) < 0.55) return Math.floor((x - 14) * 6) % 2 === Math.floor((z - 10) * 6) % 2 ? mul(st.metal, 1.4) : st.metal;
      if (((z > 12.55 && z < 12.66) || (z > 12.76 && z < 12.87)) && Math.floor(x / 1.2) % 4 !== 3 && noise(x * 2, z) > 0.3) return st.line;
      let c = st.asph[Math.floor(hash(Math.floor(x * 9), Math.floor(z * 9)) * 3)];
      if (x > 13 && x < 16.5 && z > 5 && z < 6.8) c = mul(c, 0.82);
      if (Math.hypot((x - 7) / 1.25, (z - 8.75) / 0.65) < 1) c = mul(c, 0.55);
      if (Math.hypot((x - 11.3) / 1.4, (z - 4.5) / 0.6) < 1) c = mix(c, st.glass, 0.6);
      for (const sx of [10.35, 11.65]) if (z > 9.3 && z < 13.6 && Math.abs(x - sx - Math.sin(z * 1.3) * 0.12) < 0.13) c = mul(c, 0.6);
      if (x > 9.4 && x < 13 && z > 4.2 && z < 10.5 && hash(Math.floor(x * 14), Math.floor(z * 14)) > 0.965) return mix(st.pipe, [230, 240, 255], 0.5);
      if (noise(x * 1.3, z * 1.3) > 0.72 && Math.abs(noise(x * 6, z * 6) - 0.5) < 0.04) return mul(c, 0.5);
      return c; };
    const card = (u, v) => (Math.floor(u * 9) % 2 ? [150, 112, 70] : [170, 130, 84]);
    const soil = (u, v, P, face) => { const d = 3 - v; if (st.paper) return d < 0.12 ? [236, 230, 214] : card(u, v); // d = depth below street
      if (face === 'x' && Math.hypot(u - 7.5, d - 1.7) < 0.5) { const r = Math.hypot(u - 7.5, d - 1.7); return r > 0.38 ? mul(st.pipe, 0.8) : r < 0.1 ? st.metal : mix(st.pipe, st.rust, noise(u * 4, d * 4)); }
      if (face === 'z' && u > 10.5 && u < 15 && d > 1.3) { const au = u - 12.75, ad = d - 3; const r = Math.hypot(au / 2.2, ad / 1.6);
        if (r < 0.62) return mul(st.metal, 0.6); if (r < 1) return brick(u, d * 0.8, st.brick, st.mortar); }
      if (d < 0.22) return face === 'z' && u < 4 || face === 'x' && u < 4 ? st.conc[1] : st.asph[1];
      if (d < 0.55) return hash(Math.floor(u * 8), Math.floor(d * 10)) > 0.5 ? st.gravel : mul(st.gravel, 0.75);
      let c = st.soil[Math.floor(noise(u * 2, d * 2) * 2)]; if (hash(Math.floor(u * 4), Math.floor(d * 4)) > 0.93) c = mul(st.gravel, 0.9);
      return mul(c, 1 - d * 0.12); };
    const metal = (u, v) => hash(Math.floor(u * 10), Math.floor(v * 10)) > 0.8 ? st.rust : st.metal;
    const paint = (u, v) => { let c = st.car; if (Math.abs(u - 2.3) < 0.03 || Math.abs(u - 3.4) < 0.03) c = mul(c, 0.6); if (v > 0.55) c = mix(c, [255, 255, 255], 0.12); return c; };

    // ---- the diorama ----
    // base block with its cut faces (street layers, a pipe, a brick sewer arch)
    face([20, -3, -2], [0, 0, 16], [0, 3, 0], [1, 0, 0], (u, v, P) => soil(u - 2, v, P, 'x'));
    face([0, -3, 14], [20, 0, 0], [0, 3, 0], [0, 0, 1], (u, v, P) => soil(u, v, P, 'z'));
    face([4, 0, 4], [16, 0, 0], [0, 0, 10], [0, 1, 0], road);
    box(1, 20, 0, 0.2, -2, 4, walk, walk, (u, v) => mul(st.conc[2], 1.05 - v));
    box(-2, 4, 0, 0.2, 4, 14, walk, (u, v) => mul(st.conc[2], 1.05 - v), (u, v) => soil(u, v * 15, [0, 0, 0], 'z'));
    // buildings: back right tenement (A) and back left older block (B), cut like a diorama
    const TH = st.paper ? 0.85 : -2;
    if (st.paper) { box(1, 20, 0.2, 10, TH, 1, card, card, (u, v) => facadeA(u, v)); box(0.85, 1, 0.2, 7, 1, 14, card, (u, v) => facadeB(u - 3, v), card); } else {
    box(1, 20, 0.2, 10, -2, 1, (u, v) => (v < 0.4 || u > 18.6 ? st.stone : mul(st.metal, 1.5)), (u, v) => brick(u, v, st.brick, st.mortar), (u, v) => facadeA(u, v));
    box(1, 20, 10, 10.4, -2, 1.3, flat(st.stone), flat(mul(st.stone, 0.9)), flat(mul(st.stone, 0.9)));
    box(-2, 1, 0.2, 7, -2, 14, (u, v) => (u > 2.6 || v > 15.6 ? st.stone : mul(st.metal, 1.5)), (u, v) => facadeB(u - 3, v), (u, v) => brick(u, v, st.brickB, st.mortarB));
    box(-2, 1.3, 7, 7.35, -2, 14, flat(st.stone), flat(mul(st.stone, 0.9)), flat(mul(st.stone, 0.9)));
    }
    // water tower on the roof
    if (!st.paper && D.tower) for (const [lx, lz] of [[15.2, -1.6], [16.8, -1.6], [15.2, 0], [16.8, 0]]) box(lx, lx + 0.15, 10.4, 11.6, lz, lz + 0.15, metal);
    if (!st.paper && D.tower) box(15, 17.1, 11.6, 13.4, -1.8, 0.3, (u, v) => st.wood, (u, v) => (Math.floor(u * 5) % 2 ? mul(st.wood, 0.85) : st.wood), (u, v) => (Math.abs(v - 0.5) < 0.06 || Math.abs(v - 1.3) < 0.06 ? st.metal : Math.floor(u * 5) % 2 ? mul(st.wood, 0.85) : st.wood));
    // fire escape on A
    if (D.fe) for (const y of [3.1, 6.1]) { box(2.4, 7.6, y, y + 0.08, 1, 2, metal); box(2.4, 7.6, y + 0.85, y + 0.93, 1.92, 2, metal);
      for (let x = 2.4; x <= 7.6; x += 0.9) box(x, x + 0.06, y, y + 0.9, 1.94, 2, metal); }
    if (D.fe) for (let k = 0; k < 10; k++) box(3.2 + k * 0.42, 3.62 + k * 0.42, 3.15 + k * 0.29, 3.21 + k * 0.29, 1.2, 1.8, metal);
    // bodega awning and the overhead lamp
    box(12.3, 18.7, 2.75, 2.95, 1, 2.3, (u, v) => (Math.floor(u * 2) % 2 ? st.awn[1] : st.awn[0]), flat(st.awn[0]), (u, v) => (Math.floor(u * 2) % 2 ? st.awn[1] : st.awn[0]));
    box(5.95, 6.15, 0.2, 6.5, 3.4, 3.6, metal); box(6, 6.2, 6.3, 6.45, 3.5, 5.2, metal);
    box(5.75, 6.45, 5.95, 6.3, 4.85, 5.55, flat(st.metal), flat([...mix(st.lit, [255, 255, 255], 0.3), 1]), flat([...mix(st.lit, [255, 255, 255], 0.3), 1]));
    // trash bags piled in the corner, a dented bin
    for (const [bx, bz, r, gn] of [[1.7, 1.5, 0.55, 0], [2.6, 1.4, 0.5, 1], [1.6, 2.5, 0.5, 0], [2.4, 2.3, 0.45, 0], [2, 1.9, 0.42, 1], [3.3, 1.6, 0.4, 0], [8.5, 1.5, 0.5, 0], [9.2, 1.6, 0.45, 1], [1.6, 6.5, 0.5, 0], [1.7, 7.4, 0.45, 0], [19, 1.6, 0.5, 0], [18.4, 1.5, 0.4, 1]].slice(0, D.trash))
      sprite(bx, 0.6, bz, r * 13, r * 10, gn ? st.grime : mul(st.metal, 1.3), true);
    if (D.planters) for (const [qx, qz] of [[8, 3.2], [19, 3.2], [3.2, 6.5], [3.2, 12.5]]) { box(qx - 0.45, qx + 0.45, 0.2, 0.75, qz - 0.4, qz + 0.4, flat(st.stone), flat(mul(st.stone, 0.85)));
      sprite(qx, 1.3, qz, 9, 8, [62, 110, 70], true); sprite(qx + 0.2, 1.7, qz - 0.1, 6, 5, [74, 128, 80], true); }
    if (D.trash > 0) box(3.6, 4.2, 0.2, 1.1, 1.2, 1.8, (u, v) => mul(st.pipe, 0.8), (u, v) => (Math.floor(v * 6) % 2 ? mul(st.pipe, 0.75) : st.pipe));
    // hydrant and the wreck nosed into it
    box(10.75, 11.2, 0.2, 0.95, 3.3, 3.75, flat([176, 52, 40]), flat([150, 42, 34])); sprite(10.97, 1.0, 3.52, 3, 2, [190, 60, 46], true);
    for (const [wx, wz] of [[11.98, 5.2], [11.98, 8.1]]) box(wx, wx + 0.14, 0, 0.62, wz, wz + 0.72, flat([16, 16, 18]));
    box(10, 12, 0.3, 1.1, 4.6, 9.3, (u, v) => (v < 1.2 ? mul(st.car, 0.7 + 0.3 * hash(Math.floor(u * 5), Math.floor(v * 5))) : paint(u, v)), (u, v) => paint(u, v),
      (u, v) => (v > 0.35 && v < 0.6 && (u < 0.45 || u > 1.55) ? [230, 40, 30, 1] : u > 0.7 && u < 1.3 && v > 0.1 && v < 0.3 ? st.stone : paint(u, v)));
    box(10.15, 11.85, 1.1, 1.65, 5.9, 8.4, flat(mul(st.car, 0.9)), (u, v) => (u < 0.12 || u > 2.38 || Math.abs(u - 1.2) < 0.08 ? mul(st.car, 0.8) : (u + v) % 1.1 < 0.12 ? mix(st.glass, st.pipe, 0.5) : st.glass),
      (u, v) => (u < 0.12 || u > 1.58 ? mul(st.car, 0.8) : (u + v) % 1 < 0.1 ? mix(st.glass, st.pipe, 0.5) : st.glass));
    const PW = [236, 230, 214];
    const person = (um, vm, w, h, cols) => { // a flat paper figure: head, torso, arms, legs; white cut border
      const inside = (m) => { const hx2 = w / 2, hy = h - 0.17; if (Math.hypot(um - hx2, vm - hy) < 0.14 + m) return 'skin';
        if (um > 0.13 - m && um < w - 0.13 + m && vm > 0.84 - m && vm < h - 0.3 + m) return 'top';
        if ((um > 0.02 - m && um < 0.13 + m || um > w - 0.13 - m && um < w - 0.02 + m) && vm > 0.95 - m && vm < h - 0.35 + m) return 'top';
        if ((um > 0.17 - m && um < 0.33 + m || um > w - 0.33 - m && um < w - 0.17 + m) && vm > 0.02 - m && vm < 0.86 + m) return 'legs'; return null; };
      const c = inside(0); if (c) return c === 'skin' ? (vm > h - 0.12 ? st.hair : st.skin) : cols[c]; return inside(0.05) ? PW : null; };
    const standee = (x, z, w, h, fig) => { const s2 = 0.7071; face([x - w / 2 * s2, 0.2, z + w / 2 * s2], [w * s2, 0, -w * s2], [0, h, 0], [s2, 0, s2], (u, v) => fig(u, v, w, h)); };
    if (st.paper) {
      // the victim as a flat cut-out lying on the road, like a sticker; teddy and stringer and bystander as standees
      face([5.7, 0.02, 8.3], [3.6, 0, 0], [0, 0, 1.6], [0, 1, 0], (u, v) => { const x = u, z = v; const inS = (m) => (Math.hypot(x - 0.35, z - 0.45) < 0.18 + m) || (x > 0.5 - m && x < 2.2 + m && z > 0.15 - m && z < 0.75 + m) || (x > 2.2 - m && x < 3.35 + m && z > 0.22 - m && z < 0.68 + m) || (x > 0.75 - m && x < 0.95 + m && z > 0.7 - m && z < 1.45 + m);
        return inS(0) ? (Math.hypot(x - 0.35, z - 0.45) < 0.18 ? st.hair : x > 2.2 ? st.jeans : x > 0.75 && x < 0.95 && z > 1.25 ? st.skin : st.coat) : inS(0.06) ? PW : null; });
      standee(3.25, 9.2, 0.75, 1.9, (u, v, w, h) => { if (u > 0.55 && u < 0.75 && v > 1.45 && v < 1.62) return st.metal; return person(u, v, w, h, { top: [70, 64, 56], legs: st.jeans }); });
      standee(16.1, 2.7, 0.75, 1.85, (u, v, w, h) => person(u, v, w, h, { top: [140, 110, 60], legs: st.jeans }));
      standee(8.15, 9.6, 0.4, 0.42, (u, v) => { const r = (m) => Math.hypot(u - 0.2, v - 0.14) < 0.13 + m || Math.hypot(u - 0.2, v - 0.31) < 0.09 + m || Math.hypot(u - 0.1, v - 0.38) < 0.04 + m || Math.hypot(u - 0.3, v - 0.38) < 0.04 + m;
        return r(0) ? st.wood : r(0.035) ? PW : null; });
    } else {
    // the victim (adult, face down), car seat, teddy, a lit flare
    box(6.2, 7.9, 0, 0.3, 8.45, 9.05, (u, v) => mul(st.coat, 0.95 + 0.1 * hash(Math.floor(u * 6), Math.floor(v * 6))), flat(mul(st.coat, 0.85)));
    box(7.9, 9.05, 0, 0.22, 8.5, 8.98, flat(st.jeans), flat(mul(st.jeans, 0.85)));
    box(6.45, 6.65, 0, 0.12, 9.05, 9.75, flat(st.coat)); box(6.42, 6.68, 0, 0.1, 9.75, 9.95, flat(st.skin));
    sprite(5.95, 0.2, 8.75, 3.2, 2.6, st.hair, false);
    }
    box(8.6, 9.15, 0, 0.35, 10, 10.55, flat([96, 98, 108])); box(8.6, 9.15, 0.35, 0.95, 10, 10.16, flat([84, 86, 96]));
    if (!st.paper) sprite(8.15, 0.2, 9.6, 2.4, 2.4, st.wood, true); if (!st.paper) sprite(8.0, 0.38, 9.55, 1, 1, st.wood, false); if (!st.paper) sprite(8.32, 0.38, 9.62, 1, 1, st.wood, false);
    box(5.2, 5.6, 0, 0.06, 11, 11.09, flat([200, 50, 40]));
    // the stringer on the corner, filming (adult, camcorder up, red light on)
    if (!st.paper) {
    box(3.1, 3.4, 0.2, 1.05, 9.1, 9.35, flat(st.jeans)); box(3.0, 3.5, 1.05, 1.75, 9.05, 9.4, flat([70, 64, 56]), flat([60, 56, 48]));
    box(3.12, 3.38, 1.75, 2.05, 9.1, 9.35, flat(st.hair), flat(st.skin), flat(st.skin)); box(3.4, 3.75, 1.55, 1.75, 9.1, 9.3, flat(st.metal));
    // a bystander under the awning (adult, eating, unbothered)
    box(15.9, 16.25, 0.2, 1.0, 2.6, 2.85, flat(st.jeans)); box(15.8, 16.35, 1.0, 1.7, 2.55, 2.9, flat([140, 110, 60]), flat([120, 96, 52]));
    box(15.93, 16.22, 1.7, 2.0, 2.6, 2.85, flat(st.hair), flat(st.skin), flat(st.skin)); box(16.3, 16.45, 1.5, 1.62, 2.75, 2.95, flat(st.lit));
    }
    // steam stack over the manhole, overhead wire, glows
    box(14.8, 15.2, 0, 1.4, 10.8, 11.2, (u, v) => st.awn[1], flat([226, 110, 40]), (u, v) => (Math.floor(v * 3) % 2 ? [226, 110, 40] : st.awn[1]));
    const sk = mix(st.ghost, [255, 255, 255], 0.3);
    for (let i = 0; i < 9; i++) glow(15 + Math.sin(i) * 0.3, 1.6 + i * 0.55, 11 - i * 0.1, 9 + i * 1.6, sk, 0.22 - i * 0.015);
    const wire = (a, b, sag) => { for (let t = 0; t <= 1; t += 0.004) { const x = a[0] + (b[0] - a[0]) * t, y = a[1] + (b[1] - a[1]) * t - Math.sin(t * Math.PI) * sag, z = a[2] + (b[2] - a[2]) * t;
      const [px, py] = S(x, y, z), k = Math.round(py) * W + Math.round(px); if (k >= 0 && k < W * H) { col[k * 3] = 14; col[k * 3 + 1] = 12; col[k * 3 + 2] = 16; alb[k * 3] = alb[k * 3 + 1] = alb[k * 3 + 2] = 14; lamp[k * 3] = lamp[k * 3 + 1] = lamp[k * 3 + 2] = 0; fid[k] = -2; dep[k] = 999; } } };
    wire([1, 6.4, 10], [9, 8.5, 1], 0.9); wire([1, 6.2, 6], [6.1, 6.4, 3.6], 0.5);
    if (D.lampI > 0) glow(6.1, 5.95, 5.2, 18, D.lampGlow, 0.9); if (D.flood) { glow(17, 7, 2.2, 22, [255, 250, 235], 0.8); box(16.6, 17.4, 6.8, 7.3, 1, 1.6, flat(st.metal), flat([255, 250, 235, 1]), flat([255, 250, 235, 1])); } glow(5.4, 0.15, 11.05, 22, [255, 70, 40], 0.85); glow(5.4, 0.1, 11.05, 5, [255, 230, 190], 1);
    glow(15, 3.1, 1.2, 26, st.shop, 0.25); glow(10.3, 0.75, 9.35, 4, [255, 60, 40], 0.7); glow(11.7, 0.75, 9.35, 4, [255, 60, 40], 0.7);
    glow(3.7, 1.66, 9.3, 2.5, [255, 40, 30], 1);
    // ---- finish: each direction composes the same buffers its own way ----
    const img = cv.getContext('2d').createImageData(W, H), d = img.data;
    const BY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
    const B8 = [0,32,8,40,2,34,10,42,48,16,56,24,50,18,58,26,12,44,4,36,14,46,6,38,60,28,52,20,62,30,54,22,3,35,11,43,1,33,9,41,51,19,59,27,49,17,57,25,15,47,7,39,13,45,5,37,63,31,55,23,61,29,53,21].map((v) => (v + 0.5) / 64);
    const INK = ['#1a1520', '#efe4c8', '#decea8', '#b8452e', '#e0a24a', '#4a7ab8', '#5a8a5a', '#c8383a', '#f6dc8a', '#8a5a8a', '#6a6a78', '#28202e', '#7a4a3a', '#3e3e4a', '#9a8a7a'].map(hx);
    const lum = (r, g, b) => (r * 0.3 + g * 0.59 + b * 0.11) / 255;
    const edge = (k, x, y) => { if (fid[k] < 0 && fid[k] !== -2) return false; for (const [ox, oy] of [[1, 0], [0, 1], [-1, 0], [0, -1]]) {
      const xx = x + ox, yy = y + oy; if (xx < 0 || yy < 0 || xx >= W || yy >= H) continue; const k2 = yy * W + xx;
      if (fid[k2] !== fid[k] && dep[k2] < dep[k] - 0.02) return true; } return false; };
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const k = y * W + x; let r = col[k * 3] + glw[k * 3], g = col[k * 3 + 1] + glw[k * 3 + 1], b = col[k * 3 + 2] + glw[k * 3 + 2];
      const bgp = dep[k] < -1e8;
      if (st.mode === 'ink') { // tabloid crime comic: ink outlines, flat saturated fills in 3 tones, halftone dots in shadow
        if (bgp) { const dot = Math.hypot((x % 6) - 2.5, (y % 6) - 2.5) < 1.1; [r, g, b] = dot ? [222, 206, 176] : [239, 228, 200]; }
        else if (edge(k, x, y) || fid[k] === -2) { r = 26; g = 21; b = 32; }
        else { let a = [alb[k * 3], alb[k * 3 + 1], alb[k * 3 + 2]]; const l0 = lum(...a); a = a.map((v) => Math.max(0, Math.min(255, l0 * 255 + (v - l0 * 255) * 1.7)));
          if (st.facet && !em[k]) { let best = INK[0], bd = 1e9; for (const p of INK) { const dd = (a[0] - p[0]) ** 2 * 0.3 + (a[1] - p[1]) ** 2 * 0.59 + (a[2] - p[2]) ** 2 * 0.11; if (dd < bd) { bd = dd; best = p; } } a = best.slice(); }
          const ll = em[k] ? 9 : lum(lamp[k * 3] * 255, lamp[k * 3 + 1] * 255, lamp[k * 3 + 2] * 255) + (st.facet ? 0.62 : 0.3);
          if (em[k]) a = mul(a, 1.15); else if (ll > 0.85) a = mix(mul(a, 1.2), [255, 236, 190], 0.25); else if (ll > 0.5) a = mul(a, 0.92);
          else { const rx = (x + y) % 5, ry = (x - y + 100) % 5; a = Math.hypot(rx - 2, ry - 2) < (st.facet ? 0.9 : 1.3) ? [40, 30, 52] : mul(a, st.facet ? 0.78 : 0.7); }
          const gl = lum(glw[k * 3], glw[k * 3 + 1], glw[k * 3 + 2]); if (gl > 0.35) a = mix(a, [glw[k * 3], glw[k * 3 + 1], glw[k * 3 + 2]].map((v) => Math.min(255, v * 2)), 0.6);
          [r, g, b] = a; } }
      else if (st.mode === 'onebit') { // newsprint: two inks, fine 8x8 dither, red only for trouble
        const red = (em[k] && alb[k * 3] > alb[k * 3 + 1] * 1.6 && alb[k * 3] > 150) || (glw[k * 3] > 60 && glw[k * 3] > glw[k * 3 + 1] * 2);
        const l = Math.pow(Math.min(1, lum(r, g, b) * 1.35), 0.8), on = !bgp && fid[k] !== -2 && !edge(k, x, y) && l > B8[(y & 7) * 8 + (x & 7)];
        [r, g, b] = red && l > B8[(y & 7) * 8 + (x & 7)] * 0.6 ? [214, 52, 44] : on ? [232, 222, 196] : [22, 20, 28]; }
      else if (st.mode === 'shadow') { // shadow play: the world is black cut-outs, only light has colour, in hard bands
        if (bgp) { const t = y / H; [r, g, b] = mix([10, 11, 20], [34, 26, 56], t); }
        else if (em[k]) { [r, g, b] = mul([alb[k * 3], alb[k * 3 + 1], alb[k * 3 + 2]], 1.2); }
        else { const lr = lamp[k * 3], lg = lamp[k * 3 + 1], lb = lamp[k * 3 + 2], ll = Math.max(lr, lg, lb);
          const hue = ll > 0 ? [lr / ll * 255, lg / ll * 255, lb / ll * 255] : [0, 0, 0]; const tint = mul([alb[k * 3], alb[k * 3 + 1], alb[k * 3 + 2]], 0.08);
          [r, g, b] = ll > 0.9 ? mix(hue, [255, 245, 220], 0.25) : ll > 0.4 ? mix(mul(hue, 0.55), tint, 0.3) : ll > 0.14 ? mix(mul(hue, 0.2), [16, 16, 26], 0.5) : [12 + tint[0], 13 + tint[1], 22 + tint[2]]; }
        r += glw[k * 3] * 0.8; g += glw[k * 3 + 1] * 0.8; b += glw[k * 3 + 2] * 0.8; }
      else { if (st.desat) { const l = r * 0.3 + g * 0.59 + b * 0.11; r += (l - r) * st.desat; g += (l - g) * st.desat; b += (l - b) * st.desat; }
        if (st.levels && !bgp) { const q = 255 / (st.levels - 1), t = st.dither ? (BY[(y & 3) * 4 + (x & 3)] / 16 - 0.47) * q : 0;
          r = Math.round((r + t) / q) * q; g = Math.round((g + t) / q) * q; b = Math.round((b + t) / q) * q; } }
      d[k * 4] = r; d[k * 4 + 1] = g; d[k * 4 + 2] = b; d[k * 4 + 3] = 255; }
    cv.getContext('2d').putImageData(img, 0, 0);
  }
  document.querySelectorAll('canvas.dio').forEach(draw);
})();
