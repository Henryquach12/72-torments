# 72 Nỗi Thống Khổ: câu chuyện và thiết kế game

Tên tiếng Anh: The 72 Torments. Bản ghi ngày 19/12/2026, tổng hợp từ các quyết định của tác giả. Các con số ghi "đề xuất" sẽ tinh chỉnh khi chơi thử.

## Tổng quan

- **Tên game:** 72 Nỗi Thống Khổ (tiếng Việt), The 72 Torments (tiếng Anh).
- **Ngôn ngữ:** làm bản tiếng Việt trước, bản tiếng Anh sau. Mọi chữ trong game đặt trong file dịch ngay từ đầu để sau này thêm tiếng Anh dễ dàng.
- **Thể loại:** game hành động 2D nhìn ngang, chia theo tầng. Mỗi tầng chơi trong 5–10 phút, nhưng cả game cày cuốc rất lâu dài.
- **Nền tảng:** Android, làm bằng **Unity 6, 100% C#** (đổi từ Godot ngày 19/12/2026). Chạy offline hoàn toàn, lưu file trên máy trong `Application.persistentDataPath`, không database hay server. Máy dev 8GB RAM, test trên điện thoại Samsung qua USB.
- **Hình ảnh:** pixel art u ám, đẹp, theo tinh thần Blasphemous.
- **Ưu tiên số một:** đánh phải đã tay và đẹp mắt. Các bộ giáp phải mang lại cảm giác đặc biệt.
- **Cốt truyện:** lấy cảm hứng từ vua Solomon và 72 con quỷ, nhưng không cần bám sát sách.

## Cốt truyện chính

Vua Solomon qua đời. Dấu ấn từng trói buộc 72 con quỷ bị phá vỡ. Lũ quỷ thoát ra và gieo rắc nỗi kinh hoàng cho toàn nhân loại. Chúng còn tiến vào âm ti để hành hạ linh hồn của chính Solomon.

Ngay trước khi bị bắt xuống âm ti, linh hồn Solomon bị tách làm hai:

- **Một nửa** bị đày đọa dưới âm ti.
- **Một nửa** thất lạc. Đây là nhân vật chính.

Nửa linh hồn thất lạc quyết tâm thu phục lại toàn bộ 72 con quỷ, để lên ngôi vương một lần nữa và được tái sinh.

## Định hướng hình ảnh

![Hào quang trắng, mắt là vệt sáng, nền đỏ u ám](tham-khao/vua-hao-quang-gai.png)
![Dáng người trẻ săn chắc, vải trắng quấn hông](tham-khao/vua-than-hinh.png)

Hai ảnh trên là ảnh tham khảo do tác giả chọn, chỉ dùng để định hướng, không đưa vào game.

### Nhân vật chính: vua Solomon thời trẻ

- Là nửa linh hồn thất lạc của Solomon, mang dáng vẻ thời vua còn trẻ.
- **Ngoại hình trong game (19/12/2026, tác giả chọn):** dùng đúng sprite `tham-khao/MainChar/Main.png` như hiện có: tóc vàng xoăn, dải trắng ngang mắt (bịt mắt), **có đôi cánh đen lớn**, khố trắng. Các dòng mô tả bên dưới là định hướng ban đầu; chỗ nào khác sprite thì theo sprite.
- **Tóc:** (định hướng ban đầu) nâu, xoăn, dày và rối. Sprite hiện dùng: vàng xoăn.
- **Mắt:** không có con ngươi, chỉ là một vệt sáng trắng ngang mắt.
- **Hào quang:** một vòng trắng trên đầu, tượng trưng cho linh hồn. Nét vòng sắc như vết cọ, hơi gai góc, giống ảnh tham khảo đầu tiên.
- **Cơ thể:** trẻ, săn chắc, cân đối, để trần phần trên.
- **Trang phục gốc:** áo trắng rách nát, tấm vải trắng quấn ngang hông và vắt qua người, mép rách tả tơi, lấm máu và bụi.
- **Cánh:** định hướng ban đầu là không có cánh; sprite hiện dùng có cánh đen, tác giả chấp nhận.
- Khi mặc áo giáp và giày, ngoại hình thay đổi theo bộ. Riêng tóc xoăn nâu, vệt mắt sáng và vòng hào quang luôn giữ lại để người chơi nhận ra nhân vật.
- **Đề xuất:** khi đốt máu bằng Sách cấm, những vệt máu đen chảy xuống từ vệt mắt như ảnh tham khảo đầu tiên, để cái giá phải trả hiện rõ trên người nhân vật.

### Bối cảnh và màu sắc

- U ám theo tinh thần Blasphemous nhưng **không được quá tối**. Trên màn hình điện thoại, quái, đòn đánh và bẫy phải luôn nhìn rõ.
- **Màu chủ đạo:** đỏ máu đậm như ảnh tham khảo đầu tiên, đen, nâu đất và xám đá. Nhân vật chính mang màu trắng sáng (hào quang, mắt, áo) để luôn nổi bật trên nền đỏ và tối.
- **Chất ghê rợn xác thịt:** tường và sàn như thịt sống, gân máu, xương, dây thép gai, gai nhọn, vết thương hở. Quỷ có hình thể biến dạng, méo mó.
- Mỗi tầng mang không khí của tội lỗi tầng đó (ví dụ tầng Say sưa có rượu và thịt thối rữa, tầng Tuyệt vọng ngập nước đen).
- **Mức máu me vừa phải (tác giả đã đồng ý):** để không bị kiểm duyệt nặng hay xếp hạng tuổi quá cao trên Google Play. Ghê rợn đến từ không khí, hình dáng méo mó và màu sắc, không đến từ cảnh máu me chi tiết.
- Cụ thể: máu thể hiện bằng vệt, tia và vũng cách điệu (pixel đỏ đậm hoặc đen), không có cảnh mổ xẻ, nội tạng hay chặt chi tiết. Đòn chí mạng "chảy máu" là một đường cắt sáng kèm tia máu ngắn. Quỷ chết thì tan thành tro, khói hoặc thịt khô héo thay vì nổ tung.

## Cấu trúc 72 tầng

- Có 72 tầng, tương ứng với 72 con quỷ.
- **Mỗi con quỷ là một tội lỗi.**
- **Paimon** là con quỷ ở tầng cao nhất (tầng 72), là boss cuối.
- Thứ tự tầng xếp theo cấp bậc của quỷ trong sách, từ Hiệp sĩ (tầng 1, Furcas) lên tới Vua (tầng 64–72). Danh sách đầy đủ 72 quỷ và tội lỗi nằm trong file `72-con-quy.md`.
- Mỗi tầng có màn đánh quỷ cấp thấp để lấy tài nguyên và vũ khí, sau đó là trận boss.
- **Boss của tầng được giấu kín.** Người chơi chỉ biết con quỷ nào xuất hiện khi bước vào phòng boss.

## Vòng chơi một tầng

1. Vào tầng và đánh qua các phòng quỷ cấp thấp.
2. Nhặt tài nguyên, vũ khí và áo giáp.
3. Vào phòng boss, lúc này danh tính con quỷ mới lộ ra.
4. Đánh bại boss.
5. Bước vào hội thoại cám dỗ với con quỷ (xem phần tiếp theo).
6. Kết quả là thu phục được quỷ, hoặc phải chịu hậu quả.
7. Nhận loot của boss, rồi **shop mở sau mỗi tầng đã qua** (mua trang bị, bình máu thêm, bán đồ thừa lấy tro). Giá và tỉ lệ rơi hiện là đề xuất trong `unity/Assets/_Game/Scripts/Core/Shop.cs` và `Items.cs`, chờ tác giả duyệt.

**Bản đồ (đổi 19/12/2026):** mỗi tầng là đường tuyến tính chạy theo một trục tiến lên chính, có các gờ đất hơi cao để nhảy lên né chiêu. Không leo trèo phức tạp (thay cho bản đồ leo dọc của demo web).

## Hội thoại cám dỗ sau trận boss

Sau khi đánh bại boss, con quỷ cám dỗ người chơi bằng hội thoại.

**Hai hướng kết cục:**

- **Vượt qua cám dỗ:** đóng được con dấu và thu phục con quỷ.
- **Sa vào cám dỗ:** tùy từng con quỷ, người chơi bị cướp sạch tài nguyên, nhận hiệu ứng xấu, hoặc phải đánh lại boss.

**Nguyên tắc để cám dỗ thật sự là cám dỗ:**

- Không chỉ là một câu hỏi với hai lựa chọn lặp đi lặp lại. Mỗi lần là một chuỗi nhiều câu thoại, con quỷ giăng bẫy dần dần.
- Câu trả lời nghe có vẻ đúng đắn chưa chắc là đúng. Mỗi con quỷ bẫy theo đúng tội lỗi của nó.
- Lựa chọn sa ngã phải có phần thưởng thật (sức mạnh ngay lập tức, vũ khí hiếm, một đoạn cốt truyện bí mật), đi kèm cái giá. Người chơi phải đắn đo.
- Đây là chỗ thể hiện tính cách và tội lỗi riêng của từng con quỷ.

## Thuộc tính quỷ

- Mỗi con quỷ có các thuộc tính khác nhau.
- Thuộc tính đó làm tăng hoặc giảm hiệu quả của những loại vũ khí nhất định, hoặc gây các hiệu ứng xấu (debuff).
- Vì boss bị giấu kín, môi trường và quái nhỏ của tầng nên gợi ý ngầm về con quỷ sắp gặp, và người chơi được đổi vũ khí ngay trong trận.

## Vũ khí

Có 3 vũ khí chính (Kiếm dày, Cung, Hộ giá) và 1 vũ khí đặc biệt (Sách cấm).

**Thứ tự sát thương mỗi đòn:** Hộ giá mạnh nhất, Kiếm dày đứng thứ hai, Cung yếu nhất.

**Đơn vị so sánh:** 1 đòn Kiếm dày bậc Thường, cùng cấp = 100 sát thương. Mọi con số bên dưới là đề xuất, sẽ tinh chỉnh khi chơi thử.

**Nút kỹ năng đặc biệt:** mọi vũ khí đều có một nút tròn kỹ năng đặc biệt. Ở bậc chưa có kỹ năng cần bấm, nút hiện màu xám và không bấm được, nhưng các hiệu ứng tự động của bậc đó vẫn hoạt động. Chỉ kỹ năng cần bấm mới bấm được.

**Các bậc cộng dồn:** bậc cao giữ lại hiệu ứng của bậc thấp, trừ khi bậc cao ghi rõ là thay thế.

### Độ hiếm và hệ số sát thương

Có 5 bậc: Thường, Cao cấp, Hiếm, Anh hùng, Truyền thuyết. (19/12/2026, tác giả chọn dùng đúng tên in trên `tham-khao/MainChar/Vukhi.png`; tên cũ theo thứ tự là Thường, Hiếm, Sử thi, Huyền thoại, Cấm kỵ.)

- Kiếm dày và Hộ giá: x1, x1,4, x1,8, x2,0, x2,2.
- Cung chỉ nhận khoảng một nửa phần tăng: x1, x1,2, x1,4, x1,5, x1,6.
- Hệ số tăng chậm dần ở bậc cao vì sức mạnh chính của bậc cao nằm ở hiệu ứng mới (kiếm thứ hai, quỷ bắn cung, khiên máu...).
- Tính cả hiệu ứng, sức mạnh tổng (Kiếm dày cộng Hộ giá) theo bậc xấp xỉ: x1, x1,4, x2, x2,8, x4,4. Mỗi bậc mạnh hơn bậc trước khoảng 1,4 lần.
- **Giới hạn cứng:** một đòn bất kỳ không vượt quá 10 vạch máu của Paimon. Với số đề xuất, đòn chí mạng mạnh nhất chỉ khoảng 0,5 vạch, nên giới hạn này chỉ là lưới an toàn.

### Hiệu ứng chảy máu và độc

- Không cộng dồn. Trúng lại chỉ làm mới thời gian, sát thương giữ cố định.
- Kéo dài 5 giây.
- **Chảy máu:** mỗi giây 15% một đòn Kiếm dày cùng bậc (tổng 75% một đòn sau 5 giây).
- **Độc:** mỗi giây 10% một đòn Kiếm dày cùng bậc (tổng 50% một đòn sau 5 giây).
- Chảy máu và độc là hai hiệu ứng riêng, có thể cùng lúc trên một kẻ địch.

### Kiếm dày

- **Ưu:** sát thương lớn, có chí mạng gây sát thương khủng. Khi chí mạng, boss bị một đường cắt lớn và chảy máu, tạo cảm giác chém rất đầm tay và thỏa mãn.
- **Nhược:** ra đòn chậm hơn Cung một chút, phải đánh tầm gần nên dễ trúng đòn hơn.
- **Cơ bản:** 100 sát thương mỗi đòn, 0,75 giây mỗi đòn. Chí mạng 25%, một đòn chí mạng bằng 85% một đợt Hộ giá cùng bậc (425 ở bậc Thường, gấp 4,25 đòn thường).

**Theo bậc:**

1. **Thường:** không có kỹ năng đặc biệt.
2. **Cao cấp:** mỗi đòn có cơ hội hồi máu. Cơ hội bắt đầu ở 25%, mỗi đòn không hồi thì tăng thêm 1%, khi hồi được thì về lại 25%. Mỗi lần hồi 0,3% máu tối đa (không đáng kể).
3. **Hiếm:** kỹ năng đặc biệt (bấm): vung Kiếm dày đập xuống đất, tạo một đường sát thương lan chạy dài sang phía đối diện màn hình và đánh bật quái. Boss không bị đánh bật nhưng vẫn nhận sát thương. Sát thương 300% một đòn, hồi 8 giây.
4. **Anh hùng:** cầm thêm một thanh kiếm ốm. Mỗi đòn chém bằng cả hai thanh: kiếm ốm gây 75% sát thương Kiếm dày. Kiếm dày tạo luồng xung kích (như gió) làm bật đối thủ. Kiếm ốm có 25% cơ hội gây chảy máu.
5. **Truyền thuyết:** chém nhanh hơn 10% và tầm đánh xa hơn. Cơ hội hồi máu thay bằng: bắt đầu 75%, mỗi đòn không hồi tăng 1%, hồi được thì về lại 75%. Mỗi lần hồi 0,6% máu tối đa. Kỹ năng đặc biệt (bấm, thay cú đập đất): 20 nhát chém cực nhanh trong 2 giây. Boss bị khóa đứng yên, đầu hơi bật ra sau như đang hứng đòn. Tổng sát thương bằng 200% lượng Kiếm dày chém được trong 2 giây đó, 70% cơ hội gây chảy máu, hồi 12 giây.

### Cung

- **Ưu:** tốc độ ra đòn nhanh nhất, đánh tốt từ xa. Ở bậc cao, tốc độ gần như bù lại điểm yếu sát thương.
- **Nhược:** đứng yên khi bắn. Sát thương nhỏ nếu không có đồ tốt để tăng tốc độ.
- **Cơ bản:** 50 sát thương mỗi phát (một nửa Kiếm dày), 0,45 giây mỗi phát.
- **Tốc độ cần thời gian đạt tối đa:** khi giữ bắn, tốc độ bắt đầu ở 60% tốc độ cuối cùng và tăng dần lên 100% sau 1,5 giây. Buông tay thì về lại mức đầu.

**Theo bậc:**

1. **Thường:** không có kỹ năng đặc biệt.
2. **Cao cấp:** tốc độ bắn tăng 10%.
3. **Hiếm:** mỗi tầng tự triệu hồi 1 quỷ nhỏ (không cần bấm nút). Quỷ nhỏ cũng bắn cung, tự nhắm boss, tốc độ bằng 70% Cung chính, mỗi phát bằng 50% một phát Cung.
4. **Anh hùng:** tốc độ bắn tăng 50% (thay mức 10%). Kỹ năng đặc biệt (bấm): mưa tên phủ một vùng trong 3 giây. Tổng sát thương bằng 75% lượng Cung bắn được trong 3 giây đó, chắc chắn 100% gây độc, hồi 10 giây.
5. **Truyền thuyết:** tốc độ bắn tăng 100% (thay mức 50%). Mỗi phát có 50% cơ hội ghim độc vào quái và boss. Triệu hồi thêm 1 quỷ lớn đi theo, bắn cung với tốc độ bằng 70% Cung chính, mỗi phát bằng một phát Cung. Hiệu ứng của quỷ lớn không làm khựng thao tác của nhân vật. Mỗi 100 mũi tên nhân vật bắn ra, quỷ lớn gom tên thành một mũi tên khổng lồ gây sát thương bằng 20 phát Cung. Khi giữ bắn liên tục, cứ 10 mũi tên thì tốc độ tăng thêm 1%, tối đa tổng +125%. Buông tay thì về lại mức +100%.

### Hộ giá

- **Ưu:** sát thương rất lớn và lan khắp màn hình, quét sạch quái nhỏ do boss sinh ra. Boss chắc chắn trúng đòn. Người chơi không thể bị gây sát thương trong lúc triệu hồi thanh gươm.
- **Nhược:** thời gian hồi lâu.
- **Hình ảnh (19/12/2026, tác giả chốt):** nhân vật làm tư thế triệu hồi (`tham-khao/MainChar/Hophap.png`), thanh gươm cắm xuống **to bằng cả màn hình** (cao khoảng 1,5 lần khung nhìn, chuôi vượt mép trên), hình gươm lấy từ `Thanhkiemtrieuhoituhopahp.png` (asset chỉ là mẫu, cỡ do game phóng to).
- **Cơ bản:** không có đánh thường. Nút đánh thường thay bằng việc gọi một thanh gươm khổng lồ cắm thẳng từ trên trời xuống, gây 5 đợt sát thương lan. Tổng sát thương bằng 125% lượng Kiếm dày cùng bậc chém liên tục trong 15 giây (không tính chí mạng): 2.500 ở bậc Thường, mỗi đợt 500. Hồi 15 giây, đồng hồ hồi vẫn chạy khi đổi sang vũ khí khác.
- Các hiệu ứng bị động của Hộ giá (tốc độ di chuyển, né, đổi vũ khí) luôn có tác dụng vì Hộ giá luôn nằm trong ô vũ khí.
- **Mặc định (đề xuất):** né hồi 0,8 giây, đổi vũ khí hồi 1 giây.

**Theo bậc:**

1. **Thường:** không có kỹ năng đặc biệt.
2. **Cao cấp:** tốc độ di chuyển tăng 10%.
3. **Hiếm:** né hồi nhanh hơn (còn 0,6 giây). Thời gian hồi đổi vũ khí giảm 20%.
4. **Anh hùng:** thanh gươm tạo thêm mưa độc và máu rơi khắp khu vực, 75% cơ hội gây độc và chảy máu lên kẻ địch. Tốc độ di chuyển tăng 15% (thay mức 10%), né hồi còn 0,5 giây. Kỹ năng đặc biệt (bấm): khiên máu trong 5 giây, chặn được lượng sát thương bằng 50% máu tối đa, hồi 20 giây.
5. **Truyền thuyết:** thời gian hồi đổi vũ khí giảm 50% (thay mức 20%). Thanh gươm hồi còn 10 giây. Tốc độ di chuyển tăng 20%. Mỗi lần thanh gươm trúng đòn gây 3 hiệu ứng xấu ngẫu nhiên lên kẻ địch trong 10 giây (danh sách bên dưới). Kỹ năng đặc biệt (bấm): khiên máu trong 5 giây, chắc chắn chặn được 1 đòn tất sát của Paimon, hồi 25 giây.

**5 hiệu ứng xấu của Hộ giá bậc Truyền thuyết (chọn ngẫu nhiên 3):**

- **Suy yếu:** kẻ địch gây ít hơn 20% sát thương.
- **Chậm chạp:** kẻ địch chậm hơn 25% khi di chuyển và ra đòn.
- **Vỡ giáp:** kẻ địch nhận thêm 15% sát thương.
- **Phong ấn:** kẻ địch không dùng được chiêu đặc biệt và không gọi thêm quái nhỏ.
- **Mù lòa:** đòn đánh của kẻ địch có 25% cơ hội đánh trượt.

### Sách cấm

Đây là cơ chế đặc biệt nhất của game. Khi người chơi bấm vào quyển sách lần đầu, game phải giải thích rõ cơ chế.

- **Luôn được trang bị mặc định.** Giai đoạn đầu khá yếu, càng về sau càng mạnh.
- **Cơ chế:** đốt máu của người chơi để triệu hồi quỷ, những con quỷ này thay người chơi tấn công boss. Đốt càng nhiều máu thì gọi được càng nhiều quỷ (cộng dồn được).
- **Chỉ có tác dụng trong một trận:** máu đã đốt được trả lại khi trận đấu kết thúc. Quỷ triệu hồi biến mất khi hết trận, không đi theo sang tầng khác.
- Con quỷ triệu hồi mang sức mạnh của tầng đang đánh. Quỷ giữ nguyên mức máu như lúc thu phục, nên khi triệu hồi ra đánh boss sẽ thành cảnh quỷ đánh nhau căng thẳng, kịch tính.
- Càng lên tầng cao, quỷ triệu hồi càng mạnh và người chơi càng nhiều vạch máu để đốt, nên Sách cấm yếu ở đầu game và mạnh dần về sau.
- **Cân nhắc thời điểm trong trận:** gọi quỷ sớm thì có đồng đội đỡ đòn qua nhiều giai đoạn của boss, nhưng phải chiến đấu với ít máu hơn suốt phần còn lại của trận. Gọi muộn thì an toàn lúc đầu, nhưng quỷ có ít thời gian hơn để gây sát thương.
- **Giá phải trả (đề xuất):** mỗi con quỷ tốn 20% máu tối đa, làm tròn lên theo vạch. Cái giá phải đắt.
- Máu không được đốt xuống dưới 6 vạch.
- Mỗi trận được triệu hồi tối đa 5 lần. Mỗi lần có thể gọi một hoặc nhiều con, người chơi tự quyết gọi bao nhiêu để tránh bị diệt quá sớm.
- Ví dụ: 12 vạch máu thì gọi được 2 con, 24 vạch gọi được 3 con, 36 vạch gọi được 4 con.
- **Boss ưu tiên diệt quỷ triệu hồi trước,** sau đó mới đánh người chơi. Quỷ triệu hồi vừa là đồng đội vừa là lá chắn.
- **Nhược:** tốn rất nhiều máu mỗi khi triệu hồi.

### Sức mạnh mỗi giây theo bậc (mô phỏng)

Sát thương trung bình mỗi giây khi đánh liên tục vào boss, đã tính chí mạng, hiệu ứng và kỹ năng dùng ngay khi hồi xong. Hộ giá là phần cộng thêm vì đồng hồ hồi vẫn chạy khi dùng vũ khí khác.

- **Thường:** Kiếm dày 242, Cung 111, Hộ giá cộng thêm 167.
- **Cao cấp:** Kiếm dày 338, Cung 147, Hộ giá cộng thêm 233.
- **Hiếm:** Kiếm dày 502, Cung 231, Hộ giá cộng thêm 300.
- **Anh hùng:** Kiếm dày 784, Cung 400, Hộ giá cộng thêm 346.
- **Truyền thuyết:** Kiếm dày 1.218, Cung 902, Hộ giá cộng thêm 571.

Cung chỉ bằng khoảng 45% Kiếm dày ở bậc thấp, nhưng lên khoảng 75% ở bậc Truyền thuyết. Đổi lại, Cung đánh từ xa an toàn hơn nhiều.

## Giáp

Bộ giáp chia làm 2 phần, cùng 5 bậc hiếm như vũ khí.

- **Áo giáp:** tăng máu. Đề xuất cộng thêm vạch máu theo bậc: +2, +4, +7, +11, +16.
- **Giày:** tăng tốc độ di chuyển. Đề xuất theo bậc: +5%, +10%, +15%, +20%, +30%.
- Máu gốc theo cấp: từ 12 vạch (cấp 1) lên 20 vạch (cấp 666). Có áo Truyền thuyết thì tối đa 36 vạch.
- Mỗi bộ có ngoại hình riêng, nhân vật thay đổi theo áo và giày đang mặc.

## Paimon, boss cuối

- Paimon đòi hỏi người chơi luân chuyển giữa nhiều vũ khí. Không thể dùng một vũ khí duy nhất mà hạ Paimon dễ dàng, phải thành thạo nhiều loại.
- Theo sách Ars Goetia, Paimon là linh thứ 9, là một vị Vua, chỉ huy 200 quân đoàn. Thanh máu của Paimon có 200 vạch, mỗi vạch là một quân đoàn.
- Paimon vẫn ưu tiên diệt quỷ triệu hồi trước, đánh người chơi sau.
- Mỗi giai đoạn (phase) của Paimon làm giảm máu của các quỷ triệu hồi. Đề xuất: 4 giai đoạn, mỗi giai đoạn 50 vạch. Quỷ triệu hồi còn 100%, 75%, 50% rồi 25% máu tối đa theo từng giai đoạn.

## Quay lại tầng cũ để cày

- Người chơi được quay lại các tầng trước để farm vũ khí.
- Khi tới màn đánh boss, con quỷ đã thu phục sẽ phá dấu ấn, chui ra khỏi túi của Solomon và trở thành boss của màn đó. Máu và sát thương của nó tăng lên.
- Nếu diệt được, người chơi thu hồi phiên bản mạnh hơn của con quỷ: bản được tăng sức mạnh và biến dạng.
- Vũ khí, áo giáp và kinh nghiệm nhận được cũng nhiều hơn.

## Độ khó và cân bằng boss

- Mặc định mỗi tầng khó gấp 3 lần tầng trước. Người chơi cũng mạnh lên khoảng 3 lần mỗi tầng nhờ cấp độ: 666 cấp chia cho 72 tầng là khoảng 9 cấp mỗi tầng, mỗi cấp tăng khoảng 12,6% chỉ số.
- **Luật 2/3:** sức mạnh người chơi luôn bằng khoảng 2/3 boss cùng tầng. Cách tính cụ thể: máu boss bằng lượng sát thương người chơi (với đồ đúng tầng) gây ra trong 90 giây; sát thương boss đủ giết người chơi trong 60 giây nếu đứng chịu đòn. Nếu chỉ đứng đổi đòn, người chơi chết khi boss mới mất 2/3 máu. Muốn thắng phải né, dùng kỹ năng, Hộ giá và quỷ triệu hồi.
- **Boss tính theo đồ "đúng tầng", không tính theo đồ mạnh nhất.** Mỗi bậc hiếm chỉ bắt đầu rơi từ một tầng nhất định:
- Thường: từ tầng 1. Cao cấp: từ tầng 7. Hiếm: từ tầng 19. Anh hùng: từ tầng 34. Truyền thuyết: từ tầng 57.
- Các mốc này trùng với chỗ cấp bậc quỷ đổi (Thống lĩnh, Hầu tước, Công tước, Hoàng tử), nên mỗi khi gặp tầng lớp quỷ mới thì đồ cũng lên bậc mới.
- Nhờ vậy đồ mạnh không phá game ở đầu. Ai cày lại tầng cũ để có đồ bậc cao hơn sớm thì được thưởng là đánh dễ hơn, đúng tinh thần cày cuốc.
- Boss biến dạng khi quay lại tầng cũ tính theo đồ thật của người chơi lúc đó, để việc cày vẫn có thử thách.
- **Paimon** khó gấp 5 lần con quỷ trước đó, chia thành máu gấp 2,5 và sát thương gấp 2. Trận Paimon kéo dài khoảng 4 phút nếu đánh tốt (4 giai đoạn, mỗi giai đoạn khoảng 1 phút).
- Thanh máu hiển thị nhiều vạch ngăn cách thay vì con số máu thật, vì số thật sẽ quá lớn để đọc.
- Cấp độ tối đa của nhân vật là 666.

## Chiến đấu và cảm giác

- Điều khiển cảm ứng (19/12/2026, tác giả chọn bố cục kiểu Blasphemous bản điện thoại): joystick ảo bên trái. Nút tròn nhỏ viền đồng, cỡ nút co giãn theo màn hình. Cột 4 nút nhỏ sát mép phải, từ trên xuống: Bình máu, Khiên, Kỹ năng, Lướt né. Bên trái cột: nút Đánh (vừa, ở trên) và nút Nhảy (to nhất, ở dưới bên trái), nút Đổi vũ khí nhỏ cạnh nút Đánh. Góc trên bên phải: Túi đồ, Tạm dừng.
- HUD theo kiểu Blasphemous: góc trên bên trái là khung chân dung tròn viền vàng (mặt Solomon, hào quang, số cấp độ bên dưới); bên cạnh là thanh máu đỏ dài có vạch ngăn (phần tím là máu đã đốt cho Sách cấm), thanh xanh là kỹ năng đặc biệt (đầy khi sẵn sàng), hàng bình máu đỏ và ô vũ khí bên dưới. Tro linh hồn trong khung vàng ở giữa phía trên. Thanh máu boss nằm ở cạnh dưới màn hình.
- **Sách cấm nằm trong Túi đồ,** không có nút riêng. Túi đồ còn hiện cấp độ, kinh nghiệm, máu, bình máu, số lần hồi sinh, trang bị và quỷ đã thu phục. HUD hiện cấp độ và thanh kinh nghiệm.
- **Bình máu (đề xuất):** 3 bình mỗi tầng, mỗi bình hồi 35% máu tối đa, uống mất 0,55 giây và đi chậm lại. Thắp đèn xương mới thì đầy lại. Chĩa Tàn Nhẫn (cấm hồi máu) chặn cả bình máu.
- **Khiên (đề xuất):** bấm đúng lúc (0,22 giây) để phản đòn: không mất máu, quái bị choáng, boss bị khựng 0,6 giây và ăn một nhát phản bằng 150% đòn Kiếm dày. Giữ nút để đỡ đòn phía trước, chỉ nhận 30% sát thương, đứng yên khi đỡ. Không đỡ được đòn tất sát.
- **Hồi sinh tại chỗ:** mỗi tầng được hồi sinh ngay chỗ chết tối đa 2 lần (đầy máu trừ phần đã đốt cho Sách cấm, bất tử 2,5 giây, đẩy quái quanh đó ra). Kẻ địch và boss giữ nguyên máu. Hết lượt thì chơi lại từ đèn xương.
- Cảm giác "đã tay" đến từ hit-stop (khựng khung hình khi trúng đòn), rung màn hình, hiệu ứng hạt và âm thanh va chạm.
- Mỗi bộ giáp có hiệu ứng riêng (ví dụ phản đòn, hồi máu khi diệt quái) và thay đổi ngoại hình nhân vật.

## Lưu game

- Mặc định tự lưu khi người chơi tạm dừng hoặc thoát game.
- Lưu tại các điểm an toàn (đầu tầng, giữa các phòng). Trong trận boss thì lưu trạng thái chính.

## Phạm vi làm một mình

- Khoảng 12 boss quan trọng làm kỹ (nhiều giai đoạn, hoạt ảnh riêng).
- Các con quỷ còn lại dựng từ khuôn mẫu: bộ chiêu cơ bản, thêm thuộc tính, đổi màu và hình dáng, thêm một chiêu đặc trưng.
- Bản biến dạng khi quay lại tầng cũ dùng lại hình gốc, chỉ thêm hiệu ứng và chiêu mới.

## Kế hoạch bước tiếp theo

- **Bản demo nhỏ:** boss demo là **Marbas** (tầng 7, đã có asset) thay Furcas cho bản chạy đầu tiên; map tuyến tính có gờ đất; dọn quái → boss → loot → shop sau tầng. Kế hoạch gốc: tầng 1 có quái nhỏ, boss Furcas, hội thoại cám dỗ nhiều lượt, 4 vũ khí (cho phép đổi bậc hiếm để thử), và một trận Paimon thu nhỏ để thử cơ chế đổi vũ khí và Sách cấm.
- Sau khi demo đánh thấy đã tay mới mở rộng ra 72 tầng trong Unity.

## Còn cần quyết định

- Tác giả duyệt lại danh sách 72 quỷ và tội lỗi trong `72-con-quy.md`.
- Nội dung hội thoại cám dỗ cho từng con quỷ.

## Ghi chú cho Claude

- Tác giả nói tiếng Việt, thường gõ không dấu. Luôn trả lời bằng tiếng Việt có dấu.
- Máy: Ubuntu GNOME (Wayland), 8GB RAM. Test trên Samsung thật qua USB debugging, không dùng emulator.
- File này là nguồn chính của thiết kế. Khi tác giả đổi ý, cập nhật file này trước.
- `make_pdf.py` tạo PDF từ file này (bỏ phần "Ghi chú cho Claude") rồi nối thêm `72-con-quy.md`. Dòng `###` là tiêu đề nhỏ, bảng markdown được hỗ trợ.
- **Asset (đổi 19/12/2026):** `tham-khao/` là nguồn asset DUY NHẤT của game và là thư mục chỉ đọc. Không vẽ lại, không tạo asset mới đè lên. Khung dùng trong game được cắt bằng `tools/slice.py` theo `tools/manifests/*.json` ra `unity/Assets/_Game/Art/Derived/` (chỉ thêm alpha, pixel màu giữ nguyên, script tự kiểm tra). Thiếu khung thì xử lý bằng tween/pivot/rig, ghi vào `docs/kiem-ke-asset.md`. HUD, nút, khung shop được phép dựng bằng hình học trong code (tác giả đồng ý).
- Tiến độ Unity và bước kế tiếp: `progress.md`. Kế hoạch: `docs/ke-hoach.md`. Lõi logic C# thuần ở `unity/Assets/_Game/Scripts/Core/`, test bằng `~/.dotnet/dotnet run --project tests/CoreTests`.
- Máu me Vassago (chiêu có nội tạng): tác giả quyết giữ nguyên asset.
- Tội lỗi trong `72-con-quy.md` là do thiết kế đặt ra; sách Ars Goetia không gán tội lỗi cho quỷ. Đừng nói với tác giả rằng đó là tội lỗi "theo sách".
- Cách hiểu đã chọn khi lời tác giả có chỗ vênh nhau (19/12/2026, tác giả đã đồng ý): Cung bằng 1/2 Kiếm dày; Hộ giá so với Kiếm dày chém liên tục 15 giây (không tính chí mạng, vì chí mạng lại tính từ Hộ giá); luật 2/3 là luôn bằng 2/3 boss cùng tầng.
- Số liệu vũ khí lấy từ mô phỏng `balance.py`. Khi đổi số, chạy lại và cập nhật phần "Sức mạnh mỗi giây theo bậc".
- Đề xuất của Claude khác chữ tác giả (chờ tác giả xác nhận): mũi tên khổng lồ mỗi 100 mũi = 20 phát (tác giả viết mỗi 200 mũi = 200%); tăng tốc +1% mỗi 10 mũi (tác giả viết mỗi 50 mũi); 20 nhát chém và mưa tên tính theo lượng sát thương trong thời gian kỹ năng; thời gian hồi các kỹ năng bấm; lượng hồi máu của Kiếm dày.
- Bản demo web v2 (19/12/2026): thư mục `demo/` (index.html + js/core, world, player, foes, draw, main.js; bản cũ là `demo/index-v1-cu.html`). Đã cập nhật artifact riêng tư https://claude.ai/artifact/8hDtvhnK6eL2TVN8A1DCng (slug 3e4dab1d-411d-4bb3-87af-9bf836c84ba5) bằng publish_files nhiều file (as: index.html, js/*.js). Đây là bản thử cảm giác đánh trên web, nằm ở thư mục dự án cũ.
- Demo v2 theo góp ý tác giả: bản đồ leo dọc từ dưới lên (bục một chiều, bục mục sụp, bục trôi, túi bật, gai, cưa, đèn xương làm điểm lưu); nhân vật có nhảy đôi, bám tường, bật tường, lướt trên không; hit-stop 0,09 giây (đòn thường), 0,14 (đòn thứ 3 của chuỗi), 0,2 (chí mạng). Furcas: nhảy đập tạo sóng đất, lao ngựa, đâm chuỗi, bay lên rồi bổ nhào từ trời, ném chĩa khi nổi điên. Paimon: bay giữa các tầng bục, sóng âm, nốt nhạc rơi, lao chém có báo trước, gọi quân đoàn lên bục, đốt bục đang đứng (giai đoạn 3+), xoáy nốt nhạc (giai đoạn 4).
- Đề xuất mới cho Cung (chờ tác giả xác nhận, khác số trong phần Vũ khí): 0,3 giây mỗi phát, 40 sát thương, tốc độ khởi đầu 85% và lên 100% sau 0,6 giây, tự nhắm quái phía trước. Nếu tác giả đồng ý thì sửa phần Cung và chạy lại `balance.py`.
