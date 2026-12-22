#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace SeventyTwoTorments.Editor
{
    public static class Import72TormentsAssets
    {
        [Serializable]
        private class SpriteManifest
        {
            public int pixelsPerUnit = 256;
            public List<AnimEntry> animations = new List<AnimEntry>();
        }

        [Serializable]
        private class AnimEntry
        {
            public string group;
            public string action;
            public string sheetPath;
            public int frames;
            public int columns; // frames per row, read left to right then top to bottom; 0 = one single row
            public int cellWidth;
            public int cellHeight;
            public int fps;
            public bool loop;
        }

        [MenuItem("Tools/72 Torments/Setup Sprites & Build Animations")]
        public static void SetupAll()
        {
            string[] guids = AssetDatabase.FindAssets("sprite_manifest");
            string manifestAssetPath = guids
                .Select(AssetDatabase.GUIDToAssetPath)
                .FirstOrDefault(p => p.EndsWith("sprite_manifest.json", StringComparison.OrdinalIgnoreCase));

            if (string.IsNullOrEmpty(manifestAssetPath))
            {
                EditorUtility.DisplayDialog(
                    "72 Torments Importer",
                    "Could not find sprite_manifest.json inside Assets/. Make sure you copied the entire unity_ready_assets folder into Assets/.",
                    "OK");
                return;
            }

            string rootAssetDir = Path.GetDirectoryName(manifestAssetPath).Replace("\\", "/");
            string fullManifestPath = Path.GetFullPath(manifestAssetPath);
            SpriteManifest manifest = JsonUtility.FromJson<SpriteManifest>(File.ReadAllText(fullManifestPath));

            if (manifest == null || manifest.animations == null || manifest.animations.Count == 0)
            {
                Debug.LogError("[72 Torments] Manifest is empty or invalid.");
                return;
            }

            // 1. Configure Maps, Weapons & Props as crisp Point-filtered Single Sprites
            ConfigureSingleSpritesInFolder($"{rootAssetDir}/Maps", 100);
            ConfigureSingleSpritesInFolder($"{rootAssetDir}/Weapons", manifest.pixelsPerUnit);
            ConfigureSingleSpritesInFolder($"{rootAssetDir}/Props", manifest.pixelsPerUnit);

            // 2. Slice all horizontal sprite sheets and build AnimationClips
            var clipsByGroup = new Dictionary<string, List<(string action, AnimationClip clip)>>();

            foreach (AnimEntry entry in manifest.animations)
            {
                string sheetAssetPath = $"{rootAssetDir}/{entry.sheetPath}".Replace("\\", "/");
                if (!File.Exists(Path.GetFullPath(sheetAssetPath)))
                {
                    Debug.LogWarning($"[72 Torments] Missing sheet: {sheetAssetPath}");
                    continue;
                }

                SliceSpriteSheet(sheetAssetPath, entry, manifest.pixelsPerUnit);

                Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(sheetAssetPath)
                    .OfType<Sprite>()
                    .OrderBy(s => s.name, StringComparer.Ordinal)
                    .ToArray();

                if (sprites.Length == 0)
                {
                    Debug.LogWarning($"[72 Torments] No sliced sprites found in {sheetAssetPath}");
                    continue;
                }

                string animDir = $"{rootAssetDir}/Animations/Player/{entry.group}";
                EnsureFolder(animDir);

                string clipPath = $"{animDir}/{entry.action}.anim";
                AnimationClip clip = BuildSpriteClip(clipPath, sprites, entry.fps, entry.loop);

                if (!clipsByGroup.ContainsKey(entry.group))
                    clipsByGroup[entry.group] = new List<(string, AnimationClip)>();
                clipsByGroup[entry.group].Add((entry.action, clip));
            }

            // 3. Build Animator Controllers per group (Player_NoSword & Player_WithSword)
            foreach (var kv in clipsByGroup)
            {
                string controllerDir = $"{rootAssetDir}/Animations/Player";
                EnsureFolder(controllerDir);
                string controllerPath = $"{controllerDir}/Player_{kv.Key}.controller";
                BuildAnimatorController(controllerPath, kv.Value);
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[72 Torments] Successfully sliced and built {manifest.animations.Count} animations!");
            EditorUtility.DisplayDialog(
                "72 Torments Importer",
                $"Done! Sliced {manifest.animations.Count} sprite sheets, generated .anim clips and Animator Controllers inside:\n{rootAssetDir}/Animations/Player/",
                "Awesome!");
        }

        private static void ConfigureSingleSpritesInFolder(string assetFolder, int ppu)
        {
            if (!AssetDatabase.IsValidFolder(assetFolder)) return;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { assetFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = ppu;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 4096;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }

        private static void SliceSpriteSheet(string assetPath, AnimEntry entry, int ppu)
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Multiple;
            importer.spritePixelsPerUnit = ppu;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.maxTextureSize = 4096;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;

            int columns = entry.columns > 0 ? entry.columns : entry.frames;
            int rows = Mathf.CeilToInt(entry.frames / (float)columns);

            var metas = new SpriteMetaData[entry.frames];
            for (int i = 0; i < entry.frames; i++)
            {
                int column = i % columns;
                int rowFromBottom = rows - 1 - i / columns; // Unity measures y from the bottom of the texture

                metas[i] = new SpriteMetaData
                {
                    name = $"{entry.action}_{i:D2}",
                    rect = new Rect(column * entry.cellWidth, rowFromBottom * entry.cellHeight, entry.cellWidth, entry.cellHeight),
                    alignment = (int)SpriteAlignment.BottomCenter,
                    pivot = new Vector2(0.5f, 0f)
                };
            }

#pragma warning disable CS0618
            importer.spritesheet = metas;
#pragma warning restore CS0618
            importer.SaveAndReimport();
        }

        private static AnimationClip BuildSpriteClip(string clipPath, Sprite[] sprites, int fps, bool loop)
        {
            AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
            if (clip == null)
            {
                clip = new AnimationClip();
                AssetDatabase.CreateAsset(clip, clipPath);
            }

            clip.frameRate = fps;
            var binding = new EditorCurveBinding
            {
                type = typeof(SpriteRenderer),
                path = "",
                propertyName = "m_Sprite"
            };

            var keyframes = new ObjectReferenceKeyframe[sprites.Length];
            for (int i = 0; i < sprites.Length; i++)
            {
                keyframes[i] = new ObjectReferenceKeyframe
                {
                    time = i / (float)fps,
                    value = sprites[i]
                };
            }

            AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            EditorUtility.SetDirty(clip);
            return clip;
        }

        private static void BuildAnimatorController(string controllerPath, List<(string action, AnimationClip clip)> clips)
        {
            // Keep an existing controller: transitions and parameters made by hand live in it,
            // and the scene links to it. Only states that are missing get added.
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
            bool isNew = controller == null;
            if (isNew)
                controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            AnimatorStateMachine sm = controller.layers[0].stateMachine;

            AnimatorState defaultState = null;
            for (int i = 0; i < clips.Count; i++)
            {
                var (action, clip) = clips[i];
                if (sm.states.Any(s => s.state.name == action)) continue;

                AnimatorState state = sm.AddState(action, new Vector3(260, i * 65, 0));
                state.motion = clip;
                if (action == "idle") defaultState = state;
            }

            if (isNew && defaultState != null)
                sm.defaultState = defaultState;

            EditorUtility.SetDirty(controller);
        }

        private static void EnsureFolder(string assetFolder)
        {
            string[] parts = assetFolder.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
#endif
