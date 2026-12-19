'use strict';
// ================= HẰNG SỐ =================
const W = 384, H = 216, TS = 16, GRAV = 900;
const cv = document.getElementById('cv'), g = cv.getContext('2d');
g.imageSmoothingEnabled = false;
const M = [1, 1.4, 1.8, 2.0, 2.2];
const MB = [1, 1.2, 1.4, 1.5, 1.6];
const TN = ['Thường', 'Hiếm', 'Sử thi', 'Huyền thoại', 'Cấm kỵ'];
const TC = ['#bdb6ab', '#6fa8dc', '#b07de0', '#e0a33a', '#e8453a'];
const ARMOR = [2, 4, 7, 11, 16], BOOTS = [.05, .10, .15, .20, .30];
const HG_MOVE = [0, .10, .10, .15, .20], DODGE_CD = [.8, .8, .6, .5, .5], SWAP_MUL = [1, 1, .8, .8, .5];
const BOW_SPD = [1, 1.1, 1.1, 1.5, 2.0], BOW_BASE = .3, BOW_DMG = 40;
const SW_DPS = [242, 338, 502, 784, 1218], HG_DPS = [167, 233, 300, 346, 571];
const PH_MUL = [1, 1, .75, .5, .25];
const WN = { sword: 'Kiếm dày', bow: 'Cung', hg: 'Hộ giá', book: 'quỷ triệu hồi' };
const DEB = [['suyyeu', 'Suy yếu'], ['chamchap', 'Chậm chạp'], ['vogiap', 'Vỡ giáp'], ['phongan', 'Phong ấn'], ['mulua', 'Mù lòa']];
const DESC = {
  sword: ['Chí mạng 25%, một nhát chí mạng gấp 4,25 lần. Chuỗi 3 nhát, nhát thứ ba hất văng quái. Không có kỹ năng bấm.',
    'Mỗi đòn có cơ hội hồi máu: 25%, cộng 1% mỗi đòn không hồi.',
    'Kỹ năng: đập đất, sóng sát thương chạy dọc mặt sàn, đánh bật quái.',
    'Cầm thêm kiếm ốm (75% sát thương, 25% gây chảy máu). Xung kích đánh bật quái.',
    'Chém nhanh hơn 10%, tầm xa hơn, cơ hội hồi máu từ 75%. Kỹ năng: 20 nhát chém khóa chặt boss.'],
  bow: ['Giữ nút Đánh để bắn, tự nhắm kẻ địch phía trước. 0,3 giây mỗi phát, bắt đầu ở 85% tốc độ và đạt tối đa sau 0,6 giây. Không có kỹ năng.',
    'Tốc độ bắn +10%.',
    'Một quỷ nhỏ bay theo, tự bắn kẻ địch bằng 70% tốc độ của Cung.',
    'Tốc độ bắn +50%. Kỹ năng: mưa tên 3 giây, chắc chắn gây độc.',
    'Tốc độ +100%, giữ bắn tăng dần tới +125%. Quỷ lớn bắn theo, cứ 100 mũi tên lại gom thành mũi khổng lồ. 50% ghim độc.'],
  hg: ['Nút Đánh gọi gươm khổng lồ từ trời: 5 đợt sát thương lên mọi kẻ địch trên màn hình, bất tử khi gọi. Hồi 15 giây, vẫn hồi khi đổi vũ khí.',
    'Tốc độ di chuyển +10%.',
    'Né hồi nhanh hơn, đổi vũ khí nhanh hơn 20%.',
    'Gươm gây mưa độc và máu (75%). Kỹ năng: khiên máu 5 giây, chặn lượng sát thương bằng 50% máu.',
    'Gươm hồi 10 giây, gây 3 hiệu ứng xấu ngẫu nhiên. Đổi vũ khí nhanh hơn 50%. Khiên máu chặn được đòn tất sát của Paimon.'],
  armor: ARMOR.map(n => `Áo giáp: thêm ${n} vạch máu.`),
  boots: BOOTS.map(n => `Giày: tăng ${Math.round(n * 100)}% tốc độ di chuyển.`)
};
const rnd = (a, b) => a + Math.random() * (b - a);
const clamp = (v, a, b) => v < a ? a : v > b ? b : v;
const sgn = v => v < 0 ? -1 : 1;
const $ = id => document.getElementById(id);

// ================= BẢN ĐỒ =================
// # thịt đặc · = bục xương (nhảy xuyên từ dưới lên) · C bục xương mục (sập) · ^ gai · B túi thịt bật nhảy
// K đèn xương (điểm lưu) · X cổng boss · P chỗ bắt đầu · i quỷ con · b quỷ to · w quỷ bay
const MAPS = {
  climb: [
    '########################',
    '#......................#',
    '#..........X...........#',
    '#.......########.......#',
    '#......................#',
    '#......................#',
    '#===................===#',
    '#......................#',
    '#..........w...........#',
    '#......................#',
    '#.....====....====.....#',
    '#......................#',
    '#......................#',
    '#==..................==#',
    '#..........K...........#',
    '#......##########^^....#',
    '#......############....#',
    '#......................#',
    '#......................#',
    '#.CCC..............CCC.#',
    '#......................#',
    '#.......w......w.......#',
    '#......................#',
    '#......==========......#',
    '#....^^.....b....^^....#',
    '#....##############....#',
    '#......................#',
    '#......................#',
    '#===................===#',
    '#......................#',
    '#..........w...........#',
    '#.....====.....====....#',
    '#......................#',
    '#..........K...........#',
    '#B......########......B#',
    '####....########....####',
    '#......................#',
    '#......................#',
    '#.....i..........i.....#',
    '#...=======..=======...#',
    '#......................#',
    '#......................#',
    '#.==................==.#',
    '#......................#',
    '#..i................i..#',
    '#######..........#######',
    '#......................#',
    '#......................#',
    '#.......==......==.....#',
    '#......................#',
    '#......................#',
    '#.P.i............i.....#',
    '#######^^^^^^^^^^#######',
    '########################'
  ],
  furcas: [
    '########################',
    '#......................#',
    '#......................#',
    '#......................#',
    '#......................#',
    '#......................#',
    '#...====........====...#',
    '#......................#',
    '#......................#',
    '#.........====.........#',
    '#......................#',
    '#......................#',
    '#......................#',
    '########################'
  ],
  paimon: [
    '########################',
    '#......................#',
    '#......................#',
    '#......................#',
    '#......................#',
    '#......................#',
    '#......................#',
    '#........======........#',
    '#......................#',
    '#......................#',
    '#......................#',
    '#.=====..........=====.#',
    '#......................#',
    '#......................#',
    '#......................#',
    '#.......==========.....#',
    '#......................#',
    '#......................#',
    '#......................#',
    '#.=====..........=====.#',
    '#......................#',
    '#......................#',
    '#......................#',
    '########################'
  ]
};
const MPS = { climb: [{ x0: 112, y0: 800, x1: 224, y1: 800, w: 48, per: 4.5 }, { x0: 96, y0: 432, x1: 240, y1: 432, w: 48, per: 5 }] };
const SAWS = { climb: [{ cx: 192, cy: 328, ax: 110, ay: 0, sp: 1.3, r: 9 }, { cx: 192, cy: 584, ax: 120, ay: 0, sp: 1.7, r: 9 },
  { cx: 72, cy: 144, ax: 0, ay: 30, sp: 2.2, r: 8 }, { cx: 312, cy: 144, ax: 0, ay: 30, sp: 2.2, r: 8, ph: Math.PI }] };

// ================= TRẠNG THÁI =================
const S = {
  scene: 'menu', stage: null, t: 0, hitstop: 0, shake: 0, flash: 0, hurtFlash: 0, punchX: 0, punchY: 0, timers: [], fires: [],
  tiers: { sword: 0, bow: 0, hg: 0, armor: 0, boots: 0 },
  ash: 0, captured: false, outcome: null, dmgMul: 1, noHeal: false, lv: 1, xp: 0, revives: 2,
  bookIntro: false, tutorial: false, muted: false, run: null, reveal: 0, kneel: null, sigilT: 0, fightStart: null
};
let P = null, E = [], A = [], pets = [], proj = [], fx = [], parts = [], texts = [], boss = null, bg = null, room = {}, L = null;
const cam = { x: 0, y: 0 };
const embers = Array.from({ length: 34 }, () => ({ x: rnd(0, W), y: rnd(0, H), s: rnd(.3, 1), v: rnd(5, 16) }));

// ================= LƯU GAME =================
const KEY = 't72-demo-v1';
function snapshot() {
  let run = null;
  if (S.stage && P && !P.dead) {
    const st = S.scene === 'dialogue' || S.scene === 'seal' ? 'dialogue' : S.scene === 'result' ? 'result' : S.stage;
    run = { stage: st, hp: Math.round(P.hp), burned: Math.round(P.burned),
      bossHp: boss && !boss.dead ? Math.round(boss.hp) : null, bossMul: boss ? boss.mul : (room.mul || 1),
      cp: L && L.kind === 'climb' ? L.cp : null, flasks: P.flasks };
  }
  return { v: 1, tiers: S.tiers, ash: S.ash, captured: S.captured, outcome: S.outcome, dmgMul: S.dmgMul, noHeal: S.noHeal,
    bookIntro: S.bookIntro, tutorial: S.tutorial, muted: S.muted, lv: S.lv, xp: S.xp, revives: S.revives, run };
}
function save() {
  try { localStorage.setItem(KEY, JSON.stringify(snapshot())); } catch (e) {}
}
function loadData(d) {
  if (!d || d.v !== 1) return;
  Object.assign(S.tiers, d.tiers || {});
  for (const k of ['ash', 'captured', 'outcome', 'dmgMul', 'noHeal', 'bookIntro', 'tutorial', 'muted', 'lv', 'xp', 'revives', 'run']) if (k in d) S[k] = d[k];
  if (S.run && (S.run.stage === 'r1' || S.run.stage === 'r2')) S.run.stage = 'climb';
}

// ================= ÂM THANH =================
let AC = null, NB = null;
function audio() {
  if (!AC) { try { AC = new (window.AudioContext || window.webkitAudioContext)(); } catch (e) { return; } }
  if (AC.state === 'suspended') AC.resume().catch(() => {});
  if (!NB && AC) { NB = AC.createBuffer(1, AC.sampleRate * .6, AC.sampleRate); const d = NB.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1; }
}
function tone(f, d, type, v, slide) {
  if (!AC || S.muted) return;
  const t = AC.currentTime, o = AC.createOscillator(), gn = AC.createGain();
  o.type = type || 'square'; o.frequency.setValueAtTime(f, t);
  if (slide) o.frequency.exponentialRampToValueAtTime(Math.max(20, f * slide), t + d);
  gn.gain.setValueAtTime(v || .06, t); gn.gain.exponentialRampToValueAtTime(.0001, t + d);
  o.connect(gn).connect(AC.destination); o.start(t); o.stop(t + d + .02);
}
function noise(d, v, freq, type) {
  if (!AC || S.muted || !NB) return;
  const t = AC.currentTime, s = AC.createBufferSource(), f = AC.createBiquadFilter(), gn = AC.createGain();
  s.buffer = NB; f.type = type || 'lowpass'; f.frequency.value = freq || 1200;
  gn.gain.setValueAtTime(v || .2, t); gn.gain.exponentialRampToValueAtTime(.0001, t + d);
  s.connect(f).connect(gn).connect(AC.destination); s.start(t); s.stop(t + d);
}
const SFX = {
  swing: () => noise(.12, .14, 2500, 'bandpass'),
  hit: () => { noise(.1, .4, 800); tone(90, .16, 'sine', .45, .4); tone(1800, .03, 'square', .04, .5); },
  hitBig: () => { noise(.18, .5, 600); tone(70, .24, 'sine', .55, .35); tone(160, .12, 'sawtooth', .1, .5); },
  crit: () => { noise(.3, .55, 500); tone(60, .35, 'sawtooth', .22, .35); tone(1400, .1, 'square', .06, .4); },
  arrow: () => tone(1300, .035, 'triangle', .04, .45),
  thk: () => { noise(.04, .18, 1800, 'bandpass'); tone(220, .05, 'square', .04, .5); },
  boom: () => { noise(.7, .5, 180); tone(50, .8, 'sine', .55, .35); },
  dodge: () => noise(.18, .12, 3000, 'highpass'),
  jump: () => tone(260, .08, 'triangle', .05, 1.8),
  jump2: () => { tone(380, .1, 'triangle', .05, 1.9); noise(.08, .06, 3000, 'highpass'); },
  land: () => noise(.06, .12, 400),
  boing: () => { tone(160, .3, 'sine', .25, 3); noise(.12, .15, 300); },
  swoop: () => noise(.35, .2, 1400, 'bandpass'),
  hurt: () => { tone(180, .18, 'sawtooth', .14, .5); noise(.12, .25, 500); },
  heal: () => tone(700, .16, 'sine', .05, 1.6),
  swap: () => tone(400, .06, 'square', .04, 1.5),
  stamp: () => { noise(.6, .5, 120); tone(40, 1, 'sine', .5, .5); tone(220, .5, 'triangle', .1, .5); },
  summon: () => { tone(90, .6, 'sawtooth', .12, 2); noise(.5, .15, 300); },
  ult: () => { tone(60, 1.6, 'sawtooth', .15, 3); },
  fire: () => { noise(.8, .2, 700); tone(110, .6, 'sawtooth', .06, 1.5); },
  horn: () => { tone(220, .5, 'sawtooth', .08, 1.02); tone(330, .5, 'sawtooth', .05, 1.02); }
};
function sfx(k) { const f = SFX[k]; if (f) f(); }

// ================= ĐIỀU KHIỂN =================
const input = { x: 0, y: 0, atk: false, jumpH: false, atkP: false, jumpP: false, dodgeP: false, swapP: false, skillP: false, bookP: false, pauseP: false, shield: false, shieldP: false, flaskP: false, bagP: false };
const keys = {};
const KMAP = { ArrowLeft: 'l', KeyA: 'l', ArrowRight: 'r', KeyD: 'r', ArrowUp: 'jump', KeyW: 'jump', Space: 'jump', ArrowDown: 'down', KeyS: 'down',
  KeyJ: 'atk', KeyK: 'dodge', ShiftLeft: 'dodge', KeyL: 'skill', KeyQ: 'swap', KeyB: 'bag', KeyE: 'bag', KeyI: 'shield', KeyR: 'flask', KeyH: 'flask', Escape: 'pause', KeyP: 'pause' };
function press(k, on) {
  if (on && !keys[k]) {
    if (k === 'atk') input.atkP = true;
    if (k === 'jump') input.jumpP = true;
    if (k === 'dodge') input.dodgeP = true;
    if (k === 'swap') input.swapP = true;
    if (k === 'skill') input.skillP = true;
    if (k === 'book') input.bookP = true;
    if (k === 'shield') input.shieldP = true;
    if (k === 'flask') input.flaskP = true;
    if (k === 'bag') input.bagP = true;
    if (k === 'pause') input.pauseP = true;
  }
  keys[k] = on;
}
addEventListener('keydown', e => {
  const k = KMAP[e.code]; if (!k) return;
  if (S.scene === 'play' || k === 'pause') e.preventDefault();
  audio(); press(k, true);
});
addEventListener('keyup', e => { const k = KMAP[e.code]; if (k) press(k, false); });
const stick = { id: null, ox: 0, oy: 0, x: 0, y: 0, up: false, jumped: false };
const knob = $('knob');
$('stick').addEventListener('pointerdown', e => {
  audio(); stick.id = e.pointerId; stick.ox = e.clientX; stick.oy = e.clientY; stick.x = 0; stick.y = 0; stick.up = false; stick.jumped = false;
  $('stick').setPointerCapture(e.pointerId);
  const r = $('stick').getBoundingClientRect();
  knob.style.display = 'block'; knob.style.left = (e.clientX - r.left) + 'px'; knob.style.top = (e.clientY - r.top) + 'px';
  knob.firstElementChild.style.transform = '';
});
$('stick').addEventListener('pointermove', e => {
  if (e.pointerId !== stick.id) return;
  const dx = clamp((e.clientX - stick.ox) / 44, -1, 1), dy = clamp((e.clientY - stick.oy) / 44, -1, 1);
  stick.x = Math.abs(dx) < .25 ? 0 : dx;
  stick.y = dy > .55 ? 1 : 0;
  stick.up = dy < -.6;
  if (stick.up && !stick.jumped) { input.jumpP = true; stick.jumped = true; }
  if (dy > -.3) stick.jumped = false;
  knob.firstElementChild.style.transform = `translate(${dx * 26}px,${dy * 26}px)`;
});
const stickEnd = e => { if (e.pointerId !== stick.id) return; stick.id = null; stick.x = 0; stick.y = 0; stick.up = false; knob.style.display = 'none'; };
$('stick').addEventListener('pointerup', stickEnd);
$('stick').addEventListener('pointercancel', stickEnd);
for (const b of document.querySelectorAll('.b[data-k]')) {
  const k = b.dataset.k;
  b.addEventListener('pointerdown', e => { audio(); e.preventDefault(); b.setPointerCapture(e.pointerId); press(k, true); b.classList.add('on'); });
  const up = () => { press(k, false); b.classList.remove('on'); };
  b.addEventListener('pointerup', up); b.addEventListener('pointercancel', up);
}
function readInput() {
  const kx = (keys.r ? 1 : 0) - (keys.l ? 1 : 0);
  input.x = kx || stick.x;
  input.y = keys.down ? 1 : stick.y;
  input.atk = !!keys.atk || input.atkP;
  input.jumpH = !!keys.jump || stick.up;
  input.shield = !!keys.shield;
}
function clearPressed() { input.atkP = input.jumpP = input.dodgeP = input.swapP = input.skillP = input.bookP = input.pauseP = input.shieldP = input.flaskP = input.bagP = false; }

// ================= GIAO DIỆN =================
const panel = $('panel');
let bannerTimer = 0, toastTimer = 0;
function banner(t, s, dur) {
  const b = $('banner'); b.querySelector('.t').textContent = t; b.querySelector('.s').textContent = s || '';
  b.style.opacity = 1; bannerTimer = dur || 2.6;
}
function toast(s, dur) { const t = $('toast'); t.textContent = s; t.style.opacity = 1; toastTimer = dur || 2.2; }
function showPanel(html) { panel.innerHTML = html; panel.classList.remove('hidden'); }
function hidePanel() { panel.classList.add('hidden'); panel.innerHTML = ''; }
function setCtl(on) { $('ctl').classList.toggle('hidden', !on); }
const esc = s => String(s).replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));

function menu() {
  S.scene = 'menu'; setCtl(false); $('dlg').classList.add('hidden');
  if (S.stage && P) S.run = P.dead ? (S.fightStart ? { stage: S.fightStart.st, hp: S.fightStart.hp, burned: 0, cp: S.fightStart.cp } : null) : snapshot().run;
  const hasRun = S.run && S.run.stage;
  const where = hasRun ? ({ climb: 'Tầng 1, đường leo', boss: 'Tầng 1, trận Furcas', furcas2: 'Tầng 1, Furcas nổi giận', dialogue: 'Tầng 1, hội thoại với Furcas', result: 'Tầng 1, đã xong', paimon: 'Thử thách Paimon' }[S.run.stage] || '') : '';
  showPanel(`<div class="card">
    <h1>72 Nỗi Thống Khổ</h1>
    <p class="sub">The 72 Torments · bản demo chơi thử</p>
    <p>Nửa linh hồn của vua Solomon leo lên tầng thứ nhất để thu phục lại con quỷ đầu tiên.</p>
    <div class="row">
      ${hasRun ? `<button class="m gold" data-act="resume">Tiếp tục: ${esc(where)}</button>` : ''}
      <button class="m" data-act="floor1">Tầng 1: Furcas</button>
      <button class="m" data-act="boss1">Đánh thẳng Furcas</button>
      <button class="m" data-act="paimon">Thử thách Paimon (thu nhỏ)</button>
    </div>
    <div class="row">
      <button class="m alt" data-act="gear">Trang bị và bậc hiếm</button>
      <button class="m alt" data-act="help">Cách điều khiển</button>
      <button class="m alt" data-act="mute">Âm thanh: ${S.muted ? 'tắt' : 'bật'}</button>
    </div>
    <p class="small">Trang bị hiện tại: Kiếm dày ${TN[S.tiers.sword]}, Cung ${TN[S.tiers.bow]}, Hộ giá ${TN[S.tiers.hg]}, áo ${TN[S.tiers.armor]}, giày ${TN[S.tiers.boots]}. Game tự lưu khi tạm dừng, thoát, hoặc khi thắp đèn xương.</p>
  </div>`);
}
function gearPanel() {
  const rows = [['sword', 'Kiếm dày'], ['bow', 'Cung'], ['hg', 'Hộ giá'], ['armor', 'Áo giáp'], ['boots', 'Giày']].map(([k, n]) => `
    <div><div class="lab">${n}</div>
      <div class="tiers">${TN.map((t, i) => `<button data-act="tier" data-w="${k}" data-i="${i}" class="${S.tiers[k] === i ? 'sel' : ''}" style="border-color:${TC[i]};${S.tiers[k] === i ? 'background:' + TC[i] + '33' : ''}">${t}</button>`).join('')}</div>
      <div class="desc">${esc(DESC[k][S.tiers[k]])}</div></div>`).join('');
  showPanel(`<div class="card"><h2>Trang bị và bậc hiếm</h2>
    <p class="small">Bản demo cho phép chọn thẳng bậc hiếm để thử. Bậc cao giữ lại hiệu ứng của bậc thấp. Trong game thật, mỗi bậc chỉ bắt đầu rơi từ một tầng nhất định.</p>
    <div class="eq">${rows}</div>
    <div class="row"><button class="m" data-act="menu">Xong</button></div></div>`);
}
function helpPanel(back) {
  showPanel(`<div class="card"><h2>Cách điều khiển</h2>
    <div class="keys">
      <b>Điện thoại</b><span>Kéo nửa trái màn hình để di chuyển. Cụm nút bên phải: Nhảy (to, góc dưới), Đánh (to, bên trái nút Nhảy), Lướt né (dưới bên trái nút Đánh), Khiên (bên trái nút Đánh), Kỹ năng (trên cùng), Đổi vũ khí (góc trên bên phải). Trên cùng: Bình máu, Túi đồ, Tạm dừng.</span>
      <b>Bàn phím</b><span>A D hoặc mũi tên: di chuyển. W, Space: nhảy. J: đánh (giữ để bắn cung). K: lướt né. I: khiên (giữ để đỡ). L: kỹ năng. Q: đổi vũ khí. R: bình máu. B: túi đồ. Esc: tạm dừng.</span>
      <b>Khiên</b><span>Bấm đúng lúc đòn sắp trúng để phản đòn: không mất máu, quái bị choáng, boss bị khựng và ăn một nhát phản. Giữ nút để đỡ, chỉ mất 30% sát thương từ phía trước. Đòn tất sát không đỡ được.</span>
      <b>Bình máu</b><span>3 bình mỗi tầng, mỗi bình hồi 35% máu. Thắp đèn xương mới thì đầy lại.</span>
      <b>Túi đồ</b><span>Xem cấp độ, trang bị, tro linh hồn. Sách cấm nằm trong túi đồ.</span>
      <b>Hồi sinh</b><span>Mỗi tầng được hồi sinh ngay tại chỗ chết tối đa 2 lần.</span>
      <b>Nhảy</b><span>Bấm nhảy lần nữa trên không để nhảy đôi. Giữ hướng vào tường để bám trượt, bấm nhảy để bật tường. Giữ nút lâu thì nhảy cao hơn.</span>
      <b>Bục xương</b><span>Nhảy xuyên từ dưới lên được. Kéo joystick xuống (hoặc S) rồi nhảy để rơi xuống. Bục mục sẽ sập sau nửa giây.</span>
      <b>Né</b><span>Lướt nhanh, kể cả trên không, và không bị trúng đòn trong lúc lướt. Gai và cưa vẫn gây sát thương.</span>
      <b>Đèn xương</b><span>Chạm để lưu. Chết thì chơi lại từ đèn gần nhất.</span>
      <b>Sách cấm</b><span>Mở trong túi đồ. Đốt máu để gọi quỷ đánh thay. Máu được trả lại khi hết trận.</span>
    </div>
    <div class="row"><button class="m" data-act="${back || 'menu'}">${back ? 'Vào trận' : 'Xong'}</button></div></div>`);
}
function pausePanel() {
  S.scene = 'pause'; save();
  showPanel(`<div class="card"><h2>Tạm dừng</h2><p>Đã tự lưu. Bạn có thể thoát và quay lại sau.</p>
    <div class="row"><button class="m gold" data-act="unpause">Chơi tiếp</button>
    <button class="m alt" data-act="help-p">Cách điều khiển</button>
    <button class="m alt" data-act="mute-p">Âm thanh: ${S.muted ? 'tắt' : 'bật'}</button>
    <button class="m alt" data-act="menu">Về menu</button></div></div>`);
}
panel.addEventListener('click', e => {
  const b = e.target.closest('[data-act]'); if (!b) return;
  audio(); act(b.dataset.act, b.dataset);
});
function act(a, d) {
  if (a === 'menu') { if (S.scene === 'pause' || S.scene === 'dead') save(); menu(); }
  else if (a === 'gear') gearPanel();
  else if (a === 'help') helpPanel();
  else if (a === 'help-p') helpPanel('unpause');
  else if (a === 'mute') { S.muted = !S.muted; save(); menu(); }
  else if (a === 'mute-p') { S.muted = !S.muted; pausePanel(); }
  else if (a === 'tier') { S.tiers[d.w] = +d.i; S.run = null; S.stage = null; P = null; bg = null; L = null; save(); gearPanel(); }
  else if (a === 'floor1' || a === 'boss1') { S.revives = 2; S.ash = 0; S.outcome = null; S.dmgMul = 1; S.noHeal = false; S.captured = false; P = null; startStage(a === 'floor1' ? 'climb' : 'boss'); }
  else if (a === 'paimon') { S.revives = 2; P = null; startStage('paimon'); }
  else if (a === 'resume') resume();
  else if (a === 'unpause') { hidePanel(); S.scene = 'play'; setCtl(true); }
  else if (a === 'tut-ok') { S.tutorial = true; save(); hidePanel(); S.scene = 'play'; setCtl(true); }
  else if (a === 'book-intro-ok') { S.bookIntro = true; save(); hidePanel(); S.scene = 'play'; setCtl(true); }
  else if (a === 'book-n') { bookN = clamp(bookN + (+d.n), 1, bookMax()); bookPanel(); }
  else if (a === 'book-go') { summon(bookN); hidePanel(); S.scene = 'play'; setCtl(true); }
  else if (a === 'book-close') { hidePanel(); S.scene = 'play'; setCtl(true); }
  else if (a === 'bag-close') { hidePanel(); S.scene = 'play'; setCtl(true); }
  else if (a === 'bag-book') { hidePanel(); S.scene = 'play'; openBook(); if (S.scene === 'play') setCtl(true); }
  else if (a === 'revive') revive();
  else if (a === 'retry') retry();
}

// ================= HIỆU ỨNG CHUNG =================
function hitstop(s) { S.hitstop = Math.max(S.hitstop, s); }
function shake(n) { S.shake = Math.max(S.shake, n); }
function punch(x, y) { S.punchX = x; S.punchY = y; }
function floatText(x, y, s, c, dur, big) { texts.push({ x, y, s: String(s), c, t: dur || .8, big }); }
function puff(x, y, c, n) { for (let i = 0; i < n; i++) parts.push({ x: x + rnd(-4, 4), y: y + rnd(-4, 4), vx: rnd(-50, 50), vy: rnd(-60, 10), life: rnd(.4, .9), c, s: Math.random() < .3 ? 2 : 1, g: 40 }); }
function dust(x, y, n) { for (let i = 0; i < n; i++) parts.push({ x: x + rnd(-5, 5), y: y - 1, vx: rnd(-40, 40), vy: rnd(-30, -5), life: .35, c: '#9a5a4a', s: 1, g: 60 }); }
