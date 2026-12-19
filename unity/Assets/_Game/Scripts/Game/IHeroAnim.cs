// Cách PlayerController điều khiển hình nhân vật, không quan tâm bên dưới là
// Animator của Unity (AnimatorBridge) hay bộ phát clip tự viết (SpriteAnimator).
using System;

namespace Torments.Game
{
    public interface IHeroAnim
    {
        /// Có state/clip tên này không.
        bool Has(string name);
        /// Chạy state/clip. restart=false: đang chạy đúng cái đó thì giữ nguyên.
        bool Play(string name, bool restart = false);
        /// Gọi mỗi khung từ PlayerController (thời gian game, 0 khi hit-stop).
        void Tick(float dt);
        /// Hệ số tốc độ phát (1 = bình thường).
        float speed { get; set; }
        /// Tên state/clip đang chạy (tên đã truyền vào Play).
        string Current { get; }
        /// Clip không lặp đã chạy hết.
        bool Done { get; }
        /// Độ dài clip tính bằng giây ở tốc độ 1 (0 nếu không tìm thấy).
        float ClipLength(string name);

        event Action<string> OnEvent;      // hitbox_on, hitbox_off, dodge_cancel, cancel_window, cast_release
        event Action<string> OnFinished;
    }
}
