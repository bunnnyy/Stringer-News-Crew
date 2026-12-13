// Stand-in pixel scene for Prototype 1 mockups (no game screenshot exists yet).
// A night car crash on one street block, drawn at 480x270 and shown 4x with chunky pixels.
// Use: <canvas class="shot" data-cop="none|far|here" data-tape="1"></canvas><script src="scene.js"></script>
// Adult victim only; props (car seat, teddy, shoe) imply the story. No children anywhere.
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

  function draw(cv) {
    cv.width = W; cv.height = H;
    const g = cv.getContext('2d'); g.imageSmoothingEnabled = false;
    const R = rng(11), cop = cv.dataset.cop || 'none';
    // sky and skyline
    let gr = g.createLinearGradient(0, 0, 0, 130); gr.addColorStop(0, '#07090d'); gr.addColorStop(1, '#252a34');
    g.fillStyle = gr; g.fillRect(0, 0, W, 132);
    for (const [x, y, w] of [[0, 30, 64], [58, 62, 50], [104, 24, 58], [158, 70, 40], [194, 48, 70], [262, 36, 54],
      [312, 66, 44], [352, 20, 78], [426, 52, 54]]) {
      rect(g, '#131720', x, y, w, 132 - y);
      for (let wy = y + 6; wy < 124; wy += 9) for (let wx = x + 4; wx < x + w - 4; wx += 8)
        if (R() < 0.13) rect(g, R() < 0.7 ? '#5e4220' : '#353b48', wx, wy, 3, 4);
    }
    // road, curb, lane marks
    gr = g.createLinearGradient(0, 132, 0, H); gr.addColorStop(0, '#2b2d31'); gr.addColorStop(1, '#14171d');
    g.fillStyle = gr; g.fillRect(0, 132, W, H - 132);
    rect(g, '#34363c', 0, 128, W, 6); rect(g, '#1d2026', 0, 134, W, 2);
    for (let i = 0; i < 6; i++) { const t = i / 6, t2 = t + 0.07, y1 = 136 + t * t * 134, y2 = 136 + t2 * t2 * 134;
      poly(g, '#5a5a52', [250 + t * 70, y1, 252 + t * 78, y1, 252 + t2 * 78, y2, 250 + t2 * 70, y2]); }
    // streetlights: pole, sodium head, light cone, wet pool
    for (const [x, top, len, s] of [[70, 34, 26, 1], [418, 60, 18, 0.7]]) {
      rect(g, '#22252b', x, top, 3, 136 - top); rect(g, '#22252b', x, top, len, 3);
      rect(g, '#ffd08a', x + len - 4, top + 3, 8, 3);
      g.save(); g.globalCompositeOperation = 'lighter'; g.fillStyle = `rgba(240,150,47,${0.16 * s})`;
      g.beginPath(); g.moveTo(x + len - 4, top + 6); g.lineTo(x + len + 4, top + 6);
      g.lineTo(x + len + 50 * s, 200); g.lineTo(x + len - 56 * s, 200); g.closePath(); g.fill(); g.restore();
      glow(g, x + len, 196, 90 * s, 26 * s, '240,150,47', 0.45);
      glow(g, x + len, top + 4, 26 * s, 26 * s, '255,190,110', 0.6);
    }
    // far cop lights at the intersection (on the way) or close (on scene)
    if (cop === 'far') { glow(g, 452, 126, 16, 10, '200,56,58', 0.55); glow(g, 466, 126, 16, 10, '63,114,201', 0.55); }
    g.save(); g.translate(-26, -14); // crash set sits around the frame centre
    // dark stain under the adult victim (Prototype 1: no blood pool, no gore)
    poly(g, '#121316', [176, 219, 210, 217, 218, 222, 200, 226, 174, 224]);
    // wrecked sedan, nose into a hydrant, hood buckled
    g.save(); g.translate(258, 186); g.rotate(-0.07);
    rect(g, '#0c0e12', -66, 6, 136, 6);
    poly(g, '#34505b', [-66, 6, 52, 6, 62, -10, 44, -14, 24, -34, -26, -34, -48, -16, -66, -12]);
    poly(g, '#0f141a', [-22, -30, 0, -30, 0, -16, -40, -16]); poly(g, '#0f141a', [4, -30, 21, -30, 36, -16, 4, -16]);
    poly(g, '#4a6873', [44, -14, 66, -26, 74, -8, 62, -10]); rect(g, '#5d8290', -60, -10, 104, 2);
    rect(g, '#090a0d', -50, 2, 18, 12); rect(g, '#090a0d', 30, 2, 18, 12);
    rect(g, '#fff2c8', 66, -6, 4, 3); rect(g, '#7a2020', -66, -8, 3, 4);
    g.restore();
    glow(g, 330, 184, 40, 12, '255,240,200', 0.35); // the one headlight still on
    rect(g, '#7a2a24', 330, 178, 6, 10); rect(g, '#9a3a30', 329, 176, 8, 3); // hydrant
    for (let i = 0; i < 7; i++) glow(g, 318 + i * 4 - R() * 8, 160 - i * 10, 14 + i * 3, 10 + i * 2, '120,124,132', 0.22);
    // adult victim, face down, one arm out
    rect(g, '#2a2521', 172, 212, 22, 7); rect(g, '#3f3229', 192, 211, 14, 9); rect(g, '#8a6f5c', 206, 212, 6, 6);
    rect(g, '#2f2b28', 160, 214, 13, 4); rect(g, '#3f3229', 196, 220, 14, 3); rect(g, '#8a6f5c', 210, 221, 3, 2);
    // staged props: car seat (anchor), teddy, small shoe, juice box, a lit road flare
    rect(g, '#4b4e55', 254, 210, 14, 9); rect(g, '#3a3c42', 264, 198, 6, 14); rect(g, '#5d616a', 255, 207, 12, 2);
    rect(g, '#7a5232', 282, 214, 8, 7); rect(g, '#7a5232', 283, 208, 6, 6); rect(g, '#5e3e25', 282, 207, 2, 2);
    rect(g, '#5e3e25', 288, 207, 2, 2); rect(g, '#2a1a10', 285, 210, 1, 1);
    rect(g, '#8a3030', 238, 224, 6, 3); rect(g, '#8a3030', 242, 222, 2, 2);
    rect(g, '#c9a531', 296, 218, 4, 5); rect(g, '#e6e0d2', 297, 216, 1, 2);
    rect(g, '#d8382f', 222, 230, 8, 2); rect(g, '#ffb090', 230, 229, 2, 3);
    glow(g, 231, 229, 34, 16, '220,50,40', 0.5);
    // glass bits
    for (let i = 0; i < 26; i++) rect(g, R() < 0.5 ? '#9fb3c0' : '#5d6f7a', 236 + R() * 110, 196 + R() * 26, 1, 1);
    if (cop === 'here') {
      glow(g, 40, 170, 120, 70, '200,56,58', 0.35); glow(g, 120, 160, 110, 60, '63,114,201', 0.32);
      if (cv.dataset.tape) for (let x = 0; x < W; x += 8) rect(g, x % 16 ? '#1c1a12' : '#c9a531', x, 200 - x * 0.03, 8, 2);
      // the cop between camera and victim: obstructs the shot
      rect(g, '#1d2a44', 204, 196, 14, 22); rect(g, '#16203a', 205, 218, 5, 12); rect(g, '#16203a', 212, 218, 5, 12);
      rect(g, '#8a6f5c', 207, 186, 8, 9); rect(g, '#10172a', 205, 184, 12, 4); rect(g, '#c9a531', 214, 200, 2, 2);
      rect(g, '#1d2a44', 200, 198, 4, 14); rect(g, '#1d2a44', 218, 198, 4, 14);
    }
    g.restore();
    // fog: thick at the horizon, banded
    gr = g.createLinearGradient(0, 70, 0, H); gr.addColorStop(0, 'rgba(79,86,99,0)'); gr.addColorStop(0.3, 'rgba(79,86,99,.38)');
    gr.addColorStop(0.55, 'rgba(79,86,99,.12)'); gr.addColorStop(1, 'rgba(79,86,99,0)'); g.fillStyle = gr; g.fillRect(0, 0, W, H);
    for (let y = 90; y < 170; y += 12) rect(g, 'rgba(138,144,155,.05)', 0, y, W, 5);
    // sensor noise, stronger in dark areas
    for (let i = 0; i < 2600; i++) { const x = R() * W | 0, y = R() * H | 0;
      rect(g, R() < 0.5 ? 'rgba(230,224,210,.10)' : 'rgba(0,0,0,.25)', x, y, 1, 1); }
    // lens vignette
    const v = g.createRadialGradient(W / 2, H / 2, 90, W / 2, H / 2, 290); v.addColorStop(0, 'rgba(0,0,0,0)');
    v.addColorStop(1, 'rgba(0,0,0,.65)'); g.fillStyle = v; g.fillRect(0, 0, W, H);
  }
  document.querySelectorAll('canvas.shot').forEach(draw);
})();
