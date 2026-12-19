# Kiểm kê và cắt khung quỷ nhỏ (`tham-khao/smallDemon/`)

Người làm: Docs & Asset Indexer Agent. Ngày 19/12/2026.
Nguồn: 14 file trong `tham-khao/smallDemon/` (chỉ đọc, không sửa). Chỉ cắt khung và thêm alpha bằng `tools/slice.py`. Không vẽ lại, không tạo pixel mới.
Ảnh xem trước (nền hồng, dấu xanh là pivot): `C:/Users/haoqu/AppData/Local/Temp/claude/s/753401587368/scratchpad/mobs/<entity>_preview.png`.

## 0. Kết luận

| Entity | Manifest | Ảnh gốc | Khung | PPU | Cao (đơn vị) | Kết luận |
|---|---|---|---|---|---|---|
| mob_quy1 | `mob_quy1.json` (đã có) | Quy1.png | 23 | 115 | 1,15 (bò) | PASS, cắt lại khớp pixel bản cũ |
| mob_quy1_combat | `mob_quy1_combat.json` (mới) | Quy1Component.png | 5 | 165 | 1,15 | PASS kèm ghi chú |
| mob_quy2 | `mob_quy2.json` (đã có) | Quy2.png | 23 | 118 | 1,1 (bò) | PASS, cắt lại khớp pixel bản cũ |
| mob_quy3 | `mob_quy3.json` (mới) | Quy3.png | 26 | 85 | 1,9 | PASS |
| mob_quy3_combat | `mob_quy3_combat.json` (mới) | Quy3Component.png | 5 | 116 | 1,9 | PASS kèm ghi chú |
| mob_quy4 | `mob_quy4.json` (mới) | Quy4.png | 23 | 75 | 1,9 | PASS kèm ghi chú |
| mob_quy5 | `mob_quy5.json` (mới) | Quy5.png | 23 | 90 | 2,0 | PASS |
| mob_quy5_combat | `mob_quy5_combat.json` (mới) | Quy5Component.png | 21 | 85 | 2,0 | PASS kèm ghi chú |
| mob_quy6 | `mob_quy6.json` (mới) | Quy6.png | 24 | 62 | 1,8 | PASS kèm ghi chú |
| mob_quy7 | `mob_quy7.json` (mới) | Quy7.png | 12 | 78 | 2,0 | PASS kèm ghi chú |

Đầu ra: `unity/Assets/_Game/Art/Derived/MobQuy{1,1Combat,2,3,3Combat,4,5,5Combat,6,7}/`, mỗi thư mục có một `<entity>.frames.json`.

**Vì sao tách `_combat` thành entity riêng:** sheet Component vẽ cùng con quỷ nhưng ở **tỉ lệ khác** sheet chính (Quy1 to hơn 1,43 lần, Quy3 to hơn 1,37 lần, Quy5 nhỏ hơn 0,94 lần). `DerivedArtImporter` chỉ đọc một `frames.json` và một PPU cho mỗi thư mục, nên mỗi sheet là một entity với PPU riêng để hai bộ clip hiện cùng cỡ trên màn hình. Phía gameplay cần gộp hai `SpriteClipSet` (`mob_quyN` + `mob_quyN_combat`) cho một con quái.

PPU chọn để quái nhỏ cao khoảng 1,8–2,0 đơn vị (nhân vật chính 2,2). Quy1, Quy2 là quái bò sát đất nên chỉ cao khoảng 1,1 đơn vị. Tất cả PPU là đề xuất, chỉnh khi xem trong Unity.

## 1. Kiểm kê 14 file

Tất cả 1376x768, RGBA nhưng **alpha 255 toàn ảnh (nền đục)**. Watermark ngôi sao xám ở góc phải dưới, khoảng x 1215–1275, y 600–670.

| File | sha256 (12 ký tự) | Nền | Nội dung, nhãn in trên sheet | Watermark |
|---|---|---|---|---|
| Quy1.png | 8a3612f989aa | Đen xám phẳng, dấu góc ô | IDLE 6, WALK 6, JUMP 6, DASH 6 (quỷ người gầy bò) | Đè đầu khung DASH 6 (đã bỏ khung) |
| Quy1Component.png | fb62f886813c | Xám đen kẻ lưới | Mảnh rig (đầu x4, thân, tay, chân, cột sống, tóc) + 6 tư thế: Ready/Crouch, Claw Slash, Lunging Bite, Dark Fireball Cast, Hurt Pose, Defeat/Death | Đè thân Defeat/Death |
| Quy2.png | 498555e20e8b | Xám xanh phẳng, vạch đất | IDLE 6, WALK 6, JUMP 6, DASH 6 (quỷ tóc đỏ bò) | Đè DASH 6 |
| Quy2Component.png | 498555e20e8b | | **Trùng byte với Quy2.png** (không có Component thật) | |
| Quy3.png | ffe23677d3d8 | Ô xám xanh phẳng trên nền tối | IDLE 7, WALK 7, JUMP 7, DASH 7 (ô 4–5 hàng DASH gộp chung) (gargoyle có cánh) | Đè cánh DASH 7 (đã bỏ khung) |
| Quy3Component.png | 564a0dab7caf | Xám kẻ lưới tối | Mảnh rig (đầu, thân, cánh x4, tay, chân) + 6 tư thế: Idle/Ready, Claw Slash, Lunge Bite, Magic Charge, Dark Fireball Cast, Hurt/Defeat | Đè hông/cánh Hurt/Defeat |
| Quy4.png | ed2fc5e610f6 | Xám xanh kẻ lưới tối | **Không có idle/walk.** Mảnh rig + CLAW SLASH 6, LUNGING BITE/STRIKE 6, DARK FIREBALL CAST 5 (khung 4 là cầu lửa rời), HURT & DEFEAT 6 (quỷ sọ dê cánh dơi) | Trên đống tro khung cuối, không chạm hình |
| Quy4Component.png | ed2fc5e610f6 | | **Trùng byte với Quy4.png** | |
| Quy5.png | 27f9646774ad | Đen xám phẳng | IDLE 6, WALK 6, JUMP 6, DASH 6 (kỳ lân đội vương miện, đeo kèn) | Đè kèn DASH 6 (đã bỏ khung) |
| Quy5Component.png | c871779c1361 | Đen kẻ lưới xanh, ô có viền | Mảnh rig (đầu, thân, tay, chân, đuôi, kèn) + CLAW SLASH 6, LUNGING BITE/STRIKE 5, DARK FIREBALL CAST 5 (khung 4 là cầu lửa rời), HURT & DEFEAT 5 | Phía trên đống tro, không chạm hình |
| Quy6.png | c374195c4a8b | Xanh đá phẳng, ô viền sáng | **Không có idle/walk.** Mảnh rig + CLAW SLASH 6, LUNGING BITE/STRIKE 6, DARK FIREBALL CAST 6, HURT & DEFEAT 6 (quỷ sừng trắng xương) | Chạm mép làn khói khung 5 |
| Quy6Component.png | c374195c4a8b | | **Trùng byte với Quy6.png** | |
| Quy7.png | f034bffb7e57 | Đen tím phẳng, ô viền xám, số 1–3 góc ô | **Không có idle/walk.** Mảnh rig (sọ sừng, thân, tay x4, trượng mắt, roi gai, chân, đuôi) + CLAW SLASH 3, LUNGING STRIKE 3, DARK FIREBALL CAST 3, HURT & DEFEAT 3 (quỷ bốn tay, trượng và roi) | Chạm đỉnh khói khung cuối |
| Quy7Component.png | f034bffb7e57 | | **Trùng byte với Quy7.png** | |

**Component sheet là gì:** với Quy1, Quy3, Quy5 là sheet thật khác (mảnh rig rời + tư thế chiến đấu, cỡ khác sheet chính). Với Quy2, Quy4, Quy6, Quy7 là bản sao byte. Quy4, Quy6, Quy7 chỉ có đúng một sheet (chiến đấu + mảnh rig), không có idle, walk, jump.

**Mảnh rig chưa cắt.** Các mảnh rời (đầu, tay, chân, cánh...) dành cho rig xương. Hiện chưa cần vì các tư thế khung đã đủ cho quái nhỏ.

## 2. Bảng mapping asset → entity

Đề xuất dựa vào động tác có trên sheet. Tầng xếp theo cấp quỷ trong `CLAUDE.md` (đồ đổi bậc ở tầng 7, 19, 34, 57). Tất cả là đề xuất, chờ tác giả duyệt.

| Entity | Hình dạng | Kiểu quái đề xuất | Chiêu dùng (clip) | Tầng đề xuất |
|---|---|---|---|---|
| mob_quy1 (+_combat) | Người gầy bò bốn chân, cười | **Cận chiến lao**: tuần tra, thấy người chơi thì lao cắn; bản combat có cào, cắn, phun lửa tầm gần | walk, lunge (sheet chính); claw_slash, lunge_bite, fireball_cast (combat) | 1–18 (demo Marbas tầng 7) |
| mob_quy2 | Quỷ tóc đỏ bò, nhả khói | **Lao nhanh, máu ít**: chạy dash rồi vồ, đi theo đàn | walk, dash, lunge | 1–18 |
| mob_quy3 (+_combat) | Gargoyle tượng đá có cánh | **Bay bổ nhào + phép**: nhảy lên gờ, bổ nhào chéo (clip dive), cầu lửa tầm xa | dive, jump; claw_slash, lunge_bite, fireball_cast | 19–33 |
| mob_quy6 | Quỷ xương trắng, sừng | **Cận chiến + bắn cầu tím**, đứng yên khi bắn | claw_slash, lunge_bite, fireball_cast | 19–33 |
| mob_quy4 | Sọ dê, cánh dơi, đuôi | **Lai**: cào, cắn lao, cầu lửa bay (có sprite đạn rời) | claw_slash, lunge_bite, fireball_cast + fireball_fly | 34–56 |
| mob_quy5 (+_combat) | Kỳ lân đội vương miện, đeo kèn | **Húc sừng lao xa** (horn_charge) + cầu lửa (có sprite đạn rời). Vương miện và kèn gợi ý Paimon (Paimon là Vua, đi kèm kèn), hợp làm quái gợi ý ở các tầng Vua | horn_charge, claw_slash, lunge_bite, fireball_cast + fireball_fly | 64–72 (tầng Vua) |
| mob_quy7 | Quỷ bốn tay, trượng mắt, roi gai | **Tinh anh tầm trung**: quất roi tầm dài (whip_lunge), phép trượng | claw_slash, whip_lunge, fireball_cast | 57–63 |

## 3. Clip đã cắt

Thời lượng tính bằng giây. Sự kiện `windup`, `hitbox_on`, `hitbox_off`, `fire` (sinh đạn), `recover` theo chỉ số khung (giống manifest mẫu). Pivot: hàng thấp nhất của thân (cụm pixel lớn nhất) và x = trung vị x của thân cộng độ lệch cố định cho cả hàng, nên khung trong một clip không rung ngang do lúc chọn chân trước, lúc chọn chân sau. Khung đang bay đặt pivot ở chân (giống mob_quy1), độ cao do vật lý điều khiển.

| Entity | Clip | Khung | Thời lượng | Sự kiện |
|---|---|---|---|---|
| mob_quy1 | idle / walk | idle_1–6 / walk_1–6 | 0,72 / 0,60 lặp | |
| mob_quy1 | jump_up, jump_apex, jump_fall, land | jump_1–6 | 0,24 / 0,12 / 0,12 / 0,18 | |
| mob_quy1 | dash / lunge | dash_1–5 / jump_1, dash_1–5, idle_1 | 0,30 lặp / 0,87 | windup 0, hitbox_on 2, hitbox_off 5, recover 6 |
| mob_quy1_combat | ready | ready | 0,2 lặp | |
| mob_quy1_combat | claw_slash, lunge_bite | ready, X, X, ready | 0,80 | windup 0, hitbox_on 1, hitbox_off 2, recover 3 |
| mob_quy1_combat | fireball_cast | ready, fireball_cast ×2, ready | 0,92 | windup 0, fire 1, recover 3 |
| mob_quy1_combat | hurt | hurt | 0,25 | |
| mob_quy2 | (giống mob_quy1) | | | |
| mob_quy3 | idle / walk | idle_1–7 / walk_1–7 | 0,84 / 0,70 lặp | |
| mob_quy3 | jump_up, jump_apex, jump_fall, land | jump_1–3, jump_3, jump_4–5, jump_6–7 | 0,24 / 0,12 / 0,22 / 0,18 | |
| mob_quy3 | dash / dive | dash_3–4 / dash_1–5, idle_1 | 0,14 lặp / 0,85 | windup 0, hitbox_on 2, hitbox_off 4, recover 5 |
| mob_quy3_combat | claw_slash, lunge_bite | ready, X, X, ready | 0,80 | windup 0, hitbox_on 1, hitbox_off 2, recover 3 |
| mob_quy3_combat | fireball_cast | magic_charge, fireball_cast, ready | 0,95 | windup 0, fire 1, recover 2 |
| mob_quy4 | idle | claw_1, claw_6 | 0,8 lặp | |
| mob_quy4 | claw_slash / lunge_bite | claw_1–6 / lunge_1–6 | 0,72 / 0,74 | windup 0, hitbox_on 2, hitbox_off 4, recover 5 |
| mob_quy4 | fireball_cast / fireball_fly | cast_1, 2, 3, 5 / fireball | 0,77 / 0,1 lặp | windup 0, fire 2, recover 3 |
| mob_quy4 | hurt / death | hurt_1–2 / hurt_1–2, death_1–4 | 0,25 / 1,27 | |
| mob_quy5 | idle / walk | idle_1–6 / walk_1–6 | 0,84 / 0,60 lặp | |
| mob_quy5 | jump_up, jump_apex, jump_fall, land | jump_1–6 | 0,25 / 0,12 / 0,12 / 0,18 | |
| mob_quy5 | dash / horn_charge | dash_3–5 / dash_1–5, idle_1 | 0,18 lặp / 0,84 | windup 0, hitbox_on 2, hitbox_off 4, recover 5 |
| mob_quy5_combat | ready, claw_slash, lunge_bite | claw_1 / claw_1–6 / claw_1, lunge_1–5 | 0,2 lặp / 0,70 / 0,72 | windup 0, hitbox_on 2, hitbox_off 4, recover 5 |
| mob_quy5_combat | fireball_cast / fireball_fly | cast_1, 2, 3, 5 / fireball | 0,77 / 0,1 lặp | windup 0, fire 2, recover 3 |
| mob_quy5_combat | hurt / death | hurt_1–2 / hurt_1–2, death_1–3 | 0,25 / 1,17 | |
| mob_quy6 | idle | claw_1, claw_6 | 0,8 lặp | |
| mob_quy6 | claw_slash | claw_1–6 | 0,71 | windup 0, hitbox_on 3, hitbox_off 4, recover 5 |
| mob_quy6 | lunge_bite | lunge_1–6 | 0,71 | windup 0, hitbox_on 1, hitbox_off 3, recover 5 |
| mob_quy6 | fireball_cast | cast_1–6 | 0,82 | windup 0, fire 3, recover 5 |
| mob_quy6 | hurt / death | hurt_1 / hurt_1, death_1–5 | 0,25 / 1,49 | |
| mob_quy7 | idle | claw_1, lunge_1 | 0,9 lặp | |
| mob_quy7 | claw_slash / whip_lunge | claw_1, 2, 2, 3 / lunge_1, 2, 2, 3 | 0,72 / 0,83 | windup 0, hitbox_on 1, hitbox_off 2, recover 3 |
| mob_quy7 | fireball_cast | cast_1–3 | 0,85 | windup 0, fire 1, recover 2 |
| mob_quy7 | hurt / death | hurt_1 / hurt_1, death_1–2 | 0,25 / 1,10 | |

## 4. Độ trung thực

- `slice.py` tự kiểm mọi khung (pixel giữ lại trùng RGB ảnh gốc).
- Kiểm tra độc lập thêm (`fid.py` trong thư mục scratch): sha256 nguồn khớp manifest, kích thước PNG bằng rect, alpha chỉ 0 hoặc 255, mọi pixel alpha > 0 trùng RGB ảnh gốc. **185/185 khung đạt** cho 10 entity.
- mob_quy1, mob_quy2 cắt lại bằng `slice.py` mới: **46/46 PNG trùng pixel** và `frames.json` trùng nội dung với bản cũ. sha256 trong hai manifest cũ khớp ảnh gốc hiện tại. Đã đổi `preview_dir` sang đường dẫn Windows. (PNG mới khác byte do bộ mã hóa PNG khác máy, nên đã khôi phục bản cũ trong git để tránh đổi file vô ích.)
- Hồi quy các manifest cũ (main, marbas, hero_*, icons): 209 file trùng pixel và nội dung với bản trong git. Riêng `hg_sword.json` không chạy được vì **ảnh gốc `tham-khao/MainChar/Thanhkiemtrieuhoituhopahp.png` không còn trong thư mục** (chỉ có `ThanhKiemTrieuHoiSOVoiConNguoi.png`). Lỗi có từ trước, không do thay đổi lần này. Cần tác giả kiểm tra lại file.

## 5. Thay đổi `tools/slice.py` (chỉ thêm tùy chọn, chỉ đổi alpha)

Không manifest cũ nào dùng các tùy chọn này, nên kết quả cũ giữ nguyên (đã kiểm ở mục 4).
- `background.gray_bg: {lum: [lo, hi], sat_max}`: pixel xám ít bão hòa trong khoảng sáng coi là nền (nền lưới xám của Quy3Component). Viền đen của hình chặn đường loang.
- `background.ref: [r, g, b]`: chỉ định màu nền thay cho trung vị mép (khi rect lấy cả viền ô hoặc hình chạm mép).
- `background.hole_ref_tol`: ô nền kẹt kín giữa các đường kẻ được bỏ nếu gần màu `ref`, kể cả khi mô hình nền theo mép bị hình làm lệch.
- `line_out` thêm tham số thứ 7 (độ bão hòa tối đa của đường kẻ, mặc định 32) và thứ 8 (khoảng cách pixel so sánh hai bên, mặc định 3). Dùng cho viền ô xanh của Quy6 (bão hòa 36) và viền có khử răng cưa 2 px.

## 6. Xử lý từng sheet và vấn đề còn lại

- **Quy1, Quy2:** giữ nguyên manifest cũ. Quy2Component trùng byte nên không có gì thêm.
- **Quy1Component (mob_quy1_combat):** nền lưới, bỏ bằng `line_out "brighter"` theo đường kẻ dò được (hai đường y 637, 683 bị hình che nên bù theo bước 45,5 px). Bàn chân của Lunging Bite lấn vào ô Claw Slash và ngược lại vệt chém lấn sang, cả hai bỏ bằng `mask_out`. Khung hurt lấy rect từ y 440 vì tia đau vượt viền trên. **Defeat/Death bị watermark đè thân nên bỏ, không có khung chết.**
- **Quy3 (mob_quy3):** ô nền phẳng, `global_tol` 12 bỏ sạch túi nền giữa cánh và thân. Hai khung DASH 4–5 nằm chung một ô, tách ở x 954–960. **DASH 7 bị watermark đè cánh nên bỏ** (đó là tư thế đứng, không phải lướt). Bóng đổ in sẵn dưới chân được giữ (dính chân).
- **Quy3Component (mob_quy3_combat):** nền lưới xám bỏ bằng `gray_bg` (sáng 28–90, bão hòa ≤ 3). Còn ít đốm xám lưới bên trong vệt chém bán trong suốt của Claw Slash và quanh khói cầu lửa (VFX in sẵn pha màu nền). **Hurt/Defeat bị watermark đè hông và cánh nên bỏ, không có hurt và death.**
- **Quy4:** đường kẻ lưới có màu dạng (r, r+5, r+11), khác màu cánh (r > g), nên đưa vào `extra_bg` với sai số 3. Cánh đen giữ nguyên. Watermark nằm trên đống tro, bỏ bằng `mask_out`, không chạm hình. Vệt chém đỏ bán trong suốt còn lộ một mảng xám lưới (VFX in sẵn).
- **Quy5:** nền phẳng, sạch. **DASH 6 bị watermark đè kèn nên bỏ.** Một mẩu vệt lướt nhỏ của khung bên cạnh lọt vào mép dash_3.
- **Quy5Component (mob_quy5_combat):** nền đen lưới xanh. Vương miện và chân vượt viền ô, nên rect lấy cả viền (y −8, +3) và viền bỏ bằng `line_out "brighter"`, nền dùng `ref` (17,25,27). Còn vài đốm 1–2 px ở mép một số khung.
- **Quy6:** rect lấy cả viền ô (hình chạm viền), viền bỏ bằng `line_out` (bão hòa ≤ 45, so cách 4 px). Watermark: khung death_4 (khói) chỉ bỏ pixel xám sáng bằng `mask_color_out` cộng một dải 13 px sát viền phải, khói còn **một khuyết nhỏ ở mép phải trên**. Còn vài vạch 1 px ở mép một số khung.
- **Quy7:** số 1–3 in ở góc ô bỏ bằng `mask_out`. **Roi gai và trượng ở lunge_2 vượt hai viền ô**, nên rect rộng 895–1182, viền bỏ bằng `line_out`. Cầu lửa cast_2 vượt sang ô 3: cast_2 lấy rộng tới x 492 và bỏ đuôi của cast_3; cast_3 bỏ phần cầu lửa của cast_2. Watermark chạm đỉnh khói death_2: chỉ bỏ pixel xám sáng, khói giữ nguyên.

## 7. Thiếu (ghi nhận, không vẽ)

1. **Quy4, Quy6, Quy7 không có idle, walk, jump.** Đang dùng khung đứng thủ (claw_1, claw_6 / lunge_1) làm idle. Đề xuất: khi di chuyển, trượt ngang với idle kèm nhún bằng tween (code), không vẽ khung mới.
2. **Không có hurt/death:** mob_quy3 (cả hai sheet), mob_quy1 (sheet chính) và mob_quy1_combat (khung chết bị watermark). mob_quy2 không có hurt/death. Đề xuất: hurt = nháy trắng + đẩy lùi; death = tan tro bằng hạt và mờ dần (đúng hướng "quỷ chết tan thành tro" trong CLAUDE.md).
3. **Đạn cầu lửa rời** chỉ có ở mob_quy4 và mob_quy5_combat (`fireball_fly`). Quy1, Quy3, Quy6, Quy7 vẽ cầu lửa dính tay hoặc trượng; khi bắn cần một sprite đạn. Đề xuất dùng hạt/vệt sáng code, hoặc cắt riêng phần cầu lửa của chính sheet đó (chỉ cắt, không vẽ) nếu tác giả đồng ý.
4. **Mỗi chiêu của Quy1, Quy3 (Component) chỉ có 1 khung**, clip ghép ready → tư thế → ready. Chuyển động cần tween (nhích tới, rung) để không giật.
5. **Tỉ lệ khác nhau giữa sheet chính và Component** đã bù bằng PPU (mục 0). Nét pixel ở hai sheet vì thế hiển thị với mật độ khác nhau một chút.
6. Mảnh rig rời trong các sheet chưa cắt (chưa cần).
7. Tác giả cần xác nhận: tầng cho từng loại quỷ nhỏ, PPU (cỡ trên màn hình), và có chấp nhận dùng khung thủ làm idle cho Quy4, Quy6, Quy7 hay không.
