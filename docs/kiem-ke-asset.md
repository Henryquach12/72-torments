# Kiểm kê tài liệu và asset: 72 Nỗi Thống Khổ (chuyển sang Unity)

Ngày lập: 19/12/2026. Người lập: Docs & Asset Indexer (chỉ đọc, không sửa gì trong `tham-khao/`).

Nguồn đã đọc hết: `CLAUDE.md`, `72-con-quy.md`, `balance.py` (đã chạy lại), `tham-khao/72-noi-thong-kho-thiet-ke.pdf` (trích chữ bằng pdftotext), 24 file PNG và 1 file JPG trong `tham-khao/` (đã xem từng ảnh, đo kích thước và kênh alpha bằng PIL 12.1.1).

Quy ước: **[THIẾU]** là luật tài liệu chưa có, cần tác giả quyết định. **[ĐỀ XUẤT]** là số còn ghi "đề xuất" trong tài liệu.

---

## 1. Tóm tắt luật cần cho lập trình

### 1.1 Đơn vị và hệ số độ hiếm

- Đơn vị: 1 đòn Kiếm dày bậc Thường, cùng cấp = 100 sát thương.
- 5 bậc: Thường, Hiếm, Sử thi, Huyền thoại, Cấm kỵ (chỉ số mảng 0..4).
- Hệ số Kiếm dày và Hộ giá: 1; 1,4; 1,8; 2,0; 2,2. Hệ số Cung: 1; 1,2; 1,4; 1,5; 1,6.
- Các bậc cộng dồn: bậc cao giữ hiệu ứng bậc thấp, trừ khi ghi "thay thế".
- Nút kỹ năng: luôn hiện. Bậc chưa có kỹ năng bấm thì nút xám, không bấm được, nhưng hiệu ứng tự động vẫn chạy.
- Giới hạn cứng: một đòn không vượt quá 10 vạch máu Paimon (chỉ là lưới an toàn).
- Thanh máu hiển thị bằng vạch, không hiện số.

### 1.2 Chảy máu và độc

| Hiệu ứng | Mỗi giây | Thời gian | Cộng dồn |
|---|---|---|---|
| Chảy máu | 15% một đòn Kiếm dày cùng bậc | 5 giây | Không; trúng lại chỉ làm mới thời gian |
| Độc | 10% một đòn Kiếm dày cùng bậc | 5 giây | Không; trúng lại chỉ làm mới thời gian |

Hai hiệu ứng tồn tại song song trên cùng một kẻ địch.

### 1.3 Kiếm dày

Cơ bản: 100 sát thương, 0,75 giây/đòn, chí mạng 25%, đòn chí mạng = 4,25 lần (425 ở bậc Thường, bằng 85% một đợt Hộ giá).

| Bậc | Hiệu ứng |
|---|---|
| Thường | Không có kỹ năng |
| Hiếm | Hồi máu theo đòn: cơ hội bắt đầu 25%, mỗi đòn hụt +1%, hồi được thì về 25%; mỗi lần 0,3% máu tối đa |
| Sử thi | Kỹ năng bấm: đập đất, sóng sát thương chạy ngang màn hình, đánh bật quái (boss không bị bật); 300% một đòn; hồi 8 giây **[ĐỀ XUẤT]** |
| Huyền thoại | Thêm kiếm ốm: mỗi đòn chém cả hai, kiếm ốm 75% sát thương, 25% gây chảy máu; Kiếm dày tạo xung kích đánh bật |
| Cấm kỵ | Chém nhanh hơn 10%, tầm xa hơn **[THIẾU: bao xa]**. Hồi máu thay bằng 75% khởi điểm, +1%/đòn hụt, 0,6% máu tối đa. Kỹ năng bấm (thay đập đất): 20 nhát trong 2 giây, khóa boss, tổng = 200% lượng sát thương Kiếm dày trong 2 giây, 70% chảy máu, hồi 12 giây |

### 1.4 Cung

Cơ bản theo tài liệu chính: 50 sát thương, 0,45 giây/phát, đứng yên khi bắn. Giữ bắn: tốc độ từ 60% lên 100% sau 1,5 giây, buông tay thì về 60%.
Đề xuất mới chưa chốt (ghi trong phần Ghi chú cho Claude): 0,3 giây/phát, 40 sát thương, khởi đầu 85% lên 100% sau 0,6 giây, tự nhắm quái phía trước.

| Bậc | Hiệu ứng |
|---|---|
| Thường | Không có kỹ năng |
| Hiếm | Tốc độ bắn +10% |
| Sử thi | Tự triệu hồi 1 quỷ nhỏ mỗi tầng: bắn cung tự nhắm boss, tốc độ 70%, mỗi phát 50% |
| Huyền thoại | Tốc độ +50% (thay +10%). Kỹ năng bấm: mưa tên 3 giây, tổng = 75% lượng Cung bắn được trong 3 giây, 100% gây độc, hồi 10 giây |
| Cấm kỵ | Tốc độ +100% (thay +50%). 50% gây độc mỗi phát. Thêm 1 quỷ lớn: tốc độ 70%, mỗi phát 100%, không làm khựng nhân vật. Mỗi 100 mũi của nhân vật, quỷ lớn bắn 1 mũi khổng lồ = 20 phát. Giữ bắn: mỗi 10 mũi +1% tốc độ, tối đa tổng +125%; buông tay về +100% |

### 1.5 Hộ giá

Cơ bản: không có đánh thường. Nút đánh gọi thanh gươm khổng lồ từ trời, 5 đợt sát thương lan toàn màn hình, tổng = 125% lượng Kiếm dày chém liên tục 15 giây không chí mạng = 2.500 ở bậc Thường (mỗi đợt 500). Boss chắc chắn trúng. Người chơi bất tử trong lúc triệu hồi. Hồi 15 giây, đồng hồ vẫn chạy khi đổi vũ khí. Hiệu ứng bị động luôn có tác dụng vì Hộ giá luôn nằm trong ô vũ khí.
Mặc định **[ĐỀ XUẤT]**: né hồi 0,8 giây, đổi vũ khí hồi 1 giây.

| Bậc | Hiệu ứng |
|---|---|
| Thường | Không có kỹ năng |
| Hiếm | Tốc độ di chuyển +10% |
| Sử thi | Né hồi 0,6 giây; hồi đổi vũ khí -20% |
| Huyền thoại | Gươm tạo mưa độc và máu, 75% gây độc và chảy máu. Di chuyển +15% (thay), né hồi 0,5 giây. Kỹ năng bấm: khiên máu 5 giây chặn 50% máu tối đa, hồi 20 giây |
| Cấm kỵ | Hồi đổi vũ khí -50% (thay). Gươm hồi 10 giây. Di chuyển +20%. Mỗi lần gươm trúng gây 3/5 hiệu ứng xấu ngẫu nhiên trong 10 giây. Kỹ năng bấm: khiên máu 5 giây chắc chắn chặn 1 đòn tất sát của Paimon, hồi 25 giây |

5 hiệu ứng xấu: Suy yếu (địch gây -20% sát thương), Chậm chạp (-25% di chuyển và ra đòn), Vỡ giáp (địch nhận +15%), Phong ấn (không dùng chiêu đặc biệt, không gọi quái), Mù lòa (25% đánh trượt).

### 1.6 DPS mô phỏng (đã chạy lại `balance.py`, khớp tài liệu)

| Bậc | Kiếm dày | Cung | Hộ giá cộng thêm | Tổng so với Thường |
|---|---|---|---|---|
| Thường | 242 | 111 | 167 | 1,00 |
| Hiếm | 338 | 147 | 233 | 1,40 |
| Sử thi | 502 | 231 | 300 | 1,97 |
| Huyền thoại | 784 | 400 | 346 | 2,77 |
| Cấm kỵ | 1.218 | 902 | 571 | 4,38 |

Paimon (cùng cấp): khoảng 402.428 máu, 1 vạch khoảng 2.012; chí mạng lớn nhất 935 (0,46 vạch). Hệ số tăng mỗi cấp: 1,1261.
Lưu ý: dòng đầu `balance.py` còn mảng hệ số cũ (1; 1,3; 1,7; 2,2; 2,8); số chốt nằm ở khối "ban chot". Code Unity phải lấy số chốt.

### 1.7 Sách cấm

- Luôn được trang bị. Lần đầu mở phải có màn giải thích cơ chế.
- Đốt máu để gọi quỷ đã thu phục; quỷ đánh boss thay người chơi. Mỗi con tốn 20% máu tối đa, làm tròn lên theo vạch **[ĐỀ XUẤT]**.
- Không được đốt xuống dưới 6 vạch. Tối đa 5 lần triệu hồi mỗi trận, mỗi lần gọi 1 hoặc nhiều con. Ví dụ: 12 vạch gọi 2 con, 24 vạch 3 con, 36 vạch 4 con.
- Máu đốt được trả khi hết trận; quỷ biến mất khi hết trận.
- Quỷ mang sức mạnh của tầng đang đánh, giữ mức máu như lúc thu phục.
- Boss (cả Paimon) ưu tiên đánh quỷ triệu hồi trước.
- Theo bố cục mới (CLAUDE.md, 19/12): **Sách cấm nằm trong Túi đồ, không có nút riêng.** Phần máu đã đốt hiện màu tím trên thanh máu.
- **[THIẾU]**: máu/sát thương cụ thể của quỷ triệu hồi; AI quỷ triệu hồi; "giữ nguyên mức máu như lúc thu phục" nghĩa là máu còn lại khi bị hạ hay máu tối đa.

### 1.8 Giáp và máu nhân vật

- Áo giáp cộng vạch máu theo bậc: +2, +4, +7, +11, +16. Giày cộng tốc độ: +5%, +10%, +15%, +20%, +30% **[ĐỀ XUẤT]**.
- Máu gốc 12 vạch (cấp 1) lên 20 vạch (cấp 666); tối đa 36 vạch với áo Cấm kỵ.
- Cấp tối đa 666; khoảng 9 cấp mỗi tầng; mỗi cấp +12,6% chỉ số.
- Mỗi bộ giáp đổi ngoại hình và có hiệu ứng riêng (ví dụ phản đòn, hồi máu khi diệt quái). **[THIẾU]**: danh sách hiệu ứng giáp cụ thể theo bậc.
- **[THIẾU]**: đường cong kinh nghiệm (XP mỗi cấp, XP mỗi quái/boss).

### 1.9 Bình máu, khiên, hồi sinh (chỉ có trong CLAUDE.md, không có trong PDF)

- Bình máu **[ĐỀ XUẤT]**: 3 bình mỗi tầng, mỗi bình hồi 35% máu tối đa, uống 0,55 giây, đi chậm khi uống. Thắp đèn xương mới thì đầy lại. "Chĩa Tàn Nhẫn" (cấm hồi máu, hậu quả sa ngã của Furcas trong bản demo web: cờ `noHeal`) chặn cả bình máu.
- Khiên **[ĐỀ XUẤT]**: bấm đúng lúc trong cửa sổ 0,22 giây để phản đòn: không mất máu, quái bị choáng, boss khựng 0,6 giây và nhận phản đòn 150% một đòn Kiếm dày. Giữ nút để đỡ phía trước: nhận 30% sát thương, đứng yên. Không đỡ được đòn tất sát. **[THIẾU]**: thời gian choáng quái, có tốn thể lực hay hồi chiêu không.
- Hồi sinh tại chỗ: tối đa 2 lần mỗi tầng; đầy máu trừ phần đã đốt cho Sách cấm; bất tử 2,5 giây; đẩy quái xung quanh ra. Địch và boss giữ nguyên máu. Hết lượt thì chơi lại từ đèn xương.
- Cảm giác đánh: hit-stop (bản demo: 0,09 giây đòn thường, 0,14 đòn thứ 3 chuỗi, 0,2 chí mạng), rung màn hình, hạt, âm thanh va chạm.

### 1.10 Boss, độ khó, rơi đồ

- Mỗi tầng khó gấp 3 tầng trước; người chơi cũng mạnh lên khoảng 3 lần mỗi tầng.
- Luật 2/3: máu boss = sát thương người chơi (đồ đúng tầng) gây ra trong 90 giây; sát thương boss đủ giết người chơi đứng yên trong 60 giây.
- Paimon: khó gấp 5 lần quỷ trước (máu x2,5, sát thương x2), 200 vạch máu, 4 giai đoạn x 50 vạch; quỷ triệu hồi còn 100%/75%/50%/25% máu tối đa theo giai đoạn; trận khoảng 4 phút.
- Boss giấu kín đến khi vào phòng boss. Sau boss là hội thoại cám dỗ nhiều lượt; thắng thì thu phục quỷ, thua thì mất tài nguyên, nhận hiệu ứng xấu hoặc đánh lại boss.
- Quay lại tầng cũ: quỷ đã thu phục thành boss mạnh hơn, tính theo đồ thật của người chơi; thưởng nhiều vũ khí, giáp, XP hơn.
- Tầng bắt đầu rơi theo bậc: Thường từ tầng 1, Hiếm từ 7, Sử thi từ 19, Huyền thoại từ 34, Cấm kỵ từ 57.
- **[THIẾU]**: thuộc tính quỷ (loại nào tăng/giảm vũ khí nào, debuff gì); chỉ số quái nhỏ; số quái mỗi phòng.

### 1.11 Loot, cửa hàng, tiền tệ, lưu game

| Chủ đề | Tài liệu nói gì | Còn thiếu (cần tác giả quyết) |
|---|---|---|
| Loot | Mỗi tầng nhặt tài nguyên, vũ khí, áo giáp; mốc tầng của từng bậc hiếm; cày lại tầng cũ được nhiều hơn | **[THIẾU]** tỉ lệ rơi theo bậc, ai rơi gì (quái/boss/rương), số món mỗi tầng, đồ trùng xử lý ra sao (bán, phân rã, cộng dồn), giới hạn túi, có cấp/chỉ số phụ cho từng món không |
| Cửa hàng | **Không có một dòng nào** trong CLAUDE.md hay PDF. Chỉ có trong yêu cầu mới: mở quầy bán sau mỗi tầng vượt qua | **[THIẾU]** bán món gì (bình máu, nâng bình, giáp, vũ khí, nâng bậc), giá, làm mới hàng mỗi tầng hay cố định, có bán lại đồ cho shop không, shop có ở tầng cày lại không, hàng giới hạn theo mốc bậc hiếm không |
| Tiền tệ | "Tro linh hồn" chỉ xuất hiện ở bố cục HUD (khung vàng giữa phía trên). Hội thoại cám dỗ có thể cướp sạch tài nguyên. Bản demo web có biến `ash` | **[THIẾU]** nguồn tro (quái, boss, phân rã đồ), lượng theo tầng, có mất khi chết không, có loại tiền thứ hai không |
| Lưu game | Tự lưu khi tạm dừng hoặc thoát; lưu tại điểm an toàn (đầu tầng, giữa các phòng, đèn xương); trong trận boss lưu trạng thái chính | Yêu cầu mới: JSON cục bộ trong `Application.persistentDataPath`, ghi nguyên tử + bản sao lưu. **[THIẾU]** "trạng thái chính" trong trận boss gồm gì; số khe lưu; có lưu giữa phòng khi đang có quái không |

---

## 2. Danh sách mâu thuẫn

### 2.1 Tài liệu với yêu cầu mới

1. **Engine:** CLAUDE.md và PDF ghi Godot 4; yêu cầu mới là Unity 100% C#. Theo yêu cầu mới.
2. **Bản đồ:** demo v2 (CLAUDE.md) là bản đồ leo dọc với nhảy đôi, bám tường, bật tường, bục sụp, bục trôi. Yêu cầu mới: tuyến tính theo trục ngang, chỉ có gờ đất hơi cao để nhảy né, không leo trèo. Các cơ chế bám tường, bật tường, bục trôi không còn phù hợp.
3. **Cửa hàng:** yêu cầu mới có shop sau mỗi tầng; tài liệu không có shop.
4. **Thứ tự tầng / demo:** tài liệu muốn demo tầng 1 với boss Furcas, nhưng không có asset Furcas (xem phần 4).
5. **Lưu game:** tài liệu không nói định dạng; yêu cầu mới chốt JSON + atomic write + backup. Không mâu thuẫn, chỉ là bổ sung.
6. **Bố cục nút:** CLAUDE.md (19/12) ghi cột 4 nút sát mép phải (Bình máu, Khiên, Kỹ năng, Lướt né), nút Đánh vừa, nút Nhảy to nhất dưới trái, Đổi vũ khí cạnh Đánh. Yêu cầu tác giả gửi coordinator sau đó mô tả khác: Lướt né dưới nút Đánh, Kỹ năng góc trên bên trái nút Đánh, Đổi vũ khí góc trên bên phải nút Đánh, kèm bình máu, khiên, túi đồ chứa Sách cấm và hiện cấp độ. Cần cập nhật CLAUDE.md theo yêu cầu mới nhất.

### 2.2 CLAUDE.md với PDF

PDF là bản cũ hơn của CLAUDE.md. Phần vũ khí, giáp, Paimon, độ khó, 72 quỷ giống hệt. Khác biệt:

- Phần "Chiến đấu và cảm giác" của PDF chỉ có: joystick, nút đánh, nút né, nút kỹ năng, nút đổi vũ khí. PDF **không có**: nút Nhảy, Bình máu, Khiên, hồi sinh tại chỗ, bố cục HUD kiểu Blasphemous, Túi đồ, Sách cấm nằm trong Túi đồ, tro linh hồn.
- PDF không có phần "Ghi chú cho Claude" (cố ý, do `make_pdf.py` bỏ đi), nên không có đề xuất Cung mới, không có ghi chú demo v2.
- CLAUDE.md nhúng 2 ảnh `tham-khao/vua-hao-quang-gai.png` và `tham-khao/vua-than-hinh.png`; PDF có chú thích 2 ảnh này. **Hai file này hiện không còn trong `tham-khao/`.**
- `72-con-quy.md` nói tranh poster chỉ để tham khảo, quỷ "sẽ được vẽ lại bằng pixel art", và con dấu nên "tự vẽ lại từ bản gốc". Điều này trái với quy tắc mới "cấm tự vẽ". Cần tác giả chốt: con dấu lấy từ đâu.
- CLAUDE.md ghi "Ảnh trong `tham-khao/` chỉ để tham khảo, không dùng trực tiếp trong game", trái với yêu cầu mới (asset trong `tham-khao/` là nguồn duy nhất được dùng). Cần cập nhật CLAUDE.md.

### 2.3 Tài liệu với asset thực tế

**Nhân vật chính (MainChar):**

| Mục | CLAUDE.md | Asset thực tế |
|---|---|---|
| Tên gọi | Vua Solomon thời trẻ | Tiêu đề sheet: "FALLEN ANGEL — SPRITE SHEET" |
| Cánh | **Không có cánh** | **Có đôi cánh lớn lông đen** ở mọi khung hình; MainComponent có 6 mảnh cánh riêng (gập, xòe, vỗ) và chùm lông |
| Tóc | Nâu, xoăn, dày, rối | **Vàng (blond)**, xoăn, dày |
| Mắt | Không con ngươi, vệt sáng trắng ngang mắt | Main.png: dải trắng ngang mắt (đọc được như vệt sáng). MainComponent: ghi rõ **"Blindfold"** (khăn bịt mắt có dải buộc) |
| Hào quang | Vòng trắng, nét sắc như vết cọ, hơi gai | Vòng elip trắng/vàng mảnh, nhẵn, phát sáng; không gai góc |
| Trang phục | Áo trắng rách + vải quấn hông và vắt qua người, lấm máu bụi | Chỉ có khố vải trắng quấn hông; không áo, không vắt qua vai, không vết máu |
| Vũ khí khi đánh | Kiếm dày, Cung, Hộ giá | Hàng ATTACK: kiếm ánh sáng hiện ra rồi chém thành vệt sáng; MainComponent ghi "ARMS & HANDS (STRICTLY NO SWORDS)", "VFX (UNARMED)". Không có tư thế bắn cung, không có Hộ giá |

Kết luận: asset nhân vật mâu thuẫn trực tiếp với 3 đặc điểm nhận diện mà CLAUDE.md yêu cầu luôn giữ (tóc nâu, vệt mắt sáng, không cánh). Vì cấm vẽ lại, cần tác giả chọn: chấp nhận thiết kế "thiên thần sa ngã" có cánh, tóc vàng (và sửa CLAUDE.md), hoặc cấp asset mới. Phương án kỹ thuật không vẽ lại: rig từ MainComponent và ẩn 2 cánh (bỏ lớp cánh), nhưng tóc vàng và khăn bịt mắt vẫn giữ nguyên.

**Vũ khí (Weapon.png):**

| Mục | Tài liệu | Asset |
|---|---|---|
| Tên bậc | Thường, Hiếm, Sử thi, Huyền thoại, Cấm kỵ | Cấp 1 Thường (Common), Cấp 2 **Cao cấp** (Uncommon), Cấp 3 **Hiếm** (Rare), Cấp 4 **Anh hùng** (Epic), Cấp 5 **Truyền thuyết** (Legendary) |
| Màu bậc | Không quy định | Xám, xanh lá, xanh dương, tím, vàng cam |
| Hộ giá | Thanh gươm khổng lồ cắm từ trời xuống | Hàng **"HỘ PHÁP (Guardian Shield / Aegis)"**: 5 tấm khiên. Không có hình gươm khổng lồ |
| Kiếm ốm | Vũ khí phụ ở bậc Huyền thoại của Kiếm dày | Có hàng riêng "Kiếm thường / Ốm dài" đủ 5 bậc |
| Giáp | Áo giáp + **Giày** | Áo giáp + **Chân giáp** (greaves và ủng giáp) |
| Sách cấm | Một quyển duy nhất | Có 1 hình "Quyển sách cấm", nền khói tím |

Phải ánh xạ theo **cột** (cột 1..5 = bậc 0..4), không theo chữ trên ảnh, vì chữ "Hiếm" trên ảnh nằm ở cột 3 còn trong tài liệu Hiếm là bậc 2. Tấm khiên "Hộ pháp" có thể dùng làm biểu tượng ô vũ khí Hộ giá hoặc biểu tượng nút Khiên, nhưng cần tác giả quyết.

**Quỷ (72Demon):** so với mô tả trong `72-con-quy.md`:

| Quỷ | Mô tả trong tài liệu | Asset | Đánh giá |
|---|---|---|---|
| Agares | Ông già trên lưng cá sấu | Người cưỡi cá sấu, kèm chim ưng, đội vương miện sừng; trông trung niên | Khớp phần lớn |
| Amon | Sói đuôi rắn phun lửa | **Khỉ đột đen đeo kính bảo hộ**, đuôi rắn vảy; phun axit, tia mắt | Lệch (không phải sói, không phun lửa) |
| Bael | Ba đầu (cóc, người, mèo) | Đầu người đội vương miện + đầu mèo đen + đầu cóc trên thân nhện | Khớp |
| Barbatos | Hiểu tiếng muông thú; kho báu bị yểm | Cung thủ tai nhọn (elf), mũ lông, áo xanh | Chấp nhận được, nhưng tài liệu gợi ý boss cung thủ là Leraje (tầng 21) |
| Marbas | Sư tử lớn | Chiến binh sư tử mặc giáp, vác cột đá, có khiên | Khớp |
| Samigina | Ngựa nhỏ | **Người đầu hươu** (gạc), áo choàng nâu, gậy phép (druid) | Lệch |
| Valefor | Sư tử đầu lừa | Thân sư tử, **mặt người** bờm dài, đuôi đốt bọ cạp | Lệch (không có đầu lừa) |
| Vassago | Không tả hình dạng | Bộ xương có sừng, áo choàng, khối ruột/xúc tu ở thân | Hợp hình, nhưng xem mục máu me bên dưới |

**Mức máu me:** tài liệu cấm nội tạng và cảnh mổ xẻ. Vassago có "Entrail Thrust", khối ruột ở thân, "Sinew Slash"; Valefor có đầu bị thương chảy máu và "Blood Splatter". Cần tác giả xác nhận có giữ không (không được vẽ lại để giảm).

**Cách chết:** tài liệu muốn quỷ tan thành tro/khói. Asset: Amon, Barbatos nổ thành than lửa; Marbas, Valefor vỡ thành bụi đất; Bael thành tro và xương; Vassago còn bộ xương; Agares nằm gục kèm khói tím. Đại thể vẫn hợp.

**Bản đồ:** tài liệu muốn mỗi tầng theo tội lỗi của quỷ (ví dụ Say sưa có rượu và thịt thối). Asset bản đồ đánh số "LEVEL 01..22" và "BOSS LEVEL" theo chủ đề chung (dung nham, hầm ngục, nghĩa địa, nhà máy), không gắn với tội lỗi; có thang leo, bục treo xích, bục nổi: là cảnh kiểu platformer leo trèo, trái với yêu cầu tuyến tính. Không có "tường, sàn như thịt sống, gân máu" như tài liệu mô tả (trừ PaimonMap tông thịt đỏ).

**Watermark:** gần như mọi ảnh (trừ PaimonMap và poster) có biểu tượng ngôi sao 4 cánh màu xám (dấu của công cụ tạo ảnh) ở góc dưới phải. Ở Main.png nó **đè lên khung ATTACK thứ 6**. Ở Weapon.png nó đè lên chữ "Chân giáp" cấp 5; ở Valefor, Vassago, Agares, Barbatos, Marbas nó nằm cạnh/đè lên khung chết; ở Samigina nó đè lên khung FALLING. Khi cắt sprite phải né hoặc bỏ các khung đó, không được tô xóa (vì là sửa ảnh).

**Pixel art:** chỉ PaimonMap là pixel art thật (32 màu, phóng đúng 3 lần từ 384x192). Toàn bộ ảnh còn lại là ảnh "phong cách pixel" có hàng chục nghìn màu (20.000 đến 230.000 màu), không có lưới điểm ảnh đều. Trong Unity nên đặt Filter Mode Bilinear hoặc Point tùy thử, không thể trích ra lưới pixel chuẩn. Kích thước nhân vật trong các khung cũng không đồng đều giữa các ô.

---

## 3. Bảng chỉ mục asset

Ký hiệu nền: **Trong suốt** = có alpha thật (đo % điểm ảnh alpha = 0). **Đục** = alpha 255 toàn ảnh (0% trong suốt), cần cắt và tách nền.
Tất cả ảnh demon và nhân vật là **sheet khái niệm có nhãn chữ**, không phải sprite sheet chia ô đều. Muốn dùng phải cắt thủ công từng khung (Sprite Editor, Slice thủ công hoặc Automatic có chỉnh tay), đặt pivot ở chân, và với ảnh nền đục còn phải xử lý nền (đây là việc của meta/import, không phải vẽ lại; cần hội ý cách tách nền vì tách nền cũng là chỉnh pixel).

### 3.1 Nhân vật chính và vật phẩm

| File | Kích thước | Nền | Nội dung | Dùng được ngay? | Ánh xạ |
|---|---|---|---|---|---|
| `MainChar/Main.png` | 2688x1512, RGB | **Đục**, nền tím than đậm có viền khung trang trí, đường lưới ô, nhãn chữ bên trái, tiêu đề | Lưới 5 hàng x 6 cột = **30 khung**. Ô khoảng 348x258 px (cột khung từ x≈408 đến ≈2500, hàng từ y≈133 đến ≈1425). Hàng: IDLE (6, nhìn chéo 3/4 chính diện), WALK (6, quay phải), RUN (6, quay phải), JUMP (6: ngồi lấy đà, bật, bay xòe cánh x2, rơi, tiếp đất), ATTACK (6: thủ, kiếm sáng hiện, vung, chém vệt sáng, đâm vệt sáng, thu về). Watermark đè khung ATTACK 6 | Gần nhất với sprite sheet thật (lưới đều), nhưng nền đục, không có alpha | Nhân vật chính: idle, walk, run, jump, đòn đánh thường (Kiếm dày tạm) |
| `MainChar/MainComponent.png` | 1344x756, RGBA | Trong suốt 73%; nhãn chữ và khung nét đứt là điểm ảnh đục | Sheet mảnh để rig: 1 hình mẫu idle; đầu x3 (thẳng, nghiêng/hành động, nghiêng ngang) đều bịt mắt; hào quang x3 góc nhìn; khăn bịt mắt + đuôi tóc; cánh x6 (trái/phải x gập, xòe, vỗ) + chùm lông; thân trên, bụng, khố quấn, 4 vạt vải bay; tay trái x4, tay phải x3-4, bàn tay rời x4; chân trái x4, chân phải x4, khớp gối/bàn chân x4; VFX: luồng sáng từ tay, vệt sáng, gió x2, bụi x2, tia sáng, lông rơi, vòng hào quang sáng. Tổng khoảng 55 mảnh | Không, cần cắt từng mảnh để rig bằng 2D Animation (bone) | Rig nhân vật chính để tạo thêm động tác (lướt, bị đánh, chết, đỡ, uống bình) từ mảnh gốc |
| `MainChar/Weapon.png` | 1344x756, RGBA | Trong suốt 67%; tiêu đề, nhãn bậc và nhãn hàng là điểm ảnh đục | Bảng 5 cột bậc x 5 hàng: Kiếm dày x5, Kiếm thường/ốm dài x5, Cung x5, Hộ pháp (khiên) x5, Bộ giáp (áo giáp + chân giáp) x5 cặp = 10 hình; thêm 1 Quyển sách cấm. Tổng **31 biểu tượng**. Bậc 3-5 có quầng sáng màu | Không, cắt từng biểu tượng (giữ quầng sáng trong khung cắt) | Biểu tượng vật phẩm cho túi đồ, shop, ô vũ khí HUD, vật phẩm rơi. Xem mục 2.3 về tên bậc và Hộ pháp |

### 3.2 Tám con quỷ (boss)

| Quỷ | Tầng | Cấp | Tội lỗi | Boss lớn (★) |
|---|---|---|---|---|
| Marbas | 7 | Thống lĩnh | Ác ý | Không |
| Samigina | 19 | Hầu tước | Không hối cải | Không |
| Amon | 20 | Hầu tước | Thù dai | Không |
| Agares | 34 | Công tước | Hèn nhát | Không |
| Valefor | 35 | Công tước | Đồng lõa | Không |
| Barbatos | 36 | Công tước | Soi mói | Không |
| Vassago | 57 | Hoàng tử | Chối bỏ số phận | Không |
| Bael | 71 | Vua | Thờ ngẫu tượng | Có |

Ghi chú: 8 con này là số 1 đến 8 trong sách Ars Goetia (đúng hàng đầu poster), không phải 8 tầng đầu game. Tầng có asset thấp nhất là tầng 7 (Marbas).

| File | Kích thước | Nền | Bố cục và chiêu (số khung) | Dùng được ngay? |
|---|---|---|---|---|
| `72Demon/Agares/Agares.png` | 1344x756 | **Đục**, nền xanh xám kẻ ô kiểu bản vẽ, khung tiêu đề "BOSS MOVESET: AGARES THE BEAST RIDER", nhãn số | Lưới 5x3 = **15 tư thế, mỗi chiêu 1 khung**: 01 Idle Stance, 02 Charge, 03 Falcon Strike, 04 Tail Whip, 05 Seismic Slam, 06 Cursed Beam, 07 Vicious Snap, 08 Berserk Roar, 09 Spurred Sweep, 10 Swamp Submerge, 11 Falcon Swoop, 12 Ultimate: Doomstorm, 13 Wounded/Stagger, 14 Defeat: Crash, 15 Death: Final Fall | Không. Mỗi chiêu chỉ 1 khung, là tư thế khóa (key pose); cần rig từ sheet mảnh để có chuyển động |
| `72Demon/Agares/AgaresComponent.png` | 1344x756 | Trong suốt 68% (RGB ẩn là nền xám lốm đốm; một phần bán trong suốt 12%) | Người cưỡi: đầu x3, thân + áo, áo choàng x3, tay và bàn tay khoảng 12, chân x4, phụ kiện (vương miện, dây cương, phép tím) khoảng 6; Chim ưng: thân x2, torso, bổ nhào, cánh trái/phải, móng, vệt bổ nhào; Cá sấu: đầu trên, hàm dưới x2, mắt, lưỡi, răng, thân có yên, 4 chân + chân rời, đuôi gốc, đuôi giữa, đuôi chùy gai x2-3; Đạo cụ và FX: giáo và roi, phép tím x4, vệt roi nước x3, bụi đá x3. Khoảng 60 mảnh | Không, cần cắt để rig |
| `72Demon/Amon/Amon.png` | 1376x768 | **Đục**, nền đen xám, mỗi khung có ô kẻ lưới | Theo hàng, có nhãn: IDLE (4), WALK/CRAWL (4), CLAW SWIPE (4), ACID SPIT (3 khung + 2 đạn axit xanh/tím), LUNGE/LEAP (4), TAIL SLAM (4), TAIL SWEEP (5), EYE BEAM (5), HURT (3), DEATH/DESTRUCTION (8). Khoảng **44 khung** | Gần với sprite sheet thật nhất trong nhóm quỷ (nhiều khung/chiêu), nhưng ô không đều kích thước và nền đục |
| `72Demon/Amon/AmonComponent.png` | 1318x736 | Trong suốt 69% | Hình mẫu idle; đầu x4 (thường, há miệng, tia mắt, bị đánh), hàm dưới, kính; thân trên, bụng, gốc đuôi; tay trái/phải x3, móng rời x4; đuôi x5; VFX: vệt cào, axit xanh/tím, tia mắt x2, quét đuôi, bụi, va chạm, nổ chết x3. Khoảng 35 mảnh | Không, cần cắt |
| `72Demon/Bael/Bael.png` | 1344x756 | **Đục**, nền xanh xám kẻ ô | Theo nhóm có nhãn: IDLE (1), ROAR (2 + vệt sóng âm), CAT CLAW SWIPE (2), TOAD ACID SPIT (1), CROWN BEAM (1), GROUND SLAM (2), SPIDER LEAP (2), TOXIC MIST (1), WEB TRAP (2), SUMMON (2, có nhện và ruồi con), HURT/DAMAGED (2, nhuộm đỏ), DEATH/DEFEAT (2: đống tro cháy, xương và khói). Khoảng **20 khung** | Không, chỉ có key pose |
| `72Demon/Bael/BaelComponent.png` | 1344x756 | **Đục, nền trắng** (0% trong suốt), có tiêu đề "BAEL — 2D GAME RIGGING SPRITE SHEET" và khung bo tròn, nhãn dưới mỗi mảnh | Vương miện x4; đầu người x5 (thường, gầm, phóng tia, nhăn, tia vương miện); đầu mèo x2, tay/vuốt mèo x6; đầu cóc x3, lưỡi x2, axit x2; thân nhện x3, chân L1-L4, R1-R4, khớp chân x3, nhện/ruồi con x3; FX: sóng âm, axit, tia tím, sương độc, mạng nhện x2, hào quang triệu hồi, mặt nháy đỏ, tia va chạm, tro, xương. Khoảng 50 mảnh | Không. Nền trắng đục khiến phải tách nền trước khi dùng |
| `72Demon/Barbatos/Barbatos.png` | 1376x768 | **Đục**, nền xám than chia thành ô viền tối | IDLE (4), WALK (4), MELEE SWING (4), RAPID SHOT (4 + mũi tên bay), SKY RAIN (2 + mưa tên), SPLIT SHOT (4), KICK/STOMP (2), LEAP ATTACK (2), DODGE/DASH (3), TAUNT/ROAR (3), HURT (2), DEATH (3). Khoảng **37 khung** | Gần sprite sheet; nền đục, ô không đều |
| `72Demon/Barbatos/BarbatosComponent.png` | 1318x736 | Trong suốt 77% | Hình mẫu idle; đầu x4, mũ, tóc và tai; áo, thắt lưng, áo choàng x3, ống tên x3; cung x3, tay trái x3, tay phải x3, bàn tay x3, mũi tên/đạn x5; chân trái/phải, chân đá, ủng; VFX: vệt chém x2, lửa mũi tên, mưa tên, tên chẻ, bụi dậm, lửa tím, vệt lướt x2, than chết x3. Khoảng 45 mảnh | Không, cần cắt |
| `72Demon/Marbas/Marbas.png` | 1376x768 | **Đục**, nền xám than, không kẻ ô; nhãn Anh + phụ đề Việt (Vồ vuốt, Tông khiên, Đại chấn, Bắn luồng, Chống đỡ, Bị trúng đòn, Tử trận) | IDLE, WALK, ROAR, PILLAR SLAM, PILLAR SWEEP, CLAW SLASH, SHIELD CHARGE, EARTHQUAKE, ENERGY BLAST, DEFEND, HURT (mỗi chiêu 1 khung), DEATH (3 khung: gục, gục sâu, tan bụi). **14 khung** | Không, chỉ key pose |
| `72Demon/Marbas/MarbasComponent.png` | 1318x736 | Trong suốt 68% | Hình mẫu idle; đầu x3, hàm, bờm x3, tai; giáp ngực, vai trái/phải, đai, tấm đùi x2; tay x7, chân x6, đuôi x2; cột đá x5 (nằm, đứng, gãy, mảnh vỡ), khiên x3; VFX: sóng gầm, vệt cào x2, vệt sáng, luồng năng lượng, bụi x3, va chạm. Khoảng 40 mảnh | Không, cần cắt |
| `72Demon/Samigina/Samigina.png` | 1376x768 | **Đục**, nền xám than kẻ ô | IDLE (1), WALK (3), CHARGE (1), SLAM (2), SWIPE (1), SPELL (1 + cầu lửa), DEFEND (2), DASH (1), SPIN ATTACK (3), JUMP SLAM (2), VINE STRIKE (2), ENCHANT (1), COUNTER (2), FALLING (1, bị watermark đè). Khoảng **23 khung**. **Không có HURT, không có DEATH** (chỉ có FALLING) | Không |
| `72Demon/Samigina/Pasted image.png` (tên file lạ) | 1318x736 | Trong suốt 70% | Sheet mảnh của Samigina: hình mẫu idle; đầu x3, gạc x2 (thường, phát sáng), tai, cổ áo lá x3; thân trên, hông, áo choàng x3, váy; tay x4, chân x4; gậy x4 + dây leo; VFX: vệt quét, dây leo, phép xanh, lửa, khiên sáng, bụi. Khoảng 35 mảnh | Không, cần cắt. Tên file nên được ánh xạ bằng bảng tra trong code/meta, không đổi tên file gốc |
| `72Demon/Valefor/Valefor.png` | 1376x768 | **Đục**, nền xanh đen tối; nhãn Anh + Việt | IDLE (Đứng chờ), WALK (Bước đi), CHARGE (Lao tới), CLAW SWIPE (Cào - cận chiến), BITE/SNAP (Cắn - cận chiến), GROUND SLAM (Dậm đất), TAIL SPIKES (Phóng gai - tầm xa), SONIC SCREAM (Gầm sóng âm - tầm xa), JUMP ATTACK (Nhảy vồ), HURT (Bị thương) mỗi chiêu 1 khung; DEATH Sequence 4 bước. **14 khung** | Không, chỉ key pose |
| `72Demon/Valefor/ValeforComponent.png` | 1318x736 | Trong suốt 74% | Hình mẫu idle; đầu x4, hàm, bờm x3; thân trước, giữa, sau; chân x4, bàn chân rời x3; đuôi gốc, đốt đuôi x2, ngòi x2, gai x2; VFX: vệt cào, sóng âm, gai bay, đất vỡ, máu bắn, xương và đất. Khoảng 30 mảnh | Không, cần cắt |
| `72Demon/Vassago/Vassago.png` | 1344x756 | **Đục**, nền xanh xám, tiêu đề "PRINCE VASSAGO - BOSS MOVESET SHEET", khung ô và mũi tên nối | Lưới 4x3 = **12 khung, mỗi chiêu 1 khung**: Idle, Roar/Taunt, Sinew Slash, Entrail Thrust, Dark Magic Cast, Ground Slam, Teleport/Shadow Dash (2 bóng trong 1 ô), Stagger/Damage, Summon Horns Blast, Enraged Phase 2, Death (Phase 1), Death (Final Collapse) | Không. Có sẵn khái niệm 2 giai đoạn (Enraged Phase 2) |
| `72Demon/Vassago/VassagoComponenet.png` (sai chính tả) | 1344x756 | Trong suốt 70% | Hình mẫu idle; đầu x6 (thường, gầm, nổi điên, sừng phóng sét, sọ bị đánh, hàm), mũ trùm x3; xương sườn, áo chính, áo choàng, áo trong; tay trái/phải + tay áo, bàn tay x3; khối ruột, xúc tu A-E, khối xúc tu phase 2; gậy x2, giáo ruột; VFX: vệt gân, cầu tối x3, đập đất, máu, dịch chuyển bóng x4, sét sừng, xương sụp. Khoảng 45 mảnh | Không, cần cắt |

### 3.3 Bản đồ và poster

| File | Kích thước | Nền | Nội dung | Dùng được ngay? | Ánh xạ đề xuất |
|---|---|---|---|---|---|
| `Map/Tạo_hình_map_địa_ngục_e71a0b83.png` | 1376x768 | Đục | Lưới 3x2 = 6 cảnh, mỗi ô khoảng 452x378, nhãn góc trên trái: LEVEL 01 (dung nham, bục treo, thang), LEVEL 02 (bục treo xích, cầu đá gãy), LEVEL 03 (hầm ngục gạch, lồng treo, thang, cầu thang), **LEVEL 01 lần nữa** (cửa đá có chữ đỏ, hàng rào, xương), LEVEL 04 (sảnh gothic, bàn thờ), LEVEL 05 (đỉnh đá có ngai) | Không. Là tranh khái niệm phẳng một lớp, có chữ nhãn trong ảnh, không phải tileset, không có lớp parallax | Nền tham khảo/nền xa cho tầng. Nhãn LEVEL trùng 01 |
| `Map/Tạo_thêm_mẫu_mới_thiết_a913689b.png` | 1376x768 | Đục | 6 cảnh: LEVEL 06 (lò đúc bánh răng), 07 (hang xương sườn, bục treo), 08 (thư viện gothic), 09 (cống ngập nước xanh, rương), 10 (cổng sọ, cầu), 11 (vòng triệu hồi trên đá nứt dung nham) | Như trên | LEVEL 09 hợp tầng Tuyệt vọng/ngập nước; LEVEL 08 hợp quỷ dạy học (Morax, Paimon) |
| `Map/Tạo_thêm_5_map_0777fcc4.png` | 1376x768 | Đục | 6 cảnh: LEVEL 12 (hang tinh thể tím, xương rồng), 13 (nghĩa địa, cầu đá), 14 (nhà máy ống dung nham), 15 (xương rồng trên cầu, tháp sét), 16 (cổng đỏ, chữ rune, rễ cây), **BOSS LEVEL** (ngai lửa, bóng quỷ khổng lồ, sét) | Như trên | BOSS LEVEL làm nền phòng boss chung; 13 hợp Bifrons (báng bổ người chết) |
| `Map/Creating_six_linear_game_maps_d749bbba.png` | 1376x768 | Đục | 6 cảnh: LEVEL 17 (mỏ, xe goòng, giàn gỗ), 18 (cầu treo, lồng, đảo nổi), 19 (sảnh cột vỡ, gai tinh thể), 20 (thành lũy, cầu vòm), 21 (núi lửa, xương thú, cây chết), 22 (cổng xoáy đỏ hình đầu quỷ, thác dung nham) | Như trên | Tên file nói "linear" nhưng cảnh vẫn có bục nổi, cầu treo |
| `Map/PaimonMap.png` | 1152x576 | Đục | Một cảnh duy nhất không nhãn: 2 tượng nữ khổng lồ quấn vải, cột gãy, hố đen giữa, đá và lửa, núi đỏ cam phía sau. **Pixel art thật: 32 màu, phóng đúng 3 lần** từ 384x192. Không có watermark | Dùng được làm nền phòng boss Paimon (Point filter, PPU tương ứng); vẫn là một lớp phẳng | Nền đấu trường Paimon (tầng 72) |
| `72-quy-poster.jpg` | 1080x1551, JPG | Đục, nền giấy cũ | Poster "The 72 Demon of Solomon": lưới 8 cột x 9 hàng = 72 hình mực đen kèm con dấu đỏ và tên | Không dùng trong game (tài liệu ghi chỉ tham khảo hình dáng; ảnh JPG nén, độ phân giải thấp) | Tham khảo con dấu và hình dáng quỷ; cần tác giả quyết có được cắt con dấu từ đây không |
| `72-noi-thong-kho-thiet-ke.pdf` | 19 trang chữ | | Bản PDF cũ của thiết kế (xem 2.2) | | Tài liệu |

---

## 4. Thiếu asset (chỉ liệt kê, không đề xuất vẽ)

**Boss và quỷ**
- Furcas (tầng 1, boss ★ của bản demo): không có.
- Paimon (tầng 72, boss cuối): chỉ có bản đồ, không có nhân vật.
- 62 quỷ còn lại ngoài 8 con trên: không có. Trong 12 boss ★, chỉ có Bael.
- Quỷ triệu hồi của Sách cấm: có thể dùng lại sprite boss đã thu phục, nhưng không có bản thu nhỏ hay bản "biến dạng" cho chế độ cày lại.
- Quỷ nhỏ đi theo của Cung (Sử thi) và quỷ lớn (Cấm kỵ): không có.
- Quái nhỏ (mob) của các phòng: **không có một con nào**. Chỉ có nhện con và ruồi trong sheet Bael (mảnh rất nhỏ, không có động tác).

**Nhân vật chính**
- Không có động tác: lướt né, bị đánh, chết, hồi sinh, đỡ/phản đòn bằng khiên, uống bình máu, bắn cung, gọi Hộ giá, đọc Sách cấm, rơi (tách riêng), tiếp đất trên gờ.
- Không có ngoại hình theo giáp/giày (tài liệu yêu cầu mỗi bộ đổi ngoại hình); Weapon.png chỉ có biểu tượng giáp, không có sprite mặc trên người.
- Không có hình kiếm dày/cung cầm trên tay ở dạng sprite theo động tác (chỉ có biểu tượng ở Weapon.png và kiếm sáng trong hàng ATTACK).

**Vũ khí, hiệu ứng, vật phẩm**
- Thanh gươm khổng lồ của Hộ giá cắm từ trời, mưa độc và máu, khiên máu: không có.
- Mưa tên của người chơi, mũi tên khổng lồ: không có (chỉ có mưa tên của Barbatos).
- Bình máu, khiên (vật phẩm/nút): không có. Tro linh hồn (biểu tượng tiền): không có. Đèn xương (điểm lưu): không có. Rương, vật phẩm rơi trên đất: không có (chỉ có rương vẽ chết trong nền LEVEL 09).
- Con dấu (sigil) của quỷ dạng dùng được: không có (chỉ có trong poster JPG).
- Hiệu ứng chảy máu, độc, 5 hiệu ứng xấu, chí mạng, hit-spark của người chơi: không có riêng (có vài FX trong sheet quỷ).

**Giao diện**
- HUD: khung chân dung tròn viền vàng, thanh máu vạch, thanh kỹ năng xanh, hàng bình máu, ô vũ khí, khung tro linh hồn, thanh máu boss: không có.
- Nút cảm ứng viền đồng, joystick ảo: không có.
- Túi đồ, màn Sách cấm, giao diện cửa hàng, hộp thoại cám dỗ, menu tạm dừng, màn chọn tầng, màn hình tiêu đề: không có.
- Font chữ có dấu tiếng Việt: không có.

**Bản đồ**
- Không có tileset, không có tile nền đất/gờ đất có va chạm, không có lớp parallax tách rời. Tất cả bản đồ (trừ PaimonMap) là tranh khái niệm 6 ô có chữ nhãn.
- Không có cảnh nào cho tầng 23 đến 71 (chỉ có LEVEL 01–22, BOSS LEVEL, Paimon), và các cảnh không gắn với tội lỗi tầng.
- Không có bẫy (gai, cưa) và đạo cụ màn chơi dạng sprite riêng.

**Âm thanh:** không có file âm thanh nào trong `tham-khao/`.

**File được tài liệu nhắc tới nhưng không tồn tại:** `tham-khao/vua-hao-quang-gai.png`, `tham-khao/vua-than-hinh.png`.

---

## 5. Bổ sung 19/12/2026 (MainChar)

Tác giả thêm 8 sheet mới vào `tham-khao/MainChar/`. **`Weapon.png` đã bị xóa** (thay bằng `Vukhi.png`); mọi chỗ nhắc `Weapon.png` ở mục 2.3, 3.1, `danh-gia-animation.md` và `ke-hoach.md` nay hiểu là `Vukhi.png`.

Thước đo tỉ lệ: chiều cao từ đỉnh vòng hào quang tới gót chân, và bề rộng vòng hào quang, so với khung idle của `Main.png` (238 px, vòng 53 px, PPU 108). PPU mới được chọn để nhân vật cao bằng nhau trong game (sai số ước lượng khoảng ±5%).

| File | Kích thước, nền | Khung, nhãn | Watermark | Cỡ nhân vật | PPU |
|---|---|---|---|---|---|
| `Kiemday.png` | 1376×768, RGBA nhưng **đục** (alpha 255 toàn ảnh), nền tím than chuyển màu, lưới ô | 7 khung: READY, HORIZONTAL SLASH, UPWARD DIAGONAL SLASH, JUMP PREP (hàng 1); JUMP PREP, HEAVY DOWNWARD SLAM (ô rộng), 360-DEGREE SPIN CLEAVE (ô rộng). Nhãn chữ dưới ô | Đè góc dưới phải ô SPIN (x 1222–1275, y 614–665), **không chạm nhân vật** | ~175 px, vòng 44 px (khoảng 0,8 lần Main) | 86 |
| `cung.png` | 1376×768, đục, lưới 6 cột × 3 hàng (chỉ hàng giữa có hình) | 6 khung: DRAW, QUICK SHOT, CHARGING, PIERCING SHOT, BACKSTEP SHOT, ARROW RAIN. Mưa tên vượt lên ô trống phía trên, cắt ngang đường kẻ y 290. Cánh của PIERCING SHOT lấn sang ô CHARGING, tia sáng PIERCING lấn sang ô BACKSTEP | Nằm trong ô trống hàng dưới, không chạm hình | ~125 px, vòng 29 px (khoảng 0,53 lần) | 58 |
| `Hophap.png` | 1376×768, đục, lưới 6 cột | CAST 1–6 (quả cầu tím; khung 4–5 có lửa tím lớn, khung 5 có cánh lửa) | Ô trống dưới khung 6, không chạm hình | ~162 px, vòng 35 px (khoảng 0,67 lần) | 72 |
| `Sachcam.png` | 1376×768, đục, 1 hàng ô | SUMMON (GRIMOIRE) 6 khung: sách, chữ rune bay, vòng phép, bóng quỷ trồi lên, quỷ hiện hình. Quỷ ở khung 5–6 **đè lên nhân vật** (vẽ chung, không tách được) | Góc dưới phải, ngoài ô | ~134 px, vòng 30 px (khoảng 0,56 lần) | 61 |
| `Thanhkiemtrieuhoituhopahp.png` | 1376×768, đục, 1 hàng ô | GREATSWORD PLUNGE 6 khung: khe nứt (rift), gươm rơi ×2, va chạm, khói, lửa tím đỏ. Gươm và vệt sáng vượt lên trên đường kẻ ô; khe nứt lớn phía trên trải từ x 160 tới 610, đè lên vùng trên khung 1 và 2 | Ô trống dưới, không chạm hình | Gươm cao ~300 px (không có người trong sheet) | 72 (tạm, chỉnh trong Unity) |
| `CompleteMoveset.png` | 1376×768, đục, lưới 6 cột × 5 hàng, nhãn hàng bên trái | IDLE (6), WALK/RUN (6, dùng chung), JUMP + DASH/DODGE (6: ngồi bật, lướt có vệt gió, xòe cánh, lướt trên không có vệt chém, rơi, chạy/tiếp đất), HURT + DEATH (2 + 4), BLOCK + HEAL (thủ, phản đòn có khiên sáng, giữ khiên, uống bình, lửa hồi máu đỏ, hồi phục). 30 khung | **Chạm mép cánh phải** của khung cuối (HEAL 6) ở x 1226–1229, y 636–641 | ~121 px, vòng 27 px (khoảng 0,51 lần) | 55 |
| `Vukhi.png` | 1376×768, **đục** (không có alpha thật, alpha 255 toàn ảnh), nền xanh than phẳng, tiêu đề và nhãn chữ | 31 biểu tượng: Kiếm dày ×5, Kiếm thường/ốm dài ×5, Cung ×5, **Quả cầu (Magic Orbs) ×5**, Bộ giáp (Áo giáp + Chân giáp) ×5 cặp, Quyển sách cấm ×1 | Đè chữ "Chân Giáp" bậc 5 và sát mép trái chân giáp bậc 5 (x 1222–1275, y 613–665) | Biểu tượng 60–200 px | 100 |
| `MainAndWeapon.png` | 1318×736, **alpha thật** (71% trong suốt, 18% bán trong suốt) | Sheet mảnh phong cách HD: đầu ×4 (thường, ngắm, niệm phép, bị đánh), hào quang ×3, vệt mắt sáng; cánh ×6 + cánh lửa tím + chùm lông; thân, bụng, khố, vạt vải; tay ×4 + bàn tay rời (cầm kiếm, cầu tím); chân ×4; vũ khí: kiếm dày ×3, cung ×4, tên, cầu phép ×3, sách cấm ×2; VFX: vệt chém ×4, VFX cung ×4, VFX niệm phép và triệu hồi ×5 | Góc trên phải phần VFX | ~200 px (mẫu idle) | Chưa cắt (dùng cho rig) |

**Ghi chú chung**
- Mọi sheet mới đều vẽ nhân vật **có cánh đen, tóc vàng, bịt mắt** như `Main.png`. Tác giả đã quyết dùng như hiện có.
- Các sheet dùng cỡ nhân vật khác nhau (0,51 đến 0,8 lần Main), nên mỗi entity có PPU riêng. Hệ quả: texel của `cung.png`, `Sachcam.png`, `CompleteMoveset.png` to gần gấp đôi `Main.png`, nhìn thô hơn khi đổi clip giữa các sheet. Đây là đặc tính của asset.
- **Hộ pháp/Hộ giá (đã đính chính):** `Hophap.png` chỉ là **tư thế triệu hồi** của nhân vật. Hiệu ứng vũ khí vẫn là thanh gươm khổng lồ cắm từ trời như thiết kế, lấy từ `Thanhkiemtrieuhoituhopahp.png`. Hàng "Quả cầu" trong `Vukhi.png` là biểu tượng vũ khí Hộ giá (bản cũ ghi là khiên).
- **Tên bậc trong `Vukhi.png` khác thiết kế:** ảnh ghi Thường, Cao cấp, Hiếm, Anh hùng, Truyền thuyết; thiết kế dùng Thường, Hiếm, Sử thi, Huyền thoại, Cấm kỵ. Ánh xạ theo cột 1–5, chữ trong game lấy từ file dịch.
- Biểu tượng bậc 3–5 có quầng sáng phủ kín vùng giữa các biểu tượng. Khi cắt, quầng bị cắt thẳng theo khung (xem `review-khung-moi.md`).
- `CompleteMoveset.png` có idle, walk/run, jump trùng với `Main.png`. Bản `Main.png` nét hơn (nhân vật cao 238 px so với 121 px), nên **giữ bản Main.png** cho idle, walk, run, jump.

**Đã có thêm (so với mục 4):** Kiếm dày 3 đòn + chiêu xoay + chuẩn bị nhảy; cung 6 động tác kèm mưa tên; tư thế triệu hồi Hộ giá; thanh gươm Hộ giá cắm từ trời (6 khung); đọc Sách cấm triệu hồi quỷ; lướt né (đất, trên không); bị đánh; chết (4 khung); thủ, phản đòn, giữ khiên; uống bình máu, lửa hồi máu; hồi phục.

**Vẫn còn thiếu cho thiết kế**
- Hồi sinh tại chỗ (hiệu ứng đẩy quái, bất tử 2,5 giây): không có khung riêng. Có thể dùng `death` chạy ngược kèm `recover` (chỉ là cách ghép, không có hình mới).
- Đổi vũ khí: không có khung. Bám tường, bật tường, lướt trên không có hình nhưng không có bám tường.
- Đòn đánh trên không thật sự (đang ghép từ jump prep + chém ngang, các khung này có bóng đổ dưới đất).
- Mưa tên rơi xuống vùng đất, mũi tên khổng lồ, quỷ nhỏ và quỷ lớn của Cung; mưa độc và máu, khiên máu của Hộ giá; nhát chém 20 lần của Kiếm dày Cấm kỵ; cú đập đất tạo sóng chạy dài (chỉ có khung slam).
- Đạn tên bay rời (VFX tên in liền trong khung bắn), hit-spark của người chơi, hiệu ứng chảy máu, độc và 5 hiệu ứng xấu.
- Kiếm ốm cầm tay ở bậc Huyền thoại: chỉ có biểu tượng.
- Ngoại hình theo áo giáp, giày: vẫn chỉ có biểu tượng.
- Khung hồi phục sau khi đỡ đòn, choáng khi bị phá khiên.

## 6. Bổ sung 19/12/2026 (quỷ nhỏ `smallDemon/`)

Chi tiết ở `review-quy-nho.md`. Tóm tắt:
- 14 file, 7 con (Quy1–Quy7), đều nền đục, có watermark ngôi sao góc phải dưới. Quy2/4/6/7Component **trùng byte** với sheet chính. Quy1, Quy3, Quy5 có Component thật (mảnh rig + tư thế chiến đấu, cỡ khác sheet chính).
- Đã cắt 10 entity, 185 khung, fidelity 185/185: mob_quy1, mob_quy2 (cũ, cắt lại khớp pixel), mob_quy1_combat, mob_quy3, mob_quy3_combat, mob_quy4, mob_quy5, mob_quy5_combat, mob_quy6, mob_quy7.
- **Thiếu:** Quy4, Quy6, Quy7 không có idle/walk/jump; Quy1, Quy2, Quy3 không có khung chết (Quy1, Quy3 bị watermark đè khung chết); đạn cầu lửa rời chỉ có ở Quy4, Quy5. Xử lý bằng tween/hạt trong code, không vẽ.
- `tham-khao/MainChar/Thanhkiemtrieuhoituhopahp.png` (nguồn của `hg_sword.json`) không còn trong thư mục, cần tác giả kiểm tra.
