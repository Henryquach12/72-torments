using System;

namespace Torments.Core
{
    // Luồng một tầng: dọn quái → boss → hội thoại cám dỗ → loot → shop → sang tầng mới.
    // Chỉ đi tới theo đúng thứ tự; gọi sai bước thì trả false và không đổi gì (tránh soft-lock và nhân đôi phần thưởng).
    public static class FloorRun
    {
        public static bool MobsCleared(SaveData s)
        {
            if (s.Phase != FloorPhase.Mobs) return false;
            s.Phase = FloorPhase.Boss; return true;
        }

        public static bool BossDefeated(SaveData s)
        {
            if (s.Phase != FloorPhase.Boss) return false;
            s.Phase = FloorPhase.Temptation; return true;
        }

        // Kết quả hội thoại: vượt qua thì thu phục quỷ, sa ngã thì tùy quỷ (đánh lại boss, mất tro...).
        public enum TemptationOutcome { Sealed, LoseAsh, Refight, TakeReward }

        public static bool ResolveTemptation(SaveData s, TemptationOutcome outcome, int demonFloor)
        {
            if (s.Phase != FloorPhase.Temptation) return false;
            switch (outcome)
            {
                case TemptationOutcome.Sealed:
                    if (!s.CapturedDemons.Contains(demonFloor)) s.CapturedDemons.Add(demonFloor);
                    s.Phase = FloorPhase.Loot; break;
                case TemptationOutcome.LoseAsh:
                    s.Ash = 0; s.Phase = FloorPhase.Loot; break;
                case TemptationOutcome.Refight:
                    s.Phase = FloorPhase.Boss; break;
                case TemptationOutcome.TakeReward:
                    s.Phase = FloorPhase.Loot; break;
            }
            return true;
        }

        // Nhận loot boss đúng một lần rồi mở shop.
        public static ItemInstance ClaimBossLoot(SaveData s)
        {
            if (s.Phase != FloorPhase.Loot) return null;
            var rng = new Rng(s.RngState);
            var item = Loot.BossDrop(s.Inventory, s.Floor, rng);
            s.Ash += Loot.BossAshDrop(s.Floor);
            s.RngState = rng.State;
            if (s.Floor > s.HighestCleared) s.HighestCleared = s.Floor;
            s.Shop = Shop.Generate(s.Floor, s.Seed);
            s.Phase = FloorPhase.Shop;
            return item;
        }

        public static bool LeaveShop(SaveData s)
        {
            if (s.Phase != FloorPhase.Shop) return false;
            if (s.Shop != null) s.Shop.Closed = true;
            s.Phase = FloorPhase.Cleared;
            return true;
        }

        // Sang tầng kế: hồi đủ bình máu (cộng bình mua thêm), đặt lại lượt hồi sinh.
        public static bool NextFloor(SaveData s)
        {
            if (s.Phase != FloorPhase.Cleared || s.Floor >= Rules.FloorCount) return false;
            s.Floor++;
            StartFloor(s);
            return true;
        }

        // Vào lại một tầng đã qua để cày (tầng <= tầng cao nhất đã qua + 1).
        public static bool EnterFloor(SaveData s, int floor)
        {
            if (floor < 1 || floor > Math.Min(Rules.FloorCount, s.HighestCleared + 1)) return false;
            s.Floor = floor;
            StartFloor(s);
            return true;
        }

        static void StartFloor(SaveData s)
        {
            s.Phase = FloorPhase.Mobs;
            s.CheckpointX = 0;
            s.FlasksLeft = Rules.FlasksPerFloor + s.BonusFlasks;
            s.BonusFlasks = 0;
            s.RevivesLeft = Rules.RevivesPerFloor;
            s.Shop = null;
        }

        public static int MobKilled(SaveData s, Rng rng)
        {
            int ash = Loot.MobAshDrop(s.Floor, rng);
            s.Ash += ash; return ash;
        }

        public static bool UseRevive(SaveData s)
        {
            if (s.RevivesLeft <= 0) return false;
            s.RevivesLeft--; return true;
        }

        public static bool UseFlask(SaveData s)
        {
            if (s.FlasksLeft <= 0) return false;
            s.FlasksLeft--; return true;
        }
    }
}
