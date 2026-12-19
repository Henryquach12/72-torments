// Điều khiển nhân vật chính: đi/chạy, nhảy (coyote + đệm nhảy + nhảy thấp khi thả sớm), lướt né bất tử,
// combo Kiếm dày 3 đòn theo sự kiện clip, Cung giữ bắn tăng tốc, Hộ giá gọi gươm từ trời, khiên (đỡ / phản đòn),
// bình máu, trúng đòn, chết. Số liệu lấy từ Torments.Core.Rules.
using System;
using System.Collections.Generic;
using UnityEngine;
using Torments.Core;

namespace Torments.Game
{
    public enum PState { Move, Attack, Dash, Block, Heal, Cast, Hurt, Dead }

    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D), typeof(Health))]
    public class PlayerController : MonoBehaviour, IDamageable
    {
        [Header("Hình")]
        public IHeroAnim anim;                // AnimatorBridge (Animator của Unity) hoặc SpriteAnimator, gán ở bootstrap
        public Transform visual;              // con chứa SpriteRenderer, lật bằng scale.x

        [Header("Di chuyển")]
        public float runSpeed = 4.6f;
        public float accel = 60f, decel = 70f, airAccel = 40f;
        public float jumpVelocity = 10.5f;
        public float gravityScale = 3.2f;
        public float fallGravityMul = 1.5f;
        public float lowJumpMul = 2.2f;
        public float maxFall = 18f;
        public float coyoteTime = 0.1f, jumpBuffer = 0.12f;

        [Header("Lướt né")]
        public float dashSpeed = 11f, dashTime = 0.24f;

        [Header("Trang bị (tạm cho bản thử, sau này lấy từ save)")]
        public WeaponKind weapon = WeaponKind.KiemDay;
        public Rarity swordTier = Rarity.Thuong, bowTier = Rarity.Thuong, hgTier = Rarity.Thuong;
        public int level = 1;

        [Header("Đánh")]
        public Vector2 swordBox = new Vector2(1.7f, 1.5f);
        public Vector2 swordOffset = new Vector2(0.95f, 0.85f);
        public LayerMask hitMask = ~0;
        public GameObject arrowPrefab;        // gán ở bootstrap
        public GameObject hgSwordPrefab;

        public int Facing { get; private set; } = 1;
        public PState State => _state;
        public bool Grounded => _grounded;
        public int FlasksLeft => _flasks;
        public float HgCooldownLeft => _hgCd;
        public float HgCooldown => Rules.HgCooldown[(int)hgTier];
        public bool Alive => _hp.Alive;
        public Health Hp => _hp;

        public event Action OnDeath;

        Rigidbody2D _rb;
        Health _hp;
        PState _state;
        bool _grounded;
        float _coyote, _jumpBuf, _attackBuf;
        float _stateTime, _dashCd, _swapCd, _hgCd, _hurtTime;
        int _combo;                // 0,1,2 đòn trong chuỗi
        bool _hitboxOn, _canChain, _canDodgeCancel;
        readonly HashSet<IDamageable> _hitThisSwing = new HashSet<IDamageable>();
        float _blockStart;
        bool _healApplied;
        int _flasks = Rules.FlasksPerFloor;
        float _bowHold, _bowNext;
        Rng _rng = new Rng(12345);

        void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _hp = GetComponent<Health>();
            _rb.gravityScale = gravityScale;
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _hp.ResetTo(Rules.MaxBars(level, null) * Rules.HpPerBar);
            _hp.OnDied += Die;
        }

        void OnEnable()
        {
            if (anim != null) { anim.OnEvent += OnAnimEvent; anim.OnFinished += OnAnimFinished; }
        }

        void OnDisable()
        {
            if (anim != null) { anim.OnEvent -= OnAnimEvent; anim.OnFinished -= OnAnimFinished; }
        }

        float LevelMul => Rules.LevelMultiplier(level);
        float MoveMul => 1f + Rules.HgMoveBonus[(int)hgTier];

        void Update()
        {
            // Đệm input chạy theo thời gian thật để không mất nút khi đang hit-stop.
            float udt = Time.unscaledDeltaTime;
            if (GameInput.Pressed(Btn.Jump)) _jumpBuf = jumpBuffer; else _jumpBuf -= udt;
            if (GameInput.Pressed(Btn.Attack)) _attackBuf = 0.25f; else _attackBuf -= udt;

            float dt = GameFeel.Delta;
            bool sim = !GameFeel.Stopped;
            if (_rb.simulated != sim) _rb.simulated = sim;
            if (dt <= 0) return;

            anim?.Tick(dt);
            _stateTime += dt;
            _dashCd -= dt; _swapCd -= dt; _hgCd -= dt; _bowNext -= dt;
            CheckGround();
            if (_grounded) _coyote = coyoteTime; else _coyote -= dt;

            switch (_state)
            {
                case PState.Move: UpdateMove(dt); break;
                case PState.Attack: UpdateAttack(dt); break;
                case PState.Dash: UpdateDash(dt); break;
                case PState.Block: UpdateBlock(dt); break;
                case PState.Heal: UpdateHeal(dt); break;
                case PState.Cast: UpdateCast(dt); break;
                case PState.Hurt: UpdateHurt(dt); break;
                case PState.Dead: Horizontal(0, decel, dt); break;
            }
            ApplyGravity();
            TouchControls.SkillAvailable = weapon == WeaponKind.HoGia || swordTier >= Rarity.Hiem || bowTier >= Rarity.AnhHung;
            TouchControls.SkillFill = weapon == WeaponKind.HoGia ? 1f - Mathf.Clamp01(_hgCd / HgCooldown) : 1f;
        }

        // ---------- trạng thái ----------

        void UpdateMove(float dt)
        {
            float x = GameInput.Move;
            if (Mathf.Abs(x) > 0.1f) Facing = x > 0 ? 1 : -1;
            Horizontal(x * runSpeed * MoveMul, _grounded ? (Mathf.Abs(x) > 0.1f ? accel : decel) : airAccel, dt);
            TryJump();
            if (GameInput.Pressed(Btn.Dash) && _dashCd <= 0) { StartDash(); return; }
            if (GameInput.Pressed(Btn.Block) && _grounded) { StartBlock(); return; }
            if (GameInput.Pressed(Btn.Flask) && _grounded && _flasks > 0) { StartHeal(); return; }
            if (GameInput.Pressed(Btn.Swap) && _swapCd <= 0) { Swap(); }
            if (GameInput.Pressed(Btn.Skill)) TrySkill();

            switch (weapon)
            {
                case WeaponKind.KiemDay:
                    if (_attackBuf > 0) { _attackBuf = 0; _combo = 0; StartSwing(); return; }
                    break;
                case WeaponKind.Cung:
                    if (GameInput.Held(Btn.Attack) && _grounded) { UpdateBow(dt); return; }
                    if (_bowHold > 0 && anim != null) anim.speed = 1f;
                    _bowHold = 0;
                    break;
                case WeaponKind.HoGia:
                    if (_attackBuf > 0 && _hgCd <= 0) { _attackBuf = 0; StartCast(); return; }
                    break;
            }
            LocomotionAnim(x);
            FaceVisual();
        }

        void LocomotionAnim(float x)
        {
            if (anim == null) return;
            if (!_grounded)
            {
                if (_rb.linearVelocity.y > 2f) PlayAny("jump_up");
                else if (_rb.linearVelocity.y > -2f) PlayAny("jump_apex");
                else PlayAny("jump_fall");
            }
            else if (Mathf.Abs(_rb.linearVelocity.x) > 0.4f) PlayAny(Mathf.Abs(x) > 0.6f ? "run" : "walk", "run");
            else PlayAny("idle");
        }

        void TryJump()
        {
            if (_jumpBuf > 0 && _coyote > 0)
            {
                _jumpBuf = 0; _coyote = 0;
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpVelocity);
                anim?.Play("jump_up", true);
            }
        }

        // Kiếm dày: mỗi đòn là một clip; chuyển đòn sau ở cancel_window, lướt né được từ dodge_cancel.
        static readonly string[][] ComboClips =
        {
            new[] { "combo1", "attack" },
            new[] { "combo2", "attack" },
            new[] { "combo3", "attack" },
        };

        void StartSwing()
        {
            _state = PState.Attack; _stateTime = 0;
            _hitboxOn = false; _canChain = false; _canDodgeCancel = false;
            _hitThisSwing.Clear();
            float x = GameInput.Move;
            if (Mathf.Abs(x) > 0.1f) Facing = x > 0 ? 1 : -1;
            FaceVisual();
            if (anim != null)
            {
                anim.speed = Rules.SwordInterval / Combat.SwordInterval(swordTier);
                PlayAny(true, ComboClips[_combo]);
            }
            // nhích người về trước một chút cho đầm
            _rb.linearVelocity = new Vector2(Facing * (_combo == 2 ? 3.5f : 2.2f), _rb.linearVelocity.y);
        }

        void UpdateAttack(float dt)
        {
            Horizontal(0, _grounded ? 18f : 6f, dt);
            if (_hitboxOn) SwordHitbox();
            if (_canDodgeCancel && GameInput.Pressed(Btn.Dash) && _dashCd <= 0) { EndAttack(); StartDash(); return; }
            if (_canChain && _attackBuf > 0 && _combo < 2) { _attackBuf = 0; _combo++; StartSwing(); return; }
            if (anim == null && _stateTime > Combat.SwordInterval(swordTier)) EndAttack();
        }

        void EndAttack()
        {
            _hitboxOn = false; _state = PState.Move; _stateTime = 0;
            if (anim != null) anim.speed = 1f;
        }

        void SwordHitbox()
        {
            var center = (Vector2)transform.position + new Vector2(swordOffset.x * Facing, swordOffset.y);
            var hits = Physics2D.OverlapBoxAll(center, swordBox, 0, hitMask);
            foreach (var h in hits)
            {
                var d = h.GetComponentInParent<IDamageable>();
                if (d == null || ReferenceEquals(d, this) || !d.Alive || _hitThisSwing.Contains(d)) continue;
                _hitThisSwing.Add(d);
                var roll = Combat.RollSword(swordTier, _rng, LevelMul);
                var info = new DamageInfo
                {
                    amount = roll.Damage, crit = roll.Crit, bleed = roll.Bleed, tier = swordTier,
                    source = transform.position, knockback = _combo == 2 ? 5f : 2.5f, attacker = gameObject
                };
                float lost = d.TakeHit(info);
                if (lost > 0)
                {
                    float stop = roll.Crit ? 0.2f : (_combo == 2 ? 0.14f : 0.09f);
                    GameFeel.HitStop(stop);
                    GameFeel.Shake(roll.Crit ? 0.18f : (_combo == 2 ? 0.12f : 0.06f), roll.Crit ? 0.25f : 0.15f);
                    FloatingText.Spawn(h.bounds.center + Vector3.up * 0.6f, Mathf.RoundToInt(lost).ToString(), roll.Crit);
                }
            }
        }

        // Cung: đứng yên khi bắn, tốc độ tăng dần khi giữ (Rules.BowRamp*).
        void UpdateBow(float dt)
        {
            Horizontal(0, decel, dt);
            _bowHold += dt;
            FaceVisual();
            if (_bowHold <= dt) PlayAny(true, "draw", "idle");
            if (_bowNext <= 0)
            {
                _bowNext = Combat.BowInterval(bowTier, _bowHold);
                FireArrow();
                if (anim != null && anim.Has("quick_shot"))
                {
                    // clip bắn khớp nhịp bắn hiện tại (nhanh dần khi giữ)
                    float len = anim.ClipLength("quick_shot");
                    anim.speed = len > 0 ? len / Mathf.Max(0.05f, _bowNext) : 1f;
                    anim.Play("quick_shot", true);
                }
            }
        }

        void FireArrow()
        {
            float dmg = Combat.BowHit(bowTier) * LevelMul;
            var pos = (Vector2)transform.position + new Vector2(0.7f * Facing, 1.05f);
            Projectile.Fire(arrowPrefab, pos, new Vector2(Facing * 16f, 0), new DamageInfo
            {
                amount = dmg, tier = bowTier, source = transform.position, knockback = 0.6f, attacker = gameObject
            }, hitMask, gameObject);
        }

        // Hộ giá: tư thế triệu hồi (bất tử trong lúc gọi), thanh gươm khổng lồ cắm từ trời xuống, 5 đợt lan.
        void StartCast()
        {
            _state = PState.Cast; _stateTime = 0;
            _hp.invulnLeft = Mathf.Max(_hp.invulnLeft, 1.2f);
            _hgCd = HgCooldown;
            _hgSummoned = false;
            if (!PlayAny(true, "cast")) { PlayAny(true, "idle"); SummonHg(); }
        }

        bool _hgSummoned;
        void SummonHg()
        {
            if (_hgSummoned) return;
            _hgSummoned = true;
            HgSword.Summon(hgSwordPrefab, this, Combat.HgWaveDamage(hgTier) * LevelMul, hgTier, hitMask);
        }

        void UpdateCast(float dt)
        {
            Horizontal(0, decel, dt);
            if (!_hgSummoned && _stateTime > 0.6f) SummonHg();   // dự phòng nếu clip thiếu sự kiện
            if ((anim == null || anim.Current != "cast") && _stateTime > 0.8f) { _state = PState.Move; _stateTime = 0; }
        }

        void TrySkill()
        {
            // Kỹ năng bấm theo bậc (đập đất Hiếm, mưa tên Anh hùng, khiên máu...) làm ở M4/M5.
        }

        void Swap()
        {
            weapon = (WeaponKind)(((int)weapon + 1) % 3);
            _swapCd = Rules.SwapCooldown[(int)hgTier];
            _bowHold = 0;
        }

        void StartDash()
        {
            _state = PState.Dash; _stateTime = 0;
            _dashCd = Rules.DodgeCooldown[(int)hgTier];
            float x = GameInput.Move;
            if (Mathf.Abs(x) > 0.1f) Facing = x > 0 ? 1 : -1;
            FaceVisual();
            _hp.invulnLeft = Mathf.Max(_hp.invulnLeft, dashTime);
            if (!PlayAny(true, _grounded ? "dash" : "air_dash", "dash")) PlayAny("run");
        }

        void UpdateDash(float dt)
        {
            _rb.linearVelocity = new Vector2(Facing * dashSpeed * MoveMul, _grounded ? _rb.linearVelocity.y : Mathf.Max(_rb.linearVelocity.y, 0) * 0.3f);
            if (_stateTime >= dashTime)
            {
                _state = PState.Move; _stateTime = 0;
                _rb.linearVelocity = new Vector2(Facing * runSpeed * 0.6f, _rb.linearVelocity.y);
            }
        }

        // Khiên: bấm đúng lúc (0,22 giây đầu) là phản đòn; giữ là đỡ phía trước, nhận 30% sát thương.
        void StartBlock()
        {
            _state = PState.Block; _stateTime = 0; _blockStart = Time.time;
            if (!PlayAny(true, "block_ready")) PlayAny("idle");
        }

        void UpdateBlock(float dt)
        {
            Horizontal(0, decel * 2, dt);
            if (_stateTime > 0.15f && anim != null && anim.Current == "block_ready") PlayAny("block_hold");
            if (!GameInput.Held(Btn.Block) && _stateTime > Rules.ParryWindow) { _state = PState.Move; _stateTime = 0; }
        }

        bool InParryWindow => _state == PState.Block && _stateTime <= Rules.ParryWindow;

        void StartHeal()
        {
            _state = PState.Heal; _stateTime = 0; _healApplied = false;
            _flasks--;
            if (!PlayAny(true, "heal")) PlayAny("idle");
        }

        void UpdateHeal(float dt)
        {
            Horizontal(GameInput.Move * runSpeed * 0.3f, decel, dt);
            if (!_healApplied && _stateTime >= Rules.FlaskDrinkSeconds) ApplyHeal();
            if (_stateTime >= Mathf.Max(Rules.FlaskDrinkSeconds + 0.15f, anim != null && anim.Current == "heal" && !anim.Done ? 99f : 0f))
            { _state = PState.Move; _stateTime = 0; }
        }

        void ApplyHeal()
        {
            if (_healApplied) return;
            _healApplied = true;
            _hp.Heal(_hp.max * Rules.FlaskHealFraction);
        }

        public void RefillFlasks(int bonus = 0) { _flasks = Rules.FlasksPerFloor + bonus; }

        void UpdateHurt(float dt)
        {
            Horizontal(0, 12f, dt);
            if (_stateTime >= _hurtTime) { _state = PState.Move; _stateTime = 0; }
        }

        void Die()
        {
            _state = PState.Dead; _stateTime = 0;
            if (!PlayAny(true, "death")) PlayAny("idle");
            OnDeath?.Invoke();
        }

        /// Hồi sinh tại chỗ (tối đa 2 lần mỗi tầng, đếm ở FloorRun): đầy máu, bất tử 2,5 giây.
        public void ReviveHere(float hpFraction = 1f)
        {
            _hp.current = _hp.max * hpFraction;
            _hp.invulnLeft = 2.5f;
            _hp.dot = default;
            _state = PState.Move; _stateTime = 0;
            PlayAny(true, "idle");
        }

        // ---------- nhận đòn ----------

        public float TakeHit(DamageInfo info)
        {
            if (!_hp.Alive) return 0;
            if (_hp.Invulnerable) return 0;
            bool fromFront = Mathf.Sign(info.source.x - transform.position.x) == Facing;
            if (_state == PState.Block && fromFront && !info.unblockable)
            {
                if (InParryWindow && !info.noParry)
                {
                    // Phản đòn: không mất máu, kẻ đánh bị khựng và ăn nhát phản 150% đòn Kiếm dày.
                    PlayAny(true, "parry", "block_hold");
                    GameFeel.HitStop(0.12f); GameFeel.Shake(0.1f, 0.15f);
                    var target = info.attacker != null ? info.attacker.GetComponentInParent<IDamageable>() : null;
                    if (target != null && target.Alive)
                        target.TakeHit(new DamageInfo { amount = Combat.SwordHit(swordTier) * Rules.ParryCounterRatio * LevelMul, tier = swordTier, source = transform.position, knockback = 3f, attacker = gameObject, stagger = 0.6f });
                    return 0;
                }
                float lostG = _hp.Apply(info.amount * Rules.GuardDamageTaken, info);
                _rb.linearVelocity = new Vector2(-Facing * 2f, _rb.linearVelocity.y);
                return lostG;
            }
            if (_state == PState.Heal && !_healApplied) { } // bị ngắt khi uống: mất bình
            float lost = _hp.Apply(info.amount, info);
            if (lost > 0 && _hp.Alive)
            {
                EndAttack();
                _state = PState.Hurt; _stateTime = 0; _hurtTime = 0.35f;
                _hp.invulnLeft = 0.6f;
                float dir = Mathf.Sign(transform.position.x - info.source.x);
                _rb.linearVelocity = new Vector2(dir * (3f + info.knockback), 4f);
                PlayAny(true, "hurt", "idle");
                GameFeel.HitStop(0.07f); GameFeel.Shake(0.12f, 0.2f);
            }
            return lost;
        }

        // ---------- sự kiện clip ----------

        void OnAnimEvent(string e)
        {
            switch (e)
            {
                case "hitbox_on": _hitboxOn = true; break;
                case "hitbox_off": _hitboxOn = false; break;
                case "dodge_cancel": _canDodgeCancel = true; break;
                case "cancel_window": _canChain = true; _canDodgeCancel = true; break;
                case "cast_release": if (_state == PState.Cast) SummonHg(); break;
                // heal_apply của clip (0,3 giây) bỏ qua: thiết kế hồi máu ở mốc uống 0,55 giây.
            }
        }

        void OnAnimFinished(string clip)
        {
            if (_state == PState.Attack) EndAttack();
            else if (_state == PState.Cast) { _state = PState.Move; _stateTime = 0; }
            else if (_state == PState.Heal && _healApplied) { _state = PState.Move; _stateTime = 0; }
        }

        // ---------- tiện ích ----------

        void Horizontal(float target, float rate, float dt)
        {
            var v = _rb.linearVelocity;
            v.x = Mathf.MoveTowards(v.x, target, rate * dt);
            _rb.linearVelocity = v;
        }

        void ApplyGravity()
        {
            var v = _rb.linearVelocity;
            float g = gravityScale;
            if (v.y < 0) g *= fallGravityMul;
            else if (v.y > 0 && !GameInput.Held(Btn.Jump) && _state == PState.Move) g *= lowJumpMul;
            _rb.gravityScale = _state == PState.Dash && !_grounded ? 0.2f : g;
            if (v.y < -maxFall) { v.y = -maxFall; _rb.linearVelocity = v; }
        }

        readonly RaycastHit2D[] _groundHits = new RaycastHit2D[6];

        void CheckGround()
        {
            float bottom = GetComponent<CapsuleCollider2D>().bounds.min.y;
            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
            int n = _rb.Cast(Vector2.down, filter, _groundHits, 0.08f);
            _grounded = false;
            if (_rb.linearVelocity.y > 0.05f) return;
            for (int i = 0; i < n; i++)
            {
                var h = _groundHits[i];
                if (h.normal.y < 0.7f) continue;
                // gờ one-way đang đi xuyên qua thân: mặt gờ phải nằm ngang chân mới tính
                if (h.collider.bounds.max.y > bottom + 0.12f) continue;
                _grounded = true; return;
            }
        }

        void FaceVisual()
        {
            if (visual != null) visual.localScale = new Vector3(Facing, 1, 1);
        }

        bool PlayAny(params string[] names) => PlayAny(false, names);

        bool PlayAny(bool restart, params string[] names)
        {
            if (anim == null) return false;
            foreach (var n in names) if (anim.Has(n)) { anim.Play(n, restart); return true; }
            return false;
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position + new Vector3(swordOffset.x * Facing, swordOffset.y), swordBox);
        }
    }
}
