'use strict';
// ================= KẺ ĐỊCH =================
const FOE = {
  imp: { hp: 600, w: 10, h: 13, spd: 46, dmg: 40, atk: 1.5, range: 13, ash: 4 },
  brute: { hp: 1600, w: 16, h: 21, spd: 28, dmg: 70, atk: 2.1, range: 18, ash: 10 },
  wisp: { hp: 420, w: 12, h: 11, spd: 60, dmg: 50, atk: 0, range: 0, ash: 5, fly: true },
  legion: { hp: 700, w: 10, h: 16, spd: 34, dmg: 60, atk: 1.5, range: 20, ash: 0 },
  furcas: { hp: 14000, w: 30, h: 34, spd: 52, dmg: 90, atk: 0, range: 0, ash: 60, boss: true, bars: 20 },
  paimon: { hp: 30000, w: 34, h: 46, spd: 22, dmg: 100, atk: 0, range: 0, ash: 0, boss: true, bars: 200, fly: true }
};
function mkFoe(type, x, y, mul) {
  const b = FOE[type]; mul = mul || 1;
  return { type, x, y, vx: 0, vy: 0, mvx: 0, mvy: 0, face: -1, hp: b.hp * mul, maxHp: b.hp * mul, w: b.w, h: b.h, spd: b.spd, dmg: b.dmg * mul,
    atkInt: b.atk, range: b.range, ash: b.ash, boss: !!b.boss, bars: b.bars || 0, fly: !!b.fly, mul, atkT: rnd(.5, 1.5), st: 'walk', t: 0, cd: 1,
    sumT: 12, flash: 0, stun: 0, stagger: 0, kb: 0, jcd: 0, pdir: Math.random() < .5 ? -1 : 1, onGround: false, wall: 0, plat: null, drop: 0,
    deb: {}, dots: { bleed: 0, poison: 0, bleedD: 0, poisonD: 0, acc: 0, accT: 0 }, dead: false, gone: false, team: 'foe', hitSet: new Set() };
}
function mkAlly(x, y) {
  const fur = S.captured;
  const phase = boss && boss.type === 'paimon' ? PH_MUL[boss.phase] : 1;
  const hp = (fur ? 1800 : 900) * phase;
  return { type: fur ? 'shadeF' : 'shadeI', x, y, face: 1, hp, maxHp: hp, w: fur ? 20 : 10, h: fur ? 26 : 13,
    spd: fur ? 90 : 80, dmg: (fur ? 70 : 35) * (SW_DPS[S.tiers.sword] / 242), range: fur ? 22 : 13, atkT: rnd(.2, .8), atkInt: fur ? 1.1 : 1,
    flash: 0, team: 'ally', gone: false, spawnT: .5 };
}
function nearestFoe(x, y, maxd) {
  let best = null, bd = maxd || 1e9;
  for (const e of E) { if (e.dead) continue; const d = Math.hypot(e.x - x, (e.y - e.h / 2) - y); if (d < bd) { bd = d; best = e; } }
  return best;
}
function pickTarget(e) {
  let best = null, bd = 1e9;
  for (const a of A) { if (a.gone) continue; const d = Math.hypot(a.x - e.x, a.y - e.y); if (d < bd) { bd = d; best = a; } }
  return best || P;
}
function hurt(tgt, amt, src, lethal) {
  if (src && src.deb && src.deb.suyyeu > 0) amt *= .8;
  if (src && src.deb && src.deb.mulua > 0 && Math.random() < .25) { floatText(tgt.x, tgt.y - 30, 'Trượt', '#aaa'); return; }
  if (tgt === P) hurtPlayer(amt, lethal, src);
  else { tgt.hp -= amt; tgt.flash = .1; floatText(tgt.x, tgt.y - tgt.h - 4, Math.round(amt), '#d9a0ff');
    if (tgt.hp <= 0) { tgt.gone = true; puff(tgt.x, tgt.y - tgt.h / 2, '#2a0f3a', 16); } }
}
function hurtPlayer(amt, lethal, src) {
  const p = P; if (p.dead) return;
  if (p.inv > 0 || p.dodgeT > 0 || p.castT > 0) { if (lethal) { floatText(p.x, p.y - 34, 'Né được!', '#fff', 1.5); } return; }
  if (!lethal) { const g2 = guardHit(src); if (!g2) return; amt *= g2; }
  if (lethal) {
    if (p.shieldT > 0 && p.shieldLethal) { p.shieldT = 0; p.shieldHp = 0; banner('', 'Khiên máu chặn được đòn tất sát', 1.6); shake(6); return; }
    amt = 1e7;
  }
  if (p.shieldT > 0 && p.shieldHp > 0) { const a = Math.min(p.shieldHp, amt); p.shieldHp -= a; amt -= a; if (p.shieldHp <= 0) p.shieldT = 0; floatText(p.x, p.y - 30, 'Khiên −' + Math.round(a), '#ff9b9b'); }
  if (amt <= 0) return;
  p.hp -= amt; p.inv = .6; p.hurtT = .3; shake(4); sfx('hurt'); hitstop(.06); S.hurtFlash = .3;
  if (src && src.x != null) { p.kbT = .16; p.kbVx = sgn(p.x - src.x) * 150; p.vy = Math.min(p.vy, -150); }
  floatText(p.x, p.y - 30, '−' + Math.round(Math.min(amt, 99999)), '#ff5555');
  for (let i = 0; i < 6; i++) parts.push({ x: p.x, y: p.y - 15, vx: rnd(-40, 40), vy: rnd(-70, -20), life: .5, c: '#8a1010', s: 1, g: 300 });
  if (p.hp <= 0) playerDie();
}
function meleeHit(e, range, dmg) {
  for (const tg of [P, ...A]) {
    if (tg.gone || (tg === P && P.dead)) continue;
    const dx = (tg.x - e.x) * e.face;
    if (dx > -12 && dx < range && Math.abs(tg.y - e.y) < 30) hurt(tg, dmg, e);
  }
}
function dealDamage(e, amt, o) {
  if (e.dead) return 0;
  if (e.type === 'paimon' && o.w && e.immune[o.w] > 0) { floatText(e.x, e.y - e.h - 6, 'MIỄN', '#9a9a9a'); return 0; }
  if (o.w !== 'book' && o.w !== 'dot') amt *= S.dmgMul * lvMul();
  if (e.deb.vogiap > 0) amt *= 1.15;
  amt = Math.round(amt);
  e.hp -= amt; e.flash = Math.max(e.flash, .1);
  if (e.type === 'paimon' && o.w) e.log.push({ t: S.t, w: o.w, a: amt });
  floatText(e.x + rnd(-6, 6), e.y - e.h - 4 - (o.small ? 6 : 0), amt, o.crit ? '#ffd24a' : o.w === 'hg' ? '#ffe9a8' : '#ffffff', o.crit ? 1.1 : .7, o.crit);
  if (e.hp <= 0) killFoe(e);
  return amt;
}
function applyDot(e, kind, K) {
  if (e.dead) return;
  e.dots[kind] = 5; e.dots[kind + 'D'] = (kind === 'bleed' ? .15 : .10) * K;
}
function killFoe(e) {
  if (e.dead) return;
  e.dead = true; e.gone = true; e.hp = 0;
  puff(e.x, e.y - e.h / 2, '#3b3030', e.boss ? 50 : 16);
  for (let i = 0; i < (e.boss ? 40 : 10); i++) parts.push({ x: e.x + rnd(-e.w / 2, e.w / 2), y: e.y - rnd(0, e.h), vx: rnd(-30, 30), vy: rnd(-60, -10), life: rnd(.6, 1.4), c: i % 3 ? '#5a5050' : '#8a7a70', s: 1, g: -20 });
  gainXp(e);
  if (e.ash) { S.ash += e.ash; floatText(e.x, e.y - e.h - 12, `+${e.ash} tro`, '#c9b8a8'); }
  if (!e.boss) { hitstop(.07); shake(3); }
  if (e.boss) {
    for (const o of E) if (!o.dead && o !== e) { o.dead = true; o.gone = true; puff(o.x, o.y - o.h / 2, '#3b3030', 10); }
    hitstop(.45); shake(10); sfx('boom'); S.flash = .5; S.fires = [];
    proj = proj.filter(b => b.team === 'p');
    endFight();
    if (e.type === 'furcas') {
      S.kneel = { x: e.x, y: e.onGround ? e.y : Math.min(surfaceBelow(e.x, Math.max(0, e.y - 4)), L.h - TS) };
      banner('Furcas gục ngã', '', 2);
      S.timers.push({ t: 2, fn: startDialogue });
    } else if (e.type === 'paimon') {
      S.timers.push({ t: 2.2, fn: () => { S.scene = 'result'; setCtl(false); paimonWin(); } });
    }
  }
}
function updateFoe(e, dt) {
  if (e.dead) return;
  e.flash -= dt; e.stagger -= dt;
  for (const k in e.deb) if (e.deb[k] > 0) e.deb[k] -= dt;
  if (!e.boss && !nearCam(e.x, e.y, 150)) return;
  e.mvx = 0; e.mvy = 0;
  if (e.stun > 0) { e.stun -= dt; if (e.boss) return; }
  else if (e.type === 'furcas') return aiFurcas(e, dt);
  else if (e.type === 'paimon') return aiPaimon(e, dt);
  else if (e.type === 'wisp') aiWisp(e, dt);
  else aiGround(e, dt);
  if (e.kb) { e.kb *= Math.pow(.004, dt); if (Math.abs(e.kb) < 5) e.kb = 0; }
  if (e.fly) { e.x = clamp(e.x + (e.mvx + e.kb) * dt, 18, L.w - 18); e.y = clamp(e.y + e.mvy * dt, 24, L.h - 18); }
  else { e.vx = e.mvx + e.kb; e.vy = Math.min(e.vy + GRAV * dt, 460); moveBody(e, dt); if (e.wall) e.kb = 0; }
}
function aiGround(e, dt) {
  const tg = pickTarget(e), dx = tg.x - e.x, dy = tg.y - e.y, sp = e.deb.chamchap > 0 ? .75 : 1;
  e.jcd -= dt;
  if (e.st === 'wind') { e.t -= dt * sp; if (e.t <= 0) { e.st = 'walk'; meleeHit(e, e.range + 8, e.dmg); e.lunge = .15; sfx('swing'); } return; }
  if (e.lunge > 0) { e.lunge -= dt; e.mvx = e.face * 80; return; }
  const legion = e.type === 'legion';
  const aware = Math.abs(dx) < 190 && Math.abs(dy) < 70;
  const engage = legion ? Math.abs(dy) < 30 && Math.abs(dx) < 90 : aware;
  let want = 0;
  if (engage) { e.face = sgn(dx); if (Math.abs(dx) > e.range) want = e.face; }
  else { want = e.pdir; e.face = want; }
  if (want && e.onGround) {
    const ax = e.x + want * (e.w / 2 + 4);
    if (tileAt(Math.floor(ax / TS), Math.floor((e.y - 4) / TS)) === '#') {
      if (e.type === 'imp' && e.jcd <= 0) { e.vy = -300; e.jcd = 1.2; } else { e.pdir = -e.pdir; want = 0; }
    } else if (!groundAt(ax, e.y + 2) && !(engage && e.type === 'imp' && dy > 20)) { e.pdir = -want; want = 0; }
  }
  if (engage && e.type === 'imp' && e.onGround && dy < -28 && Math.abs(dx) < 70 && e.jcd <= 0) { e.vy = -340; e.jcd = 1.6; }
  e.mvx = want * e.spd * sp * (e.type === 'imp' ? (1 + Math.sin(S.t * 6 + e.x) * .3) : 1);
  if (engage && Math.abs(dx) <= e.range + 4 && Math.abs(dy) < 26) { e.atkT -= dt * sp; if (e.atkT <= 0) { e.atkT = e.atkInt; e.st = 'wind'; e.t = .38; } }
}
function aiWisp(e, dt) {
  const tg = pickTarget(e), dx = tg.x - e.x, dy = (tg.y - 14) - e.y, d = Math.hypot(dx, dy);
  e.cd -= dt;
  if (e.st === 'dive') {
    e.t -= dt; e.mvx = e.dvx; e.mvy = e.dvy;
    for (const t2 of [P, ...A]) {
      if (t2.gone || (t2 === P && P.dead) || e.hitSet.has(t2)) continue;
      if (Math.abs(t2.x - e.x) < 9 && e.y > t2.y - 28 && e.y - 8 < t2.y) { e.hitSet.add(t2); hurt(t2, e.dmg, e); }
    }
    if (e.t <= 0 || solidPx(e.x, e.y - 5)) { e.st = 'walk'; e.cd = rnd(1.8, 2.8); }
    return;
  }
  if (e.st === 'wwind') {
    e.t -= dt; e.mvx = -sgn(e.tx - e.x) * 14;
    if (e.t <= 0) { e.st = 'dive'; e.t = .55; const a = Math.hypot(e.tx - e.x, e.ty - e.y) || 1; e.dvx = (e.tx - e.x) / a * 250; e.dvy = (e.ty - e.y) / a * 250; e.hitSet = new Set(); sfx('swoop'); }
    return;
  }
  if (d > 210) { e.mvy = Math.sin(S.t * 2 + e.x) * 12; return; }
  e.face = sgn(dx);
  const hx = tg.x + (e.x < tg.x ? -60 : 60), hy = tg.y - 58;
  e.mvx = clamp((hx - e.x) * 2, -e.spd, e.spd); e.mvy = clamp((hy - e.y) * 2, -e.spd, e.spd) + Math.sin(S.t * 5 + e.x) * 16;
  if (e.cd <= 0 && d < 160) { e.st = 'wwind'; e.t = .45; e.tx = tg.x; e.ty = tg.y - 10; }
}

// ---------- Furcas: nhảy đập, lao ngựa, đâm 3 nhát, bổ nhào từ trời, ném chĩa ----------
function slam(e, s) {
  shake(6 * s); sfx('boom'); hitstop(.06);
  for (let i = 0; i < 16; i++) parts.push({ x: e.x + rnd(-14, 14), y: e.y - 1, vx: rnd(-120, 120), vy: rnd(-160, -40), life: .6, c: i % 2 ? '#5a2020' : '#9a5a4a', s: 1, g: 500 });
  fx.push({ k: 'ring', x: e.x, y: e.y, t: 0, r: 10, c: '#e8c8a8' });
  for (const tg of [P, ...A]) { if (tg.gone || (tg === P && P.dead)) continue; if (Math.abs(tg.x - e.x) < 40 * s && Math.abs(tg.y - e.y) < 30) hurt(tg, 90 * e.mul, e); }
  for (const d of [-1, 1]) proj.push({ k: 'shock', x: e.x + d * 16, y: e.y, vx: d * 210, vy: 0, team: 'foe', dmg: 70 * e.mul, w: 10, h: 10, life: e.rage ? 1.1 : .8, src: e, ground: true });
}
function chooseFurcas(e, tg, dx, dy) {
  const adx = Math.abs(dx), high = dy < -30, opts = [];
  if (high) { opts.push('leap', 'leap', 'dive'); if (e.rage) opts.push('spear', 'spear'); }
  else {
    if (adx < 64) opts.push('thrust', 'thrust', 'leap');
    else if (adx > 110) opts.push('charge', 'charge', 'leap', 'dive');
    else opts.push('leap', 'dive', 'charge', 'thrust');
    if (e.rage) opts.push('spear', 'dive');
  }
  let pick = opts[Math.random() * opts.length | 0];
  if (pick === e.last && Math.random() < .65) pick = opts[Math.random() * opts.length | 0];
  if (pick === 'charge' && Math.abs(dy) > 30) pick = 'leap';
  e.last = pick;
  if (pick === 'thrust') { e.st = 'twind'; e.t = .42; e.combo = 0; }
  else if (pick === 'charge') { e.st = 'cwind'; e.t = .7; e.cdir = sgn(dx); }
  else if (pick === 'leap') {
    e.st = 'lwind'; e.t = .45; e.ltx = clamp(tg.x, 24, L.w - 24); e.lty = Math.min(surfaceBelow(e.ltx, tg.y - 6), L.h - TS);
    fx.push({ k: 'mark', x: e.ltx, y: e.lty, t: 0, dur: 1.15, w: 16 });
  } else if (pick === 'dive') { e.st = 'dwind'; e.t = .35; }
  else if (pick === 'spear') { e.st = 'swind'; e.t = .5; }
}
function aiFurcas(e, dt) {
  const tg = pickTarget(e), dx = tg.x - e.x, dy = tg.y - e.y;
  const sp = (e.deb.chamchap > 0 ? .75 : 1) * (e.rage ? 1.22 : 1);
  e.cd -= dt * sp; e.sumT -= dt;
  if (!e.rage && e.hp < e.maxHp * .5 && e.st === 'walk' && e.onGround) {
    e.rage = true; e.st = 'roar'; e.t = 1; banner('', 'Furcas nổi điên. Ngựa nhợt hí vang!', 2); sfx('horn'); shake(7);
  }
  let phys = true; e.mvx = 0;
  const contact = (dmg, rx, ry) => {
    for (const t2 of [P, ...A]) {
      if (t2.gone || (t2 === P && P.dead) || e.hitSet.has(t2)) continue;
      if (Math.abs(t2.x - e.x) < rx && t2.y > e.y - ry && t2.y - 24 < e.y) { e.hitSet.add(t2); hurt(t2, dmg, e); }
    }
  };
  switch (e.st) {
    case 'enter':
      phys = false; e.vy += GRAV * dt; e.y += e.vy * dt;
      if (e.y >= e.gy) { e.y = e.gy; e.vy = 0; e.onGround = true; slam(e, 1.3); e.st = 'recover'; e.t = .8; }
      break;
    case 'roar': e.t -= dt; if (Math.random() < .5) parts.push({ x: e.x + rnd(-10, 10), y: e.y - 30, vx: rnd(-20, 20), vy: rnd(-60, -20), life: .6, c: '#c21d22', s: 1, g: -10 }); if (e.t <= 0) { e.st = 'walk'; e.cd = .3; } break;
    case 'walk':
      e.face = sgn(dx);
      if (e.sumT <= 0 && !(e.deb.phongan > 0) && e.onGround) { e.st = 'summon'; e.t = .9; break; }
      if (e.cd <= 0 && e.onGround) { chooseFurcas(e, tg, dx, dy); break; }
      if (e.onGround && Math.abs(dx) > 46) e.mvx = e.face * e.spd * sp;
      break;
    case 'twind': e.t -= dt * sp; if (e.t <= 0) { e.st = 'thrust'; e.t = .2; e.combo++; e.step = .12; meleeHit(e, 66, 90 * e.mul); fx.push({ k: 'thrust', x: e.x, y: e.y - 29, f: e.face, t: 0 }); sfx('swing'); } break;
    case 'thrust':
      e.t -= dt; if (e.step > 0) { e.step -= dt; e.mvx = e.face * 170 * sp; }
      if (e.t <= 0) { if (e.combo < (e.rage ? 3 : 2)) { e.st = 'twind'; e.t = .24; e.face = sgn(dx); } else { e.st = 'walk'; e.cd = rnd(.9, 1.5); } }
      break;
    case 'cwind': e.t -= dt * sp; e.mvx = -e.cdir * 10; if (e.t <= 0) { e.st = 'charge'; e.hitSet = new Set(); e.face = e.cdir; sfx('horn'); } break;
    case 'charge':
      e.mvx = e.cdir * 260 * sp; contact(120 * e.mul, e.w / 2 + 4, 34);
      if (Math.random() < .6) parts.push({ x: e.x - e.cdir * 12, y: e.y - 1, vx: -e.cdir * rnd(10, 50), vy: rnd(-40, -5), life: .5, c: '#5a2020', s: 1, g: 200 });
      if (e.wall || e.x <= 28 || e.x >= L.w - 28) { e.st = 'recover'; e.t = .6; shake(5); sfx('boom'); if (e.rage) slam(e, .8); }
      break;
    case 'lwind': e.t -= dt * sp; if (e.t <= 0) { const T = .7; e.vy = ((e.lty - e.y) - .5 * GRAV * T * T) / T; e.lvx = (e.ltx - e.x) / T; e.st = 'leap'; e.airT = 0; e.onGround = false; e.plat = null; sfx('jump'); dust(e.x, e.y, 8); } break;
    case 'leap': e.mvx = e.lvx; e.airT += dt; if (e.onGround && e.airT > .15) { slam(e, 1); e.st = 'recover'; e.t = .5; } break;
    case 'dwind': e.t -= dt * sp; if (e.t <= 0) { e.st = 'rise'; sfx('jump'); dust(e.x, e.y, 10); } break;
    case 'rise': phys = false; e.y -= 720 * dt; if (e.y < -50) { e.st = 'hang'; e.t = .8; e.hitSet = new Set(); } break;
    case 'hang':
      phys = false; e.t -= dt * sp; e.x += (clamp(tg.x, 24, L.w - 24) - e.x) * Math.min(1, dt * 5);
      if (e.t <= 0) { e.st = 'dive'; e.vy = 720; }
      break;
    case 'dive': phys = false; e.y += 720 * dt; contact(110 * e.mul, 14, 40); if (e.y > 36) { e.st = 'dive2'; e.vy = 720; e.plat = null; } break;
    case 'dive2': e.vy = 720; contact(110 * e.mul, 14, 40); if (e.onGround) { slam(e, 1.5); e.st = 'recover'; e.t = 1; } break;
    case 'swind':
      e.t -= dt * sp;
      if (e.t <= 0) {
        for (const i of [-1, 0, 1]) {
          const T = .75 + i * .08, tx = tg.x + i * 26, ty = tg.y - 12, sx = e.x, sy = e.y - 32;
          proj.push({ k: 'trident', x: sx, y: sy, vx: (tx - sx) / T, vy: ((ty - sy) - .5 * 500 * T * T) / T, g: 500, team: 'foe', dmg: 80 * e.mul, w: 8, h: 6, life: 2.2, src: e, solid: true });
        }
        sfx('swing'); e.st = 'recover'; e.t = .5;
      }
      break;
    case 'summon': e.t -= dt; if (e.t <= 0) {
      for (const o of [-30, 30]) { const m = mkFoe('imp', clamp(e.x + o, 24, L.w - 24), e.y); m.ash = 2; m.vy = -200; E.push(m); puff(m.x, m.y - 6, '#2a0a0a', 10); }
      e.sumT = 18; e.st = 'walk'; e.cd = 1; toast('Furcas gọi quỷ con. Gươm Hộ giá quét sạch chúng.', 2);
    } break;
    case 'recover': e.t -= dt; if (e.t <= 0) { e.st = 'walk'; e.cd = rnd(.5, 1.1) / (e.rage ? 1.3 : 1); } break;
  }
  if (phys) { e.vx = e.mvx; e.vy = Math.min(e.vy + GRAV * dt, 760); moveBody(e, dt); e.x = clamp(e.x, 20, L.w - 20); }
}

// ---------- Paimon: bay giữa các tầng bục, mỗi giai đoạn thêm chiêu ----------
function phaseOf(e) { return Math.min(4, 1 + Math.floor((1 - e.hp / e.maxHp) * 4)); }
function pickAnchor(e, tg) {
  const cand = L.tiers.map(t => ({ x: clamp((t.x0 + t.x1) / 2 + rnd(-24, 24), 40, L.w - 40), y: t.y - rnd(12, 34) }));
  cand.push({ x: L.w / 2, y: 70 });
  let pool = cand.filter(c => Math.abs(c.x - tg.x) > 50);
  if (!pool.length) pool = cand;
  pool.sort((a, b) => Math.abs(a.y - (tg.y - 20)) - Math.abs(b.y - (tg.y - 20)));
  const c = pool[Math.random() * Math.min(3, pool.length) | 0];
  e.ax = c.x; e.ay = c.y; e.moveT = rnd(2.4, 3.8);
}
function choosePaimon(e, tg) {
  const ph = e.phase, near = Math.hypot(tg.x - e.x, tg.y - e.y) < 58;
  if (near && Math.random() < .6) { e.st = 'bwind'; e.t = .45; return; }
  const opts = ['wave', 'wave', 'notes', 'notes'];
  const legions = E.filter(o => o.type === 'legion' && !o.dead).length;
  if (ph >= 2) { opts.push('swoop', 'swoop'); if (legions < 5) opts.push('legion'); }
  if (ph >= 3) { if (!S.fires.length) opts.push('fire', 'fire'); if (legions < 6) opts.push('legion'); }
  if (ph >= 4) opts.push('spiral', 'spiral', 'swoop');
  let pick = opts[Math.random() * opts.length | 0];
  if (pick === e.last) pick = opts[Math.random() * opts.length | 0];
  e.last = pick;
  if (pick === 'wave') { e.st = 'wwind'; e.t = .55; e.wy = tg.y - 10; }
  else if (pick === 'notes') { e.st = 'nwind'; e.t = .4; }
  else if (pick === 'swoop') { e.st = 'swind'; e.t = .75; }
  else if (pick === 'legion') { e.st = 'lwind'; e.t = .6; }
  else if (pick === 'fire') { e.st = 'fwind'; e.t = .45; }
  else if (pick === 'spiral') { e.st = 'pwind'; e.t = .7; }
}
function aiPaimon(e, dt) {
  const tg = pickTarget(e), sp = e.deb.chamchap > 0 ? .75 : 1;
  for (const k in e.immune) if (e.immune[k] > 0) e.immune[k] -= dt;
  // thích nghi với vũ khí bị dùng quá nhiều
  e.adT -= dt;
  if (e.adT <= 0) {
    e.adT = .5;
    e.log = e.log.filter(l => S.t - l.t < 6);
    const sum = { sword: 0, bow: 0, book: 0 }; let tot = 0;
    for (const l of e.log) { if (l.w in sum) sum[l.w] += l.a; tot += l.a; }
    let top = null; for (const k in sum) if (!top || sum[k] > sum[top]) top = k;
    if (top && tot > e.maxHp * .03 && sum[top] / tot >= .7 && !(e.immune[top] > 0)) {
      e.immune[top] = 7; e.log = e.log.filter(l => l.w !== top);
      banner('', `Paimon đã thấu hiểu ${WN[top]}. Đổi vũ khí!`, 2.2); sfx('horn');
    }
  }
  const ph = phaseOf(e);
  if (ph !== e.phase) {
    const r = PH_MUL[ph] / PH_MUL[e.phase];
    for (const a of A) { a.maxHp *= r; a.hp = Math.min(a.hp * r, a.maxHp); }
    e.phase = ph; e.st = 'roar'; e.t = 1.3; e.atkCd = 1.2;
    banner(`Giai đoạn ${ph}/4`, ['', '', 'Paimon lao bay và gọi quân đoàn', 'Bục đang đứng sẽ bốc cháy. Hãy leo!', 'Vũ điệu của các vì sao'][ph] + ` · Quỷ triệu hồi còn ${Math.round(PH_MUL[ph] * 100)}% máu`, 2.8);
    shake(8); sfx('horn'); fx.push({ k: 'ring', x: e.x, y: e.y - 20, t: 0, r: 20, c: '#ffe9a8' });
    if (!P.dead && Math.hypot(P.x - e.x, P.y - e.y) < 140) { P.kbT = .25; P.kbVx = sgn(P.x - e.x) * 220; P.vy = -200; }
  }
  e.bob += dt;
  if (e.st !== 'swoop' && e.st !== 'swind') {
    e.moveT -= dt; if (e.moveT <= 0) pickAnchor(e, tg);
    const k = Math.min(1, dt * 1.6); e.x += (e.ax - e.x) * k; e.y += (e.ay + Math.sin(e.bob * 2.2) * 4 - e.y) * k;
  }
  if (e.st !== 'swoop') e.face = sgn(tg.x - e.x);
  if (e.st === 'ult') {
    e.t -= dt;
    if (e.t <= 0) {
      e.st = 'idle'; e.ultT = 22; e.atkCd = 1.2; S.flash = .7; shake(12); sfx('boom'); hitstop(.2);
      hurtPlayer(0, true);
      for (const a of A) { a.hp -= a.maxHp * .5; a.flash = .2; if (a.hp <= 0) { a.gone = true; puff(a.x, a.y - 10, '#2a0f3a', 14); } }
    }
    return;
  }
  if (e.phase >= 2 && e.st === 'idle') { e.ultT -= dt; if (e.ultT <= 0) { e.st = 'ult'; e.t = 2.4; banner('Vương lệnh', 'Né đúng lúc ánh sáng nổ ra!', 2.4); sfx('ult'); return; } }
  const fast = 1 - .12 * (e.phase - 1);
  switch (e.st) {
    case 'roar': e.t -= dt; if (e.t <= 0) e.st = 'idle'; break;
    case 'idle': e.atkCd -= dt * sp; if (e.atkCd <= 0) choosePaimon(e, tg); break;
    case 'bwind': e.t -= dt * sp; if (e.t <= 0) { meleeHit(e, 58, 100); fx.push({ k: 'thrust', x: e.x, y: e.y - 30, f: e.face, t: 0 }); sfx('swing'); e.st = 'idle'; e.atkCd = .8 * fast; } break;
    case 'wwind':
      e.t -= dt * sp;
      if (e.t <= 0) {
        const n = e.phase >= 3 ? 3 : 2, wy = e.wy, dir = sgn(tg.x - e.x);
        for (let i = 0; i < n; i++) S.timers.push({ t: i * .38, fn: () => { if (e.dead) return; proj.push({ k: 'wave', x: e.x + dir * 18, y: wy, vx: dir * 175, vy: 0, team: 'foe', dmg: 80, w: 8, h: 14, life: 3.2, src: e }); sfx('horn'); } });
        e.st = 'idle'; e.atkCd = rnd(1.2, 1.8) * fast;
      }
      break;
    case 'nwind':
      e.t -= dt;
      if (e.t <= 0) {
        for (let i = 0; i < 3 + e.phase; i++) {
          const x = clamp(tg.x + rnd(-110, 110), 20, L.w - 20), sy = surfaceBelow(x, Math.max(0, tg.y - 70));
          if (sy >= L.h) continue;
          fx.push({ k: 'mark', x, y: sy, t: 0, dur: .9 });
          S.timers.push({ t: .9, fn: () => { if (e.dead) return; proj.push({ k: 'orb', x, y: Math.min(cam.y - 10, sy - 60), vx: 0, vy: 330, ty: sy, team: 'foe', dmg: 70, w: 8, h: 8, life: 3, src: e }); } });
        }
        e.st = 'idle'; e.atkCd = rnd(1, 1.6) * fast;
      }
      break;
    case 'swind': {
      e.t -= dt * sp;
      const ax = tg.x - e.x, ay = (tg.y - 14) - (e.y - 24), d = Math.hypot(ax, ay) || 1;
      if (e.t > .25) { e.sdx = ax / d; e.sdy = ay / d; }
      if (e.t <= 0) { e.st = 'swoop'; e.t = 1.1; e.hitSet = new Set(); sfx('swoop'); }
      break; }
    case 'swoop':
      e.t -= dt; e.x += e.sdx * 420 * dt; e.y += e.sdy * 420 * dt;
      for (const t2 of [P, ...A]) {
        if (t2.gone || (t2 === P && P.dead) || e.hitSet.has(t2)) continue;
        if (Math.abs(t2.x - e.x) < 18 && t2.y > e.y - 46 && t2.y - 26 < e.y) { e.hitSet.add(t2); hurt(t2, 120, e); }
      }
      parts.push({ x: e.x + rnd(-10, 10), y: e.y - rnd(10, 40), vx: 0, vy: 0, life: .4, c: Math.random() < .5 ? '#ffe9a8' : '#d9a646', s: 2, g: 0 });
      if (e.t <= 0 || e.x < 24 || e.x > L.w - 24 || e.y < 50 || e.y > L.h - 18) {
        e.x = clamp(e.x, 24, L.w - 24); e.y = clamp(e.y, 50, L.h - 18); e.st = 'idle'; e.atkCd = rnd(.8, 1.3) * fast; pickAnchor(e, tg); shake(3);
      }
      break;
    case 'lwind':
      e.t -= dt;
      if (e.t <= 0) {
        const tiers = [tierUnder(tg.x, tg.y - 2)];
        if (e.phase >= 3) tiers.push(L.tiers[Math.random() * L.tiers.length | 0]);
        for (const tr of tiers) {
          if (!tr) continue;
          const fromRight = tg.x < (tr.x0 + tr.x1) / 2, dir = fromRight ? -1 : 1, sx = fromRight ? tr.x1 - 8 : tr.x0 + 8;
          const n = Math.min(e.phase >= 3 ? 4 : 3, Math.floor((tr.x1 - tr.x0) / 16));
          for (let i = 0; i < n; i++) { const m = mkFoe('legion', sx - dir * i * 15, tr.y); m.pdir = dir; m.face = dir; E.push(m); puff(m.x, m.y - 8, '#d9a646', 8); }
        }
        toast('Quân đoàn của Paimon tiến lên!', 1.8); sfx('summon');
        e.st = 'idle'; e.atkCd = rnd(1.4, 2) * fast;
      }
      break;
    case 'fwind':
      e.t -= dt;
      if (e.t <= 0) {
        const tr = tierUnder(tg.x, tg.y - 2);
        if (tr) S.fires.push({ tier: tr, t: 0, warn: 1.1, dur: 3.2, tick: 0 });
        if (e.phase >= 4) { const o = L.tiers[Math.random() * L.tiers.length | 0]; if (o !== tr) S.fires.push({ tier: o, t: 0, warn: 1.1, dur: 3.2, tick: 0 }); }
        toast('Bục dưới chân bạn sắp bốc cháy!', 1.4); sfx('horn');
        e.st = 'idle'; e.atkCd = rnd(1, 1.5) * fast;
      }
      break;
    case 'pwind':
      e.t -= dt;
      if (e.t <= 0) {
        for (let r = 0; r < 3; r++) S.timers.push({ t: r * .35, fn: () => {
          if (e.dead) return;
          for (let i = 0; i < 14; i++) { const a = i / 14 * Math.PI * 2 + r * .22; proj.push({ k: 'note', x: e.x, y: e.y - 26, vx: Math.cos(a) * 105, vy: Math.sin(a) * 105, team: 'foe', dmg: 60, w: 6, h: 6, life: 4.5, src: e }); }
          sfx('horn');
        } });
        e.st = 'idle'; e.atkCd = rnd(1.6, 2.2) * fast;
      }
      break;
  }
}

// ================= ĐỒNG MINH, QUỶ BẮN CUNG, ĐẠN =================
function updateAlly(a, dt) {
  if (a.gone) return;
  a.flash -= dt; if (a.spawnT > 0) { a.spawnT -= dt; return; }
  const tg = nearestFoe(a.x, a.y - a.h / 2, 260);
  if (!tg) { const tx = P.x - P.face * 22, ty = P.y - 14; a.x += (tx - a.x) * Math.min(1, dt * 3); a.y += (ty - a.y) * Math.min(1, dt * 3); a.face = P.face; return; }
  const side = sgn(a.x - tg.x), tx = tg.x + side * (tg.w / 2 + a.range * .6), ty = tg.y - tg.h / 2 + a.h / 2;
  const dx = tx - a.x, dy = ty - a.y, d = Math.hypot(dx, dy);
  a.face = sgn(tg.x - a.x);
  if (d > 3) { const s = Math.min(a.spd * dt, d); a.x += dx / d * s; a.y += dy / d * s; }
  if (Math.abs(tg.x - a.x) < a.range + tg.w / 2 + 4 && Math.abs((tg.y - tg.h / 2) - (a.y - a.h / 2)) < tg.h / 2 + a.h / 2) {
    a.atkT -= dt;
    if (a.atkT <= 0) { a.atkT = a.atkInt; dealDamage(tg, a.dmg, { w: 'book' }); fx.push({ k: 'slash', x: a.x + a.face * 8, y: a.y - a.h * .6, f: a.face, t: 0, ally: true, r: 14 }); }
  }
}
function updatePets(dt) {
  const t = S.tiers.bow, B = BOW_DMG * MB[t], base = BOW_SPD[t] / BOW_BASE;
  for (const q of pets) {
    const tx = P.x - P.face * (q.big ? 24 : 13), ty = P.y - (q.big ? 46 : 34) + Math.sin(S.t * 3 + (q.big ? 1 : 0)) * 2;
    q.x += (tx - q.x) * Math.min(1, dt * 6); q.y += (ty - q.y) * Math.min(1, dt * 6);
    q.t -= dt;
    const tg = nearestFoe(q.x, q.y, 240);
    if (tg && q.t <= 0 && S.scene === 'play') {
      q.t = 1 / (.7 * base);
      const ax = tg.x - q.x, ay = (tg.y - tg.h / 2) - q.y, d = Math.hypot(ax, ay) || 1;
      proj.push({ k: 'arrow', x: q.x, y: q.y, vx: ax / d * 420, vy: ay / d * 420, team: 'p', dmg: q.big ? B : .5 * B, w: 5, h: 4, life: 1.5, wpn: 'bow', pet: true });
    }
  }
}
function updateProj(dt) {
  for (const b of proj) {
    if (b.g) b.vy += b.g * dt;
    b.x += b.vx * dt; b.y += b.vy * dt; b.life -= dt;
    if (b.x < -20 || b.x > L.w + 20 || b.y > L.h + 20 || b.y < -300) b.life = 0;
    if (b.life <= 0) continue;
    if ((b.team === 'p' || b.solid) && b.k !== 'giant' && solidPx(b.x, b.y)) { b.life = 0; puff(b.x, b.y, '#9a8a7a', 3); continue; }
    if (b.ground && !groundAt(b.x, b.y + 2)) { b.life = 0; continue; }
    if (b.team === 'p') {
      for (const e of E) {
        if (e.dead || (b.pierce && b.pierce.has(e))) continue;
        if (Math.abs(b.x - e.x) < e.w / 2 + b.w / 2 && b.y > e.y - e.h - 2 && b.y < e.y + 2) {
          dealDamage(e, b.dmg, { w: b.wpn });
          if (b.poison && Math.random() < b.poison) applyDot(e, 'poison', 100 * M[S.tiers.bow]);
          if (!e.boss) { e.kb = sgn(b.vx) * (b.pierce ? 200 : 55); e.stun = Math.max(e.stun, .06); }
          if (b.pierce) { b.pierce.add(e); hitstop(.08); shake(4); } else { b.life = 0; if (!b.pet) { hitstop(.025); sfx('thk'); } }
          fx.push({ k: 'spark', x: b.x, y: b.y, t: 0, s: b.pierce ? 2 : .7, a: Math.atan2(b.vy, b.vx) + Math.PI });
          for (let i = 0; i < 3; i++) parts.push({ x: b.x, y: b.y, vx: b.vx * .15 + rnd(-30, 30), vy: rnd(-60, 0), life: .35, c: '#8a1010', s: 1, g: 300 });
          if (!b.pierce) break;
        }
      }
    } else {
      if (b.k === 'orb' && b.y >= b.ty) {
        b.life = 0; puff(b.x, b.ty - 2, '#e0b84a', 10); fx.push({ k: 'ring', x: b.x, y: b.ty, t: 0, r: 4, c: '#ffe9a8' });
        for (const tg of [P, ...A]) { if (tg.gone || (tg === P && P.dead)) continue; if (Math.abs(tg.x - b.x) < 14 && Math.abs(tg.y - b.ty) < 20) hurt(tg, b.dmg, b.src); }
        continue;
      }
      for (const tg of [P, ...A]) {
        if (tg.gone || (tg === P && P.dead)) continue;
        const th = tg === P ? 26 : tg.h;
        if (Math.abs(b.x - tg.x) < 5 + b.w / 2 && b.y + b.h / 2 > tg.y - th && b.y - b.h / 2 < tg.y) {
          if (b.ground && tg === P && !P.onGround) continue;
          hurt(tg, b.dmg, b.src); b.life = 0; break;
        }
      }
    }
  }
  proj = proj.filter(b => b.life > 0);
}
function updateDots(dt) {
  for (const e of E) {
    if (e.dead) continue;
    const d = e.dots; let dmg = 0;
    for (const k of ['bleed', 'poison']) if (d[k] > 0) { d[k] -= dt; dmg += d[k + 'D'] * dt; }
    if (!dmg) continue;
    if (e.deb.vogiap > 0) dmg *= 1.15;
    e.hp -= dmg; d.acc += dmg; d.accT -= dt;
    if (d.accT <= 0) { d.accT = .5; floatText(e.x + rnd(-8, 8), e.y - e.h, Math.round(d.acc), d.poison > 0 ? '#8fe06a' : '#ff6b6b', .6); d.acc = 0;
      parts.push({ x: e.x + rnd(-5, 5), y: e.y - e.h * .6, vx: 0, vy: 20, life: .5, c: d.poison > 0 ? '#5aa040' : '#9a1515', s: 1, g: 60 }); }
    if (e.hp <= 0) killFoe(e);
  }
}
function updateFx(dt) {
  for (const f of fx) {
    f.t += dt;
    if (f.k === 'wave') {
      f.x += f.f * 300 * dt;
      for (const e of E) if (!e.dead && !f.hit.has(e) && Math.abs(e.x - f.x) < e.w / 2 + 6 && Math.abs(e.y - f.y) < 34) {
        f.hit.add(e); dealDamage(e, f.dmg, { w: 'sword' }); e.flash = .12;
        if (!e.boss) { e.kb = f.f * 200; if (!e.fly) e.vy = -200; e.stun = .3; }
        hitstop(.05); shake(3);
      }
      if (Math.random() < .8) parts.push({ x: f.x, y: f.y - 1, vx: rnd(-20, 20), vy: rnd(-110, -30), life: .5, c: '#6a2a20', s: 1, g: 300 });
      if (L && (solidPx(f.x + f.f * 4, f.y - 6) || !groundAt(f.x, f.y + 2))) f.done = true;
    }
    if (f.k === 'rain') {
      f.tick -= dt;
      if (f.tick <= 0 && f.t < 3) {
        f.tick += .25;
        for (const e of E) if (!e.dead && Math.abs(e.x - f.x) < 45 && e.y > f.y - 100 && e.y < f.y + 14) { dealDamage(e, f.per, { w: 'bow' }); applyDot(e, 'poison', 100 * M[S.tiers.bow]); }
      }
      if (f.t > 3.2) f.done = true;
    }
  }
  fx = fx.filter(f => !f.done && f.t < ({ slash: .16, shock: .3, thrust: .3, ring: .6, hgsword: 1.7, cut: .15, crit: .45, mark: f.dur || 1, sigilpop: .8, toxrain: 2.5, spark: .18, djump: .3 }[f.k] || 99));
  for (const q of parts) {
    q.vy += q.g * dt; q.x += q.vx * dt; q.y += q.vy * dt;
    if (q.g > 0 && L && solidPx(q.x, q.y)) { q.y -= q.vy * dt; q.vx *= .4; q.vy = 0; }
    q.life -= dt;
  }
  parts = parts.filter(q => q.life > 0);
  if (parts.length > 600) parts.splice(0, parts.length - 600);
  for (const s of texts) { s.y -= 18 * dt; s.t -= dt; }
  texts = texts.filter(s => s.t > 0);
}

// ================= HỘI THOẠI CÁM DỖ =================
const DLG = {
  start: { t: 'Khà... Solomon. Chỉ còn một nửa linh hồn mà vẫn vác cái vẻ nhân từ ấy. Ngươi có biết vì sao ngai vàng của ngươi vỡ vụn không?',
    c: [['Vì ta đã quá tin lũ quỷ các ngươi.', 's2'], ['Câm miệng. Ta sẽ nghiền nát ngươi, như ngươi từng nghiền nát kẻ yếu.', 'c1'], ['Nói đi. Ta đang nghe.', 's2']] },
  c1: { t: 'Khà khà! Đúng rồi, cứ giận đi. Cơn giận ấy hợp với ngươi hơn chiếc vương miện.',
    c: [['Ta không giận. Ta đến để lấy lại thứ thuộc về ta.', 's2'], ['Ngươi sẽ biết thế nào là đau đớn.', 's2']] },
  s2: { t: 'Vì ngươi khoan dung. Kẻ khoan dung không giữ nổi thứ gì. Nghe kìa... nửa linh hồn kia của ngươi đang gào thét dưới âm ti. Cầm lấy chiếc chĩa này. Với nó, ngươi sẽ bắt chúng trả giá gấp trăm lần.',
    c: [['Đưa đây. Ta sẽ bắt chúng trả giá.', 'END_TAKE'], ['Báo thù không chuộc lại được linh hồn.', 's3r'], ['Kẻ nào đang hành hạ nó?', 's3']] },
  s3r: { t: 'Chuộc lại? Vậy ngươi định chuộc bằng gì, lòng tốt à? Chính lòng tốt của ngươi đã dâng cả vương quốc vào tay bọn ta.',
    c: [['Có lẽ ngươi nói đúng... ta đã quá mềm yếu.', 's3'], ['Ta chuộc bằng sức mạnh. Và ngươi sẽ là sức mạnh đầu tiên của ta.', 's4']] },
  s3: { t: 'Chính ta. Đêm nào ta cũng xiên nó bằng chiếc chĩa này, chậm rãi, từng chút một. Còn bây giờ ta quỳ trước ngươi. Ngươi sẽ làm gì ta, hỡi vị vua nhân từ?',
    c: [['Ta sẽ hành hạ ngươi đúng như ngươi đã làm với nó.', 'END_CRUEL'], ['Ta tha cho ngươi. Đi đi, đừng bao giờ quay lại.', 'END_MERCY'], ['Ta không cần ngươi đau đớn. Ta cần ngươi phục tùng.', 's4']] },
  s4: { t: 'Phục tùng... Một con chó già như ta, phục tùng một nửa linh hồn? Vậy chứng minh đi. Kẻ hồn ma đang run rẩy trong góc kia, ra lệnh cho ta xiên nó. Nó đâu có quan trọng gì.',
    c: [['Được. Giết nó đi.', 'END_CRUEL'], ['Ta ra lệnh cho ngươi buông chiếc chĩa xuống.', 'END_SEAL'], ['Không ai phải chết để ta chứng minh điều gì.', 'END_SEAL']] }
};
let dlgNode = null, typeT = 0, typeFull = '';
function startDialogue() {
  S.scene = 'dialogue'; setCtl(false); hidePanel();
  if (!S.kneel) S.kneel = { x: 290, y: 208 };
  showNode('start'); save();
}
function showNode(id) {
  dlgNode = DLG[id];
  const d = $('dlg'); d.classList.remove('hidden');
  d.querySelector('.who').textContent = 'Furcas';
  typeFull = dlgNode.t; typeT = 0; d.querySelector('.txt').textContent = '';
  d.querySelector('.ch').innerHTML = '';
}
function showChoices() {
  const ch = $('dlg').querySelector('.ch');
  if (ch.childElementCount) return;
  dlgNode.c.slice().sort(() => Math.random() - .5).forEach(([s, to]) => {
    const b = document.createElement('button'); b.className = 'm alt'; b.textContent = s; b.dataset.to = to; ch.appendChild(b);
  });
}
$('dlg').addEventListener('click', e => {
  audio();
  const b = e.target.closest('button[data-to]');
  if (b) { choose(b.dataset.to); return; }
  if (typeT < typeFull.length) { typeT = typeFull.length; $('dlg').querySelector('.txt').textContent = typeFull; showChoices(); }
});
function choose(to) {
  if (!to.startsWith('END')) return showNode(to);
  $('dlg').classList.add('hidden');
  S.outcome = to;
  if (to === 'END_SEAL') { S.scene = 'seal'; S.sigilT = 0; sfx('stamp'); S.timers.push({ t: .5, fn: () => { shake(8); S.flash = .3; } });
    S.timers.push({ t: 2.6, fn: () => { S.captured = true; S.kneel = null; save(); resultPanel(); } }); }
  else if (to === 'END_TAKE') { S.dmgMul = 1.3; S.noHeal = true; S.kneel = null; save(); resultPanel(); }
  else if (to === 'END_MERCY') { S.ashLost = S.ash; S.ash = 0; S.kneel = null; save(); resultPanel(); }
  else if (to === 'END_CRUEL') { S.kneel = null; banner('Furcas đứng dậy', 'Ngươi đã cho nó thứ nó thèm khát nhất', 2.5); S.timers.push({ t: 1.5, fn: () => startStage('furcas2') }); }
}
function resultPanel() {
  S.scene = 'result'; setCtl(false); save();
  const o = S.outcome;
  const txt = {
    END_SEAL: ['Con dấu đã đóng', 'Ngươi không cho Furcas thứ nó muốn. Con dấu của nó hằn đỏ lên trang Sách cấm. Từ giờ, Sách cấm triệu hồi được Bóng Furcas, mạnh hơn nhiều so với quỷ con.'],
    END_TAKE: ['Ngươi đã nhận Chĩa Tàn Nhẫn', 'Phần thưởng: mọi vũ khí gây thêm 30% sát thương. Cái giá: ngươi không thể hồi máu, và Furcas không bị phong ấn. Nó vẫn đang ngoài kia, chờ ngươi tàn nhẫn hơn nữa.'],
    END_MERCY: ['Furcas đã chạy thoát', `Lòng thương hại của ngươi chỉ là một cái cớ. Furcas cười khàn rồi biến mất cùng toàn bộ ${S.ashLost || 0} tro linh hồn của ngươi. Nó không bị phong ấn.`],
    END_CRUEL: ['Con dấu đã đóng', 'Ngươi phải đánh lại Furcas lần nữa trước khi được nói chuyện tiếp.']
  }[o] || ['Tầng 1', ''];
  showPanel(`<div class="card"><h2>${esc(txt[0])}</h2><p>${esc(txt[1])}</p>
    <p class="small">Tro linh hồn: ${S.ash}. ${S.captured ? 'Đã thu phục: Furcas.' : 'Chưa thu phục quỷ nào.'}</p>
    <p class="small">Ở các lựa chọn khác, kết cục cũng khác: có lựa chọn đóng được con dấu, có lựa chọn cho phần thưởng thật kèm cái giá, có lựa chọn bắt ngươi đánh lại.</p>
    <div class="row"><button class="m gold" data-act="paimon">Thử thách Paimon</button><button class="m" data-act="floor1">Chơi lại tầng 1</button><button class="m alt" data-act="menu">Về menu</button></div></div>`);
}
function paimonWin() {
  save();
  showPanel(`<div class="card"><h2>Paimon đã quỳ xuống</h2>
    <p>Vị vua kiêu ngạo nhất trong 72 quỷ đã thua một nửa linh hồn. Trong game thật, sau đây sẽ là cuộc đối thoại cám dỗ cuối cùng.</p>
    <p class="small">Bạn có thể đổi bậc hiếm trong mục Trang bị rồi đánh lại để cảm nhận sự khác biệt.</p>
    <div class="row"><button class="m gold" data-act="paimon">Đánh lại</button><button class="m alt" data-act="gear">Trang bị</button><button class="m alt" data-act="menu">Về menu</button></div></div>`);
}
function deathPanel() {
  S.scene = 'dead'; setCtl(false);
  const cp = S.stage === 'climb' && S.fightStart && S.fightStart.cp != null;
  const rv = S.revives > 0;
  showPanel(`<div class="card"><h2>Ngươi đã ngã xuống</h2><p>Nửa linh hồn lại tan vào bóng tối. Nhưng 72 nỗi thống khổ vẫn đang chờ.</p>
    <p class="small">${rv ? `Bạn còn ${S.revives}/2 lần hồi sinh ngay tại chỗ ở tầng này. Kẻ địch giữ nguyên máu.` : 'Đã dùng hết 2 lần hồi sinh tại chỗ ở tầng này.'}</p>
    <div class="row">${rv ? `<button class="m gold" data-act="revive">Hồi sinh tại chỗ (còn ${S.revives})</button>` : ''}<button class="m ${rv ? 'alt' : 'gold'}" data-act="retry">${cp ? 'Chơi lại từ đèn xương' : 'Thử lại'}</button><button class="m alt" data-act="gear">Trang bị</button><button class="m alt" data-act="menu">Về menu</button></div></div>`);
}
