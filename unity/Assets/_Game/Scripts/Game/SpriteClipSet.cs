using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Bộ clip sprite (đã cắt sẵn từ sprite sheet) — tên dạng "sword/idle", "nosword/stand_up".</summary>
public class SpriteClipSet : ScriptableObject
{
    [Serializable]
    public class Clip
    {
        public string name;
        public Sprite[] sprites;
        public float fps = 8f;
        public bool loop;
    }

    public List<Clip> clips = new List<Clip>();

    Dictionary<string, Clip> _map;

    public Clip Get(string clipName)
    {
        if (_map == null)
        {
            _map = new Dictionary<string, Clip>();
            foreach (var c in clips) _map[c.name] = c;
        }
        _map.TryGetValue(clipName, out var clip);
        return clip;
    }
}
