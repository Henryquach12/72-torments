#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SeventyTwoTorments.Editor;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Tools → 72 Torments → Build Game Scene: cắt sprite, tạo clip, gom thành SpriteClipSet, dựng scene Main và cấu hình Android.
/// Chạy lại bao nhiêu lần cũng được (idempotent). Batchmode: -executeMethod GameSetup.BuildAll
/// </summary>
public static class GameSetup
{
    const string Root = "Assets/unity_ready_assets";
    const string ClipSetPath = "Assets/_Game/PlayerClips.asset";
    const string ScenePath = "Assets/_Game/Scenes/Main.unity";

    [MenuItem("Tools/72 Torments/Build Game Scene")]
    public static void BuildAll()
    {
        Import72TormentsAssets.SetupAll();
        var set = BuildClipSet();

        var maps = new[]
        {
            LoadMap("map_01_cathedral_exterior"),
            LoadMap("map_02_weeping_angel_statue"),
        };

        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var cam = Camera.main;
        cam.orthographic = true;
        cam.transform.position = new Vector3(0, 0, -10);

        var go = new GameObject("Game");
        var game = go.AddComponent<Game>();
        game.clips = set;
        game.maps = maps;

        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        ConfigurePlayerSettings();
        AssetDatabase.SaveAssets();
        Debug.Log("[72 Torments] Game scene built: " + ScenePath);
    }

    static Sprite LoadMap(string name)
    {
        string path = $"{Root}/Maps/{name}.png";
        var s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) throw new System.Exception("Missing map sprite: " + path);
        return s;
    }

    static SpriteClipSet BuildClipSet()
    {
        Directory.CreateDirectory("Assets/_Game");
        var set = AssetDatabase.LoadAssetAtPath<SpriteClipSet>(ClipSetPath);
        if (set == null)
        {
            set = ScriptableObject.CreateInstance<SpriteClipSet>();
            AssetDatabase.CreateAsset(set, ClipSetPath);
        }
        set.clips = new List<SpriteClipSet.Clip>();

        foreach (var (group, prefix) in new[] { ("NoSword", "nosword"), ("WithSword", "sword") })
        {
            string dir = $"{Root}/Animations/Player/{group}";
            foreach (string guid in AssetDatabase.FindAssets("t:AnimationClip", new[] { dir }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                var binding = AnimationUtility.GetObjectReferenceCurveBindings(clip).First(b => b.propertyName == "m_Sprite");
                var keys = AnimationUtility.GetObjectReferenceCurve(clip, binding);
                set.clips.Add(new SpriteClipSet.Clip
                {
                    name = $"{prefix}/{Path.GetFileNameWithoutExtension(path)}",
                    sprites = keys.Select(k => (Sprite)k.value).ToArray(),
                    fps = clip.frameRate,
                    loop = AnimationUtility.GetAnimationClipSettings(clip).loopTime,
                });
            }
        }
        EditorUtility.SetDirty(set);
        Debug.Log($"[72 Torments] Clip set: {set.clips.Count} clips");
        return set;
    }

    static void ConfigurePlayerSettings()
    {
        PlayerSettings.companyName = "72Torments";
        PlayerSettings.productName = "72 Torments";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.seventytwo.torments");
    }
}
#endif
