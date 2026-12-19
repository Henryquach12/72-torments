// Nối Animator của Unity với PlayerController. Gắn cùng GameObject với Animator (con "Visual" của Player).
//
// Cách dùng khi tự làm clip trong cửa sổ Animation:
//  - Tên state trong Animator Controller = tên game gọi: idle, walk, run, jump_up, jump_apex, jump_fall, land,
//    combo1/combo2/combo3 (hoặc chỉ attack), dash, air_dash, block_ready, block_hold, parry, heal, cast,
//    draw, quick_shot, hurt, death.
//  - Không cần nối mũi tên giữa các state: code tự gọi Play theo tên.
//  - Mốc trong clip: Add Animation Event, chọn hàm OnAnimEvent(string) rồi gõ hitbox_on / hitbox_off /
//    dodge_cancel / cancel_window / cast_release; hoặc chọn thẳng hàm HitboxOn, HitboxOff, DodgeCancel,
//    CancelWindow, CastRelease.
//  - Clip đòn đánh, lướt, bị đánh, chết... phải tắt Loop Time; idle, run, walk bật Loop Time.
//  - Đừng tạo key Scale cho Visual: code lật hướng bằng scale.x.
using System;
using UnityEngine;

namespace Torments.Game
{
    [RequireComponent(typeof(Animator))]
    public class AnimatorBridge : MonoBehaviour, IHeroAnim
    {
        Animator _a;
        string _current;
        int _hash;
        bool _done, _justPlayed;

        public float speed { get; set; } = 1f;
        public string Current => _current;
        public bool Done => _done;

        public event Action<string> OnEvent;
        public event Action<string> OnFinished;

        void Awake()
        {
            _a = GetComponent<Animator>();
            _a.applyRootMotion = false;
            _a.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        }

        // Chạy mỗi khung kể cả lúc hit-stop: khựng hình đúng theo GameFeel.
        void Update()
        {
            if (_a != null) _a.speed = GameFeel.Stopped ? 0f : speed;
        }

        public bool Has(string name) =>
            _a != null && _a.runtimeAnimatorController != null && _a.HasState(0, Animator.StringToHash(name));

        public bool Play(string name, bool restart = false)
        {
            if (!restart && _current == name) return true;
            if (!Has(name)) return false;
            _current = name; _hash = Animator.StringToHash(name);
            _done = false; _justPlayed = true;
            _a.Play(_hash, 0, 0f);
            return true;
        }

        public void Tick(float dt)
        {
            if (_a == null || _current == null || _done) return;
            // Animator chỉ đổi state ở lần cập nhật kế tiếp sau Play.
            if (_justPlayed) { _justPlayed = false; return; }
            var info = _a.GetCurrentAnimatorStateInfo(0);
            bool finished = info.shortNameHash == _hash
                ? !info.loop && info.normalizedTime >= 1f
                : !_a.IsInTransition(0);   // tự rời state qua mũi tên do người dùng nối
            if (finished) { _done = true; OnFinished?.Invoke(_current); }
        }

        public float ClipLength(string name)
        {
            if (_a == null || _a.runtimeAnimatorController == null) return 0f;
            foreach (var c in _a.runtimeAnimatorController.animationClips)
                if (c != null && (c.name == name || c.name.EndsWith("_" + name))) return c.length;
            return 0f;
        }

        // ---------- hàm cho Animation Event ----------
        public void OnAnimEvent(string e) => OnEvent?.Invoke(e);
        public void HitboxOn() => OnEvent?.Invoke("hitbox_on");
        public void HitboxOff() => OnEvent?.Invoke("hitbox_off");
        public void DodgeCancel() => OnEvent?.Invoke("dodge_cancel");
        public void CancelWindow() => OnEvent?.Invoke("cancel_window");
        public void CastRelease() => OnEvent?.Invoke("cast_release");
    }
}
