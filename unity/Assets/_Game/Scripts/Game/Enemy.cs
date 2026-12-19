// Phần dùng chung cho quái nhỏ và boss: máu, nhận đòn (nháy màu, bật lùi, khựng), tween tư thế bằng code
// (asset chỉ có 1 khung cho nhiều động tác nên báo trước / ra đòn / hồi chiêu được ghép bằng squash, nghiêng, dịch),
// vùng đánh trúng người chơi, chết tan thành tro (không nổ tung, đúng mức máu me đã chốt).
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Torments.Game
{
    public abstract class Enemy : MonoBehaviour, IDamageable
    {
        public const int EnemyLayer = 9, PlayerLayer = 8;
        public static readonly List<Enemy> All = new List<Enemy>();

        [Header("Hình")]
        public SpriteAnimator anim;
        public Transform visual;
        public SpriteRenderer sr;

        [Header("Chỉ số")]
        public float hitDamage = 80;
        public bool isBoss;
        public float knockbackTaken = 1f;     // 0 = không bị đánh bật (boss)

        public int Facing { get; protected set; } = -1;
        public Health Hp { get; private set; }
        public bool Alive => Hp != null && Hp.Alive;
        public event Action<Enemy> OnKilled;
        public event Action<Enemy, float> OnHurt;

        protected Rigidbody2D rb;
        protected BoxCollider2D body;
        protected PlayerController player;
        protected float stagger;              // giây bị khựng (phản đòn: boss 0,6 giây)
        protected bool hitLanded;             // một đòn chỉ trúng người chơi một lần
        protected bool invulnerable;

        // tween tư thế: giá trị hiện tại chạy dần về đích
        Vector2 _scale = Vector2.one, _scaleT = Vector2.one, _off, _offT;
        float _rot, _rotT, _rate = 18f;
        float _flash, _telegraph;
        Color _baseColor = Color.white;
        static readonly Color HitTint = new Color(1f, 0.5f, 0.5f);
        static readonly Color TeleTint = new Color(1f, 0.55f, 0.3f);

        public static void SetupLayers()
        {
            Physics2D.IgnoreLayerCollision(EnemyLayer, PlayerLayer, true);
            Physics2D.IgnoreLayerCollision(EnemyLayer, EnemyLayer, true);
        }

        public static LayerMask PlayerMask => (1 << PlayerLayer) | 1;   // người chơi + tường (layer Default)

        /// Dựng thân quái: Rigidbody, hộp va chạm theo khung idle, hình con có SpriteAnimator.
        public static T Spawn<T>(string name, SpriteClipSet set, Vector2 pos, PlayerController player, float maxHp, float bodyW = 0.6f, float bodyH = 0.85f) where T : Enemy
        {
            var go = new GameObject(name);
            go.layer = EnemyLayer;
            go.transform.position = pos;
            var rb = go.AddComponent<Rigidbody2D>();
            rb.freezeRotation = true; rb.gravityScale = 3.2f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            var col = go.AddComponent<BoxCollider2D>();
            col.sharedMaterial = new PhysicsMaterial2D("FoeNoFriction") { friction = 0, bounciness = 0 };
            var hp = go.AddComponent<Health>();
            hp.ResetTo(maxHp);

            var vis = new GameObject("Visual");
            vis.transform.SetParent(go.transform, false);
            vis.layer = EnemyLayer;
            var sr = vis.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 8;
            var anim = vis.AddComponent<SpriteAnimator>();
            if (set != null) anim.sets.Add(set);

            var e = go.AddComponent<T>();
            e.anim = anim; e.visual = vis.transform; e.sr = sr; e.player = player;
            anim.Play("idle");
            // hộp va chạm theo khung idle (pivot ở chân)
            Vector2 size = sr.sprite != null ? (Vector2)sr.sprite.bounds.size : new Vector2(1, 1.6f);
            col.size = new Vector2(size.x * bodyW, size.y * bodyH);
            col.offset = new Vector2(0, col.size.y * 0.5f);
            e.Init();
            return e;
        }

        protected virtual void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            body = GetComponent<BoxCollider2D>();
            Hp = GetComponent<Health>();
            All.Add(this);
        }

        protected virtual void OnDestroy() { All.Remove(this); }

        protected virtual void Init()
        {
            if (anim != null) anim.OnEvent += OnAnimEvent;
            Hp.OnDied += Die;
        }

        protected virtual void OnAnimEvent(string e) { }

        protected virtual void Update()
        {
            float dt = GameFeel.Delta;
            bool sim = !GameFeel.Stopped && Alive;
            if (rb.simulated != sim) rb.simulated = sim;
            TickVisual(Time.deltaTime, dt);
            if (dt <= 0 || !Alive) return;
            anim?.Tick(dt);
            if (stagger > 0) { stagger -= dt; HorizontalStop(dt, 20f); return; }
            Think(dt);
        }

        protected abstract void Think(float dt);

        // ---------- nhận đòn ----------

        public virtual float TakeHit(DamageInfo info)
        {
            if (!Alive || invulnerable) return 0;
            float lost = Hp.Apply(info.amount, info);
            if (lost <= 0) return 0;
            _flash = 0.09f;
            Punch(isBoss ? new Vector2(1.03f, 0.98f) : new Vector2(1.08f, 0.92f));
            if (knockbackTaken > 0 && info.knockback > 0)
            {
                float dir = Mathf.Sign(transform.position.x - info.source.x);
                rb.linearVelocity = new Vector2(dir * info.knockback * knockbackTaken, rb.linearVelocity.y);
            }
            if (info.stagger > 0) { stagger = Mathf.Max(stagger, info.stagger); OnStaggered(); }
            OnHurt?.Invoke(this, lost);
            return lost;
        }

        protected virtual void OnStaggered() { }

        void Die()
        {
            OnKilled?.Invoke(this);
            OnDeath();
            StartCoroutine(Dissolve());
        }

        protected virtual void OnDeath() { }

        // Tan thành tro: thẫm màu dần, co lại, bụi tro bay lên rồi biến mất.
        IEnumerator Dissolve()
        {
            body.enabled = false;
            rb.simulated = false;
            if (anim != null && anim.Has("death")) anim.Play("death", true);
            float dur = isBoss ? 2.6f : 0.8f, t = 0;
            if (_ghost != null) _ghost.enabled = false;
            if (_white != null) _white.enabled = false;
            var start = sr.color;
            int ash = isBoss ? 40 : 10;
            var bounds = sr.bounds;
            for (int i = 0; i < ash; i++) AshMote.Spawn(new Vector3(UnityEngine.Random.Range(bounds.min.x, bounds.max.x), UnityEngine.Random.Range(bounds.min.y, bounds.max.y)), i * dur / ash);
            while (t < dur)
            {
                float dt = GameFeel.Delta;
                t += dt;
                anim?.Tick(dt);
                float k = t / dur;
                var c = Color.Lerp(start, new Color(0.18f, 0.12f, 0.12f), Mathf.Clamp01(k * 2f));
                c.a = 1f - Mathf.Clamp01((k - 0.4f) / 0.6f);
                sr.color = c;
                visual.localScale = new Vector3(Facing * (1f + k * 0.04f), 1f - k * (isBoss ? 0.08f : 0.25f), 1);
                yield return null;
            }
            Destroy(gameObject);
        }

        // ---------- đánh người chơi ----------

        /// Vùng đánh hình hộp, tâm tính theo hướng mặt (offset.x dương = phía trước).
        protected bool HitBox(Vector2 offset, Vector2 size, float damage, float knockback = 2f, bool unblockable = false, bool noParry = false)
        {
            if (hitLanded || player == null || !player.Alive) return false;
            var center = (Vector2)transform.position + new Vector2(offset.x * Facing, offset.y);
            var cols = Physics2D.OverlapBoxAll(center, size, 0, 1 << PlayerLayer);
            foreach (var c in cols)
            {
                var pc = c.GetComponentInParent<PlayerController>();
                if (pc == null) continue;
                hitLanded = true;
                pc.TakeHit(new DamageInfo { amount = damage, source = transform.position, knockback = knockback, unblockable = unblockable, noParry = noParry, attacker = gameObject });
                return true;
            }
            return false;
        }

        protected float DistToPlayer => player != null ? Mathf.Abs(player.transform.position.x - transform.position.x) : 999f;
        protected float DirToPlayer => player != null && player.transform.position.x < transform.position.x ? -1f : 1f;

        protected void FacePlayer() { if (player != null) Facing = (int)DirToPlayer; }

        protected void Walk(float speed, float dt, float accel = 30f)
        {
            var v = rb.linearVelocity;
            v.x = Mathf.MoveTowards(v.x, speed, accel * dt);
            rb.linearVelocity = v;
        }

        protected void HorizontalStop(float dt, float rate) => Walk(0, dt, rate);

        protected bool PlayAny(bool restart, params string[] names)
        {
            if (anim == null) return false;
            foreach (var n in names) if (anim.Has(n)) { anim.Play(n, restart); return true; }
            return false;
        }

        // ---------- tween tư thế ----------

        /// Đặt tư thế đích: scale (x, y), góc nghiêng (độ, dương = ngả ra sau), dịch (đơn vị, x dương = phía trước).
        protected void Pose(Vector2 scale, float rotDeg, Vector2 offset, float rate = 18f)
        {
            _scaleT = scale; _rotT = rotDeg; _offT = offset; _rate = rate;
        }

        protected void PoseNeutral(float rate = 12f) => Pose(Vector2.one, 0, Vector2.zero, rate);

        /// Nảy tức thời rồi tự về đích (khi trúng đòn, chạm đất).
        protected void Punch(Vector2 scale) { _scale = scale; }

        protected void Telegraph(float seconds) { _telegraph = seconds; }

        // ---------- nháy trắng và crossfade giữa hai khung (che chỗ giật khi asset chỉ có 1 khung mỗi pha) ----------
        // Khung cũ nằm trên một SpriteRenderer phụ, mờ dần trong crossfade giây. Nháy trắng dùng shader chữ có sẵn
        // của Unity (vẽ hình theo alpha của sprite, tô một màu), không tạo asset mới.
        public float crossfade = 0.07f;
        SpriteRenderer _ghost, _white;
        Sprite _lastSprite;
        float _ghostT, _whiteT;
        static Material _whiteMat;

        protected void FlashWhite(float seconds = 0.05f) { EnsureFx(); if (_white != null) _whiteT = seconds; }

        void EnsureFx()
        {
            if (_ghost != null || visual == null) return;
            var g = new GameObject("Ghost"); g.transform.SetParent(visual, false);
            _ghost = g.AddComponent<SpriteRenderer>(); _ghost.sortingOrder = sr.sortingOrder + 1; _ghost.enabled = false;
            if (_whiteMat == null) { var sh = Shader.Find("GUI/Text Shader"); if (sh != null) _whiteMat = new Material(sh); }
            if (_whiteMat != null)
            {
                var w = new GameObject("White"); w.transform.SetParent(visual, false);
                _white = w.AddComponent<SpriteRenderer>(); _white.sharedMaterial = _whiteMat; _white.sortingOrder = sr.sortingOrder + 2; _white.enabled = false;
            }
        }

        public static bool WhiteFlashSupported => _whiteMat != null || Shader.Find("GUI/Text Shader") != null;

        void LateUpdate()
        {
            if (sr == null || !Alive) return;
            EnsureFx();
            if (_lastSprite != null && sr.sprite != _lastSprite && crossfade > 0 && _ghost != null)
            { _ghost.sprite = _lastSprite; _ghostT = crossfade; }
            _lastSprite = sr.sprite;
            float dt = Time.deltaTime;
            if (_ghost != null)
            {
                _ghostT -= dt;
                _ghost.enabled = _ghostT > 0;
                if (_ghost.enabled) { var c = sr.color; c.a = Mathf.Clamp01(_ghostT / crossfade); _ghost.color = c; }
            }
            if (_white != null)
            {
                _whiteT -= dt;
                _white.enabled = _whiteT > 0;
                if (_white.enabled) { _white.sprite = sr.sprite; _white.color = new Color(1, 1, 1, 0.9f); }
            }
        }

        void TickVisual(float realDt, float gameDt)
        {
            if (visual == null) return;
            float k = 1f - Mathf.Exp(-_rate * gameDt);
            _scale = Vector2.Lerp(_scale, _scaleT, k);
            _off = Vector2.Lerp(_off, _offT, k);
            _rot = Mathf.Lerp(_rot, _rotT, k);
            if (Alive)
            {
                visual.localScale = new Vector3(Facing * _scale.x, _scale.y, 1);
                visual.localPosition = new Vector3(_off.x * Facing, _off.y, 0);
                visual.localRotation = Quaternion.Euler(0, 0, _rot * Facing);
                if (_flash > 0) { _flash -= realDt; sr.color = HitTint; }
                else if (_telegraph > 0)
                {
                    _telegraph -= gameDt;
                    float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * 28f);
                    sr.color = Color.Lerp(_baseColor, TeleTint, 0.35f + 0.45f * pulse);
                }
                else sr.color = _baseColor;
            }
        }
    }

    // Hạt tro khi quỷ chết (hình học đơn giản, không phải asset nhân vật).
    public class AshMote : MonoBehaviour
    {
        float _t, _delay, _life;
        Vector3 _v;
        SpriteRenderer _sr;

        public static void Spawn(Vector3 pos, float delay)
        {
            var go = new GameObject("Ash");
            go.transform.position = pos;
            var m = go.AddComponent<AshMote>();
            m._sr = go.AddComponent<SpriteRenderer>();
            m._sr.sprite = LevelBuilder.White;
            m._sr.sortingOrder = 30;
            float s = UnityEngine.Random.Range(0.05f, 0.12f);
            go.transform.localScale = new Vector3(s, s, 1);
            float g = UnityEngine.Random.Range(0.12f, 0.3f);
            m._sr.color = new Color(g, g * 0.85f, g * 0.8f, 0);
            m._delay = delay;
            m._life = UnityEngine.Random.Range(0.7f, 1.3f);
            m._v = new Vector3(UnityEngine.Random.Range(-0.4f, 0.4f), UnityEngine.Random.Range(0.6f, 1.4f), 0);
        }

        void Update()
        {
            float dt = GameFeel.Delta;
            if (_delay > 0) { _delay -= dt; return; }
            _t += dt;
            transform.position += _v * dt;
            var c = _sr.color; c.a = Mathf.Clamp01(1f - _t / _life) * 0.9f; _sr.color = c;
            if (_t >= _life) Destroy(gameObject);
        }
    }
}
