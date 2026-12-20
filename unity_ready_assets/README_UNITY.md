# 72 Torments — Unity-Ready Assets

Thư mục này chứa toàn bộ asset đã được **tách nền trong suốt (PNG)**, **căn chân đồng đều theo từng khung hình (uniform cell, bottom-aligned)**, kèm **script Unity Editor tự động cắt sprite + tạo sẵn AnimationClip (`.anim`) + Animator Controller**.

## Cấu trúc thư mục
- `Maps/` — Bối cảnh bản đồ PNG 16:9 (đã sẵn sàng kéo vào Scene).
- `Weapons/` — Vũ khí tách nền trong suốt (`weapon_sword_blood_veined.png`).
- `Sprites/Player/NoSword/` — Toàn bộ sprite sheet **Không Kiếm (8/8 hoàn chỉnh)** + từng frame rời trong `Frames/`.
- `Sprites/Player/WithSword/` — Sprite sheet **Có Kiếm** (tự động cập nhật thêm 7 bộ còn lại khi hoàn tất) + từng frame rời trong `Frames/`.
- `Previews/` — File ảnh động `.gif` để bạn xem trước mượt độ chuyển động ngay trên Windows.
- `Editor/Import72TormentsAssets.cs` — Script tự động setup mọi thứ trong Unity chỉ bằng 1 click.

## Cách đưa vào Unity (3 bước)
1. Kéo thả toàn bộ thư mục `unity_ready_assets` vào trong thư mục `Assets/` của dự án Unity.
2. Trên thanh menu trên cùng của Unity, bấm:
   **`Tools` → `72 Torments` → `Setup Sprites & Build Animations`**
3. Script sẽ tự động:
   - Chỉnh toàn bộ sprite về `Point (no filter)`, `Uncompressed`, pivot `Bottom Center` và cắt chính xác từng frame.
   - Tạo sẵn file `.anim` (đúng FPS & Loop) trong `unity_ready_assets/Animations/Player/`.
   - Tạo sẵn `Player_NoSword.controller` và `Player_WithSword.controller` để bạn gắn thẳng vào component `Animator` của nhân vật!
