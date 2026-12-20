using UnityEngine;

/// <summary>Bàn phím (PC) + nút cảm ứng (Android) gộp một chỗ. Gọi Tick() mỗi frame trước Player.</summary>
public static class GameInput
{
    public static float Move;
    public static bool AttackDown, DashDown, HealDown, RestartDown;

    public enum Btn { Left, Right, Attack, Dash, Heal }
    public static bool ShowTouch => Input.touchSupported;

    static readonly bool[] _held = new bool[5];
    static readonly bool[] _prev = new bool[5];

    /// <summary>Hình chữ nhật nút (toạ độ pixel, gốc trên-trái).</summary>
    public static Rect Rect(Btn b)
    {
        float u = Screen.height / 720f, W = Screen.width, H = Screen.height;
        switch (b)
        {
            case Btn.Left:   return new Rect(40 * u, H - 170 * u, 130 * u, 130 * u);
            case Btn.Right:  return new Rect(190 * u, H - 170 * u, 130 * u, 130 * u);
            case Btn.Attack: return new Rect(W - 210 * u, H - 220 * u, 170 * u, 170 * u);
            case Btn.Dash:   return new Rect(W - 380 * u, H - 150 * u, 120 * u, 120 * u);
            default:         return new Rect(W - 330 * u, H - 290 * u, 100 * u, 100 * u);
        }
    }

    public static bool Held(Btn b) => _held[(int)b];

    public static void Tick()
    {
        for (int i = 0; i < _held.Length; i++) { _prev[i] = _held[i]; _held[i] = false; }

        if (ShowTouch)
        {
            for (int t = 0; t < Input.touchCount; t++)
            {
                var tc = Input.GetTouch(t);
                if (tc.phase == TouchPhase.Ended || tc.phase == TouchPhase.Canceled) continue;
                var p = new Vector2(tc.position.x, Screen.height - tc.position.y);
                for (int i = 0; i < _held.Length; i++)
                    if (Rect((Btn)i).Contains(p)) _held[i] = true;
            }
        }

        float mv = 0f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) || _held[(int)Btn.Left]) mv -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) || _held[(int)Btn.Right]) mv += 1f;
        Move = mv;

        AttackDown = Input.GetKeyDown(KeyCode.J) || Input.GetKeyDown(KeyCode.Z) || Edge(Btn.Attack);
        DashDown = Input.GetKeyDown(KeyCode.K) || Input.GetKeyDown(KeyCode.X) || Input.GetKeyDown(KeyCode.LeftShift)
                   || Input.GetKeyDown(KeyCode.Space) || Edge(Btn.Dash);
        HealDown = Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.E) || Edge(Btn.Heal);
        RestartDown = Input.GetKeyDown(KeyCode.R) || (ShowTouch && Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
                      || Input.GetKeyDown(KeyCode.Return);
    }

    static bool Edge(Btn b) => _held[(int)b] && !_prev[(int)b];
}
