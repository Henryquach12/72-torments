// Luật game lấy từ CLAUDE.md (nguồn chính của thiết kế). Mọi số ghi "đề xuất" trong tài liệu
// đều gom ở đây để tinh chỉnh một chỗ. Không dùng UnityEngine để test được bằng .NET thuần.
namespace Torments.Core
{
    public enum Rarity { Thuong = 0, CaoCap = 1, Hiem = 2, AnhHung = 3, TruyenThuyet = 4 }

    public enum WeaponKind { KiemDay = 0, Cung = 1, HoGia = 2 }

    public enum GearSlot { KiemDay = 0, Cung = 1, HoGia = 2, AoGiap = 3, Giay = 4 }

    public static class Rules
    {
        public const int RarityCount = 5;

        // Đơn vị so sánh: 1 đòn Kiếm dày bậc Thường = 100 sát thương.
        public const float BaseHit = 100f;

        // Hệ số sát thương theo bậc.
        public static readonly float[] SwordHgMul = { 1f, 1.4f, 1.8f, 2.0f, 2.2f };
        public static readonly float[] BowMul = { 1f, 1.2f, 1.4f, 1.5f, 1.6f };

        // Kiếm dày.
        public const float SwordInterval = 0.75f;
        public const float SwordCritChance = 0.25f;
        public const float SwordCritMul = 4.25f;           // 85% một đợt Hộ giá = 4,25 đòn thường
        public const float SwordForbiddenSpeedUp = 1.10f;  // bậc Truyền thuyết chém nhanh hơn 10%
        public const float SwordOffhandRatio = 0.75f;      // kiếm ốm bậc Anh hùng
        public const float SwordOffhandBleedChance = 0.25f;

        // Cung (số trong tài liệu chính; demo web dùng đề xuất nhanh hơn, chờ tác giả xác nhận).
        public const float BowDamageRatio = 0.5f;          // một nửa Kiếm dày
        public const float BowInterval = 0.45f;
        public const float BowRampStart = 0.6f;            // bắt đầu ở 60% tốc độ cuối
        public const float BowRampTime = 1.5f;             // lên 100% sau 1,5 giây
        public static readonly float[] BowSpeedBonus = { 0f, 0.10f, 0.10f, 0.50f, 1.00f };

        // Hộ giá.
        public const int HgWaves = 5;
        public const float HgWindowSeconds = 15f;          // so với Kiếm dày chém liên tục 15 giây
        public const float HgRatio = 1.25f;
        public static readonly float[] HgCooldown = { 15f, 15f, 15f, 15f, 10f };
        public static readonly float[] HgMoveBonus = { 0f, 0.10f, 0.10f, 0.15f, 0.20f };
        public static readonly float[] DodgeCooldown = { 0.8f, 0.8f, 0.6f, 0.5f, 0.5f };
        public static readonly float[] SwapCooldown = { 1f, 1f, 0.8f, 0.8f, 0.5f };

        // Chảy máu và độc: không cộng dồn, 5 giây, tính theo % một đòn Kiếm dày cùng bậc mỗi giây.
        public const float DotDuration = 5f;
        public const float BleedPerSecond = 0.15f;
        public const float PoisonPerSecond = 0.10f;

        // Giáp.
        public static readonly int[] ArmorBars = { 2, 4, 7, 11, 16 };
        public static readonly float[] BootsSpeed = { 0.05f, 0.10f, 0.15f, 0.20f, 0.30f };
        public const int HpPerBar = 100;

        // Cấp độ.
        public const int MaxLevel = 666;
        public const float StatPerLevel = 0.126f;

        // Sách cấm.
        public const float BookCostFraction = 0.20f;       // mỗi con 20% máu tối đa, làm tròn lên theo vạch
        public const int BookMinBars = 6;
        public const int BookMaxCastsPerFight = 5;

        // Bình máu, khiên, hồi sinh (đề xuất trong CLAUDE.md).
        public const int FlasksPerFloor = 3;
        public const float FlaskHealFraction = 0.35f;
        public const float FlaskDrinkSeconds = 0.55f;
        public const float ParryWindow = 0.22f;
        public const float GuardDamageTaken = 0.30f;
        public const float ParryCounterRatio = 1.5f;
        public const int RevivesPerFloor = 2;

        // Bậc hiếm bắt đầu rơi từ tầng nào.
        public static readonly int[] RarityFirstFloor = { 1, 7, 19, 34, 57 };

        public const int FloorCount = 72;
        public const float FloorDifficultyGrowth = 3f;     // mỗi tầng khó gấp 3 tầng trước

        // Máu gốc theo cấp: 12 vạch ở cấp 1 lên 20 vạch ở cấp 666.
        public static int BaseBars(int level)
        {
            level = Clamp(level, 1, MaxLevel);
            return 12 + (int)((level - 1) * 8L / (MaxLevel - 1));
        }

        public static int MaxBars(int level, Rarity? armor)
        {
            return BaseBars(level) + (armor.HasValue ? ArmorBars[(int)armor.Value] : 0);
        }

        public static float LevelMultiplier(int level)
        {
            level = Clamp(level, 1, MaxLevel);
            return (float)System.Math.Pow(1.0 + StatPerLevel, level - 1);
        }

        public static Rarity MaxRarityForFloor(int floor)
        {
            var best = Rarity.Thuong;
            for (int i = 0; i < RarityCount; i++)
                if (floor >= RarityFirstFloor[i]) best = (Rarity)i;
            return best;
        }

        public static int Clamp(int v, int lo, int hi) { return v < lo ? lo : v > hi ? hi : v; }
        public static float Clamp(float v, float lo, float hi) { return v < lo ? lo : v > hi ? hi : v; }
    }
}
