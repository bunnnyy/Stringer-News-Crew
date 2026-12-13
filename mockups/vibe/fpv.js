// First-person street at the crash, drawn to the art bible (Painted Blocks, Grimy Detail, Painted Glow, Game Scale):
// a tiny ray-cast renderer (exact planes, depth buffer, painted textures per pixel, coloured lights, fog), 640x360.
// <canvas class="fpv" data-vibe="base|story|alive|arrival|audience"></canvas>; needs ../art-characters/chars2.js first.
// Adults only; original names; no gore close-ups.
(function () {
  const W = 640, H = 360;
  const hx = (h) => [parseInt(h.slice(1, 3), 16), parseInt(h.slice(3, 5), 16), parseInt(h.slice(5, 7), 16)];
  const mix = (a, b, t) => [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t];
  const mul = (a, k) => [a[0] * k, a[1] * k, a[2] * k];
  const hash = (i, j) => { const s = Math.sin(i * 127.1 + j * 311.7) * 43758.5453; return s - Math.floor(s); };
  const noise = (x, y) => { const i = Math.floor(x), j = Math.floor(y), fx = x - i, fy = y - j, a = hash(i, j), b = hash(i + 1, j), c = hash(i, j + 1), d = hash(i + 1, j + 1);
    const ux = fx * fx * (3 - 2 * fx), uy = fy * fy * (3 - 2 * fy); return a + (b - a) * ux + (c - a) * uy + (a - b - c + d) * ux * uy; };
  const R = (...a) => a.map(hx);
  const M = { brick: R('#5e3224', '#743f30', '#844a36', '#925440', '#b87a58'), mortar: hx('#3e2e26'), soot: hx('#2a2220'), grime: hx('#56603e'),
    brick2: R('#5a5048', '#6a6058', '#787066', '#857c70', '#9a9184'), conc: R('#6e685c', '#7a7466', '#857c70', '#8e8676', '#a49c8c'), joint: hx('#4a453f'),
    asph: R('#1e1d21', '#242327', '#2a292d', '#302f33', '#3e3d43'), line: hx('#c8ac54'), metal: hx('#211e20'), rust: hx('#74422a'), stone: hx('#b0a690'),
    glass: hx('#1a2228'), lit: hx('#f6cc88'), tv: hx('#7a9ad6'), shop: hx('#d0ecd8'), car: R('#34444c', '#3e5058', '#4a5e68', '#56707a', '#86a2ac'),
    coat: hx('#6e624e'), jeans: hx('#2c384e'), hair: hx('#1e1a16'), skin: hx('#7a5c46'), awn: [hx('#3e6e50'), hx('#dcd6c4')], curtain: hx('#a8443a') };
  function draw(cv) {
    const vibe = cv.dataset.vibe || 'base', V = { story: ['story', 'arrival', 'witness', 'true', 'hands', 'bend', 'aired'].includes(vibe), alive: vibe === 'alive', crowd: vibe === 'audience', arrival: vibe === 'arrival',
      bent: vibe === 'bend' || vibe === 'aired', aired: vibe === 'aired', watch: vibe === 'witness', hands: vibe === 'hands' };
    cv.width = W; cv.height = H; const g = cv.getContext('2d');
    const col = new Float32Array(W * H * 3), dep = new Float32Array(W * H).fill(1e9), glw = new Float32Array(W * H * 3);
    // camera: standing on the road a few metres from the victim, looking down the street at the wreck
    const C = [2.0, 1.7, 7.2], T = [0.5, 0.5, 15.5], f0 = [T[0] - C[0], T[1] - C[1], T[2] - C[2]], fl = Math.hypot(...f0), F = f0.map((v) => v / fl);
    const Rt = (() => { const r = [F[2], 0, -F[0]], l = Math.hypot(...r); return r.map((v) => v / l); })();
    const Up = [Rt[1] * F[2] - Rt[2] * F[1], Rt[2] * F[0] - Rt[0] * F[2], Rt[0] * F[1] - Rt[1] * F[0]].map((v) => -v);
    const FOC = 320 / Math.tan(37 * Math.PI / 180);
    const rays = new Float32Array(W * H * 3);
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const sx = (x + 0.5 - W / 2) / FOC, sy = -(y + 0.5 - H / 2) / FOC, k = (y * W + x) * 3;
      const d = [F[0] + Rt[0] * sx + Up[0] * sy, F[1] + Rt[1] * sx + Up[1] * sy, F[2] + Rt[2] * sx + Up[2] * sy], l = Math.hypot(...d); rays[k] = d[0] / l; rays[k + 1] = d[1] / l; rays[k + 2] = d[2] / l; }
    const proj = (P) => { const d = [P[0] - C[0], P[1] - C[1], P[2] - C[2]], z = d[0] * F[0] + d[1] * F[1] + d[2] * F[2];
      return [W / 2 + (d[0] * Rt[0] + d[1] * Rt[1] + d[2] * Rt[2]) / z * FOC, H / 2 - (d[0] * Up[0] + d[1] * Up[1] + d[2] * Up[2]) / z * FOC, z]; };
    cv._proj = proj;
    // lights: sodium lamps, the bodega, windows, the headlight, hazards; extras per idea
    const lights = [];
    const lampPos = [[4.6, 4], [-4.6, 15], [4.6, 30], [-4.6, 45], [4.6, 60], [-4.6, 75]];
    for (const [x, z] of lampPos) lights.push({ p: [x - Math.sign(x) * 1.5, 7.2, z], c: [1, 0.6, 0.24], i: 3.2, r: 13 });
    lights.push({ p: [7.2, 1.6, 17.5], c: [0.72, 0.98, 0.85], i: 2.2, r: 7 }, { p: [1.0, 0.7, 16.8], c: [1, 0.95, 0.8], i: 1.6, r: 6 }, { p: [2.5, 0.8, 16.8], c: [1, 0.6, 0.15], i: 0.8, r: 3 });
    if (V.story) lights.push({ p: [3.1, 1.2, 18.5], c: [1, 0.85, 0.6], i: 1.0, r: 3 }, { p: [2.9, 0.1, 12.2], c: [0.6, 0.8, 1], i: 0.8, r: 1.6 });
    if (V.alive) lights.push({ p: [-7.4, 1.5, 34], c: [0.85, 0.95, 1], i: 2.4, r: 7 }, { p: [-2, 2.2, 76], c: [1, 0.9, 0.7], i: 2, r: 10 });
    if (V.aired) lights.push({ p: [-1.2, 0.3, 11.6], c: [1, 0.22, 0.12], i: 2.4, r: 5 }, { p: [3.3, 2.2, 11.2], c: [1, 0.95, 0.85], i: 2.8, r: 8 });
    if (V.watch) lights.push({ p: [2.0, 1.6, 7.6], c: [1, 0.92, 0.78], i: 1.4, r: 9 }, { p: [6.2, 1.4, 17], c: [0.7, 0.8, 1], i: 0.6, r: 2 });
    if (V.crowd) lights.push({ p: [-5.2, 1.4, 17.5], c: [0.7, 0.8, 1], i: 0.6, r: 2 }, { p: [-5.8, 1.4, 22], c: [0.7, 0.8, 1], i: 0.6, r: 2 });
    const AMB = V.watch ? [0.34, 0.31, 0.46] : [0.46, 0.42, 0.6], FOG = [44, 38, 56], wet = V.alive ? 1 : 0.45;
    const light = (P, n) => { const sh = n[1] > 0.5 ? 1 : Math.abs(n[0]) > 0.5 ? 0.8 : 0.66; let r = AMB[0] * sh, gg = AMB[1] * sh, b = AMB[2] * sh;
      for (const L of lights) { const dx = L.p[0] - P[0], dy = L.p[1] - P[1], dz = L.p[2] - P[2], d = Math.hypot(dx, dy, dz); if (d > L.r) continue;
        const nd = Math.max(0, (n[0] * dx + n[1] * dy + n[2] * dz) / (d + 1e-4) * 0.75 + 0.25), a = Math.pow(1 - d / L.r, 2) * L.i * nd; r += L.c[0] * a; gg += L.c[1] * a; b += L.c[2] * a; }
      return [r, gg, b]; };
    // a plane face: O corner, U and V edge vectors (orthogonal), n normal; tex(u, v, P) -> [r,g,b] or [r,g,b,1] emissive or null
    function face(O, U, V, n, tex) {
      const lu = Math.hypot(...U), lv = Math.hypot(...V), uh = U.map((v) => v / lu), vh = V.map((v) => v / lv);
      if ((C[0] - O[0]) * n[0] + (C[1] - O[1]) * n[1] + (C[2] - O[2]) * n[2] <= 0) return;
      const cs = [O, [O[0] + U[0], O[1] + U[1], O[2] + U[2]], [O[0] + V[0], O[1] + V[1], O[2] + V[2]], [O[0] + U[0] + V[0], O[1] + U[1] + V[1], O[2] + U[2] + V[2]]].map(proj);
      let x0 = 0, x1 = W - 1, y0 = 0, y1 = H - 1;
      if (cs.every((c) => c[2] > 0.05)) { x0 = Math.max(0, Math.floor(Math.min(...cs.map((c) => c[0])))); x1 = Math.min(W - 1, Math.ceil(Math.max(...cs.map((c) => c[0]))));
        y0 = Math.max(0, Math.floor(Math.min(...cs.map((c) => c[1])))); y1 = Math.min(H - 1, Math.ceil(Math.max(...cs.map((c) => c[1])))); }
      const on = (O[0] - C[0]) * n[0] + (O[1] - C[1]) * n[1] + (O[2] - C[2]) * n[2];
      for (let y = y0; y <= y1; y++) for (let x = x0; x <= x1; x++) { const k = y * W + x, rk = k * 3, dn = rays[rk] * n[0] + rays[rk + 1] * n[1] + rays[rk + 2] * n[2];
        if (dn >= -1e-6) continue; const t = on / dn; if (t <= 0.05 || t >= dep[k]) continue;
        const P = [C[0] + rays[rk] * t, C[1] + rays[rk + 1] * t, C[2] + rays[rk + 2] * t], q = [P[0] - O[0], P[1] - O[1], P[2] - O[2]];
        const u = q[0] * uh[0] + q[1] * uh[1] + q[2] * uh[2], v = q[0] * vh[0] + q[1] * vh[1] + q[2] * vh[2]; if (u < 0 || v < 0 || u > lu || v > lv) continue;
        const tc = tex(u, v, P); if (!tc) continue; dep[k] = t; let c;
        if (tc[3]) c = tc; else { const L = light(P, n), gr = 1 + (hash(Math.floor(u * 12), Math.floor(v * 12) + Math.floor(P[0] * 7)) - 0.5) * 0.12; c = [tc[0] * L[0] * gr, tc[1] * L[1] * gr, tc[2] * L[2] * gr]; }
        const fo = 1 - Math.exp(-t * 0.028); col[rk] = c[0] + (FOG[0] - c[0]) * fo; col[rk + 1] = c[1] + (FOG[1] - c[1]) * fo; col[rk + 2] = c[2] + (FOG[2] - c[2]) * fo; } }
    const box = (x0, x1, y0, y1, z0, z1, tex) => {
      face([x0, y1, z0], [x1 - x0, 0, 0], [0, 0, z1 - z0], [0, 1, 0], (u, v, P) => tex('top', u, v, P));
      face([x1, y0, z0], [0, 0, z1 - z0], [0, y1 - y0, 0], [1, 0, 0], (u, v, P) => tex('px', u, v, P));
      face([x0, y0, z1], [0, 0, z0 - z1], [0, y1 - y0, 0], [-1, 0, 0], (u, v, P) => tex('nx', u, v, P));
      face([x1, y0, z0], [x0 - x1, 0, 0], [0, y1 - y0, 0], [0, 0, -1], (u, v, P) => tex('nz', u, v, P));
      face([x0, y0, z1], [x1 - x0, 0, 0], [0, y1 - y0, 0], [0, 0, 1], (u, v, P) => tex('pz', u, v, P)); };
    const flat = (c) => () => c;
    const billboard = (x, z, w, h, y, samp) => { const r = [Rt[0], 0, Rt[2]], l = Math.hypot(...r), rr = r.map((v) => v / l), n = [-F[0], 0, -F[2]], nl = Math.hypot(...n);
      face([x - rr[0] * w / 2, y, z - rr[2] * w / 2], [rr[0] * w, 0, rr[2] * w], [0, h, 0], n.map((v) => v / nl), (u, v) => samp(u / w, 1 - v / h)); };
    const glow = (P, rad, c, a) => { const [sx, sy, z] = proj(P); if (z <= 0.1) return; const r = rad / z * FOC * 0.06; const k0 = Math.round(sy) * W + Math.round(sx);
      if (k0 >= 0 && k0 < W * H && dep[k0] < z - 0.6) return;
      for (let y = Math.floor(sy - r); y <= sy + r; y++) for (let x = Math.floor(sx - r); x <= sx + r; x++) { if (x < 0 || y < 0 || x >= W || y >= H) continue;
        const d = Math.hypot(x + 0.5 - sx, y + 0.5 - sy) / r; if (d > 1) continue; const ff = Math.pow(1 - d, 2) * a, k = (y * W + x) * 3; glw[k] += c[0] * ff; glw[k + 1] += c[1] * ff; glw[k + 2] += c[2] * ff; } };

    // ---- textures (painted to the material rules) ----
    const brick = (u, v, pal) => { const bw = 0.9, bh = 0.36, row = Math.floor(v / bh), off = row % 2 ? bw / 2 : 0, cc = Math.floor((u + off) / bw), fu = u + off - cc * bw, fv = v - row * bh;
      if (fu < 0.09 || fv < 0.09) return M.mortar; let c = pal[Math.floor(hash(row, cc) * 4)]; if (fv > bh - 0.1) c = mix(c, pal[4], 0.5); else if (fu < 0.2) c = mul(c, 0.86);
      if (v < 1.3) c = mix(c, M.soot, (1 - v / 1.3) * 0.6); const n = noise(u * 0.7, v * 0.7); if (n > 0.66) c = mix(c, M.grime, Math.min(0.7, (n - 0.66) * 3));
      if (noise(u * 1.9 + 9, v * 0.4) > 0.76) c = mix(c, M.soot, 0.5); if (hash(row + 3, cc) > 0.93) c = mul(c, 0.7); return c; };
    const windowT = (wu, wv, kind, seed) => { if (wu < 0.1 || wu > 1.2 || wv < 0.1 || wv > 1.7) return M.stone;
      if (Math.abs(wu - 0.65) < 0.05 || Math.abs(wv - 0.95) < 0.05) return M.metal;
      if (kind === 'lit') { if (wu < 0.35 || wu > 0.95) return [...mul(M.curtain, 0.85), 1]; return [...M.lit, 1]; }
      if (kind === 'tv') return [...mul(M.tv, 0.7 + 0.3 * hash(seed, Math.floor(wv * 3))), 1];
      if (kind === 'watcher') { const px = wu - 0.65, py = wv - 0.75; if (Math.hypot(px, py - 0.45) < 0.17 || (Math.abs(px) < 0.3 && py < 0.32 && py > -0.6)) return [26, 22, 28, 1]; return [...M.lit, 1]; }
      if (kind === 'twitch') { if (wu < 0.75) return [...mul(M.curtain, 0.9), 1]; return (wu > 0.85 && wu < 1.0 && wv > 0.9 && wv < 1.2) ? [210, 180, 150, 1] : [...mul(M.lit, 0.8), 1]; }
      if (kind === 'ac') { if (wv < 0.6 && wu > 0.25 && wu < 1.05) return Math.floor(wv * 12) % 2 ? mul(M.conc[1], 0.8) : M.conc[3]; }
      return (wu + wv * 0.6) % 1.0 < 0.1 ? mix(M.glass, M.conc[2], 0.4) : M.glass; };
    const facade = (u, v, side, seg) => { // u along the street (z), v up; storey 3.6, windows 1.3 x 1.8 sill 1.0
      const floor = Math.floor(v / 3.6), fv = v - floor * 3.6, bay = Math.floor((u - 1) / 3), fu = u - 1 - bay * 3;
      if (floor === 0) { const shop = side + seg; // ground floor: shops, shutters, doors
        if (side === 'R' && seg === 1) { if (fv > 2.9 && fv < 3.5) { const lz = u - 3; return lz > 0.3 && lz < 7.4 && Math.floor(lz * 3.2) % 4 !== 3 && fv > 3.0 && fv < 3.4 && hash(Math.floor(lz * 3.2), 1) > 0.2 ? [...mul(M.curtain, V.alive && Math.floor(lz * 3.2) % 5 === 2 ? 0.35 : 1.25), 1] : [...hx('#ece2c4'), 1]; }
          if (fv > 0.3 && fv < 2.7 && u > 3 && u < 11) { if ((u - 3) % 2 < 0.12) return M.metal; return hash(Math.floor(u * 5), Math.floor(fv * 4)) > 0.6 ? [...mix(M.shop, [[220, 90, 60], [230, 200, 90], [90, 140, 210]][Math.floor(hash(Math.floor(u * 5), 3) * 3)], 0.6), 1] : [...M.shop, 1]; } }
        if (V.alive && side === 'L' && seg === 2 && fv > 0.3 && fv < 2.8) { const lz = u - 2; if (lz > 0 && lz < 12) { if (lz % 1.5 < 0.1) return M.metal; const mz = lz % 1.5;
            if (fv < 1.4 && Math.hypot(mz - 0.75, fv - 0.8) < 0.42) return Math.hypot(mz - 0.75, fv - 0.8) < 0.3 ? [120, 150, 170, 1] : [200, 210, 214, 1]; return [...hx('#dff0f4'), 1]; } }
        if (fu > 0.9 && fu < 2.2 && fv < 2.6 && bay % 3 === 1) return fv > 1.6 && fv < 2.3 && fu > 1.1 && fu < 2.0 ? [...mul(M.lit, 0.45), 1] : mul(hx('#4a3220'), 0.7);
        if (fv > 0.2 && fv < 2.8 && bay % 3 === 0) { const tag = noise(u * 1.3, fv * 2.6) > 0.62 && fv > 0.5 && fv < 2.2 ? [M.curtain, M.tv, M.line, M.awn[0]][Math.floor(noise(u * 0.7 + 3, 1) * 4)] : null;
          return tag || (Math.floor(fv * 8) % 2 ? mul(M.conc[1], 0.72) : mul(M.conc[0], 0.8)); }
        return brick(u, v, seg % 2 ? M.brick2 : M.brick); }
      const wv = fv - 1.0, wu = fu - 0.85; if (wu >= 0 && wu <= 1.3 && wv >= 0 && wv <= 1.8) { const r = hash(bay * 7 + (side === 'L' ? 1 : 9), floor * 13 + seg);
        let kind = r < 0.3 ? 'lit' : r < 0.36 ? 'tv' : r < 0.5 ? 'ac' : 'dark'; if (V.alive && r > 0.5 && r < 0.64) kind = 'tv'; if (V.alive && r > 0.64 && r < 0.72) kind = 'lit';
        if (V.crowd && side === 'R' && seg === 2 && floor === 1 && bay === 1) kind = 'watcher';
        if (V.watch && ((side === 'R' && seg === 2 && floor === 1 && bay === 1) || (side === 'L' && seg === 1 && floor === 2 && bay === 2) || (side === 'L' && seg === 2 && floor === 1 && bay === 1))) kind = 'watcher';
        if (V.watch && side === 'R' && seg === 2 && floor === 2 && bay === 2) kind = 'twitch'; return windowT(wu, wv, kind, bay + floor * 3); }
      if (wu >= -0.1 && wu <= 1.4 && wv > 1.8 && wv < 2.05) return M.stone;
      if (wu >= 0 && wu <= 1.3 && wv < 0 && wv > -1.3 && hash(Math.floor(wu * 9), bay) > 0.55) return mix(brick(u, v, seg % 2 ? M.brick2 : M.brick), M.soot, 0.6 + wv * 0.3);
      return brick(u, v, seg % 2 ? M.brick2 : M.brick); };
    const walkT = (u, v, P) => { const gx = P[0] / 1.5, gz = P[2] / 1.5, fx = gx - Math.floor(gx), fz = gz - Math.floor(gz);
      if (Math.abs(Math.abs(P[0]) - 4) < 0.25) return mul(M.conc[4], 0.95); if (fx < 0.04 || fz < 0.04) return M.joint;
      let c = M.conc[Math.floor(hash(Math.floor(gx), Math.floor(gz)) * 4)]; if (hash(Math.floor(P[0] * 6), Math.floor(P[2] * 6)) > 0.985) c = mul(c, 0.5);
      if (noise(P[0] * 0.8, P[2] * 0.8) > 0.64) c = mix(c, M.soot, 0.4); return c; };
    const roadT = (u, v, P) => { const x = P[0], z = P[2];
      if (Math.abs(x + 2.5) < 0.6 && Math.abs(z - 26) < 0.6 && Math.hypot(x + 2.5, z - 26) < 0.55) return M.metal;
      if ((Math.abs(x + 0.12) < 0.06 || Math.abs(x - 0.12) < 0.06) && noise(z * 0.5, 3) > 0.28) return M.line;
      let c = M.asph[Math.floor(hash(Math.floor(x * 9), Math.floor(z * 9)) * 4)];
      if (x > -3 && x < -0.8 && z > 22 && z < 26) c = mul(c, 0.8);
      if (Math.hypot((x - 0.4) / 1.3, (z - 13.45) / 0.75) < 1) c = mul(c, 0.5);
      if (V.story) for (const sx of [1.05, 2.3]) { const cx = sx - Math.pow(Math.max(0, (17 - z) / 8), 1.5) * 2.9; if (z > 8.5 && z < 17.2 && Math.abs(x - cx) < 0.2) c = mix(c, [4, 4, 6], 0.75); }
      if (x > 0 && x < 3.5 && z > 14 && z < 17.5 && hash(Math.floor(x * 16), Math.floor(z * 16)) > 0.95) return mix(M.conc[4], [230, 240, 255], 0.5);
      if (noise(x * 1.2, z * 1.2) > 0.7 && Math.abs(noise(x * 5, z * 5) - 0.5) < 0.04) c = mul(c, 0.5);
      if (noise(x * 0.45 + 7, z * 0.3) > 0.62 - wet * 0.08) c = mix(c, [22, 24, 30], 0.5);
      return c; };
    const metalT = (s, u, v) => (hash(Math.floor(u * 10), Math.floor(v * 10)) > 0.82 ? M.rust : M.metal);

    // ---- the street ----
    face([-4, 0, -6], [8, 0, 0], [0, 0, 110], [0, 1, 0], roadT);
    box(-8, -4, 0, 0.2, -6, 104, (s, u, v, P) => (s === 'top' ? walkT(u, v, P) : mul(M.conc[4], 0.95 - v)));
    box(4, 8, 0, 0.2, -6, 104, (s, u, v, P) => (s === 'top' ? walkT(u, v, P) : mul(M.conc[4], 0.95 - v)));
    const segsL = [[-6, 12, 14.6], [12, 26, 11], [26, 44, 16.6], [44, 60, 12], [60, 104, 15]], segsR = [[-6, 10, 11], [10, 24, 14.6], [24, 40, 11], [40, 58, 16.6], [58, 104, 12]];
    segsL.forEach(([z0, z1, h], i) => box(-16, -8, 0.2, h, z0, z1, (s, u, v, P) => (s === 'px' ? facade(P[2] - z0, P[1] - 0.2, 'L', i) : s === 'top' ? mul(M.stone, 0.7) : brick(u, v, M.brick))));
    segsR.forEach(([z0, z1, h], i) => box(8, 16, 0.2, h, z0, z1, (s, u, v, P) => (s === 'nx' ? facade(P[2] - z0, P[1] - 0.2, 'R', i) : s === 'top' ? mul(M.stone, 0.7) : brick(u, v, M.brick))));
    segsL.forEach(([z0, z1, h]) => box(-8.2, -7.8, h, h + 0.45, z0, z1, flat(M.stone))); segsR.forEach(([z0, z1, h]) => box(7.8, 8.2, h, h + 0.45, z0, z1, flat(M.stone)));
    box(-16, 16, 0, 20, 104, 106, (s, u, v, P) => (s === 'nz' ? facade(P[0] + 16, P[1], 'F', 5) : M.metal));
    // fire escapes on the left tenements
    for (const [z0, z1] of [[1, 8], [29, 38]]) for (const y of [3.8, 7.4, 11]) { box(-7.9, -6.9, y, y + 0.08, z0, z1, metalT); box(-7.0, -6.9, y + 0.08, y + 1.0, z0, z1, (s, u, v) => (Math.floor(u * 3) % 3 === 0 || v > 0.85 ? M.metal : null) || null); }
    // bodega awning
    box(7.2, 8, 2.9, 3.1, 13, 21, (s, u, v, P) => (Math.floor(P[2] * 2) % 2 ? M.awn[1] : M.awn[0]));
    // streetlamps
    for (const [x, z] of lampPos) { const sg = Math.sign(x); box(x - 0.1, x + 0.1, 0.2, 7.5, z - 0.1, z + 0.1, flat(M.metal)); box(Math.min(x, x - sg * 1.7), Math.max(x, x - sg * 1.7), 7.3, 7.45, z - 0.06, z + 0.06, flat(M.metal));
      box(x - sg * 1.7 - 0.3, x - sg * 1.7 + 0.3, 7.0, 7.3, z - 0.2, z + 0.2, (s) => (s === 'top' ? M.metal : [...mix(M.lit, [255, 255, 255], 0.4), 1])); }
    // hydrant and bins
    box(4.25, 4.6, 0.2, 0.95, 14.8, 15.15, flat([176, 52, 40])); box(4.2, 4.65, 0.85, 0.95, 14.75, 15.2, flat([196, 64, 48]));
    for (const [bx, bz, gn] of [[-5.0, 19.5, 0], [-5.5, 20.1, 1], [-4.9, 20.6, 0], [5.6, 24.6, 0], [5.0, 25.2, 1]]) billboard(bx, bz, 0.9, 0.75, 0.2, (u, v) => { const d = Math.hypot(u - 0.5, (v - 0.55) * 1.2); return d < 0.48 ? mul(gn ? M.grime : [40, 38, 44], 1.1 - v * 0.5 + (d < 0.2 && u < 0.45 && v < 0.5 ? 0.6 : 0)) : null; });
    // the wreck, front toward us, nosed toward the right kerb; smoke; one headlight
    box(0.6, 2.6, 0.3, 1.1, 17, 21.5, (s, u, v, P) => { if (s === 'nz') { if (v > 0.38 && v < 0.62 && u > 1.55 && u < 1.9) return [255, 245, 220, 1]; if (v > 0.38 && v < 0.62 && u > 0.1 && u < 0.45) return [60, 50, 40];
        if (v > 0.15 && v < 0.35 && u > 0.6 && u < 1.4) return Math.floor(u * 10) % 2 ? M.metal : M.car[0]; if (v > 0.45 && v < 0.55 && (u < 0.1 || u > 1.9)) return [255, 150, 40, 1]; }
      let c = M.car[s === 'top' ? 3 : 2]; if (s === 'top' && P[2] < 18.2) c = mix(c, M.car[Math.floor(hash(Math.floor(P[0] * 6), Math.floor(P[2] * 6)) * 4)], 0.6); if (P[1] < 0.6 && noise(P[0] * 3, P[2] * 3) > 0.55) c = mix(c, M.rust, 0.6); return c; });
    box(0.75, 2.45, 1.1, 1.6, 18.2, 20.6, (s, u, v) => (s === 'top' ? M.car[2] : (u + v) % 1 < 0.1 ? mix(M.glass, M.conc[3], 0.5) : M.glass));
    for (const [wx, wz] of [[0.55, 17.6], [2.55, 17.6], [0.55, 20.4], [2.55, 20.4]]) box(wx - 0.08, wx + 0.08, 0, 0.62, wz, wz + 0.7, flat([16, 16, 18]));
    // the victim (adult, face down) across the lane
    box(-0.4, 1.3, 0, 0.28, 13.2, 13.75, (s, u, v) => mul(M.coat, 0.9 + 0.2 * hash(Math.floor(u * 6), Math.floor(v * 6))));
    box(1.3, 2.35, 0, 0.22, 13.25, 13.7, flat(M.jeans)); box(-0.75, -0.4, 0, 0.24, 13.28, 13.66, flat(M.hair)); box(0.2, 0.4, 0, 0.12, 12.55, 13.2, flat(M.coat)); box(0.18, 0.42, 0, 0.1, 12.35, 12.55, flat(M.skin));
    // ---- idea 1: the crash tells what happened ----
    if (V.story) {
      box(2.75, 3.05, 0, 0.02, 12.05, 12.35, (s) => (s === 'top' ? [150, 190, 255, 1] : [20, 20, 24])); // phone, screen up, lit
      if (!V.bent) { box(-1.9, -1.45, 0, 0.32, 14.8, 15.2, flat([150, 112, 70])); box(-1.45, -1.15, 0, 0.18, 14.85, 15.05, flat([226, 220, 206])); box(-1.15, -0.95, 0, 0.1, 14.9, 15.0, flat([226, 220, 206]));
      for (let i = 0; i < 6; i++) box(-1.1 + i * 0.09, -1.06 + i * 0.09, 0, 0.012, 14.95 + Math.sin(i) * 0.1, 15.2 + Math.cos(i) * 0.1, flat([214, 176, 90])); }
      box(2.45, 2.75, 0, 0.12, 14.2, 14.32, flat([30, 26, 24])); // one adult shoe off
      box(2.6, 3.55, 0.35, 1.35, 18.35, 18.45, (s, u, v) => (v > 0.55 && u < 0.8 ? M.glass : M.car[2])); // driver door open
      if (!V.bent) for (let i = 0; i <= 20; i++) { const t = i / 20, x = 4.4 - t * 1.2, y = 0.9 - Math.sin(t * Math.PI) * 0.5 - t * 0.68, z = 15 - t * 1.1; box(x - 0.025, x + 0.025, Math.max(0, y) - 0.02, Math.max(0, y) + 0.02, z - 0.03, z + 0.03, flat([170, 40, 36])); }
      if (!V.bent) box(3.05, 3.3, 0, 0.06, 13.82, 14.07, flat([170, 40, 36])); }
    // ---- staging: your version of the story ----
    const teddySamp = (side) => (u, v) => { const B = [[94, 64, 40], [122, 90, 58], [150, 116, 78]], d = (x, y, rx, ry) => ((u - x) / rx) ** 2 + ((v - y) / ry) ** 2 < 1;
      if (d(0.5, 0.3, 0.2, 0.18)) return d(0.5, 0.36, 0.08, 0.06) ? [190, 160, 120] : (Math.abs(u - 0.43) < 0.03 && Math.abs(v - 0.27) < 0.03) || (!side && Math.abs(u - 0.57) < 0.03 && Math.abs(v - 0.27) < 0.03) ? [20, 14, 10] : B[u < 0.42 ? 0 : 1];
      if (d(0.34, 0.12, 0.08, 0.07) || d(0.66, 0.12, 0.08, 0.07)) return B[1]; if (d(0.5, 0.66, 0.24, 0.26)) return d(0.5, 0.7, 0.12, 0.12) ? B[2] : B[u < 0.4 ? 0 : 1];
      if (d(0.24, 0.6, 0.08, 0.14) || d(0.76, 0.6, 0.08, 0.14) || d(0.35, 0.92, 0.1, 0.07) || d(0.65, 0.92, 0.1, 0.07)) return B[0];
      if (side && u > 0.6 && u < 0.72 && v > 0.48 && v < 0.56) return [230, 226, 214]; return null; };
    if (V.bent) {
      box(-1.75, -1.6, 0, 0.32, 14.85, 15.0, (s, u, v) => (v > 0.2 ? [40, 70, 40] : v > 0.1 ? [210, 200, 170] : [30, 60, 34])); box(-1.72, -1.63, 0.32, 0.42, 14.89, 14.96, flat([200, 180, 90])); // a bottle where the takeout was
      box(-0.4, 0.15, 0, 0.35, 15.2, 15.75, flat([96, 98, 108])); box(-0.4, 0.15, 0.35, 0.95, 15.6, 15.75, flat([84, 86, 96])); // car seat, planted
      billboard(0.45, 15.0, 0.42, 0.45, 0, teddySamp(true)); }
    if (V.aired) { box(-1.35, -1.05, 0, 0.05, 11.5, 11.58, flat([200, 50, 40]));
      for (const [lx, lz] of [[3.0, 11.0], [3.6, 11.0], [3.3, 11.5]]) box(lx - 0.02, lx + 0.02, 0, 1.6, lz - 0.02, lz + 0.02, flat(M.metal)); box(3.28, 3.32, 1.6, 2.1, 11.15, 11.2, flat(M.metal));
      box(3.0, 3.6, 2.1, 2.5, 11.1, 11.2, (s) => (s === 'nz' ? [255, 246, 226, 1] : M.metal)); }
    if (V.watch) billboard(6.2, 17, 1.73, 2.16, 0.2 - 0.07, person('walker'));
    if (V.hands) { billboard(0.9, 11.4, 0.4, 0.42, 0.9, teddySamp(false)); box(1.6, 1.75, 0, 0.005, 10.3, 10.4, flat([236, 232, 220])); box(1.62, 1.68, 0, 0.006, 10.32, 10.36, flat([220, 120, 40]));
      box(-3.9, -3.5, 0.2, 0.75, 12.0, 12.3, (s, u, v) => (v > 0.15 && v < 0.35 && s !== 'top' ? [220, 214, 200] : [168, 40, 36])); box(-3.62, -3.54, 0.75, 0.9, 12.05, 12.1, flat([200, 170, 50])); }
    // ---- idea 2: the block is alive ----
    if (V.alive) {
      box(-2.7, -2.3, 0, 1.6, 25.8, 26.2, (s, u, v) => (Math.floor(v * 3) % 2 ? [226, 110, 40] : M.awn[1]));
      for (const z of [33, 37]) for (let i = 0; i < 9; i++) { const t = i / 8, x = -7.8 + t * 15.6, y = 7.6 - Math.sin(t * Math.PI) * 1.0; box(x - 0.03, x + 0.03, y - 0.02, y + 0.02, z - 0.02, z + 0.02, flat(M.metal));
        if (i % 2) billboard(x, z, 0.7, 0.9, y - 0.9, (u, v) => (v > 0.1 ? [[200, 190, 170], [140, 60, 50], [70, 90, 130], [190, 180, 90]][(i + z) % 4] : null)); }
      box(-3.6, -0.6, 0.35, 3.3, 72, 84, (s, u, v, P) => (s === 'nz' ? (v > 1.4 && v < 2.4 && u > 0.2 && u < 2.8 ? [255, 236, 190, 1] : v < 0.5 && (u < 0.3 || u > 2.7) ? [255, 240, 210, 1] : [200, 150, 40]) : s === 'top' ? [200, 150, 40] : (v > 1.4 && v < 2.4 && Math.floor(u) % 2 ? [255, 236, 190, 1] : [200, 150, 40])));
      const clerk = person('clerk'); billboard(6.6, 19.5, 1.73, 2.16, 0.2 - 0.07, clerk); }
    // ---- idea 4: onlookers who react (adults; they could be directed later) ----
    if (V.crowd) { billboard(6.6, 19.5, 1.73, 2.16, 0.2 - 0.07, person('clerk')); billboard(-5.2, 17.5, 1.73, 2.16, 0.2 - 0.07, person('walker')); billboard(-5.8, 22, 1.73, 2.16, 0.2 - 0.07, person('rival')); billboard(5.4, 15.5, 1.73, 2.16, 0.2 - 0.07, person('stringer2')); }
    function person(who) { const o = document.createElement('canvas'); o.width = 96; o.height = 120; const og = o.getContext('2d'); window.SNC.figure(og, who === 'stringer2' ? 'walker' : who, 'mixdg');
      if (who !== 'clerk') { og.fillStyle = 'rgb(160,200,255)'; og.fillRect(who === 'walker' ? 64 : 62, 44, 4, 6); }
      const d = og.getImageData(0, 0, 96, 120).data; return (u, v) => { const x = Math.floor(u * 96), y = Math.floor(v * 120); if (x < 0 || y < 0 || x >= 96 || y >= 120) return null; const i = (y * 96 + x) * 4; return d[i + 3] > 200 ? [d[i], d[i + 1], d[i + 2]] : null; }; }
    // ---- glows: lamps, signs, wet reflections, smoke, phone, hazards ----
    for (const [x, z] of lampPos) { const sg = Math.sign(x), lp = [x - sg * 1.7, 7.1, z]; glow(lp, 26, [255, 170, 70], 0.9);
      const [sx, sy, sz] = proj([lp[0], 0, z]), [, ry] = proj([lp[0], -7.1 * 0.6, z]); if (sz > 0.5) for (let y = Math.max(0, Math.floor(sy)); y < Math.min(H, ry); y++) for (let xx = Math.floor(sx - 2 - 30 / sz); xx <= sx + 2 + 30 / sz; xx++) {
        if (xx < 0 || xx >= W) continue; const k = y * W + xx; if (dep[k] < sz - 1.5 || Math.abs(rays[k * 3 + 1]) > 0.6) continue; const a = (1 - (y - sy) / (ry - sy + 1)) * 0.35 * wet * (1 - Math.abs(xx - sx) / (3 + 30 / sz)); if (a > 0) { glw[k * 3] += 255 * a; glw[k * 3 + 1] += 160 * a; glw[k * 3 + 2] += 70 * a; } } }
    glow([7.6, 3.2, 17], 30, [236, 226, 196], 0.35); glow([1.75, 0.5, 16.9], 14, [255, 240, 210], 0.9); glow([0.65, 0.5, 16.9], 6, [255, 150, 40], 0.8); glow([2.55, 0.5, 16.9], 6, [255, 150, 40], 0.8);
    for (let i = 0; i < 7; i++) glow([1.2 + Math.sin(i) * 0.4, 1.4 + i * 0.6, 17.6 + i * 0.1], 14 + i * 4, [120, 116, 126], 0.22);
    if (V.aired) { glow([-1.2, 0.08, 11.55], 30, [255, 70, 40], 0.9); glow([-1.2, 0.08, 11.55], 6, [255, 230, 190], 1); glow([3.3, 2.3, 11.1], 34, [255, 246, 226], 0.6); }
    if (V.watch) { glow([1.4, 0.1, 11.5], 60, [255, 236, 200], 0.18); for (const P of [[8, 6, 27], [-8, 9.5, 20.5], [-8, 6, 31.5]]) glow(P, 16, [255, 210, 150], 0.35); glow([6.3, 1.45, 17.1], 5, [170, 200, 255], 0.9); }
    if (V.story) { glow([2.9, 0.05, 12.2], 10, [150, 190, 255], 0.9); glow([3.1, 1.2, 18.4], 10, [255, 220, 160], 0.6); }
    if (V.alive) { for (let i = 0; i < 9; i++) glow([-2.5 + Math.sin(i * 1.7) * 0.4, 1.8 + i * 0.9, 26], 18 + i * 5, [190, 186, 196], 0.2); glow([-7.6, 1.5, 34], 26, [220, 240, 255], 0.4); glow([-2, 2, 72], 26, [255, 230, 180], 0.6); }
    glow([-1.2, 1.2, 100], 40, [200, 56, 58], 0.5); glow([1.2, 1.2, 100], 40, [63, 114, 201], 0.5);
    // ---- finish: rain, vignette, the game's reduced levels with the fine dither ----
    const img = g.createImageData(W, H), d = img.data, BY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5], q = 255 / 11;
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const k = y * W + x; let r, gg, b;
      if (dep[k] >= 1e9) { const t = y / H; [r, gg, b] = mix([14, 12, 22], FOG, Math.min(1, t * 1.6)); } else { r = col[k * 3]; gg = col[k * 3 + 1]; b = col[k * 3 + 2]; }
      r += glw[k * 3]; gg += glw[k * 3 + 1]; b += glw[k * 3 + 2];
      const vg = 1 - Math.pow(Math.hypot((x - W / 2) / W, (y - H / 2) / H) * (V.arrival ? 1.7 : 1.2), 2.2); r *= vg; gg *= vg; b *= vg;
      const l = r * 0.3 + gg * 0.59 + b * 0.11; r += (l - r) * 0.12; gg += (l - gg) * 0.12; b += (l - b) * 0.12; const t = (BY[(y & 3) * 4 + (x & 3)] / 16 - 0.47) * q;
      d[k * 4] = Math.round((r + t) / q) * q; d[k * 4 + 1] = Math.round((gg + t) / q) * q; d[k * 4 + 2] = Math.round((b + t) / q) * q; d[k * 4 + 3] = 255; }
    g.putImageData(img, 0, 0);
    const P2 = (c, pts) => { g.fillStyle = c; g.beginPath(); pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.closePath(); g.fill(); };
    const E2 = (c, x, y, rx, ry) => { g.fillStyle = c; g.beginPath(); g.ellipse(x, y, rx, ry, 0, 0, Math.PI * 2); g.fill(); };
    const teddy2 = (x, y, s, gh) => { const a = gh ? 'rgba(210,225,235,.55)' : '#7a5232', b = gh ? 'rgba(240,245,250,.6)' : '#a07a52';
      E2(a, x - 9 * s, y - 20 * s, 4 * s, 4 * s); E2(a, x + 9 * s, y - 20 * s, 4 * s, 4 * s); E2(a, x, y - 14 * s, 10 * s, 9 * s); E2(b, x, y - 11 * s, 4 * s, 3 * s); E2(a, x, y + 3 * s, 12 * s, 12 * s);
      E2(b, x, y + 5 * s, 6 * s, 6 * s); E2(a, x - 12 * s, y, 4 * s, 7 * s); E2(a, x + 12 * s, y, 4 * s, 7 * s); E2(a, x - 6 * s, y + 15 * s, 5 * s, 4 * s); E2(a, x + 6 * s, y + 15 * s, 5 * s, 4 * s);
      if (!gh) { E2('#1a0f08', x - 4 * s, y - 16 * s, 1.2 * s, 1.2 * s); E2('#1a0f08', x + 4 * s, y - 16 * s, 1.2 * s, 1.2 * s); } };
    if (V.watch) { const [gx, gy] = proj([1.05, 0, 12.6]); teddy2(gx, gy - 10, 0.55, true); g.strokeStyle = 'rgba(230,224,210,.7)'; g.beginPath(); g.ellipse(gx, gy, 14, 4, 0, 0.15 * Math.PI, 0.85 * Math.PI); g.stroke();
      teddy2(545, 292, 2.2, false); P2('#3a332c', [[640, 300], [640, 360], [560, 360], [575, 330], [605, 305]]); P2('#7d6352', [[560, 318], [598, 318], [598, 342], [560, 342]]); P2('#6a5244', [[556, 326], [566, 326], [566, 334], [556, 334]]); }
    if (V.hands) { g.strokeStyle = 'rgba(230,224,210,.5)'; g.setLineDash([4, 5]); g.beginPath(); g.moveTo(560, 300); g.quadraticCurveTo(470, 140, 330, 200); g.stroke(); g.setLineDash([]);
      P2('#3a332c', [[640, 250], [640, 360], [580, 360], [560, 300], [590, 260]]); P2('#7d6352', [[548, 262], [584, 254], [596, 280], [560, 292]]);
      for (let i = 0; i < 4; i++) P2('#7d6352', [[548 + i * 3, 262 - i * 2], [536 + i * 4, 244 - i * 3], [541 + i * 4, 242 - i * 3], [553 + i * 3, 260 - i * 2]]);
      P2('#2a2620', [[0, 290], [0, 360], [130, 360], [150, 320], [70, 290]]); P2('#3a3e28', [[20, 300], [120, 312], [112, 330], [16, 322]]); P2('#1a1814', [[60, 306], [98, 312], [96, 318], [58, 312]]);
      P2('#2c4a30', [[70, 296], [80, 296], [80, 312], [70, 312]]); P2('#d8d0b4', [[71, 302], [79, 302], [79, 306], [71, 306]]); }
    if (V.alive) { g.strokeStyle = 'rgba(170,180,200,.35)'; g.lineWidth = 1; for (let i = 0; i < 260; i++) { const x = hash(i, 1) * W, y = hash(i, 2) * H; g.beginPath(); g.moveTo(x, y); g.lineTo(x - 2, y + 7); g.stroke(); } }
    // callouts for the annotation: data-callouts = JSON [[x,y,z,"text"],...] placed in the parent frame (3x)
    if (cv.dataset.callouts) for (const [x, y, z, txt, cls] of JSON.parse(cv.dataset.callouts)) { const [sx, sy] = proj([x, y, z]); const el = document.createElement('div'); el.className = cls || 'callout'; el.textContent = txt;
      el.style.left = Math.round(sx * 3 + 14) + 'px'; el.style.top = Math.round(sy * 3 - 46) + 'px'; cv.parentElement.appendChild(el); }
  }
  document.querySelectorAll('canvas.fpv').forEach(draw);
})();
