'use strict';
// ================= ĐỊA HÌNH VÀ VẬT LÝ =================
function buildLevel(kind) {
  const rows = MAPS[kind].map(s => s.split(''));
  const lv = { kind, g: rows, rows: rows.length, cols: rows[0].length, spawns: [], cps: [], pads: [], crumbs: [], crumbAt: {}, exit: null, start: null, cp: null };
  lv.w = lv.cols * TS; lv.h = lv.rows * TS;
  let grp = 0;
  for (let cy = 0; cy < lv.rows; cy++) {
    if (rows[cy].length !== lv.cols) console.error('Hàng bản đồ sai độ dài', kind, cy);
    for (let cx = 0; cx < lv.cols; cx++) {
      const ch = rows[cy][cx], x = cx * TS + 8, y = (cy + 1) * TS;
      if (ch === 'P') { lv.start = { x, y }; rows[cy][cx] = '.'; }
      else if (ch === 'i' || ch === 'b' || ch === 'w') { lv.spawns.push({ type: { i: 'imp', b: 'brute', w: 'wisp' }[ch], x, y }); rows[cy][cx] = '.'; }
      else if (ch === 'K') { lv.cps.push({ x, y, lit: false }); rows[cy][cx] = '.'; }
      else if (ch === 'X') { lv.exit = { x, y }; rows[cy][cx] = '.'; }
      else if (ch === 'B') { lv.pads.push({ x, y, sq: 0 }); rows[cy][cx] = '.'; }
      else if (ch === 'C') {
        if (rows[cy][cx - 1] !== 'C') grp++;
        const c = { cx, cy, st: 0, t: 0, rt: 0, grp }; lv.crumbs.push(c); lv.crumbAt[cy * lv.cols + cx] = c;
      }
    }
  }
  lv.mps = (MPS[kind] || []).map(m => ({ ...m, x: m.x0, y: m.y0, dx: 0, dy: 0, t: 0 }));
  lv.saws = (SAWS[kind] || []).map(s => ({ ...s, x: s.cx, y: s.cy, t: s.ph || 0, rot: 0 }));
  L = lv;
  // các tầng bục (dùng cho Paimon: quân đoàn, lửa)
  lv.tiers = [];
  for (let cy = 1; cy < lv.rows; cy++) {
    let st = -1;
    for (let cx = 1; cx <= lv.cols - 1; cx++) {
      const ok = cx < lv.cols - 1 && (tileAt(cx, cy) === '#' || tileAt(cx, cy) === '=') && tileAt(cx, cy - 1) !== '#';
      if (ok && st < 0) st = cx;
      if (!ok && st >= 0) { lv.tiers.push({ y: cy * TS, x0: st * TS, x1: cx * TS }); st = -1; }
    }
  }
  lv.tiles = renderTiles(lv);
  return lv;
}
function tileAt(cx, cy) {
  if (cx < 0 || cx >= L.cols) return '#';
  if (cy < 0) return '.';
  if (cy >= L.rows) return '#';
  return L.g[cy][cx];
}
function isOneway(cx, cy) {
  const ch = tileAt(cx, cy);
  if (ch === '=') return true;
  if (ch === 'C') { const c = L.crumbAt[cy * L.cols + cx]; return !!c && c.st < 2; }
  return false;
}
const solidPx = (x, y) => tileAt(Math.floor(x / TS), Math.floor(y / TS)) === '#';
function groundAt(x, y) {
  const cx = Math.floor(x / TS), cy = Math.floor(y / TS);
  if (tileAt(cx, cy) === '#' || isOneway(cx, cy)) return true;
  for (const m of L.mps) if (x > m.x && x < m.x + m.w && Math.abs(y - m.y) < 6) return true;
  return false;
}
function surfaceBelow(x, y) {
  const cx = Math.floor(x / TS);
  for (let cy = Math.max(0, Math.floor(y / TS)); cy < L.rows; cy++) if (tileAt(cx, cy) === '#' || isOneway(cx, cy)) return cy * TS;
  return L.h;
}
function tierUnder(x, y) {
  let best = null, bd = 1e9;
  for (const t of L.tiers) { if (x < t.x0 - 6 || x > t.x1 + 6) continue; const d = t.y - y; if (d >= -4 && d < bd) { bd = d; best = t; } }
  return best;
}
// o: x giữa, y là chân; w, h, vx, vy
function moveBody(o, dt) {
  if (o.plat) { o.x += o.plat.dx; o.y += o.plat.dy; }
  const hw = o.w / 2;
  o.wall = 0; o.crumb = null;
  let nx = o.x + o.vx * dt;
  const t0 = Math.floor((o.y - o.h + 1) / TS), t1 = Math.floor((o.y - 1) / TS);
  if (nx !== o.x) {
    const dir = nx > o.x ? 1 : -1, cx = Math.floor((dir > 0 ? nx + hw : nx - hw) / TS);
    for (let ty = t0; ty <= t1; ty++) if (tileAt(cx, ty) === '#') { nx = dir > 0 ? cx * TS - hw - .01 : (cx + 1) * TS + hw + .01; o.wall = dir; o.vx = 0; break; }
  }
  o.x = nx;
  const oy = o.y; let ny = o.y + o.vy * dt;
  const l = Math.floor((o.x - hw + 1) / TS), r = Math.floor((o.x + hw - 1) / TS);
  o.onGround = false; o.plat = null; o.onOneway = false;
  if (o.vy >= 0) {
    let landed = false;
    for (let ty = Math.floor(oy / TS); ty <= Math.floor(ny / TS) && !landed; ty++) {
      const surf = ty * TS; if (surf < oy - .01) continue;
      for (let cx = l; cx <= r; cx++) {
        const ch = tileAt(cx, ty);
        if (ch === '#' || (!(o.drop > 0) && isOneway(cx, ty))) {
          ny = surf; o.vy = 0; o.onGround = true; o.onOneway = ch !== '#'; landed = true;
          if (ch === 'C') o.crumb = L.crumbAt[ty * L.cols + cx];
          break;
        }
      }
    }
    if (!landed && !(o.drop > 0)) for (const m of L.mps) {
      if (o.x + hw > m.x && o.x - hw < m.x + m.w && oy <= m.y + .5 && ny >= m.y) { ny = m.y; o.vy = 0; o.onGround = true; o.plat = m; o.onOneway = true; break; }
    }
  } else {
    const ty = Math.floor((ny - o.h) / TS);
    for (let cx = l; cx <= r; cx++) if (tileAt(cx, ty) === '#') { ny = (ty + 1) * TS + o.h; o.vy = 0; break; }
  }
  o.y = ny;
  o.x = clamp(o.x, hw + 1, L.w - hw - 1);
}
function wallSide(o) {
  const hw = o.w / 2, ys = [o.y - 6, o.y - o.h + 6];
  for (const d of [1, -1]) { const cx = Math.floor((o.x + d * (hw + 1.5)) / TS); if (ys.every(y => tileAt(cx, Math.floor(y / TS)) === '#')) return d; }
  return 0;
}
function spikeHit(o) {
  const hw = o.w / 2 - 1, l = Math.floor((o.x - hw) / TS), r = Math.floor((o.x + hw) / TS);
  for (let ty = Math.floor((o.y - o.h) / TS); ty <= Math.floor(o.y / TS); ty++) for (let cx = l; cx <= r; cx++)
    if (tileAt(cx, ty) === '^' && o.y > ty * TS + 8 && o.y - o.h < ty * TS + 16) return true;
  return false;
}
function nearSpike(x, y) {
  const cx = Math.floor(x / TS), cy = Math.floor((y - 1) / TS);
  for (let dx = -2; dx <= 2; dx++) for (let dy = 0; dy <= 1; dy++) if (tileAt(cx + dx, cy + dy) === '^') return true;
  return false;
}
const nearCam = (x, y, m) => y > cam.y - m && y < cam.y + H + m && x > cam.x - m && x < cam.x + W + m;
function updateLevel(dt) {
  for (const m of L.mps) { m.t += dt; const k = (1 - Math.cos(m.t / m.per * Math.PI * 2)) / 2; const nx = m.x0 + (m.x1 - m.x0) * k, ny = m.y0 + (m.y1 - m.y0) * k; m.dx = nx - m.x; m.dy = ny - m.y; m.x = nx; m.y = ny; }
  for (const s of L.saws) { s.t += dt * s.sp; s.x = s.cx + Math.sin(s.t) * s.ax; s.y = s.cy + Math.sin(s.t) * s.ay; s.rot += dt * 14; }
  for (const c of L.crumbs) {
    if (c.st === 1) { c.t -= dt; if (c.t <= 0) { c.st = 2; c.rt = 3; for (let i = 0; i < 6; i++) parts.push({ x: c.cx * TS + rnd(0, 16), y: c.cy * TS + 2, vx: rnd(-20, 20), vy: rnd(-20, 30), life: .9, c: '#cbb9a0', s: 2, g: 500 }); sfx('land'); } }
    else if (c.st === 2) { c.rt -= dt; if (c.rt <= 0) c.st = 0; }
  }
  for (const p of L.pads) p.sq = Math.max(0, p.sq - dt * 4);
  for (const f of S.fires) {
    f.t += dt;
    if (f.t > f.warn && f.t < f.warn + f.dur) {
      if (!f.lit) { f.lit = true; sfx('fire'); shake(3); }
      f.tick -= dt;
      const tr = f.tier;
      if (P && !P.dead && P.x > tr.x0 - 3 && P.x < tr.x1 + 3 && P.y > tr.y - 14 && P.y < tr.y + 2 && f.tick <= 0) { f.tick = .45; hurtPlayer(55, false, { x: P.x, deb: {} }); }
      if (Math.random() < .5) parts.push({ x: rnd(tr.x0, tr.x1), y: tr.y - 2, vx: rnd(-8, 8), vy: rnd(-70, -30), life: .5, c: Math.random() < .5 ? '#ffd27a' : '#ff7a2a', s: 1, g: -30 });
    }
  }
  S.fires = S.fires.filter(f => f.t < f.warn + f.dur);
}
function updateCam(dt) {
  const look = P.vy > 250 ? 50 : 0;
  const ty = clamp(P.y - H * .6 + look, 0, L.h - H);
  cam.y += (ty - cam.y) * Math.min(1, dt * 7);
  cam.x = 0;
}

// ================= VÒNG CHƠI =================
function startStage(st, res) {
  if (st === 'r1' || st === 'r2') st = 'climb';
  hidePanel(); $('dlg').classList.add('hidden');
  const carry = P && !P.dead && (st === 'boss' || st === 'furcas2');
  const oldHp = carry ? P.hp + P.burned : null, oldFl = carry ? P.flasks : 3;
  P = newPlayer();
  if (carry) { P.hp = Math.min(P.maxHp, oldHp); P.flasks = oldFl; }
  if (res && res.flasks != null) P.flasks = res.flasks;
  if (res) P.hp = clamp(res.hp + (res.burned || 0), 1, P.maxHp);
  S.stage = st; S.scene = 'play'; S.timers = []; S.reveal = 0; S.kneel = null; S.flash = 0; S.fires = [];
  E = []; A = []; proj = []; fx = []; parts = []; texts = []; boss = null; room = { allyIdle: 0 };
  const kind = st === 'climb' ? 'climb' : st === 'paimon' ? 'paimon' : 'furcas';
  buildLevel(kind);
  bg = makeBG(kind);
  if (st === 'climb') {
    let sp = L.start;
    if (res && res.cp != null && L.cps[res.cp]) { sp = L.cps[res.cp]; for (let i = 0; i <= res.cp; i++) L.cps[i].lit = true; L.cp = res.cp; }
    P.x = sp.x; P.y = sp.y; P.safe = { x: sp.x, y: sp.y };
    for (const s of L.spawns) if (s.y <= sp.y + 8) E.push(mkFoe(s.type, s.x, s.y));
    banner('Tầng 1 · Đường leo', res && res.cp != null ? 'Ngọn đèn xương vẫn còn cháy.' : 'Leo lên. Tiếng vó ngựa vọng xuống từ trên đỉnh...');
  } else if (st === 'boss' || st === 'furcas2') {
    P.x = 48; P.y = 208; P.safe = { x: 48, y: 208 };
    const mul = st === 'furcas2' ? 1.5 : 1; room.mul = mul;
    S.reveal = st === 'boss' && !res ? 2.2 : .01;
    S.timers.push({ t: S.reveal, fn: () => {
      boss = mkFoe('furcas', 290, -40, mul); boss.st = 'enter'; boss.gy = 208; boss.vy = 0; boss.cd = 1.2;
      if (res && res.bossHp) boss.hp = Math.min(boss.maxHp, res.bossHp);
      E.push(boss); sfx('horn');
      banner(st === 'furcas2' ? 'Furcas nổi giận' : 'Furcas', 'Hiệp sĩ · Tội lỗi: Tàn nhẫn', 3);
    } });
  } else if (st === 'paimon') {
    P.x = 40; P.y = 368; P.safe = { x: 40, y: 368 };
    const est = SW_DPS[S.tiers.sword] + HG_DPS[S.tiers.hg];
    const hp = Math.round(est * lvMul() * 75 / 200) * 200;
    boss = mkFoe('paimon', 300, -60); boss.hp = boss.maxHp = hp; boss.dmg = 100;
    Object.assign(boss, { phase: 1, st: 'idle', atkCd: 2.2, ultT: 8, log: [], adT: 0, immune: { sword: 0, bow: 0, book: 0 }, ax: 288, ay: 280, moveT: 3, bob: 0, last: null });
    if (res && res.bossHp) { boss.hp = Math.min(boss.maxHp, res.bossHp); boss.phase = phaseOf(boss); }
    E.push(boss);
    banner('Paimon', 'Tầng 72 · Vua · Tội lỗi: Kiêu ngạo', 3.2);
    toast('Paimon học được vũ khí bạn dùng quá nhiều. Hãy luân phiên vũ khí và leo bục để né.', 4.5);
    sfx('horn');
  }
  pets = [];
  if (S.tiers.bow >= 2) pets.push({ big: false, x: P.x, y: P.y - 34, t: 0 });
  if (S.tiers.bow >= 4) pets.push({ big: true, x: P.x, y: P.y - 44, t: .3 });
  cam.x = 0; cam.y = clamp(P.y - H * .62, 0, L.h - H);
  S.fightStart = { st, hp: P.hp, ash: S.ash, cp: L.cp, flasks: P.flasks };
  updateButtons(); updateFlaskUI(); save();
  if (!S.tutorial && st === 'climb') { S.scene = 'tut'; setCtl(false); helpPanel('tut-ok'); } else setCtl(true);
}
function resume() {
  const r = S.run; if (!r) return;
  if (r.stage === 'dialogue') { startStage('boss', { hp: r.hp, burned: 0 }); E = []; S.timers = []; boss = null; S.reveal = 0; S.kneel = { x: 290, y: 208 }; startDialogue(); return; }
  if (r.stage === 'result') { startStage('boss', { hp: r.hp, burned: 0 }); E = []; S.timers = []; boss = null; S.reveal = 0; resultPanel(); return; }
  startStage(r.stage, r);
}
function retry() {
  const f = S.fightStart; if (!f) return menu();
  S.ash = f.ash;
  P = null; startStage(f.st, { hp: f.hp, burned: 0, cp: f.cp, flasks: f.flasks != null ? f.flasks : 3 });
}
function fightActive() { return E.some(e => !e.dead && (e.boss || nearCam(e.x, e.y, 30))) && S.scene === 'play'; }
function endFight() {
  for (const a of A) { puff(a.x, a.y - a.h / 2, '#3a1a4a', 14); a.gone = true; }
  A = [];
  if (P.burned > 0) { P.hp = Math.min(P.maxHp, P.hp + P.burned); P.burned = 0; toast('Máu đã đốt được trả lại.'); }
  P.summons = 0;
  save();
}
function roomLogic(dt) {
  if (S.stage !== 'climb' || S.scene !== 'play') return;
  if ((A.length || P.burned > 0) && !E.some(e => !e.dead && Math.hypot(e.x - P.x, e.y - P.y) < 220)) {
    room.allyIdle += dt; if (room.allyIdle > 3) { room.allyIdle = 0; endFight(); }
  } else room.allyIdle = 0;
}
