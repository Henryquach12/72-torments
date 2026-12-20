using UnityEngine;

/// <summary>Hiệu ứng dùng chung: hitstop, rung camera, tia máu, sprite pixel trắng.</summary>
public static class Fx
{
    // Bảng màu cố định của game (AGENTS.md)
    public static readonly Color Crimson = new Color32(0x7e, 0x1f, 0x23, 255);
    public static readonly Color Blood = new Color32(0xc4, 0x18, 0x1f, 255);
    public static readonly Color Void = new Color32(0x12, 0x0a, 0x19, 255);
    public static readonly Color Dust = new Color32(0x5e, 0x40, 0x69, 255);

    static Sprite _pixel;
    public static Sprite Pixel
    {
        get
        {
            if (_pixel == null)
            {
                var t = new Texture2D(1, 1, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
                t.SetPixel(0, 0, Color.white);
                t.Apply();
                _pixel = Sprite.Create(t, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0f), 1f);
            }
            return _pixel;
        }
    }

    public static float ShakeTime, ShakePower;
    static float _stopUntil;

    public static void Shake(float power, float time)
    {
        ShakePower = Mathf.Max(ShakePower, power);
        ShakeTime = Mathf.Max(ShakeTime, time);
    }

    public static void HitStop(float seconds)
    {
        Time.timeScale = 0.04f;
        _stopUntil = Time.unscaledTime + seconds;
    }

    public static void UpdateHitStop()
    {
        if (Time.timeScale < 1f && Time.unscaledTime >= _stopUntil) Time.timeScale = 1f;
    }

    public static void Burst(Vector3 pos, int count, Color color, float speed = 6f)
    {
        for (int i = 0; i < count; i++)
        {
            var go = new GameObject("spark");
            go.transform.position = pos;
            float s = Random.Range(0.08f, 0.2f);
            go.transform.localScale = new Vector3(s, s, 1f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Pixel;
            sr.color = color;
            sr.sortingOrder = 20;
            var sp = go.AddComponent<Spark>();
            float a = Random.Range(0.1f, Mathf.PI - 0.1f);
            sp.vel = new Vector2(Mathf.Cos(a) * Random.Range(-1f, 1f), Mathf.Sin(a)) * Random.Range(speed * 0.4f, speed);
        }
    }
}

public class Spark : MonoBehaviour
{
    public Vector2 vel;
    float _life = 0.45f;

    void Update()
    {
        vel.y -= 18f * Time.deltaTime;
        transform.position += (Vector3)(vel * Time.deltaTime);
        _life -= Time.deltaTime;
        if (_life <= 0f) Destroy(gameObject);
    }
}
