# Kế hoạch thực thi: 72 Nỗi Thống Khổ trên Unity

Tổng hợp ngày 19/12/2026 từ `docs/kiem-ke-asset.md` (đọc tài liệu và lập chỉ mục asset) và `docs/danh-gia-animation.md` (đánh giá độ khớp animation). Chi tiết từng ảnh xem hai file đó.

## 1. Hiện trạng asset

| Thực thể | Asset | Kết luận |
|---|---|---|
| Nhân vật chính | `MainChar/Main.png`: 30 khung (đứng, đi, chạy, nhảy, đánh), nền đục | Dùng được, nhưng nhân vật là thiên thần sa ngã tóc vàng, bịt mắt, **có cánh**. Khác thiết kế. Thiếu khung lướt, trúng đòn, chết, đỡ, uống bình, bắn cung, Hộ giá, Sách cấm. |
| Mảnh nhân vật | `MainChar/MainComponent.png`, có alpha | Vẽ mịn HD, lệch phong cách với `Main.png`. Ghép xương được nhưng nhìn khác hẳn. |
| Vũ khí, giáp | `MainChar/Weapon.png`: 31 biểu tượng | Dùng tốt làm icon loot, túi đồ, shop. Ánh xạ bậc theo cột. Hàng "Hộ pháp" là khiên, không phải gươm. |
| Amon (tầng 20), Barbatos (tầng 36) | 3–8 khung mỗi chiêu | Đạt. |
| Marbas (tầng 7), Valefor (tầng 35) | Ít khung, sheet mảnh cùng phong cách | Đạt nếu ghép xương. Marbas hợp làm boss demo. |
| Bael (71), Agares (34), Samigina (19), Vassago (57) | 1–2 khung mỗi chiêu | Đạt nếu bù chuyển động bằng tween. Samigina thiếu trúng đòn và chết. Vassago có nội tạng. |
| Furcas, Paimon, quái nhỏ | Không có | Bị chặn. |
| Map | 3 tranh ghép 6 ô có chữ LEVEL, 1 `PaimonMap.png` | Chỉ làm phông nền tĩnh, đặt collider vô hình lên trên. Không có tileset. |
| HUD, nút cảm ứng, icon bình máu, tro, khung shop | Không có | Bị chặn nếu không được vẽ UI bằng code. |
| Âm thanh | Không có | Bị chặn. |

Vấn đề chung:

- Mọi sheet chuyển động đều nền đục, không có alpha. Muốn dùng trong game phải tạo mặt nạ trong suốt, lưu ngoài `tham-khao/`. Mặt nạ giữ nguyên màu từng pixel, chỉ làm nền trong suốt, có script kiểm tra.
- Có watermark ngôi sao đè lên vài khung, ví dụ khung đánh thứ 6 của nhân vật chính. Những khung đó sẽ bỏ qua, không tô xóa.

## 2. Đã xong

- **Lõi logic C#** (`unity/Assets/_Game/Scripts/Core/`), không phụ thuộc Unity, đã test bằng .NET và đạt 2558/2558 phép kiểm tra:
  - luật vũ khí theo bậc khớp bảng DPS trong CLAUDE.md;
  - chảy máu và độc;
  - túi đồ có uid không trùng;
  - loot theo mốc tầng;
  - shop sau tầng, không mua trùng, không mất đồ;
  - luồng tầng: quái → boss → cám dỗ → loot → shop → tầng mới;
  - lưu game ghi nguyên tử, có backup, checksum và tự sửa save hỏng.

## 3. Cần tác giả quyết trước khi làm tiếp

1. **Nhân vật chính:** dùng `Main.png` như hiện có (có cánh, tóc vàng, bịt mắt) và sửa thiết kế theo ảnh? Hay chờ asset mới đúng thiết kế?
2. **Nền trong suốt:** cho phép tạo mặt nạ alpha từ ảnh gốc không? Mặt nạ chỉ làm nền trong suốt, không đổi pixel nhân vật, lưu ngoài `tham-khao/`.
3. **Boss demo:** dùng Marbas (tầng 7, có asset) thay Furcas cho bản chạy đầu tiên?
4. **UI:** cho phép dựng HUD, nút và khung shop bằng hình học trong code, hay chờ gói UI?
5. **Cài Unity:** cài Unity Hub và Unity 6 LTS kèm module Android. Bản tải vài GB, và cần mở bằng tài khoản Unity của tác giả.
6. **Luật shop và loot:** duyệt các số tạm đặt. Trọng số rơi theo bậc là 60/25/10/4/1. Giá theo bậc là 40/120/320/800/2000 tro, nhân thêm theo tầng. Bán lại được 25% giá. Mỗi tầng mua thêm tối đa 2 bình máu. Shop có 4 món đồ và 1 bình máu.
7. **Máu me:** giữ hay bỏ các chiêu có nội tạng của Vassago, theo luật máu me vừa phải.

## 4. Các bước tiếp theo

- **M2. Dựng dự án Unity**
  - Tạo dự án 2D URP.
  - Script Python cắt frame theo manifest JSON, gồm `source`, `sha256` của ảnh gốc, `rect`, `pivotPx`, `flipX`, `clips`. Script kiểm tra mọi pixel giữ nguyên màu gốc.
  - Import với Point filter, không nén, tắt mipmap, Max Size 4096.
- **M3. Map tuyến tính và điều khiển**
  - Phông nền tĩnh từ tranh map, gờ đất thấp là collider.
  - Điều khiển nhân vật theo bố cục nút đã chốt, camera bám theo.
  - Nhịp đòn Kiếm dày: 0,10 / 0,10 / 0,08 / 0,08 giây, hit-stop 0,09 / 0,06 / 0,20 giây, hủy đòn từ khung 5.
- **M4. AI quái và boss**
  - Máy trạng thái chung cho boss, mỗi chiêu dựng theo 3 pha: báo trước, ra đòn, thu về.
  - Tên chiêu lấy từ sheet.
- **M5. Loot, shop, UI**
  - Nối với lõi logic có sẵn.
- **M6. QA và kiểm tra animation**
  - Subagent QA và subagent kiểm tra animation chạy trên dự án Unity thật.
