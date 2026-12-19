// Phát clip sprite theo thời gian thực của game (bị hit-stop làm khựng), bắn sự kiện theo khung.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Torments.Game
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class SpriteAnimator : MonoBehaviour, IHeroAnim
    {
        public List<SpriteClipSet> sets = new List<SpriteClipSet>();
        public float speed { get; set; } = 1f;

        public event Action<string> OnEvent;      // tên sự kiện (hitbox_on, cancel_window...)
        public event Action<string> OnFinished;   // clip không lặp đã chạy hết

        SpriteRenderer _sr;
        SpriteClip _clip;
        int _frame;
        float _t;
        bool _done;

        public string Current => _clip != null ? _clip.name : null;
        public bool Done => _done;
        public float Normalized
        {
            get
            {
                if (_clip == null) return 1;
                float len = _clip.Length, el = _t;
                for (int i = 0; i < _frame; i++) el += _clip.durations[i];
                return len > 0 ? Mathf.Clamp01(el / len) : 1;
            }
        }

        void Awake() { _sr = GetComponent<SpriteRenderer>(); }

        public bool Has(string clipName) => SpriteClipSet.Find(sets, clipName) != null;

        public float ClipLength(string clipName) { var c = SpriteClipSet.Find(sets, clipName); return c != null ? c.Length : 0f; }

        /// Chạy clip. restart=false: nếu đang chạy đúng clip đó thì giữ nguyên.
        public bool Play(string clipName, bool restart = false)
        {
            if (!restart && _clip != null && _clip.name == clipName) return true;
            var c = SpriteClipSet.Find(sets, clipName);
            if (c == null || c.frames == null || c.frames.Length == 0) return false;
            _clip = c; _frame = 0; _t = 0; _done = false;
            Apply();
            Fire(0);
            return true;
        }

        public void Tick(float dt)
        {
            if (_clip == null || _done) return;
            _t += dt * speed;
            while (!_done && _t >= Dur(_frame))
            {
                _t -= Dur(_frame);
                _frame++;
                if (_frame >= _clip.frames.Length)
                {
                    if (_clip.loop) { _frame = 0; }
                    else { _frame = _clip.frames.Length - 1; _done = true; Apply(); OnFinished?.Invoke(_clip.name); return; }
                }
                Apply();
                Fire(_frame);
            }
        }

        float Dur(int i)
        {
            if (_clip.durations == null || i >= _clip.durations.Length) return 0.1f;
            return Mathf.Max(0.001f, _clip.durations[i]);
        }

        void Apply() { if (_sr != null) _sr.sprite = _clip.frames[_frame]; }

        void Fire(int frame)
        {
            if (_clip.events == null) return;
            foreach (var e in _clip.events) if (e.frame == frame) OnEvent?.Invoke(e.name);
        }
    }
}
