using System;

namespace Torments.Core
{
    // RNG xác định (xorshift32) để loot/crit tái lập được khi test và khi load save.
    [Serializable]
    public sealed class Rng
    {
        public uint State;
        public Rng(uint seed) { State = seed == 0 ? 0x9E3779B9u : seed; }
        public uint NextU()
        {
            uint x = State; x ^= x << 13; x ^= x >> 17; x ^= x << 5; State = x; return x;
        }
        public float Next01() { return (NextU() >> 8) * (1f / 16777216f); }
        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive) return minInclusive;
            return minInclusive + (int)(NextU() % (uint)(maxExclusive - minInclusive));
        }
        public bool Chance(float p) { return Next01() < p; }
    }

    public struct HitResult
    {
        public float Damage;
        public bool Crit;
        public bool Bleed;
        public bool Poison;
    }

    // Tính sát thương từng đòn lúc chơi. Số liệu theo Rules.
    public static class Combat
    {
        public static float SwordHit(Rarity r) { return Rules.BaseHit * Rules.SwordHgMul[(int)r]; }
        public static float BowHit(Rarity r) { return Rules.BaseHit * Rules.BowDamageRatio * Rules.BowMul[(int)r]; }

        public static float SwordInterval(Rarity r)
        {
            return Rules.SwordInterval / (r == Rarity.TruyenThuyet ? Rules.SwordForbiddenSpeedUp : 1f);
        }

        // Thời gian giữa 2 phát cung khi đã giữ bắn holdSeconds giây.
        public static float BowInterval(Rarity r, float holdSeconds)
        {
            float ramp = Rules.BowRampStart + (1f - Rules.BowRampStart) * Rules.Clamp(holdSeconds / Rules.BowRampTime, 0f, 1f);
            float speed = (1f + Rules.BowSpeedBonus[(int)r]) * ramp;
            return Rules.BowInterval / speed;
        }

        public static float HgWaveDamage(Rarity r)
        {
            float total = Rules.HgRatio * Rules.HgWindowSeconds / Rules.SwordInterval * SwordHit(r);
            return total / Rules.HgWaves;
        }

        public static HitResult RollSword(Rarity r, Rng rng, float levelMul)
        {
            var h = new HitResult();
            h.Crit = rng.Chance(Rules.SwordCritChance);
            float main = SwordHit(r) * (h.Crit ? Rules.SwordCritMul : 1f);
            float off = r >= Rarity.AnhHung ? SwordHit(r) * Rules.SwordOffhandRatio : 0f;
            if (r >= Rarity.AnhHung) h.Bleed = rng.Chance(Rules.SwordOffhandBleedChance);
            if (h.Crit) h.Bleed = true; // chí mạng: đường cắt lớn và chảy máu
            h.Damage = (main + off) * levelMul;
            return h;
        }
    }

    // Chảy máu / độc: không cộng dồn, trúng lại chỉ làm mới thời gian.
    [Serializable]
    public struct DotState
    {
        public float BleedLeft, PoisonLeft, BleedDps, PoisonDps;

        public void ApplyBleed(Rarity swordTier) { BleedLeft = Rules.DotDuration; BleedDps = Rules.BleedPerSecond * Combat.SwordHit(swordTier); }
        public void ApplyPoison(Rarity swordTier) { PoisonLeft = Rules.DotDuration; PoisonDps = Rules.PoisonPerSecond * Combat.SwordHit(swordTier); }

        public float Tick(float dt)
        {
            float d = 0f;
            if (BleedLeft > 0f) { float t = Math.Min(dt, BleedLeft); d += BleedDps * t; BleedLeft -= t; }
            if (PoisonLeft > 0f) { float t = Math.Min(dt, PoisonLeft); d += PoisonDps * t; PoisonLeft -= t; }
            return d;
        }
    }

    // Sát thương trung bình mỗi giây, chuyển từ balance.py để kiểm tra bảng "Sức mạnh mỗi giây theo bậc".
    public static class Balance
    {
        static double Uptime(double chance, double rate, double dur = 5) { return 1 - Math.Pow(1 - chance, rate * dur); }

        public static double SwordDps(int t)
        {
            double k = Rules.BaseHit * Rules.SwordHgMul[t], iv = 0.75 / (t == 4 ? 1.1 : 1);
            double big = k * (1 - Rules.SwordCritChance + Rules.SwordCritChance * Rules.SwordCritMul);
            double small = t >= 3 ? 0.75 * k : 0;
            double dps = (big + small) / iv, dot = 0, skill = 0;
            if (t >= 3) dot = Rules.BleedPerSecond * k * Uptime(0.25, 1 / iv);
            if (t >= 2) skill += 3 * k / 8;
            if (t == 4) { skill += 2.0 * dps * 2 / 12; dot = Rules.BleedPerSecond * k; }
            return dps + dot + skill;
        }

        public static double BowDps(int t)
        {
            double b = Rules.BaseHit * Rules.BowDamageRatio * Rules.BowMul[t], k = Rules.BaseHit * Rules.SwordHgMul[t];
            double spd = 1 + Rules.BowSpeedBonus[t], rate = spd / Rules.BowInterval, dps = b * rate, dot = 0, skill = 0;
            if (t >= 2) dps += 0.5 * b * rate * 0.7;
            if (t >= 3) { skill += 0.75 * (b * rate * 3) / 10; dot = Rules.PoisonPerSecond * k * Math.Min(1, 3.0 / 10 + Uptime(t == 4 ? 0.5 : 0, rate)); }
            if (t == 4) { dps += b * rate * 0.7; dps += 20 * b * rate / 100; }
            return dps + dot + skill;
        }

        public static double HgDps(int t)
        {
            double k = Rules.BaseHit * Rules.SwordHgMul[t], cd = Rules.HgCooldown[t], total = 25 * k, dot = 0;
            if (t >= 3) dot = (Rules.BleedPerSecond + Rules.PoisonPerSecond) * k * 5 * 0.75 / cd;
            return total / cd + dot;
        }
    }
}
