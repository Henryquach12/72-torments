// Đạn bay thẳng (mũi tên, đạn quỷ), gây sát thương lần đầu chạm IDamageable khác chủ.
using UnityEngine;

namespace Torments.Game
{
    public class Projectile : MonoBehaviour
    {
        public DamageInfo info;
        public Vector2 velocity;
        public float life = 2.5f;
        public float radius = 0.18f;
        public bool pierce;
        public LayerMask mask = ~0;
        public GameObject owner;

        public static Projectile Fire(GameObject prefab, Vector2 pos, Vector2 vel, DamageInfo info, LayerMask mask, GameObject owner)
        {
            GameObject go;
            if (prefab != null) { go = Instantiate(prefab, pos, Quaternion.identity); go.SetActive(true); }
            else
            {
                go = new GameObject("Projectile");
                go.transform.position = pos;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = LevelBuilder.White; sr.color = new Color(1f, 0.9f, 0.6f);
                go.transform.localScale = new Vector3(0.5f, 0.06f, 1);
                sr.sortingOrder = 20;
            }
            if (!go.TryGetComponent<Projectile>(out var p)) p = go.AddComponent<Projectile>();
            p.velocity = vel; p.info = info; p.mask = mask; p.owner = owner;
            var s = go.transform.localScale;
            if (vel.x < 0) go.transform.localScale = new Vector3(-Mathf.Abs(s.x), s.y, s.z);
            return p;
        }

        void Update()
        {
            float dt = GameFeel.Delta;
            if (dt <= 0) return;
            life -= dt;
            if (life <= 0) { Destroy(gameObject); return; }
            Vector2 step = velocity * dt;
            var hits = Physics2D.CircleCastAll(transform.position, radius, velocity.normalized, step.magnitude, mask);
            foreach (var h in hits)
            {
                if (h.collider.isTrigger) continue;
                if (owner != null && h.collider.transform.IsChildOf(owner.transform)) continue;
                var d = h.collider.GetComponentInParent<IDamageable>();
                if (d == null)
                {
                    if (h.collider.GetComponent<PlatformEffector2D>() != null) continue; // bay xuyên gờ one-way
                    Destroy(gameObject); return;                                       // trúng tường
                }
                if (!d.Alive) continue;
                float lost = d.TakeHit(info);
                if (lost > 0)
                {
                    FloatingText.Spawn(h.point, Mathf.RoundToInt(lost).ToString(), info.crit);
                    GameFeel.HitStop(0.03f);
                }
                if (!pierce) { Destroy(gameObject); return; }
            }
            transform.position += (Vector3)step;
        }
    }
}
