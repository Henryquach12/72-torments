using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Điều phối màn chơi: dựng phòng (mỗi map 16:9 = một phòng), camera, spawn quái, HUD (OnGUI), restart.
/// Các phòng nối ngang nhau; dọn sạch quái mới được đi sang phòng kế.
/// </summary>
[DefaultExecutionOrder(-100)]
public class Game : MonoBehaviour
{
    public static Game Instance;

    public SpriteClipSet clips;
    public Sprite[] maps;
    public int[] enemiesPerRoom = { 3, 4 };

    public const float PPU = 100f;
    public const float RoomHeight = 15.3f;   // 1530 px / 100
    public const float GroundY = -5.35f;     // vạch chân trên nền map (~84.5% chiều cao ảnh)
    public const float MinX = 7.2f;          // chân nhà thờ ở bên trái phòng đầu
    float _roomW;

    Player _player;
    Camera _cam;
    bool[] _spawned;
    bool[] _cleared;
    float _camVel;
    float _msgTimer;
    string _msg = "";
    Texture2D _white;
    GUIStyle _label, _big;

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Time.timeScale = 1f;
        Enemy.All.Clear();

        _cam = Camera.main;
        _cam.orthographic = true;
        _cam.backgroundColor = Fx.Void;
        _cam.clearFlags = CameraClearFlags.SolidColor;

        _roomW = maps[0].rect.width / PPU;
        _spawned = new bool[maps.Length];
        _cleared = new bool[maps.Length];

        for (int i = 0; i < maps.Length; i++)
        {
            var go = new GameObject("Room_" + i);
            go.transform.position = new Vector3((i + 0.5f) * _roomW, 0f, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = maps[i];
            sr.sortingOrder = -100;
        }

        var pgo = new GameObject("Player");
        pgo.transform.position = new Vector3(MinX + 1.5f, GroundY, 0f);
        _player = pgo.AddComponent<Player>();
        _player.Init(clips);

        SnapCamera();
        Say("Wake.  A / D move   J attack   K dash   H heal", 6f);
    }

    public int RoomOf(float x) => Mathf.Clamp(Mathf.FloorToInt(x / _roomW), 0, maps.Length - 1);

    /// <summary>Giới hạn phải: chưa dọn phòng thì bị chặn ở mép phải phòng hiện tại.</summary>
    public float MaxXFor(float x)
    {
        int r = RoomOf(x);
        float edge = (r + 1) * _roomW;
        bool last = r == maps.Length - 1;
        if (last) return edge - 1.5f;
        return _cleared[r] ? edge + 3f : edge - 1.5f;
    }

    void Update()
    {
        GameInput.Tick();
        Fx.UpdateHitStop();

        int r = RoomOf(_player.transform.position.x);
        if (!_spawned[r]) SpawnRoom(r);
        if (_spawned[r] && !_cleared[r] && Enemy.All.Count == 0)
        {
            _cleared[r] = true;
            _player.vials = Mathf.Min(5, _player.vials + 1);
            Say(r == maps.Length - 1 ? "The torment ends here.  (demo complete)" : "The way is open  >>>", 4f);
        }

        if (_player.Dead && GameInput.RestartDown && _player.GetComponent<SpriteAnimator>().Finished)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        if (Input.GetKeyDown(KeyCode.R)) SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        _msgTimer -= Time.unscaledDeltaTime;
    }

    void LateUpdate()
    {
        int r = RoomOf(_player.transform.position.x);
        float targetX = (r + 0.5f) * _roomW;
        var p = _cam.transform.position;
        p.x = Mathf.SmoothDamp(p.x, targetX, ref _camVel, 0.35f, 60f, Time.unscaledDeltaTime);
        ApplyCameraSize();
        p.y = CamY();

        if (Fx.ShakeTime > 0f)
        {
            Fx.ShakeTime -= Time.unscaledDeltaTime;
            p += (Vector3)(Random.insideUnitCircle * Fx.ShakePower);
            if (Fx.ShakeTime <= 0f) Fx.ShakePower = 0f;
        }
        p.z = -10f;
        _cam.transform.position = p;
    }

    void SnapCamera()
    {
        ApplyCameraSize();
        _cam.transform.position = new Vector3(0.5f * _roomW, CamY(), -10f);
    }

    // Vừa chiều ngang một phòng; màn hẹp hơn 16:9 thì thấy thêm viền tối, màn rộng hơn thì cắt bớt trời phía trên.
    void ApplyCameraSize() { _cam.orthographicSize = _roomW * 0.5f / _cam.aspect; }

    float CamY()
    {
        float size = _cam.orthographicSize, half = RoomHeight * 0.5f;
        return size >= half ? 0f : -(half - size) * 0.8f;
    }

    void SpawnRoom(int r)
    {
        _spawned[r] = true;
        int n = enemiesPerRoom[Mathf.Min(r, enemiesPerRoom.Length - 1)];
        float left = r * _roomW + (r == 0 ? MinX : 1.5f);
        float right = (r + 1) * _roomW - 1.5f;
        for (int i = 0; i < n; i++)
        {
            float x = Mathf.Lerp(left + (right - left) * 0.45f, right, (i + 0.5f) / n);
            var e = Enemy.Spawn(new Vector3(x, GroundY, 0f), _player, left, right);
            e.maxHp += r * 10f;
            e.hp = e.maxHp;
        }
    }

    void Say(string m, float seconds) { _msg = m; _msgTimer = seconds; }

    // ================= HUD =================
    void OnGUI()
    {
        if (_player == null) return;
        if (_white == null) { _white = Texture2D.whiteTexture; }
        float u = Screen.height / 720f;
        if (_label == null)
        {
            _label = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            _big = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        }
        _label.fontSize = Mathf.RoundToInt(22 * u);
        _big.fontSize = Mathf.RoundToInt(56 * u);

        // thanh máu
        var bar = new Rect(30 * u, 26 * u, 420 * u, 26 * u);
        Fill(new Rect(bar.x - 3 * u, bar.y - 3 * u, bar.width + 6 * u, bar.height + 6 * u), Fx.Dust);
        Fill(bar, Fx.Void);
        Fill(new Rect(bar.x, bar.y, bar.width * Mathf.Clamp01(_player.hp / _player.maxHp), bar.height), Fx.Blood);
        // bình máu
        for (int i = 0; i < _player.vials; i++)
        {
            float x = 30 * u + i * 30 * u;
            Fill(new Rect(x, 66 * u, 20 * u, 28 * u), Fx.Dust);
            Fill(new Rect(x + 3 * u, 70 * u, 14 * u, 21 * u), Fx.Blood);
            Fill(new Rect(x + 5 * u, 72 * u, 3 * u, 5 * u), Color.white);
        }

        if (_msgTimer > 0f)
        {
            _label.alignment = TextAnchor.MiddleCenter;
            var r = new Rect(0, 90 * u, Screen.width, 40 * u);
            Shadowed(r, _msg, _label, u);
        }

        if (GameInput.ShowTouch)
        {
            DrawBtn(GameInput.Btn.Left, "<");
            DrawBtn(GameInput.Btn.Right, ">");
            DrawBtn(GameInput.Btn.Attack, "ATK");
            DrawBtn(GameInput.Btn.Dash, "DASH");
            DrawBtn(GameInput.Btn.Heal, "HEAL");
        }

        if (_player.Dead)
        {
            Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(Fx.Void.r, Fx.Void.g, Fx.Void.b, 0.55f));
            var c = _big.normal.textColor;
            _big.normal.textColor = Fx.Blood;
            GUI.Label(new Rect(0, Screen.height * 0.35f, Screen.width, 90 * u), "YOU DIED", _big);
            _big.normal.textColor = c;
            _label.alignment = TextAnchor.MiddleCenter;
            Shadowed(new Rect(0, Screen.height * 0.35f + 100 * u, Screen.width, 40 * u),
                GameInput.ShowTouch ? "tap to rise again" : "press R to rise again", _label, u);
        }
    }

    void DrawBtn(GameInput.Btn b, string text)
    {
        var r = GameInput.Rect(b);
        bool held = GameInput.Held(b);
        Fill(r, held ? Fx.Dust : new Color(Fx.Void.r, Fx.Void.g, Fx.Void.b, 0.6f));
        float t = Mathf.Max(2f, r.width * 0.03f);
        Fill(new Rect(r.x, r.y, r.width, t), Fx.Dust);
        Fill(new Rect(r.x, r.yMax - t, r.width, t), Fx.Dust);
        Fill(new Rect(r.x, r.y, t, r.height), Fx.Dust);
        Fill(new Rect(r.xMax - t, r.y, t, r.height), Fx.Dust);
        _label.alignment = TextAnchor.MiddleCenter;
        var old = _label.normal.textColor;
        _label.normal.textColor = Color.white;
        GUI.Label(r, text, _label);
        _label.normal.textColor = old;
    }

    void Shadowed(Rect r, string s, GUIStyle st, float u)
    {
        var old = st.normal.textColor;
        st.normal.textColor = Fx.Void;
        GUI.Label(new Rect(r.x + 2 * u, r.y + 2 * u, r.width, r.height), s, st);
        st.normal.textColor = Color.white;
        GUI.Label(r, s, st);
        st.normal.textColor = old;
    }

    void Fill(Rect r, Color c)
    {
        var old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, _white);
        GUI.color = old;
    }
}
