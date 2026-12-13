// Material sheet for the picked art direction (Painted Blocks): each material painted onto a 2.5 m preview cube, lit
// by the purple-grey night (left), a warm sodium lamp (right) and from above, then reduced like the game image.
// <canvas class="mat" data-mat="brick" data-style="bold|grimy|painterly"></canvas>
(function () {
  const N = 100, P = 16, WM = 2.5; // canvas px, screen px per metre, cube size in metres
  const hx = (h) => [parseInt(h.slice(1, 3), 16), parseInt(h.slice(3, 5), 16), parseInt(h.slice(5, 7), 16)];
  const mix = (a, b, t) => [a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t, a[2] + (b[2] - a[2]) * t];
  const hash = (i, j) => { const s = Math.sin(i * 127.1 + j * 311.7) * 43758.5453; return s - Math.floor(s); };
  const noise = (x, y) => { const i = Math.floor(x), j = Math.floor(y), fx = x - i, fy = y - j;
    const a = hash(i, j), b = hash(i + 1, j), c = hash(i, j + 1), d = hash(i + 1, j + 1);
    const ux = fx * fx * (3 - 2 * fx), uy = fy * fy * (3 - 2 * fy); return a + (b - a) * ux + (c - a) * uy + (a - b - c + d) * ux * uy; };
  const BY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
  const STY = { // D texels per metre, n shades per ramp, k feature scale, g grime, soft = blend shades (painterly)
    bold: { D: 8, n: 3, k: 1.35, g: 0.5, soft: false },
    grimy: { D: 12, n: 5, k: 0.85, g: 1.25, soft: false },
    painterly: { D: 10, n: 5, k: 1, g: 0.8, soft: true },
  };
  const R = (a) => a.map(hx);
  const M = { // ramps dark -> light from the picked palette, plus extra colours
    brick: { ramp: R(['#5e3224', '#743f30', '#844a36', '#925440', '#b87a58']), mortar: hx('#3e2e26'), soot: hx('#2a2220'), grime: hx('#56603e') },
    painted: { ramp: R(['#6a635a', '#787066', '#857c70', '#90877a', '#a69c8c']), mortar: hx('#3c3630'), peel: hx('#d2c4a0'), soot: hx('#2a2220'), grime: hx('#56603e') },
    concrete: { ramp: R(['#6e685c', '#7a7466', '#857c70', '#8e8676', '#a49c8c']), joint: hx('#4a453f'), gum: hx('#34302e'), soot: hx('#3a3430'), grime: hx('#56603e') },
    asphalt: { ramp: R(['#1e1d21', '#242327', '#2a292d', '#302f33', '#3e3d43']), line: hx('#c8ac54'), soot: hx('#141316'), grime: hx('#3a3e30') },
    paint: { ramp: R(['#34444c', '#3e5058', '#4a5e68', '#56707a', '#86a2ac']), rust: hx('#74422a'), soot: hx('#22282c'), grime: hx('#4a4a3a') },
    metal: { ramp: R(['#121014', '#18161a', '#211e20', '#2e2a2c', '#4a4446']), rust: R(['#5a3220', '#74422a', '#8e5634']), soot: hx('#0c0a0c'), grime: hx('#3e3a2a') },
    glass: { ramp: R(['#0e141a', '#141c22', '#1a2228', '#26323a', '#4e6670']), lit: hx('#f6cc88'), curtain: hx('#a8443a'), frame: hx('#211e20'), soot: hx('#0e0e10'), grime: hx('#3a3e30') },
    wood: { ramp: R(['#3e2a1a', '#4a3220', '#5e4028', '#7a5a3a', '#9a7a52']), soot: hx('#24180e'), grime: hx('#3e4430') },
    cloth: { ramp: R(['#1e1a18', '#24201c', '#2e2a26', '#38322c', '#4e463e']), stitch: hx('#6a6052'), soot: hx('#141210'), grime: hx('#3a3a2a') },
    skin: { ramp: R(['#6a4e3a', '#7a5c46', '#8a6a52', '#a07c60', '#b89474']), soot: hx('#4a3628'), grime: hx('#5a4a38') },
    bag: { ramp: R(['#0c0c0e', '#141416', '#1c1c20', '#2a2a30', '#5a5a66']), soot: hx('#08080a'), grime: hx('#2e3426') },
    card: { ramp: R(['#6a4c2e', '#7a5a36', '#8e6a42', '#a07a4a', '#c0a06c']), ink: hx('#3a2a1a'), tape: hx('#c8b88a'), soot: hx('#4a3622'), grime: hx('#5a5236') },
  };
  function draw(cv) {
    const S = STY[cv.dataset.style || 'grimy'], m = M[cv.dataset.mat], k = S.k;
    cv.width = N; cv.height = N; const g = cv.getContext('2d'), img = g.createImageData(N, N), d = img.data;
    // shade picker: t in 0..1 -> ramp colour (n shades; painterly blends neighbours with a fine dither)
    const shade = (t, x, y) => { t = Math.max(0, Math.min(0.999, t)); const r = m.ramp, n = S.n, idx0 = [0, 2, 4], idxs = n === 3 ? idx0 : [0, 1, 2, 3, 4];
      if (!S.soft) return r[idxs[Math.floor(t * n)]]; const f = t * (r.length - 1), i = Math.floor(f), fr = f - i;
      return fr > BY[(y & 3) * 4 + (x & 3)] / 16 ? r[Math.min(r.length - 1, i + 1)] : r[i]; };
    const dirt = (c, u, v, side) => { let o = c; // shared grime rules: soot up from the ground on sides, grime patches, streaks
      if (side && v < 1.3) o = mix(o, m.soot, (1 - v / 1.3) * 0.5 * S.g);
      const n1 = noise(u * 0.9 / k + 3, v * 0.9 / k); if (n1 > 0.72 - 0.06 * S.g) o = mix(o, m.grime, Math.min(0.6, (n1 - 0.66) * 2.5 * S.g));
      if (side && noise(u * 3 / k, v * 0.35) > 0.8 - 0.05 * S.g) o = mix(o, m.soot, 0.35 * S.g); return o; };
    const MAT = {
      brick(u, v, x, y, side) { const bw = 0.9 * k, bh = 0.36 * k, row = Math.floor(v / bh), off = row % 2 ? bw / 2 : 0, cc = Math.floor((u + off) / bw);
        const fu = u + off - cc * bw, fv = v - row * bh, mt = 0.09 * k; if (fu < mt || fv < mt) return dirt(m.mortar, u, v, side);
        let t = 0.3 + 0.35 * hash(row, cc); if (fv > bh - 0.1 * k) t += 0.4; else if (fu < 0.2 * k) t -= 0.2;
        if (S.g > 1 && hash(row + 7, cc) > 0.9) t -= 0.25; return dirt(shade(t, x, y), u, v, side); },
      painted(u, v, x, y, side) { const b = MAT.brick.call(null, u, v, x, y, side);
        if (noise(u * 1.6 / k, v * 1.6 / k) > 0.45) { let c = mix(m.peel, shade(0.6, x, y), 0.15); if (noise(u * 6, v * 6) > 0.82) c = mix(c, m.soot, 0.4); return dirt(c, u, v, side); } return b; },
      concrete(u, v, x, y, side) { const s = 1.5 * k, gx = u / s, gz = v / s, fx = gx - Math.floor(gx), fz = gz - Math.floor(gz);
        if (fx < 0.04 || fz < 0.04) return m.joint; let t = 0.35 + 0.3 * hash(Math.floor(gx), Math.floor(gz)) + 0.15 * (noise(u * 2, v * 2) - 0.5);
        if (Math.abs(fx - fz * 0.8) < 0.025 && hash(Math.floor(gx), Math.floor(gz) + 4) > 0.5) return m.joint;
        if (hash(Math.floor(u * 7), Math.floor(v * 7)) > 0.985 - 0.01 * S.g) return m.gum; return dirt(shade(t, x, y), u, v, side); },
      asphalt(u, v, x, y, side) { if (!side && Math.abs(v - 1.25) < 0.08 && Math.floor(u / (0.8 * k)) % 2) return m.line;
        let t = 0.25 + 0.35 * hash(Math.floor(u * 9), Math.floor(v * 9)) + 0.2 * (noise(u, v) - 0.5);
        if (u > 0.3 && u < 1.4 && v > 1.6 && v < 2.3) t -= 0.25; if (noise(u * 1.2, v * 1.2) > 0.68 && Math.abs(noise(u * 5 / k, v * 5 / k) - 0.5) < 0.045) return m.ramp[0];
        return dirt(shade(t, x, y), u, v, side); },
      paint(u, v, x, y, side) { if (Math.abs(u - 1.25) < 0.04) return m.ramp[0]; let t = side ? 0.35 + 0.35 * v / WM : 0.75;
        if (Math.abs((u + v) % (1.4 * k) - 0.4) < 0.08) t += 0.3; if (Math.abs(u - 0.8 - Math.sin(v * 9) * 0.08) < 0.06 && v > 0.6 && v < 1.6) t -= 0.35;
        let c = shade(t, x, y); if (side && v < 0.6 && noise(u * 4, v * 4) > 0.6 - 0.1 * S.g) c = m.rust; return dirt(c, u, v, side); },
      metal(u, v, x, y, side) { const s = 0.25 * k, fx = (u / s) % 1, fz = (v / s) % 1; if (fx > 0.25 && fx < 0.75 && fz > 0.25 && fz < 0.75) return m.ramp[0];
        const r = noise(u * 2 / k, v * 2 / k); if (r > 0.6 - 0.08 * S.g) return m.rust[Math.max(0, Math.min(2, Math.floor((r - 0.5) * 8)))]; return dirt(shade(0.4 + 0.4 * (fz > 0.75 ? 1 : 0), x, y), u, v, side); },
      glass(u, v, x, y, side) { const s = 1.25, fu = u % s, fv = v % s, pane = Math.floor(u / s) + Math.floor(v / s) * 2;
        if (fu < 0.1 || fv < 0.1) return m.frame; if (pane % 3 === 0) { if (fu < 0.35 || fu > 1.0) return mix(m.curtain, m.ramp[0], 0.3); return m.lit; }
        let t = 0.3 + 0.2 * (fv / s); if (Math.abs((fu + fv * 0.6) % 0.9 - 0.3) < 0.06) t += 0.55; return dirt(shade(t, x, y), u, v, false); },
      wood(u, v, x, y, side) { const pw = 0.25 * k, pi = Math.floor(u / pw), fu = u / pw - pi; if (fu < 0.1) return m.ramp[0];
        let t = 0.35 + 0.25 * hash(pi, 3) + 0.25 * (noise(u * 3, v * 0.6 + pi) - 0.5); if (Math.hypot(fu - 0.5, (v % 1.7) - 0.8) < 0.06) t = 0.05;
        if (Math.abs(noise(u * 2, v * 0.4 + pi * 3) - 0.5) < 0.03) t -= 0.2; return dirt(shade(t, x, y), u, v, side); },
      cloth(u, v, x, y, side) { if (Math.abs(u - 1.25) < 0.035) return (Math.floor(v * 10) % 2 ? m.stitch : m.ramp[0]);
        let t = 0.4 + ((Math.floor(u * 20 / k) + Math.floor(v * 20 / k)) % 2 ? 0.08 : 0) + 0.3 * (noise(u * 1.5 / k, v * 0.7) - 0.5) * 2; return dirt(shade(t, x, y), u, v, side); },
      skin(u, v, x, y, side) { let t = 0.55 + 0.25 * (noise(u * 1.2, v * 1.2) - 0.5) + (side ? 0.15 * v / WM : 0.1); return shade(t, x, y); },
      bag(u, v, x, y, side) { const f = noise(u * 1.4 / k, v * 1.4 / k); let t = 0.25 + 0.4 * f; if (Math.abs(f - 0.62) < 0.03) t = 0.95;
        if (Math.abs(noise(u * 2.6, v * 2.6) - 0.5) < 0.03) t = 0.05; return dirt(shade(t, x, y), u, v, side); },
      card(u, v, x, y, side) { let t = 0.45 + (Math.floor(u * 10 / k) % 2 ? 0.08 : 0) + 0.15 * (noise(u * 2, v * 2) - 0.5);
        if (Math.abs(v - 1.25) < 0.18) return dirt(m.tape, u, v, side); if (u > 0.4 && u < 1.6 && v > 1.7 && v < 2.2 && hash(Math.floor(u * 5), Math.floor(v * 6)) > 0.35) return m.ink;
        const st2 = noise(u * 0.8 + 9, v * 0.8); if (st2 > 0.66) t -= 0.25; return dirt(shade(t, x, y), u, v, side); },
    };
    const cx = N / 2, cy = 26, L = WM * P; // cube: top diamond from (cx, cy) down
    for (let y = 0; y < N; y++) for (let x = 0; x < N; x++) {
      const i = (y * N + x) * 4; let face = null, a = 0, b = 0;
      // inverse 2:1 iso: screen = (cx + (X - Z), cy + (X + Z)/2 - Y), in px; X,Z,Y in px units
      const dx = x + 0.5 - cx, dy = y + 0.5 - cy;
      let X = dy + dx / 2, Z = dy - dx / 2; // top face at Y = 0
      if (X >= 0 && X <= L && Z >= 0 && Z <= L) { face = 'top'; a = X; b = Z; }
      else { // right face X = L: x = cx + L - Z, y = cy + (L + Z)/2 + Yd (Yd = depth below top)
        Z = cx + L - (x + 0.5); const Yd = (y + 0.5) - cy - (L + Z) / 2;
        if (Z >= 0 && Z <= L && Yd >= 0 && Yd <= L) { face = 'right'; a = Z; b = L - Yd; }
        else { X = (x + 0.5) - cx + L; const Yl = (y + 0.5) - cy - (X + L) / 2; // left face Z = L
          if (X >= 0 && X <= L && Yl >= 0 && Yl <= L) { face = 'left'; a = X; b = L - Yl; } } }
      if (!face) { d[i] = 22; d[i + 1] = 19; d[i + 2] = 28; d[i + 3] = 255; continue; }
      // texel snap: metres -> texel centre at D texels per metre
      const tu = (Math.floor(a / P * S.D) + 0.5) / S.D, tv = (Math.floor(b / P * S.D) + 0.5) / S.D;
      const tx = Math.floor(a / P * S.D), ty = Math.floor(b / P * S.D);
      const c = MAT[cv.dataset.mat](tu, tv, tx, ty, face !== 'top');
      // light: purple-grey ambient + a warm lamp from the right/top, in painted bands
      const amb = [0.56, 0.52, 0.62], fk = face === 'top' ? 1 : face === 'right' ? 0.82 : 0.62;
      const warm = face === 'right' ? 0.55 * (0.5 + 0.5 * b / L) : face === 'top' ? 0.38 * (1 - Math.hypot(a - L, b) / (L * 1.6)) : 0.04;
      const band = (v2) => Math.round(v2 / 0.14) * 0.14;
      const lr = band(amb[0] * fk + 1 * Math.max(0, warm)), lg = band(amb[1] * fk + 0.62 * Math.max(0, warm)), lb = band(amb[2] * fk + 0.3 * Math.max(0, warm));
      let r = c[0] * lr * 1.25, gg = c[1] * lg * 1.25, bb = c[2] * lb * 1.25;
      // the game's finish: slight desaturation, 8 levels, fine dither
      const l = r * 0.3 + gg * 0.59 + bb * 0.11; r += (l - r) * 0.15; gg += (l - gg) * 0.15; bb += (l - bb) * 0.15;
      const q = 255 / 7, t = (BY[(y & 3) * 4 + (x & 3)] / 16 - 0.47) * q;
      d[i] = Math.round((r + t) / q) * q; d[i + 1] = Math.round((gg + t) / q) * q; d[i + 2] = Math.round((bb + t) / q) * q; d[i + 3] = 255; }
    g.putImageData(img, 0, 0);
  }
  document.querySelectorAll('canvas.mat').forEach(draw);
})();
