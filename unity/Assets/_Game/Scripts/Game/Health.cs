// Máu và nhận đòn dùng chung cho người chơi, quái, boss.
using System;
using UnityEngine;
using Torments.Core;

namespace Torments.Game
{
    public struct DamageInfo
    {
        public float amount;
        public Vector2 source;      // vị trí kẻ đánh (để biết hướng, đỡ đòn phía trước)
        public bool crit;
        public bool bleed;
        public bool poison;
        public bool unblockable;    // đòn tất sát: khiên không đỡ được
        public bool noParry;        // đỡ được nhưng không phản đòn được (đập cột, sóng đất, tia)
        public float knockback;
        public float stagger;       // giây bị khựng (phản đòn: boss khựng 0,6 giây)
        public Rarity tier;         // bậc vũ khí, để tính DoT
        public GameObject attacker;
    }

    public interface IDamageable
    {
        bool Alive { get; }
        /// Trả về lượng máu thật sự mất.
        float TakeHit(DamageInfo info);
    }

    public class Health : MonoBehaviour
    {
        public float max = 1200;
        public float current = 1200;
        public float invulnLeft;
        public DotState dot;

        public event Action<DamageInfo, float> OnDamaged;
        public event Action OnDied;

        public bool Alive => current > 0;
        public bool Invulnerable => invulnLeft > 0;
        public float Fraction => max > 0 ? current / max : 0;

        public void ResetTo(float hp) { max = hp; current = hp; dot = default; invulnLeft = 0; }

        void Update()
        {
            float dt = GameFeel.Delta;
            if (invulnLeft > 0) invulnLeft -= dt;
            if (!Alive) return;
            float d = dot.Tick(dt);
            if (d > 0) Apply(d, new DamageInfo { amount = d, source = transform.position }, false);
        }

        /// Áp sát thương đã qua xử lý đỡ/né. Không kiểm tra bất tử khi isDot.
        public float Apply(float amount, DamageInfo info, bool respectInvuln = true)
        {
            if (!Alive || amount <= 0) return 0;
            if (respectInvuln && Invulnerable) return 0;
            float lost = Mathf.Min(current, amount);
            current -= lost;
            if (info.bleed) dot.ApplyBleed(info.tier);
            if (info.poison) dot.ApplyPoison(info.tier);
            OnDamaged?.Invoke(info, lost);
            if (current <= 0) { current = 0; OnDied?.Invoke(); }
            return lost;
        }

        public void Heal(float amount) { if (Alive) current = Mathf.Min(max, current + amount); }
    }
}
