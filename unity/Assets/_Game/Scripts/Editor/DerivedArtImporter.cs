// Nhập khung đã cắt bởi tools/slice.py: đặt cài đặt import (Point, không nén, không mipmap, pivot từ frames.json)
// và sinh AnimationClip cho SpriteRenderer. Không sửa pixel nào.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Torments.EditorTools
{
    [System.Serializable] public class FrameInfo { public string file; public float[] pivot; public int[] size; }
    [System.Serializable] public class ClipEvent { public int frame; public string name; }
    [System.Serializable] public class ClipInfo { public string name; public bool loop; public string[] frames; public float[] durations; public ClipEvent[] events; }

    public class DerivedArtPostprocessor : AssetPostprocessor
    {
        public const string Root = "Assets/_Game/Art/Derived/";

        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Root) || !assetPath.EndsWith(".png")) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.filterMode = FilterMode.Point;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.maxTextureSize = 4096;
            ti.wrapMode = TextureWrapMode.Clamp;

            var dir = Path.GetDirectoryName(assetPath);
            var meta = DerivedArtImporter.ReadMeta(dir);
            if (meta == null) return;
            var name = Path.GetFileNameWithoutExtension(assetPath);
            ti.spritePixelsPerUnit = meta.ppu;
            if (meta.frames.TryGetValue(name, out var f) && f.pivot != null && f.pivot.Length == 2)
            {
                var s = new TextureImporterSettings();
                ti.ReadTextureSettings(s);
                s.spriteAlignment = (int)SpriteAlignment.Custom;
                ti.SetTextureSettings(s);
                ti.spritePivot = new Vector2(f.pivot[0], f.pivot[1]);
            }
        }
    }

    public class EntityMeta { public string entity; public float ppu; public Dictionary<string, FrameInfo> frames = new(); public List<ClipInfo> clips = new(); }

    public static class DerivedArtImporter
    {
        // JsonUtility không đọc được dictionary: tự tách phần "frames" bằng MiniJson nhỏ gọn.
        public static EntityMeta ReadMeta(string dir)
        {
            var files = Directory.GetFiles(dir, "*.frames.json");
            if (files.Length == 0) return null;
            var root = MiniJson.Parse(File.ReadAllText(files[0])) as Dictionary<string, object>;
            if (root == null) return null;
            var m = new EntityMeta { entity = (string)root["entity"], ppu = System.Convert.ToSingle(root["ppu"]) };
            foreach (var kv in (Dictionary<string, object>)root["frames"])
            {
                var o = (Dictionary<string, object>)kv.Value;
                var pv = (List<object>)o["pivot"];
                m.frames[kv.Key] = new FrameInfo { file = (string)o["file"], pivot = new[] { System.Convert.ToSingle(pv[0]), System.Convert.ToSingle(pv[1]) } };
            }
            foreach (var c in (List<object>)root["clips"])
                m.clips.Add(JsonUtility.FromJson<ClipInfo>(MiniJson.Serialize(c)));
            return m;
        }

        [MenuItem("Torments/Nhập lại art phái sinh và sinh clip")]
        public static void ReimportAll()
        {
            AssetDatabase.ImportAsset(DerivedArtPostprocessor.Root, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
            foreach (var dir in Directory.GetDirectories(DerivedArtPostprocessor.Root))
                BuildClips(dir.Replace('\\', '/'));
            AssetDatabase.SaveAssets();
            Debug.Log("[Torments] Đã nhập art phái sinh và sinh clip.");
        }

        public static void BuildClips(string dir)
        {
            var meta = ReadMeta(dir);
            if (meta == null) return;
            var outDir = dir + "/Clips";
            if (!AssetDatabase.IsValidFolder(outDir)) AssetDatabase.CreateFolder(dir, "Clips");
            BuildClipSet(dir, meta);
            foreach (var c in meta.clips)
            {
                var clip = new AnimationClip { frameRate = 60 };
                var keys = new List<ObjectReferenceKeyframe>();
                float t = 0;
                for (int i = 0; i < c.frames.Length; i++)
                {
                    var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{dir}/{c.frames[i]}.png");
                    if (sp == null) { Debug.LogError($"[Torments] Thiếu sprite {c.frames[i]} cho clip {c.name}"); continue; }
                    keys.Add(new ObjectReferenceKeyframe { time = t, value = sp });
                    t += (c.durations != null && c.durations.Length == c.frames.Length) ? c.durations[i] : 0.1f;
                }
                // Unity cộng thêm 1 khung vào độ dài clip sprite, nên khóa cuối đặt sớm 1 khung để tổng đúng bằng t.
                if (keys.Count > 0) keys.Add(new ObjectReferenceKeyframe { time = t - 1f / clip.frameRate, value = keys[keys.Count - 1].value });
                var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
                AnimationUtility.SetObjectReferenceCurve(clip, binding, keys.ToArray());
                var settings = AnimationUtility.GetAnimationClipSettings(clip);
                settings.loopTime = c.loop;
                AnimationUtility.SetAnimationClipSettings(clip, settings);
                // Sự kiện (hitbox_on, cancel_window...) gọi hàm OnAnimEvent(string) trên nhân vật.
                if (c.events != null)
                {
                    var evs = new List<AnimationEvent>();
                    foreach (var e in c.events)
                    {
                        float et = 0;
                        for (int i = 0; i < e.frame && i < c.frames.Length; i++) et += c.durations[i];
                        evs.Add(new AnimationEvent { time = et, functionName = "OnAnimEvent", stringParameter = e.name });
                    }
                    AnimationUtility.SetAnimationEvents(clip, evs.ToArray());
                }
                var path = $"{outDir}/{meta.entity}_{c.name}.anim";
                var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                if (existing != null) { EditorUtility.CopySerialized(clip, existing); }
                else AssetDatabase.CreateAsset(clip, path);
            }
        }

        // Asset SpriteClipSet cho bộ phát clip chạy bằng code (Torments.Game.SpriteAnimator).
        static void BuildClipSet(string dir, EntityMeta meta)
        {
            var path = $"{dir}/{meta.entity}.clips.asset";
            var set = AssetDatabase.LoadAssetAtPath<Torments.Game.SpriteClipSet>(path);
            bool isNew = set == null;
            if (isNew) set = ScriptableObject.CreateInstance<Torments.Game.SpriteClipSet>();
            set.entity = meta.entity;
            set.clips.Clear();
            foreach (var c in meta.clips)
            {
                var sc = new Torments.Game.SpriteClip { name = c.name, loop = c.loop };
                var sprites = new List<Sprite>(); var durs = new List<float>();
                for (int i = 0; i < c.frames.Length; i++)
                {
                    var sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{dir}/{c.frames[i]}.png");
                    if (sp == null) { Debug.LogError($"[Torments] Thiếu sprite {c.frames[i]} ({meta.entity}/{c.name})"); continue; }
                    sprites.Add(sp);
                    durs.Add(c.durations != null && i < c.durations.Length ? c.durations[i] : 0.1f);
                }
                sc.frames = sprites.ToArray(); sc.durations = durs.ToArray();
                var evs = new List<Torments.Game.SpriteClipEvent>();
                if (c.events != null) foreach (var e in c.events) evs.Add(new Torments.Game.SpriteClipEvent { frame = e.frame, name = e.name });
                sc.events = evs.ToArray();
                set.clips.Add(sc);
            }
            if (isNew) AssetDatabase.CreateAsset(set, path); else EditorUtility.SetDirty(set);
        }

        // Gọi từ dòng lệnh: Unity -batchmode -executeMethod Torments.EditorTools.DerivedArtImporter.BatchReimport -quit
        public static void BatchReimport() => ReimportAll();
    }
}
