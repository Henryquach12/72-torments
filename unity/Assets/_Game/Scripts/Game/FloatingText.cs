// Số sát thương bay lên (chí mạng to và đỏ hơn). Dùng TextMesh có sẵn của Unity, không cần asset.
using UnityEngine;

namespace Torments.Game
{
    public class FloatingText : MonoBehaviour
    {
        float _t; Vector3 _v; TextMesh _tm; Color _c;

        public static void Spawn(Vector3 pos, string text, bool crit)
        {
            var go = new GameObject("Dmg");
            go.transform.position = pos + (Vector3)(Random.insideUnitCircle * 0.2f);
            var tm = go.AddComponent<TextMesh>();
            tm.text = text; tm.anchor = TextAnchor.MiddleCenter;
            tm.fontSize = 48; tm.characterSize = crit ? 0.07f : 0.05f;
            tm.color = crit ? new Color(1f, 0.3f, 0.2f) : new Color(1f, 0.92f, 0.8f);
            go.GetComponent<MeshRenderer>().sortingOrder = 50;
            var f = go.AddComponent<FloatingText>();
            f._tm = tm; f._c = tm.color; f._v = new Vector3(Random.Range(-0.4f, 0.4f), crit ? 2.6f : 2f, 0);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            _t += dt;
            transform.position += _v * dt;
            _v.y -= 3f * dt;
            _c.a = Mathf.Clamp01(1.2f - _t * 1.4f);
            _tm.color = _c;
            if (_t > 0.9f) Destroy(gameObject);
        }
    }
}
