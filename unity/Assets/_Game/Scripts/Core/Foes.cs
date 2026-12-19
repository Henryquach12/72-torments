using System;

namespace Torments.Core
{
    // Chỉ số quái và boss theo luật 2/3 (CLAUDE.md, "Độ khó và cân bằng boss"):
    // - máu boss = sát thương người chơi (đồ đúng tầng) gây ra trong 90 giây;
    // - sát thương boss đủ giết người chơi trong 60 giây nếu đứng chịu đòn.
    // Số của quái nhỏ là ĐỀ XUẤT, chờ tác giả duyệt.
    public static class Foes
    {
        public const double BossFightSeconds = 90;
        public const double BossKillSeconds = 60;

        // Quái nhỏ (đề xuất): chết sau khoảng 3 đòn Kiếm dày, mỗi đòn trúng mất 8% máu người chơi.
        public const double MobHitsToKill = 3.2;
        public const double MobHitFraction = 0.08;

        /// Sát thương mỗi giây của người chơi khi đánh boss: Kiếm dày + phần cộng thêm của Hộ giá.
        public static double PlayerDps(Rarity sword, Rarity hg, int level)
        {
            return (Balance.SwordDps((int)sword) + Balance.HgDps((int)hg)) * Rules.LevelMultiplier(level);
        }

        /// Đồ "đúng tầng": bậc cao nhất bắt đầu rơi ở tầng đó.
        public static Rarity FloorTier(int floor) { return Rules.MaxRarityForFloor(floor); }

        /// Cấp độ dự kiến khi tới tầng (666 cấp / 72 tầng ≈ 9 cấp mỗi tầng).
        public static int FloorLevel(int floor)
        {
            return Rules.Clamp(1 + (int)Math.Round((Math.Max(1, floor) - 1) * (Rules.MaxLevel - 1) / (double)(Rules.FloorCount - 1)), 1, Rules.MaxLevel);
        }

        public static double BossHp(double playerDps) { return playerDps * BossFightSeconds; }
        public static double BossDps(double playerMaxHp) { return playerMaxHp / BossKillSeconds; }

        /// Máu boss của tầng tính theo đồ đúng tầng (boss lần đầu). Boss biến dạng khi quay lại thì truyền đồ thật.
        public static double BossHpForFloor(int floor)
        {
            var t = FloorTier(floor);
            return BossHp(PlayerDps(t, t, FloorLevel(floor)));
        }

        /// Sát thương một đòn của boss: dps × chu kỳ ra đòn trung bình × hệ số chiêu.
        public static double BossHit(double playerMaxHp, double cycleSeconds, double moveMul)
        {
            return BossDps(playerMaxHp) * cycleSeconds * moveMul;
        }

        public static double MobHp(Rarity sword, int level)
        {
            return Combat.SwordHit(sword) * MobHitsToKill * Rules.LevelMultiplier(level);
        }

        public static double MobHit(double playerMaxHp) { return playerMaxHp * MobHitFraction; }

        /// Paimon: máu gấp 2,5 và sát thương gấp 2 con quỷ trước đó.
        public const double PaimonHpMul = 2.5, PaimonDamageMul = 2.0;
    }
}
