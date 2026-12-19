// Camera bám theo trục ngang, nhìn trước theo hướng mặt, độ cao giữ ổn định, cộng rung từ GameFeel.
using UnityEngine;

namespace Torments.Game
{
    [RequireComponent(typeof(Camera))]
    public class CameraRig : MonoBehaviour
    {
        public Transform target;
        public float lookAhead = 1.6f;
        public float smoothX = 6f, smoothY = 3f;
        public float heightOffset = 1.6f;
        public float minX = -3f, maxX = 99f;
        float _look;
        Vector2 _pos;

        // Lùi camera tạm thời (Hộ giá: cho thấy gươm khổng lồ, nhân vật nhỏ xíu).
        public static CameraRig I { get; private set; }
        public float baseSize = 3.6f;
        float _zoom = 1f, _zoomTarget = 1f, _zoomHold, _zoomIn = 0.3f, _zoomOut = 0.6f;
        public float BaseViewHeight => baseSize * 2f;

        void Awake() { I = this; }

        /// Phóng khung nhìn lên factor lần trong inTime giây, giữ hold giây, rồi trở lại trong outTime giây.
        public static void Zoom(float factor, float inTime, float hold, float outTime)
        {
            if (I == null) return;
            I._zoomTarget = factor; I._zoomIn = inTime; I._zoomHold = inTime + hold; I._zoomOut = outTime;
        }

        void Start() { if (target) _pos = new Vector2(target.position.x, target.position.y + heightOffset); }

        void LateUpdate()
        {
            if (!target) return;
            var cam = GetComponent<Camera>();
            // thu phóng: đi tới đích nhanh, giữ, rồi về 1
            if (_zoomHold > 0) _zoomHold -= Time.deltaTime; else _zoomTarget = 1f;
            float tc = _zoomTarget > _zoom ? _zoomIn : _zoomOut;          // thời gian đi gần hết quãng
            _zoom = Mathf.Lerp(_zoom, _zoomTarget, 1f - Mathf.Exp(-4f * Time.deltaTime / Mathf.Max(0.05f, tc)));
            cam.orthographicSize = baseSize * _zoom;
            float facing = Mathf.Sign(target.localScale.x == 0 ? 1 : target.lossyScale.x);
            var pc = target.GetComponent<PlayerController>();
            if (pc) facing = pc.Facing;
            _look = Mathf.Lerp(_look, facing * lookAhead, 1 - Mathf.Exp(-3f * Time.deltaTime));
            float halfW = cam.orthographicSize * cam.aspect;
            float tx = Mathf.Clamp(target.position.x + _look, minX + halfW, maxX - halfW);
            float ty = target.position.y + heightOffset;
            ty = Mathf.Max(ty, cam.orthographicSize - 1.2f);   // không lộ quá nhiều nền đất phía dưới
            _pos.x = Mathf.Lerp(_pos.x, tx, 1 - Mathf.Exp(-smoothX * Time.deltaTime));
            _pos.y = Mathf.Lerp(_pos.y, ty, 1 - Mathf.Exp(-smoothY * Time.deltaTime));
            var s = GameFeel.ShakeOffset;
            transform.position = new Vector3(_pos.x + s.x, _pos.y + s.y, -10);
        }
    }
}
