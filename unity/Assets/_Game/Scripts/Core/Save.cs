using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Torments.Core
{
    public enum FloorPhase { Mobs = 0, Boss = 1, Temptation = 2, Loot = 3, Shop = 4, Cleared = 5 }

    // Toàn bộ tiến trình lưu xuống file. Chỉ dùng kiểu mà JsonUtility của Unity đọc được:
    // field public, List, mảng, enum; không Dictionary, không Nullable.
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 1;
        public int Version = CurrentVersion;
        public uint Seed = 1;
        public uint RngState = 1;

        public int Level = 1;
        public long Xp;
        public int Ash;

        public int Floor = 1;
        public int HighestCleared;
        public FloorPhase Phase = FloorPhase.Mobs;
        public float CheckpointX;            // vị trí đèn xương gần nhất trên trục tiến của tầng
        public int FlasksLeft = Rules.FlasksPerFloor;
        public int BonusFlasks;              // bình mua thêm ở shop, dùng cho tầng kế tiếp
        public int RevivesLeft = Rules.RevivesPerFloor;

        public Inventory Inventory = new Inventory();
        public ShopState Shop;               // null khi chưa mở quầy
        public List<int> CapturedDemons = new List<int>();

        public bool Muted;
        public string Language = "vi";

        public static SaveData NewGame(uint seed)
        {
            var s = new SaveData { Seed = seed == 0 ? 1u : seed };
            s.RngState = s.Seed;
            var inv = s.Inventory;
            for (int i = 0; i < 5; i++) inv.Equip(inv.Add((GearSlot)i, Rarity.Thuong, 1).Uid);
            return s;
        }

        // Kiểm tra và sửa các giá trị vô lý sau khi đọc file (save cũ, sửa tay, lỗi ghi).
        public void Sanitize()
        {
            if (Inventory == null) Inventory = new Inventory();
            Inventory.Repair();
            if (CapturedDemons == null) CapturedDemons = new List<int>();
            Level = Rules.Clamp(Level, 1, Rules.MaxLevel);
            Floor = Rules.Clamp(Floor, 1, Rules.FloorCount);
            HighestCleared = Rules.Clamp(HighestCleared, 0, Rules.FloorCount);
            if (Ash < 0) Ash = 0;
            if (Xp < 0) Xp = 0;
            FlasksLeft = Rules.Clamp(FlasksLeft, 0, Rules.FlasksPerFloor + Core.Shop.MaxBonusFlasks);
            BonusFlasks = Rules.Clamp(BonusFlasks, 0, Core.Shop.MaxBonusFlasks);
            RevivesLeft = Rules.Clamp(RevivesLeft, 0, Rules.RevivesPerFloor);
            if (!Enum.IsDefined(typeof(FloorPhase), Phase)) Phase = FloorPhase.Mobs;
            // JsonUtility không lưu được null: quầy rỗng (Floor 0) nghĩa là chưa mở quầy.
            if (Shop != null && (Shop.Stock == null || Shop.Floor <= 0)) Shop = null;
            if (string.IsNullOrEmpty(Language)) Language = "vi";
            if (RngState == 0) RngState = Seed == 0 ? 1u : Seed;
        }
    }

    public interface ISaveSerializer
    {
        string ToJson(SaveData data);
        SaveData FromJson(string json);
    }

    public interface IFileStore
    {
        bool Exists(string path);
        string Read(string path);
        void WriteAndFlush(string path, string content);
        void Copy(string src, string dst);
        void Move(string src, string dst);
        void Delete(string path);
    }

    public sealed class DiskFileStore : IFileStore
    {
        public bool Exists(string p) { return File.Exists(p); }
        public string Read(string p) { return File.ReadAllText(p, Encoding.UTF8); }
        public void WriteAndFlush(string p, string c)
        {
            var dir = Path.GetDirectoryName(p);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            using (var fs = new FileStream(p, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                var bytes = new UTF8Encoding(false).GetBytes(c);
                fs.Write(bytes, 0, bytes.Length);
                fs.Flush(true);
            }
        }
        public void Copy(string s, string d) { File.Copy(s, d, true); }
        public void Move(string s, string d) { File.Move(s, d); }
        public void Delete(string p) { if (File.Exists(p)) File.Delete(p); }
    }

    public enum LoadSource { Main, Temp, Backup, NewGame }

    // Ghi nguyên tử: ghi vào .tmp rồi mới thay file chính, giữ bản trước ở .bak.
    // Mỗi file có dòng đầu "T72S <phiên bản> <checksum>" để phát hiện file hỏng.
    public sealed class SaveService
    {
        const string Magic = "T72S";
        readonly IFileStore fs;
        readonly ISaveSerializer ser;
        public readonly string MainPath, TempPath, BackupPath;

        public SaveService(string directory, ISaveSerializer serializer, IFileStore store = null, string fileName = "save.json")
        {
            fs = store ?? new DiskFileStore();
            ser = serializer;
            MainPath = Path.Combine(directory, fileName);
            TempPath = MainPath + ".tmp";
            BackupPath = MainPath + ".bak";
        }

        public static uint Checksum(string s)
        {
            uint h = 2166136261u;
            for (int i = 0; i < s.Length; i++) { h ^= s[i]; h *= 16777619u; }
            return h;
        }

        public string Encode(SaveData d)
        {
            var json = ser.ToJson(d);
            return Magic + " " + SaveData.CurrentVersion + " " + Checksum(json).ToString("x8") + "\n" + json;
        }

        public SaveData Decode(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            int nl = text.IndexOf('\n'); if (nl < 0) return null;
            var head = text.Substring(0, nl).Split(' ');
            if (head.Length != 3 || head[0] != Magic) return null;
            var json = text.Substring(nl + 1);
            if (Checksum(json).ToString("x8") != head[2]) return null;
            SaveData d;
            try { d = ser.FromJson(json); } catch (Exception) { return null; }
            if (d == null) return null;
            d.Sanitize();
            return d;
        }

        public void Save(SaveData d)
        {
            var text = Encode(d);
            fs.WriteAndFlush(TempPath, text);
            if (Decode(fs.Read(TempPath)) == null) throw new IOException("Ghi save thất bại: file tạm không đọc lại được.");
            if (fs.Exists(MainPath))
            {
                fs.Copy(MainPath, BackupPath);
                fs.Delete(MainPath);
            }
            fs.Move(TempPath, MainPath);
        }

        public SaveData Load(out LoadSource source)
        {
            foreach (var (path, src) in new[] { (MainPath, LoadSource.Main), (TempPath, LoadSource.Temp), (BackupPath, LoadSource.Backup) })
            {
                if (!fs.Exists(path)) continue;
                SaveData d = null;
                try { d = Decode(fs.Read(path)); } catch (Exception) { }
                if (d != null) { source = src; return d; }
            }
            source = LoadSource.NewGame;
            return null;
        }
    }
}
