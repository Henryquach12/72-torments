# Review khung cắt: Hero (Main.png) và Marbas

Người review: Animation & Asset Fidelity Reviewer. Ngày 19/12/2026.
Đầu vào: `tools/slice.py`, `tools/manifests/main.json`, `tools/manifests/marbas.json`, khung đã cắt trong `unity/Assets/_Game/Art/Derived/Hero` và `.../Marbas`.
Không sửa `tham-khao/`, không sửa PNG đã cắt, không sửa manifest. Mọi script kiểm tra, ảnh ghép và manifest đề xuất nằm trong `/tmp/claude-1000/s/164272282231/scratchpad/rv/`.

## 0. Kết luận

| Thực thể | Kết luận | Lý do chính |
|---|---|---|
| Hero | **PASS kèm sửa (bắt buộc trước khi merge)** | Pixel trung thực 29/29. Nhưng mép trên vòng hào quang ở idle bị cắt mất 2 hàng; nền tối quanh hào quang còn sót ở cả 29 khung; hàng attack bị cắt chân và còn sót mảng nền giữa hai chân; idle trôi ngang 7 px rồi giật về đầu vòng lặp; chân trong attack trượt 12 px; hitbox bật trước khi kiếm vung. |
| Marbas | **PASS kèm sửa (nhẹ)** | Pixel trung thực 13/13. Một số khung còn dính mẩu của khung bên cạnh hoặc bị cụt mép; `mask_out` ăn mất bờm ở 4 khung; clip walk làm cây cột chớp hiện/mất. |

Cả hai sửa được chỉ bằng manifest (rect, mask_out, pivotPx, clips). Riêng vầng sáng quanh hào quang của Hero cần thêm một tùy chọn nhỏ vào `slice.py` (mục 2.1). Không cần vẽ lại pixel nào.

## 1. Kiểm tra độ trung thực pixel

Script: `/tmp/claude-1000/s/164272282231/scratchpad/rv/fid.py` (chỉ dùng PIL). Với mỗi khung, script kiểm tra:
- kích thước PNG bằng `rect` (w, h), và rect nằm trong ảnh gốc;
- mọi pixel có alpha > 0 trùng RGB với pixel ảnh gốc tại `(rect.x + x, rect.y + y)` (có tính cả `flipX`);
- alpha chỉ có hai giá trị 0 và 255 (không pha trộn, không đổi màu).

| Thực thể | Đạt | Trượt | Ghi chú |
|---|---|---|---|
| Hero | 29 | 0 | rgb_mismatch = 0 ở mọi khung, alpha chỉ {0, 255} |
| Marbas | 13 | 0 | như trên |

Kích thước PNG luôn bằng rect, nên không có pixel nào lấy từ ngoài rect. Tuy nhiên, **trong** rect vẫn có thể có pixel của khung kế bên (mục 2.2). Lượt cắt thử với manifest đề xuất (mục 5) cũng đạt 29/29 và 13/13 (`fid2.py`).

## 2. Chất lượng mặt nạ (ghép lên nền hồng và nền xám, phóng 2x)

Ảnh ghép nằm trong `/tmp/claude-1000/s/164272282231/scratchpad/rv/` với tên `hero_<khung>.png`, `marbas_<khung>.png` và các tờ tổng `S_*.png`, `M1-3.png`.

### 2.1 Hero

1. **Mép trên vòng hào quang bị cắt** ở idle_1 đến idle_6. Vòng sáng trong ảnh gốc bắt đầu ở y = 137. Rect hiện tại bắt đầu ở y = 139 (lưới 133 cộng inset 6), nên mất 2 hàng trên cùng của vòng. Phía trên không có đường kẻ lưới, nên an toàn khi kéo rect lên y = 129.
2. **Đĩa nền tối quanh hào quang (sót nền), có ở cả 29 khung.** Ảnh gốc có một vầng sáng ấm mờ quanh vòng hào quang, pha lẫn với nền. Mô hình nền nội suy từ mép không nhận ra vùng này là nền, nên quanh vòng còn một đĩa nâu sẫm khoảng 70×40 px, kèm vài đốm sẫm hai bên tóc (idle_1, vùng x 140–215, y 0–45). Trên nền màn chơi, chỗ này sẽ hiện thành một "bánh" tối quanh đầu.
   - Tăng `model_tol` hoặc `hole_tol` không chữa được. Tôi đã thử A (10/9) và B (14/12): lông cánh sẫm bị ăn thủng rất nặng (ảnh `c1.png`), vì màu cánh gần màu nền.
   - **Cách sửa đã thử và đạt:** trong một hình elip quanh vòng hào quang, chỉ giữ pixel sáng (độ sáng ≥ 150), pixel bão hòa (độ bão hòa > 40, tức tóc và da) và nét viền tối (độ sáng < 40) nằm dưới vòng. Bản thử: `glow.py`, kết quả trong `exp/G/` và ảnh `c2.png`. Vòng hào quang sắc nét, tóc nguyên vẹn, mỗi khung bỏ khoảng 1.200–2.100 px nền. Cách này chỉ đổi alpha, không đổi màu.
   - Đề xuất thêm vào `slice.py` một tùy chọn `halo_glow` (tham số đã ghi trong `main.proposed.json`). Phần dò vòng phải lấy **cụm sáng liền khối rộng ≤ 70 px gần đỉnh đầu**. Ở attack_2 và attack_3, bản thử bắt nhầm lưỡi kiếm sáng thành vòng (bbox rộng 160 px).
3. **Hàng attack bị cắt chân và còn mảng nền giữa hai chân** (attack_1 đến attack_5). Rect kết thúc ở y = 1422, trong khi bàn chân xuống tới khoảng 1424 và bóng đổ tới khoảng 1434. Vì bóng bị cắt, vùng nền xám giữa hai chân và cánh thành một túi kín, flood fill không vào được (`z_a1feet.png`: mảng xám sẫm giữa hai đùi, có lốm đốm hồng ở mép).
   - Kéo rect xuống h = 248 (tới y = 1440, còn cách đường viền trang trí ở y ≈ 1468) và **giữ nguyên tham số nền** là sạch hết túi nền, đủ chân và bóng, cánh nguyên vẹn (`c4.png`, cột T5).
4. **Viền nâu sẫm quanh ánh kiếm** (attack_2 đến attack_5, mép vệt chém và tia sáng). Đây là ánh sáng pha nền trong ảnh gốc. Mức độ nhẹ, trên nền màn chơi tối gần như không thấy. Chỉ theo dõi, không chặn.
5. Không thấy chữ nhãn, watermark (cột 6 hàng attack đã bỏ) hay mẩu của ô bên cạnh: mép trái và phải không chạm pixel nào ở cả 29 khung.
6. Lông cánh sẫm và mép tóc: ở bộ tham số hiện tại không thấy bị ăn mất. Mép răng cưa là nét vẽ gốc.
7. Bóng đổ in sẵn được giữ ở các khung đứng đất. Ở jump_3 và jump_4, bóng tách rời đã được bỏ đúng. jump_2 và jump_5 (đang lơ lửng) vẫn dính bóng, nên khi vật lý nâng nhân vật lên thì bóng cũng nâng theo. Lỗi nhỏ, có thể xử lý sau.

### 2.2 Marbas

| Khung | Lỗi | Vùng (tọa độ ảnh gốc) | Sửa |
|---|---|---|---|
| roar | Dính mẩu bụi của pillar_slam ở mép phải | x 788–795, y 183–260 | thêm `mask_out [788,150,795,276]` |
| pillar_slam | Đám bụi bên trái bị cụt; mép phải dính mẩu vệt sáng vàng của pillar_sweep (rect hai khung chồng nhau 6 px) | bụi bắt đầu ở x ≈ 788, rect hiện bắt đầu ở 798; vệt vàng x 1074–1080, y 99–125 | rect `[786,0,288,279]`, thêm `mask_out [786,40,789,120]` (đầu sóng âm của roar) |
| energy_blast | Đỉnh bờm bị cụt 4 hàng | bờm bắt đầu ở y = 332, rect bắt đầu ở 336 | rect `[951,330,423,195]` (chữ "Bắn luồng" kết thúc ở y = 328, không lọt vào) |
| energy_blast | Tia lửa chạm mép phải | x 1374 = mép ảnh gốc | Không sửa được, ảnh gốc cắt sẵn. Khi bắn, cho hitbox hoặc VFX kéo dài bằng code. |
| claw_slash | `mask_out` ăn 71 px bờm | x 142–159, y 322–332 | `mask_out [[15,285,152,308],[15,308,84,329]]` |
| shield_charge | `mask_out` ăn 311 px bờm | x 468–514, y 322–332 | `mask_out [[336,285,513,308],[336,308,434,331]]` |
| earthquake | `mask_out` ăn 129 px bờm | x 736–759, y 320–332 | `mask_out [[612,285,757,308],[612,308,688,331]]` |
| hurt | `mask_out` ăn 4 px | x 380–383, y 582 | `mask_out [[276,534,380,578]]` |

Các khung còn lại (idle, walk, pillar_sweep, defend, death_1, death_2) sạch: không sót nền, không sót chữ. death_3 đã bỏ đúng vì dính watermark. Lượt cắt thử với các sửa trên cho kết quả sạch (`mb_fixed.png`), mép trái, phải và trên không còn chạm pixel nào (trừ tia lửa của energy_blast ở mép ảnh gốc).

## 3. Pivot và đường chân

Cách đo (`piv.py`, `align.py`):
- Đường chân là hàng thấp nhất có pixel cơ thể (bão hòa, không quá tối), không tính bóng.
- Độ trôi ngang đo bằng cách khớp mặt nạ da và vải ở dải thân giữa các khung (IoU 0,85–0,9 ở idle và walk, nên số đo tin được), quy về tọa độ màn hình theo pivot.

| Clip (Hero) | Đường chân (dy so với pivot) | Trôi ngang hiện tại | Đánh giá | Sau khi sửa pivot |
|---|---|---|---|---|
| idle (lặp) | −1 ở cả 6 khung | 0, −1, −2, −5, −5, −7 px: thân trôi dần sang trái rồi **giật 7 px** khi quay về idle_1 | **> 3 px, chặn** | 0 px |
| walk (lặp) | −1 (walk_5 là −4 do nhấc chân, bình thường) | 0, −1, 0, −1, −4, −4 | **> 3 px** | ≤ 1 px |
| run (lặp) | −6/−7, ổn định (dáng chạy nổi hơn bóng, đúng nét vẽ) | run_1 lệch +5 so với 5 khung còn lại | **> 3 px** | ≤ 2 px |
| jump | các khung bay lên cao −18 đến −22 (đúng ý đồ); land −2 | đổi dáng mạnh, không so được bằng IoU; cặp apex (3, 4) ổn định | Đạt | không đổi |
| attack | rect cắt cụt nên đường chân nằm đúng mép khung | Bàn chân (đáng lẽ đứng yên) trượt 0, +2, +1, −7, −12 px; clip kết thúc bằng attack_1 nên **giật ngược 12 px** | **> 3 px, chặn** | ≤ 1 px |

Chuyển clip: idle→jump_1, jump_6→idle và idle→walk lệch chân ≤ 3 px, đạt. Riêng idle→attack và idle→run có thế đứng khác hẳn nhau nên không đo được bằng máy, cần xem lại trong Unity.
Theo chiều dọc, mọi hàng đều đặt pivot cao hơn đáy bóng 5 px, nên các clip đứng cùng một mặt đất.

**Marbas** (mỗi tư thế 1 khung): pivot tự động đều cao hơn đáy bóng 4 px, nên đường chân thống nhất. Theo chiều ngang, khi chuyển tư thế (khớp toàn hình, độ tin trung bình) thân nhảy như sau:
- walk→claw_slash: nhảy tới 28 px;
- roar→earthquake: nhảy tới 24 px;
- defend→energy_blast: nhảy tới 18 px;
- idle→defend: lùi 16 px.

Các bước nhảy tới đều theo hướng đánh nên đọc như cú lao người, chấp nhận được. Tùy chọn: khóa thân bằng pivot (claw_slash x = 123, earthquake x = 177.5, defend x = 109.5, energy_blast x = 106) rồi cho cú lao bằng tween ở mục 4. Việc này để xem trong Unity rồi quyết.

## 4. Nhịp hoạt ảnh

### 4.1 Hero attack (luật: 0,75 giây mỗi đòn Kiếm dày)

- Hiện tại: tổng 0,1 + 0,1 + 0,08 + 0,08 + 0,17 + 0,22 = **0,75 giây, khớp luật**.
- Sự kiện hiện tại: `hitbox_on` ở frame 2 (attack_3, t = 0,20 giây), `hitbox_off` và `cancel_window` ở frame 4 (t = 0,36 giây).
- **Lỗi:** attack_3 vẫn là tư thế giơ kiếm sau đầu, vệt chém chỉ xuất hiện ở attack_4. Vì vậy hitbox bật trước khi kiếm vung, người chơi sẽ thấy trúng đòn "ma".
- Đề xuất, không thêm khung:

| Pha | Khung | Thời lượng | Sự kiện |
|---|---|---|---|
| Lấy đà | attack_1, attack_2, attack_3 | 0,09 / 0,09 / 0,07 | – |
| Ra đòn | attack_4 (vệt chém) | 0,10 | `hitbox_on` ở frame 3 (t = 0,25 giây) |
| Theo đà | attack_5 (đâm, tia sáng) | 0,14 | `hitbox_off` và `dodge_cancel` ở frame 4 (t = 0,35 giây) |
| Hồi | attack_1 | 0,26 | `cancel_window` ở frame 5 (t = 0,49 giây), cho nối đòn hoặc đổi vũ khí |

Tổng vẫn 0,75 giây. Hit-stop 0,09 giây (0,2 giây khi chí mạng) dừng cả Animator, không tính vào 0,75. Nếu sau này cần đòn thứ 3 khác biệt, có thể tách attack_5 thành đòn đâm riêng.

Các clip khác: idle 0,84 giây/vòng, walk 0,6 giây, run 0,45 giây, nhịp vỗ cánh ở jump_apex 0,24 giây. Đều hợp lý.

### 4.2 Marbas: tween cho tư thế 1 khung (chỉ vị trí và tỉ lệ, không thêm khung)

Đơn vị: px của sprite (ppu 88). Dấu + là hướng Marbas đang nhìn. "Squash" là (scaleX, scaleY).

| Chiêu | Lấy đà (khung, thời gian, tween) | Ra đòn (hitbox) | Hồi |
|---|---|---|---|
| pillar_slam | idle 0,45 giây: y −6, x −8, squash (0,97; 1,04), ease-out, nháy đỏ báo trước bằng tint ở 0,3 giây | đổi sang pillar_slam: rơi y về 0 trong 0,05 giây, squash (1,08; 0,92) trong 0,06 giây, hitbox 0,10 giây, hit-stop 0,1 giây, rung màn hình | giữ pillar_slam 0,35 giây, scale về (1; 1) ease-in-out |
| pillar_sweep | idle 0,40 giây: x −10, squash (0,96; 1,03) | pillar_sweep: x +14 trong 0,08 giây, hitbox ngang 0,12 giây | 0,25 giây, x về 0 |
| claw_slash | walk 0,30 giây: ngồi thấp squash (1,03; 0,95), x −6 | claw_slash: x +20 trong 0,08 giây (nếu đã khóa pivot thân), hitbox 0,10 giây | 0,17 giây |
| earthquake | roar 0,50 giây: y −10, squash (0,96; 1,05) | earthquake: y về 0 trong 0,06 giây, squash (1,10; 0,90), sóng đất là hitbox chạy dọc mặt đất 0,15 giây, rung màn hình | 0,50 giây |
| energy_blast | defend 0,60 giây: x −6, nhịp phồng scale 1→1,03 ba lần (báo hiệu đang tụ lực) | energy_blast 0,9 giây: hitbox tia từ +0,05 đến +0,75 giây; giật lùi x −4 trong 0,1 giây, rồi rung ±1 px | 0,2 giây về idle |
| shield_charge | shield_charge 0,35 giây: x −8, squash (0,96; 1,04) | lao bằng vật lý, nhún y ±2 mỗi 0,12 giây, hitbox thân suốt lúc lao | phanh: x +4 rồi về 0 trong 0,15 giây |
| roar | – | scaleY 1→1,06 trong 0,2 giây, giữ 0,5 giây, rung nhẹ (tùy chọn hất lùi người chơi) | 0,2 giây |
| hurt | – | x −6 (ease-out), nháy trắng 0,06 giây, squash (1,03; 0,97) | 0,25 giây |
| walk | – | **chỉ dùng khung walk**, nhún y 0/−3 theo hình sin chu kỳ 0,44 giây | – |
| death | death_1 0,5 giây: y +2 | death_2 1,2 giây, sau đó mờ alpha và hạt tro (theo luật: quỷ chết tan thành tro) | – |

**Lỗi clip walk của Marbas:** clip hiện tại xen kẽ `walk` và `idle` mỗi 0,22 giây. Khung idle vác cột, khung walk không có cột, nên cây cột sẽ chớp hiện/mất liên tục. Sửa: clip walk chỉ còn khung `walk` (0,5 giây, lặp) và dùng tween nhún ở trên.

Ghi chú cho thiết kế: cây cột chỉ có ở idle, pillar_slam, pillar_sweep, earthquake, defend và death. Các tư thế còn lại không có cột. Khi chuyển giữa hai nhóm này, nên che bằng bụi hoặc nháy sáng (VFX bằng code), để cột không tự hiện ra hay biến mất.

## 5. Thay đổi manifest đề xuất (chính xác)

File đầy đủ, đã cắt thử và kiểm tra trung thực:
- `/tmp/claude-1000/s/164272282231/scratchpad/rv/main.proposed.json`
- `/tmp/claude-1000/s/164272282231/scratchpad/rv/marbas.proposed.json`

Kết quả cắt thử nằm trong `exp/P/` và `exp/MB/`.

### 5.1 main.json (Hero)

`slice.py` không cho đặt pivot riêng cho từng khung khi dùng `grid`, nên bỏ `grid` và thay bằng danh sách `frames` tường minh. `pivotPx` ghi theo kiểu "chưa cộng offset": `slice.py` sẽ tự cộng `pivot_y_offset = −5`. Tham số `background` giữ nguyên.

| Khung | rect | pivotPx |
|---|---|---|
| idle_1 … idle_6 | y = 129, h = 256 (x, w như lưới cũ) | x: 169.5, 168.5, 167.5, 164.5, 164.5, 162.5; y: 253 |
| walk_1 … walk_6 | như cũ `[*,397,*,254]` | x: 172, 172, 172, 172, 168, 168; y: 250 |
| run_1 … run_6 | như cũ `[*,663,*,252]` | x: 178.5, 173.5, 173.5, 173.5, 173.5, 173.5; y: 245 |
| jump_1 … jump_6 | như cũ `[*,927,*,253]` | x: 171; y: 247 |
| attack_1 … attack_5 | y = 1192, **h = 248** | x: 160.5, 162.5, 161.5, 153.5, 148.5; y: 243 |

Clip attack: `durations [0.09,0.09,0.07,0.10,0.14,0.26]`, `events [{3,hitbox_on},{4,hitbox_off},{4,dodge_cancel},{5,cancel_window}]`.

Thêm khóa `halo_glow` cho `slice.py` (cần lập trình, bản mẫu ở `glow.py`):

```json
"halo_glow": {"ring_min_channel":200, "ring_max_width":70, "pad":14, "keep_lum_ge":150, "keep_sat_gt":40, "keep_dark_lt":40, "below_ring_px":4}
```

### 5.2 marbas.json

```text
roar:          mask_out [[630,0,700,36],[788,150,795,276]]
pillar_slam:   rect [786,0,288,279]; mask_out [[905,0,1055,36],[786,40,789,120]]
energy_blast:  rect [951,330,423,195]
claw_slash:    mask_out [[15,285,152,308],[15,308,84,329]]
shield_charge: mask_out [[336,285,513,308],[336,308,434,331]]
earthquake:    mask_out [[612,285,757,308],[612,308,688,331]]
hurt:          mask_out [[276,534,380,578]]
clip walk:     frames ["walk"], durations [0.5]
```

Giữ nguyên tham số nền và pivot tự động.

## 6. Việc cần làm theo thứ tự

1. Gameplay agent áp dụng `marbas.proposed.json` và chạy lại `slice.py`, sau đó chạy `fid.py` để xác nhận 13/13.
2. Áp dụng `main.proposed.json`: rect, pivot và sự kiện attack. Phần này dùng được ngay, không cần `halo_glow`.
3. Lập trình `halo_glow` trong `slice.py` (phần dò vòng phải lấy cụm liền khối rộng ≤ 70 px), cắt lại Hero rồi gửi tôi duyệt lần hai bằng ảnh ghép hồng/xám.
4. Trong Unity: kiểm tra chuyển idle↔attack và idle↔run bằng mắt; cài tween Marbas theo mục 4.2.

## Lần 2 (sau khi áp dụng sửa)

Bản này kiểm tra: `main.json` và `marbas.json` mới (đúng bản đề xuất), `slice.py` có thêm `remove_halo_glow()`, PNG đã cắt lại, clip trong `Derived/*/Clips` do `DerivedArtImporter.BuildClips` sinh ra.
Ảnh ghép lần 2 nằm trong `/tmp/claude-1000/s/164272282231/scratchpad/rv/r2/` (`halos.png`, `h2.png`, `m2.png`, `hero_*.png`, `marbas_*.png`).

### 1. Script kiểm tra

- **fid.py:** Hero đạt 29/29, Marbas 13/13. Không có pixel sai RGB, alpha chỉ {0, 255}.
- **align.py (trôi ngang của thân):**

| Clip | Lần 1 | Lần 2 |
|---|---|---|
| idle | 7 px | 0 px |
| walk | 4 px | 1 px |
| run | 5 px | 2 px |
| attack, đo ở bàn chân | 12 px | ≤ 1 px |

  Ở attack, thân vẫn dịch 23 px, nhưng đó là cú lao người của nét vẽ trong khi chân đứng yên, đúng ý đồ. Jump đổi dáng mạnh nên không đo được bằng cách khớp, như lần 1.
- **piv.py:** trong mỗi hàng, pivot cao hơn đáy bóng 4–6 px. Đường chân ổn định: idle −1, walk −1, run −6/−7, attack −4/−5, land −2. Marbas: pivot cao hơn đáy bóng 4 px ở cả 13 khung.

### 2. Mặt nạ

- **Hào quang, cả 29 khung Hero:** vòng sáng nguyên vẹn, sắc nét, không còn đĩa nền tối (`halos.png`). Idle không còn mất mép trên vòng. Cách dò "cụm sáng dẹt" chọn đúng vòng ở attack_2 và attack_3, không bắt nhầm lưỡi kiếm. Tóc, cánh và lưỡi kiếm không bị ăn.
- **Mép khung:** không khung nào còn chạm mép trái, phải hay trên. Hàng attack đủ chân và bóng; túi nền giữa hai chân đã hết.
- Còn lại, không chặn: vài pixel tối lẻ sát mép tóc ở idle (nét viền gốc), và viền nâu nhạt quanh ánh kiếm (đã ghi ở mục 2.1, chỉ theo dõi).
- **Marbas:**
  - roar không còn dính bụi.
  - pillar_slam đủ đám bụi bên trái, hết vệt vàng.
  - energy_blast đủ đỉnh bờm. Tia lửa chạm mép phải là do ảnh gốc cắt sẵn, đã biết.
  - Các vùng `mask_out` giờ không xóa pixel lông hay giáp nào (0 px ở cả 8 khung có `mask_out`), và không còn sót chữ nhãn.

### 3. File .anim

- `hero_attack.anim`:
  - Khung đổi tại 0 / 0,09 / 0,18 / 0,25 / 0,35 / 0,49, tức attack_1 → attack_5 → attack_1. Đúng thứ tự (đã đối chiếu guid với file `.meta`).
  - Sự kiện `OnAnimEvent`: hitbox_on 0,25; hitbox_off 0,35; dodge_cancel 0,35; cancel_window 0,49. Đúng đề xuất.
  - Không lặp.
- `marbas_walk.anim`: chỉ một sprite `walk.png`, lặp, không có sự kiện. Đúng, cây cột không còn chớp.
- **Lỗi nhỏ, không chặn:** mọi clip có `m_StopTime` dài hơn tổng thời lượng đúng 1/60 giây (ví dụ attack 0,7667 thay vì 0,75; idle 0,8567 thay vì 0,84). Nguyên nhân: `BuildClips` thêm khóa cuối tại `t = tổng thời lượng`, và Unity tự cộng thêm một khung (1/frameRate) vào độ dài clip có đường cong sprite. Kết quả là khung cuối của mỗi clip dài hơn 17 ms; đòn kiếm thành 0,767 giây so với luật 0,75 giây.
  - Sửa trong `DerivedArtImporter.cs`: đặt khóa cuối tại `t - 1f / clip.frameRate` thay vì `t`. Khi đó độ dài clip bằng đúng tổng thời lượng.

### 4. Kết luận lần 2

| Thực thể | Kết luận |
|---|---|
| Hero | **PASS.** Mọi lỗi chặn của lần 1 đã sửa. Còn một việc nên làm nhưng không chặn: sửa lệch 1/60 giây trong `BuildClips`. |
| Marbas | **PASS.** |

Bước tiếp: sửa khóa cuối trong `BuildClips`, rồi kiểm tra bằng mắt trong Unity các chuyển idle↔attack và idle↔run, và cài tween Marbas theo mục 4.2.
