// Gộp input bàn phím (khi test trên máy) và nút cảm ứng (TouchControls) thành một trạng thái mỗi khung.
using UnityEngine;

namespace Torments.Game
{
    public enum Btn { Jump, Attack, Dash, Block, Skill, Flask, Swap, Bag, Pause, Count }

    public static class GameInput
    {
        public static float MoveX;           // -1..1
        static readonly bool[] _held = new bool[(int)Btn.Count];
        static readonly bool[] _prev = new bool[(int)Btn.Count];
        static readonly bool[] _touch = new bool[(int)Btn.Count];
        static float _touchMove;
        static int _frame = -1;

        // TouchControls gọi mỗi khung trước khi người chơi đọc.
        public static void SetTouch(Btn b, bool held) { _touch[(int)b] = held; }
        public static void SetTouchMove(float x) { _touchMove = x; }

        static void Refresh()
        {
            if (_frame == Time.frameCount) return;
            _frame = Time.frameCount;
            for (int i = 0; i < _held.Length; i++) _prev[i] = _held[i];

            float kx = 0;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) kx -= 1;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) kx += 1;
            MoveX = Mathf.Abs(_touchMove) > Mathf.Abs(kx) ? _touchMove : kx;

            Set(Btn.Jump, Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow));
            Set(Btn.Attack, Input.GetKey(KeyCode.J) || Input.GetMouseButton(0) && !TouchControls.Active);
            Set(Btn.Dash, Input.GetKey(KeyCode.K) || Input.GetKey(KeyCode.LeftShift));
            Set(Btn.Block, Input.GetKey(KeyCode.L));
            Set(Btn.Skill, Input.GetKey(KeyCode.U));
            Set(Btn.Flask, Input.GetKey(KeyCode.H));
            Set(Btn.Swap, Input.GetKey(KeyCode.Q));
            Set(Btn.Bag, Input.GetKey(KeyCode.Tab) || Input.GetKey(KeyCode.I));
            Set(Btn.Pause, Input.GetKey(KeyCode.Escape) || Input.GetKey(KeyCode.P));
        }

        static void Set(Btn b, bool key) { _held[(int)b] = key || _touch[(int)b]; }

        public static bool Held(Btn b) { Refresh(); return _held[(int)b]; }
        public static bool Pressed(Btn b) { Refresh(); return _held[(int)b] && !_prev[(int)b]; }
        public static bool Released(Btn b) { Refresh(); return !_held[(int)b] && _prev[(int)b]; }
        public static float Move { get { Refresh(); return MoveX; } }
    }
}
