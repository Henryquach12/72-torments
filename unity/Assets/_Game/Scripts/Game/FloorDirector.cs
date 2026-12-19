// Điều phối một tầng: sinh quái khi người chơi tới khu, đếm quái đã diệt, đóng cổng khi vào đấu trường,
// lộ danh tính boss (boss giấu kín tới lúc này), thanh máu boss ở cạnh dưới, mở cổng khi boss gục,
// hồi sinh tại chỗ (tối đa 2 lần) hoặc trở lại điểm lưu. Luồng tầng (FloorRun, lưu game) nối ở M5.
using System;
using System.Collections.Generic;
using UnityEngine;
using Torments.Core;

namespace Torments.Game
{
    public enum FloorStage { Mobs, BossIntro, Boss, BossDown }

    public class FloorDirector : MonoBehaviour
    {
        public static FloorDirector I { get; private set; }
        /// Tắt để bài tự kiểm phần di chuyển chạy không bị quái quấy.
        public static bool SpawnEnabled = true;

        public LevelBuilder level;
        public PlayerController player;
        public List<SpriteClipSet> mobSets = new List<SpriteClipSet>();
        public SpriteClipSet bossSet;
        public int floor = 7;

        public FloorStage Stage { get; private set; } = FloorStage.Mobs;
        public BossMarbas Boss { get; private set; }
        public int MobsKilled { get; private set; }
        public int MobsAlive => _alive.Count;
        public int RevivesLeft { get; private set; } = Rules.RevivesPerFloor;
        public float CheckpointX { get; private set; }
        public event Action OnBossDefeated;

        readonly HashSet<Zone> _spawned = new HashSet<Zone>();
        readonly List<Enemy> _alive = new List<Enemy>();
        readonly Dictionary<Enemy, Zone> _zoneOf = new Dictionary<Enemy, Zone>();
        float _deadTime = -1;
        float _bannerT = -1; string _banner, _sub;
        Rng _rng = new Rng(777);

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; }

        void Start()
        {
            CheckpointX = level.playerSpawn.x;
            player.OnDeath += () => _deadTime = 0;
        }

        void Update()
        {
            float dt = GameFeel.Delta;
            if (_bannerT >= 0) _bannerT += Time.deltaTime;
            if (player == null) return;
            float px = player.transform.position.x;

            if (_deadTime >= 0) { _deadTime += dt; if (_deadTime > 1.6f) HandleDeath(); return; }

            // điểm lưu: khu nghỉ và đầu tầng
            var z = level.ZoneAt(px);
            if (z != null && (z.kind == ZoneKind.Rest || z.kind == ZoneKind.Start) && z.Center > CheckpointX) CheckpointX = z.Center;

            if (SpawnEnabled)
                foreach (var zone in level.zones)
                    if (zone.kind == ZoneKind.Mobs && !_spawned.Contains(zone) && px > zone.x0 - 3f) SpawnMobs(zone);

            var arena = Arena;
            if (arena != null && Stage == FloorStage.Mobs && SpawnEnabled && px > arena.x0 + 2.5f) StartBoss(arena);
            if (Stage == FloorStage.BossIntro && Boss != null && _bannerT > 1.2f) Stage = FloorStage.Boss;
        }

        public Zone Arena { get { foreach (var z in level.zones) if (z.kind == ZoneKind.Boss) return z; return null; } }

        // ---------- quái nhỏ ----------

        void SpawnMobs(Zone zone)
        {
            _spawned.Add(zone);
            if (mobSets.Count == 0) { zone.cleared = true; return; }
            int n = zone.x1 - zone.x0 > 23 ? 4 : 3;
            for (int i = 0; i < n; i++)
            {
                float x = Mathf.Lerp(zone.x0 + 5f, zone.x1 - 2f, (i + 0.5f) / n) + (_rng.Next01() * 2f - 1f);
                SpawnMob(zone, mobSets[(_spawned.Count + i) % mobSets.Count], new Vector2(x, level.groundY + 0.05f), i % 3 == 2);
            }
        }

        public MobAI SpawnMob(Zone zone, SpriteClipSet set, Vector2 pos, bool ranged)
        {
            float hp = (float)Foes.MobHp(player.swordTier, player.level);
            var m = Enemy.Spawn<MobAI>("Mob_" + (set != null ? set.entity : "x"), set, pos, player, hp);
            m.hitDamage = (float)Foes.MobHit(player.Hp.max);
            m.kind = ranged ? MobKind.Ranged : MobKind.Melee;
            m.OnKilled += OnMobKilled;
            _alive.Add(m);
            if (zone != null) _zoneOf[m] = zone;
            return m;
        }

        void OnMobKilled(Enemy e)
        {
            _alive.Remove(e);
            MobsKilled++;
            if (_zoneOf.TryGetValue(e, out var zone))
            {
                _zoneOf.Remove(e);
                bool any = false;
                foreach (var kv in _zoneOf) if (kv.Value == zone) any = true;
                if (!any) { zone.cleared = true; Banner(Loc.T("floor.mobs_cleared"), null); }
            }
        }

        // ---------- boss ----------

        void StartBoss(Zone arena)
        {
            Stage = FloorStage.BossIntro;
            LevelBuilder.SetGate(level.bossGateLeft, true);
            LevelBuilder.SetGate(level.bossGateRight, true);
            // quái nhỏ còn sót ở ngoài đấu trường thì tan biến, tránh bị kẹt sau cổng
            foreach (var e in _alive.ToArray()) if (e != null && e.transform.position.x < arena.x0) Destroy(e.gameObject);
            _alive.RemoveAll(e => e == null || e.transform.position.x < arena.x0);

            float hp = (float)Foes.BossHp(Foes.PlayerDps(player.swordTier, player.hgTier, player.level));
            var pos = new Vector2(arena.x1 - 5f, level.groundY + 0.05f);
            Boss = Enemy.Spawn<BossMarbas>("Boss_Marbas", bossSet, pos, player, hp, 0.45f, 0.8f);
            Boss.floor = floor;
            Boss.Configure(player.Hp.max, arena.x0, arena.x1);
            Boss.OnKilled += _ => BossDown();
            Boss.OnPhase2 += b => Banner(Loc.T("boss.phase2", b.DisplayName), null);
            Banner(Boss.DisplayName, Loc.T("demon.7.title"));
            GameFeel.Shake(0.15f, 0.6f);
        }

        void BossDown()
        {
            Stage = FloorStage.BossDown;
            LevelBuilder.SetGate(level.bossGateRight, false);
            LevelBuilder.SetGate(level.bossGateLeft, false);
            Banner(Loc.T("boss.defeated"), null);
            OnBossDefeated?.Invoke();
        }

        // ---------- chết, hồi sinh ----------

        void HandleDeath()
        {
            _deadTime = -1;
            if (RevivesLeft > 0)
            {
                RevivesLeft--;
                player.ReviveHere();
                // đẩy quái quanh đó ra
                foreach (var e in Enemy.All)
                {
                    if (e == null || !e.Alive) continue;
                    float d = e.transform.position.x - player.transform.position.x;
                    if (Mathf.Abs(d) < 4f && !e.isBoss) e.GetComponent<Rigidbody2D>().linearVelocity = new Vector2(Mathf.Sign(d) * 8f, 3f);
                }
                GameFeel.Shake(0.2f, 0.4f);
                Banner(Loc.T("floor.revive"), null);
                return;
            }
            // hết lượt: về điểm lưu, boss biến mất (máu boss làm lại), cổng mở
            RevivesLeft = Rules.RevivesPerFloor;
            if (Boss != null) { Destroy(Boss.gameObject); Boss = null; }
            foreach (var e in _alive) if (e != null) Destroy(e.gameObject);
            _alive.Clear(); _zoneOf.Clear();
            foreach (var zone in level.zones) if (zone.kind == ZoneKind.Mobs && !zone.cleared) _spawned.Remove(zone);
            if (Stage != FloorStage.BossDown) Stage = FloorStage.Mobs;
            LevelBuilder.SetGate(level.bossGateLeft, false);
            LevelBuilder.SetGate(level.bossGateRight, false);
            player.transform.position = new Vector2(CheckpointX, level.groundY + 0.05f);
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            player.ReviveHere();
            player.RefillFlasks();
            Banner(Loc.T("floor.restart"), null);
        }

        // ---------- chữ lớn giữa màn hình, thanh máu boss ----------

        public void Banner(string text, string sub) { _banner = text; _sub = sub; _bannerT = 0; }

        GUIStyle _big, _small, _name;

        void OnGUI()
        {
            float u = Screen.height / 30f;
            if (_big == null)
            {
                _big = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
                _small = new GUIStyle(_big) { fontStyle = FontStyle.Italic };
                _name = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.LowerLeft, fontStyle = FontStyle.Bold };
            }
            _big.fontSize = Mathf.RoundToInt(u * 2.2f); _small.fontSize = Mathf.RoundToInt(u * 1.0f); _name.fontSize = Mathf.RoundToInt(u * 0.9f);

            if (_bannerT >= 0 && _bannerT < 2.6f && !string.IsNullOrEmpty(_banner))
            {
                float a = Mathf.Clamp01(_bannerT / 0.25f) * Mathf.Clamp01((2.6f - _bannerT) / 0.5f);
                var r = new Rect(0, Screen.height * 0.22f, Screen.width, u * 3f);
                GUI.color = new Color(0, 0, 0, 0.55f * a);
                GUI.DrawTexture(new Rect(0, r.y + u * 0.2f, Screen.width, _sub != null ? u * 4.2f : u * 2.8f), Texture2D.whiteTexture);
                GUI.color = new Color(0.95f, 0.88f, 0.75f, a);
                GUI.Label(r, _banner, _big);
                if (_sub != null) { GUI.color = new Color(0.85f, 0.35f, 0.3f, a); GUI.Label(new Rect(0, r.y + u * 2.6f, Screen.width, u * 1.5f), _sub, _small); }
                GUI.color = Color.white;
            }

            if (Boss != null && Boss.Alive && Stage != FloorStage.Mobs)
            {
                // thanh máu boss ở cạnh dưới, nhiều vạch ngăn thay cho số máu thật
                float w = Screen.width * 0.6f, h = u * 0.55f, x = (Screen.width - w) / 2, y = Screen.height - u * 1.6f;
                GUI.color = new Color(0.95f, 0.88f, 0.75f);
                GUI.Label(new Rect(x, y - u * 1.3f, w, u * 1.2f), Boss.DisplayName, _name);
                GUI.color = new Color(0.55f, 0.42f, 0.18f); GUI.DrawTexture(new Rect(x - 2, y - 2, w + 4, h + 4), Texture2D.whiteTexture);
                GUI.color = new Color(0.05f, 0.02f, 0.02f); GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture);
                GUI.color = new Color(0.72f, 0.08f, 0.1f); GUI.DrawTexture(new Rect(x, y, w * Boss.Hp.Fraction, h), Texture2D.whiteTexture);
                GUI.color = new Color(0, 0, 0, 0.7f);
                const int Bars = 20;
                for (int i = 1; i < Bars; i++) GUI.DrawTexture(new Rect(x + w * i / Bars, y, 1, h), Texture2D.whiteTexture);
                GUI.color = Color.white;
            }
        }
    }
}
