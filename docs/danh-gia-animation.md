# Đánh giá animation và độ trung thành asset

Người viết: Animation & Asset Fidelity Reviewer. Ngày 19/12/2026.
Phạm vi: mọi file PNG trong `tham-khao/` (chỉ đọc, không sửa, không cắt). Số đo lấy bằng Python/PIL trên file gốc; số khung và bố cục lấy bằng cách xem từng sheet và phóng to từng vùng.

Quy ước: "khung" là một tư thế vẽ sẵn trong sheet. "Tween" là nội suy vị trí, xoay, co giãn bằng transform trong Animator, không thêm hình mới. "Rig" là ghép các mảnh cắt từ sheet Component vào xương 2D.

## 1. Kết luận nhanh theo thực thể

| Thực thể | Sheet chuyển động | Sheet mảnh | Kết luận | Lý do chính |
|---|---|---|---|---|
| Nhân vật chính (Main.png) | 5 động tác × 6 khung, cùng tỉ lệ | MainComponent (khác phong cách) | **BLOCKED (một phần)** | Hình vẽ có cánh đen lớn và tóc vàng, trái CLAUDE.md (không cánh, tóc nâu xoăn). Thiếu lướt né, trúng đòn, chết, đỡ, uống bình máu, bắn cung, gọi Hộ giá. Đi, chạy, nhảy, đánh kiếm dùng được ngay nếu tác giả chấp nhận có cánh. |
| Vũ khí và giáp (Weapon.png) | Không có (là biểu tượng) | Chính nó | **PASS (biểu tượng/loot/shop)**, **BLOCKED (vũ khí cầm tay, giáp mặc lên người)** | Có đủ 5 bậc cho Kiếm dày, Kiếm ốm, Cung, Hộ pháp, Áo giáp, Giày và Sách cấm. Không có khung nhân vật cầm Cung hay mặc giáp. |
| Amon | 10 động tác, 3–8 khung mỗi động tác | AmonComponent (cùng phong cách pixel) | **PASS** | Sheet tốt nhất: ô lưới rõ, khung cùng tỉ lệ, cùng đường chân, có trúng đòn và chuỗi chết 8 khung. |
| Barbatos | 12 động tác, 2–4 khung | BarbatosComponent (gần cùng phong cách) | **PASS** | Nền phẳng một màu dễ tách. Có lướt né, trúng đòn, chết. Nhân vật nhỏ, cần PPU riêng. |
| Bael | 12 động tác, 1–2 khung | BaelComponent (nền trắng đặc, phong cách hoạt hình HD) | **PASS với tween** | Đủ chiêu, trúng đòn, chết. Ít khung nên cần tween. Sheet mảnh khác phong cách và không có alpha, không dùng để rig. |
| Agares | 15 tư thế, 1 khung mỗi chiêu | AgaresComponent (HD vẽ tay, đầu có sừng khác sheet) | **PASS với tween** | Mỗi chiêu chỉ 1 khung. Mảnh rig khác phong cách, không ghép được mà không lộ. |
| Marbas | 12 động tác, 1 khung (chết 3) | MarbasComponent (cùng phong cách pixel, khớp tốt) | **PASS với rig** (hoặc tween) | Mảnh khớp màu và nét với sheet, có thể rig chi, đuôi, bờm. Vệt mờ watermark đè lên khung chết cuối. |
| Samigina | 14 động tác, 1–3 khung | "Pasted image.png" (cùng phong cách) | **PASS với tween**, thiếu trúng đòn | Không có HURT và DEATH riêng, chỉ có FALLING, và khung này bị watermark đè lên thân. |
| Valefor | 11 động tác, 1 khung (chết 4) | ValeforComponent (cùng phong cách) | **PASS với rig** (hoặc tween) | Mảnh khớp, có đuôi đốt rời thích hợp rig. |
| Vassago | 12 tư thế, 1 khung | VassagoComponenet (HD, gần khớp) | **PASS với tween** | Bay lơ lửng nên tween nhấp nhô che được thiếu khung. TELEPORT có 2 hình trong 1 ô phải cắt riêng. |
| Furcas (boss tầng 1 bản demo) | Không có | Không có | **BLOCKED** | Không có asset nào. |
| Paimon (boss cuối) | Không có | Không có (chỉ có PaimonMap) | **BLOCKED** | Không có sprite Paimon. |
| Quái nhỏ thường | Không có sheet riêng | Nhện con, ruồi (Bael), chim ưng (Agares) | **BLOCKED** cho quái nhỏ đi đánh | Chỉ có mảnh tĩnh nhỏ, không có khung đi hay đánh. |
| Map (5 file) | Ảnh concept 6 ô mỗi file | Không có tileset | **PASS làm phông nền tĩnh**, **BLOCKED làm tileset** | Mỗi ô là tranh hoàn chỉnh có chữ "LEVEL xx" và watermark in sẵn. PaimonMap sạch, dùng được làm nền đấu trường. |
| HUD / nút cảm ứng / shop | Không có | Không có | **BLOCKED** | Không có khung chân dung, thanh máu, nút tròn viền đồng, joystick, icon bình máu, khiên, tro linh hồn. |

## 2. Kiểm tra kỹ thuật chung

### 2.1 Kích thước, kiểu nền

| File | Kích thước | Kênh | Nền |
|---|---|---|---|
| MainChar/Main.png | 2688×1512 | RGB, **không alpha** | Gradient đỏ tím tối, khung trang trí, bóng đổ elip in sẵn dưới chân |
| MainChar/MainComponent.png | 1344×756 | RGBA | Alpha thật (73% trong suốt, 14% bán trong suốt), chữ nhãn và khung gạch đứt nằm trên alpha |
| MainChar/Weapon.png | 1344×756 | RGBA | Alpha thật, có quầng sáng bán trong suốt quanh bậc 3–5 |
| Bael.png, Agares.png, Samigina.png | 1344/1376 rộng | RGBA nhưng alpha 255 toàn bộ | Lưới xám xanh vẽ sẵn (ô ~40 px), đường lưới chạy sau nhân vật |
| Amon.png | 1376×768 | alpha 255 | Ô riêng từng khung, nền lưới tối |
| Barbatos.png, Marbas.png | 1376×768 | alpha 255 | Nền gần phẳng một màu (Barbatos ~ (40,48,56), Marbas ~ (32,40,40)) |
| Valefor.png | 1376×768 | alpha 255 | Gradient xanh đen, có chữ song ngữ |
| Vassago.png | 1344×756 | alpha 255 | Nền phẳng (48,64,72) với khung ô và mũi tên |
| BaelComponent.png | 1344×756 | alpha 255 | **Nền trắng đặc** (254,254,254); đụng màu với sóng âm, mạng nhện trắng |
| Các *Component khác | 1318–1344 rộng | RGBA | Alpha thật; AgaresComponent có lớp màu xám dưới alpha 0 (vô hại khi alpha đúng) |
| Map/*.png | 1376×768, PaimonMap 1152×576 | alpha 255 | Tranh hoàn chỉnh |

Hệ quả: mọi sheet chuyển động đều phải tách nền (tạo mặt nạ alpha) trước khi dùng. Mặt nạ là tệp phái sinh đặt ngoài `tham-khao/`, giữ nguyên từng pixel màu, chỉ thêm kênh alpha. Việc này phải được tác giả đồng ý vì nó là xử lý trên asset gốc (xem mục 6).

### 2.2 Mật độ pixel không đồng đều

- Main.png là pixel art giả: mỗi "pixel nghệ thuật" rộng khoảng 4–4,5 pixel ảnh, không nguyên, cạnh hơi nhòe (ảnh đã qua co giãn hoặc nén).
- Sheet quỷ: khoảng 2–3 pixel ảnh mỗi pixel nghệ thuật.
- Sheet mảnh của nhân vật chính, Bael, Agares, Vassago là tranh HD vẽ mịn, **không phải pixel art**.
- Không thể dùng một PPU chung mà vẫn giữ cùng chiều cao tương đối. Đề xuất PPU riêng từng thực thể (mục 4) và chấp nhận mật độ texel khác nhau giữa nhân vật và quỷ.

### 2.3 Watermark (ngôi sao 4 cánh mờ, góc dưới phải)

Có trên gần như mọi sheet. Chỗ đè lên hình (không xóa được nếu không vẽ lại):

- Main.png, ATTACK khung 6: đè lên cánh phải.
- Samigina.png, FALLING: đè lên thân.
- Marbas.png, DEATH khung 3: đè giữa đám bụi.
- Map: ô LEVEL 05, LEVEL 11, LEVEL 22, BOSS LEVEL.
- Gần sát nhưng chưa đè thân (cần cắt khung chặt): Bael DEATH, Amon DEATH, Barbatos DEATH, Valefor DEATH, Vassago DEATH FINAL, Weapon.png (cạnh Giày bậc 5), MainComponent, AgaresComponent, các Component khác.

Cách xử lý không vẽ lại: bỏ khung đó và giữ khung trước lâu hơn; hoặc phủ hiệu ứng có sẵn (bụi, tro) lên đúng chỗ lúc chạy; hoặc cắt phần không dính watermark.

### 2.4 Chữ nhãn

Chữ nằm ngoài vùng nhân vật ở hầu hết sheet, cắt hình chữ nhật chặt là bỏ được. Ngoại lệ: Agares ô 03 (chim ưng sát nhãn), Marbas IDLE (cột đá sát chữ IDLE), Vassago (chữ nằm trong ô, sát đầu sừng), Valefor TAIL SPIKES (đuôi sát chữ). Map có chữ "LEVEL xx" in đè góc trên trái từng ô.

## 3. Đánh giá từng thực thể

### 3.1 Nhân vật chính, Main.png

Lưới đo được (tọa độ ảnh gốc): cột tại x = 409, 759, 1108, 1458, 1807, 2156, 2504 (ô rộng ~349); hàng tại y = 133, 391, 657, 921, 1186, 1428 (ô cao ~258–265).

| Động tác | Khung | Đường chân (y trong ô, từ đỉnh ô) | Hướng | Nhận xét |
|---|---|---|---|---|
| IDLE | 6 | ~236 | 3/4 nhìn chính diện | Thở nhẹ, cánh khép. Khác hướng với WALK nên chuyển cảnh sẽ giật nhẹ |
| WALK | 6 | ~242 | Nhìn phải | Ổn định, bbox lệch ±3 px |
| RUN | 6 | ~231 | Nhìn phải | Chu kỳ chạy đủ, cánh xòe sau lưng |
| JUMP | 6 | ~232–238 | Nhìn phải | Ngồi lấy đà, bật lên, 2 khung đỉnh (cánh dang rộng), rơi, tiếp đất ngồi |
| ATTACK | 6 | ~230 | Nhìn phải | Chuẩn bị, giơ kiếm sáng, chém, vệt chém cong, đâm tia sáng, thu về. Kiếm là thanh kiếm phát sáng in sẵn, không phải Kiếm dày trong Weapon.png |

- Trong mỗi hàng, tỉ lệ và đường chân ổn định (lệch ≤3 px). Giữa các hàng, đường chân lệch tới ~12 px, nên đặt pivot riêng cho từng hàng (hoặc từng khung) trong manifest.
- Chiều cao thân (đỉnh tóc tới chân, không tính hào quang): khoảng 190–200 px ảnh.
- Bóng đổ elip tối in sẵn dưới chân: khi tách nền nên loại bóng ra khỏi mặt nạ (vì đổ bóng trên gờ đất sẽ sai) hoặc giữ và chấp nhận.

Mâu thuẫn với thiết kế (CLAUDE.md):

1. **Có cánh đen lớn trong mọi khung.** Thiết kế ghi rõ "Không có cánh". Không xóa được nếu không vẽ lại.
2. **Tóc vàng**, thiết kế là nâu xoăn. Có thể đổi màu bằng shader thay bảng màu lúc chạy, nhưng đó vẫn là thay đổi hình, cần tác giả cho phép.
3. Mắt: Main.png là một dải trắng ngang mắt, đọc được như "vệt sáng". MainComponent lại là **băng bịt mắt bằng vải**, khác Main.png.
4. Hào quang: Main.png là vòng trắng mảnh, MainComponent là vòng vàng phát sáng. Thiết kế muốn vòng trắng sắc gai: Main.png gần hơn.

Thiếu khung (thiết kế cần): lướt né, trúng đòn, chết, đỡ/phản đòn bằng khiên, uống bình máu, bắn Cung (giữ bắn), gọi Hộ giá, dùng Sách cấm, hồi sinh, đổi vũ khí, và mọi biến thể ngoại hình theo áo giáp/giày.

MainComponent: có đầu (3 góc), hào quang, băng mắt, 6 cánh, thân, khố, tay trái/phải 4 tư thế, chân trái/phải 4 tư thế, khớp gối, bàn tay rời, hiệu ứng sáng, bụi. Ghi rõ "STRICTLY NO SWORDS", tức là dự định gắn vũ khí rời. Nhưng phong cách là tranh HD mịn, mặt có băng mắt, tỉ lệ mảnh lớn hơn hình mẫu trong chính sheet đó khoảng 1,3–1,5 lần. Rig từ sheet này sẽ cho ra một nhân vật trông khác hẳn Main.png. Chỉ nên dùng nếu tác giả quyết định đổi toàn bộ nhân vật sang phong cách HD (vẫn có cánh, vì cánh là mảnh rời thì lúc đó **có thể bỏ cánh** mà không vẽ lại: đây là ưu điểm duy nhất của đường rig).

Hai lựa chọn cho tác giả:

- **A (khuyến nghị cho bản demo):** dùng Main.png chạy theo khung, chấp nhận có cánh và tóc vàng, cập nhật CLAUDE.md. Thiếu khung thì bù bằng tween (mục 5).
- **B:** rig từ MainComponent, bỏ mảnh cánh, chấp nhận phong cách HD và băng bịt mắt; có tay rời để gắn Kiếm dày, Cung từ Weapon.png. Tốn công rig nhiều, và lệch phong cách với quỷ pixel.

### 3.2 Weapon.png

- Hàng: Kiếm dày, Kiếm thường/ốm dài, Cung, Hộ pháp (khiên), Bộ giáp (áo + giày); 5 cột bậc; thêm Quyển sách cấm.
- Tên bậc in trên sheet (Thường, Cao cấp, Hiếm, Anh hùng, Truyền thuyết) khác tên trong thiết kế (Thường, Hiếm, Sử thi, Huyền thoại, Cấm kỵ). Ánh xạ theo thứ tự cột 1→5, tên hiển thị lấy từ file dịch, không dùng chữ in trên sheet.
- "Hộ pháp" là khiên; thiết kế "Hộ giá" là gươm khổng lồ từ trời. Đề xuất: dùng khiên làm biểu tượng ô vũ khí Hộ giá; thanh gươm từ trời dùng chính sprite Kiếm dày cùng bậc, xoay 90° mũi xuống và phóng to bằng transform (không vẽ mới). Khiên cũng có thể làm biểu tượng nút Khiên (đỡ đòn) nếu tác giả đồng ý.
- Dùng tốt cho: icon loot, túi đồ, shop, ô vũ khí trên HUD. Cắt theo lưới 5 cột, quầng sáng bán trong suốt cần giữ nguyên alpha.
- Không dùng được cho: nhân vật cầm Cung, mặc giáp (Main.png không có khung tương ứng). Có thể gắn sprite Cung lên điểm neo bàn tay trong khung WALK/IDLE, nhưng tay trong Main.png không ở tư thế cầm cung, sẽ lộ.

### 3.3 Amon (tầng 20)

| Động tác | Khung | Ghi chú |
|---|---|---|
| IDLE | 4 | Lắc đầu nhẹ, có vệt chuyển động nhỏ |
| WALK / CRAWL | 4 | Ô thấp hơn, thân nằm ngang |
| CLAW SWIPE | 4 | Vệt cào lửa in sẵn ở khung 2 và 4 |
| ACID SPIT | 4 | Khung 3 có đạn axit xanh dính liền, khung 4 chỉ là đạn tím (dùng làm sprite đạn) |
| LUNGE / LEAP | 4 | Tốt cho lao tới |
| TAIL SLAM | 4 | Có sóng rung in sẵn |
| TAIL SWEEP | 5 | Khung 2 là cột bụi lớn, khung 4–5 có vệt quét |
| EYE BEAM | 5 | Tia laser dính liền, dài dần qua các khung, khung 5 bị cắt mép ô |
| HURT | 3 | Có ánh đỏ |
| DEATH | 8 | Ngã, vỡ vụn, cháy, còn đuôi |

- Tỉ lệ và đường chân giữa các khung cùng hàng ổn định. Nhân vật cao ~130 px ảnh.
- Thiết kế ghi Amon là sói đuôi rắn phun lửa; sheet là khỉ đột đeo kính, đuôi rắn. Không chặn kỹ thuật, nhưng tác giả nên biết.
- Component cùng phong cách pixel: có thể tách đạn, tia, vệt cào thành VFX riêng.

### 3.4 Barbatos (tầng 36)

IDLE 4, WALK 4, RAPID SHOT 4 (+ mũi tên), SKY RAIN 2 (+ mưa tên), MELEE SWING 4, SPLIT SHOT 4, KICK/STOMP 2 (+ chiếc ủng khổng lồ), LEAP ATTACK 2, DODGE/DASH 3, TAUNT 3, HURT 2, DEATH 3.

- Nền phẳng, tách dễ nhất. Nhân vật nhỏ (~110 px ảnh), cần PPU nhỏ hơn để cao bằng hoặc hơn nhân vật chính.
- SPLIT SHOT khung 2–4 nhân vật bay lên khỏi đường chân: pivot phải giữ đường chân chung, để độ cao do khung tự thể hiện.

### 3.5 Bael (tầng 71)

IDLE 1, ROAR 2 (khung 2 kèm sóng âm), CAT CLAW SWIPE 2, TOAD ACID SPIT 1 (axit dính liền), CROWN BEAM 1 (tia dính liền), GROUND SLAM 2, SPIDER LEAP 2, TOXIC MIST 1, WEB TRAP 2, SUMMON 2 (kèm nhện con, ruồi), HURT/DAMAGED 2 (tô đỏ), DEATH/DEFEAT 2 (tro cháy, xương).

- Nhân vật ~150 px cao, ~200 px rộng, nhìn phải, tỉ lệ ổn định giữa các khung.
- Nền lưới: đường lưới sáng chạy sau chân nhện mảnh, tách nền khó, cần kiểm tra bằng mắt từng khung.
- BaelComponent: nền trắng đặc, phong cách hoạt hình HD, không khớp sheet pixel. Chỉ dùng làm tham khảo, không rig. VFX trong đó cũng HD nên không trộn với sprite pixel.

### 3.6 Agares (tầng 34)

15 ô, mỗi chiêu 1 khung: IDLE, CHARGE, FALCON STRIKE, TAIL WHIP, SEISMIC SLAM, CURSED BEAM, VICIOUS SNAP, BERSERK ROAR, SPURRED SWEEP, SWAMP SUBMERGE, FALCON SWOOP, ULTIMATE DOOMSTORM, WOUNDED/STAGGER, DEFEAT CRASH, DEATH FINAL FALL.

- Cá sấu và người cưỡi ~170 px cao, ~250 px rộng, nhìn phải. Kích thước giữa các ô hơi khác (TAIL WHIP xoay người, khung to hơn).
- AgaresComponent có alpha thật nhưng là tranh HD, đầu người cưỡi có sừng dê trong khi sheet chuyển động là băng đầu lông vũ. Không ghép được mà không lộ.
- Chim ưng: chỉ có 2 tư thế trong sheet chính (ô 03, 11) và vài mảnh HD. Đủ làm đạn bay tween, không đủ cho vỗ cánh.

### 3.7 Marbas (tầng 7)

IDLE, WALK, ROAR, PILLAR SLAM, PILLAR SWEEP, CLAW SLASH, SHIELD CHARGE, EARTHQUAKE, ENERGY BLAST, DEFEND, HURT (mỗi cái 1 khung), DEATH 3 khung.

- Sư tử ~230 px cao. Nền phẳng, tách dễ. Có chữ tiếng Việt phụ (Vồ vuốt, Tông khiên...), nằm ngoài thân.
- MarbasComponent cùng phong cách pixel, cùng bảng màu: đầu 3 biểu cảm, bờm rời, giáp ngực, vai, chi, đuôi, cột đá, khiên, VFX. Đây là sheet phù hợp nhất để thử rig cắt mảnh (đuôi, bờm, hàm, tay cầm cột).
- Marbas là boss tầng 7, gần đầu game: ứng viên tốt cho boss demo nếu Furcas vẫn chưa có hình.

### 3.8 Samigina (tầng 19)

IDLE 1, WALK 3, CHARGE 1, SLAM 2, SWIPE 1, SPELL 1, DEFEND 2, DASH 1, SPIN ATTACK 3, JUMP SLAM 2, VINE STRIKE 2, ENCHANT 1, COUNTER 2, FALLING 1.

- Hươu pháp sư ~190 px cao. Thiết kế ghi Samigina là ngựa nhỏ.
- **Không có HURT, không có DEATH.** FALLING có thể dùng làm chết nhưng bị watermark đè thân.
- Component cùng phong cách: đầu 3 biểu cảm, gạc, áo choàng nhiều mảnh, chi, gậy. Có thể rig áo choàng phấp phới.

### 3.9 Valefor (tầng 35)

IDLE, WALK, CHARGE, CLAW SWIPE, BITE/SNAP, GROUND SLAM, TAIL SPIKES, SONIC SCREAM, JUMP ATTACK, HURT (mỗi cái 1 khung), DEATH 4 khung (có mũi tên in giữa các khung, phải cắt tránh).

- Sư tử mặt người ~180 px cao, ~230 px rộng. Nền gradient tối, tách được với dung sai.
- Component cùng phong cách: đầu 4 biểu cảm, hàm rời, bờm, thân 3 đoạn, chi, đuôi đốt, gai đuôi. Rig được đuôi bọ cạp và đầu.

### 3.10 Vassago (tầng 57)

IDLE, ROAR/TAUNT, SINEW SLASH, ENTRAIL THRUST, DARK MAGIC CAST, GROUND SLAM, TELEPORT/SHADOW DASH (2 hình trong 1 ô), STAGGER/DAMAGE, SUMMON HORNS BLAST, ENRAGED PHASE 2, DEATH PHASE 1, DEATH FINAL.

- Bộ xương đội mũ trùm, bay lơ lửng, ~200 px cao, phần lớn nhìn chính diện hoặc 3/4. Hướng không nhất quán: SINEW SLASH, GROUND SLAM nhìn trái; ENTRAIL THRUST nhìn phải. Cần cờ lật (flipX) riêng từng khung trong manifest.
- Component HD nhưng khá gần màu sắc, dùng được cho VFX (quả cầu tối, dây gân) nếu chấp nhận lệch nét.

### 3.11 Map

- 4 file "6 ô" (LEVEL 01–22 và BOSS LEVEL, có hai ô cùng ghi LEVEL 01) và PaimonMap.
- Mỗi ô ~450×380 px, là tranh hoàn chỉnh vẽ phòng có bục treo, thang, cầu, dung nham. **Không phải tileset**, không tách lớp parallax, có chữ và watermark in sẵn. Nhiều ô bố cục leo dọc, khác thiết kế mới (tuyến tính có gờ đất thấp).
- Dùng được: cắt từng ô làm phông nền tĩnh (hoặc phóng to bằng transform), đặt collider vô hình trùng gờ đất vẽ sẵn. Chiều ngang ô hẹp so với màn hình 16:9 nên phải phóng to hoặc lặp, độ nhòe tăng.
- PaimonMap (1152×576): sạch, không chữ, không watermark, tỉ lệ 2:1, dùng tốt làm nền đấu trường Paimon.

## 4. Pivot, PPU, cài đặt import Unity

### 4.1 Cài đặt import (mọi sprite)

- Texture Type: Sprite (2D and UI). Sprite Mode: Multiple (sheet), Single (map).
- Filter Mode: **Point (no filter)**. Generate Mip Maps: tắt. Compression: **None**. sRGB: bật. Wrap Mode: Clamp.
- **Max Size: 4096** cho Main.png (2688 px). Mặc định 2048 sẽ làm Unity tự thu nhỏ ảnh, phá độ trung thành. Các sheet khác 2048 là đủ.
- Alpha Is Transparency: bật cho tệp phái sinh có alpha. Mesh Type: Full Rect cho khung animation (tránh rung viền do Tight mesh), Tight cho mảnh rig.
- Extrude Edges: 1–2 để tránh lẫn màu khung kế bên.
- Vì pixel nghệ thuật không nguyên (≈4,4 px ở Main.png), không dùng Pixel Perfect Camera ép lưới; chấp nhận Point filter co giãn không nguyên. Nếu thấy răng cưa rung khi di chuyển trên điện thoại, thử Bilinear cho riêng nhân vật chính (không đổi pixel gốc). Quyết định sau khi chạy thử trên Samsung.

### 4.2 Pivot

- Mọi nhân vật đứng đất: pivot **giữa đường chân** (trung tâm ngang của chân trụ, mép dưới bàn chân, không tính bóng đổ). Ghi theo pixel trong manifest, đổi sang tọa độ chuẩn hóa của Unity (gốc dưới trái).
- Pivot giữ cố định giữa các khung của một động tác: khung bay lên (nhảy, leap) vẫn dùng đường chân của ô, để độ cao đến từ hình vẽ hoặc từ vật lý, không từ pivot.
- Vassago (bay): pivot tại điểm giữa bóng đổ dưới thân.
- Đạn, VFX tách riêng: pivot ở đầu phóng (miệng, mắt, tay).
- Mảnh rig: pivot tại khớp (vai, hông, gốc đuôi, gốc cổ).

### 4.3 PPU và chiều cao trong game

Chiều cao nhân vật chính trong game: 1,8 đơn vị (khoảng 1/6 chiều cao màn hình dọc 10,8 đơn vị ở camera size 5,4; có thể chỉnh).

| Thực thể | Chiều cao nguồn (px, ước lượng) | Chiều cao game (đơn vị) | PPU đề xuất |
|---|---|---|---|
| Nhân vật chính | ~195 | 1,8 | ~108 |
| Barbatos | ~110 | 1,9 | ~58 |
| Amon | ~130 (ngồi) | 2,0 | ~65 |
| Bael | ~150 | 2,6 | ~58 |
| Agares | ~170 | 2,8 | ~61 |
| Valefor | ~180 | 2,4 | ~75 |
| Samigina | ~190 | 2,6 | ~73 |
| Vassago | ~200 | 3,0 | ~67 |
| Marbas | ~230 | 2,8 | ~82 |
| Icon vũ khí (Weapon.png) | ~60–90 | dùng trong UI | 100 |
| Ô map | ~380 | cao bằng màn hình | tính theo camera |

Chiều cao nguồn đo thô bằng bbox, phải đo lại chính xác khi viết manifest. Hệ quả: quỷ có texel to hơn nhân vật chính khoảng 1,5–1,8 lần, nhìn sẽ "thô" hơn. Đó là đặc tính của asset, không sửa bằng vẽ lại.

## 5. Đề xuất nhịp hoạt ảnh (không thêm khung)

Ký hiệu: thời lượng khung tính bằng giây. Được phép: giữ khung, co giãn transform (squash/stretch), dịch chuyển, nháy màu trắng/đỏ, bóng mờ sao chép (afterimage), rung.

### 5.1 Nhân vật chính

- **IDLE:** 6 khung, 0,15 giây mỗi khung (≈6,7 fps), lặp.
- **WALK:** 6 khung, 0,1 giây (10 fps). **RUN:** 6 khung, 0,075 giây (≈13 fps), tốc độ phát nhân theo tốc độ chạy thật để chân không trượt.
- **JUMP (theo trạng thái vật lý, không theo thời gian):** khung 1 ngồi lấy đà 0,05 giây; khung 2 giữ khi vận tốc lên > 2; khung 3–4 xen kẽ 0,08 giây khi |vy| ≤ 2; khung 5 giữ khi rơi; khung 6 tiếp đất 0,08 giây kèm squash (scale Y 0,92, X 1,06 hồi về trong 0,08 giây). Tiếp đất có thể hủy ngay bằng chạy, đánh, lướt.
- **ATTACK Kiếm dày (thiết kế 0,75 giây mỗi đòn):**
  - Chuẩn bị: khung 1 0,10, khung 2 0,10, khung 3 0,08.
  - Ra đòn: khung 4 0,08 (hitbox bật), hit-stop 0,09 (thường) hoặc 0,2 (chí mạng), khung 5 0,06 (hitbox còn).
  - Thu về: khung 6 0,20, sau đó trả về IDLE.
  - Hủy đòn: từ khung 5 trở đi được hủy sang lướt, nhảy; từ khung 6 được nối đòn kế. Trước khung 4 chỉ hủy được bằng lướt (mất đòn).
  - Chuỗi 3 đòn: chưa có khung riêng; đề xuất đòn 2 phát lại khung 3–6, đòn 3 phát khung 2–6 kèm hit-stop 0,14 và rung màn hình.
- **Lướt né (không có khung):** dùng RUN khung 3 giữ suốt lúc lướt, nghiêng 8°, 3 bóng mờ sao chép giảm alpha, bất tử theo thời gian lướt. Cần tác giả duyệt.
- **Trúng đòn (không có khung):** giữ khung hiện tại, nháy trắng 0,06 giây, lùi 0,15 giây, rung nhỏ.
- **Chết (không có khung):** JUMP khung 6 (ngồi) giữ 0,4 giây, rồi mờ dần và tan thành tro bằng hạt bụi lấy từ VFX MainComponent (bụi), không vẽ mới.
- **Đỡ khiên, uống bình máu, bắn Cung, Sách cấm, Hộ giá:** chưa có khung phù hợp. Tạm thời: đỡ = IDLE khung 1 giữ + icon khiên Hộ pháp hiện trước người; uống bình = IDLE chậm lại + nháy xanh; Hộ giá = ATTACK khung 2 giữ + Kiếm dày phóng to rơi từ trời; Sách cấm = ATTACK khung 5 (tay duỗi) + icon sách. Bắn Cung không có cách nào trông đúng: ghi là thiếu asset.

### 5.2 Quỷ có nhiều khung (Amon, Barbatos)

- Nhịp chung: IDLE 0,15/khung lặp; WALK 0,12/khung.
- Đòn cận chiến 4 khung: khung 1 chuẩn bị 0,25–0,35 (có nháy đỏ báo trước cho người chơi điện thoại), khung 2 0,1, khung 3 ra đòn 0,1 (hitbox), khung 4 thu về 0,3. Hit-stop khi trúng người chơi 0,06.
- Tia/đạn (Amon EYE BEAM 5 khung): khung 1–2 tụ 0,4 tổng, khung 3–5 phát 0,1/khung, giữ khung 5 suốt thời gian tia (0,6–1 giây).
- HURT 2–3 khung, tổng 0,2–0,3, không cắt ngang đòn của boss (boss chỉ bị khựng khi phản đòn đúng lúc hoặc chí mạng).
- DEATH: phát hết khung, 0,12/khung.

### 5.3 Quỷ ít khung (Bael, Agares, Marbas, Samigina, Valefor, Vassago)

Mỗi chiêu 1–2 khung, dựng theo mẫu 3 pha bằng transform:

1. **Báo trước** (0,35–0,6): khung IDLE, co lại (scale Y 0,94), lùi 0,1–0,2 đơn vị, nháy viền đỏ.
2. **Ra đòn** (0,15–0,25): đổi sang khung chiêu, bật về (scale Y 1,05 rồi 1), lao theo hướng đòn bằng tween vị trí; hitbox bật đúng lúc đổi khung. Chiêu 2 khung: khung 1 làm báo trước, khung 2 làm ra đòn.
3. **Thu về** (0,4–0,6): giữ khung chiêu 0,2 rồi về IDLE, trong lúc này người chơi có cửa phản công.

Thêm: IDLE "thở" bằng scale Y 1↔1,02 chu kỳ 1,2 giây để tránh đứng đơ. WALK 1 khung (Marbas, Valefor): nhấp nhô vị trí Y 0,05 đơn vị theo bước. Vassago: lơ lửng sin 0,08 đơn vị chu kỳ 1,6 giây. Chết 1–2 khung: nháy trắng, giữ khung, mờ dần, phát VFX tro có sẵn.

### 5.4 Quy tắc chuyển trạng thái chung

- Mọi chuyển cảnh Animator: Has Exit Time tắt cho hành động người chơi (phản hồi ngay), Transition Duration 0 (sprite không blend được).
- Đổi hướng: lật bằng scale X = −1 ở gốc nhân vật, không lật ngay giữa khung ra đòn.
- Hit-stop: đóng băng Animator.speed = 0 cho cả người đánh và người bị đánh, không dùng Time.timeScale toàn cục (giữ UI và nhạc chạy).

## 6. Vấn đề chặn và việc cần tác giả quyết định

1. **Nhân vật chính có cánh, tóc vàng** (thiết kế: không cánh, tóc nâu xoăn). Chọn A: chấp nhận Main.png và sửa CLAUDE.md; hoặc B: rig từ MainComponent bỏ cánh, chấp nhận phong cách HD và băng bịt mắt; hoặc cấp sheet mới. Đổi màu tóc bằng shader cũng cần tác giả cho phép.
2. **Nhân vật chính thiếu khung:** lướt né, trúng đòn, chết, đỡ/phản đòn, uống bình máu, bắn Cung, gọi Hộ giá, Sách cấm, hồi sinh. Đề xuất bù bằng tween ở mục 5.1 chỉ là tạm.
3. **Không có vũ khí cầm tay và giáp mặc lên người.** Thiết kế muốn ngoại hình đổi theo áo và giày: không làm được với asset hiện có. Chỉ hiện trong túi đồ và shop.
4. **Thiếu Furcas** (boss demo tầng 1), **thiếu Paimon**, **thiếu quái nhỏ** có khung đi/đánh. Đề xuất cho demo: dùng Marbas (tầng 7) hoặc Amon làm boss thử, Barbatos làm quái tầm xa, chờ tác giả đồng ý.
5. **Sheet chuyển động không có alpha.** Phải tạo mặt nạ phái sinh (giữ nguyên màu từng pixel, chỉ thêm alpha) và để ở `unity/Assets/_Game/Art/Derived/`, không đụng `tham-khao/`. Nền lưới (Bael, Agares, Amon, Samigina) và nền trắng (BaelComponent) khó tách sạch, phải duyệt bằng mắt. Cần tác giả xác nhận việc tạo mặt nạ không vi phạm luật "cấm vẽ lại".
6. **Watermark đè hình:** Main ATTACK khung 6, Samigina FALLING, Marbas DEATH khung 3, 4 ô map. Không xóa được mà không vẽ lại: bỏ khung hoặc phủ VFX có sẵn.
7. **Map là tranh concept, không phải tileset,** có chữ "LEVEL xx" in sẵn và nhiều ô bố cục leo dọc. Chỉ dùng làm phông nền tĩnh với collider vô hình. PaimonMap sạch.
8. **Không có asset HUD, nút cảm ứng, joystick, icon bình máu, tro linh hồn, khung shop.** Bố cục kiểu Blasphemous mà tác giả muốn cần các hình này. Hỏi tác giả: cho phép UI hình học vẽ bằng code (vòng tròn, thanh đơn sắc), hay cấp gói UI. Khung chân dung có thể cắt đầu "Head - Neutral" từ MainComponent (nhưng có băng mắt, khác Main.png).
9. **Phong cách lệch:** sheet mảnh của nhân vật chính, Bael, Agares, Vassago là tranh HD; không trộn vào nhân vật pixel. Mật độ pixel nhân vật chính (~4,4) khác quỷ (~2–3).
10. **Tên bậc và vai trò vũ khí trên sheet khác thiết kế** (Cao cấp/Anh hùng/Truyền thuyết; Hộ pháp là khiên). Ánh xạ theo thứ tự, tên lấy từ file dịch.
11. Lệch nhỏ về hình dáng quỷ so với `72-con-quy.md` (Amon là khỉ đột chứ không phải sói, Samigina là hươu chứ không phải ngựa, Valefor mặt người chứ không phải đầu lừa). Không chặn kỹ thuật, báo để tác giả biết.

## 7. Quy trình đề xuất

1. **Manifest (làm tay, có script hỗ trợ):** với mỗi sheet, viết tệp JSON liệt kê hình chữ nhật từng khung, pivot, cờ lật, ghi chú (watermark, nhãn sát). Script Python (chỉ PIL) đọc lưới/ô, đề xuất bbox tự động bằng khác biệt màu so với nền, người duyệt sửa lại. Không ghi vào `tham-khao/`.
2. **Tạo mặt nạ alpha phái sinh** (sau khi tác giả đồng ý): khử nền bằng flood-fill từ mép ô với dung sai theo từng sheet và mô hình màu đường lưới; loại bóng đổ elip; xuất PNG RGBA cùng kích thước sheet vào `unity/Assets/_Game/Art/Derived/<Entity>/`. Giữ nguyên giá trị RGB của mọi pixel thuộc nhân vật; kiểm tra bằng script so sánh RGB trước/sau trên vùng alpha > 0 (phải bằng nhau 100%).
3. **Import Unity:** editor script đọc manifest, đặt TextureImporter (Point, None, Max Size, Multiple) và tạo SpriteMetaData (rect, pivot chuẩn hóa) bằng `ISpriteEditorDataProvider`. Sheet gốc trong `tham-khao/` có thể import song song để đối chiếu nhưng không bị ghi đè .meta nếu nằm ngoài `Assets/` (đề xuất: chỉ copy nguyên byte vào `Assets/_Game/Art/Source/`, kiểm tra hash giống gốc).
4. **AnimationClip sinh từ manifest:** mỗi động tác một clip, thời lượng khung theo mục 5, sự kiện Animation Event cho hitbox bật/tắt và hit-stop. Tween báo trước/ra đòn làm bằng curve transform trên đối tượng con "Visual" (không đụng gốc vật lý).
5. **Rig (chỉ Marbas, Valefor, có thể Samigina):** gói com.unity.2d.animation; mỗi mảnh là một Sprite riêng có pivot tại khớp, ghép trong prefab với xương Bone2D, không cần PSB. Dùng rig cho phần phụ (đuôi, bờm, áo choàng, hàm) chồng lên khung vẽ sẵn, hoặc rig toàn thân nếu tác giả muốn chuyển động mượt hơn. Không rig nhân vật chính trừ khi chọn phương án B.
6. **Duyệt:** mỗi clip xuất GIF xem trước, so cạnh sheet gốc (pivot không trôi, đường chân không nhảy, không méo tỉ lệ, không mất pixel). Reviewer chặn merge nếu lệch.

## 8. Đề xuất định dạng manifest cắt khung

Một tệp mỗi sheet, ví dụ `unity/Assets/_Game/Art/Manifests/hero_main.json`. Tọa độ theo pixel ảnh gốc, gốc **trên trái** (dễ đo bằng PIL); importer đổi sang gốc dưới trái của Unity.

```json
{
  "version": 1,
  "source": "tham-khao/MainChar/Main.png",
  "sourceSha256": "<hash tệp gốc, để phát hiện tệp bị thay>",
  "derivedAlpha": "unity/Assets/_Game/Art/Derived/Hero/Main_alpha.png",
  "entity": "hero",
  "ppu": 108,
  "filter": "point",
  "facing": "right",
  "frames": [
    {
      "name": "hero_idle_0",
      "rect": { "x": 413, "y": 137, "w": 341, "h": 250 },
      "pivotPx": { "x": 170, "y": 236 },
      "flipX": false,
      "notes": ""
    },
    {
      "name": "hero_attack_5",
      "rect": { "x": 2160, "y": 1190, "w": 340, "h": 234 },
      "pivotPx": { "x": 150, "y": 226 },
      "flipX": false,
      "notes": "watermark đè cánh phải; không dùng trong clip, giữ hero_attack_0 thay thế"
    }
  ],
  "clips": [
    {
      "name": "hero_attack_heavy",
      "loop": false,
      "frames": ["hero_attack_0", "hero_attack_1", "hero_attack_2", "hero_attack_3", "hero_attack_4", "hero_attack_0"],
      "durations": [0.10, 0.10, 0.08, 0.08, 0.06, 0.20],
      "events": [
        { "frame": 3, "type": "hitboxOn", "id": "slash" },
        { "frame": 4, "type": "cancelWindowOpen" },
        { "frame": 5, "type": "hitboxOff", "id": "slash" }
      ]
    }
  ]
}
```

Quy ước:

- `name`: `<thực thể>_<động tác>_<chỉ số từ 0>`, chữ thường, gạch dưới.
- `rect`: hình chữ nhật cắt trong ảnh gốc; các khung cùng động tác nên cùng `w`, `h` để pivot không trôi.
- `pivotPx`: tính từ góc trên trái của `rect`. Unity pivot = (`x`/`w`, 1 − `y`/`h`).
- `flipX`: dùng khi khung trong sheet nhìn ngược hướng chuẩn của thực thể (Vassago).
- `notes`: ghi watermark, nhãn sát, khung không dùng.
- Mảnh rig dùng cùng định dạng, thêm `"joint": "tail_base"` và `"parent": "torso"`.
- Số trong ví dụ trên là ước lượng từ lưới đo được, phải đo lại khi viết manifest thật. Chưa cắt tệp nào.
