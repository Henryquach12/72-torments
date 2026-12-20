# 72 Torments — Pending Asset TODOs (Auto-Run When Quota Resets)

All assets follow `AGENTS.md`: strict **Red-Blood Pain 4+1** palette (`#7e1f23`, `#c4181f`, `#120a19`, `#5e4069`, plus `#ffffff` STRICTLY for VFX/sparks/wind-streaks/slash-trails/vial-shine), faceless pitch-black hooded frail boy, colossal blood-veined Gothic greatsword floating diagonally behind back (no strap/sheath), flat `#808080` gray background, facing RIGHT, packed into `864×896` master cells (`512px` boy height) via `tools/build_unity_assets.py`.

---

## 1. Jump & Double Jump (No-Sword + With-Sword)
- [ ] `assets/characters/player/no_sword/player_nosword_jump.jpg` (6 frames):
  - Quick light knee-bend anticipation (`khụy nhẹ chân`) → rapid leg lift launching upward (`nhấc chân nhanh để nhảy lên`) → rising airborne pose → apex → falling descent (cloak billowing upward) → light landing recovery.
- [ ] `assets/characters/player/no_sword/player_nosword_double_jump.jpg` (4 frames):
  - Mid-air 2nd jump impulse: quick mid-air knee tuck/kick with a crisp **pure-white (`#ffffff`) air-burst ripple** under boots propelling upward again → rising mid-air → apex.
- [ ] `assets/characters/player/with_sword/player_sword_jump.jpg` (6 frames):
  - Same Jump cycle with colossal blood-veined Gothic greatsword floating diagonally behind back.
- [ ] `assets/characters/player/with_sword/player_sword_double_jump.jpg` (4 frames):
  - Same Double Jump mid-air impulse + `#ffffff` air-burst ripple under boots with floating greatsword behind back.

---

## 2. Guard / Parry System (With-Sword — Modular 4-Part State Machine)
- [ ] `assets/characters/player/with_sword/player_sword_guard_start.jpg` (4 frames):
  - Draws floating greatsword forward in front of body → **1 hand grips the hilt, the other hand braces against the flat/body of the blade** (`1 tay cầm chuôi, 1 tay giữ phần bản thân kiếm`) → knees bend slightly into a braced guard stance (`hơi chùn chân`). No spark.
- [ ] `assets/characters/player/with_sword/player_sword_guard_hold.jpg` (2 frames, Loop):
  - Holds the braced guard stance steadily (1 hand on hilt, 1 hand bracing the blade, knees slightly bent, subtle breathing) — **NO white spark** while waiting (`khi quái không đánh thì không có tia sáng`).
- [ ] `assets/characters/player/with_sword/player_sword_guard_hit.jpg` (4 frames):
  - Same braced guard stance absorbing a demon strike (slight braced recoil while holding firm) with a **sharp pure-white (`#ffffff`) clash spark/flash** erupting right in front of the blade (`tia xẹt màu trắng ở trước bản kiếm`).
- [ ] `assets/characters/player/with_sword/player_sword_guard_end.jpg` (4 frames):
  - Releasing guard: the blade-bracing hand simply lowers straight down to his resting side (`tay đỡ bản kiếm hạ xuống về tư thế nghỉ`), while the hilt-drawing hand smoothly lifts and guides the greatsword back behind his back into its floating diagonal hover (`tay rút kiếm từ từ nhấc kiếm trả về phía sau lưng`) → ends in armed idle.

---

## 3. Mid-Air Slash (With-Sword)
- [ ] `assets/characters/player/with_sword/player_sword_air_attack.jpg` (6 frames):
  - Smooth jump-into-air-slash sequence: light knee-bend leap upward → airborne draw of floating greatsword → heavy mid-air diagonal circular slash with vivid `#c4181f` + `#ffffff` crescent motion trail (same slash style as ground attack, performed mid-air with cloak billowing).

---

## Post-Generation Pipeline
- [ ] Add all 9 new animations to `tools/build_unity_assets.py` (with pixel-calibrated `512px` boy height and `864×896` master cell).
- [ ] Run `tools/build_unity_assets.py` to export transparent PNG sheets, individual frames, GIF previews, and updated `unity_ready_assets/sprite_manifest.json` + `_height_audit_comparison.png`.
