using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Torments.Core;

// Test lõi logic không cần Unity. Chạy: dotnet run --project tests/CoreTests
static class Program
{
    static int fails, passes;

    static void Check(bool ok, string name)
    {
        if (ok) passes++; else { fails++; Console.WriteLine("FAIL: " + name); }
    }

    static void Near(double a, double b, double tol, string name)
    {
        Check(Math.Abs(a - b) <= tol, name + $" (được {a:0.##}, cần {b:0.##})");
    }

    sealed class JsonSer : ISaveSerializer
    {
        static readonly JsonSerializerOptions O = new JsonSerializerOptions { IncludeFields = true };
        public string ToJson(SaveData d) { return JsonSerializer.Serialize(d, O); }
        public SaveData FromJson(string j) { return JsonSerializer.Deserialize<SaveData>(j, O); }
    }

    static int Main()
    {
        TestBalanceTable();
        TestCombat();
        TestLoot();
        TestShop();
        TestFloorFlow();
        TestSave();
        TestFoes();
        Console.WriteLine($"{passes} đạt, {fails} lỗi");
        return fails == 0 ? 0 : 1;
    }

    // Bảng "Sức mạnh mỗi giây theo bậc" trong CLAUDE.md.
    static void TestBalanceTable()
    {
        double[] sw = { 242, 338, 502, 784, 1218 }, bw = { 111, 147, 231, 400, 902 }, hg = { 167, 233, 300, 346, 571 };
        for (int t = 0; t < 5; t++)
        {
            Near(Balance.SwordDps(t), sw[t], 1, $"DPS Kiếm dày bậc {t}");
            Near(Balance.BowDps(t), bw[t], 1, $"DPS Cung bậc {t}");
            Near(Balance.HgDps(t), hg[t], 1, $"DPS Hộ giá bậc {t}");
        }
    }

    static void TestCombat()
    {
        Near(Combat.SwordHit(Rarity.Thuong), 100, 0.01, "Kiếm dày Thường 100");
        Near(Combat.BowHit(Rarity.Thuong), 50, 0.01, "Cung Thường 50");
        Near(Combat.HgWaveDamage(Rarity.Thuong), 500, 0.01, "Hộ giá mỗi đợt 500");
        Near(Combat.BowInterval(Rarity.Thuong, 0), 0.45 / 0.6, 0.001, "Cung lúc mới bắn 60% tốc độ");
        Near(Combat.BowInterval(Rarity.Thuong, 5), 0.45, 0.001, "Cung sau 1,5 giây đạt 100%");
        Near(Combat.SwordInterval(Rarity.TruyenThuyet), 0.75 / 1.1, 0.001, "Kiếm Truyền thuyết nhanh hơn 10%");

        var rng = new Rng(42); int crit = 0; const int N = 20000;
        for (int i = 0; i < N; i++) if (Combat.RollSword(Rarity.Thuong, rng, 1f).Crit) crit++;
        Near(crit / (double)N, 0.25, 0.015, "Tỉ lệ chí mạng 25%");

        var dot = new DotState(); dot.ApplyBleed(Rarity.Thuong);
        double total = 0; for (int i = 0; i < 100; i++) total += dot.Tick(0.1f);
        Near(total, 75, 0.5, "Chảy máu 5 giây = 75% một đòn");
        dot.ApplyBleed(Rarity.Thuong); dot.Tick(2f); dot.ApplyBleed(Rarity.Thuong);
        Near(dot.BleedLeft, 5, 0.001, "Chảy máu trúng lại chỉ làm mới thời gian");

        Check(Rules.BaseBars(1) == 12 && Rules.BaseBars(666) == 20, "Máu gốc 12 → 20 vạch");
        Check(Rules.MaxBars(666, Rarity.TruyenThuyet) == 36, "Tối đa 36 vạch với áo Truyền thuyết");
    }

    static void TestLoot()
    {
        var rng = new Rng(7);
        for (int i = 0; i < 2000; i++) Check(Loot.RollRarity(1, rng) == Rarity.Thuong, "Tầng 1 chỉ rơi đồ Thường");
        int maxSeen = 0;
        for (int i = 0; i < 5000; i++) maxSeen = Math.Max(maxSeen, (int)Loot.RollRarity(20, rng));
        Check(maxSeen == (int)Rarity.Hiem, "Tầng 20 rơi tối đa Hiếm");
        Check(Rules.MaxRarityForFloor(57) == Rarity.TruyenThuyet && Rules.MaxRarityForFloor(56) == Rarity.AnhHung, "Mốc Truyền thuyết ở tầng 57");
        var inv = new Inventory();
        for (int i = 0; i < 500; i++) Check(Loot.BossDrop(inv, 40, rng).Rarity >= Rarity.Hiem, "Boss tầng 40 rơi ít nhất Hiếm");
        var uids = new HashSet<long>(); foreach (var it in inv.Items) uids.Add(it.Uid);
        Check(uids.Count == inv.Items.Count, "Uid đồ không trùng");
    }

    static void TestShop()
    {
        var a = Shop.Generate(5, 123); var b = Shop.Generate(5, 123);
        Check(JsonSerializer.Serialize(a, new JsonSerializerOptions { IncludeFields = true }) == JsonSerializer.Serialize(b, new JsonSerializerOptions { IncludeFields = true }), "Hàng shop giống nhau khi sinh lại cùng seed");

        var s = SaveData.NewGame(9); s.Shop = Shop.Generate(1, s.Seed); s.Phase = FloorPhase.Shop;
        var e = s.Shop.Stock[0]; s.Ash = e.Price;
        int before = s.Inventory.Items.Count;
        Check(Shop.Buy(s, e.Id) == ShopResult.Ok && s.Ash == 0 && s.Inventory.Items.Count == before + 1, "Mua được, trừ tiền, thêm đồ");
        s.Ash = 99999;
        Check(Shop.Buy(s, e.Id) == ShopResult.AlreadySold && s.Inventory.Items.Count == before + 1, "Không mua trùng món đã bán");
        Check(Shop.Buy(s, 999) == ShopResult.NotFound, "Món không tồn tại");
        s.Ash = 0;
        Check(Shop.Buy(s, s.Shop.Stock[1].Id) == ShopResult.NotEnoughAsh && !s.Shop.Stock[1].Sold, "Thiếu tro thì không mua và không mất món");
        s.Ash = 99999;
        var flask = s.Shop.Stock.Find(x => x.Kind == ShopEntryKind.Flask);
        Check(Shop.Buy(s, flask.Id) == ShopResult.Ok && s.BonusFlasks == 1, "Mua bình máu thêm");
        Check(Shop.Sell(s, s.Inventory.Equipped[0]) == ShopResult.CannotSellEquipped, "Không bán đồ đang mặc");
        var extra = s.Inventory.Items[s.Inventory.Items.Count - 1];
        int ash0 = s.Ash;
        Check(Shop.Sell(s, extra.Uid) == ShopResult.Ok && s.Ash > ash0 && s.Inventory.Find(extra.Uid) == null, "Bán đồ không mặc");
        Check(Shop.Sell(s, extra.Uid) == ShopResult.NotFound, "Không bán lại món đã bán");
        FloorRun.LeaveShop(s);
        Check(Shop.Buy(s, s.Shop.Stock[2].Id) == ShopResult.ShopClosed, "Rời quầy thì không mua được nữa");
    }

    static void TestFloorFlow()
    {
        var s = SaveData.NewGame(5);
        Check(!FloorRun.BossDefeated(s), "Không thể thắng boss khi còn ở phase quái");
        Check(FloorRun.ClaimBossLoot(s) == null, "Không nhận loot sai bước");
        Check(FloorRun.MobsCleared(s) && FloorRun.BossDefeated(s), "Quái → boss → cám dỗ");
        Check(FloorRun.ResolveTemptation(s, FloorRun.TemptationOutcome.Refight, 1) && s.Phase == FloorPhase.Boss, "Sa ngã phải đánh lại boss");
        FloorRun.BossDefeated(s);
        Check(FloorRun.ResolveTemptation(s, FloorRun.TemptationOutcome.Sealed, 1) && s.CapturedDemons.Contains(1), "Đóng dấu thu phục quỷ");
        int n = s.Inventory.Items.Count;
        Check(FloorRun.ClaimBossLoot(s) != null && s.Phase == FloorPhase.Shop && s.Shop != null, "Loot boss rồi mở shop");
        Check(FloorRun.ClaimBossLoot(s) == null && s.Inventory.Items.Count == n + 1, "Loot boss chỉ nhận một lần");
        s.FlasksLeft = 0; s.RevivesLeft = 0; s.BonusFlasks = 1;
        Check(!FloorRun.NextFloor(s), "Phải rời shop mới sang tầng");
        Check(FloorRun.LeaveShop(s) && FloorRun.NextFloor(s) && s.Floor == 2, "Sang tầng 2");
        Check(s.FlasksLeft == 4 && s.BonusFlasks == 0 && s.RevivesLeft == 2 && s.Shop == null && s.Phase == FloorPhase.Mobs, "Tầng mới hồi bình máu và lượt hồi sinh");
        Check(FloorRun.UseRevive(s) && FloorRun.UseRevive(s) && !FloorRun.UseRevive(s), "Tối đa 2 lần hồi sinh mỗi tầng");
        Check(FloorRun.EnterFloor(s, 1) && !FloorRun.EnterFloor(s, 3), "Chỉ vào được tầng đã mở");
    }

    static void TestSave()
    {
        var dir = Path.Combine(Path.GetTempPath(), "t72-test-" + Guid.NewGuid().ToString("N"));
        var svc = new SaveService(dir, new JsonSer());
        LoadSource src;
        Check(svc.Load(out src) == null && src == LoadSource.NewGame, "Chưa có save thì tạo game mới");

        var s = SaveData.NewGame(77); s.Ash = 321; s.Floor = 3; s.HighestCleared = 2;
        svc.Save(s);
        var l = svc.Load(out src);
        Check(l != null && src == LoadSource.Main && l.Ash == 321 && l.Floor == 3 && l.Inventory.Items.Count == 5, "Lưu rồi đọc lại đúng");

        s.Ash = 500; svc.Save(s);
        Check(File.Exists(svc.BackupPath), "Có bản backup sau lần lưu thứ hai");
        File.WriteAllText(svc.MainPath, "T72S 1 deadbeef\n{\"Ash\":999999}");
        l = svc.Load(out src);
        Check(l != null && src == LoadSource.Backup && l.Ash == 321, "File chính sai checksum thì đọc backup");

        File.WriteAllText(svc.MainPath, "rác");
        File.Delete(svc.BackupPath);
        svc.Save(s);
        l = svc.Load(out src);
        Check(l != null && l.Ash == 500, "Lưu đè lên file hỏng vẫn được");

        // Giả lập mất điện giữa lúc thay file: file chính đã xóa, file tạm còn.
        File.Copy(svc.MainPath, svc.TempPath, true); File.Delete(svc.MainPath);
        l = svc.Load(out src);
        Check(l != null && src == LoadSource.Temp, "Mất file chính thì đọc file tạm");

        // Save bị sửa tay: uid trùng, trang bị trỏ sai, số âm.
        var bad = SaveData.NewGame(1); bad.Ash = -5; bad.Level = 9999;
        bad.Inventory.Items.Add(new ItemInstance { Uid = bad.Inventory.Items[0].Uid, Slot = GearSlot.Giay });
        bad.Inventory.Equipped[1] = 424242; bad.Inventory.NextUid = 1;
        var text = svc.Encode(bad); var fixedSave = svc.Decode(text);
        var uids = new HashSet<long>(); foreach (var it in fixedSave.Inventory.Items) uids.Add(it.Uid);
        Check(fixedSave.Ash == 0 && fixedSave.Level == 666 && uids.Count == fixedSave.Inventory.Items.Count
              && fixedSave.Inventory.Equipped[1] == 0 && fixedSave.Inventory.NextUid > 5, "Sửa save hỏng khi đọc");
        Directory.Delete(dir, true);
    }
    static void TestFoes()
    {
        // Luật 2/3: đứng đổi đòn thì người chơi chết khi boss mới mất 2/3 máu.
        double dps = Foes.PlayerDps(Rarity.Thuong, Rarity.Thuong, 1);
        Near(dps, 242 + 167, 2, "DPS người chơi bậc Thường cấp 1");
        double bossHp = Foes.BossHp(dps), playerHp = Rules.MaxBars(1, null) * Rules.HpPerBar;
        double bossDps = Foes.BossDps(playerHp);
        double playerDiesAt = playerHp / bossDps;               // giây
        Near(dps * playerDiesAt / bossHp, 2.0 / 3.0, 1e-9, "Luật 2/3");
        Near(Foes.BossHit(1200, 3, 1), 60, 1e-9, "Một đòn boss = dps × chu kỳ");
        Check(Foes.FloorLevel(1) == 1 && Foes.FloorLevel(72) == 666, "Cấp theo tầng 1 và 72");
        Check(Foes.FloorTier(7) == Rarity.CaoCap && Foes.FloorTier(6) == Rarity.Thuong, "Đồ đúng tầng 7 là Cao cấp");
        double prev = 0; bool grow = true;
        for (int f = 1; f <= 72; f++) { double h = Foes.BossHpForFloor(f); if (h <= prev || double.IsInfinity(h)) grow = false; prev = h; }
        Check(grow, "Máu boss tăng dần qua 72 tầng, không tràn số");
        Near(Foes.MobHp(Rarity.Thuong, 1), 320, 1e-9, "Máu quái nhỏ ≈ 3,2 đòn kiếm");
    }
}
