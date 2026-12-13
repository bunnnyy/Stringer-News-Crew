// Character sheet, round 2: smoother, less blocky adults (tapered limbs, shaped heads, painted faces), four directions.
// <canvas class="fig2" data-who="stringer|cop|clerk|rival|walker" data-style="ps1|soft|gaunt|pulp"></canvas>
// <canvas class="head2" ...> = the same figure's head as a close-up. Adults only: head at most 1/5 of height, adult cues.
(function () {
  const W = 96, H = 120, FEET = 116, CX = 48;
  const hx = (h) => [parseInt(h.slice(1, 3), 16), parseInt(h.slice(3, 5), 16), parseInt(h.slice(5, 7), 16)];
  const R = (...a) => a.map(hx);
  const C = {
    olive: R('#25271a', '#3a3e28', '#4a4e32', '#5e6240', '#7a7e56'), navy: R('#10151f', '#1a2232', '#222c40', '#2e3a52', '#46546e'),
    red: R('#3e1612', '#5e221c', '#742a22', '#8e3a2c', '#b05a44'), grey: R('#262422', '#3a3836', '#484542', '#5a5652', '#7a756e'),
    apron: R('#7a766e', '#a6a298', '#bcb8ac', '#d2cec0', '#e6e0d2'), plaid: R('#3a1410', '#5e221c', '#7a2e24', '#8a3a2c', '#9a4a3a'),
    jeans: R('#151c28', '#222c3e', '#2c384e', '#3a4862', '#5a6a84'), khaki: R('#3e372b', '#5a5040', '#6e624e', '#847660', '#a09276'),
    black: R('#0c0b0a', '#141210', '#1e1b18', '#2a2622', '#3e3a34'), metal: R('#121014', '#18161a', '#211e20', '#2e2a2c', '#4a4446'),
    skinL: R('#7a5a4a', '#a07c68', '#b8927a', '#cca88e', '#dcbca2'), skinM: R('#5a3e2e', '#7a5c46', '#8a6a52', '#a07c60', '#b89474'),
    skinD: R('#2a1c14', '#3e2a20', '#4e3628', '#5e4232', '#7a5a44'), hairB: R('#0a0908', '#141210', '#1e1a16', '#2a241e', '#3e3428'),
    hairG: R('#3e3a36', '#5a5650', '#6a6660', '#827e76', '#9a968c'), hairBr: R('#1e140c', '#2e2016', '#3a2a1e', '#4a3828', '#62503a'),
    badge: R('#6a5a22', '#8a7a32', '#b0a050', '#c8b860', '#e8d890'), white: R('#9a968c', '#bcb8ac', '#d2cec0', '#e6e0d2', '#f4f0e4'),
  };
  const WHO = {
    stringer: { top: 'olive', legs: 'jeans', skin: 'skinM', hair: 'hairB', hairStyle: 'slick' },
    cop: { top: 'navy', legs: 'navy', skin: 'skinD', hair: 'hairB', hairStyle: 'short', cap: 'navy' },
    clerk: { top: 'plaid', legs: 'khaki', skin: 'skinL', hair: 'hairG', hairStyle: 'short', beanie: 'grey', apron: true, tache: true },
    rival: { top: 'red', legs: 'khaki', skin: 'skinL', hair: 'hairBr', hairStyle: 'messy', capB: 'jeans' },
    walker: { top: 'grey', legs: 'black', skin: 'skinD', hair: 'hairG', hairStyle: 'bald', coat: true, glasses: true },
  };
  // body: H height px, hw/hh head, jaw chin width ratio, sh shoulders, ch chest, wa waist, hi hips, ua/fa arm widths,
  // th/ca leg widths, hand radius, slope shoulder drop, face style, bands (shading bands: 3 hard or 4 soft)
  const BASE = {
    ps1: { H: 100, hw: 12, hh: 14, jaw: 0.6, sh: 26, ch: 24, wa: 20, hi: 21, ua: 6, fa: 5, th: 9, ca: 6, hand: 2.6, slope: 3, face: 'ps1', soft: false },
    soft: { H: 92, hw: 15, hh: 17, jaw: 0.75, sh: 26, ch: 27, wa: 26, hi: 25, ua: 7, fa: 6.5, th: 10, ca: 8, hand: 3.4, slope: 6, face: 'soft', soft: true },
    gaunt: { H: 108, hw: 11, hh: 14, jaw: 0.5, sh: 22, ch: 19, wa: 15, hi: 17, ua: 4.5, fa: 4, th: 6.5, ca: 4.5, hand: 2.6, slope: 6, face: 'gaunt', soft: false },
    pulp: { H: 100, hw: 13, hh: 15, jaw: 0.9, sh: 30, ch: 30, wa: 22, hi: 22, ua: 8, fa: 7, th: 10, ca: 7, hand: 3.6, slope: 2, face: 'pulp', soft: false },
  };
  const PULP = { // pulp: every body different
    stringer: { H: 106, sh: 22, ch: 20, wa: 17, hi: 18, ua: 5, fa: 4.5, th: 7, ca: 5, hw: 12, jaw: 0.6 },
    cop: { H: 104, sh: 36, ch: 36, wa: 26, hi: 24, ua: 9, fa: 8, th: 11, ca: 8, hw: 14, jaw: 1 },
    clerk: { H: 92, sh: 28, ch: 32, wa: 36, hi: 32, ua: 8, fa: 7, th: 11, ca: 8, hw: 15, jaw: 0.85 },
    rival: { H: 96, sh: 30, ch: 30, wa: 26, hi: 25, ua: 8, fa: 7, th: 10, ca: 7, hw: 14, jaw: 0.95 },
    walker: { H: 110, sh: 24, ch: 22, wa: 20, hi: 21, ua: 5, fa: 4.5, th: 7, ca: 5, hw: 12, jaw: 0.55 },
  };
  function figure(g, who, sty) {
    const w = WHO[who]; let p = Object.assign({}, BASE[sty], sty === 'pulp' ? PULP[who] : {});
    if (sty === 'mixdg') { p = Object.assign({}, BASE.ps1); const q = PULP[who]; for (const k in q) p[k] = BASE.ps1[k] + (q[k] - BASE.ps1[k]) * 0.65; p.jaw = Math.min(0.8, p.jaw); p.hh = Math.round(p.hw * 1.15); }
    if (sty === 'pulp') p.hh = Math.round(p.hw * 1.15);
    const put = (c, x, y, ww = 1, hh = 1) => { g.fillStyle = `rgb(${c})`; g.fillRect(Math.round(x), Math.round(y), ww, hh); };
    // paint a shape: mask -> per-row span -> night side / mid / lamp side bands, rim and bottom shadow
    const mask = document.createElement('canvas'); mask.width = W; mask.height = H; const mg = mask.getContext('2d');
    function shape(path, ramp) { mg.clearRect(0, 0, W, H); mg.fillStyle = '#fff'; mg.beginPath(); path(mg); mg.fill();
      const md = mg.getImageData(0, 0, W, H).data, inside = (x, y) => x >= 0 && y >= 0 && x < W && y < H && md[(y * W + x) * 4 + 3] > 110;
      for (let y = 0; y < H; y++) { let x0 = -1, x1 = -1; for (let x = 0; x < W; x++) if (inside(x, y)) { if (x0 < 0) x0 = x; x1 = x; }
        if (x0 < 0) continue; for (let x = x0; x <= x1; x++) { if (!inside(x, y)) continue; const t = (x - x0) / Math.max(1, x1 - x0);
          let k = p.soft ? (t < 0.2 ? 1 : t < 0.45 ? 1.5 : t < 0.85 ? 2 : 3) : (t < 0.3 ? 1 : t < 0.8 ? 2 : 3);
          if (!inside(x, y - 1)) k = Math.min(4, k + 1); if (!inside(x, y + 1)) k = Math.max(0, k - 1); if (x === x1 && x1 - x0 > 2) k = 4;
          const c = k % 1 ? ((x + y) % 2 ? ramp[Math.floor(k)] : ramp[Math.ceil(k)]) : ramp[k]; put(c, x, y); } } }
    const poly = (pts) => (c) => { c.moveTo(pts[0][0], pts[0][1]); for (const q of pts.slice(1)) c.lineTo(q[0], q[1]); c.closePath(); };
    const ell = (x, y, rx, ry) => (c) => c.ellipse(x, y, rx, ry, 0, 0, Math.PI * 2);
    const top = FEET - p.H, headBot = top + p.hh, neckY = headBot - 1, shY = headBot + Math.round(p.hh * 0.18), torso = Math.round(p.H * 0.3),
      hipY = shY + torso, wristY = hipY + Math.round(p.H * 0.06), elbowY = shY + Math.round((wristY - shY) * 0.48), kneeY = hipY + Math.round((FEET - 3 - hipY) * 0.5);
    const T = C[w.top], L = C[w.legs], S = C[w.skin], HR = C[w.hair];
    g.fillStyle = 'rgba(0,0,0,.45)'; g.beginPath(); g.ellipse(CX, FEET, p.hi * 0.75, 3, 0, 0, Math.PI * 2); g.fill();
    // legs and shoes
    for (const sgn of [-1, 1]) { const xt = CX + sgn * p.hi * 0.26, xb = CX + sgn * p.hi * 0.22;
      shape(poly([[xt - p.th / 2, hipY], [xt + p.th / 2, hipY], [xb + p.ca / 2 + 0.5, kneeY], [xb + p.ca / 2, FEET - 3], [xb - p.ca / 2, FEET - 3], [xb - p.ca / 2 - 0.5, kneeY]]), L);
      shape(ell(xb + sgn * 1.2, FEET - 2, p.ca / 2 + 2, 2.4), C.black); }
    if (w.coat) shape(poly([[CX - p.hi / 2 - 1, hipY - 2], [CX + p.hi / 2 + 1, hipY - 2], [CX + p.hi / 2 + 2, kneeY + 2], [CX - p.hi / 2 - 2, kneeY + 2]]), T);
    // torso
    const tw = (y) => y; const sl = p.slope;
    shape(poly([[CX - p.sh / 2, shY + sl], [CX - p.sh / 2 + sl, shY], [CX + p.sh / 2 - sl, shY], [CX + p.sh / 2, shY + sl], [CX + p.ch / 2, shY + torso * 0.38],
      [CX + p.wa / 2, shY + torso * 0.72], [CX + p.hi / 2, hipY + 2], [CX - p.hi / 2, hipY + 2], [CX - p.wa / 2, shY + torso * 0.72], [CX - p.ch / 2, shY + torso * 0.38]]), T);
    // clothing details
    if (who === 'stringer') { for (let y = shY + 2; y < hipY; y++) put(T[0], CX, y); for (let i = 0; i < torso; i++) put(C.black[2], CX - p.sh / 2 + 3 + i * (p.sh - 6) / torso, shY + 1 + i);
      put(T[3], CX - p.wa / 2 + 2, shY + torso * 0.62, 4, 1); put(T[3], CX + 3, shY + torso * 0.62, 4, 1); put(T[0], CX - 3, shY, 6, 2); }
    if (who === 'cop') { put(C.badge[3], CX - p.ch / 4 - 1, shY + 5, 3, 3); put(C.badge[1], CX - p.ch / 4, shY + 6); for (let y = shY + 2; y < hipY - 2; y += 3) put(C.badge[2], CX, y);
      put(C.black[1], CX - p.wa / 2 - 1, hipY - 3, p.wa + 3, 3); put(C.badge[3], CX - 1, hipY - 3, 3, 2); put(C.black[2], CX + p.ch / 4, shY + 4, 3, 4); put(T[0], CX - p.ch / 4 - 3, shY + 3, 6, 1); }
    if (who === 'clerk') { for (let y = shY + 1; y < hipY; y += 4) put(T[4], CX - p.wa / 2, y, p.wa, 1); for (let x = -p.ch / 2; x < p.ch / 2; x += 4) put(T[0], CX + x, shY + 2, 1, torso);
      const aw = p.wa * 0.75; shape(poly([[CX - aw / 2 + 2, shY + torso * 0.3], [CX + aw / 2 - 2, shY + torso * 0.3], [CX + aw / 2 + 1, kneeY + 4], [CX - aw / 2 - 1, kneeY + 4]]), C.white); }
    if (who === 'rival') { put(T[4], CX - p.ch / 2 + 1, shY + torso * 0.35, p.ch - 2, 1); put(C.white[3], CX + 3, shY + 5, 4, 3); put(C.black[1], CX + 4, shY + 6, 2, 1); for (let y = shY + 2; y < hipY; y++) put(T[0], CX, y); }
    if (who === 'walker') { for (let y = shY + 2; y < kneeY; y++) put(T[0], CX - 1, y); for (let y = shY + 6; y < hipY; y += 6) put(C.black[2], CX + 1, y, 2, 2);
      put(C.white[2], CX - 2, shY, 4, 3); put(C.red[2], CX - 1, shY + 2, 2, 5); }
    // arms (stringer holds the camcorder at the chest; rival carries a big camera on the right shoulder)
    const arm = (sgn, ex, wx, wy) => { const sx = CX + sgn * (p.sh / 2 - 1.5);
      shape(poly([[sx - p.ua / 2, shY + 1], [sx + p.ua / 2, shY + 1], [ex + p.fa / 2 + 0.5, elbowY], [wx + p.fa / 2, wy], [wx - p.fa / 2, wy], [ex - p.fa / 2 - 0.5, elbowY]]), T);
      shape(ell(wx, wy + p.hand * 0.8, p.hand, p.hand * 1.2), S); };
    arm(-1, CX - p.sh / 2 - 1.5, CX - p.sh / 2 - 0.5, wristY);
    if (who === 'stringer') { const sx = CX + p.sh / 2 - 1.5;
      shape(poly([[sx - p.ua / 2, shY + 1], [sx + p.ua / 2, shY + 1], [sx + p.ua / 2 + 1, elbowY], [CX + 2, shY + torso * 0.5], [CX + 1, shY + torso * 0.5 - p.fa], [sx - p.ua / 2 - 1, elbowY - 2]]), T);
      shape(poly([[CX - 9, shY + torso * 0.25], [CX + 4, shY + torso * 0.25], [CX + 4, shY + torso * 0.25 + 8], [CX - 9, shY + torso * 0.25 + 8]]), C.metal);
      put(C.metal[4], CX - 9, shY + torso * 0.25 + 3, 3, 3); put([220, 50, 40], CX + 2, shY + torso * 0.25 + 1, 1, 1); shape(ell(CX + 2, shY + torso * 0.5 - 1, p.hand, p.hand), S); }
    else if (who === 'rival') { const sx = CX + p.sh / 2 - 1.5;
      shape(poly([[CX + 2, shY - 10], [CX + 26, shY - 10], [CX + 26, shY - 1], [CX + 2, shY - 1]]), C.metal); put(C.metal[4], CX + 24, shY - 8, 2, 6); put(C.black[0], CX + 25, shY - 7, 1, 4);
      shape(poly([[sx - p.ua / 2, shY + 1], [sx + p.ua / 2, shY + 1], [sx + p.ua / 2 + 2, shY + 6], [sx + 2, shY - 3], [sx - 2, shY - 3]]), T); shape(ell(sx + 1, shY - 4, p.hand, p.hand), S); }
    else arm(1, CX + p.sh / 2 + 1.5, CX + p.sh / 2 + 0.5, wristY);
    if (who === 'clerk') { shape(poly([[CX + p.sh / 2 - 2, wristY - 6], [CX + p.sh / 2 + 4, wristY - 6], [CX + p.sh / 2 + 4, wristY], [CX + p.sh / 2 - 2, wristY]]), C.white); }
    // neck and head (shaped: round skull, jaw tapering to the chin)
    shape(poly([[CX - p.hw * 0.25, neckY - 3], [CX + p.hw * 0.25, neckY - 3], [CX + p.hw * 0.3, shY + 1], [CX - p.hw * 0.3, shY + 1]]), S);
    const hcY = top + p.hh * 0.45, pts = [];
    for (let a = Math.PI; a <= Math.PI * 2 + 0.01; a += Math.PI / 10) pts.push([CX + Math.cos(a) * p.hw / 2, hcY + Math.sin(a) * p.hh * 0.45]);
    pts.push([CX + p.hw / 2, hcY + p.hh * 0.2], [CX + p.hw * p.jaw / 2, headBot - 1], [CX - p.hw * p.jaw / 2, headBot - 1], [CX - p.hw / 2, hcY + p.hh * 0.2]);
    shape(poly(pts), S); shape(ell(CX - p.hw / 2, hcY + 1, 1.3, 2), S); shape(ell(CX + p.hw / 2, hcY + 1, 1.3, 2), S);
    // hair
    if (w.hairStyle !== 'bald') shape(poly(w.hairStyle === 'messy' ? [[CX - p.hw / 2 - 1, hcY], [CX - p.hw / 2, top - 1], [CX - 2, top - 2], [CX + 2, top - 1], [CX + p.hw / 2 + 1, top], [CX + p.hw / 2 + 1, hcY - 1], [CX, hcY - p.hh * 0.2]]
      : w.hairStyle === 'slick' ? [[CX - p.hw / 2 - 0.5, hcY + 1], [CX - p.hw / 2, top + 1], [CX, top - 1.5], [CX + p.hw / 2, top + 1], [CX + p.hw / 2 + 0.5, hcY - 1], [CX - 1, hcY - p.hh * 0.25]]
      : [[CX - p.hw / 2 - 0.5, hcY], [CX - p.hw / 2, top + 1], [CX, top - 0.5], [CX + p.hw / 2, top + 1], [CX + p.hw / 2 + 0.5, hcY], [CX, hcY - p.hh * 0.32]]), HR);
    else { put(HR[2], CX - p.hw / 2, hcY - 1, 2, 3); put(HR[3], CX + p.hw / 2 - 2, hcY - 1, 2, 3); }
    // faces
    const eY = Math.round(hcY + p.hh * 0.08), f = p.face;
    if (f === 'ps1') { for (const sgn of [-1, 1]) { const ex = CX + sgn * p.hw * 0.22; put(C.white[3], ex - 1, eY, 2, 1); put(C.black[0], ex + (sgn < 0 ? 0 : -1), eY); put(HR[1], ex - 1.5, eY - 2, 3, 1); put(S[1], ex - 1, eY + 1, 2, 1); }
      put(S[1], CX, eY + 1, 1, 3); put(S[0], CX - 1, eY + 4); put(S[3], CX + 1, eY + 2); put(S[0], CX - 2, eY + 6, 4, 1); put(S[3], CX - 1, eY + 7, 2, 1); put(S[1], CX - p.hw / 2 + 1, eY + 2, 1, 4);
      if (who === 'stringer' || who === 'rival') for (let i = 0; i < 6; i++) put(S[1], CX - 3 + i, eY + 6 + (i % 2) * 2); }
    if (f === 'soft') { for (const sgn of [-1, 1]) { const ex = CX + sgn * p.hw * 0.24; put(C.black[0], ex - 0.5, eY, 1, 2); put(HR[1], ex - 1, eY - 2, 2, 1); }
      put(S[1], CX, eY + 3); put(S[0], CX - 1, eY + 6, 3, 1); put(S[3], CX + p.hw * 0.3, eY + 3, 2, 1); }
    if (f === 'gaunt') { for (const sgn of [-1, 1]) { const ex = CX + sgn * p.hw * 0.22; put(HR[0], ex - 2, eY - 2, 4, 1); put(C.white[2], ex - 1, eY, 2, 1); put(C.black[0], ex, eY); put(S[0], ex - 1, eY + 1, 3, 1); }
      put(S[1], CX - 1, eY, 1, 5); put(S[3], CX + 1, eY + 1, 1, 4); put(S[4], CX, eY + 4, 2, 1); put(S[0], CX - 1, eY + 5, 3, 1); put(S[0], CX - 2, eY + 8, 4, 1);
      put(S[1], CX - p.hw / 2 + 1, eY + 3, 2, 4); put(S[1], CX + p.hw / 2 - 2, eY + 4, 1, 3); }
    if (f === 'pulp') { for (const sgn of [-1, 1]) { const ex = CX + sgn * p.hw * 0.22; put(HR[0], ex - 2, eY - 1, 4, 2); put(C.black[0], ex, eY + 1); }
      put(S[3], CX - p.hw / 2 + 1, eY - 2, p.hw - 2, 1); put(S[1], CX, eY + 2, 2, 3); put(S[0], CX - 3, eY + 6, 6, 1); put(S[1], CX - p.hw * p.jaw / 2 + 1, headBot - 3, p.hw * p.jaw - 2, 1);
      if (who === 'cop' || who === 'rival') for (let i = 0; i < 8; i++) put(S[1], CX - 4 + i, eY + 7 + (i % 2)); }
    if (w.tache) put(HR[1], CX - 2, eY + (f === 'soft' ? 5 : 5), 5, 1);
    if (w.glasses) { put(C.black[0], CX - p.hw * 0.22 - 2, eY - 1, 4, 1); put(C.black[0], CX + p.hw * 0.22 - 2, eY - 1, 4, 1); put(C.black[0], CX - 1, eY - 1, 2, 1); }
    // headwear
    if (w.cap) { shape(poly([[CX - p.hw / 2 - 1, hcY - 1], [CX - p.hw / 2, top - 3], [CX + p.hw / 2, top - 3], [CX + p.hw / 2 + 1, hcY - 1]]), C[w.cap]);
      put(C.black[0], CX - p.hw / 2 - 2, hcY - 1, p.hw + 5, 2); put(C.badge[3], CX - 1, top - 1, 2, 2); }
    if (w.beanie) shape(poly([[CX - p.hw / 2 - 0.5, hcY - 1], [CX - p.hw / 2, top], [CX, top - 2.5], [CX + p.hw / 2, top], [CX + p.hw / 2 + 0.5, hcY - 1]]), C[w.beanie]);
    if (w.capB) { shape(poly([[CX - p.hw / 2 - 0.5, hcY - 2], [CX - p.hw / 2, top], [CX + p.hw / 2, top], [CX + p.hw / 2 + 0.5, hcY - 2]]), C[w.capB]); put(C[w.capB][0], CX - p.hw / 2 - 4, hcY - 2, 5, 1); }
    return { top, hcY };
  }
  const BY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
  function finish(g) { const img = g.getImageData(0, 0, W, H), d = img.data, q = 255 / 15;
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const i = (y * W + x) * 4; if (d[i + 3] === 0) continue;
      const k = x / W, t = (BY[(y & 3) * 4 + (x & 3)] / 16 - 0.47) * q;
      d[i] = Math.round((d[i] * (0.92 + 0.2 * k) + t) / q) * q; d[i + 1] = Math.round((d[i + 1] * (0.9 + 0.1 * k) + t) / q) * q; d[i + 2] = Math.round((d[i + 2] * (1.04 - 0.1 * k) + t) / q) * q; }
    g.putImageData(img, 0, 0); }
  window.SNC = { figure, finish, W, H, FEET };
  document.querySelectorAll('canvas.fig2').forEach((cv) => { cv.width = W; cv.height = H; const g = cv.getContext('2d'); figure(g, cv.dataset.who, cv.dataset.style); finish(g); });
  document.querySelectorAll('canvas.head2').forEach((cv) => { const o = document.createElement('canvas'); o.width = W; o.height = H; const g = o.getContext('2d');
    const r = figure(g, cv.dataset.who, cv.dataset.style); finish(g); cv.width = 28; cv.height = 28; cv.getContext('2d').drawImage(o, CX - 14, Math.round(r.top) - 5, 28, 28, 0, 0, 28, 28); });
})();
