// Tạo scene demo và cấu hình dự án (tên, Android, cảnh trong Build Settings). Chạy được từ dòng lệnh.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Torments.Game;

namespace Torments.EditorTools
{
    public static class SceneSetup
    {
        const string ScenePath = "Assets/_Game/Scenes/Demo.unity";

        [MenuItem("Torments/Tạo scene demo")]
        public static void CreateDemoScene()
        {
            if (!AssetDatabase.IsValidFolder("Assets/_Game/Scenes")) AssetDatabase.CreateFolder("Assets/_Game", "Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cam = new GameObject("Main Camera", typeof(Camera)) { tag = "MainCamera" };
            cam.GetComponent<Camera>().orthographic = true;
            var boot = new GameObject("Game").AddComponent<GameBootstrap>();
            string[] heroOrder = { "hero", "hero_moves", "hero_sword", "hero_bow", "hero_cast", "hero_summon" };
            foreach (var e in heroOrder)
            {
                var set = FindSet(e);
                if (set != null) boot.heroSets.Add(set);
            }
            boot.heroAnimator = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(HeroAnimatorBuilder.ControllerPath);
            boot.hgSwordSet = FindSet("hg_sword");
            boot.bossSet = FindSet("marbas");
            foreach (var guid in AssetDatabase.FindAssets("t:SpriteClipSet"))
            {
                var s = AssetDatabase.LoadAssetAtPath<SpriteClipSet>(AssetDatabase.GUIDToAssetPath(guid));
                if (s != null && s.entity != null && s.entity.StartsWith("mob_")) boot.mobSets.Add(s);
            }
            boot.mobSets.Sort((a, b) => string.CompareOrdinal(a.entity, b.entity));
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            Debug.Log($"[Torments] Scene demo: {ScenePath}, {boot.heroSets.Count} bộ clip nhân vật, kiếm Hộ giá: {(boot.hgSwordSet != null)}, boss: {(boot.bossSet != null)}, quái nhỏ: {boot.mobSets.Count}");
        }

        static SpriteClipSet FindSet(string entity)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:SpriteClipSet"))
            {
                var s = AssetDatabase.LoadAssetAtPath<SpriteClipSet>(AssetDatabase.GUIDToAssetPath(guid));
                if (s != null && s.entity == entity) return s;
            }
            return null;
        }

        [MenuItem("Torments/Cấu hình dự án Android")]
        public static void ConfigureProject()
        {
            PlayerSettings.productName = "72 Nỗi Thống Khổ";
            PlayerSettings.companyName = "Torments";
            PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android, "com.torments.game72");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.allowedAutorotateToLandscapeLeft = true;
            PlayerSettings.allowedAutorotateToLandscapeRight = true;
            PlayerSettings.allowedAutorotateToPortrait = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            AssetDatabase.SaveAssets();
            Debug.Log("[Torments] Đã cấu hình dự án Android.");
        }

        // Dòng lệnh: -executeMethod Torments.EditorTools.SceneSetup.BatchSetup
        public static void BatchSetup()
        {
            DerivedArtImporter.ReimportAll();
            ConfigureProject();
            CreateDemoScene();
        }

        // Dòng lệnh: -executeMethod Torments.EditorTools.SceneSetup.BuildLinuxTest (bản chạy tự kiểm trên máy dev)
        public static void BuildLinuxTest()
        {
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = "Builds/linux/72torments.x86_64",
                target = BuildTarget.StandaloneLinux64,
                options = BuildOptions.Development
            });
            Debug.Log($"[Torments] Build Linux: {report.summary.result}, lỗi {report.summary.totalErrors}");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
        }

        // Dòng lệnh: -executeMethod Torments.EditorTools.SceneSetup.BuildWindowsTest (máy dev Windows)
        public static void BuildWindowsTest()
        {
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = "Builds/win/72torments.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            });
            Debug.Log($"[Torments] Build Windows: {report.summary.result}, lỗi {report.summary.totalErrors}");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
        }

        // Dòng lệnh: -buildTarget Android -executeMethod Torments.EditorTools.SceneSetup.BuildAndroid
        public static void BuildAndroid()
        {
            Directory.CreateDirectory("Builds");
            var opts = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = "Builds/72torments.apk",
                target = BuildTarget.Android,
                options = BuildOptions.Development
            };
            var report = BuildPipeline.BuildPlayer(opts);
            Debug.Log($"[Torments] Build Android: {report.summary.result}, {report.summary.totalSize / (1024 * 1024)} MB, lỗi {report.summary.totalErrors}");
            if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
        }
    }
}
