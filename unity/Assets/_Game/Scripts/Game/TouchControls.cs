// Nút cảm ứng dựng bằng hình học trong code (tác giả cho phép). Bố cục kiểu Blasphemous bản điện thoại:
// joystick trái; cột 4 nút nhỏ sát mép phải (Bình máu, Khiên, Kỹ năng, Lướt né); nút Đánh (vừa, trên),
// nút Nhảy (to nhất, dưới trái cột), nút Đổi vũ khí nhỏ cạnh nút Đánh; góc trên phải: Túi đồ, Tạm dừng.
using System.Collections.Generic;
using UnityEngine;

namespace Torments.Game
{
    public class TouchControls : MonoBehaviour
    {
        public static bool Active { get; private set; }
        public bool forceShow;                  // hiện cả khi chạy trên máy tính để test
        [Range(0.5f, 1.5f)] public float scale = 1f;

        class Button { public Btn id; public Vector2 center; public float radius; public string label; public bool held; public float skillFill = -1; }

        readonly List<Button> _buttons = new List<Button>();
        Vector2 _stickCenter; float _stickRadius;
        int _stickFinger = -1; Vector2 _stickPos;
        Texture2D _disc, _ring;
        GUIStyle _label;

        public static float SkillFill = 1f;     // 0..1, nút kỹ năng xám khi < 1
        public static bool SkillAvailable = false;

        void Awake()
        {
            _disc = MakeCircle(128, false);
            _ring = MakeCircle(128, true);
        }

        void Layout()
        {
            float u = Mathf.Min(Screen.width, Screen.height) / 10f * scale;   // đơn vị theo cạnh ngắn
            float m = u * 0.35f;
            _buttons.Clear();
            float colX = Screen.width - m - u * 0.55f;
            float small = u * 0.5f;
            // Cột phải từ trên xuống (tọa độ GUI: y tính từ trên).
            float yBottom = Screen.height - m - small;
            Add(Btn.Dash, colX, yBottom, small, "Lướt");
            Add(Btn.Skill, colX, yBottom - small * 2.3f, small, "Kỹ năng");
            Add(Btn.Block, colX, yBottom - small * 4.6f, small, "Khiên");
            Add(Btn.Flask, colX, yBottom - small * 6.9f, small, "Bình");
            float atkR = u * 0.75f, jumpR = u * 1.0f;
            Add(Btn.Jump, colX - small - m - jumpR, Screen.height - m - jumpR, jumpR, "Nhảy");
            Add(Btn.Attack, colX - small - m * 0.6f - atkR, Screen.height - m - jumpR * 2f - m - atkR, atkR, "Đánh");
            Add(Btn.Swap, colX - small - m * 0.6f - atkR * 2f - m - small * 0.8f, Screen.height - m - jumpR * 2f - m - atkR, small * 0.8f, "Đổi");
            Add(Btn.Pause, Screen.width - m - small * 0.7f, m + small * 0.7f, small * 0.7f, "II");
            Add(Btn.Bag, Screen.width - m * 2 - small * 2.1f, m + small * 0.7f, small * 0.7f, "Túi");
            _stickRadius = u * 1.1f;
            _stickCenter = new Vector2(m + _stickRadius * 1.2f, Screen.height - m - _stickRadius * 1.2f);
        }

        void Add(Btn id, float x, float y, float r, string label) => _buttons.Add(new Button { id = id, center = new Vector2(x, y), radius = r, label = label });

        void Update()
        {
            Active = forceShow || Input.touchSupported && Application.isMobilePlatform || Input.touchCount > 0;
            if (!Active) return;
            Layout();
            foreach (var b in _buttons) b.held = false;
            float move = 0; bool stickSeen = false;
            for (int i = 0; i < Input.touchCount; i++)
            {
                var t = Input.GetTouch(i);
                var p = new Vector2(t.position.x, Screen.height - t.position.y);
                if (t.phase == TouchPhase.Began && _stickFinger < 0 && p.x < Screen.width * 0.4f && p.y > Screen.height * 0.35f)
                { _stickFinger = t.fingerId; _stickCenter = p; }
                if (t.fingerId == _stickFinger)
                {
                    stickSeen = true;
                    if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) { _stickFinger = -1; continue; }
                    var d = p - _stickCenter;
                    _stickPos = Vector2.ClampMagnitude(d, _stickRadius);
                    move = Mathf.Abs(d.x) < _stickRadius * 0.15f ? 0 : Mathf.Clamp(d.x / (_stickRadius * 0.6f), -1, 1);
                    continue;
                }
                if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) continue;
                foreach (var b in _buttons)
                    if ((p - b.center).sqrMagnitude <= b.radius * b.radius * 1.35f) b.held = true;
            }
            if (!stickSeen) { _stickFinger = -1; _stickPos = Vector2.zero; }
            if (forceShow && Input.touchCount == 0 && Input.GetMouseButton(0))
            {
                var p = new Vector2(Input.mousePosition.x, Screen.height - Input.mousePosition.y);
                foreach (var b in _buttons) if ((p - b.center).sqrMagnitude <= b.radius * b.radius) b.held = true;
            }
            GameInput.SetTouchMove(move);
            for (int i = 0; i < (int)Btn.Count; i++) GameInput.SetTouch((Btn)i, false);
            foreach (var b in _buttons) if (b.held) GameInput.SetTouch(b.id, true);
        }

        static readonly Color Bronze = new Color(0.72f, 0.52f, 0.30f, 0.95f);
        static readonly Color Fill = new Color(0.08f, 0.05f, 0.05f, 0.55f);
        static readonly Color FillHeld = new Color(0.45f, 0.12f, 0.10f, 0.7f);

        void OnGUI()
        {
            if (!Active) return;
            if (_label == null) _label = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            // joystick
            DrawCircle(_stickCenter, _stickRadius, new Color(0, 0, 0, 0.3f), Bronze * new Color(1, 1, 1, 0.6f));
            DrawCircle(_stickCenter + _stickPos, _stickRadius * 0.42f, new Color(0.2f, 0.12f, 0.1f, 0.7f), Bronze);
            foreach (var b in _buttons)
            {
                bool grey = b.id == Btn.Skill && !SkillAvailable;
                var fill = b.held ? FillHeld : Fill;
                var ring = grey ? new Color(0.45f, 0.45f, 0.45f, 0.8f) : Bronze;
                DrawCircle(b.center, b.radius, fill, ring);
                if (b.id == Btn.Skill && SkillAvailable && SkillFill < 1f)
                    DrawCircle(b.center, b.radius * SkillFill, new Color(0.2f, 0.35f, 0.8f, 0.35f), Color.clear);
                _label.fontSize = Mathf.Max(10, (int)(b.radius * 0.45f));
                _label.normal.textColor = grey ? Color.gray : new Color(0.95f, 0.88f, 0.75f);
                GUI.Label(new Rect(b.center.x - b.radius, b.center.y - b.radius, b.radius * 2, b.radius * 2), b.label, _label);
            }
        }

        void DrawCircle(Vector2 c, float r, Color fill, Color ring)
        {
            var rect = new Rect(c.x - r, c.y - r, r * 2, r * 2);
            var old = GUI.color;
            if (fill.a > 0) { GUI.color = fill; GUI.DrawTexture(rect, _disc); }
            if (ring.a > 0) { GUI.color = ring; GUI.DrawTexture(rect, _ring); }
            GUI.color = old;
        }

        static Texture2D MakeCircle(int size, bool ringOnly)
        {
            var t = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            float c = (size - 1) / 2f, r = size / 2f - 1, w = size * 0.06f;
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    float a = Mathf.Clamp01(r - d + 0.5f);
                    if (ringOnly) a *= Mathf.Clamp01(d - (r - w) + 0.5f);
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            t.SetPixels32(px); t.Apply();
            return t;
        }
    }
}
