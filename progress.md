# Tiến độ: 72 Nỗi Thống Khổ (Unity C#)

File trạng thái để làm cuốn chiếu và chạy tiếp sau khi hết token. Mỗi bước xong phải cập nhật file này.

## Bối cảnh

- Yêu cầu mới (19/12/2026): chuyển sang **Unity, 100% C#**, offline, lưu file local trong `Application.persistentDataPath`, không database/server.
- Map **tuyến tính theo tầng**, có gờ đất hơi cao để nhảy lên né chiêu, không leo trèo phức tạp.
- Vòng tầng: dọn quái → boss → loot → **shop mở sau mỗi tầng**.
- Asset: chỉ dùng `tham-khao/`, **cấm vẽ lại**. Thiếu gì thì ghi vào báo cáo kiểm kê.
- Bản demo web cũ (`demo/`) giữ làm tham khảo cảm giác đánh.

## Môi trường

- Unity 6000.7.1f1 tại `~/Unity/Hub/Editor/6000.7.1f1/Editor/Unity`, đã có giấy phép. Module Android đã cài (AndroidPlayer, NDK).
- Chạy Unity không giao diện: `~/Unity/Hub/Editor/6000.7.1f1/Editor/Unity -batchmode -nographics -quit -projectPath ~/72-torments/unity -logFile <log>` (đóng Editor trước nếu đang mở dự án).
- Có .NET SDK 10 (`~/.dotnet/dotnet`) để test phần lõi. Python có PIL, không có numpy/cv2.
- RAM 8 GB: Unity Editor nặng, cần tắt bớt ứng dụng khi mở.
- Không phải git repo.

## Kiến trúc dự kiến

- `unity/`: thư mục dự án Unity.
- `unity/Assets/_Game/Scripts/Core/`: lõi logic thuần C# (không dùng `UnityEngine`), có asmdef `noEngineReferences`. Gồm luật chiến đấu, loot, shop, tiến trình tầng, lưu game.
- `unity/Assets/_Game/Scripts/Game/`: phần MonoBehaviour gắn với Unity (người chơi, quái, boss, map, UI).
- `tests/CoreTests/`: chương trình console .NET biên dịch cùng file lõi để chạy test, không cần Unity.

## Trạng thái các agent

| Agent | Việc | Trạng thái |
|---|---|---|
| Docs & Asset Indexer | Đọc docs, lập bảng asset → entity, liệt kê xung đột và thiếu sót → `docs/kiem-ke-asset.md` | Xong |
| Animation & Asset Fidelity Reviewer | Đánh giá từng sheet → `docs/danh-gia-animation.md` (xong). Review khung đã cắt → `docs/review-khung-cat.md` | Xong (Hero, Marbas PASS) |
| Unity C# Gameplay (Claude chính) | Lõi logic thuần C# + test | Xong phần lõi, chờ Unity để làm phần game |
| QA & Bug Hunter | Bài tự kiểm SelfTest 26/26 (Claude chính); QA subagent sau M4 | Chờ M4 |

## Milestone

- [x] M0. Kiểm kê docs + asset, báo cáo xung đột, kế hoạch thực thi (`docs/ke-hoach.md`).
- [x] M1. Lõi logic thuần C# có test: luật vũ khí theo bậc, DoT, loot theo tầng, shop, tiến trình tầng, lưu game atomic + backup.
  - File: `unity/Assets/_Game/Scripts/Core/` gồm `Rules.cs`, `Combat.cs` (Rng, sát thương, DoT, Balance), `Items.cs` (túi đồ, loot), `Shop.cs`, `Save.cs` (SaveData, SaveService), `FloorRun.cs`, `Torments.Core.asmdef` (noEngineReferences).
  - Test: `tests/CoreTests/` (C# 9 giống Unity 6). Kết quả 19/12/2026: 2558 đạt, 0 lỗi. Bảng DPS khớp CLAUDE.md.
  - Số loot/shop (trọng số bậc 60/25/10/4/1, giá, bán lại 25%, tối đa 2 bình mua thêm, tro theo tầng) là ĐỀ XUẤT, chờ tác giả duyệt.
- [ ] M2. Dựng dự án Unity, import asset với cài đặt Point/không nén, manifest cắt frame.
  - [x] `tools/slice.py`: cắt khung theo manifest, tạo alpha (mô hình nền gradient theo mép + lỗ nền kẹt + bỏ bóng đổ rời + `mask_out` cho chữ nhãn), tự kiểm tra mọi pixel giữ lại trùng ảnh gốc, xuất `<entity>.frames.json` (pivot Unity, clip, thời lượng, sự kiện).
  - [x] `tools/manifests/main.json` → `unity/Assets/_Game/Art/Derived/Hero/` (29 khung; bỏ ATTACK 6 vì watermark).
  - [x] `tools/manifests/marbas.json` → `.../Derived/Marbas/` (13 khung; bỏ DEATH 3 vì watermark).
  - [x] Unity tự sinh dự án (Packages, ProjectSettings), biên dịch `Torments.Core.dll` không lỗi.
  - [x] Review lần 1 (`docs/review-khung-cat.md`): Hero PASS kèm sửa, Marbas PASS kèm sửa nhẹ. Đã áp manifest đề xuất (rect/pivot từng khung, mask_out mới, nhịp attack mới, walk Marbas 1 khung) và thêm `halo_glow` vào slice.py (bỏ quầng nền quanh hào quang). Fidelity 29/29, 13/13. Đã nhập lại Unity.
  - [x] Review lần 2: **Hero PASS, Marbas PASS** (rung ngang idle 0, walk 1, run 2, attack ≤1 px; hào quang sạch 29/29). Đã sửa độ dài clip dư 1/60 giây trong `BuildClips` (attack đúng 0,75 giây).
  - [ ] Xem bằng mắt chuyển idle↔attack, idle↔run trong Unity (làm cùng M3).
  - [x] Editor script `Scripts/Editor/DerivedArtImporter.cs` (+ `MiniJson.cs`, asmdef Torments.Editor): import Point/không nén/không mipmap/PPU + pivot từ frames.json, sinh clip vào `Derived/<Entity>/Clips/` kèm sự kiện `OnAnimEvent(string)`. Đã chạy batchmode: 8 clip hero, 12 clip Marbas, không lỗi. Menu: Torments → Nhập lại art phái sinh. Dòng lệnh: `-executeMethod Torments.EditorTools.DerivedArtImporter.BatchReimport`.
  - [x] Cấu hình Android (`SceneSetup.ConfigureProject`: tên, com.torments.game72, ngang, IL2CPP ARM64, API 26). Dùng Input Manager cũ (activeInputHandler 0), không cần package.
- [x] M3. Map tuyến tính + gờ đất, điều khiển người chơi, camera (chạy thật được bằng bản Linux tự kiểm).
  - `Scripts/Game/` (asmdef Torments.Game): `SpriteClipSet` + `SpriteAnimator` (phát clip bằng code, sự kiện theo khung, chịu hit-stop), `GameFeel` (hit-stop, rung), `Health` (+DamageInfo, DoT), `GameInput` (bàn phím + cảm ứng), `TouchControls` (nút vẽ bằng code, bố cục Blasphemous), `LevelBuilder` (tầng dài 96: Start, 2 khu quái, nghỉ, đấu trường boss có cổng, lối ra; 9 gờ one-way cao 1,0–1,8), `CameraRig`, `PlayerController` (chạy, nhảy coyote/đệm/thả sớm, lướt né bất tử, combo kiếm 3 đòn theo sự kiện clip + hit-stop 0,09/0,14/0,2, Cung giữ bắn tăng tốc, Hộ giá gọi gươm từ trời + bất tử khi gọi, khiên đỡ 30%/phản đòn 0,22 giây/tất sát xuyên khiên, bình máu 35%, trúng đòn, chết, hồi sinh tại chỗ), `Projectile`, `HgSword` (5 đợt lan theo sự kiện clip plunge), `FloatingText`, `GameBootstrap` (+DebugHud tạm), `SelfTest`.
  - Editor: `SceneSetup.cs` (menu Torments/Tạo scene demo, Cấu hình dự án Android; batch: `BatchSetup`, `BuildLinuxTest`, `BuildAndroid`). Editor sinh thêm `<entity>.clips.asset` (SpriteClipSet).
  - Kiểm tra: build Linux rồi chạy `unity/Builds/linux/72torments.x86_64 -batchmode -nographics -selftest -logFile <log>` → 26/26 đạt (chạy, nhảy cao/thấp, lên/xuống gờ, combo, lướt, trúng đòn, đỡ, phản đòn, tất sát, bình máu, đổi vũ khí, Hộ giá, Cung).
  - Lỗi đã sửa: gán `Rigidbody2D.simulated` mỗi khung làm reset vận tốc (đi được 1/3 quãng).
  - Đã ghép 6 bộ clip nhân vật + gươm Hộ giá: Hộ giá triệu hồi gươm ở sự kiện `cast_release`, Cung phát clip quick_shot theo nhịp bắn, bình máu hồi ở mốc 0,55 giây (bỏ heal_apply 0,3 giây của clip). Tự kiểm 27/27. Chụp màn hình bản chạy thật: `-shots <thư mục>` kèm `-selftest` (chạy có cửa sổ, không -batchmode): nhân vật cùng cỡ ở mọi bộ khung.
  - Còn tạm: mũi tên là vạch vẽ code (sẽ dùng sprite tên trong MainAndWeapon.png); font mặc định Unity, cần font tiếng Việt cho M5 (tham-khao chưa có font).
  - Khối nền/gờ đang vẽ bằng hình học (chưa có tileset trong tham-khao; Map/*.png là tranh ghép) → ghi trong kiểm kê.
- [ ] M4. AI quái và boss (dùng chiêu có tên trên sheet boss).
- [ ] M5. Loot + shop sau tầng + UI.
- [ ] M6. QA toàn bộ, review animation, sửa lỗi.

## Nhật ký

- 19/12/2026: khảo sát `tham-khao/` (26 file: 24 PNG, 1 PDF, 1 JPG). Giao 2 subagent quét song song. Đề xuất plugin Unity chính thức cho tác giả cài.
- 19/12/2026: tác giả cài module Android và thêm asset MainChar: Kiemday, cung, Hophap (tư thế triệu hồi của Hộ pháp), Sachcam, Thanhkiemtrieuhoituhopahp (gươm Hộ giá từ trời), CompleteMoveset (lướt né, trúng đòn, chết, khiên, bình máu), Vukhi (thay Weapon.png), MainAndWeapon. Subagent đã cắt xong 82 khung (hero_sword, hero_bow, hero_cast, hero_summon, hero_moves, hg_sword, icons), fidelity đạt hết, Main/Marbas cắt lại trùng byte → `docs/review-khung-moi.md`, kiểm kê mục 5 trong `docs/kiem-ke-asset.md`.
- 19/12/2026: tác giả: gươm Hộ giá to hơn nữa, rơi trùm cả chỗ nhân vật đứng (nhân vật không nhận sát thương), nhân vật nhỏ xíu so với gươm (mẫu tỉ lệ `MainChar/ThanhKiemTrieuHoiSOVoiConNguoi.png`). Làm: camera lùi 1,7 lần khi triệu hồi (CameraRig.Zoom), gươm cao 1,8 × khung nhìn đã lùi, đặt ngay chỗ nhân vật.
- 19/12/2026: tác giả: gươm cắm sâu hơn, sát thương lan rộng như spec → gươm hạ xuống 14% chiều cao và vẽ sau lớp nền (cắm ngập), vùng lan tối thiểu ±14 đơn vị, mỗi đợt có vết nứt (sprite khe nứt của sheet gươm) chạy dọc mặt đất ra hai bên. Tự kiểm 29/29: hình nộm xa 9 đơn vị nhận đủ 2500/2500 (5 × 500 bậc Thường), nhân vật bị gươm trùm không mất máu.
- 19/12/2026: tác giả: tên bậc dùng đúng chữ in trên Vukhi.png: Thường, Cao cấp, Hiếm, Anh hùng, Truyền thuyết. Đã đổi CLAUDE.md và enum Rarity (Thuong, CaoCap, Hiem, AnhHung, TruyenThuyet; số thứ tự giữ nguyên nên save cũ vẫn đọc được). Test lõi 2558/0.
- 19/12/2026: tác giả: loại bỏ watermark ở khung recover → `mask_color_out` (slice.py) chỉ làm trong suốt pixel xám của watermark ở chóp cánh.
- 19/12/2026: tác giả thêm quỷ nhỏ `smallDemon/Quy1`, `Quy2` (+Component). Subagent đang kiểm kê + cắt (mob_quy1/mob_quy2 → docs/review-quy-nho.md).
- 19/12/2026: tác giả chốt gươm Hộ giá phải to bằng cả màn hình (HgSword.FitToView: cao 1,5 lần khung nhìn, cắm ở mặt đất chính, vùng lan phủ bề ngang màn hình).
- 19/12/2026: tác giả quyết: dùng Main.png như hiện có (có cánh, tóc vàng, bịt mắt), cho tự xử lý nền trong suốt, Marbas làm boss demo, UI dựng bằng hình học trong code, đã cài Unity, giữ máu me Vassago. Số shop/loot chưa trả lời: vẫn là đề xuất.
- 19/12/2026: báo cáo kiểm kê xong (`docs/kiem-ke-asset.md`). Điểm chính: nhân vật trong asset là thiên thần sa ngã tóc vàng, bịt mắt, có cánh (khác CLAUDE.md); 8 quỷ có asset là quỷ số 1–8 (tầng 7, 19, 20, 34, 35, 36, 57, 71), không có Furcas, Paimon, quái nhỏ; sheet nền đục, có watermark góc; map là tranh ghép, không có tileset; không có luật shop.

## Bước kế tiếp chính xác

1. Test lõi: `~/.dotnet/dotnet run --project tests/CoreTests` (0 lỗi).
2. Khi subagent cắt asset mới xong: đọc `docs/review-khung-moi.md`, chạy Unity batch `-executeMethod Torments.EditorTools.SceneSetup.BatchSetup` (nhập art + scene), rồi `BuildLinuxTest` và chạy `-selftest` (phải 26/26+). Tên clip PlayerController dùng: combo1/2/3, dash, air_dash, hurt, death, block_ready, parry, block_hold, heal, quick_shot, draw, cast, plunge (gươm), sự kiện hitbox_on/off, dodge_cancel, cancel_window, heal_apply, impact, wave_1..5.
3. M4: quái nhỏ (chưa có asset quái nhỏ → báo tác giả) + boss Marbas (AI theo bảng tween trong `docs/review-khung-cat.md`), cổng đấu trường, thanh máu boss.
4. M5: hội thoại cám dỗ, loot, shop sau tầng, HUD kiểu Blasphemous, lưu game qua SaveService.
5. Thử build Android: `-buildTarget Android -executeMethod Torments.EditorTools.SceneSetup.BuildAndroid` (IL2CPP nặng RAM, tắt bớt app).
