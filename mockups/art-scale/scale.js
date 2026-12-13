// Proportions sheet: a street section (building, sidewalk, kerb, road, car, lamp, hydrant, adult) to scale, with
// measurements. <canvas class="sec" data-scale="true|game|tight"></canvas> inside a .secbox; labels are added as HTML.
(function () {
  const W = 480, H = 360, PPM = 20, GY = 330; // pixels per metre, ground line
  const P = {
    true: { storey: 3.0, floors: 4, door: [0.9, 2.1], win: [1.1, 1.5, 0.9], walk: 3.0, kerb: 0.15, road: 7.0, lane: 3.5, car: [1.8, 1.45], lamp: 7.0, hyd: 0.8, far: 3.0 },
    game: { storey: 3.6, floors: 4, door: [1.3, 2.6], win: [1.3, 1.8, 1.0], walk: 4.0, kerb: 0.2, road: 8.0, lane: 4.0, car: [2.0, 1.55], lamp: 7.5, hyd: 0.9, far: 4.0 },
    tight: { storey: 2.8, floors: 5, door: [0.9, 2.1], win: [1.0, 1.4, 0.9], walk: 2.0, kerb: 0.15, road: 6.0, lane: 3.0, car: [1.8, 1.45], lamp: 5.5, hyd: 0.8, far: 2.0 },
  };
  const hx = (h) => `rgb(${parseInt(h.slice(1, 3), 16)},${parseInt(h.slice(3, 5), 16)},${parseInt(h.slice(5, 7), 16)})`;
  document.querySelectorAll('canvas.sec').forEach((cv) => {
    const p = P[cv.dataset.scale], box = cv.parentElement, k = box.clientWidth / W; cv.width = W; cv.height = H;
    const g = cv.getContext('2d'); g.imageSmoothingEnabled = false;
    const X0 = 30, xm = (m) => X0 + m * PPM, ym = (m) => GY - m * PPM, r = (c, x0, y0, x1, y1) => { g.fillStyle = hx(c); g.fillRect(Math.round(x0), Math.round(y1), Math.round(x1 - x0), Math.round(y0 - y1)); };
    const label = (txt, x, y, cls) => { const d = document.createElement('div'); d.className = 'lab ' + (cls || ''); d.textContent = txt; d.style.left = Math.round(x * k) + 'px'; d.style.top = Math.round(y * k) + 'px'; box.appendChild(d); };
    const dim = (x0, y0, x1, y1, txt, side) => { g.fillStyle = '#f0962f'; if (y0 === y1) { g.fillRect(Math.round(Math.min(x0, x1)), Math.round(y0), Math.round(Math.abs(x1 - x0)), 1); g.fillRect(Math.round(x0), Math.round(y0) - 2, 1, 5); g.fillRect(Math.round(x1), Math.round(y0) - 2, 1, 5);
        label(txt, (x0 + x1) / 2, y0 + (side === 'up' ? -12 : 3), 'c'); } else { g.fillRect(Math.round(x0), Math.round(Math.min(y0, y1)), 1, Math.round(Math.abs(y1 - y0))); g.fillRect(Math.round(x0) - 2, Math.round(y0), 5, 1); g.fillRect(Math.round(x0) - 2, Math.round(y1), 5, 1);
        label(txt, x0 + (side === 'left' ? -4 : 4), (y0 + y1) / 2 - 5, side === 'left' ? 'r' : ''); } };
    // sky and the far wall of night
    g.fillStyle = '#16131c'; g.fillRect(0, 0, W, H);
    const bw = 4, bh = p.storey * p.floors + 0.6, walkX = bw, roadX = bw + p.walk, farX = roadX + p.road;
    // near building (section): wall face at x = bw, floors, windows, door at street level
    r('#743f30', xm(0), ym(0), xm(bw), ym(bh)); r('#3e2e26', xm(bw - 0.3), ym(0), xm(bw), ym(bh));
    for (let f = 1; f <= p.floors; f++) r('#2a2220', xm(0), ym(f * p.storey), xm(bw - 0.3), ym(f * p.storey + 0.25));
    r('#b0a690', xm(0), ym(bh), xm(bw + 0.2), ym(bh - 0.3));
    r('#4a3220', xm(bw - 0.3), ym(0), xm(bw), ym(p.door[1])); r('#f6cc88', xm(bw - 0.3), ym(p.door[1] * 0.55), xm(bw), ym(p.door[1] * 0.85));
    for (let f = 1; f < p.floors; f++) { const y0 = f * p.storey + p.win[2]; r(f % 2 ? '#f6cc88' : '#1a2228', xm(bw - 0.3), ym(y0), xm(bw), ym(y0 + p.win[1])); }
    // far building face (only its front)
    const fb = farX + p.far; r('#857c70', xm(fb), ym(0), xm(fb + 1.5), ym(bh - 1)); r('#1a2228', xm(fb), ym(p.storey + p.win[2]), xm(fb + 0.25), ym(p.storey + p.win[2] + p.win[1]));
    // sidewalks, kerbs, road
    r('#8e8676', xm(walkX), ym(0), xm(roadX), ym(p.kerb)); r('#a49c8c', xm(roadX - 0.15), ym(0), xm(roadX), ym(p.kerb));
    r('#8e8676', xm(farX), ym(0), xm(fb), ym(p.kerb)); r('#2a292d', xm(roadX), ym(-0.05), xm(farX), ym(0)); r('#c8ac54', xm(roadX + p.lane - 0.05), ym(-0.05), xm(roadX + p.lane + 0.05), ym(0.01));
    r('#1a191d', 0, GY + 1, W, H);
    // the car seen from behind in the near lane
    const cx = roadX + p.lane / 2, cw = p.car[0], chh = p.car[1];
    r('#0c0b0d', xm(cx - cw / 2), ym(0), xm(cx + cw / 2), ym(0.35)); r('#3e5058', xm(cx - cw / 2), ym(0.3), xm(cx + cw / 2), ym(chh * 0.62));
    r('#34444c', xm(cx - cw * 0.4), ym(chh * 0.62), xm(cx + cw * 0.4), ym(chh)); r('#1a2228', xm(cx - cw * 0.33), ym(chh * 0.66), xm(cx + cw * 0.33), ym(chh * 0.94));
    r('#d0402c', xm(cx - cw / 2), ym(0.75), xm(cx - cw / 2 + 0.3), ym(0.9)); r('#d0402c', xm(cx + cw / 2 - 0.3), ym(0.75), xm(cx + cw / 2), ym(0.9));
    // lamp post at the kerb with its arm over the road
    const lx = roadX - 0.5; r('#211e20', xm(lx - 0.07), ym(p.kerb), xm(lx + 0.07), ym(p.lamp)); r('#211e20', xm(lx), ym(p.lamp - 0.12), xm(lx + 1.8), ym(p.lamp));
    r('#fff2d6', xm(lx + 1.5), ym(p.lamp - 0.3), xm(lx + 1.9), ym(p.lamp - 0.1));
    // hydrant and an adult on the sidewalk (1.8 m)
    const hxp = roadX - 0.3; r('#b03428', xm(hxp - 0.15), ym(p.kerb), xm(hxp + 0.15), ym(p.kerb + p.hyd)); r('#c84434', xm(hxp - 0.2), ym(p.kerb + p.hyd - 0.12), xm(hxp + 0.2), ym(p.kerb + p.hyd));
    const px0 = walkX + p.walk * 0.4, b0 = p.kerb; r('#2c384e', xm(px0 - 0.15), ym(b0), xm(px0 + 0.15), ym(b0 + 0.85)); r('#4a4e32', xm(px0 - 0.22), ym(b0 + 0.85), xm(px0 + 0.22), ym(b0 + 1.5));
    r('#8a6a52', xm(px0 - 0.11), ym(b0 + 1.5), xm(px0 + 0.11), ym(b0 + 1.8)); r('#141210', xm(px0 - 0.11), ym(b0 + 1.72), xm(px0 + 0.11), ym(b0 + 1.8));
    // eye line (first-person camera height)
    g.fillStyle = 'rgba(143,182,255,.8)'; for (let x = xm(0); x < W - 10; x += 6) g.fillRect(x, Math.round(ym(b0 + 1.7)), 3, 1);
    label('EYE 1.7 M', W - 64, ym(b0 + 1.7) - 12, 'eye');
    // measurements
    dim(xm(bw - 0.45), ym(0), xm(bw - 0.45), ym(p.door[1]), 'door ' + p.door[1] + ' m', 'left');
    dim(xm(1.2), ym(p.storey + 0.25), xm(1.2), ym(2 * p.storey), 'storey ' + p.storey + ' m', 'right');
    dim(xm(walkX), ym(-0.9), xm(roadX), ym(-0.9), 'sidewalk ' + p.walk + ' m');
    dim(xm(roadX), ym(-0.9), xm(farX), ym(-0.9), 'road ' + p.road + ' m');
    dim(xm(cx - cw / 2), ym(chh) - 5, xm(cx + cw / 2), ym(chh) - 5, 'car ' + cw + ' m', 'up');
    dim(xm(lx) - 4, ym(p.kerb + 2.4), xm(lx) - 4, ym(p.lamp), 'lamp ' + p.lamp + ' m', 'left');
    dim(xm(px0) + 7, ym(b0), xm(px0) + 7, ym(b0 + 1.8), 'adult 1.8 m', 'right');
    label(p.floors + ' storeys, ' + (bh).toFixed(1) + ' m', xm(0.2), ym(bh) - 14, '');
  });
})();
