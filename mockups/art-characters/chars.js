// Character sheet for Painted Blocks: five adults drawn front-on as low-poly figures with painted clothes, in three
// ways of proportioning and painting people. Adults only: adult proportions (head at most 1/5 of height) and adult cues.
// <canvas class="fig" data-who="stringer|cop|clerk|rival|walker" data-style="chunky|stiff|mannequin"></canvas>
// <canvas class="head" data-who=... data-style=...></canvas> draws the same figure's head as a close-up.
(function () {
  const W = 64, H = 80, FEET = 77;
  const hx = (h) => [parseInt(h.slice(1, 3), 16), parseInt(h.slice(3, 5), 16), parseInt(h.slice(5, 7), 16)];
  const R = (...a) => a.map(hx);
  const C = { // 5-step ramps, dark -> light (art bible section 6 rules)
    olive: R('#25271a', '#3a3e28', '#4a4e32', '#5e6240', '#7a7e56'), navy: R('#10151f', '#1a2232', '#222c40', '#2e3a52', '#46546e'),
    red: R('#3e1612', '#5e221c', '#742a22', '#8e3a2c', '#b05a44'), grey: R('#262422', '#3a3836', '#484542', '#5a5652', '#7a756e'),
    apron: R('#7a766e', '#a6a298', '#bcb8ac', '#d2cec0', '#e6e0d2'), plaid: R('#3a1410', '#5e221c', '#7a2e24', '#1e1a18', '#9a4a3a'),
    jeans: R('#151c28', '#222c3e', '#2c384e', '#3a4862', '#5a6a84'), khaki: R('#3e372b', '#5a5040', '#6e624e', '#847660', '#a09276'),
    black: R('#0c0b0a', '#141210', '#1e1b18', '#2a2622', '#3e3a34'), metal: R('#121014', '#18161a', '#211e20', '#2e2a2c', '#4a4446'),
    skinL: R('#7a5a4a', '#a07c68', '#b8927a', '#cca88e', '#dcbca2'), skinM: R('#5a3e2e', '#7a5c46', '#8a6a52', '#a07c60', '#b89474'),
    skinD: R('#2a1c14', '#3e2a20', '#4e3628', '#5e4232', '#7a5a44'), hairB: R('#0a0908', '#141210', '#1e1a16', '#2a241e', '#3e3428'),
    hairG: R('#3e3a36', '#5a5650', '#6a6660', '#827e76', '#9a968c'), hairBr: R('#1e140c', '#2e2016', '#3a2a1e', '#4a3828', '#62503a'),
    badge: R('#6a5a22', '#8a7a32', '#b0a050', '#c8b860', '#e8d890'), mannequin: R('#6e6a62', '#8a857c', '#a29c90', '#b8b2a4', '#cec8ba'),
  };
  const WHO = {
    stringer: { top: 'olive', legs: 'jeans', skin: 'skinM', hair: 'hairB', shoe: 'black' },
    cop: { top: 'navy', legs: 'navy', skin: 'skinD', hair: 'hairB', shoe: 'black', cap: 'navy' },
    clerk: { top: 'plaid', legs: 'khaki', skin: 'skinL', hair: 'hairG', shoe: 'black', apron: 'apron', beanie: 'grey' },
    rival: { top: 'red', legs: 'khaki', skin: 'skinL', hair: 'hairBr', shoe: 'black', capB: 'jeans' },
    walker: { top: 'grey', legs: 'black', skin: 'skinD', hair: 'hairG', shoe: 'black' },
  };
  const STY = { // h total height, hh head, t torso, sw shoulder width, hw hip width, aw arm width, lw leg width
    chunky: { h: 58, hh: 11, t: 21, sw: 24, hw: 19, aw: 6, lw: 8, face: 'painted', hand: 5 },
    stiff: { h: 70, hh: 9, t: 25, sw: 17, hw: 13, aw: 4, lw: 6, face: 'small', hand: 3 },
    mannequin: { h: 68, hh: 9, t: 25, sw: 18, hw: 13, aw: 4, lw: 6, face: 'blank', hand: 3, joints: true },
  };
  function figure(g, who, sty) {
    const w = WHO[who], s = STY[sty], cx = 32, top = FEET - s.h, put = (c, x, y, ww, hh) => { g.fillStyle = `rgb(${c})`; g.fillRect(x, y, ww, hh); };
    // a box part: base, night (left) side, lamp (right) edge, top light, bottom shadow
    const part = (ramp, x, y, ww, hh) => { put(ramp[2], x, y, ww, hh); put(ramp[1], x, y, Math.max(1, Math.round(ww / 3)), hh);
      put(ramp[3], x + ww - 1, y, 1, hh); put(ramp[3], x, y, ww, 1); if (ww > 4) put(ramp[4], x + ww - 2, y, 1, 1); put(ramp[0], x, y + hh - 1, ww, 1); };
    const skin = C[s.face === 'blank' ? 'mannequin' : w.skin];
    const neckY = top + s.hh, torsoY = neckY + 1, legY = torsoY + s.t, legH = FEET - legY;
    // legs and shoes
    const lgap = sty === 'chunky' ? 2 : 1;
    part(C[w.legs], cx - lgap / 2 - s.lw, legY, s.lw, legH - 2); part(C[w.legs], cx + lgap / 2, legY, s.lw, legH - 2);
    part(C[w.shoe], cx - lgap / 2 - s.lw - 1, FEET - 2, s.lw + 1, 2); part(C[w.shoe], cx + lgap / 2, FEET - 2, s.lw + 1, 2);
    if (s.joints) { put(C[w.legs][0], cx - lgap / 2 - s.lw, legY + Math.round(legH / 2), s.lw, 1); put(C[w.legs][0], cx + lgap / 2, legY + Math.round(legH / 2), s.lw, 1); }
    // torso (tapers from shoulders to hips)
    for (let y = 0; y < s.t; y++) { const ww = Math.round(s.sw + (s.hw - s.sw) * y / s.t), x = cx - Math.floor(ww / 2);
      put(C[w.top][2], x, torsoY + y, ww, 1); put(C[w.top][1], x, torsoY + y, Math.round(ww / 3), 1); put(C[w.top][3], x + ww - 1, torsoY + y, 1, 1); }
    put(C[w.top][3], cx - Math.floor(s.sw / 2), torsoY, s.sw, 1); put(C[w.top][0], cx - Math.floor(s.hw / 2), torsoY + s.t - 1, s.hw, 1);
    // painted clothing details
    const T = C[w.top];
    if (who === 'stringer') { put(T[0], cx, torsoY + 2, 1, s.t - 3); put(T[3], cx - 4, torsoY + Math.round(s.t * 0.6), 3, 1); put(T[3], cx + 2, torsoY + Math.round(s.t * 0.6), 3, 1);
      for (let i = 0; i < s.t - 2; i++) put(C.black[2], cx - Math.floor(s.sw / 2) + 1 + Math.round(i * (s.sw - 4) / s.t), torsoY + 1 + i, 1, 1); } // bag strap
    if (who === 'cop') { put(C.badge[3], cx - Math.round(s.sw / 4) - 1, torsoY + 3, 2, 2); put(C.black[1], cx - Math.floor(s.hw / 2), torsoY + s.t - 3, s.hw, 2);
      put(C.badge[2], cx - 1, torsoY + s.t - 3, 2, 2); put(T[0], cx, torsoY + 1, 1, s.t - 4); put(C.black[2], cx + Math.round(s.sw / 4), torsoY + 3, 2, 3); }
    if (who === 'clerk') { for (let y = 0; y < s.t; y += 3) put(T[3], cx - Math.floor(s.sw / 2), torsoY + y, s.sw, 1);
      for (let x = -Math.floor(s.sw / 2); x < s.sw / 2; x += 3) put(T[0], cx + x, torsoY, 1, s.t);
      const A = C.apron, aw = Math.round(s.hw * 0.8); part(A, cx - Math.floor(aw / 2), torsoY + Math.round(s.t * 0.25), aw, Math.round(s.t * 0.75) + Math.round(legH * 0.45)); }
    if (who === 'rival') { put(T[4], cx - Math.floor(s.sw / 2), torsoY + Math.round(s.t * 0.35), s.sw, 1); put(C.apron[3], cx + 2, torsoY + 4, 3, 2); put(T[0], cx, torsoY + 1, 1, s.t - 2); }
    if (who === 'walker') { put(T[0], cx - 1, torsoY + 1, 1, s.t - 1); for (let y = 4; y < s.t; y += 5) put(C.black[1], cx + 1, torsoY + y, 1, 1);
      put(T[0], cx - Math.floor(s.sw / 2), torsoY + Math.round(s.t * 0.6), Math.round(s.sw / 2) - 1, 1); put(C.apron[2], cx - 2, torsoY + 1, 4, 2); }
    // arms and hands (hanging; the stringer holds a camcorder at the chest, the rival a big camera on the shoulder)
    const aL = cx - Math.floor(s.sw / 2) - s.aw, aR = cx + Math.ceil(s.sw / 2), armH = Math.round(s.t * 0.95);
    part(T, aL, torsoY + 1, s.aw, armH); if (who !== 'stringer' && who !== 'rival') part(T, aR, torsoY + 1, s.aw, armH);
    part(skin, aL, torsoY + 1 + armH, s.aw, s.hand); if (who !== 'stringer' && who !== 'rival') part(skin, aR, torsoY + 1 + armH, s.aw, s.hand);
    if (s.joints) { put(T[0], aL, torsoY + Math.round(armH / 2), s.aw, 1); if (who !== 'stringer' && who !== 'rival') put(T[0], aR, torsoY + Math.round(armH / 2), s.aw, 1); }
    if (who === 'stringer') { part(T, aR, torsoY + 1, s.aw, Math.round(armH * 0.5)); part(T, cx - 2, torsoY + Math.round(armH * 0.45), Math.ceil(s.sw / 2) + s.aw, s.aw);
      part(C.metal, cx - 6, torsoY + Math.round(armH * 0.3), 9, 6); put(C.metal[4], cx - 6, torsoY + Math.round(armH * 0.3) + 2, 2, 2); put([214, 52, 44], cx + 1, torsoY + Math.round(armH * 0.3) + 1, 1, 1);
      part(skin, cx - 3, torsoY + Math.round(armH * 0.45), s.hand, s.aw); }
    if (who === 'rival') { part(T, aR, torsoY - 3, s.aw, Math.round(armH * 0.4) + 3); part(C.metal, aR - 6, torsoY - 9, 16, 7); put(C.metal[4], aR + 9, torsoY - 8, 2, 4);
      put(C.black[0], aR + 10, torsoY - 7, 1, 2); part(skin, aR, torsoY - 3 + Math.round(armH * 0.4), s.aw, s.hand); }
    if (who === 'clerk') { part(C.apron, aR, torsoY + armH - 3, s.aw + 2, 4); }
    // neck and head
    part(skin, cx - 2, neckY - 1, 4, 3);
    const hw = sty === 'chunky' ? s.hh : s.hh - 2, hx0 = cx - Math.floor(hw / 2), hy0 = top;
    part(skin, hx0, hy0, hw, s.hh);
    if (s.face === 'blank') { put(skin[0], hx0, hy0, 1, 1); put(skin[0], hx0 + hw - 1, hy0, 1, 1); put(skin[1], hx0 + 1, hy0 + Math.round(s.hh * 0.45), 2, 1); put(skin[1], hx0 + hw - 3, hy0 + Math.round(s.hh * 0.45), 2, 1); }
    const H2 = C[w.hair], eyeY = hy0 + Math.round(s.hh * 0.48);
    if (s.face !== 'blank') { put(H2[1], hx0, hy0, hw, Math.max(2, Math.round(s.hh * 0.28))); put(H2[1], hx0, hy0, 1, Math.round(s.hh * 0.5)); put(H2[2], hx0 + hw - 1, hy0, 1, Math.round(s.hh * 0.4));
      put(H2[3], hx0 + 2, hy0, 2, 1); put(skin[1], hx0 - 1, eyeY, 1, 2); put(skin[3], hx0 + hw, eyeY, 1, 2); }
    if (s.face === 'painted') { put(C.black[0], cx - 3, eyeY, 2, 2); put(C.black[0], cx + 2, eyeY, 2, 2); put(H2[1], cx - 4, eyeY - 2, 3, 1); put(H2[1], cx + 2, eyeY - 2, 3, 1);
      put(skin[1], cx, eyeY + 1, 1, 3); put(skin[0], cx - 2, eyeY + 5, 5, 1); put(skin[1], hx0 + 1, eyeY + 4, hw - 2, 1); // stubble line
    } else if (s.face === 'small') { put(C.black[0], cx - 2, eyeY, 1, 1); put(C.black[0], cx + 1, eyeY, 1, 1); put(H2[1], cx - 3, eyeY - 1, 2, 1); put(H2[1], cx + 1, eyeY - 1, 2, 1);
      put(skin[1], cx, eyeY + 1, 1, 2); put(skin[0], cx - 1, eyeY + 4, 3, 1); }
    // headwear
    if (w.cap) { part(C[w.cap], hx0 - 1, hy0 - 2, hw + 2, 3); put(C.black[0], hx0 - 1, hy0 + 1, hw + 4, 1); put(C.badge[3], cx - 1, hy0 - 1, 2, 1); }
    if (w.beanie) { part(C[w.beanie], hx0, hy0 - 2, hw, Math.round(s.hh * 0.4) + 1); }
    if (w.capB) { part(C[w.capB], hx0, hy0 - 1, hw, 3); put(C[w.capB][0], hx0 - 2, hy0 + 1, 3, 1); }
  }
  const BY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];
  function finish(g, ww, hh) { // purple-grey night on the left, warm lamp on the right, then the game's reduced levels
    const img = g.getImageData(0, 0, ww, hh), d = img.data, q = 255 / 15;
    for (let y = 0; y < hh; y++) for (let x = 0; x < ww; x++) { const i = (y * ww + x) * 4; if (d[i + 3] === 0) continue;
      const k = x / ww, lr = 0.92 + 0.22 * k, lg = 0.9 + 0.12 * k, lb = 1.04 - 0.1 * k, t = (BY[(y & 3) * 4 + (x & 3)] / 16 - 0.47) * q;
      d[i] = Math.round((d[i] * lr + t) / q) * q; d[i + 1] = Math.round((d[i + 1] * lg + t) / q) * q; d[i + 2] = Math.round((d[i + 2] * lb + t) / q) * q; }
    g.putImageData(img, 0, 0); }
  document.querySelectorAll('canvas.fig').forEach((cv) => { cv.width = W; cv.height = H; const g = cv.getContext('2d');
    g.fillStyle = 'rgba(0,0,0,.45)'; g.beginPath(); g.ellipse(32, FEET, 15, 2.5, 0, 0, Math.PI * 2); g.fill();
    figure(g, cv.dataset.who, cv.dataset.style); finish(g, W, H); });
  document.querySelectorAll('canvas.head').forEach((cv) => { const o = document.createElement('canvas'); o.width = W; o.height = H; const g = o.getContext('2d');
    figure(g, cv.dataset.who, cv.dataset.style); finish(g, W, H); const s = STY[cv.dataset.style], top = FEET - s.h;
    cv.width = 20; cv.height = 20; cv.getContext('2d').drawImage(o, 22, top - 4, 20, 20, 0, 0, 20, 20); });
})();
