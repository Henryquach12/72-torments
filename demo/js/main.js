'use strict';
// ================= VÒNG LẶP =================
let last = performance.now();
function runTimers(dt) {
  for (let i = S.timers.length - 1; i >= 0; i--) { const q = S.timers[i]; if (!q) continue; q.t -= dt; if (q.t <= 0) { S.timers.splice(i, 1); q.fn(); } }
}
function frame(now) {
  const dt = Math.min(.05, (now - last) / 1000); last = now;
  readInput();
  if (input.pauseP && S.scene === 'play') { setCtl(false); pausePanel(); }
  else if (input.pauseP && S.scene === 'pause') act('unpause');
  for (const m of embers) { m.y -= m.v * dt; m.x += Math.sin(S.t + m.v) * 4 * dt; if (m.y < -H) m.y += H * 2; }
  if (S.scene === 'play') {
    if (input.bookP) openBook();
    if (input.bagP) bagPanel();
    if (S.hitstop > 0) S.hitstop -= dt;
    else {
      if (S.reveal > 0) S.reveal -= dt;
      runTimers(dt);
      if (S.scene === 'play' && P && L) {
        S.t += dt;
        updateLevel(dt);
        const stage = S.stage;
        updatePlayer(dt);
        if (S.scene === 'play' && S.stage === stage) {
          updatePets(dt);
          for (const e of E) updateFoe(e, dt);
          for (const a of A) updateAlly(a, dt);
          updateProj(dt); updateDots(dt);
          E = E.filter(e => !e.gone); A = A.filter(a => !a.gone);
          roomLogic(dt);
          updateCam(dt);
        }
      }
    }
    updateFx(dt);
  } else if (S.scene === 'seal' || S.scene === 'dialogue' || S.scene === 'result' || S.scene === 'dead') {
    S.t += dt; S.sigilT += dt;
    runTimers(dt);
    updateFx(dt);
    if (S.scene === 'dialogue' && typeT < typeFull.length) {
      typeT = Math.min(typeFull.length, typeT + dt * 45);
      $('dlg').querySelector('.txt').textContent = typeFull.slice(0, Math.floor(typeT));
      if (typeT >= typeFull.length) showChoices();
    }
  }
  clearPressed();
  S.shake = Math.max(0, S.shake - dt * 22); S.flash = Math.max(0, S.flash - dt * 1.8); S.hurtFlash = Math.max(0, S.hurtFlash - dt * 1.5);
  S.punchX *= Math.pow(.0005, dt); S.punchY *= Math.pow(.0005, dt);
  if (bannerTimer > 0) { bannerTimer -= dt; if (bannerTimer <= 0) $('banner').style.opacity = 0; }
  if (toastTimer > 0) { toastTimer -= dt; if (toastTimer <= 0) $('toast').style.opacity = 0; }
  if (S.scene === 'play' && P) updateCooldownUI();
  render();
  requestAnimationFrame(frame);
}
let lastUi = '';
const ATK_IC = {
  sword: '<svg viewBox="0 0 24 24"><path d="M19 3l-11 11M19 3h-4M19 3v4M6 12l6 6M4 20l4-4"/></svg>',
  bow: '<svg viewBox="0 0 24 24"><path d="M6 3c8 3 8 15 0 18M6 3v18M4 12h16M17 9l3 3-3 3"/></svg>',
  hg: '<svg viewBox="0 0 24 24"><path d="M12 2v15M8 6h8M12 17l-2 4h4z"/></svg>'
};
function updateButtons() {
  if (!P) return;
  $('atkIc').innerHTML = ATK_IC[P.weapon]; $('atkIc').style.cssText = 'display:grid;place-items:center;width:100%;height:100%';
  lastUi = '';
}
function setCd(btn, v) { const c = btn.querySelector('.cd'); c.classList.toggle('hidden', !v); c.textContent = v ? v + 's' : ''; }
function updateCooldownUI() {
  const w = P.weapon, av = skillAvail(w);
  const sk = av && P.sk[w] > 0 ? Math.ceil(P.sk[w]) : 0, hg = w === 'hg' && P.hgCd > 0 ? Math.ceil(P.hgCd) : 0;
  const key = `${w}|${av}|${sk}|${hg}|${P.guarding}`;
  if (key === lastUi) return; lastUi = key;
  $('bSkill').classList.toggle('off', !av); setCd($('bSkill'), sk); setCd($('bAtk'), hg);
  $('bShield').classList.toggle('on', P.guarding);
}
function fit() {
  const s = Math.min(innerWidth / W, innerHeight / H);
  cv.style.width = Math.floor(W * s) + 'px'; cv.style.height = Math.floor(H * s) + 'px';
  const touch = matchMedia('(pointer:coarse)').matches;
  $('rotate').classList.toggle('hidden', !(touch && innerHeight > innerWidth));
}
addEventListener('resize', fit); fit();
function autoSave() { if (S.scene === 'play') { setCtl(false); pausePanel(); } else save(); }
document.addEventListener('visibilitychange', () => { if (document.hidden) autoSave(); });
addEventListener('pagehide', save);
addEventListener('blur', () => { for (const k in keys) keys[k] = false; });

function start(data) {
  let d = data;
  if (!d || !d.v) { try { d = JSON.parse(localStorage.getItem(KEY) || 'null'); } catch (e) { d = null; } }
  loadData(d);
  menu();
  requestAnimationFrame(t => { last = t; frame(t); });
}
window.claude?.hot?.snapshot?.(() => snapshot());
window.claude?.hot?.ready ? window.claude.hot.ready(start) : start(window.claude?.hot?.data ?? {});
