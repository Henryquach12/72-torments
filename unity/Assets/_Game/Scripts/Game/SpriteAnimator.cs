using UnityEngine;

/// <summary>Phát clip sprite lên SpriteRenderer. Không dùng Animator để code gameplay đọc được Frame/Finished trực tiếp.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAnimator : MonoBehaviour
{
    public SpriteClipSet set;
    SpriteRenderer _sr;
    SpriteClipSet.Clip _cur;
    float _t;

    public string Current { get; private set; }
    public int Frame { get; private set; }
    public bool Finished { get; private set; }
    public int FrameCount => _cur != null ? _cur.sprites.Length : 0;

    void Awake() { _sr = GetComponent<SpriteRenderer>(); }

    public void Play(string clipName, bool restart = false)
    {
        if (!restart && Current == clipName) return;
        var c = set.Get(clipName);
        if (c == null || c.sprites == null || c.sprites.Length == 0)
        {
            Debug.LogWarning("Missing clip: " + clipName);
            return;
        }
        _cur = c;
        Current = clipName;
        _t = 0f;
        Frame = 0;
        Finished = false;
        if (_sr == null) _sr = GetComponent<SpriteRenderer>();
        _sr.sprite = c.sprites[0];
    }

    void Update()
    {
        if (_cur == null) return;
        _t += Time.deltaTime;
        int n = _cur.sprites.Length;
        int f = Mathf.FloorToInt(_t * _cur.fps);
        if (_cur.loop) f %= n;
        else if (f >= n) { f = n - 1; Finished = true; }
        Frame = f;
        _sr.sprite = _cur.sprites[f];
    }
}
