using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Quái "Shade" — PLACEHOLDER: sprite pixel tự sinh bằng code (đúng bảng màu), chờ asset thật.
/// AI: đứng chờ → thấy người chơi thì đuổi → vào tầm thì gồng (windup, nhấp nháy) → vung → nghỉ.
/// </summary>
public class Enemy : MonoBehaviour
{
    public static readonly List<Enemy> All = new List<Enemy>();

    public enum State { Idle, Chase, Windup, Strike, Recover, Stagger, Dead }

    public float maxHp = 45f;
    public float hp;
    public float speed = 1.9f;
    public float aggroRange = 9f;
    public float attackRange = 1.7f;
    public float damage = 14f;
    public State state = State.Idle;

    public float roomLeft, roomRight;
    Player _player;
    SpriteRenderer _sr;
    Transform _barFill, _barRoot;
    float _t, _knock, _flash;
    bool _struck;
    float _baseY;

    public bool Dead => state == State.Dead;

    static Sprite _sprite;

    public static Enemy Spawn(Vector3 pos, Player player, float left, float right)
    {
        var go = new GameObject("Shade");
        go.transform.position = pos;
        var e = go.AddComponent<Enemy>();
        e.roomLeft = left;
        e.roomRight = right;
        e._player = player;
        e.Build();
        return e;
    }

    void Build()
    {
        hp = maxHp;
        _sr = gameObject.AddComponent<SpriteRenderer>();
        _sr.sprite = GetSprite();
        _sr.sortingOrder = 8;
        _baseY = transform.position.y;

        _barRoot = new GameObject("bar").transform;
        _barRoot.SetParent(transform, false);
        _barRoot.localPosition = new Vector3(0f, 2.75f, 0f);
        var bg = new GameObject("bg").AddComponent<SpriteRenderer>();
        bg.transform.SetParent(_barRoot, false);
        bg.sprite = Fx.Pixel; bg.color = Fx.Void; bg.sortingOrder = 30;
        bg.transform.localScale = new Vector3(1.4f, 0.16f, 1f);
        bg.transform.localPosition = new Vector3(-0.7f, 0f, 0f);
        var fg = new GameObject("fg").AddComponent<SpriteRenderer>();
        fg.transform.SetParent(_barRoot, false);
        fg.sprite = Fx.Pixel; fg.color = Fx.Blood; fg.sortingOrder = 31;
        fg.transform.localPosition = new Vector3(-0.7f, 0f, 0f);
        fg.transform.localScale = new Vector3(1.4f, 0.16f, 1f);
        _barFill = fg.transform;
        _barRoot.gameObject.SetActive(false);
        All.Add(this);
    }

    void OnDestroy() { All.Remove(this); }

    void Update()
    {
        _t += Time.deltaTime;
        _flash -= Time.deltaTime;
        if (Dead) { TickDeath(); return; }

        float dx = _player.transform.position.x - transform.position.x;
        float dist = Mathf.Abs(dx);
        float face = dx >= 0f ? 1f : -1f;
        bool playerAlive = !_player.Dead;

        switch (state)
        {
            case State.Idle:
                Bob(1f);
                if (playerAlive && dist < aggroRange) Go(State.Chase);
                break;
            case State.Chase:
                Bob(2.2f);
                _sr.flipX = face < 0f;
                if (!playerAlive || dist > aggroRange * 1.6f) { Go(State.Idle); break; }
                if (dist > attackRange * 0.85f) Step(face * speed);
                else Go(State.Windup);
                break;
            case State.Windup:
                _sr.flipX = face < 0f;
                transform.localScale = new Vector3(1f, 1f + 0.14f * Mathf.Clamp01(_t / 0.6f), 1f);
                if (_t > 0.6f) { _struck = false; Go(State.Strike); }
                break;
            case State.Strike:
                transform.localScale = new Vector3(1f, 0.9f, 1f);
                Step(face * 3.2f);
                if (!_struck && dist < attackRange + 0.4f && playerAlive)
                {
                    _struck = true;
                    _player.TakeDamage(damage, transform.position.x);
                }
                if (_t > 0.18f) Go(State.Recover);
                break;
            case State.Recover:
                transform.localScale = Vector3.one;
                if (_t > 0.85f) Go(playerAlive ? State.Chase : State.Idle);
                break;
            case State.Stagger:
                Step(_knock * 3f * (1f - Mathf.Clamp01(_t / 0.35f)));
                if (_t > 0.35f) Go(State.Chase);
                break;
        }

        // nhấp nháy trắng khi dính đòn, đỏ nhạt khi gồng đòn
        if (_flash > 0f) _sr.color = new Color(1f, 0.3f, 0.3f);
        else if (state == State.Windup && Mathf.FloorToInt(_t * 14f) % 2 == 0) _sr.color = new Color(1f, 0.55f, 0.55f);
        else _sr.color = Color.white;
    }

    void Go(State s) { state = s; _t = 0f; if (s != State.Windup && s != State.Strike) transform.localScale = Vector3.one; }

    void Bob(float rate)
    {
        var p = transform.position;
        p.y = _baseY + Mathf.Abs(Mathf.Sin(_t * rate * 3f)) * 0.05f;
        transform.position = p;
    }

    void Step(float vx)
    {
        var p = transform.position;
        p.x = Mathf.Clamp(p.x + vx * Time.deltaTime, roomLeft, roomRight);
        transform.position = p;
    }

    public void TakeDamage(float dmg, float fromX, bool heavy)
    {
        if (Dead) return;
        hp -= dmg;
        _flash = 0.08f;
        _knock = transform.position.x >= fromX ? 1f : -1f;
        _barRoot.gameObject.SetActive(true);
        _barFill.localScale = new Vector3(1.4f * Mathf.Clamp01(hp / maxHp), 0.16f, 1f);
        Fx.Burst(transform.position + Vector3.up * 1.4f, heavy ? 16 : 9, Fx.Blood);
        Fx.Shake(heavy ? 0.32f : 0.14f, 0.18f);
        Fx.HitStop(heavy ? 0.1f : 0.06f);

        if (hp <= 0f)
        {
            hp = 0f;
            state = State.Dead;
            _t = 0f;
            _barRoot.gameObject.SetActive(false);
            transform.localScale = Vector3.one;
            Fx.Burst(transform.position + Vector3.up * 1.2f, 24, Fx.Blood, 8f);
            return;
        }
        // đòn nặng mới làm quái khựng; đòn nhẹ vẫn có thể bị phản công
        if (heavy || state != State.Strike) { Go(State.Stagger); }
    }

    void TickDeath()
    {
        float a = 1f - Mathf.Clamp01(_t / 0.9f);
        _sr.color = new Color(1f, 1f, 1f, a);
        transform.localScale = new Vector3(1f + (1f - a) * 0.15f, a * 0.9f + 0.1f, 1f);
        if (_t > 0.9f) Destroy(gameObject);
    }

    // ---------- Sprite placeholder (32x48, 2-bit: #120a19 + rim #5e4069 + mắt #c4181f) ----------
    static Sprite GetSprite()
    {
        if (_sprite != null) return _sprite;
        const int W = 32, H = 48;
        var fill = new bool[W, H];
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                float fx = x - 15.5f;
                bool body = false;
                if (y < 14) body = (Mathf.Abs(fx + 4f) < 3f || Mathf.Abs(fx - 4f) < 3f) && y >= 0;     // chân
                else if (y < 34)                                                                         // thân khom, rộng dần lên vai
                {
                    float w = 6f + (y - 14) * 0.35f;
                    body = Mathf.Abs(fx - (y - 14) * 0.12f) < w;
                }
                else if (y < 44)                                                                         // đầu cúi
                {
                    float cx = 5f, cy = 39f;
                    body = (x - 15.5f - cx) * (x - 15.5f - cx) / 30f + (y - cy) * (y - cy) / 26f < 1f;
                }
                // tay dài buông xuống
                if (y >= 8 && y < 33 && (x >= 3 && x <= 6 || x >= 25 && x <= 28) && Mathf.Abs(fx) > 9f - (33 - y) * 0.06f) body = true;
                fill[x, y] = body;
            }
        var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
        var clear = new Color32(0, 0, 0, 0);
        for (int y = 0; y < H; y++)
            for (int x = 0; x < W; x++)
            {
                Color32 c = clear;
                if (fill[x, y])
                {
                    bool rim = (y + 1 < H && !fill[x, y + 1]) || (x > 0 && !fill[x - 1, y]);
                    c = rim ? (Color32)Fx.Dust : (Color32)Fx.Void;
                }
                tex.SetPixel(x, y, c);
            }
        // đôi mắt đỏ
        tex.SetPixel(19, 39, Fx.Blood); tex.SetPixel(20, 39, Fx.Blood);
        tex.SetPixel(23, 39, Fx.Blood); tex.SetPixel(24, 39, Fx.Blood);
        tex.Apply();
        _sprite = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0f), 20f);
        return _sprite;
    }
}
