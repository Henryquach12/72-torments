// Hình nộm nhận đòn để thử sát thương (tự kiểm, chưa có art; không hiện hình).
using UnityEngine;

namespace Torments.Game
{
    [RequireComponent(typeof(Health), typeof(BoxCollider2D))]
    public class TrainingDummy : MonoBehaviour, IDamageable
    {
        public float totalTaken;
        Health _hp;
        void Awake() { _hp = GetComponent<Health>(); _hp.ResetTo(1e9f); GetComponent<BoxCollider2D>().size = new Vector2(1f, 2f); GetComponent<BoxCollider2D>().offset = new Vector2(0, 1f); }
        public bool Alive => _hp.Alive;
        public float TakeHit(DamageInfo info) { float l = _hp.Apply(info.amount, info); totalTaken += l; return l; }
    }
}
