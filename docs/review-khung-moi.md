# Review khung cắt mới: MainChar bổ sung 19/12/2026

Người làm: Docs & Asset Indexer kiêm Animation & Asset Fidelity Reviewer. Ngày 19/12/2026.
Nguồn: 7 sheet mới trong `tham-khao/MainChar/` (chỉ đọc, không sửa). Kiểm kê chi tiết ở `kiem-ke-asset.md` mục 5.
Ảnh ghép kiểm tra (nền hồng, xám, đen, dấu xanh là pivot): `/tmp/claude-1000/s/164272282231/scratchpad/new/final_<entity>.png`. Ảnh phóng to từng vùng: `z_*.png`, `g_*.png` cùng thư mục.

## 0. Kết luận

| Entity | Manifest | Khung | PPU | Kết luận |
|---|---|---|---|---|
| hero_sword (Kiemday.png) | `tools/manifests/hero_sword.json` | 7 | 86 | **PASS kèm ghi chú** |
| hero_bow (cung.png) | `tools/manifests/hero_bow.json` | 6 | 58 | **PASS kèm ghi chú** |
| hero_cast (Hophap.png) | `tools/manifests/hero_cast.json` | 6 | 72 | **PASS kèm ghi chú** |
| hero_summon (Sachcam.png) | `tools/manifests/hero_summon.json` | 6 | 61 | **PASS kèm ghi chú** |
| hg_sword (Thanhkiemtrieuhoituhopahp.png) | `tools/manifests/hg_sword.json` | 6 | 72 (tạm) | **PASS kèm ghi chú** |
| hero_moves (CompleteMoveset.png) | `tools/manifests/hero_moves.json` | 14 | 55 | **PASS kèm ghi chú** |
| icons (Vukhi.png) | `tools/manifests/icons.json` | 31 | 100 | **PASS kèm ghi chú** |

Không entity nào bị BLOCK. Đầu ra nằm trong `unity/Assets/_Game/Art/Derived/{HeroSword, HeroBow, HeroCast, HeroSummon, HgSword, HeroMoves, Icons}`, mỗi thư mục có `<entity>.frames.json`.

## 1. Độ trung thực pixel

Kiểm tra độc lập (`fid.py` trong thư mục scratch): kích thước PNG bằng rect; alpha chỉ có 0 hoặc 255; mọi pixel alpha > 0 trùng RGB ảnh gốc. Thêm vào đó, `slice.py` vẫn tự kiểm tra như cũ.

| Entity | Đạt | Trượt |
|---|---|---|
| hero_sword | 7 | 0 |
| hero_bow | 6 | 0 |
| hero_cast | 6 | 0 |
| hero_summon | 6 | 0 |
| hg_sword | 6 | 0 |
| hero_moves | 14 | 0 |
| icons | 31 | 0 |

`Vukhi.png` thực ra **đục** (alpha 255 toàn ảnh), nên không cần chế độ nền "alpha". Tôi không thêm chế độ này.

## 2. Thay đổi `tools/slice.py` (chỉ thêm tùy chọn, hành vi cũ giữ nguyên)

Mọi tùy chọn mới chỉ đổi alpha, không đổi màu. Nếu manifest không dùng thì không có tác dụng.
- `frames[].background`: ghi đè tham số nền chung cho riêng một khung. Ví dụ `global_tol` khi mép ô bị VFX hoặc hình bên cạnh làm sai mô hình nền.
- `frames[].line_out: [[x0,y0,x1,y1,lum_keep(,"brighter")]]`: bỏ đường kẻ lưới chạy xuyên qua hình. Pixel tối hơn `lum_keep` thành trong suốt. Với `"brighter"`, chỉ bỏ pixel xám (độ bão hòa ≤ 32) sáng hơn pixel cách 3 px ở hai bên đường kẻ, nên viền tối của vật vẽ đè lên được giữ.
- `frames[].bg_pockets: [[x0,y0,x1,y1,tol,min_px]]`: túi nền kẹt kín (ví dụ giữa dây cung và thân). Chỉ áp dụng trong vùng chỉ định.
- `frames[].halo_glow`: ghi đè cấu hình vầng sáng hào quang cho riêng một khung, kèm `ring` (bbox vòng, tọa độ gốc) khi dò tự động bắt nhầm. Thêm `search_from` và `search_top`.
- `dark_speck_after_halo: {px, max_lum}`: sau bước halo, bỏ mẩu tối tách rời nhỏ hơn `px` pixel. Mẩu sáng (vòng, tia lấp lánh) giữ nguyên.

**Kiểm tra hồi quy:** chạy lại `main.json` và `marbas.json` bằng `slice.py` mới. 44/44 file (29 + 13 PNG và 2 frames.json) **trùng sha256 byte-by-byte** với bản trước khi sửa.

## 3. Từng entity

Pivot: đặt ở giữa hai bàn chân (theo pixel da), thấp hơn gót 2 px, giống Main. Khung đang bay thì đặt ở tâm bóng đổ. Dòng "lệch chân" đo vị trí bàn chân sau trên màn hình giữa các khung liên tiếp của clip.

### 3.1 hero_sword: PASS kèm ghi chú
- Rect lấy theo đường kẻ lưới đã quét (cột 179–181, 432–434, 751–753, 1078–1079, 939–941, 1314–1316; hàng 89–91, 332–333, 417–418, 652–654). Khung slam kéo lên y 409 để lấy đỉnh cánh vượt đường kẻ, đường kẻ bỏ bằng `line_out "brighter"`.
- Watermark ở ô spin: `mask_out [1219,606,1313,651]`, không chạm bóng hay bàn chân.
- Lệch chân: combo1 ready→slash_h 1 px, combo2 ready→slash_up 1 px (đạt ≤ 2 px). Ở combo3 (jump_prep_2→slam) và skill_spin, thế đứng rộng ra nên chân sau dịch 4–7 px trong khi tâm hai chân giữ nguyên. Đây là nét vẽ đổi thế, không phải lỗi pivot.
- Ghi chú: quanh vệt chém sáng có viền nâu sẫm (ánh sáng pha nền, giống Main attack). Nhìn thấy trên nền xám, gần như không thấy trên nền tối.
- Clip (giây):

| Clip | Khung | Thời lượng | Sự kiện (chỉ số khung) |
|---|---|---|---|
| combo1 | ready, slash_h, slash_h, ready | 0,15/0,12/0,18/0,30 = **0,75** | hitbox_on 1; hitbox_off, dodge_cancel 2; cancel_window 3 |
| combo2 | ready, slash_up, slash_up, ready | 0,10/0,12/0,20/0,33 = **0,75** | như trên |
| combo3 | jump_prep_2, slam, slam, ready | 0,18/0,10/0,20/0,27 = **0,75** | như trên; `hitstop` 0,14 (combo1, combo2 là 0,09) |
| skill_spin | jump_prep_2, spin ×3, ready | 0,15/0,08/0,32/0,15/0,20 | hitbox_on 1; hitbox_off, dodge_cancel 3; cancel_window 4 |
| jump_attack | jump_prep_1, jump_prep_2, slash_h ×2 | 0,08/0,08/0,10/0,16 | hitbox_on 2; hitbox_off, dodge_cancel, cancel_window 3 |

- `hitstop` là trường metadata thêm vào clip, code đọc để dừng Animator, không tính vào 0,75 giây.
- jump_attack ghép từ khung đứng đất nên vẫn dính bóng đổ in sẵn. Khi nhân vật ở trên không, bóng bay theo. Sheet không có đòn chém trên không thật.

### 3.2 hero_bow: PASS kèm ghi chú
- Cánh của piercing_shot lấn sang ô charging (x 727–747, y 327–373, vẽ đè lên đường kẻ dọc). piercing_shot lấy rect từ x 726, bỏ phần của charging và đường kẻ bằng `mask_out` bậc thang. charging bỏ cánh đó bằng `mask_out` bậc thang tương ứng. Kiểm tra phóng 4 lần: cánh nguyên, mép phải charging sạch.
- backstep_shot: bỏ mẩu tia sáng của piercing ở mép trái. Hào quang dùng `pad` 4, vì pad 9 ăn mất mảng cánh sau đầu.
- arrow_rain: rect cao 342 px (y 124–466) để lấy mưa tên. Đường kẻ y 290–291 bỏ bằng `line_out` (lum < 150). Lõi mũi tên giữ nguyên, nhưng quầng sáng quanh tên có một **khe trong suốt 2 px** ở chỗ đường kẻ cũ. Trên nền màn chơi tối gần như không thấy.
- Túi nền giữa dây cung và thân được bỏ bằng `bg_pockets` (tol 12, chỉ trong vùng quanh cung, không chạm cánh). Hào quang của charging và arrow_rain chỉ định bằng `ring`.
- Ghi chú: VFX charging có một quầng nâu sẫm lớn quanh vòng rune (VFX in sẵn), cắt thẳng ở mép phải vì ảnh gốc cắt sẵn ở đường kẻ ô. Mép cánh cung một số chỗ răng cưa nhẹ, do cánh gần màu nền.
- Lệch chân: các khung đứng (draw, quick_shot, charging, piercing_shot, arrow_rain) đặt pivot giữa hai chân. Chân sau dịch 4–10 px giữa draw và charging/piercing do thế đứng rộng ra. backstep_shot đang bay: pivot ở tâm bóng.
- Clip: draw 0,18; quick_shot lặp (draw 0,12 + quick_shot 0,18 = **0,3 giây/phát**: dodge_cancel 0, spawn_projectile và cancel_window 1); charge lặp (charging 0,2); piercing_shot (charging 0,08, piercing 0,22, draw 0,15: spawn_projectile 1; dodge_cancel, cancel_window 2); backstep_shot (draw 0,08, backstep 0,32: spawn_projectile, dodge_cancel 1; lùi bằng vật lý); arrow_rain (draw 0,15, arrow_rain 0,25 + 0,3: cast_release, spawn_projectile 1; cancel_window 2).

### 3.3 hero_cast (tư thế triệu hồi Hộ giá): PASS kèm ghi chú
- cast_6: watermark nằm ngoài hình, bỏ vùng đó bằng `mask_out`. Khói tím làm sai mô hình nền ở mép, nên dùng `global_tol` 10.
- Khung 3–5 nhân vật bay lên; bóng in sẵn tụt xuống dưới. Pivot y đặt theo bóng (mặt đất), x khóa theo tâm hào quang. Thân lệch ngang ≤ 3 px giữa các khung có thấy hào quang.
- Ghi chú: quả cầu khung 3 và khói khung 6 có quầng tím sẫm (VFX in sẵn), được giữ.
- Clip cast: 0,08/0,08/0,10/0,12/0,25/0,20; **cast_release ở khung 4** (lửa tím lớn, cầu sáng nhất), dodge_cancel và cancel_window ở khung 5. Thiết kế yêu cầu người chơi bất tử khi gọi gươm. Phần này code bật theo thời gian clip, không có tên sự kiện riêng trong danh sách.

### 3.4 hero_summon (Sách cấm): PASS kèm ghi chú
- Sạch, không chạm mẩu ô bên cạnh. Chữ rune, vòng phép, bóng quỷ được giữ trong khung.
- Từ khung 3, bàn chân trước bị vòng phép và quỷ che. Pivot = chân sau + 29 px (khoảng cách giữa hai chân ở khung 1). Chân sau lệch ≤ 1 px giữa khung 3 và 6. Khung 2→3 đổi thế (giơ tay → chỉ tay) nên nhảy 7 px.
- Quỷ ở khung 5–6 **vẽ chung với nhân vật**, không tách được. Đề xuất: tại `spawn_summon`, sinh quỷ thật ở cùng vị trí rồi cắt clip ngay, để không bị hai con quỷ chồng nhau.
- Clip summon: 0,12/0,18/0,12/0,12/0,15/0,30; cast_release ở khung 2 (vòng phép hiện), **spawn_summon** và cancel_window ở khung 5 (quỷ hiện hình đặc).

### 3.5 hg_sword (thanh gươm Hộ giá cắm từ trời): PASS kèm ghi chú
- **Cách hiểu khe nứt:** khe nứt nhỏ trong ô 1 là khung `rift` (cảnh báo). Khe nứt lớn phía trên (x 160–610) liền khối với chuôi gươm khung 2, nên tôi gộp vào khung `fall_1` (gươm trồi ra từ khe). `fall_1` có rect [155,120,418,413], bỏ ô 1, nhãn và đường kẻ bằng `mask_out`. Nếu tác giả muốn khe nứt lớn thuộc khung 1 thì phải tách, nhưng chuôi gươm vẽ đè lên khe nên không tách sạch được.
- Gươm, vệt sáng và khói vượt lên trên đường kẻ ô được lấy đủ (rect kéo lên tới y 110–230). Đường kẻ y 262–264 bỏ bằng `line_out "brighter"`, chừa cột chuôi gươm. Còn sót vệt sáng mờ 1–3 hàng trong các tia tím ở fall_1, fall_2, impact, trông như một vệt sáng ngang nhẹ. Mẩu khe nứt của fall_1 lấn sang fall_2 đã bỏ.
- **Bóng đổ: giữ.** Bóng elip tối ở khung 1–3 chính là dấu báo điểm rơi (telegraph). Ở khung 4–6, bóng nằm dưới đá vụn và lửa.
- Pivot ở điểm chạm đất: tâm bóng ở khung 1–3, mũi gươm cắm ở khung 4–6. Cả 6 khung cùng đường đất (y gốc ≈ 515).
- PPU 72 là tạm (gươm cao khoảng 4 đơn vị, khoảng 2,3 lần nhân vật). Chỉnh trong Unity.
- Clip plunge: rift 0,35 / fall_1 0,08 / fall_2 0,08 / impact 0,12 + 0,12 / smoke 0,15 + 0,15 / fire 0,2 + 0,25. Sự kiện: telegraph 0; impact và wave_1 ở 3; wave_2 ở 4; wave_3 ở 5; wave_4 ở 6; wave_5 ở 7. Năm đợt cách nhau khoảng 0,12–0,15 giây.

### 3.6 hero_moves (CompleteMoveset.png): PASS kèm ghi chú
- Cắt 14 khung: dash, air_dash, hurt_1–2, death_1–4, block_ready, parry, block_hold, drink, heal, recover.
- **idle, walk, run, jump: giữ bản `Main.png`** (nhân vật cao 238 px, nét hơn nhiều so với 121 px ở sheet này; cùng tư thế). Không cắt lại.
- air_dash và heal: đỉnh cánh và ngọn lửa vượt đường kẻ trên được lấy đủ, đường kẻ bỏ bằng `line_out`, mẩu bóng của khung hàng trên bị loại. Hào quang chỉ định bằng `ring`.
- block_hold: bỏ mẩu hoa văn viền khung ở đáy (x 672–706, y 735–742), bóng nguyên vẹn.
- recover: watermark chạm đỉnh cánh phải. `mask_out` bậc thang bỏ ngôi sao, nhưng **còn khoảng 6 px xám của ngôi sao dính ở mũi cánh** (x 1226–1229, y 636–641), và mép cánh bị cắt thẳng khoảng 1 px ở y 665–700. Có thể bỏ qua, hoặc nhờ tác giả xuất lại khung này không có watermark.
- Lệch chân: block_ready, parry, block_hold, drink, recover lệch ≤ 1 px. hurt, death và heal có thế đứng khác nhau; pivot theo tâm hai chân hoặc tâm thân lúc nằm.
- Clip: dash (0,15 + 0,1; cancel_window 1), air_dash (như dash), hurt (0,08 + 0,17; dodge_cancel 1), death (hurt_1 + death_1..4: 0,1/0,15/0,15/0,2/0,6), block_ready 0,08, **parry** (parry ×2: 0,22 + 0,13; sự kiện `parry_window` ở khung 0 kèm `duration` 0,22; cancel_window 1), block_hold lặp 0,2, **heal** (drink 0,3, heal 0,25, recover 0,15; `heal_apply` ở khung 1, cancel_window 2). Thời lượng uống tới lúc hồi máu là 0,3–0,55 giây, khớp đề xuất 0,55 giây.

### 3.7 icons (Vukhi.png): PASS kèm ghi chú
- 31 icon: kiemday_1..5, kiemom_1..5, cung_1..5, cau_1..5, ao_1..5, giay_1..5, sach. Nhãn chữ (tiêu đề, tên hàng, tên bậc, "Áo Giáp", "Chân Giáp", "QUYỂN SÁCH CẤM") nằm ngoài rect. Dấu "+" giữa áo và giày bị loại.
- giay_5: watermark nằm sát mép trái chiếc giày, bỏ bằng `mask_out [1222,608,1254,640]`, giày nguyên vẹn.
- Mẩu quầng sáng của hàng trên lọt vào mép trên ao_3, ao_4, giay_3, giay_4, cau_5 được bỏ bằng `mask_out` hẹp.
- Ghi chú: quầng sáng bậc 4–5 phủ kín vùng giữa các icon, nên bị **cắt thẳng theo cạnh rect** (rõ nhất ở cau_5, cung_5, kiemday_5, ao_5). Hiển thị trong ô UI có khung thì không sao. Hào quang của ao_5 và quầng cầu bậc 5 chạm nhau; phần quầng cầu đã bỏ.

## 4. Việc cần tác giả quyết

1. Khe nứt lớn của thanh gươm thuộc khung 2 (cách đang làm) hay khung 1.
2. PPU của thanh gươm Hộ giá (độ to so với nhân vật).
3. Khung recover có dính 6 px watermark: chấp nhận, hay xuất lại ảnh.
4. Tên bậc trong `Vukhi.png` khác thiết kế: dùng tên thiết kế trong file dịch (đề xuất).
