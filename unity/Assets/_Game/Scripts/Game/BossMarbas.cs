// Boss Marbas (tầng 7, quỷ của Ác ý). Mỗi chiêu là một dòng trong bảng: báo trước → ra đòn → hồi chiêu,
// kèm khung sprite, tween từng pha và hình vùng sát thương. Marbas chỉ có 1 khung cho mỗi động tác nên
// chuyển động được ghép bằng tween (asset gốc giữ nguyên). Số liệu theo docs/review-marbas-ai.md.
using System;
using System.Collections.Generic;
using UnityEngine;
using Torments.Core;

namespace Torments.Game
{
    public enum HitShape { Box, GroundWave, Projectile, Charge, Roar }

    [Serializable]
    public class BossMove
    {
        public string name;
        public string teleFrame, actFrame;     // tên clip cho pha báo trước và pha ra đòn
        public float minRange, maxRange;
        public float tele, active, recover;
        public HitShape shape;
        public Vector2 box, offset;            // Box/Charge: vùng sát thương theo hướng mặt
        public float dmgMul = 1f;
        public float lunge;                    // vận tốc nhích tới trong pha ra đòn
        public float speed;                    // GroundWave/Projectile/Charge
        public float waveHeight = 0.8f;
        public float shake;
        public bool phase2Only;
        public bool noParry;                   // đỡ được nhưng không phản đòn được
        public int pulses = 1;                 // số nhịp trúng trong pha ra đòn (tia: 3 nhịp 0,25 giây)
        public float hitDelay = 0.02f;         // hitbox bật sau khi vào pha ra đòn
        public string recFrame;                // khung pha hồi (null = giữ khung ra đòn)
        public float recHold = 0.3f;           // giữ khung hồi bao lâu rồi về idle
        public float knock = 2.5f;
        public float cooldown;
        public float weight = 1f;
        // tween (scale x,y; góc độ; dịch x,y) cho pha báo trước và ra đòn
        public Vector2 teleScale = Vector2.one, actScale = Vector2.one;
        public float teleRot, actRot;
        public Vector2 teleOff, actOff;
        [NonSerialized] public float cdLeft;
    }

    public class BossMarbas : Enemy
    {
        enum S { Intro, Idle, Approach, Tele, Active, Recover, Roar }

        public int floor = 7;
        public string demonKey = "demon.7";
        public float walkSpeed = 1.6f;
        public float avgCycle = 2.6f;          // giây giữa hai đòn, để quy đổi sát thương theo luật 2/3
        public float arenaMin, arenaMax;
        public List<BossMove> moves = new List<BossMove>();

        public bool Phase2 { get; private set; }
        public string CurrentMove => _move != null && (_s == S.Tele || _s == S.Active) ? _move.name : null;
        public string DisplayName => Loc.T(demonKey + ".name");
        public event Action<BossMarbas> OnPhase2;

        S _s = S.Intro;
        float _t, _gap;
        BossMove _move;
        float _speedMul = 1f;
        float _playerMaxHp = 1200;
        int _lastMoveIdx = -1;

        public void Configure(float playerMaxHp, float arenaMin, float arenaMax)
        {
            _playerMaxHp = playerMaxHp;
            this.arenaMin = arenaMin; this.arenaMax = arenaMax;
            if (moves.Count == 0) moves = DefaultMoves();
            // hộp nhận đòn đặt cứng: khung idle tính cả cột trên vai nên quá cao
            body.size = new Vector2(1.40f, 2.30f); body.offset = new Vector2(0.10f, 1.15f);
        }

        protected override void Init()
        {
            base.Init();
            isBoss = true; knockbackTaken = 0;
            rb.mass = 50f;
            if (moves.Count == 0) moves = DefaultMoves();
            _s = S.Intro; _t = 0;
            invulnerable = true;
            PlayAny(true, "roar", "idle");
            Pose(new Vector2(0.96f, 1.06f), 6f, Vector2.zero, 6f);
        }

        /// Bảng chiêu theo docs/review-marbas-ai.md (mục 2.2). Kích thước tính theo đơn vị Unity, PPU 88.
        public static List<BossMove> DefaultMoves() => new List<BossMove>
        {
            new BossMove { name = "claw_slash", teleFrame = "walk", actFrame = "claw_slash", minRange = 0, maxRange = 2.3f,
                tele = 0.50f, active = 0.12f, recover = 0.45f, recHold = 0.25f, shape = HitShape.Box, box = new Vector2(1.9f, 1.5f), offset = new Vector2(1.35f, 1.0f),
                dmgMul = 1f, knock = 2.5f, lunge = 1.7f, cooldown = 0.4f, weight = 1.4f,
                teleScale = new Vector2(1.04f, 0.95f), teleRot = 4f, teleOff = new Vector2(-0.08f, 0),
                actScale = Vector2.one, actRot = -5f, actOff = Vector2.zero },
            new BossMove { name = "pillar_sweep", teleFrame = "idle", actFrame = "pillar_sweep", minRange = 0, maxRange = 1.9f,
                tele = 0.55f, active = 0.14f, recover = 0.50f, recHold = 0.30f, shape = HitShape.Box, box = new Vector2(1.85f, 1.1f), offset = new Vector2(0.72f, 0.55f),
                dmgMul = 1.2f, knock = 3.5f, lunge = 2.5f, cooldown = 1.5f, weight = 1f,
                teleScale = new Vector2(0.96f, 1.03f), teleRot = 6f, teleOff = new Vector2(-0.12f, 0),
                actScale = Vector2.one, actRot = -4f, actOff = Vector2.zero },
            new BossMove { name = "pillar_slam", teleFrame = "idle", actFrame = "pillar_slam", minRange = 0, maxRange = 1.9f,
                tele = 0.70f, active = 0.10f, recover = 0.65f, recHold = 0.45f, hitDelay = 0f, shape = HitShape.Box, box = new Vector2(3.2f, 2.8f), offset = new Vector2(0f, 1.4f),
                dmgMul = 1.5f, knock = 4f, shake = 0.18f, noParry = true, cooldown = 3f, weight = 1f,
                teleScale = new Vector2(0.97f, 1.05f), teleRot = 8f, teleOff = new Vector2(-0.10f, 0.08f),
                actScale = Vector2.one, actRot = -3f, actOff = Vector2.zero },
            new BossMove { name = "earthquake", teleFrame = "roar", actFrame = "earthquake", minRange = 0, maxRange = 99f,
                tele = 0.75f, active = 0.10f, recover = 0.80f, recHold = 0.60f, hitDelay = 0f, shape = HitShape.GroundWave, speed = 8f, waveHeight = 0.6f,
                box = new Vector2(2.0f, 1.4f), offset = new Vector2(0.9f, 0.7f),
                dmgMul = 1f, knock = 3f, shake = 0.30f, noParry = true, cooldown = 4f, weight = 0.9f,
                teleScale = new Vector2(0.96f, 1.06f), teleRot = 6f, teleOff = new Vector2(0, 0.12f),
                actScale = Vector2.one, actRot = -2f, actOff = Vector2.zero },
            // tia in sẵn trong khung: hitbox không vượt 3,55; pha hồi phải rời khung energy_blast ngay (đi qua defend)
            new BossMove { name = "energy_blast", teleFrame = "defend", actFrame = "energy_blast", recFrame = "defend", minRange = 1.2f, maxRange = 3.5f,
                tele = 0.85f, active = 0.75f, recover = 0.45f, recHold = 0.25f, hitDelay = 0.05f, pulses = 3, shape = HitShape.Box,
                box = new Vector2(2.7f, 0.8f), offset = new Vector2(2.2f, 1.15f),
                dmgMul = 0.5f, knock = 1.5f, noParry = true, cooldown = 3f, weight = 1.1f,
                teleScale = Vector2.one, teleRot = 5f, teleOff = new Vector2(-0.08f, 0),
                actScale = new Vector2(0.96f, 1.04f), actRot = 0, actOff = new Vector2(-0.05f, 0) },
            // hộp khiên thấp hơn gờ giữa (1,6) để đứng trên gờ là né được
            new BossMove { name = "shield_charge", teleFrame = "shield_charge", actFrame = "shield_charge", minRange = 3.5f, maxRange = 99f,
                tele = 0.60f, active = 1.40f, recover = 0.45f, recHold = 0.20f, hitDelay = 0f, shape = HitShape.Charge, speed = 9f,
                box = new Vector2(0.9f, 1.45f), offset = new Vector2(1.1f, 0.78f),
                dmgMul = 1.3f, knock = 5f, shake = 0.1f, cooldown = 4.5f, weight = 1.2f,
                teleScale = new Vector2(0.95f, 1.05f), teleRot = 5f, teleOff = new Vector2(-0.15f, 0),
                actScale = new Vector2(1.03f, 0.97f), actRot = -6f, actOff = Vector2.zero },
        };

        float Damage(BossMove m) => (float)Foes.BossHit(_playerMaxHp, avgCycle, m.dmgMul);

        protected override void Think(float dt)
        {
            float sdt = dt * _speedMul;
            _t += sdt;
            foreach (var m in moves) m.cdLeft -= sdt;

            if (!Phase2 && Hp.Fraction <= 0.5f && _s != S.Active && _s != S.Roar) { StartRoar(); return; }

            switch (_s)
            {
                case S.Intro:
                    HorizontalStop(dt, 30f);
                    if (_t >= 1.2f) { invulnerable = false; PlayAny(true, "idle"); GoIdle(0.4f); }
                    break;

                case S.Roar:
                    HorizontalStop(dt, 30f);
                    if (_t >= 0.3f && _t - sdt < 0.3f) { FlashWhite(0.05f); PlayAny(true, "roar"); Pose(new Vector2(1.02f, 1.06f), 4f, new Vector2(0, 0.05f), 15f); GameFeel.Shake(0.15f, 0.6f); PushPlayer(); }
                    if (_t >= 1.2f && _t - sdt < 1.2f) { PlayAny(true, "idle"); PoseNeutral(8f); }
                    if (_t >= 1.5f) { invulnerable = false; GoIdle(0.3f); }
                    break;

                case S.Idle:
                    HorizontalStop(dt, 30f);
                    Pose(new Vector2(1f, 1f + 0.005f + 0.005f * Mathf.Sin(_t * Mathf.PI * 2f / 1.6f)), 0, Vector2.zero, 8f);
                    if (player == null || !player.Alive) break;
                    FacePlayer();
                    if (_t >= _gap)
                    {
                        var m = Pick();
                        if (m != null) StartMove(m);
                        else { _s = S.Approach; _t = 0; PlayAny(true, "idle"); }
                    }
                    break;

                case S.Approach:
                    if (player == null || !player.Alive) { GoIdle(0.5f); break; }
                    FacePlayer();
                    // đi bằng khung idle (khung walk không có cột đá), nhún và nghiêng theo bước
                    Walk(Facing * (Phase2 ? 1.85f : walkSpeed), dt);
                    Pose(Vector2.one, 1.5f * Mathf.Sin(Mathf.PI * _t / 0.5f), new Vector2(0, 0.02f * Mathf.Abs(Mathf.Sin(Mathf.PI * _t / 0.5f))), 20f);
                    var mm = Pick();
                    if (mm != null) StartMove(mm);
                    else if (_t > 2.5f) GoIdle(0.2f);
                    break;

                case S.Tele:
                    HorizontalStop(dt, 30f);
                    if (_t >= _move.tele) StartActive();
                    break;

                case S.Active:
                    UpdateActive(dt);
                    break;

                case S.Recover:
                    HorizontalStop(dt, _move.shape == HitShape.Charge ? 40f : 12f);
                    if (_t >= _move.recHold && _t - sdt < _move.recHold) { PlayAny(true, "idle"); PoseNeutral(10f); }
                    if (_t >= _move.recover) GoIdle(Phase2 ? UnityEngine.Random.Range(0.45f, 0.8f) : UnityEngine.Random.Range(0.7f, 1.1f));
                    break;
            }
        }

        BossMove Pick()
        {
            float d = DistToPlayer, total = 0;
            var ok = new List<int>();
            for (int i = 0; i < moves.Count; i++)
            {
                var m = moves[i];
                if (m.phase2Only && !Phase2) continue;
                if (m.cdLeft > 0 || d < m.minRange || d > m.maxRange) continue;
                ok.Add(i); total += m.weight * (i == _lastMoveIdx ? 0.35f : 1f);
            }
            if (ok.Count == 0) return null;
            float r = UnityEngine.Random.value * total;
            foreach (int i in ok)
            {
                r -= moves[i].weight * (i == _lastMoveIdx ? 0.35f : 1f);
                if (r <= 0) { _lastMoveIdx = i; return moves[i]; }
            }
            _lastMoveIdx = ok[ok.Count - 1];
            return moves[_lastMoveIdx];
        }

        void StartMove(BossMove m)
        {
            _move = m; _s = S.Tele; _t = 0;
            hitLanded = false;
            FacePlayer();
            m.cdLeft = m.cooldown;
            if (anim != null) { anim.speed = _speedMul; PlayAny(true, m.teleFrame, "idle"); }
            Telegraph(m.tele / _speedMul);
            Pose(m.teleScale, m.teleRot, m.teleOff, 10f);
        }

        float _chargeDir, _chargeStartX;
        int _pulse;

        void StartActive()
        {
            var m = _move;
            _s = S.Active; _t = 0; _pulse = 0;
            Telegraph(0);
            FlashWhite(0.05f);
            PlayAny(true, m.actFrame, "idle");
            Pose(m.actScale, m.actRot, m.actOff, 30f);
            Punch(new Vector2(1.06f, 0.95f));
            if (m.shake > 0) GameFeel.Shake(m.shake, 0.3f);
            if (m.lunge > 0) rb.linearVelocity = new Vector2(Facing * m.lunge, rb.linearVelocity.y);
            switch (m.shape)
            {
                case HitShape.GroundWave:
                    float sp = m.speed * (Phase2 ? 9f / 8f : 1f);
                    GroundWave.Spawn(new Vector2(transform.position.x + 1.2f, transform.position.y), +1, sp, m.waveHeight, Damage(m), gameObject, arenaMax);
                    GroundWave.Spawn(new Vector2(transform.position.x - 1.2f, transform.position.y), -1, sp, m.waveHeight, Damage(m), gameObject, arenaMin);
                    break;
                case HitShape.Charge:
                    _chargeDir = Facing; _chargeStartX = player != null ? player.transform.position.x : transform.position.x;
                    break;
            }
        }

        void UpdateActive(float dt)
        {
            var m = _move;
            // nhịp trúng: tia 3 nhịp 0,25 giây, mỗi nhịp được trúng lại một lần
            int pulse = m.pulses > 1 ? Mathf.Min(m.pulses - 1, (int)((_t - m.hitDelay) / 0.25f)) : 0;
            if (pulse > _pulse) { _pulse = pulse; hitLanded = false; }
            bool hitOn = _t >= m.hitDelay && (m.pulses <= 1 || _t < m.hitDelay + 0.25f * m.pulses);
            switch (m.shape)
            {
                case HitShape.Box:
                case HitShape.GroundWave:
                    HorizontalStop(dt, 10f);
                    if (hitOn) HitBox(m.offset, m.box, Damage(m), m.knock, false, m.noParry);
                    break;
                case HitShape.Charge:
                    float spd = m.speed * (Phase2 ? 10.5f / 9f : 1f);
                    rb.linearVelocity = new Vector2(_chargeDir * spd, rb.linearVelocity.y);
                    visual.localPosition += new Vector3(0, 0.023f * Mathf.Abs(Mathf.Sin(Mathf.PI * _t / 0.12f)), 0);
                    HitBox(m.offset, m.box, Damage(m), m.knock, false, m.noParry);
                    float x = transform.position.x;
                    if ((_chargeDir > 0 && x >= arenaMax - 1.2f) || (_chargeDir < 0 && x <= arenaMin + 1.2f))
                    {
                        // húc tường: rung, tự khựng 0,5 giây (cửa sổ phạt cho người chơi)
                        rb.linearVelocity = Vector2.zero;
                        GameFeel.Shake(0.12f, 0.15f);
                        Punch(new Vector2(0.90f, 1.08f));
                        EndActive();
                        stagger = 0.5f; OnStaggered();
                        return;
                    }
                    if ((x - _chargeStartX) * _chargeDir > 2.5f) { EndActive(); return; }   // đã vượt qua người chơi 2,5
                    break;
            }
            if (_t >= m.active) EndActive();
        }

        void EndActive()
        {
            _s = S.Recover; _t = 0;
            hitLanded = true;
            if (!string.IsNullOrEmpty(_move.recFrame)) PlayAny(true, _move.recFrame);
            Pose(Vector2.one, _move.shape == HitShape.Charge ? 4f : -2f, Vector2.zero, 8f);
            if (_move.shape == HitShape.Charge) rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.3f, rb.linearVelocity.y);
        }

        void GoIdle(float gap)
        {
            _s = S.Idle; _t = 0; _gap = gap / _speedMul;
            if (anim != null) anim.speed = 1f;
            PlayAny(true, "idle");
            PoseNeutral(8f);
        }

        void StartRoar()
        {
            Phase2 = true;
            _speedMul = 1.15f;
            _s = S.Roar; _t = 0;
            invulnerable = true;
            Telegraph(0);
            PlayAny(true, "idle");
            Pose(new Vector2(0.98f, 1.03f), 4f, Vector2.zero, 10f);
            sr.color = Color.white;
            OnPhase2?.Invoke(this);
        }

        void PushPlayer()
        {
            if (player == null) return;
            var prb = player.GetComponent<Rigidbody2D>();
            float dir = Mathf.Sign(player.transform.position.x - transform.position.x);
            if (DistToPlayer < 5f && !player.Hp.Invulnerable) prb.linearVelocity = new Vector2(dir * 6f, 3f);
        }

        protected override void OnStaggered()
        {
            // bị phản đòn: hủy chiêu đang làm, khựng 0,6 giây (Enemy.stagger) rồi hồi
            Telegraph(0);
            hitLanded = true;
            FlashWhite(0.05f);
            if (_s == S.Tele || _s == S.Active) { _s = S.Recover; _t = 0; if (_move == null) _move = moves[0]; }
            if (rb != null) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            PlayAny(true, "hurt", "idle");
            Pose(new Vector2(0.96f, 1.03f), 8f, new Vector2(-0.12f, 0), 25f);
        }

        protected override void OnDeath()
        {
            GameFeel.HitStop(0.3f);
            GameFeel.Shake(0.35f, 0.8f);
        }

        void OnDrawGizmosSelected()
        {
            if (_move == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position + new Vector3(_move.offset.x * Facing, _move.offset.y), _move.box);
        }
    }

    // Sóng đất của chiêu earthquake: chạy dọc mặt đất, trúng người chơi đang đứng thấp hơn đỉnh sóng.
    // Nhảy lên hoặc đứng trên gờ (cao ≥ 1,0) là né được. Hình vẽ bằng khối đá (chưa có FX trong tham-khao).
    public class GroundWave : MonoBehaviour
    {
        float _dir, _speed, _height, _damage, _limit, _life = 3f;
        GameObject _owner;
        bool _hit;
        Transform _vis;

        public static GroundWave Spawn(Vector2 pos, float dir, float speed, float height, float damage, GameObject owner, float limitX)
        {
            var go = new GameObject("GroundWave");
            go.transform.position = pos;
            var w = go.AddComponent<GroundWave>();
            w._dir = dir; w._speed = speed; w._height = height; w._damage = damage; w._owner = owner; w._limit = limitX;
            var vis = new GameObject("Vis");
            vis.transform.SetParent(go.transform, false);
            var sr = vis.AddComponent<SpriteRenderer>();
            sr.sprite = LevelBuilder.White; sr.sortingOrder = 12;
            sr.color = new Color(0.42f, 0.16f, 0.12f);
            vis.transform.localScale = new Vector3(0.7f, height, 1);
            vis.transform.localPosition = new Vector3(0, height / 2, 0);
            w._vis = vis.transform;
            return w;
        }

        void Update()
        {
            float dt = GameFeel.Delta;
            if (dt <= 0) return;
            _life -= dt;
            var p = transform.position;
            p.x += _dir * _speed * dt;
            transform.position = p;
            // nhấp nhô cho ra dáng đất trồi
            float wob = 1f + 0.18f * Mathf.Sin(Time.time * 30f);
            _vis.localScale = new Vector3(0.7f, _height * wob, 1);
            _vis.localPosition = new Vector3(0, _height * wob / 2, 0);
            if (_life <= 0 || (_dir > 0 ? p.x >= _limit : p.x <= _limit)) { Destroy(gameObject); return; }
            if (_hit) return;
            var cols = Physics2D.OverlapBoxAll(new Vector2(p.x, p.y + _height / 2), new Vector2(0.7f, _height), 0, 1 << Enemy.PlayerLayer);
            foreach (var c in cols)
            {
                var pc = c.GetComponentInParent<PlayerController>();
                if (pc == null) continue;
                // chỉ tính nếu chân người chơi thấp hơn đỉnh sóng
                if (pc.transform.position.y > p.y + _height * 0.85f) continue;
                _hit = true;
                pc.TakeHit(new DamageInfo { amount = _damage, source = p - new Vector3(_dir, 0), knockback = 2.5f, attacker = _owner });
            }
        }
    }
}
