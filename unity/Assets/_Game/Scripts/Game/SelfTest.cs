// Bài tự kiểm khi chạy với tham số -selftest: giả lập input, kiểm tra di chuyển, nhảy lên gờ, combo, lướt né,
// Hộ giá, bình máu, đỡ/phản đòn. In "[SELFTEST] PASS/FAIL ..." rồi thoát (mã 0 nếu đạt hết).
using System.Collections;
using UnityEngine;
using Torments.Core;

namespace Torments.Game
{
    public class SelfTest : MonoBehaviour
    {
        public PlayerController p;
        int _fail, _pass;

        public static bool Requested
        {
            get { foreach (var a in System.Environment.GetCommandLineArgs()) if (a == "-selftest") return true; return false; }
        }

        static string ShotDir
        {
            get { var a = System.Environment.GetCommandLineArgs(); for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-shots") return a[i + 1]; return null; }
        }

        static void Shot(string name)
        {
            var d = ShotDir; if (d == null) return;
            ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(d, name + ".png"));
        }

        void Check(bool ok, string what)
        {
            if (ok) _pass++; else _fail++;
            Debug.Log($"[SELFTEST] {(ok ? "PASS" : "FAIL")} {what}");
        }

        static void Hold(Btn b, bool v) => GameInput.SetTouch(b, v);
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Secs(float s) { float t = 0; while (t < s) { t += Time.deltaTime; yield return null; } }

        IEnumerator Tap(Btn b) { Hold(b, true); yield return Frames(2); Hold(b, false); yield return Frames(2); }

        IEnumerator Start()
        {
            Time.captureFramerate = 60;           // chạy tất định 60 khung/giây
            yield return Secs(1f);
            Shot("01_idle");
            Check(p.Grounded && Mathf.Abs(p.transform.position.y) < 0.1f, $"đứng trên nền (y={p.transform.position.y:0.00})");

            float x0 = p.transform.position.x;
            GameInput.SetTouchMove(1);
            for (int i = 0; i < 60; i++) { if (i % 15 == 0) Debug.Log($"[SELFTEST] dbg t={Time.time:0.00} dt={Time.deltaTime:0.000} fdt={Time.fixedDeltaTime} x={p.transform.position.x:0.00} vx={p.GetComponent<Rigidbody2D>().linearVelocity.x:0.00} move={GameInput.Move} state={p.State}"); yield return null; }
            GameInput.SetTouchMove(0);
            float dx = p.transform.position.x - x0;
            Check(dx > 3.5f && dx < 6f, $"chạy phải 1 giây được {dx:0.00} đơn vị");
            Check(p.Facing == 1, "quay mặt phải");
            yield return Secs(0.4f);

            float maxY = 0;
            Hold(Btn.Jump, true);
            for (float t = 0; t < 0.9f; t += Time.deltaTime) { maxY = Mathf.Max(maxY, p.transform.position.y); if (t > 0.5f) Hold(Btn.Jump, false); yield return null; }
            Hold(Btn.Jump, false);
            yield return Secs(0.6f);
            Check(maxY > 1.4f && maxY < 3f, $"nhảy cao {maxY:0.00} (gờ cao nhất 1,8)");
            Check(p.Grounded, "tiếp đất lại");

            // nhảy thấp: thả nút sớm
            float lowY = 0;
            Hold(Btn.Jump, true); yield return Frames(4); Hold(Btn.Jump, false);
            for (float t = 0; t < 0.8f; t += Time.deltaTime) { lowY = Mathf.Max(lowY, p.transform.position.y); yield return null; }
            Check(lowY < maxY * 0.75f, $"thả sớm nhảy thấp hơn ({lowY:0.00} < {maxY:0.00})");
            yield return Secs(0.3f);

            // đi tới gờ x=15 (rộng 3, cao 1,1) rồi nhảy lên
            while (p.transform.position.x < 12.6f) { GameInput.SetTouchMove(1); yield return null; }
            Hold(Btn.Jump, true);
            for (float t = 0; t < 0.7f; t += Time.deltaTime) { GameInput.SetTouchMove(p.transform.position.x < 15f ? 1 : 0); yield return null; }
            Hold(Btn.Jump, false); GameInput.SetTouchMove(0);
            yield return Secs(0.5f);
            Check(p.Grounded && Mathf.Abs(p.transform.position.y - 1.1f) < 0.12f, $"đứng trên gờ (y={p.transform.position.y:0.00}, x={p.transform.position.x:0.00})");
            // đi xuống khỏi gờ
            GameInput.SetTouchMove(1); yield return Secs(0.8f); GameInput.SetTouchMove(0); yield return Secs(0.6f);
            Check(p.Grounded && p.transform.position.y < 0.1f, "xuống lại nền");

            // combo kiếm 3 đòn
            int attacks = 0; bool sawAttack = false;
            float tStart = Time.time;
            for (int i = 0; i < 3; i++)
            {
                yield return Tap(Btn.Attack);
                yield return Frames(14); Shot("02_combo" + (i + 1));
                for (float t = 0; t < 0.12f; t += Time.deltaTime) { if (p.State == PState.Attack) sawAttack = true; yield return null; }
                attacks++;
            }
            float waited = 0;
            while (p.State == PState.Attack && waited < 3f) { waited += Time.deltaTime; yield return null; }
            Check(sawAttack, "vào trạng thái đánh");
            Check(p.State == PState.Move, $"combo kết thúc về Move sau {Time.time - tStart:0.00}s");

            // lướt né: bất tử và đi xa
            x0 = p.transform.position.x;
            yield return Tap(Btn.Dash);
            Shot("03_dash");
            bool inv = p.Hp.Invulnerable;
            yield return Secs(0.4f);
            Check(inv, "bất tử khi lướt");
            Check(p.transform.position.x - x0 > 1.8f, $"lướt được {p.transform.position.x - x0:0.00}");

            // nhận đòn khi không đỡ
            yield return Secs(1f);
            float hp0 = p.Hp.current;
            p.TakeHit(new DamageInfo { amount = 300, source = p.transform.position + Vector3.right * 2 });
            Check(Mathf.Approximately(p.Hp.current, hp0 - 300), $"mất 300 máu ({hp0}→{p.Hp.current})");
            Check(p.State == PState.Hurt, "trạng thái trúng đòn");
            yield return Secs(1f);

            // đỡ: giữ khiên quá cửa sổ phản đòn thì chỉ nhận 30%
            Hold(Btn.Block, true); yield return Secs(0.4f); Shot("04_block");
            hp0 = p.Hp.current;
            p.TakeHit(new DamageInfo { amount = 100, source = p.transform.position + Vector3.right * 2 });
            Check(Mathf.Abs(p.Hp.current - (hp0 - 100 * Rules.GuardDamageTaken)) < 0.01f, $"đỡ nhận 30% ({hp0 - p.Hp.current:0})");
            Hold(Btn.Block, false); yield return Secs(0.4f);
            // phản đòn: bấm khiên rồi trúng ngay trong 0,22 giây
            yield return Tap(Btn.Block);
            hp0 = p.Hp.current;
            p.TakeHit(new DamageInfo { amount = 100, source = p.transform.position + Vector3.right * 2 });
            Check(Mathf.Approximately(p.Hp.current, hp0), "phản đòn không mất máu");
            yield return Secs(0.6f);
            // đòn tất sát không đỡ được
            Hold(Btn.Block, true); yield return Secs(0.4f);
            hp0 = p.Hp.current;
            p.TakeHit(new DamageInfo { amount = 50, unblockable = true, source = p.transform.position + Vector3.right * 2 });
            Check(Mathf.Approximately(p.Hp.current, hp0 - 50), "đòn tất sát xuyên khiên");
            Hold(Btn.Block, false); yield return Secs(1.2f);

            // bình máu
            hp0 = p.Hp.current; int f0 = p.FlasksLeft;
            yield return Tap(Btn.Flask);
            yield return Secs(0.4f); Shot("05_heal");
            yield return Secs(1.6f);
            Check(p.FlasksLeft == f0 - 1, $"trừ 1 bình ({f0}→{p.FlasksLeft})");
            Check(p.Hp.current > hp0, $"hồi máu ({hp0:0}→{p.Hp.current:0})");
            Check(p.State == PState.Move, $"uống xong về Move (đang {p.State})");

            // đổi sang Hộ giá và gọi gươm
            yield return Secs(1.1f);
            yield return Tap(Btn.Swap); yield return Secs(1.1f); yield return Tap(Btn.Swap);
            Check(p.weapon == WeaponKind.HoGia, $"đổi vũ khí tới Hộ giá ({p.weapon})");
            yield return Secs(0.2f);
            // hình nộm xa 9 đơn vị (ngoài màn hình thường) để thử vùng lan
            var dummy = new GameObject("Dummy"); dummy.transform.position = p.transform.position + Vector3.right * 9f;
            var rbD = dummy.AddComponent<Rigidbody2D>(); rbD.bodyType = RigidbodyType2D.Kinematic;
            var dm = dummy.AddComponent<TrainingDummy>();
            float hpBeforeHg = p.Hp.current;
            yield return Tap(Btn.Attack);
            yield return Frames(3);
            yield return Secs(0.4f); Shot("06_cast");
            Check(p.HgCooldownLeft > 13f, $"Hộ giá bắt đầu hồi ({p.HgCooldownLeft:0.0}s)");
            Check(p.Hp.Invulnerable, "bất tử khi triệu hồi Hộ giá");
            yield return Secs(0.35f); Shot("06b_fall");
            yield return Secs(0.4f); Shot("06c_impact");
            yield return Secs(0.2f); Shot("07_hgsword");
            Check(Object.FindAnyObjectByType<HgSword>() != null, "gươm Hộ giá xuất hiện");
            yield return Secs(1.8f);
            float expect = Rules.HgWaves * Combat.HgWaveDamage(p.hgTier) * Rules.LevelMultiplier(p.level);
            Check(Mathf.Abs(dm.totalTaken - expect) < 1f, $"Hộ giá 5 đợt lan tới hình nộm xa 9 đơn vị: {dm.totalTaken:0} / {expect:0}");
            Check(Mathf.Approximately(p.Hp.current, hpBeforeHg), "gươm rơi trùm nhân vật nhưng không mất máu");
            Object.Destroy(dummy);
            Check(p.State == PState.Move, $"gọi xong về Move (đang {p.State})");

            // cung: giữ bắn, đứng yên
            yield return Tap(Btn.Swap); yield return Secs(1.1f); yield return Tap(Btn.Swap);
            Check(p.weapon == WeaponKind.Cung, $"đổi tới Cung ({p.weapon})");
            Hold(Btn.Attack, true); yield return Secs(0.9f); Shot("08_bow"); yield return Secs(0.1f);
            int arrows = Object.FindObjectsByType<Projectile>().Length;
            Hold(Btn.Attack, false);
            Check(arrows >= 2, $"bắn tên khi giữ ({arrows} mũi đang bay)");

            yield return Frames(3);
            Debug.Log($"[SELFTEST] DONE pass={_pass} fail={_fail}");
            Application.Quit(_fail == 0 ? 0 : 1);
        }
    }
}
