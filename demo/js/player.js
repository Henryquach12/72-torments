'use strict';
// ================= NGƯỜI CHƠI =================
function maxBars() { return 12 + ARMOR[S.tiers.armor]; }
function newPlayer() {
  const hp = maxBars() * 100;
  return { x: 40, y: 100, w: 10, h: 26, vx: 0, vy: 0, face: 1, hp, maxHp: hp, burned: 0, onGround: false, weapon: 'sword',
    atkCd: 0, holdT: 0, ramp: 0, dodgeT: 0, dodgeCd: 0, dodgeDir: 1, airDash: false, swapCd: 0, inv: 0, hgCd: 0, castT: 0,
    sk: { sword: 0, bow: 0, hg: 0 }, shieldT: 0, shieldHp: 0, shieldLethal: false, flurryT: 0, flurryTick: 0, flurryTarget: null,
    healChance: null, summons: 0, atkAnim: 0, arrows: 0, giant: 0, dead: false, hurtT: 0,
    coyote: 0, jbuf: 0, air: 1, wallT: 0, wallDir: 0, wallLock: 0, drop: 0, jumpCut: false, kbT: 0, kbVx: 0, combo: 0, comboT: 0,
    safe: null, slide: false, trail: [], plat: null, wall: 0, crumb: null, onOneway: false, landT: 0,
    flasks: 3, drinkT: 0, parryT: 0, guardCd: 0, guarding: false };
}
function updatePlayer(dt) {
  const p = P; if (p.dead) return;
  const t = S.tiers;
  p.atkCd -= dt; p.dodgeCd -= dt; p.swapCd -= dt; p.hgCd -= dt; p.inv -= dt; p.castT -= dt; p.atkAnim -= dt; p.hurtT -= dt;
  p.drop -= dt; p.wallLock -= dt; p.kbT -= dt; p.comboT -= dt; p.landT -= dt; p.parryT -= dt; p.guardCd -= dt;
  if (p.drinkT > 0) { p.drinkT -= dt; if (p.drinkT <= 0) drinkDone(); }
  // khiên: bấm đúng lúc để phản đòn, giữ để đỡ
  if (input.shieldP && p.guardCd <= 0 && p.dodgeT <= 0 && p.flurryT <= 0) { p.parryT = .22; p.guardCd = .45; sfx('swap'); }
  p.guarding = (input.shield || p.parryT > 0) && p.dodgeT <= 0 && p.flurryT <= 0 && p.drinkT <= 0;
  if (input.flaskP) drinkFlask();
  for (const k in p.sk) p.sk[k] -= dt;
  if (p.shieldT > 0) { p.shieldT -= dt; if (p.shieldT <= 0) p.shieldHp = 0; }
  const spd = 100 * (1 + BOOTS[t.boots] + HG_MOVE[t.hg]) * (p.drinkT > 0 ? .35 : 1);
  const firing = p.weapon === 'bow' && input.atk && p.flurryT <= 0 && p.dodgeT <= 0;
  if (p.onGround) { p.coyote = .1; p.air = 1; p.airDash = false; } else p.coyote -= dt;
  p.jbuf = input.jumpP ? .13 : p.jbuf - dt;
  const wd = p.onGround ? 0 : wallSide(p);
  if (wd) { p.wallDir = wd; p.wallT = .1; p.airDash = false; } else p.wallT -= dt;
  // di chuyển ngang
  if (p.dodgeT > 0) { p.dodgeT -= dt; p.vx = p.dodgeDir * 240; if (!p.onGround) p.vy = 0; p.trail.push({ x: p.x, y: p.y, t: .2 }); }
  else if (p.kbT > 0) p.vx = p.kbVx;
  else if (p.flurryT > 0) p.vx = 0;
  else if (p.wallLock <= 0) {
    const tv = firing || p.guarding ? 0 : input.x * spd;
    p.vx += (tv - p.vx) * Math.min(1, dt * (p.onGround ? 22 : 10));
    if (input.x && !firing && !p.guarding) p.face = sgn(input.x);
  }
  // nhảy: nhảy thường, bật tường, nhảy đôi, rơi xuyên bục
  if (p.jbuf > 0 && p.dodgeT <= 0 && p.flurryT <= 0) {
    if (input.y > .5 && p.onGround && p.onOneway) { p.drop = .25; p.jbuf = 0; p.onGround = false; p.plat = null; p.y += 1; }
    else if (p.coyote > 0) { p.vy = -310; p.coyote = 0; p.jbuf = 0; p.jumpCut = true; p.onGround = false; p.plat = null; sfx('jump'); dust(p.x, p.y, 4); }
    else if (p.wallT > 0) {
      p.vy = -300; p.vx = -p.wallDir * 180; p.face = -p.wallDir; p.wallLock = .15; p.air = 1; p.jbuf = 0; p.jumpCut = true; p.wallT = 0;
      sfx('jump'); for (let i = 0; i < 5; i++) parts.push({ x: p.x + p.wallDir * 6, y: p.y - rnd(4, 20), vx: -p.wallDir * rnd(10, 50), vy: rnd(-30, 10), life: .35, c: '#cdb9a8', s: 1, g: 100 });
    } else if (p.air > 0) {
      p.vy = -290; p.air = 0; p.jbuf = 0; p.jumpCut = true; sfx('jump2');
      fx.push({ k: 'djump', x: p.x, y: p.y, t: 0 });
    }
  }
  if (p.jumpCut && !input.jumpH && p.vy < 0) { p.vy *= .5; p.jumpCut = false; }
  if (p.vy >= 0) p.jumpCut = false;
  if (!(p.dodgeT > 0 && !p.onGround)) p.vy += GRAV * dt;
  p.slide = false;
  if (!p.onGround && wd && input.x && sgn(input.x) === wd && p.vy > 0) {
    p.vy = Math.min(p.vy, 60); p.slide = true; p.face = -wd;
    if (Math.random() < .3) parts.push({ x: p.x + wd * 6, y: p.y - 18, vx: -wd * 10, vy: rnd(-10, 10), life: .3, c: '#8a2a24', s: 1, g: 50 });
  }
  p.vy = Math.min(p.vy, 470);
  const vyBefore = p.vy, wasG = p.onGround;
  moveBody(p, dt);
  if (p.onGround && !wasG && vyBefore > 150) { p.landT = .12; sfx('land'); dust(p.x, p.y, vyBefore > 380 ? 8 : 3); if (vyBefore > 400) shake(1.5); }
  if (p.crumb && p.crumb.st === 0) for (const c of L.crumbs) if (c.grp === p.crumb.grp && c.st === 0) { c.st = 1; c.t = .5; }
  if (p.onGround && !p.plat && !p.crumb && !nearSpike(p.x, p.y)) p.safe = { x: p.x, y: p.y };
  p.trail = p.trail.filter(q => (q.t -= dt) > 0).slice(-6);
  // bẫy, túi bật, đèn xương, cổng boss
  if (spikeHit(p)) hazard(150, true);
  for (const s of L.saws) { const cy = clamp(s.y, p.y - p.h, p.y), cx = clamp(s.x, p.x - 5, p.x + 5); if (Math.hypot(s.x - cx, s.y - cy) < s.r) hazard(110, false, s); }
  if (p.dead) return;
  for (const pd of L.pads) if (Math.abs(p.x - pd.x) < 10 && p.y >= pd.y - 7 && p.y <= pd.y + 1 && p.vy >= 0) {
    p.vy = -520; p.onGround = false; p.plat = null; p.air = 1; p.airDash = false; p.jumpCut = false; pd.sq = 1; sfx('boing'); shake(2);
    for (let i = 0; i < 10; i++) parts.push({ x: pd.x + rnd(-6, 6), y: pd.y - 4, vx: rnd(-60, 60), vy: rnd(-120, -20), life: .5, c: i % 2 ? '#c23a3a' : '#7a1a1e', s: 1, g: 400 });
  }
  L.cps.forEach((c, i) => {
    if (!c.lit && Math.abs(p.x - c.x) < 12 && Math.abs(p.y - c.y) < 22) {
      c.lit = true; L.cp = i; p.flasks = 3; updateFlaskUI(); S.fightStart = { st: 'climb', hp: P.hp, ash: S.ash, cp: i, flasks: 3 };
      toast('Đã thắp đèn xương. Bình máu đầy lại. Game đã lưu.'); sfx('heal'); save();
      for (let k = 0; k < 14; k++) parts.push({ x: c.x, y: c.y - 12, vx: rnd(-30, 30), vy: rnd(-80, -20), life: .8, c: '#ffe9a8', s: 1, g: -20 });
    }
  });
  if (L.exit && Math.abs(p.x - L.exit.x) < 14 && Math.abs(p.y - L.exit.y) < 20 && S.scene === 'play') { startStage('boss'); return; }
  // né (lướt được cả trên không, mỗi lần nhảy một lần)
  if (input.dodgeP && p.dodgeCd <= 0 && p.flurryT <= 0 && !(p.airDash && !p.onGround)) {
    p.dodgeT = .3; p.dodgeCd = DODGE_CD[t.hg]; p.dodgeDir = input.x ? sgn(input.x) : p.face; p.face = p.dodgeDir; sfx('dodge');
    if (!p.onGround) { p.airDash = true; p.vy = 0; }
    for (let i = 0; i < 8; i++) parts.push({ x: p.x, y: p.y - rnd(2, 22), vx: -p.dodgeDir * rnd(20, 80), vy: rnd(-10, 10), life: .35, c: '#efe6d6', s: 1, g: 0 });
  }
  if (input.swapP && p.flurryT <= 0) {
    if (p.swapCd > 0) toast(`Đổi vũ khí còn ${p.swapCd.toFixed(1)} giây`, 1);
    else {
      const order = ['sword', 'bow', 'hg'];
      p.weapon = order[(order.indexOf(p.weapon) + 1) % 3]; p.swapCd = SWAP_MUL[t.hg]; p.holdT = 0; p.ramp = 0;
      sfx('swap'); floatText(p.x, p.y - 36, WN[p.weapon], '#efe6d6', 1); updateButtons();
    }
  }
  if (p.flurryT > 0) flurryUpdate(dt);
  else if (p.dodgeT <= 0 && !p.guarding && p.drinkT <= 0) {
    if (p.weapon === 'sword' && input.atk && p.atkCd <= 0) swordSwing();
    if (p.weapon === 'bow') { if (input.atk) { p.holdT += dt; if (p.atkCd <= 0) shootArrow(); } else { p.holdT = 0; p.ramp = 0; } }
    if (p.weapon === 'hg' && input.atkP) { if (p.hgCd <= 0) castHG(); else toast(`Gươm Hộ giá còn ${Math.ceil(p.hgCd)} giây`, 1); }
  }
  if (input.skillP) useSkill();
}
function hazard(dmg, tele, src) {
  const p = P; if (p.inv > 0 || p.dead) return;
  p.hp -= dmg; p.hurtT = .3; p.inv = 1; shake(5); sfx('hurt'); S.hurtFlash = .35; hitstop(.08);
  floatText(p.x, p.y - 30, '−' + dmg, '#ff5555');
  for (let i = 0; i < 8; i++) parts.push({ x: p.x, y: p.y - 12, vx: rnd(-60, 60), vy: rnd(-90, -20), life: .5, c: '#8a1010', s: 1, g: 300 });
  if (p.hp <= 0) { playerDie(); return; }
  if (tele && p.safe) {
    S.timers.push({ t: .15, fn: () => { if (P !== p || p.dead) return; puff(p.x, p.y - 12, '#efe6d6', 10); p.x = p.safe.x; p.y = p.safe.y; p.vx = p.vy = 0; p.plat = null; puff(p.x, p.y - 12, '#efe6d6', 10); } });
  } else if (src) { p.kbT = .18; p.kbVx = sgn(p.x - src.x) * 170; p.vy = -230; }
}
function playerDie() {
  const p = P; p.hp = 0; p.dead = true; S.timers.push({ t: 1.3, fn: deathPanel }); puff(p.x, p.y - 14, '#efe6d6', 24);
}
function heal(frac) {
  if (S.noHeal) return;
  const a = Math.round(P.maxHp * frac); P.hp = Math.min(P.maxHp, P.hp + a);
  floatText(P.x, P.y - 32, '+' + a, '#7fe07f'); sfx('heal');
}
function inReach(e, p, range) {
  const dx = (e.x - p.x) * p.face;
  if (dx < -10 || dx > range + e.w / 2) return false;
  return !(e.y - e.h > p.y + 8 || e.y < p.y - 40);
}
function impact(e, dir, s) {
  e.flash = .14;
  const x = e.x - dir * e.w * .25, y = e.y - e.h * .55;
  fx.push({ k: 'spark', x, y, t: 0, s, a: dir > 0 ? 0 : Math.PI });
  for (let i = 0; i < 6 * s; i++) parts.push({ x, y, vx: dir * rnd(40, 180), vy: rnd(-120, 10), life: rnd(.3, .6), c: i % 3 ? '#8a0f15' : '#e8d8c8', s: 1, g: 420 });
}
function critFx(e) {
  fx.push({ k: 'crit', x: e.x, y: e.y - e.h / 2, t: 0, h: e.h });
  sfx('crit'); S.flash = Math.max(S.flash, .12);
  for (let i = 0; i < 20; i++) parts.push({ x: e.x, y: e.y - e.h / 2, vx: rnd(-110, 110), vy: rnd(-130, -20), life: rnd(.5, 1), c: i % 2 ? '#8a0f15' : '#c21d22', s: 1, g: 340 });
}
function swordSwing() {
  const t = S.tiers.sword, K = 100 * M[t], p = P;
  const iv = .75 / (t === 4 ? 1.1 : 1); p.atkCd = iv; p.atkAnim = .2;
  p.combo = p.comboT > 0 ? (p.combo + 1) % 3 : 0; p.comboT = iv + .5;
  const fin = p.combo === 2;
  const range = (t === 4 ? 46 : t === 3 ? 38 : 32) + (fin ? 6 : 0);
  let any = false, anyCrit = false;
  for (const e of E) {
    if (e.dead || !inReach(e, p, range)) continue;
    const crit = Math.random() < .25;
    dealDamage(e, crit ? 4.25 * K : K, { w: 'sword', crit });
    impact(e, p.face, crit ? 2 : fin ? 1.5 : 1);
    if (crit) { critFx(e); anyCrit = true; }
    if (t >= 3) { dealDamage(e, .75 * K, { w: 'sword', small: true }); if (Math.random() < .25) applyDot(e, 'bleed', K); }
    if (!e.boss) { e.kb = p.face * (fin ? 320 : t >= 3 ? 240 : 190); if (!e.fly) e.vy = Math.min(e.vy, fin ? -230 : -120); e.stun = Math.max(e.stun, fin ? .35 : .2); }
    else e.stagger = .14;
    any = true;
  }
  fx.push({ k: 'slash', x: p.x + p.face * 10, y: p.y - 15, f: p.face, t: 0, big: t >= 3 || fin, r: range, v: p.combo });
  if (t >= 3) fx.push({ k: 'shock', x: p.x + p.face * 14, y: p.y - 12, f: p.face, t: 0 });
  if (p.onGround && !input.x) { p.kbT = .07; p.kbVx = p.face * 110; }
  if (any) {
    if (!p.onGround) p.vy = Math.min(p.vy, -20);
    hitstop(anyCrit ? .2 : fin ? .14 : .09); shake(anyCrit ? 6 : fin ? 4.5 : 2.8); punch(p.face * (fin ? 5 : 3), 0);
    sfx(fin ? 'hitBig' : 'hit');
    if (t >= 1) {
      const base = t === 4 ? .75 : .25;
      if (p.healChance == null) p.healChance = base;
      if (Math.random() < p.healChance) { heal(t === 4 ? .006 : .003); p.healChance = base; } else p.healChance += .01;
    }
  } else sfx('swing');
}
function aimAt(x, y, face, range) {
  let best = null, bd = 1e9;
  for (const e of E) {
    if (e.dead) continue;
    const dx = (e.x - x) * face, dy = (e.y - e.h * .55) - y;
    if (dx < 0 || dx > range || Math.abs(dy) > dx * .8 + 24) continue;
    const d = dx + Math.abs(dy) * 1.5; if (d < bd) { bd = d; best = e; }
  }
  return best;
}
function bowRate() {
  const t = S.tiers.bow; let s = BOW_SPD[t];
  if (t === 4) s += Math.min(.25, Math.floor(P.ramp / 10) * .01);
  return s / BOW_BASE * (.85 + .15 * Math.min(1, P.holdT / .6));
}
function shootArrow() {
  const t = S.tiers.bow, B = BOW_DMG * MB[t], p = P;
  p.atkCd = 1 / bowRate(); p.arrows++; p.ramp++; p.atkAnim = .1;
  const sx = p.x + p.face * 8, sy = p.y - 16, tg = aimAt(sx, sy, p.face, 320);
  let vx = p.face * 560, vy = 0;
  if (tg) { const ax = tg.x - sx, ay = (tg.y - tg.h * .55) - sy, d = Math.hypot(ax, ay) || 1; vx = ax / d * 560; vy = ay / d * 560; }
  proj.push({ k: 'arrow', x: sx, y: sy, vx, vy, team: 'p', dmg: B, w: 6, h: 4, life: 1, wpn: 'bow', poison: t === 4 ? .5 : 0 });
  parts.push({ x: sx, y: sy, vx: vx * .05, vy: rnd(-10, 10), life: .12, c: '#fff', s: 1, g: 0 });
  sfx('arrow');
  if (t === 4) { p.giant++; if (p.giant >= 100) { p.giant = 0; giantArrow(); } }
}
function giantArrow() {
  const big = pets.find(q => q.big); if (!big) return;
  const B = BOW_DMG * MB[S.tiers.bow], tg = nearestFoe(big.x, big.y, 400);
  const ax = tg ? tg.x - big.x : P.face, ay = tg ? (tg.y - tg.h / 2) - big.y : 0, d = Math.hypot(ax, ay) || 1;
  proj.push({ k: 'giant', x: big.x, y: big.y, vx: ax / d * 420, vy: ay / d * 420, team: 'p', dmg: 20 * B, w: 22, h: 10, life: 1.6, wpn: 'bow', pierce: new Set() });
  banner('', 'Mũi tên khổng lồ!', 1); shake(4); sfx('boom');
}
function castHG() {
  const t = S.tiers.hg, K = 100 * M[t], p = P;
  p.hgCd = t === 4 ? 10 : 15; p.castT = 1.6;
  const tg = boss && !boss.dead ? boss : nearestFoe(p.x, p.y, 300);
  const x = tg ? tg.x : p.x + p.face * 60, y = tg ? tg.y : p.y;
  fx.push({ k: 'hgsword', x, y, t: 0 });
  for (let i = 0; i < 5; i++) {
    S.timers.push({ t: .42 + i * .22, fn: () => {
      for (const e of E) {
        if (e.dead || !(e.boss || nearCam(e.x, e.y, 30))) continue;
        dealDamage(e, 5 * K, { w: 'hg' });
        if (i === 0) {
          e.flash = .15;
          if (t >= 3) { if (Math.random() < .75) applyDot(e, 'poison', K); if (Math.random() < .75) applyDot(e, 'bleed', K); }
          if (t === 4) {
            const pool = DEB.slice().sort(() => Math.random() - .5).slice(0, 3);
            for (const [k] of pool) e.deb[k] = 10;
            floatText(e.x, e.y - e.h - 14, pool.map(d => d[1]).join(' · '), '#c89cff', 2.2);
          }
        }
        if (!e.boss) { e.kb = sgn(e.x - x) * 140; if (!e.fly) e.vy = -150; e.stun = Math.max(e.stun, .3); }
      }
      fx.push({ k: 'ring', x, y, t: 0, r: 30 + i * 30 });
      shake(i === 0 ? 9 : 3.5); hitstop(i === 0 ? .16 : .04);
      if (i === 0) { sfx('boom'); S.flash = .3; } else sfx('hit');
      if (t >= 3 && i === 0) fx.push({ k: 'toxrain', t: 0 });
    } });
  }
}
function skillAvail(w) {
  const t = S.tiers[w];
  return w === 'sword' ? t >= 2 : t >= 3;
}
function useSkill() {
  const p = P, w = p.weapon;
  if (!skillAvail(w)) { toast(`${WN[w]} bậc ${TN[S.tiers[w]]} chưa có kỹ năng bấm.`, 1.6); return; }
  if (p.sk[w] > 0) { toast(`Kỹ năng còn ${Math.ceil(p.sk[w])} giây`, 1); return; }
  const t = S.tiers[w];
  if (w === 'sword' && t < 4) {
    if (!p.onGround) { toast('Phải đứng trên mặt đất để đập đất.', 1.2); return; }
    const K = 100 * M[t];
    fx.push({ k: 'wave', x: p.x + p.face * 10, y: p.y, f: p.face, t: 0, hit: new Set(), dmg: 3 * K });
    p.sk.sword = 8; shake(6); hitstop(.1); sfx('boom'); p.atkAnim = .3;
  } else if (w === 'sword') {
    const tg = (boss && !boss.dead && Math.hypot(boss.x - p.x, boss.y - p.y) < 110) ? boss : nearestFoe(p.x, p.y, 95);
    if (!tg) { toast('Không có kẻ địch trong tầm chém.', 1.2); return; }
    const K = 100 * M[t];
    const swing = K * (.75 + .25 * 4.25) + .75 * K, dps = swing / (.75 / 1.1);
    p.flurryT = 2; p.flurryTick = 0; p.flurryTarget = tg; p.flurryDmg = 2 * dps * 2 / 20; p.inv = 2.1;
    tg.stun = 2.1; p.face = sgn(tg.x - p.x); p.sk.sword = 12;
    banner('', 'Hai mươi nhát chém', 1.2);
  } else if (w === 'bow') {
    const tg = nearestFoe(p.x, p.y, 260); const x = tg ? tg.x : p.x + p.face * 80, y = tg ? tg.y : p.y;
    const B = BOW_DMG * MB[t], rate = BOW_SPD[t] / BOW_BASE, total = .75 * B * rate * 3;
    fx.push({ k: 'rain', x, y, t: 0, tick: 0, per: total / 12 });
    p.sk.bow = 10; sfx('arrow');
  } else if (w === 'hg') {
    p.shieldT = 5; p.shieldHp = .5 * p.maxHp; p.shieldLethal = t === 4; p.sk.hg = t === 4 ? 25 : 20;
    floatText(p.x, p.y - 36, 'Khiên máu', '#ff6b6b', 1.4); sfx('summon');
  }
}
function flurryUpdate(dt) {
  const p = P, tg = p.flurryTarget;
  p.flurryT -= dt; p.flurryTick -= dt; p.vx = 0; p.vy = Math.min(p.vy, 0);
  if (!tg || tg.dead) { p.flurryT = 0; return; }
  if (p.flurryTick <= 0) {
    p.flurryTick += .1;
    dealDamage(tg, p.flurryDmg, { w: 'sword' });
    if (Math.random() < .7) applyDot(tg, 'bleed', 100 * M[S.tiers.sword]);
    fx.push({ k: 'cut', x: tg.x + rnd(-10, 10), y: tg.y - tg.h * rnd(.3, .9), a: rnd(0, Math.PI), t: 0 });
    tg.flash = .05; tg.stagger = .08;
    hitstop(.03); sfx('thk'); shake(2);
    for (let i = 0; i < 3; i++) parts.push({ x: tg.x, y: tg.y - tg.h / 2, vx: rnd(-60, 60), vy: rnd(-70, -10), life: .5, c: '#7a0d12', s: 1, g: 300 });
  }
}

// ================= SÁCH CẤM =================
let bookN = 1;
function bookCost() { return Math.ceil(maxBars() * .2); }
function bookMax() {
  const bars = P.hp / 100, cost = bookCost();
  return Math.max(0, Math.floor((bars - 6) / cost));
}
function openBook() {
  if (!S.bookIntro) {
    S.scene = 'book'; setCtl(false);
    showPanel(`<div class="card"><h2>Sách cấm</h2>
      <p>Cuốn sách chứa con dấu của những con quỷ đã bị thu phục.</p>
      <p><b>Đốt máu để triệu hồi quỷ.</b> Mỗi con tốn khoảng 20% máu tối đa. Quỷ triệu hồi bay theo đánh kẻ địch thay bạn, và boss sẽ ưu tiên giết chúng trước rồi mới đánh bạn.</p>
      <p>Máu không được đốt xuống dưới 6 vạch. Mỗi trận gọi tối đa 5 lần. Máu đã đốt được trả lại khi trận kết thúc.</p>
      <p>Quỷ đã thu phục mạnh hơn nhiều so với quỷ con. Hãy cân nhắc gọi sớm để có lá chắn, hay gọi muộn để giữ máu.</p>
      <div class="row"><button class="m gold" data-act="book-intro-ok">Đã hiểu</button></div></div>`);
    return;
  }
  if (!fightActive()) { toast('Không có kẻ địch nào gần để triệu hồi.'); return; }
  bookN = 1; S.scene = 'book'; setCtl(false); bookPanel();
}
function bookPanel() {
  const cost = bookCost(), mx = bookMax(), left = 5 - P.summons;
  const can = mx > 0 && left > 0;
  const who = S.captured ? 'Bóng Furcas (đã thu phục)' : 'Quỷ con (bạn chưa thu phục quỷ nào)';
  bookN = clamp(bookN, 1, Math.max(1, mx));
  showPanel(`<div class="card"><h2>Sách cấm</h2>
    <p>Triệu hồi: <b>${who}</b></p>
    <p>Mỗi con tốn <b>${cost} vạch máu</b>. Bạn còn ${Math.floor(P.hp / 100)} vạch, không được đốt xuống dưới 6 vạch. Còn <b>${left}/5</b> lần triệu hồi trong trận này.</p>
    ${can ? `<div class="row" style="align-items:center"><button class="m alt" data-act="book-n" data-n="-1" aria-label="Bớt một con">−</button>
      <span style="font:700 22px 'Be Vietnam Pro';min-width:110px;text-align:center">${bookN} con · ${bookN * cost} vạch</span>
      <button class="m alt" data-act="book-n" data-n="1" aria-label="Thêm một con">+</button></div>
      <div class="row"><button class="m gold" data-act="book-go">Đốt máu, triệu hồi</button><button class="m alt" data-act="book-close">Đóng</button></div>`
    : `<p class="small">${left <= 0 ? 'Đã dùng hết 5 lần triệu hồi trong trận này.' : 'Không đủ máu để đốt.'}</p><div class="row"><button class="m alt" data-act="book-close">Đóng</button></div>`}
  </div>`);
}
function summon(n) {
  const cost = bookCost() * 100 * n;
  P.hp -= cost; P.burned += cost; P.summons++;
  for (let i = 0; i < n; i++) A.push(mkAlly(clamp(P.x + P.face * (14 + i * 10), 16, L.w - 16), P.y - 6 - i * 4));
  sfx('summon'); shake(3);
  fx.push({ k: 'sigilpop', x: P.x, y: P.y - 20, t: 0 });
  for (let i = 0; i < 24; i++) parts.push({ x: P.x + rnd(-6, 6), y: P.y - 24, vx: rnd(-30, 30), vy: rnd(10, 70), life: .8, c: '#14060a', s: 1, g: 200 });
  floatText(P.x, P.y - 40, `−${bookCost() * n} vạch`, '#c070ff', 1.4);
}

// ================= BÌNH MÁU, KHIÊN, CẤP ĐỘ, HỒI SINH =================
function updateFlaskUI() { const n = $('bFlask').querySelector('.n'); if (n && P) { n.textContent = P.flasks; $('bFlask').classList.toggle('off', P.flasks <= 0 || S.noHeal); } }
function drinkFlask() {
  const p = P;
  if (p.drinkT > 0 || p.dodgeT > 0 || p.flurryT > 0) return;
  if (S.noHeal) { toast('Chĩa Tàn Nhẫn không cho bạn hồi máu.', 1.4); return; }
  if (p.flasks <= 0) { toast('Hết bình máu. Thắp đèn xương để làm đầy.', 1.4); return; }
  if (p.hp + p.burned >= p.maxHp) { toast('Máu đang đầy.', 1); return; }
  p.flasks--; p.drinkT = .55; updateFlaskUI(); sfx('swap');
}
function drinkDone() {
  const p = P, a = Math.round(Math.min(p.maxHp * .35, p.maxHp - p.burned - p.hp));
  if (a <= 0) return;
  p.hp += a; floatText(p.x, p.y - 34, '+' + a, '#7fe07f', 1.1); sfx('heal');
  for (let i = 0; i < 12; i++) parts.push({ x: p.x + rnd(-6, 6), y: p.y - rnd(0, 24), vx: rnd(-10, 10), vy: rnd(-50, -15), life: .7, c: i % 2 ? '#c21d22' : '#ff8a8a', s: 1, g: -20 });
}
// trả về true nếu khiên đã xử lý xong đòn (phản đòn), hoặc hệ số sát thương còn lại khi đỡ
function guardHit(src) {
  const p = P;
  if (!p.guarding || !src || src.x == null) return 1;
  const dir = Math.abs(src.x - p.x) < 2 ? p.face : sgn(src.x - p.x);
  if (dir !== p.face) return 1;
  const fx0 = p.x + p.face * 8, fy = p.y - 16;
  if (p.parryT > 0) {
    p.parryT = 0; p.guardCd = 0; p.inv = Math.max(p.inv, .35);
    hitstop(.2); shake(6); S.flash = Math.max(S.flash, .18); sfx('crit');
    fx.push({ k: 'spark', x: fx0, y: fy, t: 0, s: 3, a: p.face > 0 ? 0 : Math.PI });
    fx.push({ k: 'ring', x: fx0, y: fy + 10, t: 0, r: 6, c: '#ffe9a8' });
    floatText(p.x, p.y - 40, 'Phản đòn!', '#ffe9a8', 1.2, true);
    if (E.includes(src) && !src.dead) {
      if (src.boss) { src.stun = Math.max(src.stun, .6); src.stagger = .3; }
      else { src.stun = 1.3; src.kb = p.face * 220; if (!src.fly) src.vy = -180; }
      dealDamage(src, 150 * M[S.tiers.sword], { w: 'sword', crit: true });
    }
    return 0;
  }
  sfx('thk'); shake(2); hitstop(.05);
  fx.push({ k: 'spark', x: fx0, y: fy, t: 0, s: 1.2, a: p.face > 0 ? 0 : Math.PI });
  p.kbT = .1; p.kbVx = -p.face * 90;
  return .3;
}
function lvMul() { return Math.pow(1.126, S.lv - 1); }
function xpNeed(lv) { return Math.round(60 * Math.pow(lv, 1.35)); }
const XP = { imp: 10, brute: 30, wisp: 15, legion: 4, furcas: 400, paimon: 2000 };
function gainXp(e) {
  const x = XP[e.type] || 0; if (!x) return;
  S.xp += x;
  while (S.xp >= xpNeed(S.lv) && S.lv < 666) {
    S.xp -= xpNeed(S.lv); S.lv++;
    toast(`Lên cấp ${S.lv}. Sát thương +12,6%`, 2); sfx('heal');
    if (P) { fx.push({ k: 'ring', x: P.x, y: P.y, t: 0, r: 6, c: '#ffe9a8' }); for (let i = 0; i < 16; i++) parts.push({ x: P.x + rnd(-8, 8), y: P.y - rnd(0, 26), vx: 0, vy: rnd(-70, -30), life: .9, c: '#ffe9a8', s: 1, g: 0 }); }
  }
}
function revive() {
  if (S.revives <= 0 || !P || !P.dead) return;
  const p = P; S.revives--;
  p.dead = false; p.hp = Math.max(100, p.maxHp - p.burned); p.inv = 2.5; p.vx = p.vy = 0; p.kbT = 0; p.dodgeT = 0; p.drinkT = 0;
  if (p.y > L.h - 6 || nearSpike(p.x, p.y) || spikeHit(p)) { if (p.safe) { p.x = p.safe.x; p.y = p.safe.y; } }
  for (const e of E) if (!e.dead && !e.boss && Math.hypot(e.x - p.x, e.y - p.y) < 110) { e.kb = sgn(e.x - p.x || 1) * 260; e.stun = 1.2; if (!e.fly) e.vy = -200; }
  proj = proj.filter(b => b.team === 'p');
  hidePanel(); S.scene = 'play'; setCtl(true);
  S.flash = .6; shake(8); sfx('summon'); hitstop(.15);
  fx.push({ k: 'ring', x: p.x, y: p.y, t: 0, r: 10, c: '#ffffff' });
  for (let i = 0; i < 30; i++) parts.push({ x: p.x + rnd(-6, 6), y: p.y - rnd(0, 26), vx: rnd(-80, 80), vy: rnd(-120, -20), life: .9, c: i % 2 ? '#ffffff' : '#ffe9a8', s: 1, g: 0 });
  banner('Hồi sinh', `Còn ${S.revives} lần hồi sinh tại chỗ ở tầng này`, 2);
  save();
}
function bagPanel() {
  if (!P || P.dead) return;
  S.scene = 'bag'; setCtl(false);
  const need = xpNeed(S.lv), pct = Math.round(S.xp / need * 100);
  const gear = [['Kiếm dày', 'sword'], ['Cung', 'bow'], ['Hộ giá', 'hg'], ['Áo giáp', 'armor'], ['Giày', 'boots']]
    .map(([n, k]) => `<span style="color:${TC[S.tiers[k]]}">${n} ${TN[S.tiers[k]]}</span>`).join(' · ');
  showPanel(`<div class="card"><h2>Túi đồ</h2>
    <p><b>Cấp ${S.lv}</b> · ${S.xp}/${need} kinh nghiệm · sát thương ×${lvMul().toFixed(2)}</p>
    <div style="height:8px;background:#200607;border-radius:4px;overflow:hidden;margin:4px 0 8px"><div style="height:100%;width:${pct}%;background:#d9a646"></div></div>
    <p>Máu ${Math.floor(P.hp / 100)}/${maxBars()} vạch · Bình máu ${P.flasks}/3 · Hồi sinh tại chỗ còn ${S.revives}/2 · Tro linh hồn ${S.ash}</p>
    <p class="small">${gear}</p>
    <p class="small">${S.captured ? 'Quỷ đã thu phục: Furcas.' : 'Chưa thu phục quỷ nào.'}${S.dmgMul > 1 ? ' Đang mang Chĩa Tàn Nhẫn: +30% sát thương, không thể hồi máu.' : ''}</p>
    <div style="border:1px solid #5a2a6a;border-radius:10px;padding:10px 12px;margin-top:10px;background:#1d0820">
      <div style="font:700 20px 'Cormorant Garamond',serif;color:#d9a0ff">Sách cấm</div>
      <p class="small">Đốt máu để gọi quỷ đánh thay. Còn ${5 - P.summons}/5 lần trong trận này. Máu đã đốt: ${Math.round(P.burned / 100)} vạch.</p>
      <div class="row"><button class="m" data-act="bag-book" style="background:#4a1a52;border-color:#a060c0">Mở Sách cấm</button></div>
    </div>
    <div class="row"><button class="m gold" data-act="bag-close">Đóng túi</button></div></div>`);
}
