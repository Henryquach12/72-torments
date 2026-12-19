// Quái nhỏ: đứng chờ, thấy người chơi thì áp sát, báo trước rồi lao cắn (cận chiến) hoặc bắn đạn (đánh xa).
// Clip dùng: idle, walk, lunge (khung 0 là thế chuẩn bị) hoặc dash, attack/shoot nếu sheet có; thiếu clip thì giữ khung idle
// và để tween + màu báo trước gánh phần chuyển động.
using UnityEngine;

namespace Torments.Game
{
    public enum MobKind { Melee, Ranged }

    public class MobAI : Enemy
    {
        enum S { Idle, Chase, Windup, Strike, Recover }

        public MobKind kind = MobKind.Melee;
        public float aggroRange = 8f;
        public float attackRange = 1.7f;      // cận chiến: khoảng cách bắt đầu báo trước
        public float rangedRange = 6.5f;
        public float moveSpeed = 2.3f;
        public float windup = 0.5f;           // ≥ 0,4 giây để kịp né trên điện thoại
        public float strikeTime = 0.22f;
        public float lungeSpeed = 7.5f;
        public float recover = 0.6f;
        public Vector2 biteBox = new Vector2(1.1f, 1.1f);
        public Vector2 biteOffset = new Vector2(0.7f, 0.6f);
        public float projectileSpeed = 7f;

        S _s;
        float _t, _cd;

        protected override void Init()
        {
            base.Init();
            _cd = Random.Range(0.3f, 1.0f);
        }

        protected override void Think(float dt)
        {
            _t += dt; _cd -= dt;
            switch (_s)
            {
                case S.Idle:
                    HorizontalStop(dt, 20f);
                    PlayAny(false, "idle");
                    PoseNeutral();
                    if (player != null && player.Alive && DistToPlayer < aggroRange) Go(S.Chase);
                    break;

                case S.Chase:
                    if (player == null || !player.Alive || DistToPlayer > aggroRange * 1.5f) { Go(S.Idle); break; }
                    FacePlayer();
                    float want = kind == MobKind.Melee ? attackRange : rangedRange;
                    if (DistToPlayer > want) { Walk(Facing * moveSpeed, dt); PlayAny(false, "walk", "idle"); Pose(new Vector2(1f, 1f), -3f, Vector2.zero, 10f); }
                    else
                    {
                        HorizontalStop(dt, 25f); PlayAny(false, "idle");
                        if (_cd <= 0) Go(S.Windup);
                    }
                    break;

                case S.Windup:
                    HorizontalStop(dt, 30f);
                    if (_t >= windup) Go(S.Strike);
                    break;

                case S.Strike:
                    if (kind == MobKind.Melee)
                    {
                        HitBox(biteOffset, biteBox, hitDamage, 2.5f);
                        if (_t >= strikeTime) Go(S.Recover);
                    }
                    else if (_t >= 0.12f) Go(S.Recover);
                    break;

                case S.Recover:
                    HorizontalStop(dt, 14f);
                    if (_t >= recover) { _cd = Random.Range(0.8f, 1.6f); Go(S.Chase); }
                    break;
            }
        }

        void Go(S s)
        {
            _s = s; _t = 0;
            switch (s)
            {
                case S.Windup:
                    FacePlayer();
                    hitLanded = false;
                    Telegraph(windup);
                    // thế chuẩn bị: thu người ra sau, hạ thấp
                    Pose(new Vector2(1.08f, 0.88f), 8f, new Vector2(-0.12f, 0), 14f);
                    if (anim != null && anim.Has("lunge")) { anim.Play("lunge", true); anim.speed = 0.3f / windup; }
                    else PlayAny(true, kind == MobKind.Ranged ? "attack" : "idle", "idle");
                    break;
                case S.Strike:
                    if (anim != null) anim.speed = 1f;
                    Pose(new Vector2(0.9f, 1.1f), -10f, new Vector2(0.15f, 0.05f), 30f);
                    if (kind == MobKind.Melee)
                    {
                        rb.linearVelocity = new Vector2(Facing * lungeSpeed, rb.linearVelocity.y);
                        if (anim != null && anim.Current != "lunge") PlayAny(true, "dash", "walk");
                    }
                    else Shoot();
                    break;
                case S.Recover:
                    if (anim != null) anim.speed = 1f;
                    Pose(new Vector2(1f, 1f), 0, Vector2.zero, 8f);
                    if (anim != null && anim.Current != "lunge") PlayAny(true, "idle");
                    break;
                case S.Idle:
                case S.Chase:
                    if (anim != null) anim.speed = 1f;
                    break;
            }
        }

        void Shoot()
        {
            var pos = (Vector2)transform.position + new Vector2(0.5f * Facing, body.size.y * 0.55f);
            var p = Projectile.Fire(null, pos, new Vector2(Facing * projectileSpeed, 0), new DamageInfo
            {
                amount = hitDamage, source = transform.position, knockback = 1.5f, attacker = gameObject
            }, PlayerMask, gameObject);
            p.life = 3f;
            var psr = p.GetComponent<SpriteRenderer>();
            if (psr != null) { psr.color = new Color(0.85f, 0.25f, 0.35f); p.transform.localScale = new Vector3(0.28f, 0.28f, 1); }
        }

        protected override void OnStaggered()
        {
            _s = S.Recover; _t = 0;
            if (anim != null) anim.speed = 1f;
            Telegraph(0);
            Pose(new Vector2(0.92f, 1.06f), 12f, new Vector2(-0.2f, 0), 20f);
        }

        public override float TakeHit(DamageInfo info)
        {
            float lost = base.TakeHit(info);
            // bị chém khi đang báo trước: quái nhỏ bị ngắt chiêu (boss thì không)
            if (lost > 0 && Alive && _s == S.Windup && info.knockback >= 2f) { Telegraph(0); Go(S.Recover); }
            return lost;
        }
    }
}
