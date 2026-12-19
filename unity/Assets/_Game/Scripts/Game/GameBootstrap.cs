// Dựng màn chơi thử từ code: tầng tuyến tính, nhân vật, camera, nút cảm ứng, HUD tạm.
// Scene chỉ cần một GameObject có component này (editor menu "Torments/Tạo scene demo" tạo sẵn).
using System.Collections.Generic;
using UnityEngine;

namespace Torments.Game
{
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Clip của nhân vật (thứ tự ưu tiên: bộ đầu tiên có clip thì dùng)")]
        public List<SpriteClipSet> heroSets = new List<SpriteClipSet>();
        [Tooltip("Animator Controller của nhân vật (menu Torments/Tạo Animator nhân vật). Để trống thì dùng heroSets.")]
        public RuntimeAnimatorController heroAnimator;
        public SpriteClipSet hgSwordSet;
        public SpriteClipSet bossSet;
        public List<SpriteClipSet> mobSets = new List<SpriteClipSet>();
        public bool showTouchOnDesktop = true;
        [Tooltip("Chiều cao gươm Hộ giá tính theo chiều cao khung nhìn camera (tác giả: to bằng cả map)")]
        public float hgSwordViewHeights = 1.8f;

        public PlayerController Player { get; private set; }
        public LevelBuilder Level { get; private set; }
        public FloorDirector Director { get; private set; }

        void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 0;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            new GameObject("GameFeel").AddComponent<GameFeel>();
            Enemy.SetupLayers();

            Level = new GameObject("Level").AddComponent<LevelBuilder>();
            Level.BuildDemoFloor();

            Player = BuildPlayer(Level.playerSpawn);

            var camGo = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera", typeof(Camera));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true; cam.orthographicSize = 3.6f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.17f, 0.06f, 0.07f);
            if (!camGo.TryGetComponent<CameraRig>(out var rig)) rig = camGo.AddComponent<CameraRig>();
            rig.target = Player.transform; rig.minX = -5f; rig.maxX = Level.length + 5f;

            var touch = new GameObject("TouchControls").AddComponent<TouchControls>();
            touch.forceShow = showTouchOnDesktop && Application.isEditor;
            gameObject.AddComponent<DebugHud>().player = Player;
            Director = new GameObject("FloorDirector").AddComponent<FloorDirector>();
            Director.level = Level; Director.player = Player;
            Director.mobSets.AddRange(mobSets); Director.bossSet = bossSet;
            if (SelfTest.Requested) gameObject.AddComponent<SelfTest>().p = Player;
        }

        PlayerController BuildPlayer(Vector2 pos)
        {
            var go = new GameObject("Player");
            go.layer = Enemy.PlayerLayer;
            go.transform.position = pos;
            var rb = go.AddComponent<Rigidbody2D>();
            var col = go.AddComponent<CapsuleCollider2D>();
            col.size = new Vector2(0.55f, 1.7f); col.offset = new Vector2(0, 0.85f);
            var mat = new PhysicsMaterial2D("NoFriction") { friction = 0, bounciness = 0 };
            col.sharedMaterial = mat;
            go.AddComponent<Health>();

            var vis = new GameObject("Visual");
            vis.transform.SetParent(go.transform, false);
            var sr = vis.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 10;
            IHeroAnim anim;
            if (heroAnimator != null)
            {
                var animator = vis.AddComponent<Animator>();
                animator.runtimeAnimatorController = heroAnimator;
                anim = vis.AddComponent<AnimatorBridge>();
            }
            else
            {
                var sa = vis.AddComponent<SpriteAnimator>();
                sa.sets.AddRange(heroSets);
                anim = sa;
            }

            var pc = go.AddComponent<PlayerController>();
            pc.anim = anim; pc.visual = vis.transform;
            pc.hgSwordPrefab = BuildHgSwordPrefab();
            // OnEnable của PlayerController chạy trước khi gán anim: đăng ký lại
            pc.enabled = false; pc.enabled = true;
            anim.Play("idle");
            return pc;
        }

        GameObject BuildHgSwordPrefab()
        {
            var go = new GameObject("HgSwordPrefab");
            go.SetActive(false);
            go.AddComponent<HgSword>();
            if (hgSwordSet != null)
            {
                var vis = new GameObject("Visual");
                vis.transform.SetParent(go.transform, false);
                var sr = vis.AddComponent<SpriteRenderer>(); sr.sortingOrder = 5;   // sau nhân vật (10), trước nền (-9)
                var a = vis.AddComponent<SpriteAnimator>(); a.sets.Add(hgSwordSet);
                go.GetComponent<HgSword>().viewHeights = hgSwordViewHeights;
            }
            go.transform.SetParent(transform, false);
            return go;
        }
    }

    // HUD tạm để thử (thanh máu, bình máu, vũ khí, hồi Hộ giá). HUD kiểu Blasphemous làm ở M5.
    public class DebugHud : MonoBehaviour
    {
        public PlayerController player;
        GUIStyle _s;

        void OnGUI()
        {
            if (player == null) return;
            if (_s == null) _s = new GUIStyle(GUI.skin.label) { fontSize = Mathf.Max(14, Screen.height / 40), fontStyle = FontStyle.Bold };
            float u = Screen.height / 30f;
            var hp = player.Hp;
            GUI.color = new Color(0, 0, 0, 0.6f); GUI.DrawTexture(new Rect(u, u, u * 12, u * 0.8f), Texture2D.whiteTexture);
            GUI.color = new Color(0.75f, 0.1f, 0.1f); GUI.DrawTexture(new Rect(u, u, u * 12 * hp.Fraction, u * 0.8f), Texture2D.whiteTexture);
            GUI.color = Color.black;
            int bars = Mathf.RoundToInt(hp.max / 100f);
            for (int i = 1; i < bars; i++) GUI.DrawTexture(new Rect(u + u * 12 * i / bars, u, 1, u * 0.8f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(u, u * 2f, Screen.width - u * 2, u * 1.4f), Loc.T("hud.flasks", player.FlasksLeft) + "   " + Loc.T("hud.weapon", Loc.T("weapon." + (int)player.weapon)) + "   " + Loc.T("hud.hg", player.HgCooldownLeft > 0 ? player.HgCooldownLeft.ToString("0.0") + "s" : Loc.T("hud.hg_ready")) + (FloorDirector.I != null ? "   " + Loc.T("hud.revives", FloorDirector.I.RevivesLeft) : ""), _s);
            if (!player.Alive) GUI.Label(new Rect(Screen.width / 2 - u * 4, Screen.height / 2, u * 8, u * 2), Loc.T("hud.dead"), _s);
        }
    }
}
