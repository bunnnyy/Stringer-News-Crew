// First-person stand-in scene for the trunk loadout: standing at your open car trunk at night, head torch on.
// Needs ../p2-hotbar/gear.js loaded first (window.GearIcons). Drawn at 480x270, shown 4x.
// <canvas class="shot" data-items="carseat,flare,..." data-hl="carseat" data-dim="1">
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
  // where each owned thing lies in the trunk: [icon, x, y, pixel size, how many drawn]
  const SPOTS = {
    flare: ['flare', 80, 120, 2, 3], cassette: ['cassette', 140, 118, 2, 3], vest: ['vest', 90, 160, 2, 1],
    battery: ['battery', 150, 166, 2, 2], carseat: ['carseat', 216, 108, 3, 1], stand: ['stand', 300, 112, 2, 1],
    donuts: ['donuts', 350, 120, 2, 1], tape: ['tape', 310, 166, 2, 1],
    gascan: ['gascan', 90, 158, 2, 1], lighter: ['lighter', 156, 170, 2, 1], handbag: ['handbag', 350, 118, 2, 1],
  };
  function icon(g, name, x, y, s, hl) {
    if (hl) { // orange outline: the icon's shape, tinted, drawn one pixel around
      const t = document.createElement('canvas'); t.width = 16 * s + 2; t.height = 16 * s + 2; const tg = t.getContext('2d');
      GearIcons.draw(tg, name, 1, 1, s); tg.globalCompositeOperation = 'source-in'; tg.fillStyle = '#f0962f'; tg.fillRect(0, 0, t.width, t.height);
      for (const [ox, oy] of [[-1, 0], [1, 0], [0, -1], [0, 1], [-1, -1], [1, 1], [-1, 1], [1, -1]]) g.drawImage(t, x - 1 + ox, y - 1 + oy);
    }
    GearIcons.draw(g, name, x, y, s);
  }
  function draw(cv) {
    cv.width = W; cv.height = H;
    const g = cv.getContext('2d'); g.imageSmoothingEnabled = false;
    const R = rng(5), d = cv.dataset, items = (d.items || '').split(',').filter(Boolean);
    // street behind and around the car
    let gr = g.createLinearGradient(0, 0, 0, H); gr.addColorStop(0, '#0b0d12'); gr.addColorStop(0.4, '#1d2129'); gr.addColorStop(1, '#121519');
    g.fillStyle = gr; g.fillRect(0, 0, W, H);
    glow(g, 470, 30, 80, 60, '240,150,47', 0.35);
    // car rear: rusty body, lights, bumper, plate
    rect(g, '#4a3c30', 0, 58, W, 192); rect(g, '#5a4a3a', 0, 58, W, 4);
    for (let i = 0; i < 40; i++) rect(g, R() < 0.5 ? '#6b4a2e' : '#3a2e24', R() * W, 206 + R() * 16, 3, 2);
    rect(g, '#5e1616', 6, 118, 40, 26); rect(g, '#8a2424', 10, 122, 32, 6); glow(g, 26, 131, 40, 24, '200,40,40', 0.35);
    rect(g, '#5e1616', 434, 118, 40, 26); rect(g, '#8a2424', 438, 122, 32, 6); glow(g, 454, 131, 40, 24, '200,40,40', 0.35);
    rect(g, '#1a1a1c', 20, 222, 440, 18); rect(g, '#2a2a2e', 20, 222, 440, 3);
        // the trunk: back wall, carpet floor, lip
    rect(g, '#141210', 48, 62, 384, 34); rect(g, '#24201c', 48, 96, 384, 110);
    for (let i = 0; i < 500; i++) rect(g, R() < 0.5 ? '#2c2722' : '#1c1915', 48 + R() * 384, 96 + R() * 110, 1, 1);
    rect(g, '#3a2e24', 40, 204, 400, 4); rect(g, '#5a4a3a', 40, 206, 400, 2);
    // lid raised above: underside with the little trunk lamp
    poly(g, '#2a2420', [30, 0, 450, 0, 438, 58, 42, 58]); rect(g, '#1d1916', 42, 52, 396, 6);
    rect(g, '#fff2c8', 230, 40, 20, 5); glow(g, 240, 44, 30, 14, '255,230,170', 0.6);
    // what lies in the trunk
    for (const it of items) { const s = SPOTS[it]; if (!s) continue;
      g.save(); g.globalAlpha = 0.45; g.fillStyle = '#000'; g.fillRect(s[1] + 2, s[2] + 15 * s[3], 14 * s[3] + (s[4] - 1) * 3, 3 + (s[4] - 1) * 4); g.restore();
      for (let k = s[4] - 1; k >= 0; k--) icon(g, s[0], s[1] + k * 3, s[2] + k * 4, s[3], d.hl === it && k === 0); }
    // trunk lamp pool and the head torch where you look
    glow(g, 240, 120, 200, 70, '255,230,170', 0.12); glow(g, 240, 140, 90, 52, '255,236,200', 0.14);
    for (let i = 0; i < 1200; i++) { const x = R() * W | 0, y = R() * H | 0;
      rect(g, R() < 0.5 ? 'rgba(230,224,210,.05)' : 'rgba(0,0,0,.16)', x, y, 1, 1); }
    const v = g.createRadialGradient(W / 2, H / 2, 120, W / 2, H / 2, 300); v.addColorStop(0, 'rgba(0,0,0,0)');
    v.addColorStop(1, 'rgba(0,0,0,.55)'); g.fillStyle = v; g.fillRect(0, 0, W, H);
    if (d.dim) { g.fillStyle = 'rgba(5,6,9,.62)'; g.fillRect(0, 0, W, H); }
  }
  document.querySelectorAll('canvas.shot').forEach(draw);
})();
