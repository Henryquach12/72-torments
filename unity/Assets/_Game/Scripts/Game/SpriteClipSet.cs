// Dữ liệu clip sprite của một thực thể, sinh từ <entity>.frames.json bởi editor (DerivedArtImporter).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Torments.Game
{
    [Serializable]
    public class SpriteClipEvent
    {
        public int frame;       // sự kiện bắn khi khung này bắt đầu
        public string name;
    }

    [Serializable]
    public class SpriteClip
    {
        public string name;
        public bool loop;
        public Sprite[] frames;
        public float[] durations;
        public SpriteClipEvent[] events;

        public float Length
        {
            get { float t = 0; if (durations != null) foreach (var d in durations) t += d; return t; }
        }
    }

    [CreateAssetMenu(menuName = "Torments/Sprite Clip Set")]
    public class SpriteClipSet : ScriptableObject
    {
        public string entity;
        public List<SpriteClip> clips = new List<SpriteClip>();

        Dictionary<string, SpriteClip> _map;

        public SpriteClip Get(string clipName)
        {
            if (_map == null || _map.Count != clips.Count)
            {
                _map = new Dictionary<string, SpriteClip>();
                foreach (var c in clips) if (c != null && !string.IsNullOrEmpty(c.name)) _map[c.name] = c;
            }
            _map.TryGetValue(clipName, out var r);
            return r;
        }

        public static SpriteClip Find(IList<SpriteClipSet> sets, string clipName)
        {
            if (sets == null) return null;
            foreach (var s in sets) { if (s == null) continue; var c = s.Get(clipName); if (c != null) return c; }
            return null;
        }
    }
}
