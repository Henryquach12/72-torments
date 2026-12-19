using System;
using System.Collections.Generic;

namespace Torments.Core
{
    public enum ShopEntryKind { Gear = 0, Flask = 1 }

    [Serializable]
    public sealed class ShopEntry
    {
        public int Id;                 // duy nhất trong một quầy
        public ShopEntryKind Kind;
        public GearSlot Slot;
        public Rarity Rarity;
        public int Price;
        public bool Sold;
    }

    // Quầy bán mở sau mỗi tầng. Hàng được sinh một lần từ seed của save + số tầng và lưu lại,
    // nên mở lại quầy hay load lại game không đổi hàng, không mua trùng được.
    [Serializable]
    public sealed class ShopState
    {
        public int Floor;
        public List<ShopEntry> Stock = new List<ShopEntry>();
        public bool Closed;
    }

    public enum ShopResult { Ok, NotEnoughAsh, AlreadySold, NotFound, ShopClosed, FlaskCapReached, CannotSellEquipped }

    // ĐỀ XUẤT (chờ tác giả duyệt): giá, số món, tỉ lệ bán lại.
    public static class Shop
    {
        public static readonly int[] GearPrice = { 40, 120, 320, 800, 2000 };
        public const int FlaskPrice = 60;
        public const int GearSlots = 4;
        public const float SellBackRatio = 0.25f;
        public const int MaxBonusFlasks = 2;

        public static ShopState Generate(int floor, uint saveSeed)
        {
            var rng = new Rng(saveSeed ^ (uint)(floor * 2654435761u));
            var s = new ShopState { Floor = floor };
            int id = 1;
            for (int i = 0; i < GearSlots; i++)
            {
                var r = Loot.RollRarity(floor + 1, rng); // hàng theo tầng sắp tới
                s.Stock.Add(new ShopEntry { Id = id++, Kind = ShopEntryKind.Gear, Slot = Loot.RollSlot(rng), Rarity = r, Price = PriceOf(r, floor) });
            }
            s.Stock.Add(new ShopEntry { Id = id, Kind = ShopEntryKind.Flask, Price = (int)Math.Round(FlaskPrice * Loot.FloorScale(floor)) });
            return s;
        }

        public static int PriceOf(Rarity r, int floor) { return (int)Math.Round(GearPrice[(int)r] * Loot.FloorScale(floor)); }

        public static ShopResult Buy(SaveData save, int entryId)
        {
            var shop = save.Shop;
            if (shop == null || shop.Closed) return ShopResult.ShopClosed;
            ShopEntry e = null;
            foreach (var x in shop.Stock) if (x.Id == entryId) { e = x; break; }
            if (e == null) return ShopResult.NotFound;
            if (e.Sold) return ShopResult.AlreadySold;
            if (save.Ash < e.Price) return ShopResult.NotEnoughAsh;
            if (e.Kind == ShopEntryKind.Flask && save.BonusFlasks >= MaxBonusFlasks) return ShopResult.FlaskCapReached;
            // Trừ tiền, đánh dấu đã bán và thêm đồ trong cùng một bước rồi mới lưu: không có trạng thái nửa vời.
            save.Ash -= e.Price;
            e.Sold = true;
            if (e.Kind == ShopEntryKind.Gear) save.Inventory.Add(e.Slot, e.Rarity, shop.Floor);
            else save.BonusFlasks++;
            return ShopResult.Ok;
        }

        public static ShopResult Sell(SaveData save, long uid)
        {
            var it = save.Inventory.Find(uid);
            if (it == null) return ShopResult.NotFound;
            if (!save.Inventory.Remove(uid)) return ShopResult.CannotSellEquipped;
            save.Ash += (int)Math.Round(PriceOf(it.Rarity, Math.Max(1, it.FloorFound)) * SellBackRatio);
            return ShopResult.Ok;
        }
    }
}
