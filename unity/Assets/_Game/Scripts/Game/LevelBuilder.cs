// Dựng một tầng tuyến tính theo trục X: nền chính, các gờ đất hơi cao (nhảy lên từ dưới được) để né chiêu,
// các khu dọn quái và đấu trường boss có cổng đóng. Khối nền vẽ bằng hình học (chưa có tileset trong tham-khao).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Torments.Game
{
    public enum ZoneKind { Start, Mobs, Rest, Boss, Exit }

    [Serializable]
    public class Zone
    {
        public ZoneKind kind;
        public float x0, x1;
        public bool cleared;
        public float Center => (x0 + x1) * 0.5f;
    }

    [Serializable]
    public class LedgeSpec { public float x, width, height; public LedgeSpec(float x, float w, float h) { this.x = x; width = w; height = h; } }

    public class LevelBuilder : MonoBehaviour
    {
        public static readonly Color StoneTop = new Color(0.36f, 0.27f, 0.25f);
        public static readonly Color StoneBody = new Color(0.16f, 0.10f, 0.10f);

        public float groundY = 0f;
        public List<Zone> zones = new List<Zone>();
        public float length;
        public Transform bossGateLeft, bossGateRight;
        public Vector2 playerSpawn;

        static Sprite _white;
        public static Sprite White
        {
            get
            {
                if (_white == null)
                {
                    var t = new Texture2D(4, 4) { filterMode = FilterMode.Point };
                    var c = new Color32[16]; for (int i = 0; i < 16; i++) c[i] = new Color32(255, 255, 255, 255);
                    t.SetPixels32(c); t.Apply();
                    _white = Sprite.Create(t, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4);
                }
                return _white;
            }
        }

        /// Bố cục tầng demo (đơn vị Unity, nhân vật cao ~1,9).
        public void BuildDemoFloor()
        {
            foreach (Transform c in transform) Destroy(c.gameObject);
            zones.Clear();
            zones.Add(new Zone { kind = ZoneKind.Start, x0 = 0, x1 = 10 });
            zones.Add(new Zone { kind = ZoneKind.Mobs, x0 = 10, x1 = 32 });
            zones.Add(new Zone { kind = ZoneKind.Rest, x0 = 32, x1 = 38 });
            zones.Add(new Zone { kind = ZoneKind.Mobs, x0 = 38, x1 = 62 });
            zones.Add(new Zone { kind = ZoneKind.Rest, x0 = 62, x1 = 68 });
            zones.Add(new Zone { kind = ZoneKind.Boss, x0 = 68, x1 = 90 });
            zones.Add(new Zone { kind = ZoneKind.Exit, x0 = 90, x1 = 96 });
            length = 96;
            playerSpawn = new Vector2(3, groundY + 0.05f);

            Block("Ground", -6, length + 6, groundY - 6, groundY, false);
            Block("WallL", -7, -5, groundY, groundY + 14, false);
            Block("WallR", length + 5, length + 7, groundY, groundY + 14, false);

            var ledges = new[]
            {
                new LedgeSpec(15, 3.0f, 1.1f), new LedgeSpec(22, 2.5f, 1.3f), new LedgeSpec(28, 3.0f, 1.0f),
                new LedgeSpec(43, 3.0f, 1.2f), new LedgeSpec(50, 2.5f, 1.0f), new LedgeSpec(56, 3.5f, 1.3f),
                // đấu trường boss: 2 gờ hai bên + 1 gờ giữa cao 1,6 (đỉnh nhảy ≈1,76) để né lao khiên và tia
                new LedgeSpec(72, 3.0f, 1.2f), new LedgeSpec(79, 3.0f, 1.6f), new LedgeSpec(86, 3.0f, 1.2f),
            };
            foreach (var l in ledges) Ledge(l);

            bossGateLeft = Block("BossGateL", 67.4f, 68f, groundY, groundY + 12, false).transform;
            bossGateRight = Block("BossGateR", 90f, 90.6f, groundY, groundY + 12, false).transform;
            SetGate(bossGateLeft, false);
            SetGate(bossGateRight, false);
        }

        public Zone ZoneAt(float x)
        {
            foreach (var z in zones) if (x >= z.x0 && x < z.x1) return z;
            return null;
        }

        public static void SetGate(Transform gate, bool closed)
        {
            if (gate == null) return;
            gate.gameObject.SetActive(closed);
        }

        GameObject Block(string name, float x0, float x1, float y0, float y1, bool oneWay)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3((x0 + x1) / 2, (y0 + y1) / 2, 0);
            go.layer = 0;
            var col = go.AddComponent<BoxCollider2D>();
            col.size = new Vector2(x1 - x0, y1 - y0);
            if (oneWay)
            {
                col.usedByEffector = true;
                var eff = go.AddComponent<PlatformEffector2D>();
                eff.useOneWay = true; eff.surfaceArc = 170;
            }
            var body = new GameObject("Body");
            body.transform.SetParent(go.transform, false);
            var sr = body.AddComponent<SpriteRenderer>();
            sr.sprite = White; sr.color = StoneBody; sr.sortingOrder = -10;
            body.transform.localScale = new Vector3(x1 - x0, y1 - y0, 1);
            var top = new GameObject("Top");
            top.transform.SetParent(go.transform, false);
            var tr = top.AddComponent<SpriteRenderer>();
            tr.sprite = White; tr.color = StoneTop; tr.sortingOrder = -9;
            top.transform.localPosition = new Vector3(0, (y1 - y0) / 2 - 0.06f, 0);
            top.transform.localScale = new Vector3(x1 - x0, 0.12f, 1);
            return go;
        }

        void Ledge(LedgeSpec l)
        {
            // Gờ đất đặc từ nền lên (không lơ lửng), nhảy lên từ dưới được nhờ one-way ở phần mặt.
            Block("Ledge", l.x - l.width / 2, l.x + l.width / 2, groundY, groundY + l.height, true);
        }
    }
}
