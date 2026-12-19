// Hit-stop (khựng khung hình) và rung màn hình: nguồn chính của cảm giác "đã tay".
using UnityEngine;

namespace Torments.Game
{
    public class GameFeel : MonoBehaviour
    {
        public static GameFeel I { get; private set; }

        float _stopLeft;
        float _shakeLeft, _shakeDur, _shakeAmp;

        /// Thời gian game dùng cho logic: bằng 0 khi đang hit-stop.
        public static float Delta => I != null && I._stopLeft > 0 ? 0f : Time.deltaTime;
        public static bool Stopped => I != null && I._stopLeft > 0;

        void Awake() { I = this; }
        void OnDestroy() { if (I == this) I = null; }

        void Update()
        {
            if (_stopLeft > 0) _stopLeft -= Time.unscaledDeltaTime;
            if (_shakeLeft > 0) _shakeLeft -= Time.unscaledDeltaTime;
        }

        public static void HitStop(float seconds)
        {
            if (I == null) return;
            I._stopLeft = Mathf.Max(I._stopLeft, seconds);
        }

        public static void Shake(float amplitude, float seconds)
        {
            if (I == null) return;
            if (amplitude >= I._shakeAmp * (I._shakeLeft / Mathf.Max(0.0001f, I._shakeDur)))
            { I._shakeAmp = amplitude; I._shakeDur = seconds; I._shakeLeft = seconds; }
        }

        /// Độ lệch rung hiện tại (giảm dần).
        public static Vector2 ShakeOffset
        {
            get
            {
                if (I == null || I._shakeLeft <= 0) return Vector2.zero;
                float k = I._shakeLeft / I._shakeDur;
                return Random.insideUnitCircle * I._shakeAmp * k * k;
            }
        }
    }
}
