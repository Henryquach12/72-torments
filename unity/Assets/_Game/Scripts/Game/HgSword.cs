// Hộ giá: thanh gươm KHỔNG LỒ (to bằng cả màn hình, tác giả yêu cầu) cắm từ trời xuống, 5 đợt sát thương lan khắp màn hình.
// Cỡ gươm tự tính theo khung nhìn camera: cao viewHeights lần chiều cao màn hình, mũi cắm xuống đất, chuôi vượt mép trên.
// Boss chắc chắn trúng. Clip "plunge" (tham-khao/MainChar/Thanhkiemtrieuhoituhopahp.png) bắn sự kiện impact, wave_1..5;
// thiếu clip thì chạy theo giờ.
using System.Collections.Generic;
using UnityEngine;
using Torments.Core;

namespace Torments.Game
{
    public class HgSword : MonoBehaviour
    {
        public float waveDamage;
        public Rarity tier;
        public LayerMask mask = ~0;
        public GameObject owner;
        public float range = 12f;               // nửa bề rộng vùng lan, đặt lại theo bề ngang màn hình lúc gọi
        public float viewHeights = 1.5f;      // chiều cao gươm = viewHeights × khung nhìn ĐÃ lùi
        public static float zoomOut = 1.7f;   // camera lùi bao nhiêu lần khi triệu hồi
        public float sinkFraction = 0.14f;    // phần gươm cắm ngập dưới mặt đất (tác giả: cắm sâu hơn)
        public float minRange = 14f;          // nửa bề rộng vùng lan tối thiểu (phủ cả đấu trường)
        float _groundY;
        Sprite _crack;
        SpriteAnimator _anim;
        int _waves;
        float _t;
        bool _evented;

        public static HgSword Summon(GameObject prefab, PlayerController p, float waveDamage, Rarity tier, LayerMask mask)
        {
            GameObject go = prefab != null ? Instantiate(prefab) : new GameObject("HgSword");
            go.SetActive(true);
            if (!go.TryGetComponent<HgSword>(out var s)) s = go.AddComponent<HgSword>();
            s.waveDamage = waveDamage; s.tier = tier; s.mask = mask; s.owner = p.gameObject;
            // Camera lùi ra 1,6 lần trong lúc gươm rơi: nhân vật nhỏ xíu, gươm vẫn kín màn hình.
            CameraRig.Zoom(zoomOut, 0.35f, 1.7f, 0.7f);
            var cam = Camera.main;
            float aspect = cam != null ? cam.aspect : 16f / 9f;
            float baseH = CameraRig.I != null ? CameraRig.I.BaseViewHeight : (cam != null ? cam.orthographicSize * 2f : 7.2f);
            float viewH = baseH * zoomOut;
            float halfW = viewH * 0.5f * aspect;
            // gươm rơi TRÙM lên chỗ nhân vật đứng (nhân vật bất tử khi triệu hồi, không nhận sát thương)
            float x = p.transform.position.x + p.Facing * 0.4f;
            var level = Object.FindAnyObjectByType<LevelBuilder>();
            float groundY = level != null ? level.groundY : p.transform.position.y;
            s._groundY = groundY;
            s.range = Mathf.Max(halfW * 1.1f, s.minRange);
            float h = s.FitToView(viewH);
            // cắm ngập: hạ gươm xuống dưới mặt đất; gươm vẽ SAU lớp nền nên phần dưới bị đất che
            go.transform.position = new Vector3(x, groundY - h * s.sinkFraction, 0);
            return s;
        }

        /// Phóng cả gươm (mọi khung) để khung cao nhất bằng viewHeights × chiều cao màn hình.
        public float FitToView(float viewH)
        {
            var a = GetComponentInChildren<SpriteAnimator>(true);
            if (a == null) return 0;
            float tallest = 0;
            foreach (var set in a.sets)
                if (set != null)
                    foreach (var c in set.clips)
                        if (c.frames != null)
                            foreach (var f in c.frames) if (f != null) tallest = Mathf.Max(tallest, f.bounds.size.y);
            if (tallest <= 0) return 0;
            a.transform.localScale = Vector3.one * (viewH * viewHeights / tallest);
            var sr = a.GetComponent<SpriteRenderer>();
            if (sr != null) sr.sortingOrder = -12;           // sau nền (-10/-9), sau nhân vật (10)
            var plunge = SpriteClipSet.Find(a.sets, "plunge");
            if (plunge != null && plunge.frames.Length > 0) _crack = plunge.frames[0];   // khe nứt tím đỏ
            return viewH * viewHeights;
        }

        void Start()
        {
            _anim = GetComponentInChildren<SpriteAnimator>();
            if (_anim != null)
            {
                _anim.OnEvent += OnEvent;
                _anim.OnFinished += _ => Destroy(gameObject, 0.1f);
                _evented = _anim.Play("plunge", true) && HasWaveEvents();
            }
        }

        bool HasWaveEvents()
        {
            var c = SpriteClipSet.Find(_anim.sets, "plunge");
            if (c?.events == null) return false;
            foreach (var e in c.events) if (e.name.StartsWith("wave")) return true;
            return false;
        }

        void Update()
        {
            float dt = GameFeel.Delta;
            if (dt <= 0) return;
            _anim?.Tick(dt);
            _t += dt;
            if (!_evented)
            {
                // dự phòng: chạm đất ở 0,35 giây, 5 đợt cách nhau 0,25 giây
                while (_waves < Rules.HgWaves && _t >= 0.35f + _waves * 0.25f) { if (_waves == 0) Impact(); Wave(); }
                if (_t > 2f && (_anim == null || _anim.Current != "plunge")) Destroy(gameObject);
            }
        }

        void OnEvent(string e)
        {
            if (e == "impact") Impact();
            else if (e.StartsWith("wave") && _waves < Rules.HgWaves) Wave();
        }

        void Impact() { GameFeel.HitStop(0.18f); GameFeel.Shake(0.6f, 0.7f); SpawnCracks(1.4f); }

        // Vết nứt lan dọc mặt đất ra hai bên (dùng sprite khe nứt của sheet gươm, chỉ phóng/dịch/mờ).
        void SpawnCracks(float scale)
        {
            if (_crack == null) return;
            for (int side = -1; side <= 1; side += 2)
            {
                var go = new GameObject("HgCrack");
                go.transform.position = new Vector3(transform.position.x, _groundY + 0.15f, 0);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = _crack; sr.sortingOrder = 6;
                float k = 1.6f / Mathf.Max(0.01f, _crack.bounds.size.y) * scale;
                go.transform.localScale = new Vector3(side * k * 1.8f, k * 0.55f, 1);
                var c = go.AddComponent<HgCrack>();
                c.speed = side * range / 0.55f; c.life = 0.55f;
            }
        }

        readonly HashSet<IDamageable> _tmp = new HashSet<IDamageable>();

        void Wave()
        {
            _waves++;
            _tmp.Clear();
            var hits = Physics2D.OverlapBoxAll(new Vector2(transform.position.x, _groundY + 5f), new Vector2(range * 2, 12f), 0, mask);
            foreach (var h in hits)
            {
                if (owner != null && h.transform.IsChildOf(owner.transform)) continue;
                var d = h.GetComponentInParent<IDamageable>();
                if (d == null || !d.Alive || !_tmp.Add(d)) continue;
                float lost = d.TakeHit(new DamageInfo { amount = waveDamage, tier = tier, source = transform.position, knockback = 1.5f, attacker = owner });
                if (lost > 0) FloatingText.Spawn(h.bounds.center + Vector3.up * 0.8f, Mathf.RoundToInt(lost).ToString(), false);
            }
            GameFeel.Shake(0.25f, 0.22f);
            SpawnCracks(1f + 0.15f * _waves);
        }
    }

    // Một vết nứt chạy ra xa rồi mờ dần.
    public class HgCrack : MonoBehaviour
    {
        public float speed, life = 0.5f;
        float _t; SpriteRenderer _sr;
        void Awake() { _sr = GetComponent<SpriteRenderer>(); }
        void Update()
        {
            float dt = GameFeel.Delta;
            _t += dt;
            transform.position += Vector3.right * speed * dt;
            var c = _sr.color; c.a = Mathf.Clamp01(1f - _t / life); _sr.color = c;
            if (_t >= life) Destroy(gameObject);
        }
    }
}
