// Tạo bộ clip và Animator Controller của nhân vật để tác giả tự chỉnh trong cửa sổ Animation.
// Clip được CHÉP từ clip sinh tự động (Art/Derived/*/Clips) sang Assets/_Game/Animation/Hero/.
// Bản chép là của tác giả: chạy lại menu chỉ thêm clip/state còn thiếu, không đè lên chỗ đã sửa.
// Clip trong Art/Derived/*/Clips thì bị sinh lại mỗi lần nhập art, đừng sửa ở đó.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using Torments.Game;

namespace Torments.EditorTools
{
    public static class HeroAnimatorBuilder
    {
        public const string Folder = "Assets/_Game/Animation/Hero";
        public const string ControllerPath = Folder + "/Hero.controller";
        // Thứ tự ưu tiên giống heroSets: bộ đầu tiên có clip tên đó thì dùng.
        static readonly string[] HeroOrder = { "hero", "hero_moves", "hero_sword", "hero_bow", "hero_cast", "hero_summon" };

        [MenuItem("Torments/Tạo Animator nhân vật (bản để tự chỉnh)")]
        public static void Build()
        {
            EnsureFolder(Folder);
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath)
                             ?? AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            var sm = controller.layers[0].stateMachine;
            var existing = new HashSet<string>();
            foreach (var s in sm.states) existing.Add(s.state.name);

            int added = 0, copied = 0;
            var pos = new Vector3(300, 0, 0);
            foreach (var entity in HeroOrder)
            {
                var set = FindSet(entity);
                if (set == null) { Debug.LogWarning($"[Torments] Không thấy bộ clip {entity}"); continue; }
                var srcDir = Path.GetDirectoryName(AssetDatabase.GetAssetPath(set)).Replace('\\', '/') + "/Clips";
                foreach (var c in set.clips)
                {
                    if (string.IsNullOrEmpty(c.name) || existing.Contains(c.name)) continue;
                    var dst = $"{Folder}/{c.name}.anim";
                    if (AssetDatabase.LoadAssetAtPath<AnimationClip>(dst) == null)
                    {
                        var src = $"{srcDir}/{entity}_{c.name}.anim";
                        if (!AssetDatabase.CopyAsset(src, dst)) { Debug.LogError($"[Torments] Không chép được {src}"); continue; }
                        copied++;
                    }
                    var st = sm.AddState(c.name, pos + new Vector3((added % 4) * 220, (added / 4) * 60, 0));
                    st.motion = AssetDatabase.LoadAssetAtPath<AnimationClip>(dst);
                    st.writeDefaultValues = false;
                    if (c.name == "idle") sm.defaultState = st;
                    existing.Add(c.name);
                    added++;
                }
            }
            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssignToOpenScene(controller);
            Debug.Log($"[Torments] Animator nhân vật: {ControllerPath}, thêm {added} state, chép {copied} clip vào {Folder}.");
        }

        /// Gán controller cho GameBootstrap trong scene đang mở (nếu có) rồi lưu scene.
        public static void AssignToOpenScene(RuntimeAnimatorController controller)
        {
            var boot = Object.FindFirstObjectByType<GameBootstrap>();
            if (boot == null) return;
            boot.heroAnimator = controller;
            EditorUtility.SetDirty(boot);
            EditorSceneManager.MarkSceneDirty(boot.gameObject.scene);
            EditorSceneManager.SaveScene(boot.gameObject.scene);
        }

        // Dòng lệnh: -executeMethod Torments.EditorTools.HeroAnimatorBuilder.BatchBuild
        public static void BatchBuild()
        {
            EditorSceneManager.OpenScene("Assets/_Game/Scenes/Demo.unity");
            Build();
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

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }
    }
}
