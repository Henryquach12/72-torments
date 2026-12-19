using System;
using System.Collections.Generic;

namespace Torments.Core
{
    // Một món đồ cụ thể trong túi. Uid duy nhất, cấp từ bộ đếm trong save để không bao giờ trùng.
    [Serializable]
    public sealed class ItemInstance
    {
        public long Uid;
        public GearSlot Slot;
        public Rarity Rarity;
        public int FloorFound;
    }

    [Serializable]
    public sealed class Inventory
    {
        public long NextUid = 1;
        public List<ItemInstance> Items = new List<ItemInstance>();
        // Uid đang trang bị cho từng ô (0 = trống), theo thứ tự GearSlot.
        public long[] Equipped = new long[5];

        public ItemInstance Add(GearSlot slot, Rarity rarity, int floor)
        {
            var it = new ItemInstance { Uid = NextUid++, Slot = slot, Rarity = rarity, FloorFound = floor };
            Items.Add(it);
            return it;
        }

        public ItemInstance Find(long uid)
        {
            for (int i = 0; i < Items.Count; i++) if (Items[i].Uid == uid) return Items[i];
            return null;
        }

        public bool Remove(long uid)
        {
            for (int i = 0; i < Equipped.Length; i++) if (Equipped[i] == uid) return false; // không bán đồ đang mặc
            for (int i = 0; i < Items.Count; i++) if (Items[i].Uid == uid) { Items.RemoveAt(i); return true; }
            return false;
        }

        public bool Equip(long uid)
        {
            var it = Find(uid); if (it == null) return false;
            Equipped[(int)it.Slot] = uid; return true;
        }

        public Rarity? EquippedRarity(GearSlot slot)
        {
            var it = Find(Equipped[(int)slot]);
            return it == null ? (Rarity?)null : it.Rarity;
        }

        // Sửa save hỏng: bỏ uid trùng, bỏ trang bị trỏ vào đồ không còn, đẩy NextUid lên trên uid lớn nhất.
        public void Repair()
        {
            var seen = new HashSet<long>();
            long max = 0;
            for (int i = Items.Count - 1; i >= 0; i--)
            {
                var it = Items[i];
                if (it == null || it.Uid <= 0 || !seen.Add(it.Uid)) { Items.RemoveAt(i); continue; }
                if (it.Uid > max) max = it.Uid;
            }
            if (Equipped == null || Equipped.Length != 5) Equipped = new long[5];
            for (int s = 0; s < 5; s++)
            {
                var it = Find(Equipped[s]);
                if (it == null || (int)it.Slot != s) Equipped[s] = 0;
            }
            if (NextUid <= max) NextUid = max + 1;
        }
    }

    // ĐỀ XUẤT (tài liệu chưa có luật loot/shop chi tiết, chờ tác giả duyệt): trọng số bậc khi rơi đồ,
    // chỉ trong các bậc đã mở theo tầng (Rules.RarityFirstFloor).
    public static class Loot
    {
        public static readonly int[] RarityWeight = { 60, 25, 10, 4, 1 };
        public static readonly int[] MobAsh = { 3, 8 };         // tro mỗi quái thường: từ..đến
        public const int BossAshBase = 60;

        public static Rarity RollRarity(int floor, Rng rng, Rarity? atLeast = null)
        {
            int max = (int)Rules.MaxRarityForFloor(floor);
            int min = atLeast.HasValue ? Math.Min((int)atLeast.Value, max) : 0;
            int total = 0;
            for (int i = min; i <= max; i++) total += RarityWeight[i];
            int roll = rng.Range(0, total);
            for (int i = min; i <= max; i++) { roll -= RarityWeight[i]; if (roll < 0) return (Rarity)i; }
            return (Rarity)max;
        }

        public static GearSlot RollSlot(Rng rng) { return (GearSlot)rng.Range(0, 5); }

        public static int MobAshDrop(int floor, Rng rng)
        {
            return (int)Math.Round(rng.Range(MobAsh[0], MobAsh[1] + 1) * FloorScale(floor));
        }

        public static int BossAshDrop(int floor) { return (int)Math.Round(BossAshBase * FloorScale(floor)); }

        // Boss luôn rơi 1 món, bậc ít nhất là bậc cao nhất đã mở trừ 1.
        public static ItemInstance BossDrop(Inventory inv, int floor, Rng rng)
        {
            int max = (int)Rules.MaxRarityForFloor(floor);
            var r = RollRarity(floor, rng, (Rarity)Math.Max(0, max - 1));
            return inv.Add(RollSlot(rng), r, floor);
        }

        public static double FloorScale(int floor) { return 1.0 + 0.15 * (Math.Max(1, floor) - 1); }
    }
}
