// First-person stand-in scene for Prototype 2 mockups: standing at the night crash, camera lowered, head torch on.
// Drawn at 480x270, shown 4x with chunky pixels. Adult victim only; props imply the story. No children anywhere.
// <canvas class="shot" data-hand="teddy|none" data-ghost="1" data-hl="arm" data-shift="dx,dy" data-torch="1">
(function () {
  const W = 480, H = 270;
  const rng = (s) => () => ((s = (s * 1664525 + 1013904223) >>> 0) / 4294967296);
  const poly = (g, c, pts) => { g.fillStyle = c; g.beginPath(); g.moveTo(pts[0], pts[1]);
    for (let i = 2; i < pts.length; i += 2) g.lineTo(pts[i], pts[i + 1]); g.closePath(); g.fill(); };
  const rect = (g, c, x, y, w, h) => { g.fillStyle = c; g.fillRect(x, y, w, h); };
  const glow = (g, x, y, rx, ry, c, a) => { g.save(); g.globalCompositeOperation = 'lighter';
    g.translate(x, y); g.scale(1, ry / rx); const r = g.createRadialGradient(0, 0, 0, 0, 0, rx);
    r.addColorStop(0, `rgba(${c},${a})`); r.addColorStop(1, `rgba(${c},0)`); g.fillStyle = r;
    g.fillRect(-rx, -rx, rx * 2, rx * 2); g.restore(); };
  // teddy bear at x,y (top-left), s = pixel size
  const teddy = (g, x, y, s, c1, c2) => { const r = (a, b, w, h, c) => rect(g, c, x + a * s, y + b * s, w * s, h * s);
    r(0, 0, 3, 3, c1); r(6, 0, 3, 3, c1); r(1, 1, 7, 6, c1); r(3, 4, 3, 2, c2); r(0, 7, 9, 6, c1); r(3, 8, 3, 4, c2);
    r(-2, 8, 2, 3, c1); r(9, 8, 2, 3, c1); r(0, 13, 3, 2, c1); r(6, 13, 3, 2, c1); };

  function draw(cv) {
    cv.width = W; cv.height = H;
    const g = cv.getContext('2d'); g.imageSmoothingEnabled = false;
    const R = rng(7), d = cv.dataset;
    const [dx, dy] = (d.shift || '0,0').split(',').map(Number);
    g.save(); g.translate(dx, dy);
    // sky and skyline (camera tilted down: horizon high)
    let gr = g.createLinearGradient(0, -40, 0, 78); gr.addColorStop(0, '#07090d'); gr.addColorStop(1, '#252a34');
    g.fillStyle = gr; g.fillRect(-60, -40, W + 120, 120);
    for (const [x, y, w] of [[-60, 10, 80], [16, 34, 60], [72, -6, 64], [132, 40, 46], [174, 16, 80], [250, 4, 60],
      [306, 30, 50], [352, -10, 84], [432, 20, 110]]) {
      rect(g, '#131720', x, y, w, 80 - y);
      for (let wy = y + 6; wy < 72; wy += 9) for (let wx = x + 4; wx < x + w - 4; wx += 8)
        if (R() < 0.13) rect(g, R() < 0.7 ? '#5e4220' : '#353b48', wx, wy, 3, 4);
    }
    // road, far curb, lane marks
    gr = g.createLinearGradient(0, 80, 0, H + 40); gr.addColorStop(0, '#2b2d31'); gr.addColorStop(1, '#121519');
    g.fillStyle = gr; g.fillRect(-60, 80, W + 120, H);
    rect(g, '#34363c', -60, 76, W + 120, 6); rect(g, '#1d2026', -60, 82, W + 120, 2);
    for (let i = 0; i < 7; i++) { const t = i / 7, t2 = t + 0.06, y1 = 86 + t * t * 220, y2 = 86 + t2 * t2 * 220;
      poly(g, '#55554e', [300 + t * 120, y1, 303 + t * 132, y1, 303 + t2 * 132, y2, 300 + t2 * 120, y2]); }
    // streetlight, left: pole, sodium head, cone, wet pool
    rect(g, '#22252b', 34, -40, 4, 122); rect(g, '#22252b', 34, -4, 40, 3); rect(g, '#ffd08a', 66, -1, 10, 3);
    g.save(); g.globalCompositeOperation = 'lighter'; g.fillStyle = 'rgba(240,150,47,.14)';
    g.beginPath(); g.moveTo(66, 2); g.lineTo(78, 2); g.lineTo(150, 150); g.lineTo(-10, 150); g.closePath(); g.fill(); g.restore();
    glow(g, 70, 140, 120, 34, '240,150,47', 0.42); glow(g, 72, 1, 30, 30, '255,190,110', 0.6);
    // the wreck, further back on the right, nose in a hydrant
    g.save(); g.translate(372, 100); g.scale(1.25, 1.25); g.rotate(-0.07);
    rect(g, '#0c0e12', -66, 6, 136, 6);
    poly(g, '#34505b', [-66, 6, 52, 6, 62, -10, 44, -14, 24, -34, -26, -34, -48, -16, -66, -12]);
    poly(g, '#0f141a', [-22, -30, 0, -30, 0, -16, -40, -16]); poly(g, '#0f141a', [4, -30, 21, -30, 36, -16, 4, -16]);
    poly(g, '#4a6873', [44, -14, 66, -26, 74, -8, 62, -10]); rect(g, '#5d8290', -60, -10, 104, 2);
    rect(g, '#090a0d', -50, 2, 18, 12); rect(g, '#090a0d', 30, 2, 18, 12);
    rect(g, '#fff2c8', 66, -6, 4, 3); rect(g, '#7a2020', -66, -8, 3, 4);
    g.restore();
    glow(g, 462, 96, 44, 12, '255,240,200', 0.3);
    rect(g, '#7a2a24', 462, 88, 7, 12); rect(g, '#9a3a30', 461, 86, 9, 3);
    for (let i = 0; i < 7; i++) glow(g, 450 + i * 4 - R() * 8, 66 - i * 11, 16 + i * 3, 11 + i * 2, '120,124,132', 0.22);
    for (let i = 0; i < 30; i++) rect(g, R() < 0.5 ? '#9fb3c0' : '#5d6f7a', 260 + R() * 180, 104 + R() * 40, 1, 1);
    // car seat already placed by the wreck; a lit road flare in the foreground
    rect(g, '#4b4e55', 300, 114, 20, 12); rect(g, '#3a3c42', 314, 98, 8, 20); rect(g, '#5d616a', 301, 112, 17, 2);
    rect(g, '#d8382f', 96, 196, 12, 3); rect(g, '#ffb090', 108, 195, 3, 4); glow(g, 110, 196, 50, 22, '220,50,40', 0.5);
    // adult victim, face down, feet left, head right; near arm reaches toward the camera
    poly(g, '#121316', [128, 140, 214, 136, 230, 146, 206, 160, 140, 154]); // dark stain, no blood pool in Prototype 1
    rect(g, '#111216', 90, 128, 7, 7); rect(g, '#111216', 92, 136, 7, 6);
    rect(g, '#2f2b28', 96, 128, 46, 7); rect(g, '#26231f', 98, 136, 44, 6);
    rect(g, '#3f3229', 140, 124, 58, 18); rect(g, '#4a3b30', 140, 124, 58, 3);
    rect(g, '#3a2e26', 150, 120, 30, 5); rect(g, '#8a6f5c', 180, 119, 6, 5);
    rect(g, '#1d1815', 196, 126, 16, 14); rect(g, '#8a6f5c', 198, 134, 3, 3);
    const arm = [['#3a2e26', 170, 142, 10, 8], ['#3a2e26', 178, 146, 12, 8], ['#3a2e26', 188, 150, 14, 7],
      ['#8a6f5c', 202, 151, 9, 6], ['#8a6f5c', 211, 152, 3, 4]];
    if (d.hl === 'arm') for (const [, x, y, w, h] of arm) rect(g, '#f0962f', x - 1, y - 1, w + 2, h + 2);
    for (const [c, x, y, w, h] of arm) rect(g, d.hl === 'arm' ? (c === '#8a6f5c' ? '#a5866f' : '#4d3d32') : c, x, y, w, h);
    // grab mark painted onto the part's surface (a decal), clipped to the part so it never floats off the model
    if (d.mark) { const ax = 240 - dx, ay = 135 - dy;
      g.save(); g.beginPath(); for (const [, x, y, w, h] of arm) g.rect(x, y, w, h); g.clip();
      const paint = (rows, x0, y0) => rows.forEach((row, j) => [...row].forEach((ch, i) => {
        const c = { X: '#b86a20', O: '#f0962f', W: '#fff2c8', s: 'rgba(0,0,0,.35)' }[ch]; if (c) rect(g, c, x0 + i, y0 + j, 1, 1); }));
      if (d.mark === 'dot') paint(['..XXX..', '.XOOOX.', 'XOWOOOX', '.XOOOX.', '..XXX..', '...sss.'], ax - 3, ay - 2);
      if (d.mark === 'ring') paint(['...XXXXX...', '.XX.....XX.', 'X....W....X', '.XX.....XX.', '...XXXXX...'], ax - 5, ay - 2);
      if (d.mark === 'pattern') { for (const [, x, y, w, h] of arm) for (let py = y; py < y + h; py += 2) for (let px = x + (py % 4 ? 1 : 0); px < x + w; px += 3)
          rect(g, 'rgba(240,150,47,.55)', px, py, 1, 1);
        paint(['.X.', 'XWX', '.X.'], ax - 1, ay - 1); }
      g.restore(); }
    // a teddy already placed beside the head
    if (d.teddy) { g.save(); g.globalAlpha = 0.35; poly(g, '#000', [228, 152, 254, 152, 258, 156, 224, 156]); g.restore();
      teddy(g, 233, 124, 2, '#7a5232', '#a07a52'); rect(g, '#1a0f08', 236, 128, 2, 2); rect(g, '#1a0f08', 242, 128, 2, 2); }
    // fuel trail poured on the road toward the wreck: dark, wet, catching the sodium light
    if (d.fuel) { const pts = [[262, 262, 9], [270, 240, 8], [282, 218, 8], [294, 198, 7], [304, 180, 7], [312, 164, 6],
        [318, 150, 6], [324, 138, 5], [330, 128, 5], [338, 120, 6], [346, 116, 8]];
      g.save(); g.fillStyle = 'rgba(12,12,16,.85)';
      for (let i = 0; i < pts.length - 1; i++) { const [x1, y1, w1] = pts[i], [x2, y2, w2] = pts[i + 1];
        for (let t = 0; t <= 1; t += 0.1) { const x = x1 + (x2 - x1) * t, y = y1 + (y2 - y1) * t, w = w1 + (w2 - w1) * t;
          g.beginPath(); g.ellipse(x + Math.sin(y * 0.3) * 2, y, w, w * 0.45, 0, 0, Math.PI * 2); g.fill(); } }
      g.restore();
      for (const [x, y] of pts) { rect(g, 'rgba(240,150,47,.45)', x - 2, y - 1, 3, 1); rect(g, 'rgba(120,150,200,.35)', x + 1, y, 2, 1); } }
    g.restore();
    // head torch: a small warm pool wherever you look (screen centre), weak and short
    if (d.torch) { glow(g, 240, 140, 92, 52, '255,236,200', 0.2); glow(g, 240, 140, 46, 26, '255,236,200', 0.16); }
    // ghost placement preview at the aim point: translucent teddy, its shadow, a turn arc
    if (d.ghost) {
      g.save(); g.globalAlpha = 0.18; poly(g, '#000', [228, 150, 254, 150, 258, 154, 224, 154]); g.restore();
      g.save(); g.globalAlpha = 0.55; teddy(g, 233, 124, 2, '#cfe0ea', '#ffffff'); g.restore();
      g.save(); g.strokeStyle = 'rgba(230,224,210,.75)'; g.lineWidth = 1; g.beginPath();
      g.ellipse(242, 152, 24, 6, 0, 0.15 * Math.PI, 0.85 * Math.PI); g.stroke();
      poly(g, 'rgba(230,224,210,.75)', [222, 151, 226, 154, 220, 156]); poly(g, 'rgba(230,224,210,.75)', [262, 151, 258, 154, 264, 156]);
      g.restore();
    }
    // fog, sensor-free night (no viewfinder): light banding only
    gr = g.createLinearGradient(0, 20, 0, H); gr.addColorStop(0, 'rgba(79,86,99,0)'); gr.addColorStop(0.25, 'rgba(79,86,99,.34)');
    gr.addColorStop(0.5, 'rgba(79,86,99,.1)'); gr.addColorStop(1, 'rgba(79,86,99,0)'); g.fillStyle = gr; g.fillRect(0, 0, W, H);
    for (let y = 40; y < 110; y += 12) rect(g, 'rgba(138,144,155,.05)', 0, y, W, 5);
    // your hand at the bottom right, holding the selected prop
    if (d.hand === 'teddy') {
      teddy(g, 376, 178, 4, '#7a5232', '#a07a52');
      rect(g, '#1a0f08', 388, 194, 4, 4); rect(g, '#1a0f08', 404, 194, 4, 4);
      poly(g, '#3a332c', [480, 210, 480, 270, 404, 270, 418, 236, 446, 214]);
      rect(g, '#2a2420', 414, 226, 30, 10);
      rect(g, '#7d6352', 392, 222, 30, 22); rect(g, '#7d6352', 384, 226, 10, 6); rect(g, '#7d6352', 384, 234, 10, 6);
      rect(g, '#6a5244', 384, 231, 10, 1); rect(g, '#6a5244', 392, 240, 30, 4);
      glow(g, 400, 214, 70, 50, '255,236,200', 0.12);
    }
    if (d.hand === 'gascan') { // red jerry can tipped forward, a thin stream to the ground
      g.save(); g.strokeStyle = 'rgba(190,170,90,.7)'; g.lineWidth = 2; g.beginPath(); g.moveTo(352, 186);
      g.quadraticCurveTo(326, 196, 270, 236); g.stroke(); g.restore();
      g.save(); g.translate(400, 214); g.rotate(-0.45);
      rect(g, '#a8262a', -30, -26, 64, 50); rect(g, '#c83a3a', -26, -22, 56, 6); rect(g, '#7a1a1a', -30, 20, 64, 4);
      rect(g, '#e6e0d2', -14, -2, 30, 10); rect(g, '#1b1f27', -18, -38, 30, 6); rect(g, '#1b1f27', -18, -38, 5, 14);
      rect(g, '#1b1f27', 7, -38, 5, 14); rect(g, '#c9a531', -48, -28, 20, 7); rect(g, '#8a7a2a', -52, -27, 5, 5);
      g.restore();
      poly(g, '#3a332c', [480, 200, 480, 270, 420, 270, 430, 226, 452, 204]);
      rect(g, '#7d6352', 404, 166, 26, 14); rect(g, '#6a5244', 404, 176, 26, 4); rect(g, '#2a2420', 428, 168, 18, 12);
      glow(g, 400, 214, 70, 50, '255,236,200', 0.1);
    }
    // a little grain and the edge of your vision
    for (let i = 0; i < 1400; i++) { const x = R() * W | 0, y = R() * H | 0;
      rect(g, R() < 0.5 ? 'rgba(230,224,210,.06)' : 'rgba(0,0,0,.18)', x, y, 1, 1); }
    const v = g.createRadialGradient(W / 2, H / 2, 110, W / 2, H / 2, 300); v.addColorStop(0, 'rgba(0,0,0,0)');
    v.addColorStop(1, 'rgba(0,0,0,.55)'); g.fillStyle = v; g.fillRect(0, 0, W, H);
  }
  document.querySelectorAll('canvas.shot').forEach(draw);
})();
