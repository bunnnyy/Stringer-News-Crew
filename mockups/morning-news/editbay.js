// The garage edit bay at dawn, first person from the chair, painted to the art bible (Grimy Detail, 640x360 shown 3x).
// Screens and the printed slip are HTML laid over the painted monitors. <canvas class="bay"></canvas>
(function () {
  const W = 640, H = 360;
  const hash = (i, j) => { const s = Math.sin(i * 127.1 + j * 311.7) * 43758.5453; return s - Math.floor(s); };
  const noise = (x, y) => { const i = Math.floor(x), j = Math.floor(y), fx = x - i, fy = y - j, a = hash(i, j), b = hash(i + 1, j), c = hash(i, j + 1), d = hash(i + 1, j + 1);
    const ux = fx * fx * (3 - 2 * fx), uy = fy * fy * (3 - 2 * fy); return a + (b - a) * ux + (c - a) * uy + (a - b - c + d) * ux * uy; };
  document.querySelectorAll('canvas.bay').forEach((cv) => {
    cv.width = W; cv.height = H; const g = cv.getContext('2d'); g.imageSmoothingEnabled = false;
    const R = (c, x, y, w, h) => { g.fillStyle = c; g.fillRect(Math.round(x), Math.round(y), Math.round(w), Math.round(h)); };
    const P = (c, pts) => { g.fillStyle = c; g.beginPath(); pts.forEach(([x, y], i) => (i ? g.lineTo(x, y) : g.moveTo(x, y))); g.closePath(); g.fill(); };
    const glow = (x, y, r, c, a) => { g.save(); g.globalCompositeOperation = 'lighter'; const gr = g.createRadialGradient(x, y, 0, x, y, r); gr.addColorStop(0, `rgba(${c},${a})`); gr.addColorStop(1, `rgba(${c},0)`); g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2); g.restore(); };
    // back wall: old painted brick, grimy
    for (let y = 0; y < 250; y++) for (let x = 0; x < W; x++) { const row = Math.floor(y / 6), off = row % 2 ? 7 : 0, col = Math.floor((x + off) / 14), fx = (x + off) % 14, fy = y % 6;
      let c = fx === 0 || fy === 0 ? [44, 36, 36] : [[78, 64, 60], [86, 70, 64], [72, 60, 58], [92, 76, 68]][Math.floor(hash(row, col) * 4)];
      const n = noise(x * 0.04, y * 0.05); if (n > 0.62) c = c.map((v) => v * 0.78); if (y > 190) c = c.map((v) => v * (1 - (y - 190) / 200));
      g.fillStyle = `rgb(${c})`; g.fillRect(x, y, 1, 1); }
    // corkboard with clippings of old stories and red string
    R('#5a3e26', 18, 22, 150, 104); R('#8a6a44', 22, 26, 142, 96);
    for (let i = 0; i < 60; i++) R(hash(i, 9) > 0.5 ? '#7a5c3a' : '#9a7a52', 22 + hash(i, 1) * 140, 26 + hash(i, 2) * 94, 2, 2);
    const clips = [[30, 32, 38, 30], [76, 30, 34, 40], [118, 34, 40, 28], [34, 72, 44, 34], [86, 78, 30, 36], [124, 72, 34, 40]];
    clips.forEach(([x, y, w, h], i) => { R('#d8d0b8', x, y, w, h); R('#2a2622', x + 3, y + 3, w - 6, 3); for (let k = 0; k < 4; k++) R('#8a8476', x + 3, y + 9 + k * 4, w - 6 - (k % 2) * 8, 1);
      if (i % 2 === 0) R('#5a6670', x + 3, y + h - 14, 14, 10); R('#c8383a', x + w / 2 - 1, y - 1, 3, 3); });
    g.strokeStyle = '#b8302a'; g.lineWidth = 1; g.beginPath(); g.moveTo(50, 32); g.lineTo(93, 30); g.lineTo(138, 34); g.lineTo(101, 78); g.lineTo(56, 72); g.stroke();
    // pegboard with tools, right
    R('#6a5a44', 478, 18, 146, 120); for (let y = 24; y < 134; y += 8) for (let x = 484; x < 620; x += 8) R('#3e3428', x, y, 2, 2);
    R('#2a2a30', 492, 36, 5, 40); R('#8a909b', 489, 30, 11, 8); R('#2a2a30', 512, 40, 30, 5); R('#c84434', 540, 36, 8, 14); R('#1e1c20', 560, 34, 3, 50); R('#3a3e48', 556, 30, 11, 6);
    g.strokeStyle = '#1a1a1e'; g.lineWidth = 3; g.beginPath(); g.arc(598, 70, 14, 0, Math.PI * 2); g.stroke(); R('#c8b060', 500, 96, 40, 4); R('#2a2a30', 556, 92, 50, 3);
    // shelf with the police scanner, green LED, tapes
    R('#3a2a1e', 230, 40, 190, 6); R('#22201e', 250, 18, 70, 22); R('#0e140e', 258, 22, 36, 9); R('#8fbf5a', 260, 24, 22, 2); R('#4a4848', 300, 22, 8, 8); R('#4a4848', 310, 22, 8, 8);
    for (let i = 0; i < 6; i++) { R('#121014', 340 + i * 12, 20, 10, 20); R('#d8d0b8', 341 + i * 12, 24, 8, 8); }
    // the ON AIR sign
    R('#2a0c0a', 292, 52, 78, 18); R('#c8383a', 295, 55, 72, 12); R('#ffd8d0', 302, 59, 58, 4);
    // the desk
    for (let y = 250; y < H; y++) for (let x = 0; x < W; x++) { const n = noise(x * 0.02, y * 0.3); let c = [[74, 50, 32], [86, 58, 36], [66, 44, 28]][Math.floor((n * 2.99 + (x * 0.01) % 1) % 3)];
      if (y < 254) c = [110, 78, 50]; if (noise(x * 0.3, y * 0.05) > 0.8) c = c.map((v) => v * 0.8); g.fillStyle = `rgb(${c})`; g.fillRect(x, y, 1, 1); }
    const lap = cv.dataset.variant === 'laptop';
    if (!lap) {
    // big CRT, centre: deep plastic body, bezel, screen (HTML lays over 212..448 x 88..222)
    P('#26242a', [[196, 76], [464, 76], [470, 84], [470, 262], [464, 270], [196, 270], [190, 262], [190, 84]]);
    P('#3a3840', [[202, 80], [458, 80], [464, 86], [464, 228], [202, 232], [196, 226], [196, 86]]); R('#18161a', 206, 84, 248, 144);
    R('#4a4850', 202, 80, 256, 2); R('#141216', 196, 234, 268, 32); for (let i = 0; i < 5; i++) R('#2a282e', 206 + i * 10, 242, 6, 3);
    R('#8fbf5a', 440, 244, 4, 3); R('#3a3840', 418, 242, 14, 8); R('#1e1c20', 176, 268, 300, 8);
    // small CRT, left (choice), screen over 34..170 x 166..242
    P('#2e2c30', [[24, 152], [180, 152], [186, 160], [186, 286], [24, 286], [18, 280], [18, 160]]); R('#3e3c44', 26, 158, 156, 92); R('#18161a', 30, 162, 144, 84);
    R('#141216', 22, 252, 162, 30); R('#8fbf5a', 166, 268, 3, 3); for (let i = 0; i < 3; i++) R('#2a282e', 32 + i * 9, 264, 5, 3);
    // dot-matrix printer, right; the slip feeds out of it (HTML paper laid over 492..604 x 120..236)
    P('#b8b0a0', [[478, 232], [620, 232], [628, 290], [470, 290]]); R('#9a9284', 470, 286, 158, 10); R('#2a2622', 488, 234, 122, 5); R('#5a564c', 486, 262, 128, 2);
    R('#8fbf5a', 600, 270, 3, 2); R('#e0312b', 608, 270, 3, 2); R('#d8d0b8', 492, 226, 112, 10);
    // edit controller (jog wheel and buttons) in front of the big CRT
    R('#1e1c20', 250, 292, 160, 40); R('#2e2c30', 252, 294, 156, 4); g.fillStyle = '#3a3840'; g.beginPath(); g.ellipse(380, 314, 16, 10, 0, 0, Math.PI * 2); g.fill();
    for (let i = 0; i < 6; i++) R(i === 0 ? '#c8383a' : '#5a5860', 262 + i * 14, 306, 10, 8); R('#f0962f', 264, 318, 6, 3);
    } else {
      // a 2000s box TV: black and silver plastic, flat glass front, speaker grille, on a cheap media console (screen 222..442 x 70..235)
      P('#2a2a30', [[214, 54], [450, 54], [440, 62], [224, 62]]); // top of the box going back
      R('#3e3e46', 204, 60, 256, 204); R('#5a5a64', 204, 60, 256, 3); R('#2a2a30', 204, 60, 3, 204); R('#2a2a30', 457, 60, 3, 204);
      R('#1a1a1e', 216, 66, 232, 175); R('#08080a', 222, 70, 220, 165);
      R('#8a8a94', 204, 241, 256, 23); R('#a2a2ac', 204, 241, 256, 2); for (let x = 214; x < 300; x += 4) for (let y = 246; y < 260; y += 4) R('#5a5a64', x, y, 2, 2);
      for (let x = 366; x < 452; x += 4) for (let y = 246; y < 260; y += 4) R('#5a5a64', x, y, 2, 2); R('#2a2a30', 316, 248, 32, 6); R('#8fbf5a', 352, 251, 3, 2);
      P('#3a2a20', [[176, 264], [496, 264], [500, 298], [172, 298]]); R('#4a3628', 176, 264, 320, 3); R('#2a1e16', 190, 272, 140, 20); R('#2a1e16', 342, 272, 140, 20);
      R('#111014', 220, 276, 70, 10); R('#8fbf5a', 282, 280, 3, 2);
      R('#2a0c0a', 488, 148, 80, 20); R('#c8383a', 491, 151, 74, 14); glow(528, 158, 60, '220,60,50', 0.45);
      // the laptop, open on the desk in front of you (screen 88..272 x 178..292)
      P('#2a282e', [[78, 168], [282, 168], [282, 300], [78, 300]]); R('#121014', 84, 174, 192, 122); R('#4a4850', 78, 168, 204, 2);
      P('#3a3840', [[70, 300], [290, 300], [312, 346], [48, 346]]); for (let r = 0; r < 4; r++) for (let k = 0; k < 12; k++) R('#26242a', 80 + k * 17 + r * 2, 306 + r * 8, 13, 5); R('#2e2c34', 150, 340, 60, 4);
      // flip phone, open, propped on the desk (screen 482..528 x 238..280)
      P('#2e2c30', [[476, 230], [534, 230], [534, 286], [476, 286]]); P('#3a3840', [[472, 286], [538, 286], [544, 330], [466, 330]]);
      for (let r = 0; r < 4; r++) for (let k = 0; k < 3; k++) R('#5a5860', 480 + k * 18, 292 + r * 9, 12, 5); R('#1a221a', 480, 236, 50, 46);
    }
    // clutter: tape stack, mug, takeout, crumpled paper, cables
    const tx = lap ? 570 : 120, tk = lap ? 0.7 : 1; for (let i = 0; i < 5; i++) { R('#121014', tx - i * 2, 300 - i * 7, 54 * tk, 7); R('#d8d0b8', tx + 8 - i * 2, 302 - i * 7, 26 * tk, 3); }
    R('#d8d0b8', 452, 300, 22, 28); R('#b8b0a0', 452, 300, 4, 28); R('#3a2a1e', 455, 302, 16, 4); g.strokeStyle = '#d8d0b8'; g.lineWidth = 3; g.beginPath(); g.arc(477, 312, 6, -1.2, 1.2); g.stroke();
    const ox = lap ? -190 : 0; P('#e6e0d2', [[520 + ox, 312], [566 + ox, 312], [572 + ox, 340], [514 + ox, 340]]); R('#c8383a', 528 + ox, 322, 30, 6); R('#d8d0b8', 586, 320, 10, 8);
    g.strokeStyle = '#141216'; g.lineWidth = 2; g.beginPath(); g.moveTo(330, 276); g.bezierCurveTo(330, 300, 200, 280, 180, 310); g.stroke(); g.beginPath(); g.moveTo(420, 276); g.bezierCurveTo(440, 300, 470, 290, 520, 296); g.stroke();
    // light: a bare bulb up left, warm; the screens' blue spill; ON AIR red; the dawn from a gap at the top right
    glow(70, 8, 160, '255,190,110', 0.5); glow(330, 155, 220, '120,150,220', 0.22); glow(lap ? 180 : 100, lap ? 236 : 205, 110, '150,180,240', lap ? 0.26 : 0.16); if (lap) glow(505, 258, 50, '150,220,140', 0.3); glow(331, 61, 70, '220,60,50', 0.5); if (!lap) glow(548, 180, 90, '240,236,220', 0.12);
    R('#fff2d6', 66, 0, 8, 10); glow(70, 6, 30, '255,230,190', 0.8);
    // vignette and the game finish (levels + fine dither)
    const img = g.getImageData(0, 0, W, H), d = img.data, BY = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5], q = 255 / 11;
    for (let y = 0; y < H; y++) for (let x = 0; x < W; x++) { const i = (y * W + x) * 4, v = 1 - Math.pow(Math.hypot((x - W / 2) / W, (y - H / 2) / H) * 1.25, 2.2), t = (BY[(y & 3) * 4 + (x & 3)] / 16 - 0.47) * q;
      for (let k = 0; k < 3; k++) d[i + k] = Math.round((d[i + k] * v + t) / q) * q; }
    g.putImageData(img, 0, 0);
  });
})();
