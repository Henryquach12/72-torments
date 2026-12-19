'use strict';
// ================= VẼ =================
function R(x, y, w, h, c) { g.fillStyle = c; g.fillRect(Math.round(x), Math.round(y), w, h); }
function mulberry(a) { return () => { a |= 0; a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
// vẽ sẵn toàn bộ ô địa hình của màn vào một canvas
function renderTiles(lv) {
  const c = document.createElement('canvas'); c.width = lv.w; c.height = lv.h; const b = c.getContext('2d'); const r = mulberry(77);
  const sol = (cx, cy) => cx < 0 || cx >= lv.cols || cy < 0 || cy >= lv.rows || lv.g[cy][cx] === '#';
  const gold = lv.kind === 'paimon';
  const F = (x, y, w, h, col) => { b.fillStyle = col; b.fillRect(x, y, w, h); };
  for (let cy = 0; cy < lv.rows; cy++) for (let cx = 0; cx < lv.cols; cx++) {
    const ch = lv.g[cy][cx], x = cx * TS, y = cy * TS;
    if (ch === '#') {
      const deep = sol(cx - 1, cy) && sol(cx + 1, cy) && sol(cx, cy - 1) && sol(cx, cy + 1);
      F(x, y, 16, 16, deep ? (gold ? '#2a0e0a' : '#2e090c') : (gold ? '#3e1610' : '#4a1216'));
      for (let i = 0; i < 4; i++) F(x + (r() * 15 | 0), y + (r() * 15 | 0), 1 + (r() * 2 | 0), 1, deep ? '#22060a' : '#360c10');
      if (r() < .45) { b.strokeStyle = deep ? '#3e0d12' : '#6a1a1e'; b.lineWidth = 1; b.beginPath(); let vx = x + r() * 16, vy = y; b.moveTo(vx, vy); for (let k = 0; k < 3; k++) { vx += (r() - .5) * 8; vy += 5 + r() * 2; b.lineTo(vx, vy); } b.stroke(); }
      if (!deep && r() < .12) F(x + 3 + (r() * 9 | 0), y + 4 + (r() * 8 | 0), 4, 1, '#bfae96');
      if (!deep && r() < .05) { F(x + 6, y + 6, 4, 3, '#e8dcc8'); F(x + 7, y + 7, 2, 1, '#2a0408'); }
      if (!sol(cx, cy - 1)) {
        F(x, y, 16, 3, gold ? '#8a4a20' : '#8a2a24'); F(x, y, 16, 1, gold ? '#d9a646' : '#c24a3e');
        if (r() < .6) F(x + (r() * 14 | 0), y + 3, 1, 2 + (r() * 4 | 0), '#6a1a1e');
        if (r() < .3) F(x + (r() * 12 | 0), y - 2, 2, 2, '#d8c8b0');
      }
      if (!sol(cx, cy + 1)) {
        F(x, y + 13, 16, 3, '#22060a');
        for (let k = 0; k < 4; k++) if (r() < .7) F(x + k * 4 + 1, y + 16, 2, 1 + (k % 2) + (r() * 2 | 0), '#d8c8b0');
      }
      if (!sol(cx - 1, cy)) { F(x, y, 2, 16, '#2a0709'); F(x, y + 3, 1, 10, '#7a2424'); }
      if (!sol(cx + 1, cy)) { F(x + 14, y, 2, 16, '#2a0709'); F(x + 15, y + 3, 1, 10, '#5a1a1a'); }
    } else if (ch === '=') {
      F(x, y, 16, 3, gold ? '#e0c890' : '#cbb9a0'); F(x, y, 16, 1, '#efe6d6'); F(x, y + 3, 16, 1, '#7a6a56');
      if (cx % 2) { F(x + 7, y + 4, 2, 6, '#a89880'); F(x + 6, y + 9, 4, 2, '#cbb9a0'); }
      F(x + 2, y + 1, 1, 1, '#8a7a66'); F(x + 12, y + 1, 1, 1, '#8a7a66');
    } else if (ch === '^') {
      for (let k = 0; k < 4; k++) {
        b.fillStyle = '#d8c8b0'; b.beginPath(); b.moveTo(x + k * 4, y + 16); b.lineTo(x + k * 4 + 2, y + 6 + (k % 2) * 2); b.lineTo(x + k * 4 + 4, y + 16); b.fill();
        F(x + k * 4 + 2, y + 6 + (k % 2) * 2, 1, 2, '#9a1515');
      }
    }
  }
  return c;
}
// hai lớp nền trôi chậm (xa và giữa) tạo chiều sâu khi leo
function makeBG(kind) {
  const gold = kind === 'paimon';
  const lh = MAPS[kind].length * TS;
  const fh = Math.ceil(H + (lh - H) * .15) + 2, mh = Math.ceil(H + (lh - H) * .45) + 2;
  const far = document.createElement('canvas'); far.width = W; far.height = fh; const b = far.getContext('2d'); const r = mulberry(gold ? 9 : 50);
  const sky = b.createLinearGradient(0, 0, 0, fh);
  if (gold) { sky.addColorStop(0, '#24080a'); sky.addColorStop(.5, '#6a1c14'); sky.addColorStop(1, '#b0502a'); }
  else { sky.addColorStop(0, '#1a0405'); sky.addColorStop(.5, '#5a0f12'); sky.addColorStop(1, '#a82820'); }
  b.fillStyle = sky; b.fillRect(0, 0, W, fh);
  b.strokeStyle = gold ? 'rgba(230,190,120,.10)' : 'rgba(220,190,170,.09)'; b.lineWidth = 5;
  b.beginPath(); b.moveTo(W / 2, 0); b.lineTo(W / 2, fh); b.stroke();
  b.lineWidth = 4;
  for (let y = 20; y < fh; y += 46) for (const s of [-1, 1]) { b.beginPath(); b.moveTo(W / 2, y); b.quadraticCurveTo(W / 2 + s * 150, y - 14, W / 2 + s * 178, y + 70); b.stroke(); }
  b.strokeStyle = 'rgba(20,0,0,.3)'; b.lineWidth = 1;
  for (let i = 0; i < 3; i++) { const cy = r() * fh, cx = r() < .5 ? 90 : 290; for (const rr of [50, 62, 80]) { b.beginPath(); b.arc(cx, cy, rr, 0, Math.PI * 2); b.stroke(); } }
  if (gold) {
    b.fillStyle = 'rgba(20,4,4,.55)'; b.fillRect(W / 2 - 36, fh - 150, 72, 150); b.fillRect(W / 2 - 48, fh - 162, 96, 16);
    b.fillStyle = 'rgba(217,166,70,.35)'; b.fillRect(W / 2 - 48, fh - 164, 96, 2); for (let i = 0; i < 6; i++) b.fillRect(W / 2 - 42 + i * 16, fh - 176, 4, 12);
    b.fillStyle = 'rgba(255,220,150,.06)'; for (let i = 0; i < 7; i++) { b.beginPath(); b.moveTo(W / 2, fh - 140); b.lineTo(W / 2 - 200 + i * 66, 0); b.lineTo(W / 2 - 180 + i * 66, 0); b.fill(); }
  }
  const mid = document.createElement('canvas'); mid.width = W; mid.height = mh; const m = mid.getContext('2d');
  for (let i = 0; i < 6; i++) {
    const x = i * 70 + r() * 30 - 14, w = 16 + r() * 14;
    m.fillStyle = gold ? '#3a1410' : '#3a0c10';
    m.beginPath(); m.moveTo(x, 0);
    for (let y = 0; y <= mh; y += 24) m.lineTo(x + Math.sin(y * .03 + i) * 4, y);
    for (let y = mh; y >= 0; y -= 24) m.lineTo(x + w + Math.sin(y * .03 + i * 2) * 4, y);
    m.fill();
    m.fillStyle = gold ? '#5a2418' : '#5c1a1c'; m.fillRect(x + 1, 0, 2, mh);
    m.strokeStyle = '#22060a'; m.lineWidth = 1; m.beginPath(); let yy = 0; m.moveTo(x + w / 2, 0);
    while (yy < mh) { yy += 8; m.lineTo(x + w / 2 + (r() - .5) * 8, yy); } m.stroke();
    m.fillStyle = 'rgba(205,190,170,.55)';
    for (let y = 20 + r() * 30; y < mh; y += 38 + r() * 30) { m.fillRect(x + 2, y, w - 4, 2); m.fillRect(x + 1, y + 2, 2, 2); m.fillRect(x + w - 3, y + 2, 2, 2); }
    for (let y = 40 + r() * 80; y < mh; y += 90 + r() * 80) { m.fillStyle = '#e8dcc8'; m.fillRect(x + w / 2 - 2, y, 4, 3); m.fillStyle = '#c21d22'; m.fillRect(x + w / 2 - 1, y + 1, 2, 1); m.fillStyle = 'rgba(205,190,170,.55)'; }
  }
  for (let i = 0; i < 8; i++) {
    const x = 20 + r() * (W - 40), y0 = r() * mh * .8, len = 30 + r() * 70;
    m.fillStyle = 'rgba(30,8,8,.8)'; for (let y = y0; y < y0 + len; y += 4) m.fillRect(x + ((y / 4 | 0) % 2), y, 2, 3);
    m.fillRect(x - 2, y0 + len, 2, 4); m.fillRect(x - 2, y0 + len + 4, 5, 2);
    if (r() < .5) { m.fillStyle = '#4a1014'; m.fillRect(x - 4, y0 + len + 5, 9, 8); m.fillStyle = '#6a1a1e'; m.fillRect(x - 3, y0 + len + 6, 6, 2); }
  }
  m.strokeStyle = 'rgba(26,6,6,.75)'; m.lineWidth = 1.2;
  for (let i = 0; i < 5; i++) {
    const y1 = r() * mh, y2 = y1 + (r() - .5) * 160;
    m.beginPath(); m.moveTo(-10, y1); m.lineTo(W + 10, y2); m.stroke();
    for (let k = 1; k < 16; k++) { const px = -10 + (W + 20) * k / 16, py = y1 + (y2 - y1) * k / 16; m.beginPath(); m.moveTo(px - 2, py - 2); m.lineTo(px + 2, py + 2); m.moveTo(px + 2, py - 2); m.lineTo(px - 2, py + 2); m.stroke(); }
  }
  return { far, mid };
}
const SK = '#e2cbb6', SK2 = '#b39580', HR = '#5b3a22', HR2 = '#7d5232', CL = '#f1ebe0', CL2 = '#c9c0b2';
function drawHalo(x, y, a) {
  g.save(); g.globalAlpha = a || 1; g.strokeStyle = '#ffffff'; g.lineWidth = 1;
  g.beginPath(); g.ellipse(x, y, 7, 2.2, 0, 0, Math.PI * 2); g.stroke();
  g.fillStyle = '#fff';
  for (const [dx, dy] of [[-8, 0], [8, -1], [-5, -3], [4, -3], [0, -3], [9, 1]]) g.fillRect(x + dx, y + dy, 1, 1);
  g.globalAlpha *= .25; g.fillRect(x - 8, y - 3, 16, 6); g.restore();
}
function drawPlayer() {
  const p = P; if (p.dead) return;
  for (const q of p.trail) { g.save(); g.globalAlpha = q.t * 2; R(q.x - 4, q.y - 26, 8, 26, '#efe6d6'); g.restore(); }
  const x = Math.round(p.x), y = Math.round(p.y), f = p.face;
  g.save();
  if (p.dodgeT > 0) g.globalAlpha = .55;
  else if (p.inv > 0 && p.hurtT > 0 && Math.floor(S.t * 30) % 2) g.globalAlpha = .5;
  const run = p.onGround && Math.abs(p.vx) > 8, st = run ? Math.round(Math.sin(S.t * 16) * 2) : 0;
  const air = !p.onGround, sq = p.landT > 0 ? 1 : 0, yy = y + sq;
  if (air) { R(x - 3, yy - 8, 2, 5, SK2); R(x + 1, yy - 9, 2, 5, SK); }
  else { R(x - 3 + st, yy - 8, 2, 8 - sq, SK2); R(x + 1 - st, yy - 8, 2, 8 - sq, SK); }
  R(x - 4, yy - 13, 9, 5, CL); R(x - 4, yy - 13, 9, 1, CL2);
  R(x - 4, yy - 8, 1, 2, CL); R(x - 1, yy - 8, 1, 1, CL); R(x + 2, yy - 8, 1, 3, CL); R(x + 4, yy - 8, 1, 1, CL);
  R(x - 3, yy - 20, 7, 7, SK); R(x - 3, yy - 20, 1, 7, SK2);
  R(x, yy - 18, 1, 1, SK2); R(x - 1, yy - 16, 3, 1, SK2); R(x - 1, yy - 14, 3, 1, SK2);
  for (let i = 0; i < 6; i++) R(x - 2 * f + i * f, yy - 20 + i, 1, 1, CL);
  if (p.slide) R(x - f * 4, yy - 25, 2, 6, SK2); else R(x - 2 * f - (f > 0 ? 1 : 0), yy - 19, 2, 6, SK2);
  const sw = p.atkAnim > 0, w = p.weapon;
  if (w === 'sword') {
    if (sw) {
      const up = p.combo === 1;
      R(x + f * 3, yy - 18, f * 4 || 1, 2, SK);
      for (let i = 0; i < 17; i++) R(x + f * (6 + i), yy - 18 + (up ? -Math.floor(i / 3) : Math.floor(i / 4)), 1, 3, i < 2 ? '#6b4a2a' : '#e0d8cc');
    } else { R(x + f * 3, yy - 19, 2, 6, SK); for (let i = 0; i < 15; i++) R(x + f * (4 + Math.floor(i / 3)), yy - 12 - i, 3, 1, i < 2 ? '#6b4a2a' : '#bdb6ab'); }
    if (S.tiers.sword >= 3) for (let i = 0; i < 9; i++) R(x - f * (3 + Math.floor(i / 2)), yy - 12 - i, 1, 1, '#e8e3dc');
  } else if (w === 'bow') {
    R(x + f * 3, yy - 18, f * 3 || 1, 2, SK);
    for (let i = -7; i <= 7; i++) R(x + f * (7 + Math.round(3 - Math.abs(i) * .45)), yy - 17 + i, 1, 1, '#7a5432');
    R(x + f * 6, yy - 24, 1, 14, 'rgba(239,230,214,.6)');
    if (p.holdT > 0) R(x + f * 2, yy - 17, 10 * f || 1, 1, '#d6cdbd');
  } else {
    R(x + f * 3, yy - (p.castT > 0 ? 26 : 19), 2, 7, SK);
    if (p.castT > 0) { g.globalAlpha = .6; R(x + f * 2, yy - 30, 4, 4, '#ffe9a8'); g.globalAlpha = 1; }
  }
  R(x - 3, yy - 26, 6, 6, SK);
  R(x - 4, yy - 29, 9, 3, HR); R(x - 4 - (f > 0 ? 1 : 0), yy - 27, 3, 5, HR);
  R(x + (f > 0 ? -5 : 3), yy - 26, 2, 4, HR2);
  for (const [dx, dy] of [[-4, -30], [-1, -30], [2, -30], [4, -28], [-5, -27], [-5, -24]]) R(x + dx * f, yy + dy, 1, 1, HR2);
  R(x - 2 + (f > 0 ? 1 : -1), yy - 24, 5, 1, '#ffffff');
  g.globalAlpha = .3; R(x - 3 + (f > 0 ? 1 : -1), yy - 25, 7, 3, '#ffffff'); g.globalAlpha = p.dodgeT > 0 ? .55 : 1;
  if (p.burned > 0) { R(x - 1, yy - 23, 1, 3, '#0a0204'); R(x + 2, yy - 23, 1, 4, '#0a0204'); }
  g.restore();
  drawHalo(x, yy - 32);
  if (p.guarding) {
    const sx = x + f * 7, par = p.parryT > 0;
    g.save(); g.globalAlpha = par ? 1 : .85;
    R(sx - (f > 0 ? 0 : 3), yy - 24, 4, 14, par ? '#fff3c8' : '#8a7a66'); R(sx - (f > 0 ? 0 : 3), yy - 24, 4, 1, '#d9a646'); R(sx - (f > 0 ? 0 : 3), yy - 11, 4, 1, '#d9a646');
    R(sx - (f > 0 ? -1 : 2), yy - 19, 2, 4, '#c21d22');
    if (par) { g.globalAlpha = .4; R(sx - 6, yy - 28, 14, 22, '#ffe9a8'); }
    g.restore();
  }
  if (p.drinkT > 0) { R(x + f * 2, yy - 27, 3, 4, '#c21d22'); R(x + f * 2, yy - 28, 3, 1, '#efe6d6'); }
  if (p.shieldT > 0) { g.save(); g.globalAlpha = .25 + .1 * Math.sin(S.t * 8); g.fillStyle = '#c21d22'; g.beginPath(); g.ellipse(x, y - 14, 13, 18, 0, 0, Math.PI * 2); g.fill(); g.restore(); }
}
function drawImp(e, shade) {
  const x = Math.round(e.x), y = Math.round(e.y), f = e.face, hop = (e.type === 'imp' || e.type === 'shadeI') && e.onGround !== false ? Math.abs(Math.round(Math.sin(S.t * 10 + e.x) * 1.5)) : 0;
  const wind = e.st === 'wind';
  const body = shade ? '#1c0b26' : e.flash > 0 ? '#fff' : wind ? '#5a1015' : '#2b0b0d', horn = shade ? '#4a2066' : '#8a2a22';
  if (e.type === 'brute') {
    R(x - 8, y - 20, 16, 14, e.flash > 0 ? '#fff' : wind ? '#9a3a34' : '#6d2a2a'); R(x - 8, y - 20, 16, 2, '#8e3a34');
    R(x - 6, y - 6, 4, 6, '#4a1a1a'); R(x + 2, y - 6, 4, 6, '#4a1a1a');
    R(x - 4, y - 26, 8, 7, e.flash > 0 ? '#fff' : '#5a2020'); R(x + f * 1, y - 24, 3, 1, wind ? '#ff3b3b' : '#ffffff');
    for (let i = 0; i < 4; i++) R(x - 6 + i * 4, y - 23, 1, 3, '#d8c8b0');
    R(x + f * 8, y - 16 - (wind ? 6 : 0), 4 * f || 1, 3, '#4a1a1a');
    return;
  }
  if (e.type === 'legion') {
    R(x - 4, y - 11, 8, 9, e.flash > 0 ? '#fff' : '#4a1a12'); R(x - 3, y - 2, 2, 2, '#2a0a08'); R(x + 1, y - 2, 2, 2, '#2a0a08');
    R(x - 3, y - 16, 6, 5, e.flash > 0 ? '#fff' : '#3a1210'); R(x - 4, y - 17, 8, 3, '#d9a646'); R(x - 1, y - 19, 2, 2, '#ffe9a8');
    R(x + (f > 0 ? 0 : -2), y - 14, 2, 1, '#ffe9a8');
    const sx = wind ? -3 : e.lunge > 0 ? 5 : 0;
    R(x + f * (3 + sx), y - 10, f * 13 || 1, 1, '#9a9a9a'); R(x + f * (16 + sx), y - 11, f * 3 || 1, 3, '#d9a646');
    R(x - f * 5, y - 12, 3, 8, '#7a5a20');
    return;
  }
  R(x - 4, y - 9 - hop, 8, 7, body); R(x - 3, y - 2 - hop, 2, 2, body); R(x + 1, y - 2 - hop, 2, 2, body);
  R(x - 3, y - 13 - hop, 6, 5, body);
  R(x - 4, y - 15 - hop, 1, 3, horn); R(x + 3, y - 15 - hop, 1, 3, horn);
  R(x + (f > 0 ? 0 : -2), y - 11 - hop, 2, 1, shade || wind ? '#ff3b3b' : '#ffffff');
  R(x + f * 4, y - 8 - hop - (wind ? 2 : 0), 2, 1, horn);
}
function drawWisp(e) {
  const x = Math.round(e.x), y = Math.round(e.y), f = e.face, w = Math.sin(S.t * 20 + e.x) > 0 ? -2 : 1;
  const wind = e.st === 'wwind', fl = e.flash > 0;
  R(x - 10, y - 9 + w, 6, 2, '#5a1a22'); R(x + 4, y - 9 + w, 6, 2, '#5a1a22'); R(x - 12, y - 8 + w * 1.5, 3, 1, '#3a0a10'); R(x + 9, y - 8 + w * 1.5, 3, 1, '#3a0a10');
  R(x - 5, y - 11, 10, 8, fl ? '#fff' : wind ? '#7a1a20' : '#3a0d14'); R(x - 4, y - 12, 8, 1, '#5a1a22');
  R(x - 2 + f, y - 9, 3, 3, fl ? '#fff' : '#e8dcc8'); R(x - 1 + f, y - 8, 1, 1, wind ? '#ff2020' : '#2a0408');
  for (let i = 0; i < 4; i++) R(x - 3 + i * 2, y - 4, 1, 2, '#d8c8b0');
  R(x - 1, y - 2, 2, 2 + Math.round(Math.sin(S.t * 6 + e.x)), '#5a1014');
  if (wind) { g.save(); g.globalAlpha = .5; g.strokeStyle = '#ff3b3b'; g.beginPath(); g.moveTo(x, y - 7); g.lineTo(e.tx, e.ty); g.stroke(); g.restore(); }
}
function drawFurcas(e, kneel, shade) {
  const x = Math.round(e.x), y = Math.round(e.y), f = e.face;
  const fl = e.flash > 0 && !shade;
  const horse = shade ? '#24112e' : fl ? '#fff' : '#d6cfc2', horse2 = shade ? '#170a1e' : '#a89f92', robe = shade ? '#1c0b26' : fl ? '#fff' : '#2b2422';
  const charge = e.st === 'charge' || e.st === 'cwind';
  const airy = e.st === 'leap' || e.st === 'dive' || e.st === 'dive2' || e.st === 'enter';
  const diving = e.st === 'dive' || e.st === 'dive2';
  if (!kneel) {
    const gait = charge ? Math.round(Math.sin(S.t * 24) * 3) : Math.round(Math.sin(S.t * 8) * 1.5);
    const rear = e.st === 'cwind' || e.st === 'lwind' || e.st === 'dwind' ? -3 : 0;
    R(x - 14, y - 20 + rear * .3, 28, 9, horse); R(x - 14, y - 12, 28, 1, horse2);
    for (const [lx, ph] of [[-12, 1], [-8, -1], [7, 1], [11, -1]]) R(x + lx * f, y - 11, 2, airy ? 6 : 11 - (ph * gait > 0 ? 2 : 0), horse2);
    R(x + f * 13, y - 27 + rear, 5 * f || 1, 9, horse); R(x + f * 16, y - 28 + rear, 6 * f || 1, 4, horse);
    R(x + f * 20, y - 27 + rear, 1, 1, shade || e.rage ? '#ff3b3b' : '#300');
    for (let i = 0; i < 6; i++) R(x + f * (12 - i), y - 27 + rear + i, 2, 1, e.rage ? '#6a1010' : '#3a3230');
    R(x - f * 15, y - 19, 2, 8, '#3a3230');
  }
  const ry = kneel ? y - 2 : y - 20;
  R(x - 4, ry - 12, 8, 12, robe);
  R(x - 3, ry - 18, 6, 6, shade ? '#2a1236' : fl ? '#fff' : '#cdbfae');
  R(x - 4, ry - 19, 8, 2, shade ? '#3a1a4a' : '#e8e2d6');
  R(x - 3 + (f > 0 ? 2 : -1), ry - 13, 4, 6, shade ? '#3a1a4a' : '#ece6da');
  R(x + (f > 0 ? 1 : -2), ry - 16, 2, 1, shade ? '#ff3b3b' : '#c21d22');
  if (kneel) { R(x + f * 6, ry - 26, 1, 26, '#3a3a3a'); R(x + f * 4, ry - 28, 5, 1, '#9a9a9a'); for (const d of [4, 6, 8]) R(x + f * d, ry - 31, 1, 3, '#9a9a9a'); }
  else if (diving) {
    R(x + f * 6, ry - 6, 1, 30, '#3a3a3a'); R(x + f * 6 - 3, ry + 24, 7, 1, '#9a9a9a'); for (const d of [-3, 0, 3]) R(x + f * 6 + d, ry + 25, 1, 5, '#d5d5d5');
  } else if (e.st === 'swind') {
    R(x - f * 2, ry - 34, 1, 24, '#3a3a3a'); for (const d of [-3, 0, 3]) R(x - f * 2 + d, ry - 38, 1, 4, '#b5b5b5');
  } else {
    const thr = e.st === 'thrust' ? 10 : e.st === 'twind' ? -5 : 0;
    for (let i = 0; i < 26; i++) R(x + f * (2 + i + thr), ry - 9, 1, 1, '#3a3a3a');
    const tx = x + f * (28 + thr); R(tx, ry - 12, 1, 7, '#9a9a9a'); for (const d of [-3, 0, 3]) R(tx + f * 1, ry - 9 + d, 4 * f || 1, 1, '#b5b5b5');
  }
  if ((e.st === 'twind' || e.st === 'cwind' || e.st === 'lwind' || e.st === 'dwind' || e.st === 'swind') && !shade) {
    g.save(); g.globalAlpha = .5 + .5 * Math.sin(S.t * 40); R(x + (f > 0 ? 1 : -2), ry - 16, 2, 1, '#ffffff'); g.restore();
  }
}
function drawPaimon(e) {
  const x = Math.round(e.x), y = Math.round(e.y), f = e.face, fl = e.flash > 0;
  g.save(); g.strokeStyle = e.phase >= 3 ? '#ff5a3a' : '#e0b84a'; g.globalAlpha = .5;
  g.beginPath(); g.ellipse(x, y + 2, 22, 4, 0, 0, Math.PI * 2); g.stroke(); g.restore();
  for (let i = 0; i < 6; i++) { const a = S.t * 2 + i; R(x + Math.cos(a) * 22, y + 2 + Math.sin(a) * 4, 2, 1, '#ffe9a8'); }
  if (e.phase >= 3) { g.save(); g.globalAlpha = .18 + .08 * Math.sin(S.t * 6); g.fillStyle = e.phase >= 4 ? '#ff3a2a' : '#ffb040'; g.beginPath(); g.arc(x, y - 24, 34, 0, Math.PI * 2); g.fill(); g.restore(); }
  const camel = fl ? '#fff' : '#a77d4f', camel2 = '#7a5a36';
  R(x - 16, y - 24, 32, 10, camel); R(x - 8, y - 30, 12, 7, camel); R(x - 16, y - 15, 32, 1, camel2);
  for (const lx of [-13, -9, 8, 12]) R(x + lx * f, y - 14, 2, 6 + Math.round(Math.sin(S.t * 4 + lx) * 2), camel2);
  R(x + f * 15, y - 34, 4 * f || 1, 12, camel); R(x + f * 17, y - 36, 6 * f || 1, 4, camel);
  R(x - 5, y - 46, 10, 16, fl ? '#fff' : '#7a1218'); R(x - 5, y - 46, 10, 2, '#d9a646');
  R(x - 3, y - 54, 6, 7, fl ? '#fff' : '#efd9c4');
  R(x + (f > 0 ? 0 : -2), y - 51, 3, 1, e.phase >= 3 ? '#ff3b3b' : '#2a0a08');
  R(x - 4, y - 57, 8, 3, '#e0b84a'); for (const d of [-4, -1, 2]) R(x + d, y - 59, 1, 2, '#e0b84a');
  const hornUp = e.st === 'wwind' || e.st === 'pwind' || e.st === 'nwind';
  R(x + f * 5, y - 44 - (hornUp ? 4 : 0), 10 * f || 1, 2, '#d9a646'); R(x + f * 14, y - 46 - (hornUp ? 4 : 0), 2 * f || 1, 6, '#d9a646');
  if (hornUp) { g.save(); g.globalAlpha = .4 + .4 * Math.sin(S.t * 30); g.fillStyle = '#ffe9a8'; g.beginPath(); g.arc(x + f * 16, y - 46, 5, 0, Math.PI * 2); g.fill(); g.restore(); }
  if (e.st === 'swind') { g.save(); g.globalAlpha = .35 + .3 * Math.sin(S.t * 30); g.strokeStyle = '#ff5050'; g.lineWidth = 3; g.beginPath(); g.moveTo(x, y - 24); g.lineTo(x + e.sdx * 420, y - 24 + e.sdy * 420); g.stroke(); g.restore(); }
  if (e.st === 'ult') { g.save(); g.globalAlpha = .3 + .3 * Math.sin(S.t * 20); g.fillStyle = '#ffe9a8'; g.beginPath(); g.arc(x, y - 30, 30, 0, Math.PI * 2); g.fill(); g.restore(); }
  const imm = Object.keys(e.immune).filter(k => e.immune[k] > 0);
  if (imm.length) { g.save(); g.globalAlpha = .35; g.strokeStyle = '#ffffff'; g.beginPath(); g.ellipse(x, y - 28, 24, 32, 0, 0, Math.PI * 2); g.stroke(); g.restore(); }
}
function drawPet(q) {
  const x = Math.round(q.x), y = Math.round(q.y), s = q.big ? 2 : 1, wing = Math.sin(S.t * 18) > 0 ? -1 : 0;
  R(x - 2 * s, y - 2 * s, 4 * s, 4 * s, '#2a0b20'); R(x - 1 * s, y - 4 * s, 2 * s, 2 * s, '#2a0b20');
  R(x - 5 * s, y - 2 * s + wing * s, 3 * s, 1 * s, '#4a1a3a'); R(x + 2 * s, y - 2 * s + wing * s, 3 * s, 1 * s, '#4a1a3a');
  R(x, y - 3 * s, s, 1, '#ff4040'); R(x + P.face * 3 * s, y - 3 * s, 1, 5 * s, '#7a5432');
}
function drawSigil(x, y, r) {
  g.strokeStyle = '#d91e25'; g.lineWidth = Math.max(1, r / 18);
  g.beginPath(); g.arc(x, y, r, 0, Math.PI * 2); g.stroke();
  g.beginPath(); g.arc(x, y, r * .82, 0, Math.PI * 2); g.stroke();
  g.beginPath(); g.moveTo(x, y - r * .7); g.lineTo(x, y + r * .7); g.moveTo(x - r * .5, y - r * .2); g.lineTo(x + r * .5, y - r * .2);
  g.moveTo(x - r * .5, y + r * .3); g.lineTo(x - r * .2, y + r * .6); g.moveTo(x + r * .5, y + r * .3); g.lineTo(x + r * .2, y + r * .6);
  g.moveTo(x - r * .3, y - r * .55); g.lineTo(x + r * .3, y - r * .55); g.stroke();
  for (const [a, b] of [[-.5, -.2], [.5, -.2], [0, .7], [0, -.7]]) { g.beginPath(); g.arc(x + a * r, y + b * r, r * .07, 0, Math.PI * 2); g.stroke(); }
}
// bục mục, bục trôi, túi bật, đèn xương, cổng, cưa, lửa
function drawLevelDyn() {
  for (const c of L.crumbs) {
    const x = c.cx * TS + (c.st === 1 ? Math.round(rnd(-1, 1)) : 0), y = c.cy * TS;
    if (c.st === 2) { g.save(); g.globalAlpha = .15; R(x, y, 16, 3, '#cbb9a0'); g.restore(); continue; }
    R(x, y, 16, 3, '#a8957a'); R(x, y, 16, 1, '#d8c8b0'); R(x + 4, y, 1, 3, '#4a3a2a'); R(x + 11, y + 1, 1, 2, '#4a3a2a'); R(x + 6, y + 3, 3, 3, '#8a7a66');
  }
  for (const m of L.mps) {
    const x = Math.round(m.x), y = Math.round(m.y);
    R(x, y, m.w, 4, '#cbb9a0'); R(x, y, m.w, 1, '#efe6d6'); R(x + 2, y + 4, m.w - 4, 4, '#5a1a1a');
    for (let i = 4; i < m.w - 2; i += 6) R(x + i, y + 8, 1, 3 + ((i / 6 | 0) % 2) * 2, '#3a0d10');
    R(x + m.w / 2 - 2, y + 5, 4, 2, '#e8dcc8'); R(x + m.w / 2 - 1, y + 5, 2, 1, '#c21d22');
  }
  for (const pd of L.pads) {
    const s = pd.sq, pul = Math.sin(S.t * 4 + pd.x) * .5;
    const hh = 6 - s * 3 + pul, ww = 14 + s * 4;
    g.fillStyle = '#7a1a1e'; g.beginPath(); g.ellipse(pd.x, pd.y - hh / 2, ww / 2, hh / 2 + 1, 0, 0, Math.PI * 2); g.fill();
    g.fillStyle = '#c23a3a'; g.fillRect(Math.round(pd.x - ww / 2 + 3), Math.round(pd.y - hh), ww - 6, 1);
    R(pd.x - 1, pd.y - hh - 3, 2, 2, '#ffd0c0');
  }
  for (const c of L.cps) {
    R(c.x - 1, c.y - 12, 3, 12, '#cbb9a0'); R(c.x - 5, c.y - 14, 11, 2, '#d8c8b0'); R(c.x - 4, c.y - 2, 9, 2, '#a89880');
    if (c.lit) { for (let i = 0; i < 4; i++) R(c.x - 2 + rnd(0, 4), c.y - 16 - rnd(0, 6), 1, 2, i % 2 ? '#ffe9a8' : '#ffffff'); }
    else R(c.x, c.y - 16, 1, 2, '#7a2020');
  }
  if (L.exit) {
    const x = L.exit.x, y = L.exit.y;
    R(x - 13, y - 34, 26, 34, '#cbb9a0'); R(x - 11, y - 32, 22, 32, '#0d0204');
    g.save(); g.globalAlpha = .4 + .3 * Math.sin(S.t * 3); drawSigil(x, y - 16, 8); g.restore();
    for (let i = 0; i < 5; i++) R(x - 12 + i * 6, y - 37, 2, 4, '#d8c8b0');
  }
  for (const s of L.saws) {
    g.strokeStyle = 'rgba(30,8,8,.7)'; g.lineWidth = 2; g.beginPath(); g.moveTo(s.cx - s.ax, s.cy - s.ay); g.lineTo(s.cx + s.ax, s.cy + s.ay); g.stroke();
    g.save(); g.translate(s.x, s.y); g.rotate(s.rot);
    g.fillStyle = '#b8b0a6';
    for (let i = 0; i < 8; i++) { g.rotate(Math.PI / 4); g.beginPath(); g.moveTo(-2, -s.r + 2); g.lineTo(0, -s.r - 3); g.lineTo(3, -s.r + 2); g.fill(); }
    g.beginPath(); g.arc(0, 0, s.r, 0, Math.PI * 2); g.fill();
    g.fillStyle = '#6a6058'; g.beginPath(); g.arc(0, 0, s.r * .55, 0, Math.PI * 2); g.fill();
    g.fillStyle = '#8a1a1a'; g.fillRect(-1, -s.r, 2, 3); g.restore();
  }
  for (const f of S.fires) {
    const tr = f.tier;
    if (f.t < f.warn) { g.save(); g.globalAlpha = .4 + .4 * Math.sin(f.t * 30); R(tr.x0, tr.y - 2, tr.x1 - tr.x0, 2, '#ffd27a'); g.restore(); }
    else for (let x = tr.x0; x < tr.x1; x += 3) { const h = 7 + Math.round((Math.sin(S.t * 22 + x * .7) + 1) * 4); R(x, tr.y - h, 2, h, '#ff7a2a'); R(x, tr.y - h, 2, 2, '#ffe9a8'); R(x + 1, tr.y - h * .5, 1, h * .5, '#ffd27a'); }
  }
}
function drawFx() {
  for (const f of fx) {
    const k = f.k;
    if (k === 'slash') {
      const life = f.ally ? .18 : .16, a = Math.max(0, 1 - f.t / life), r = (f.r || 22) * .78, ox = f.x - f.f * 6;
      g.save(); g.globalAlpha = a;
      if (f.ally) { g.strokeStyle = '#b070ff'; g.lineWidth = 2; g.beginPath(); g.arc(ox, f.y, r, f.f > 0 ? -1.2 : Math.PI - .6, f.f > 0 ? .6 : Math.PI + 1.2); g.stroke(); g.restore(); continue; }
      const rot = f.v === 1 ? .9 : f.v === 2 ? 0 : -.9;
      const s0 = (f.f > 0 ? -1.3 : Math.PI - 1.3) + (f.f > 0 ? rot : -rot) * .4, s1 = s0 + 2.6;
      g.fillStyle = '#ffffff'; g.beginPath(); g.arc(ox, f.y, r, s0, s1); g.arc(ox + f.f * (f.big ? 7 : 5), f.y, r * .72, s1, s0, true); g.fill();
      g.fillStyle = '#c21d22'; g.globalAlpha = a * .9; g.beginPath(); g.arc(ox, f.y, r * .8, s0 + .2, s1 - .2); g.arc(ox + f.f * 3, f.y, r * .66, s1 - .2, s0 + .2, true); g.fill();
      g.restore();
    } else if (k === 'shock') {
      g.save(); g.globalAlpha = .5 * (1 - f.t / .3); g.strokeStyle = '#efe6d6'; g.lineWidth = 2;
      const r = 10 + f.t * 140; g.beginPath(); g.arc(f.x, f.y, r, f.f > 0 ? -.8 : Math.PI - .8, f.f > 0 ? .8 : Math.PI + .8); g.stroke(); g.restore();
    } else if (k === 'spark') {
      g.save(); g.globalAlpha = Math.max(0, 1 - f.t / .18); g.strokeStyle = '#ffffff'; g.lineWidth = 1 + f.s;
      const L2 = (6 + f.s * 6) * (.6 + f.t * 3);
      for (let i = 0; i < 4; i++) { const an = f.a + (i - 1.5) * .7; g.beginPath(); g.moveTo(f.x, f.y); g.lineTo(f.x + Math.cos(an) * L2, f.y + Math.sin(an) * L2); g.stroke(); }
      g.fillStyle = '#fff'; g.fillRect(f.x - 2, f.y - 2, 4, 4); g.restore();
    } else if (k === 'djump') {
      g.save(); g.globalAlpha = Math.max(0, 1 - f.t / .3); g.strokeStyle = '#efe6d6'; g.beginPath(); g.ellipse(f.x, f.y, 6 + f.t * 40, 2 + f.t * 6, 0, 0, Math.PI * 2); g.stroke(); g.restore();
    } else if (k === 'crit') {
      g.save(); g.globalAlpha = Math.max(0, 1 - f.t / .45); g.strokeStyle = '#ffffff'; g.lineWidth = 4;
      const L2 = f.h + 28; g.beginPath(); g.moveTo(f.x - L2 * .6, f.y - L2 * .5); g.lineTo(f.x + L2 * .6, f.y + L2 * .5); g.stroke();
      g.strokeStyle = '#c21d22'; g.lineWidth = 2; g.beginPath(); g.moveTo(f.x - L2 * .6, f.y - L2 * .5 + 3); g.lineTo(f.x + L2 * .6, f.y + L2 * .5 + 3); g.stroke(); g.restore();
    } else if (k === 'cut') {
      g.save(); g.globalAlpha = Math.max(0, 1 - f.t / .15); g.strokeStyle = '#fff'; g.lineWidth = 2; g.beginPath();
      g.moveTo(f.x - Math.cos(f.a) * 16, f.y - Math.sin(f.a) * 16); g.lineTo(f.x + Math.cos(f.a) * 16, f.y + Math.sin(f.a) * 16); g.stroke(); g.restore();
    } else if (k === 'thrust') {
      g.save(); g.globalAlpha = Math.max(0, 1 - f.t / .3); g.fillStyle = '#efe6d6'; g.fillRect(f.f > 0 ? f.x : f.x - 64, f.y, 64, 2); g.restore();
    } else if (k === 'wave') {
      R(f.x - 3, f.y - 12, 6, 12, 'rgba(239,230,214,.75)'); R(f.x - 7, f.y - 6, 14, 6, 'rgba(194,29,34,.65)');
    } else if (k === 'ring') {
      g.save(); g.globalAlpha = Math.max(0, 1 - f.t / .6); g.strokeStyle = f.c || '#ffe9a8'; g.lineWidth = 2;
      g.beginPath(); g.ellipse(f.x, f.y, f.r + f.t * 160, (f.r + f.t * 160) * .25, 0, 0, Math.PI * 2); g.stroke(); g.restore();
    } else if (k === 'hgsword') {
      const fall = Math.min(1, f.t / .42), sy = f.y - 250 + fall * 240;
      g.save(); g.globalAlpha = f.t > 1.3 ? Math.max(0, 1 - (f.t - 1.3) / .4) : 1;
      if (f.t < .42) { g.fillStyle = 'rgba(255,233,168,.25)'; g.fillRect(f.x - 10, cam.y, 20, Math.max(0, f.y - cam.y)); }
      g.fillStyle = '#f4efe6'; g.fillRect(f.x - 5, sy - 110, 10, 110);
      g.fillStyle = '#c9c0b2'; g.fillRect(f.x - 5, sy - 110, 2, 110);
      g.fillStyle = '#d9a646'; g.fillRect(f.x - 16, sy - 116, 32, 5); g.fillRect(f.x - 3, sy - 140, 6, 24); g.fillRect(f.x - 5, sy - 146, 10, 6);
      g.beginPath(); g.moveTo(f.x - 5, sy); g.lineTo(f.x, sy + 10); g.lineTo(f.x + 5, sy); g.fillStyle = '#f4efe6'; g.fill();
      g.restore();
    } else if (k === 'toxrain') {
      g.save(); g.globalAlpha = .7 * Math.max(0, 1 - f.t / 2.5);
      for (let i = 0; i < 40; i++) { const x = (i * 97 + f.t * 30) % W, y = cam.y + ((i * 53 + f.t * 220) % H); g.fillStyle = i % 2 ? '#6fbf4a' : '#9a1515'; g.fillRect(x, y, 1, 3); }
      g.restore();
    } else if (k === 'rain') {
      if (f.t < 3) for (let i = 0; i < 12; i++) { const x = f.x - 45 + ((i * 37 + f.t * 400) % 90), y = f.y - 110 + (i * 29 + f.t * 500) % 110; R(x, y, 1, 5, '#d6cdbd'); }
      g.save(); g.globalAlpha = .18; g.fillStyle = '#6fbf4a'; g.fillRect(f.x - 45, f.y - 6, 90, 6); g.restore();
    } else if (k === 'mark') {
      g.save(); g.globalAlpha = .5 + .5 * Math.sin(f.t * 30); g.strokeStyle = f.w ? '#ff5050' : '#ffe9a8'; g.lineWidth = f.w ? 2 : 1;
      g.beginPath(); g.ellipse(f.x, f.y - 1, f.w || 7, 2, 0, 0, Math.PI * 2); g.stroke(); g.restore();
    } else if (k === 'sigilpop') {
      g.save(); g.globalAlpha = Math.max(0, 1 - f.t / .8); drawSigil(f.x, f.y, 10 + f.t * 30); g.restore();
    }
  }
  // cột báo hiệu Furcas sắp bổ nhào từ trên trời
  if (boss && boss.type === 'furcas' && boss.st === 'hang' && !boss.dead) {
    g.save(); g.globalAlpha = .25 + .25 * Math.sin(S.t * 30); g.fillStyle = '#ff3030'; g.fillRect(boss.x - 12, cam.y, 24, L.h); g.restore();
    R(boss.x - 2, cam.y + 2, 4, 6, '#ff3030');
  }
}
function drawProj() {
  for (const b of proj) {
    if (b.k === 'arrow') { const a = Math.atan2(b.vy, b.vx); g.save(); g.translate(b.x, b.y); g.rotate(a); g.fillStyle = '#e8e0d4'; g.fillRect(-5, 0, 9, 1); g.fillStyle = '#fff'; g.fillRect(3, -1, 2, 3); g.fillStyle = 'rgba(255,255,255,.3)'; g.fillRect(-14, 0, 9, 1); g.restore(); }
    else if (b.k === 'giant') { const a = Math.atan2(b.vy, b.vx); g.save(); g.translate(b.x, b.y); g.rotate(a); g.fillStyle = '#f4efe6'; g.fillRect(-12, -2, 24, 4); g.fillStyle = '#d9a646'; g.fillRect(12, -5, 3, 10); g.restore(); }
    else if (b.k === 'wave') { const d = sgn(b.vx); g.save(); g.globalAlpha = .85; g.strokeStyle = '#ffe9a8'; g.lineWidth = 2; for (let i = 0; i < 3; i++) { g.beginPath(); g.arc(b.x - d * i * 5, b.y, 7 - i, d > 0 ? -1.2 : Math.PI - 1.2, d > 0 ? 1.2 : Math.PI + 1.2); g.stroke(); } g.restore(); }
    else if (b.k === 'orb') { R(b.x - 3, b.y - 3, 6, 6, '#e0b84a'); R(b.x - 1, b.y - 7, 2, 4, '#ffe9a8'); }
    else if (b.k === 'note') { R(b.x - 2, b.y - 2, 4, 3, '#ffe9a8'); R(b.x + 1, b.y - 7, 1, 6, '#e0b84a'); R(b.x + 1, b.y - 7, 3, 1, '#e0b84a'); }
    else if (b.k === 'trident') { const a = Math.atan2(b.vy, b.vx); g.save(); g.translate(b.x, b.y); g.rotate(a); g.fillStyle = '#3a3a3a'; g.fillRect(-12, 0, 14, 1); g.fillStyle = '#c5c5c5'; g.fillRect(2, -3, 1, 7); for (const d of [-3, 0, 3]) g.fillRect(2, d, 4, 1); g.restore(); }
    else if (b.k === 'shock') { R(b.x - 4, b.y - 8, 8, 8, 'rgba(232,200,168,.75)'); R(b.x - 6, b.y - 4, 12, 4, 'rgba(120,40,30,.8)'); }
  }
}
function skFrac() {
  const w = P.weapon; if (!skillAvail(w)) return 0;
  const t = S.tiers[w], mx = w === 'sword' ? (t === 4 ? 12 : 8) : w === 'bow' ? 10 : (t === 4 ? 25 : 20);
  return clamp(1 - Math.max(0, P.sk[w]) / mx, 0, 1);
}
// thanh dài có mũi nhọn ở cuối, viền vàng
function hudBar(x, y, w, h, frac, c, c2, back) {
  R(x - 1, y - 1, w + 3, h + 2, '#1a0b06'); R(x, y, w, h, back || '#2a0a0a');
  const fw = Math.round(w * clamp(frac, 0, 1));
  if (fw > 0) { R(x, y, fw, h, c); R(x, y, fw, 1, c2); }
  R(x - 1, y - 1, w + 2, 1, '#a8743c'); R(x - 1, y + h, w + 2, 1, '#6a4420');
  g.fillStyle = '#c99258'; g.beginPath(); g.moveTo(x + w + 1, y - 2); g.lineTo(x + w + 5, y + h / 2); g.lineTo(x + w + 1, y + h + 2); g.fill();
}
function drawPortrait(cx, cy) {
  // khung tròn viền vàng có gai, bên trong là mặt Solomon
  g.fillStyle = '#c99258';
  for (let i = 0; i < 8; i++) { const a = i / 8 * Math.PI * 2 + Math.PI / 8; g.beginPath(); g.moveTo(cx + Math.cos(a - .18) * 12, cy + Math.sin(a - .18) * 12); g.lineTo(cx + Math.cos(a) * 15.5, cy + Math.sin(a) * 15.5); g.lineTo(cx + Math.cos(a + .18) * 12, cy + Math.sin(a + .18) * 12); g.fill(); }
  g.beginPath(); g.arc(cx, cy, 12.5, 0, Math.PI * 2); g.fill();
  g.fillStyle = '#5a3818'; g.beginPath(); g.arc(cx, cy, 11, 0, Math.PI * 2); g.fill();
  const gr = g.createRadialGradient(cx, cy - 2, 1, cx, cy, 10); gr.addColorStop(0, '#5a1414'); gr.addColorStop(1, '#14090a');
  g.fillStyle = gr; g.beginPath(); g.arc(cx, cy, 10, 0, Math.PI * 2); g.fill();
  g.save(); g.beginPath(); g.arc(cx, cy, 10, 0, Math.PI * 2); g.clip();
  R(cx - 4, cy - 3, 8, 9, SK); R(cx - 4, cy + 3, 8, 3, SK2); R(cx - 6, cy + 6, 12, 5, SK);
  R(cx - 5, cy - 7, 10, 4, HR); R(cx - 6, cy - 5, 2, 6, HR); R(cx + 4, cy - 5, 2, 6, HR);
  for (const [dx, dy] of [[-5, -8], [-2, -8], [1, -8], [4, -7], [-6, -6], [5, -5]]) R(cx + dx, cy + dy, 1, 1, HR2);
  R(cx - 3, cy - 1, 6, 1, '#ffffff'); g.globalAlpha = .35; R(cx - 4, cy - 2, 8, 3, '#ffffff'); g.globalAlpha = 1;
  if (P.burned > 0) { R(cx - 2, cy, 1, 3, '#0a0204'); R(cx + 2, cy, 1, 4, '#0a0204'); }
  if (P.hurtT > 0) { g.globalAlpha = .5; g.fillStyle = '#c21d22'; g.fillRect(cx - 10, cy - 10, 20, 20); g.globalAlpha = 1; }
  g.restore();
  g.strokeStyle = '#ffffff'; g.lineWidth = 1; g.beginPath(); g.ellipse(cx, cy - 10, 5, 1.5, 0, 0, Math.PI * 2); g.stroke();
  // cấp độ dưới khung
  R(cx - 8, cy + 11, 16, 7, '#1a0b06'); R(cx - 8, cy + 11, 16, 1, '#c99258');
  g.fillStyle = '#f0d9a8'; g.font = 'bold 6px sans-serif'; g.textAlign = 'center'; g.textBaseline = 'top'; g.fillText(S.lv, cx, cy + 12);
}
function drawHUD() {
  const mb = maxBars(), x0 = 32, bw = Math.min(150, mb * 9);
  drawPortrait(17, 16);
  // máu: phần tím là máu đã đốt cho Sách cấm, có vạch ngăn mỗi 100 máu
  hudBar(x0, 8, bw, 5, (P.hp + P.burned) / P.maxHp, '#5b2a6e', '#8a4aa0');
  R(x0, 8, Math.round(bw * clamp(P.hp / P.maxHp, 0, 1)), 5, '#c42020'); R(x0, 8, Math.round(bw * clamp(P.hp / P.maxHp, 0, 1)), 1, '#ff6a5a');
  for (let i = 1; i < mb; i++) R(x0 + Math.round(bw * i / mb), 8, 1, 5, 'rgba(20,4,4,.55)');
  if (P.shieldT > 0) R(x0, 7, Math.round(bw * clamp(P.shieldHp / (.5 * P.maxHp), 0, 1)), 1, '#ffb0b0');
  // kỹ năng: thanh xanh đầy khi kỹ năng sẵn sàng, xám khi bậc này chưa có kỹ năng
  const av = skillAvail(P.weapon), sf = skFrac();
  hudBar(x0, 16, Math.round(bw * .62), 3, sf, sf >= 1 ? '#4a8ae0' : '#2a5a9a', '#9ac8ff', av ? '#0c1626' : '#1a1a1a');
  // bình máu
  for (let i = 0; i < 3; i++) {
    const fx0 = x0 + 2 + i * 8, full = i < P.flasks && !S.noHeal;
    R(fx0 + 1, 22, 2, 2, '#c99258');
    g.fillStyle = full ? '#d02020' : '#2a1414'; g.beginPath(); g.arc(fx0 + 2, 27, 3, 0, Math.PI * 2); g.fill();
    if (full) R(fx0 + 1, 25, 1, 1, '#ff9a8a');
  }
  // vũ khí
  ['sword', 'bow', 'hg'].forEach((w, i) => {
    const x = x0 + 28 + i * 15, y = 21, on = P.weapon === w;
    R(x, y, 13, 10, on ? '#4a1410' : 'rgba(20,6,6,.75)'); R(x, y, 13, 1, on ? '#e3a873' : '#5a3a20'); R(x, y + 9, 13, 1, TC[S.tiers[w]]);
    if (w === 'sword') { for (let k = 0; k < 7; k++) R(x + 3 + k, y + 7 - k, 1, 1, '#d6cdbd'); R(x + 3, y + 6, 2, 1, '#7a5432'); }
    if (w === 'bow') { for (let k = -3; k <= 3; k++) R(x + 4 + Math.round(3 - Math.abs(k) * .7), y + 4 + k, 1, 1, '#9a6a3a'); R(x + 4, y + 1, 1, 7, '#d6cdbd'); }
    if (w === 'hg') { R(x + 6, y + 1, 1, 7, '#f4efe6'); R(x + 4, y + 2, 5, 1, '#d9a646'); }
    if (w === 'hg' && P.hgCd > 0) { g.save(); g.globalAlpha = .7; R(x, y, 13, Math.ceil(9 * P.hgCd / (S.tiers.hg === 4 ? 10 : 15)), '#000'); g.restore(); }
  });
  // tro linh hồn: khung vàng giữa phía trên
  const tx = W / 2 - 22;
  R(tx, 4, 44, 10, '#1a0b06'); R(tx, 4, 44, 1, '#c99258'); R(tx, 13, 44, 1, '#6a4420'); R(tx - 1, 5, 1, 8, '#c99258'); R(tx + 44, 5, 1, 8, '#c99258');
  g.fillStyle = '#c99258'; g.beginPath(); g.moveTo(tx - 4, 9); g.lineTo(tx, 5); g.lineTo(tx, 13); g.fill(); g.beginPath(); g.moveTo(tx + 48, 9); g.lineTo(tx + 44, 5); g.lineTo(tx + 44, 13); g.fill();
  g.fillStyle = '#f0d9a8'; g.font = 'bold 7px sans-serif'; g.textAlign = 'center'; g.textBaseline = 'top'; g.fillText(S.ash, W / 2, 5.5);
  if (S.dmgMul > 1) { g.fillStyle = '#ff7b5a'; g.font = '6px sans-serif'; g.textAlign = 'left'; g.fillText('Chĩa Tàn Nhẫn', x0 + 75, 22); }
  // thanh boss ở cạnh dưới màn hình
  if (boss && !boss.dead && E.includes(boss)) {
    const bx = 70, by = H - 12, bwid = 200;
    g.textAlign = 'center'; g.textBaseline = 'bottom'; g.font = 'bold 7px sans-serif';
    if (boss.type === 'paimon') {
      const bar = boss.maxHp / 200, left = Math.ceil(boss.hp / bar), ph = boss.phase;
      const lo = (4 - ph) * 50 * bar, frac = (boss.hp - lo) / (50 * bar);
      hudBar(bx, by, bwid, 4, frac, '#d9a646', '#ffe9a8');
      for (let i = 1; i < 50; i++) R(bx + i * 4, by, 1, 4, 'rgba(20,4,4,.5)');
      g.fillStyle = '#000'; g.fillText(`PAIMON · GĐ ${ph}/4 · ${left}/200 quân đoàn`, bx + bwid / 2 + 1, by - 1);
      g.fillStyle = '#f0d9a8'; g.fillText(`PAIMON · GĐ ${ph}/4 · ${left}/200 quân đoàn`, bx + bwid / 2, by - 2);
      const imm = Object.keys(boss.immune).filter(k => boss.immune[k] > 0);
      if (imm.length) { g.fillStyle = '#c9c9c9'; g.textBaseline = 'top'; g.fillText('Miễn: ' + imm.map(k => WN[k]).join(', '), bx + bwid / 2, by + 6); }
    } else {
      hudBar(bx, by, bwid, 4, boss.hp / boss.maxHp, boss.rage ? '#e86a5a' : '#c42020', '#ff9a8a');
      for (let i = 1; i < boss.bars; i++) R(bx + Math.round(bwid * i / boss.bars), by, 1, 4, 'rgba(20,4,4,.55)');
      g.fillStyle = '#000'; g.fillText('FURCAS · Tàn nhẫn', bx + bwid / 2 + 1, by - 1);
      g.fillStyle = '#f0d9a8'; g.fillText('FURCAS · Tàn nhẫn', bx + bwid / 2, by - 2);
    }
  }
  // tiến độ leo: cạnh trái
  if (L.kind === 'climb') {
    const x = 3, y0 = 50, hh = 110;
    R(x, y0, 2, hh, 'rgba(20,4,4,.7)');
    for (const c of L.cps) R(x - 1, y0 + hh * c.y / L.h, 4, 1, c.lit ? '#ffe9a8' : '#7a4a3a');
    R(x - 2, y0, 6, 2, '#c21d22');
    R(x - 1, y0 + hh * P.y / L.h - 1, 4, 3, '#ffffff');
  }
}
function glow(x, y, r, c) { const gr = g.createRadialGradient(x, y, 0, x, y, r); gr.addColorStop(0, c); gr.addColorStop(1, 'rgba(0,0,0,0)'); g.fillStyle = gr; g.fillRect(x - r, y - r, r * 2, r * 2); }
function render() {
  g.save();
  const sx = (S.shake > 0 ? Math.round(rnd(-S.shake, S.shake)) : 0) + Math.round(S.punchX), sy = (S.shake > 0 ? Math.round(rnd(-S.shake, S.shake) * .6) : 0) + Math.round(S.punchY);
  const live = S.stage && L && P;
  if (bg && live) {
    g.drawImage(bg.far, 0, -Math.round(cam.y * .15));
    g.drawImage(bg.mid, Math.round(sx * .5), -Math.round(cam.y * .45));
  } else { g.fillStyle = '#2a0708'; g.fillRect(0, 0, W, H); }
  if (live) {
    g.translate(sx - Math.round(cam.x), sy - Math.round(cam.y));
    g.drawImage(L.tiles, 0, 0);
    drawLevelDyn();
    if (S.kneel) drawFurcas({ x: S.kneel.x, y: S.kneel.y, face: -1, st: '', flash: 0 }, true);
    for (const e of E) {
      if (e.dead || !nearCam(e.x, e.y, 60)) continue;
      g.save();
      if (e.stun > 0 && !e.boss) g.translate(Math.round(rnd(-1, 1)), 0);
      if (e.stagger > 0) g.translate(-e.face * 2, 0);
      if (e.type === 'furcas') drawFurcas(e); else if (e.type === 'paimon') drawPaimon(e); else if (e.type === 'wisp') drawWisp(e); else drawImp(e);
      if (e.dots.bleed > 0) R(e.x + 3, e.y - e.h * .6 + (S.t * 20 % 6), 1, 2, '#c21d22');
      if (e.dots.poison > 0) R(e.x - 4, e.y - e.h - 2 - (S.t * 10 % 5), 1, 1, '#8fe06a');
      if (!e.boss && e.hp < e.maxHp) { R(e.x - 6, e.y - e.h - 5, 12, 1, '#200607'); R(e.x - 6, e.y - e.h - 5, Math.ceil(12 * e.hp / e.maxHp), 1, '#c21d22'); }
      g.restore();
    }
    for (const a of A) {
      if (a.gone) continue;
      g.save(); g.globalAlpha = a.spawnT > 0 ? Math.max(0, 1 - a.spawnT * 2) : .9;
      if (a.type === 'shadeF') drawFurcas({ x: a.x, y: a.y, face: a.face, st: 'walk', flash: 0 }, false, true); else drawImp({ ...a, type: 'shadeI', onGround: true }, true);
      g.restore();
      R(a.x - 6, a.y - a.h - 5, 12, 1, '#200607'); R(a.x - 6, a.y - a.h - 5, Math.ceil(12 * clamp(a.hp / a.maxHp, 0, 1)), 1, '#b070ff');
    }
    for (const q of pets) drawPet(q);
    drawPlayer();
    drawProj();
    drawFx();
    for (const q of parts) R(q.x, q.y, q.s, q.s, q.c);
    // ánh sáng cộng
    g.globalCompositeOperation = 'lighter';
    glow(P.x, P.y - 24, 34, 'rgba(255,240,220,.16)');
    for (const c of L.cps) if (c.lit && nearCam(c.x, c.y, 40)) glow(c.x, c.y - 16, 30 + Math.sin(S.t * 9) * 2, 'rgba(255,210,120,.22)');
    if (L.exit && nearCam(L.exit.x, L.exit.y, 60)) glow(L.exit.x, L.exit.y - 16, 46, 'rgba(255,40,30,.25)');
    if (boss && !boss.dead && boss.type === 'paimon') glow(boss.x, boss.y - 30, 60, boss.phase >= 3 ? 'rgba(255,90,40,.2)' : 'rgba(255,210,120,.18)');
    for (const f of S.fires) if (f.t >= f.warn) glow((f.tier.x0 + f.tier.x1) / 2, f.tier.y - 6, (f.tier.x1 - f.tier.x0) * .6, 'rgba(255,120,40,.2)');
    g.globalCompositeOperation = 'source-over';
    g.textAlign = 'center'; g.textBaseline = 'alphabetic';
    for (const s of texts) {
      g.font = s.big ? 'bold 10px sans-serif' : '7px sans-serif';
      g.fillStyle = '#000'; g.fillText(s.s, Math.round(s.x) + 1, Math.round(s.y) + 1);
      g.fillStyle = s.c; g.fillText(s.s, Math.round(s.x), Math.round(s.y));
    }
    if (boss && boss.st === 'ult' && !boss.dead) { g.strokeStyle = '#fff'; g.lineWidth = 2; g.beginPath(); g.arc(P.x, P.y - 14, 6 + boss.t * 18, 0, Math.PI * 2); g.stroke(); }
  }
  g.restore();
  if (live) {
    const px = P.x - cam.x, py = P.y - 16 - cam.y;
    const v = g.createRadialGradient(px, py, 60, px, py, 280); v.addColorStop(0, 'rgba(0,0,0,0)'); v.addColorStop(1, 'rgba(12,0,2,.55)');
    g.fillStyle = v; g.fillRect(0, 0, W, H);
    for (const m of embers) { const y = ((m.y - cam.y * .3 * m.s) % H + H) % H; g.globalAlpha = .35 * m.s; R(m.x, y, 1, 1, m.s > .7 ? '#ffb070' : '#ff5a3a'); }
    g.globalAlpha = 1;
  }
  if (boss && boss.st === 'ult' && !boss.dead) { g.fillStyle = `rgba(255,233,168,${.08 + .25 * (1 - boss.t / 2.4)})`; g.fillRect(0, 0, W, H); }
  if (S.hurtFlash > 0) { const v = g.createRadialGradient(W / 2, H / 2, 70, W / 2, H / 2, 230); v.addColorStop(0, 'rgba(0,0,0,0)'); v.addColorStop(1, `rgba(200,0,0,${Math.min(.6, S.hurtFlash)})`); g.fillStyle = v; g.fillRect(0, 0, W, H); }
  if (S.reveal > 0) { g.fillStyle = `rgba(0,0,0,${clamp(S.reveal / 2.2, 0, 1) * .8})`; g.fillRect(0, 0, W, H); }
  if (S.flash > 0) { g.fillStyle = `rgba(255,250,240,${Math.min(1, S.flash)})`; g.fillRect(0, 0, W, H); }
  if (S.scene === 'seal') {
    const t = S.sigilT, s = t < .5 ? 3 - t * 4 : 1;
    g.save(); g.globalAlpha = Math.min(1, t * 3); g.fillStyle = 'rgba(10,0,0,.55)'; g.fillRect(0, 0, W, H);
    drawSigil(W / 2, H / 2 - 6, 46 * s); g.restore();
    if (t > .6) { g.fillStyle = '#efe6d6'; g.font = 'bold 11px sans-serif'; g.textAlign = 'center'; g.fillText('Furcas đã bị phong ấn vào Sách cấm', W / 2, H / 2 + 56); }
  }
  if (live) drawHUD();
  if (!S.stage) { g.save(); g.globalAlpha = .9; drawHalo(W / 2, 70, 1); g.restore(); }
}
