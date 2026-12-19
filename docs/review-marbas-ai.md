# Review Marbas cho AI boss: độ khớp khung và đặc tả chuyển động

Người làm: Animation & Asset Fidelity Reviewer. Ngày 19/12/2026.
Đầu vào: `tham-khao/72Demon/Marbas/Marbas.png` và `MarbasComponent.png` (chỉ đọc), `tools/manifests/marbas.json`, `unity/Assets/_Game/Art/Derived/Marbas/*.png` và `marbas.frames.json`, `tools/slice.py`, `Scripts/Game/Enemy.cs`, `PlayerController.cs`, `LevelBuilder.cs`.
Không sửa `tham-khao/`, PNG, manifest hay file C#. Script đo và ảnh ghép nằm trong `C:/Users/haoqu/AppData/Local/Temp/claude/s/753401587368/scratchpad/mb/` (`m.py`, `w.py`, `e.py`, `c.py`, `sheet.png`, `zoom.png`, `cc.py`).

## 0. Kết luận

**Marbas: PASS. Không chặn merge.** Khung cắt khớp asset gốc: đường chân thống nhất, tỉ lệ đồng nhất, không còn chữ nhãn hay watermark. AI boss viết được ngay theo đặc tả ở mục 2.

Có 3 điểm phải xử lý khi code. Cả 3 đều làm được bằng code hoặc manifest, không cần vẽ lại:

1. **Luồng năng lượng in sẵn trong khung `energy_blast`** và bị cắt phẳng ở mép ảnh gốc (x = 3,61 đơn vị). Hitbox không được dài hơn hình. Pha hồi phải đổi ngay sang khung khác, nếu không luồng vẫn hiện trong khi hitbox đã tắt.
2. **Khung `walk` không có cột đá**, còn idle vác cột. Nếu dùng walk khi đi thì cột chớp mất mỗi lần boss bước. Khi di chuyển nên dùng khung idle kèm nhún bằng code.
3. **Gờ cao 1,8 có thể không nhảy lên được** (lỗi gameplay, chuyển QA). Với `jumpVelocity` 10,5, `gravityScale` 3,2 và trọng lực −9,81, đỉnh nhảy theo lý thuyết là v²/2g = 1,756 < 1,8. Gờ giữa đấu trường (x = 79) cũng cách hai gờ 1,2 bên cạnh 4 đơn vị, xa hơn quãng bay ngang khoảng 2,5 đơn vị. Đặc tả bên dưới dùng gờ cao làm chỗ né cho 2 chiêu, nên cần chọn một trong hai: tăng `jumpVelocity` lên ≥ 11,2 (đỉnh 2,0), hoặc hạ gờ giữa xuống 1,6 và đổi hằng `LEDGE_HI` ở mục 2.1 thành 1,6.

## 1. Độ khớp từng khung với asset gốc

### 1.1 Pixel và nhãn

- Lần review trước (`review-khung-cat.md`) đã xác nhận pixel trung thực 13/13 khung (RGB trùng ảnh gốc, alpha chỉ có 0 và 255). Manifest hiện tại đã áp đủ các sửa đề xuất lần đó: rect pillar_slam và energy_blast, `mask_out` không còn ăn bờm.
- **Chữ nhãn:** không còn. Pixel trắng (> 225) chỉ có 4–39 điểm mỗi khung, rải rác ở răng, ánh giáp và bụi. Không có cụm hàng chữ ở 0–24 hàng trên cùng. Vùng xám trung tính ở 60 hàng trên cùng chỉ có ở idle (10 px, là bụi khói cạnh đầu cột, x 176–191, y 49–58), roar (5 px, sóng âm) và death_1 (10 px, đá vụn). Đều là nét vẽ.
- **Watermark:** death_3 đã bỏ đúng. Không khung nào còn watermark.
- **Nền sót:** ảnh ghép trên nền hồng phóng 2 lần (`zoom.png`) cho thấy bụi pillar_slam, đá vụn earthquake và bóng chân death_1 đều sạch. Mảng tối dưới chân là bóng đổ có sẵn trong nét vẽ gốc.
- **Cắt cụt:** không pixel nào chạm mép trái, trên hoặc dưới ở cả 13 khung. Mép phải chỉ chạm ở `energy_blast` (91 px, luồng năng lượng y 0,70–1,73 đơn vị), do ảnh gốc đã cắt sẵn ở x = 1374/1376. Không sửa được bằng manifest, xem mục 3.4.

### 1.2 Pivot và đường đất (ppu 88, pivot y tính từ trên xuống trong PNG)

| Khung | Kích thước | pivotPx | Hàng đục thấp nhất − pivot y | Hàng lông (chân) thấp nhất − pivot y |
|---|---|---|---|---|
| idle | 264×276 | (109, 266) | +3 | −5 |
| walk | 234×234 | (121,5, 224) | +3 | −5 |
| roar | 249×276 | (109,5, 266) | +3 | −5 |
| pillar_slam | 288×279 | (142, 269) | +3 | −5 |
| pillar_sweep | 288×225 | (142, 215) | +3 | −6 |
| claw_slash | 309×240 | (95, 230) | +3 | −6 |
| shield_charge | 240×240 | (94,5, 230) | +3 | −5 |
| earthquake | 321×243 | (153,5, 231) | +3 | −9 |
| energy_blast | 423×195 | (104, 185) | +3 | −6 |
| defend | 243×234 | (125,5, 223) | +3 | −5 |
| hurt | 288×234 | (127, 222) | +3 | −2 |
| death_1 | 273×183 | (135,5, 174) | +3 | −7 |
| death_2 | 261×156 | (129,5, 145) | +3 | −7 |

- Mọi khung có đáy bóng đổ thấp hơn pivot đúng 3 px (`pivot_y_offset` −4 cộng 1 hàng). Bàn chân nằm trên pivot 5–6 px (dải −2 đến −9 tùy dáng: earthquake khuỵu gối −9, hurt nhón −2). Chênh lệch tối đa giữa các khung là 7 px, tức 0,08 đơn vị, nên **các khung đứng cùng một đường đất. Đạt.** Ảnh ghép `sheet.png` (vạch xanh lá là đất, vạch xanh dương là pivot x) xác nhận bằng mắt.
- Chân đè lên đất khoảng 0,06 đơn vị, vừa đủ để bóng đổ nằm dưới mặt đất. Không cần chỉnh.

### 1.3 Tỉ lệ giữa các khung

Đo bề rộng bờm (dải lông liền khối rộng nhất trong 45 hàng trên cùng của vùng lông):

| idle | walk | roar | pillar_sweep | claw_slash | shield_charge | earthquake | defend |
|---|---|---|---|---|---|---|---|
| 70 | 74 | 67 | 77 | 77 | 77 | 76 | 68 |

- Dải 67–77 px, lệch ±7%. Phần lệch đến từ góc quay đầu (nghiêng, há miệng), không phải tỉ lệ vẽ khác nhau. **Đạt.** Bỏ qua pillar_slam (cột che bờm), energy_blast và hurt (tia sáng lẫn vào màu lông).
- Chiều cao thân, từ đỉnh bờm tới chân: dáng đứng (idle, walk, roar, pillar_slam) 211–218 px, tức 2,4–2,5 đơn vị. Dáng khom (claw, shield, earthquake) 188–194 px, tức 2,15–2,2. Dáng ngồi bắn (energy_blast) khoảng 2,0. Chênh lệch khớp với dáng, không có khung nào bị phóng sai.
- **Kích thước so với nhân vật chính:** Hero ppu 108, hình idle đục cao 245 px (2,27 đơn vị, tính cả cánh và hào quang), collider 0,55×1,7. Marbas đứng cao khoảng 2,5 đơn vị, chỉ bằng 1,5 lần collider nhân vật, hơi nhỏ cho một boss. **Tùy chọn, không chặn:** đổi `ppu` 88 → 72. Một texel Marbas khi đó bằng đúng 1,5 texel Hero (tỉ lệ 3:2 sạch hơn 1,227 hiện tại), và Marbas đứng cao khoảng 3,1 đơn vị. Nếu áp dụng, **nhân mọi kích thước và khoảng cách hình ảnh ở mục 2 với 88/72 = 1,222**, thời lượng giữ nguyên. Nên xem trong Unity rồi mới quyết. Đổi bằng `transform.localScale` không phải nguyên số cũng được, nhưng texel sẽ lệch nhịp.

### 1.4 Silhouette và đạo cụ giữa các khung (ảnh hưởng chuyển đổi)

Tâm bờm theo chiều ngang so với pivot (px, + là hướng mặt): idle +29, walk +39, roar +6, pillar_sweep +17, claw_slash +75, shield_charge +70, earthquake +12, energy_blast +50, defend +27, hurt +37, death_1 +35, death_2 +44.

Cột đá và khiên giữa các khung:

| Khung | Cột đá | Khiên |
|---|---|---|
| idle | vác trên vai | – |
| walk, roar, claw_slash, hurt | **không có** | – |
| pillar_slam | giơ ngang trên đầu | – |
| pillar_sweep | cầm quét ngang | – |
| shield_charge, energy_blast | **không có** | có |
| earthquake | cắm đứng xuống đất | – |
| defend | dựng đứng cạnh người | có |
| death_1, death_2 | nằm dưới đất | – |

Hệ quả: đổi khung nào cũng làm cột hoặc khiên hiện ra hay biến mất. Đây là giới hạn của sheet 1 khung mỗi động tác, không phải lỗi cắt. Cách che ở mục 3.

## 2. Đặc tả chuyển động từng chiêu (chuyển thẳng sang C#)

### 2.1 Quy ước

- Đơn vị Unity ở ppu 88. Gốc tọa độ là pivot chân (transform của boss). **x dương là phía trước mặt boss** (nhân với `Facing`), y dương hướng lên.
- Dùng API sẵn có trong `Enemy.cs`: `Pose(scale, rotDeg, offset, rate)` (rotDeg dương là ngả ra sau), `Punch(scale)`, `Telegraph(seconds)`, `HitBox(offset, size, damage, knockback, unblockable)`.
- `Pose` chạy theo hàm mũ. Muốn tới 95% đích trong t giây thì **rate ≈ 3 / t**. Bảng dưới ghi cả thời gian lẫn rate.
- **Lao người dùng vận tốc thân (rb), không dùng offset của visual.** `HitBox` tính tâm từ `transform.position`, không cộng offset của visual. Vì vậy visual offset chỉ dùng cho nhún hoặc giật nhỏ (≤ 0,15 đơn vị).
- `D` là sát thương cơ sở một đòn của boss, tính theo luật 2/3 (đủ giết người chơi trong 60 giây nếu đứng chịu đòn). Cột "Sát thương" là hệ số nhân với D.
- Hằng số cho phép né bằng gờ: `LEDGE_LO = 1.0` (gờ thấp nhất), `LEDGE_HI = 1.8` (gờ giữa). Quy tắc là hitbox cao tối đa `LEDGE_LO − 0.4 = 0.6` thì đứng trên gờ nào cũng né được, và cao tối đa `LEDGE_HI − 0.15 = 1.65` thì chỉ đứng trên gờ cao mới né được. Nếu đổi gờ, giữ đúng công thức này.
- Số liệu người chơi dùng để kiểm cửa sổ né: chạy 4,6 đv/s; lướt 11 đv/s × 0,24 s (2,64 đv, bất tử 0,24 s, hồi 0,8 s); đỉnh nhảy khoảng 1,75 sau 0,33 s, thời gian trên không khoảng 0,6 s; khiên phản đòn 0,22 s; collider 0,55×1,7.
- Báo trước (T) của mọi chiêu ≥ 0,45 s ở giai đoạn 1 và ≥ 0,43 s ở giai đoạn 2. Đều trên mức sàn 0,4 s.

### 2.2 Bảng chiêu (giai đoạn 1)

Pha: **T** là báo trước, **A** là ra đòn (hitbox bật), **R** là hồi chiêu. Thời gian ghi theo giây.

#### claw_slash: Vồ vuốt (cận chiến nhanh, có thể phản đòn)

| Pha | Khung | Thời gian | Tween / hành động |
|---|---|---|---|
| T | walk (khom, vuốt kéo về sau) | 0,50 | `Pose((1.04,0.95), +4°, (-0.08,0), rate 10)`; `Telegraph(0.50)` |
| A | claw_slash | 0,12 | nháy trắng 0,05 (mục 3.2); `Punch((1.08,0.94))`; `Pose((1,1), -5°, 0, rate 30)`; rb.vx = Facing × 1,7 trong 0,12 s (lao 0,2 đv) |
| R | claw_slash giữ 0,25, rồi crossfade sang idle 0,08, idle 0,12 | 0,45 | `Pose(1, -2°, 0, rate 8)` rồi `PoseNeutral(12)` |

- Hitbox: bật từ A + 0,02 tới hết A (0,10 s). Offset (1,35; 1,00), size (1,90; 1,50), tức x 0,40–2,30 và y 0,25–1,75. Vệt máu đỏ trong khung đo được x 0,33–2,32, y 0,32–1,99. Đỉnh hitbox hạ xuống 1,75 để gờ cao vẫn an toàn.
- Sát thương 1,0 D, knockback 2,5. **Phản đòn: được.** Đỡ: được (nhận 30%).
- Né: lướt lùi hoặc lướt xuyên (bất tử 0,24 s dài hơn 0,10 s hitbox); ra ngoài tầm 2,3; đứng trên gờ 1,8. Gờ 1,0–1,3 **không an toàn** nếu đứng trong tầm.
- Tổng: 1,07 s.

#### pillar_sweep: Quét cột (thấp, nhảy qua được)

| Pha | Khung | Thời gian | Tween / hành động |
|---|---|---|---|
| T | idle (vác cột) | 0,55 | `Pose((0.96,1.03), +6°, (-0.12,0), rate 8)`; `Telegraph(0.55)` |
| A | pillar_sweep | 0,14 | nháy trắng 0,05; `Punch((1.06,0.95))`; `Pose(1, -4°, 0, rate 30)`; rb.vx = Facing × 2,5 trong 0,14 s (lao 0,35 đv) |
| R | pillar_sweep giữ 0,30, rồi crossfade idle 0,08, idle 0,12 | 0,50 | `PoseNeutral(8)` |

- Hitbox: A + 0,02 tới hết A (0,12 s). Offset (0,72; 0,55), size (1,85; 1,10), tức x −0,20–1,65 và y 0–1,10. Cột trong khung tới x 1,57. Phần cung sáng phía sau lưng cao tới 2,1 nhưng chỉ là vệt đà, không tính sát thương.
- Sát thương 1,2 D, knockback 3,5. **Phản đòn: được.** Đỡ: được.
- Né: nhảy tại chỗ (chân cao hơn 1,1 trong khoảng 0,14–0,50 s sau khi bấm, nhảy ngay khi thấy khung đổi là kịp); đứng trên gờ bất kỳ; lướt xuyên.
- Tổng: 1,19 s.

#### pillar_slam: Đập cột (vùng quanh thân, chống người chơi núp trên gờ)

| Pha | Khung | Thời gian | Tween / hành động |
|---|---|---|---|
| T | idle | 0,70 | `Pose((0.97,1.05), +8°, (-0.10,+0.08), rate 6)`; `Telegraph(0.70)`; 0,2 s cuối rung visual ±0,011 (1 px) ở 20 Hz |
| A | pillar_slam | 0,10 | nháy trắng 0,05; `Punch((1.10,0.90))`; `Pose(1, -3°, 0, rate 40)`; `GameFeel.Shake(0.18, 0.25)` |
| R | pillar_slam giữ 0,45, rồi crossfade idle 0,08, idle 0,12 | 0,65 | `PoseNeutral(6)` |

- Hitbox: suốt A (0,10 s). Offset (0; 1,40), size (3,20; 2,80), tức x −1,60–1,60 (cả hai bên) và y 0–2,80. Bụi trong khung trải x −1,59–1,64, cột trên đầu cao tới 3,0.
- Sát thương 1,5 D, knockback 4. **Không phản đòn được.** Đỡ: được (30%).
- Né: lướt ra xa (2,64 đv > 1,6 + nửa thân người chơi); đứng ngoài 1,9 đv. **Nhảy và đứng trên gờ đều không né được** nếu ở gần, vì hộp cao 2,8. Đây là chiêu dùng khi người chơi núp trên gờ trong phạm vi 1,6 đv.
- R dài 0,65 s là cửa sổ phạt chính cho người chơi.
- Tổng: 1,45 s.

#### shield_charge: Tông khiên (lao ngang đấu trường)

| Pha | Khung | Thời gian | Tween / hành động |
|---|---|---|---|
| T | shield_charge (đứng yên) | 0,60 | khóa hướng mặt; `Pose((0.95,1.05), +5°, (-0.15,0), rate 8)`; `Telegraph(0.60)`; 0,25 s cuối rung visual ±0,011 ở 20 Hz |
| A | shield_charge (clip lặp) | ≤ 1,40 | rb.vx = Facing × 9; `Pose((1.03,0.97), -6°, 0, rate 20)`; nhún visual y = 0,023 × \|sin(π t / 0,12)\| (2 px) |
| R | shield_charge giữ 0,20, rồi crossfade idle 0,08, idle 0,17 | 0,45 | phanh: rb.vx về 0 với accel 40; `Pose((1.05,0.95), +4°, 0, rate 15)` rồi `PoseNeutral(10)` |

- A dừng khi gặp một trong ba điều kiện: đã chạy hết 1,4 s; đã vượt qua người chơi 2,5 đv; còn cách tường đấu trường 1,2 đv.
- Hitbox: suốt A, mỗi lần lao chỉ trúng 1 lần. Offset (1,10; 0,85), size (0,90; 1,60), tức x 0,65–1,55 và y 0,05–1,65 (mặt khiên; khung đo tới x 1,55).
- Sát thương 1,3 D, knockback 5. **Phản đòn: được.** Khi phản: tắt hitbox, rb.vx = 0, khựng 0,6 s với khung hurt. Đỡ: được, người chơi bị đẩy lùi 1,5.
- Nếu đâm tường (chưa kịp dừng): `Punch((0.90,1.08))`, `Shake(0.12, 0.15)`, boss tự khựng 0,5 s với khung hurt. Đây là cửa sổ phạt.
- Né: lướt xuyên (tốc độ tương đối 20 đv/s, vượt 1,45 đv trong 0,07 s, ngắn hơn 0,24 s bất tử); đứng trên gờ cao 1,8 (đỉnh hộp 1,65). **Gờ 1,2 không an toàn.** Nhảy tại chỗ gần như không né được: chân ở trên 1,65 chỉ khoảng 0,16 s, bằng đúng thời gian hộp lướt qua.
- Tổng: 0,60 + tối đa 1,40 + 0,45 ≤ 2,45 s.

#### earthquake: Đại chấn (sóng đất, né bằng gờ)

| Pha | Khung | Thời gian | Tween / hành động |
|---|---|---|---|
| T | roar (gầm, vươn người) | 0,75 | `Pose((0.96,1.06), +6°, (0,+0.12), rate 6)`; `Telegraph(0.75)`; từ 0,35 s trở đi `Shake(0.04, 0.40)` (đất rung) |
| A | earthquake (cột cắm đất) | 0,10 | nháy trắng 0,05; `Punch((1.12,0.88))`; `Pose(1, -2°, 0, rate 40)`; `Shake(0.30, 0.35)`; tạo 2 sóng đất |
| R | earthquake giữ 0,60, rồi crossfade idle 0,08, idle 0,12 | 0,80 | `PoseNeutral(6)` |

- Hitbox tại chỗ: suốt A. Offset (0,90; 0,70), size (2,00; 1,40), tức x −0,10–1,90 và y 0–1,40. Sát thương 1,3 D.
- **Sóng đất:** 2 con sóng chạy ngược nhau, xuất phát ở x = ±1,2 so với boss, tốc độ 8 đv/s, chạy tới tường đấu trường (tối đa 2,5 s). Hộp mỗi sóng rộng 0,80, cao 0,60, đáy chạm mặt đất chính `groundY` (không leo lên gờ). Sát thương 1,0 D, knockback 3 (hất lên).
- Đỡ: được. **Không phản đòn được.**
- Né: đứng trên gờ bất kỳ (chân ≥ 1,0 > 0,6); nhảy đúng lúc (chân cao hơn 0,6 trong khoảng 0,06–0,57 s sau khi bấm, cửa sổ rộng, dễ); lướt xuyên (sóng rộng 0,8, chỉ mất khoảng 0,07 s).
- Hình sóng: chưa có khung VFX được cắt, xem đề xuất manifest `marbas_vfx` ở mục 4. Trong lúc chờ, dùng hạt tro hoặc bụi hình học có sẵn (`AshMote`) chạy dọc mặt đất, cộng rung màn hình. Không vẽ asset mới.
- Tổng: 1,65 s (cộng thời gian sóng chạy).

#### energy_blast: Bắn luồng (tia thẳng tầm trung)

| Pha | Khung | Thời gian | Tween / hành động |
|---|---|---|---|
| T | defend (giơ khiên, tụ lực) | 0,85 | `Pose(1, +5°, (-0.08,0), rate 8)`; phồng scale 1 → 1,03 → 1 ba nhịp (mỗi 0,28 s, gọi `Punch((1.03,1.03))`); `Telegraph(0.85)`; 0,25 s cuối tint đậm hơn |
| A | energy_blast (tia in sẵn) | 0,75 | nháy trắng 0,05; giật lùi `Punch((0.96,1.04))` và visual x −0,05 trong 0,10 s rồi về 0; rung visual ±0,011 ở 30 Hz suốt A; `Shake(0.05, 0.75)` |
| R | **defend** 0,25 (crossfade 0,06), rồi idle 0,20 | 0,45 | `PoseNeutral(10)`. **Bắt buộc rời khung energy_blast ngay khi tắt hitbox** vì tia in sẵn trong khung. |

- Hitbox tia: từ A + 0,05 tới A + 0,70. Offset (2,20; 1,20), size (2,70; 0,90), tức x 0,85–3,55 và y 0,75–1,65. Tia trong khung đo được x tới 3,61 (mép ảnh gốc), y 0,61–1,81, ở mép cắt y 0,70–1,73. **Không kéo hitbox dài hơn 3,55**, vì phía sau đó không có hình.
- Sát thương: nhịp 0,25 s, mỗi nhịp 0,5 D (reset `hitLanded` mỗi nhịp), tối đa 3 nhịp, tức 1,5 D. Knockback 1,5. Đỡ: được (30% mỗi nhịp, đứng yên). **Không phản đòn được.**
- Né: lùi ra ngoài 3,6 đv phía trước; lướt xuyên ra sau lưng boss (boss và người chơi không va nhau vì `IgnoreLayerCollision`); đứng trên gờ 1,8. **Gờ 1,2 không an toàn** (thân người chơi 1,2–2,9 chồng lên tia). Nhảy tại chỗ không né được.
- Tổng: 2,05 s.

#### roar: Gầm (chuyển giai đoạn)

| Pha | Khung | Thời gian | Tween / hành động |
|---|---|---|---|
| T | idle | 0,30 | `Pose((0.98,1.03), +4°, 0, rate 10)` |
| A | roar | 0,90 | nháy trắng 0,05; `Pose((1.02,1.06), +4°, (0,0.05), rate 15)`; `Shake(0.15, 0.6)`; đẩy người chơi trong bán kính 5 đv ra xa (knockback ngang 6, **không gây sát thương**) |
| R | crossfade idle 0,08, idle 0,22 | 0,30 | `PoseNeutral(8)` |

- Boss bất tử suốt 1,5 s của chiêu, để mốc 50% máu không bị vượt qua quá nhanh. Gờ không giúp tránh lực đẩy, chỉ có lướt (bất tử) là không bị đẩy.

#### defend: Chống đỡ (phản ứng)

- Kích hoạt khi người chơi đánh trúng ≥ 3 lần trong 1,5 s **từ phía trước**. Hồi 6 s (giai đoạn 2: 4,5 s). Không kích hoạt giữa một chiêu.
- Khung defend 0,80 s, vào bằng crossfade 0,06. `Pose((1.02,0.98), +2°, (-0.05,0), rate 20)`. Mỗi đòn bị chặn: `Punch((0.97,1.02))`.
- Sát thương từ phía trước × 0,3. Từ sau lưng: đủ 100%. **Gươm Hộ giá xuyên defend** (spec: boss chắc chắn trúng đòn). Quỷ triệu hồi đánh bình thường.
- Sau defend: bắt buộc tung claw_slash với T rút ngắn còn 0,45 s (đòn phản công, người chơi có thể phản đòn lại).

#### hurt / stagger, idle, di chuyển, chết

- **Trúng đòn thường:** giữ khung hiện tại, không đổi sang hurt (boss có giáp chống khựng). Chỉ tint 0,09 s như hiện có. Đề xuất giảm `Punch` cho boss từ (1,08; 0,92) xuống **(1,03; 0,98)**, vì Cung bắn mỗi 0,45 s, mức cũ làm boss rung liên tục.
- **Khựng (phản đòn 0,6 s; đâm tường 0,5 s; Kiếm dày Truyền thuyết khóa 2 s):** khung hurt, vào bằng nháy trắng 0,05. `Pose((0.96,1.03), +8°, (-0.12,0), rate 25)`, giữ đến hết, rồi crossfade idle. Khi bắt đầu khựng: hủy chiêu đang làm, đặt `hitLanded = true` để tắt mọi hitbox, xóa các sóng chưa bay. Khi khóa 2 s: lắc đầu ra sau ±2° mỗi 0,1 s (spec "đầu hơi bật ra sau như đang hứng đòn").
- **idle:** thở bằng scaleY 1 ↔ 1,010, chu kỳ 1,6 s (khoảng 2,5 px; pivot ở chân nên chân không trượt). Không thêm dao động ngang.
- **Đi:** dùng **khung idle** (giữ cột trên vai). Nhún visual y = 0,02 × \|sin(π t / 0,5)\|, nghiêng ±1,5° theo bước, tốc độ 1,6 đv/s. Chỉ quay mặt khi ở idle, đi hoặc R; khóa hướng trong T và A.
- **Chết:** death_1 0,5 → death_2 1,2 (clip có sẵn) kèm `Dissolve` 2,2 s. Hai đề xuất: (a) với boss, kéo `dur` lên 2,6 s để death_2 hiện đủ khoảng 0,4 s trước khi bắt đầu mờ; (b) giảm co Y từ 0,75 xuống **0,92** để không méo silhouette. Tan thành tro là đúng tinh thần CLAUDE.md, nhưng co 25% làm sư tử bẹp hẳn.
- **Hurtbox boss:** collider tự tính từ khung idle (`bodyW 0.6`, `bodyH 0.85`) ra khoảng 1,8 × 2,67, quá cao vì khung idle tính cả cột trên vai (đỉnh 2,86). Đề xuất đặt cứng **size (1,40; 2,30), offset (+0,10 × Facing; 1,15)**.

### 2.3 Hai giai đoạn

| | Giai đoạn 1 (máu > 50%) | Giai đoạn 2 (máu ≤ 50%) |
|---|---|---|
| Vào giai đoạn | – | roar (bất tử 1,5 s, đẩy người chơi) |
| Nhịp | `anim.speed = 1` | `anim.speed = 1.15` và mọi thời gian code chia 1,15. T ngắn nhất: claw 0,435 s, sweep 0,48, slam 0,61, charge 0,52, quake 0,65, blast 0,74. Đều ≥ 0,4. |
| Nghỉ giữa 2 chiêu | 0,7–1,1 s (idle) | 0,45–0,8 s |
| Tốc độ | đi 1,6; lao 9; sóng 8 | đi 1,85; lao 10,5; sóng 9 |
| Chiêu thêm | – | **claw đôi:** sau R1 0,15 s, T2 0,43 (walk), A2 0,10, R 0,40. **slam + sóng:** A tạo thêm 2 sóng ngắn (0,7×0,5, tốc độ 7, chạy 4 đv). **quake đôi:** mỗi bên 2 sóng cách nhau 0,35 s (nhịp nhảy-nhảy). **sweep → charge:** sau R của sweep, T của charge chỉ 0,45. |
| Defend hồi | 6 s | 4,5 s |
| Tint nền | trắng | (1; 0,88; 0,88), chỉ là màu nhân lúc chạy, không đổi asset |

Thời gian A **không đổi theo giai đoạn** ngoài hệ số 1,15 của anim.speed: claw 0,104 s, vẫn lọt trọn trong cửa sổ phản đòn 0,22 s.

### 2.4 Chọn chiêu (gợi ý cho Think)

Khoảng cách ngang d tới người chơi. `onLedge` là chân người chơi cao hơn `groundY + 0.9`.

| Điều kiện | Trọng số chiêu |
|---|---|
| d ≤ 2,2 | claw 40, sweep 30, slam 20, blast 10 |
| d ≤ 1,9 và `onLedge` | slam 70, claw 30 (chống núp gờ) |
| 2,2 < d ≤ 3,5 | blast 35, charge 25, quake 20, đi tới rồi sweep 20 |
| d > 3,5 | charge 40, quake 35, đi tới 25 |
| `onLedge` ở gờ cao > 2,5 s | slam khi đi tới dưới gờ; blast nếu d ≤ 3,5 |

Hồi chiêu riêng: claw 1,2 s; sweep 2,0; slam 3,5; charge 5,0; quake 6,0; blast 6,0. Không dùng một chiêu quá 2 lần liền. Trận đầu nên bắt đầu bằng quake (dạy người chơi gờ đất có tác dụng), sau đó mới random.

### 2.5 Hit-stop và khựng

- Boss dùng `GameFeel.Delta` cho đồng hồ chiêu, tween và sóng, nên hit-stop 0,09/0,14/0,2 s đóng băng mọi thứ, kể cả T. Đây là hành vi đúng: báo trước không bị "ăn" mất khi người chơi chém trúng.
- Khi boss đánh trúng người chơi: hit-stop 0,06 s (claw, sweep, nhịp tia), 0,10 s (slam, charge, quake tại chỗ). Sóng đất: 0,06.
- Phản đòn thành công: hit-stop 0,14 (đòn mạnh), khựng 0,6 s như luật, nhát phản 150% Kiếm dày. Sau khựng, boss nghỉ thêm 0,3 s mới được ra chiêu để người chơi kịp ăn đòn.

### 2.6 Vật lý với gờ (chuyển QA)

- Gờ là khối đặc one-way, `surfaceArc 170`, cùng layer Default với tường. Boss đi ngang sẽ xuyên qua thân gờ vì tiếp xúc ngang nằm ngoài cung 170°. Cần QA kiểm tra boss **không bị đẩy lên mặt gờ** khi collider 1,4 rộng chồng vào gờ trong lúc lao 9 đv/s. Nếu có lỗi: đặt gờ vào layer riêng mà boss bỏ qua va chạm.
- Boss vẽ ở `sortingOrder 8`, cao hơn gờ (−10/−9), nên đi ngang qua gờ trông như đi phía trước. Đạt.
- Gờ 1,8 không lên được, xem mục 0 điểm 3.

## 3. Độ mượt khi chuyển khung

### 3.1 Đánh giá

Mỗi pha chỉ có 1 khung, nên chuỗi idle → T → A → R → idle gồm 3–4 lần đổi sprite tức thời. Số đo nhảy thân ở mỗi lần đổi:

| Chuyển | Tâm bờm nhảy | Đạo cụ | Đánh giá |
|---|---|---|---|
| idle → walk (T của claw) | +10 px | cột biến mất | giật vừa |
| walk → claw_slash | +36 px (0,41 đv) | – | nhảy tới theo hướng đánh, đọc như cú vồ. Chấp nhận nếu có nháy trắng |
| claw_slash → idle | −46 px | cột hiện lại | **giật mạnh nhất**, cần crossfade |
| idle → roar | −23 px | cột biến mất | giật vừa |
| roar → earthquake | +6 px | cột hiện ra, cắm đất | ổn, đúng khoảnh khắc va chạm |
| idle → defend | −2 px | cột chuyển sang đứng bên cạnh, khiên hiện ra | giật đạo cụ |
| defend → energy_blast | +23 px | cột biến mất | chấp nhận được (lao tới khi bắn) |
| energy_blast → idle trực tiếp | −21 px | tia tắt, cột hiện ra | **giật mạnh**, nên đi qua defend |
| idle ↔ walk khi di chuyển | +10 / −10 px | cột chớp liên tục | **lỗi hình ảnh** nếu dùng walk để đi, nên dùng idle |

Kết luận: không che thì nhìn giật ở pha R → idle và khi đi. Che theo 3.2 thì đạt mức "1 khung + tween" kiểu Blasphemous bản điện thoại. **Không chặn merge**, nhưng các quy tắc 3.2 là bắt buộc khi viết AI.

### 3.2 Cách che (bắt buộc)

1. **T → A: nháy trắng 1 nhịp 0,05 s** cùng `Punch`. Khoảnh khắc ra đòn trắng xóa che được cột hoặc khiên hiện ra, đồng thời là tín hiệu "đòn đang tới" rõ trên điện thoại.
2. **R → idle và idle → T: crossfade 0,06–0,08 s** bằng 2 SpriteRenderer. Khung mới đặt bên dưới với alpha 1. Khung cũ đặt bên trên (sortingOrder + 1), alpha giảm 1 → 0. Làm theo kiểu này không bị "thủng" alpha ở giữa như khi mờ chéo cả hai. Renderer phụ là con của `visual`, nên dùng chung scale, xoay và lật.
3. **Giữ khung tối thiểu 0,10 s** trước khi đổi tiếp (ngoại trừ nháy trắng). Tránh trường hợp T bị cắt ngắn (ví dụ do phản đòn) khiến khung chỉ hiện 1–2 frame.
4. **Đổi khung khi tween đang ở đỉnh.** Ví dụ lấy đà ngả +6° rồi đổi sang A cùng lúc đặt đích −4° và rate 30. Chuyển động góc che bước nhảy vị trí.
5. **Di chuyển bằng khung idle** (mục 2.2), không dùng khung walk.
6. **energy_blast:** R đi qua defend trước khi về idle. Xem thêm 3.4.
7. Giới hạn tween để không làm vỡ pixel (lọc Point): squash và stretch tối đa ±12% và chỉ trong ≤ 0,15 s. Thở ≤ 1%. Xoay ≤ 8°, không giữ góc nghiêng lớn quá 0,7 s. Không phóng to vượt 1,12.

### 3.3 Làm sprite trắng (không tạo asset)

`Sprites/Default` chỉ nhân màu, không làm sáng lên trắng được. Dự án dùng Built-in pipeline (không có URP trong `Packages/manifest.json`). Có hai cách:

- **Đề xuất:** viết shader code `Assets/_Game/Shaders/SpriteFlash.shader` (bản sao `Sprites/Default` cộng thêm `_FlashColor` và `_FlashAmount`, fragment `c.rgb = lerp(c.rgb, _FlashColor.rgb, _FlashAmount) * c.a`). Đặt giá trị bằng `MaterialPropertyBlock` để không sinh material mới cho mỗi quái. Tạo một material dùng chung trong `Resources/`, để shader không bị loại khỏi bản build Android (`Shader.Find` không đảm bảo giữ lại). Đây là code shader, không phải asset hình.
- **Dự phòng, không cần shader mới:** SpriteRenderer con dùng material với shader `GUI/Text Shader` và màu trắng. Shader này lấy alpha của texture làm hình bóng đặc một màu. Phải thêm shader vào *Always Included Shaders* (`GraphicsSettings`).
- Dùng cho: nháy trắng T → A (0,05 s, amount 0,85), lúc vào khựng, lúc bắt đầu roar, và có thể thay tint đỏ trúng đòn bằng trắng 0,06 s (cảm giác Blasphemous hơn). Tint cam báo trước đang có thì giữ.

### 3.4 Đuôi tia energy_blast bị cắt phẳng

- Ảnh gốc cắt tia ở x = 1374 (mép sheet), nên trong game đuôi tia là một vạch dọc thẳng (y 0,70–1,73 đv), nhìn thấy rõ trên `sheet.png`.
- Cách che bằng code, chọn một:
  - (a) Trong `SpriteFlash.shader` thêm `_FadeRightUV`: alpha giảm dần ở 8% bề ngang cuối khung, chỉ bật khi đang hiện energy_blast. Chỉ đổi alpha lúc vẽ, không đổi file.
  - (b) Đặt khung VFX-BLAST của `MarbasComponent.png` (có đuôi tự nhiên, cụm x 1113, y 541, 191×112) nối ở đầu tia, sau khi đã cắt bằng manifest `marbas_vfx`.
- Không chặn. Hitbox đã giới hạn trong phần có hình.

## 4. Đề xuất sửa manifest (chỉ đề xuất, chưa áp)

### 4.1 `tools/manifests/marbas.json`: đồng bộ clip với đặc tả (sự kiện bật/tắt hitbox theo khung)

`SpriteAnimator` phát sự kiện khi bắt đầu một khung, nên nhân đôi khung A/R để có mốc tắt hitbox. Rect, pivot và mask giữ nguyên. Không cắt lại PNG, chỉ sinh lại `frames.json` và clip.

```diff
   "clips": [
     { "name": "idle", "loop": true, "frames": ["idle"], "durations": [1.0] },
-    { "name": "walk", "loop": true, "frames": ["walk"], "durations": [0.5] },
+    { "name": "walk", "loop": true, "frames": ["idle"], "durations": [0.5],
+      "note": "đi bằng khung idle (giữ cột); khung walk chỉ dùng làm báo trước của claw" },
     { "name": "roar", "loop": false, "frames": ["roar"], "durations": [0.9] },
-    { "name": "pillar_slam", "loop": false, "frames": ["idle", "pillar_slam"], "durations": [0.45, 0.5] },
+    { "name": "pillar_slam", "loop": false, "frames": ["idle", "pillar_slam", "pillar_slam"], "durations": [0.70, 0.10, 0.65],
+      "events": [ { "frame": 1, "name": "hitbox_on" }, { "frame": 2, "name": "hitbox_off" } ] },
-    { "name": "pillar_sweep", "loop": false, "frames": ["idle", "pillar_sweep"], "durations": [0.4, 0.45] },
+    { "name": "pillar_sweep", "loop": false, "frames": ["idle", "pillar_sweep", "pillar_sweep"], "durations": [0.55, 0.14, 0.50],
+      "events": [ { "frame": 1, "name": "hitbox_on" }, { "frame": 2, "name": "hitbox_off" } ] },
-    { "name": "claw_slash", "loop": false, "frames": ["walk", "claw_slash"], "durations": [0.3, 0.35] },
+    { "name": "claw_slash", "loop": false, "frames": ["walk", "claw_slash", "claw_slash"], "durations": [0.50, 0.12, 0.45],
+      "events": [ { "frame": 1, "name": "hitbox_on" }, { "frame": 2, "name": "hitbox_off" } ] },
     { "name": "shield_charge", "loop": true, "frames": ["shield_charge"], "durations": [0.5] },
-    { "name": "earthquake", "loop": false, "frames": ["roar", "earthquake"], "durations": [0.5, 0.7] },
+    { "name": "earthquake", "loop": false, "frames": ["roar", "earthquake", "earthquake"], "durations": [0.75, 0.10, 0.80],
+      "events": [ { "frame": 1, "name": "hitbox_on" }, { "frame": 1, "name": "spawn_wave" }, { "frame": 2, "name": "hitbox_off" } ] },
-    { "name": "energy_blast", "loop": false, "frames": ["defend", "energy_blast"], "durations": [0.6, 0.9] },
+    { "name": "energy_blast", "loop": false, "frames": ["defend", "energy_blast", "defend"], "durations": [0.85, 0.75, 0.25],
+      "events": [ { "frame": 1, "name": "beam_on" }, { "frame": 2, "name": "beam_off" } ],
+      "note": "R phải rời khung energy_blast vì tia in sẵn trong khung" },
     { "name": "defend", "loop": true, "frames": ["defend"], "durations": [0.5] },
     { "name": "hurt", "loop": false, "frames": ["hurt"], "durations": [0.25] },
+    { "name": "stagger", "loop": false, "frames": ["hurt"], "durations": [0.6] },
     { "name": "death", "loop": false, "frames": ["death_1", "death_2"], "durations": [0.5, 1.2] }
   ]
```

Ghi chú:
- Hitbox claw và sweep bật trễ 0,02 s sau `hitbox_on` (để nháy trắng hiện trước). Phần này code tự lo, không cần thêm khung.
- Tia energy_blast bật ở A + 0,05 và tắt ở A + 0,70. Code đếm từ `beam_on`, còn `beam_off` là lưới an toàn.
- Cần kiểm tra `slice.py` / `DerivedArtImporter` chấp nhận một tên khung lặp lại trong `frames` và nhiều sự kiện cùng một khung. Nếu không, tách thành mốc bằng code.
- Tùy chọn (mục 1.3): `"ppu": 88` → `72`.

### 4.2 Manifest mới `tools/manifests/marbas_vfx.json` (tùy chọn, cho sóng đất và đuôi tia)

`MarbasComponent.png` (1318×736) **đã có nền trong suốt (RGBA)**. Các cụm VFX đo bằng `cc.py` (x, y, w, h trên ảnh gốc):

| VFX | Cụm | Ghi chú |
|---|---|---|
| ROAR (sóng âm) | (706,570,13,43), (715,558,21,65), (730,542,26,96) | 3 vòng, ghép rect (704, 540, 54, 100) |
| SLASH (vuốt đỏ) | (776,559,67,71), (795,549,117,96) | rect (774, 547, 140, 100) |
| Cung quét vàng | (932,529,165,109) | nhãn "VFX-ROAR" chồng ở (963,531,31,15) và (997,533,51,14), cần `mask_out` hoặc lọc màu tối |
| BLAST | (1113,541,191,112) | nhãn chồng ở (1136,532,88,15) |
| DUST | (668,668,176,50), (761,635,225,91) | dùng cho sóng đất |
| Đá vụn | (1007,661,108,57), (1220,670,55,41) | rắc theo sóng đất |
| Tia trúng (BURST) | (1076,660,226,65) | có thể dùng khi boss trúng đòn chí mạng |

`slice.py` hiện đổi ảnh sang RGB (`img.convert("RGB")`), nên alpha gốc bị mất. Cần thêm tùy chọn `"background": {"mode": "alpha"}` để giữ alpha nguồn (chỉ là code công cụ, không đụng asset). Nhãn chữ trong sheet này là màu xám tối (35–63) nằm sát trên VFX, nên lọc bằng `mask_out` theo tọa độ ở trên. Đây là việc tiếp theo, **không chặn** AI boss.

## 5. Danh sách kiểm khi agent gameplay code xong (để review lần sau)

- [ ] Clip và mốc hitbox khớp bảng 2.2 (so `Time` lúc `hitbox_on` với lúc đổi sprite, lệch ≤ 1 frame).
- [ ] Nháy trắng T → A và crossfade R → idle hoạt động. Không có khung nào hiện < 0,1 s.
- [ ] Khi đi, cột không chớp (dùng khung idle).
- [ ] energy_blast: không còn tia trên màn hình sau `beam_off`. Đuôi tia đã được che.
- [ ] Phản đòn claw, sweep, charge làm boss khựng 0,6 s. Hitbox tắt ngay. Slam, quake, blast không phản được.
- [ ] Giai đoạn 2: T nhỏ nhất ≥ 0,4 s (đo thật, có tính hit-stop).
- [ ] Gờ: quake né được ở mọi gờ; charge và blast né được ở gờ cao (sau khi sửa độ cao nhảy hoặc gờ); slam đánh trúng người núp gờ trong 1,6 đv.
- [ ] Boss xuyên qua gờ không bị đẩy lên mặt gờ.
- [ ] Chết: death_2 hiện rõ trước khi mờ, không bẹp quá 8%.
