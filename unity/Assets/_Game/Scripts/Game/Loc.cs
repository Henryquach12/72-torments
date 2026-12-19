// Chữ trong game lấy từ file dịch Resources/Lang/<mã>.txt (mỗi dòng "khóa=giá trị", dòng bắt đầu bằng # là chú thích).
// Bản tiếng Việt làm trước; thêm en.txt là có tiếng Anh. Thiếu khóa thì hiện chính khóa để dễ thấy.
using System.Collections.Generic;
using UnityEngine;

namespace Torments.Game
{
    public static class Loc
    {
        static Dictionary<string, string> _map;
        static string _lang = "vi";

        public static string Language
        {
            get => _lang;
            set { _lang = value; _map = null; }
        }

        static void Load()
        {
            _map = new Dictionary<string, string>();
            var ta = Resources.Load<TextAsset>("Lang/" + _lang);
            if (ta == null && _lang != "vi") ta = Resources.Load<TextAsset>("Lang/vi");
            if (ta == null) return;
            foreach (var raw in ta.text.Split('\n'))
            {
                var line = raw.TrimEnd('\r');
                if (line.Length == 0 || line[0] == '#') continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                _map[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim().Replace("\\n", "\n");
            }
        }

        public static string T(string key)
        {
            if (_map == null) Load();
            return _map.TryGetValue(key, out var v) ? v : key;
        }

        public static string T(string key, params object[] args)
        {
            var f = T(key);
            try { return string.Format(f, args); } catch (System.FormatException) { return f; }
        }
    }
}
