# 🎭 Nhà Hát Việt Rối Rít - Sổ Tay Hướng Dẫn & Giới Thiệu Trò Chơi

---

## 📌 1. Tổng Quan Trò Chơi (Game Overview)

**"Nhà Hát Việt Rối Rít"** là tựa game mô phỏng quản lý khu du lịch văn hóa & múa rối nước dân gian Việt Nam (Tycoon / Village Simulation). Người chơi vào vai nghệ nhân điều hành **Nhà Rạp Thủy Đình** cùng ba gian hàng làng nghề cổ truyền (**Quầy Tò He**, **Xưởng Mộc & Con Rối Nước**, **Cửa Hàng Quà Lưu Niệm**).

Khán giả khi ghé thăm làng sẽ mua vé vào cổng, ra Thủy Đình thưởng thức các tích trò rối nước, dạo qua các gian hàng làng nghề, vãn cảnh đầu làng và mang về nguồn thu **Coin** để nâng cấp tay nghề thợ thủ công lên bậc **Nghệ Nhân** cũng như mời thêm nhiều con rối, vở kịch lớn ra biểu diễn.

---

## 🔄 2. Vòng Lặp Trò Chơi & Lộ Trình Khán Giả (Scene Play)

Tất cả nhân vật khán giả (20 thể hiện từ 10 loại nhân vật thuộc `Audience_Village_Live`) đều được quản lý bằng **Object Pooling** và di chuyển theo sơ đồ trục đường làng:

1. **Vào Cổng & Mua Vé (`Waypoint_SpawnPoint` ➔ `Waypoint_TicketCounter`, biên độ `x ± 10`)**:
   - Mọi du khách xuất hiện tại cổng làng và bắt buộc ghé quầy vé.
   - Khi mua vé thành công, người chơi nhận **+10 coin** (hiển thị popup ngay trên đầu nhân vật) và bắt đầu bằng vốn khởi điểm **100 coin**.
2. **Xem Rối Nước (`Gate_Entrance`, biên độ `x ± 10`)**:
   - Khách đứng ngắm buổi diễn trước sân khấu **Rạp Thủy Đình** (`Stage_Theater_Visual`).
3. **Ghé Thăm Các Gian Hàng Làng Nghề**:
   - Khách **bắt buộc ghé ít nhất 1 quầy** trước khi rời đi, sau đó có thể ngẫu nhiên ghé thêm các quầy khác:
     - **Quầy Tò He**: đi theo trục `ToHe (1)` (`x ± 10`) ➔ `ToHe` (`x ± 5`). Nếu khách chọn mua hàng: thưởng ngẫu nhiên **3–6 coin** (+ thưởng theo cấp tay nghề).
     - **Quà Lưu Niệm**: đi theo trục `QuaLuuNiem (1)` (`x ± 10`) ➔ `QuaLuuNiem` (`x ± 5`). Nếu mua: thưởng ngẫu nhiên **5–20 coin** (+ thưởng theo cấp tay nghề).
     - **Xưởng Con Rối**: đi theo trục `ConRoi (1)` (`x ± 10`) ➔ `ConRoi` (`x ± 5`). Nếu mua: thưởng ngẫu nhiên **5–10 coin** (+ thưởng theo cấp tay nghề).
   - Mỗi lần ghé quầy, khách dừng quan sát một khoảng thời gian ngẫu nhiên; **không phải khách nào cũng mua hàng** — tỷ lệ mua tăng dần theo cấp độ tay nghề của quầy.
4. **Dạo Ngắm Cảnh & Rời Làng (`Gate_Exit`)**:
   - Khi rời quầy cuối cùng, khách quay lại trục đường chính (`ToHe (1)`, `QuaLuuNiem (1)` hoặc `ConRoi (1)` với dung sai `x, y ± 5`).
   - Có thể rẽ sang 1 trong 2 điểm tham quan vãn cảnh `Gate_Exit (1)` hoặc `Gate_Exit (2)` (`x, y ± 5`), đứng ngắm một lúc rồi đi tiếp qua `ConRoi (1)` ➔ `Gate_Exit` để trả về Object Pool và xuất hiện trở lại sau một khoảng thời gian ngẫu nhiên.

---

## 🛠️ 3. Ba Gian Hàng Làng Nghề & Nâng Cấp Tay Nghề (Cấp 1 ➔ 10 Nghệ Nhân)

Khi nhấp chuột vào công trình trong thế giới (`Stall_ToHe [Quay To He]`, `Workshop_PuppetRepair [Xuong Roi]`, `cua hang qua luu niem`), cửa sổ **Làng Nghề Truyền Thống** (`CraftStallModalUI`) sẽ mở ra, hiển thị **chân dung nghệ nhân & câu chuyện nghề từ `ThoNghe`**, tiến độ lượt bán, phần thưởng hiện tại/kế tiếp và nút nâng cấp.

### Bảng Yêu Cầu Nâng Cấp Tay Nghề (Cấp 1 ➔ Cấp 10 "Nghệ Nhân"):

| Nâng cấp | Coin cần | Tổng lượt bán cần đạt | Lợi ích mỗi cấp |
| :--- | :---: | :---: | :--- |
| Cấp 1 ➔ 2 | `20 coin` | `5 lượt` | `+4% tỷ lệ khách mua`, `+1 coin` mỗi lượt |
| Cấp 2 ➔ 3 | `40 coin` | `20 lượt` | `+4% tỷ lệ khách mua`, `+1 coin` mỗi lượt |
| Cấp 3 ➔ 4 | `60 coin` | `80 lượt` | `+4% tỷ lệ khách mua`, `+1 coin` mỗi lượt |
| Cấp 4 ➔ 5 | `80 coin` | `150 lượt` | `+4% tỷ lệ khách mua`, `+1 coin` mỗi lượt |
| Cấp 5 ➔ 6 | `100 coin` | `240 lượt` | `+4% tỷ lệ khách mua`, `+1 coin` mỗi lượt |
| Cấp 6 ➔ 7 | `120 coin` | `350 lượt` | `+4% tỷ lệ khách mua`, `+1 coin` mỗi lượt |
| Cấp 7 ➔ 8 | `140 coin` | `480 lượt` | `+4% tỷ lệ khách mua`, `+1 coin` mỗi lượt |
| Cấp 8 ➔ 9 | `160 coin` | `650 lượt` | `+4% tỷ lệ khách mua`, `+1 coin` mỗi lượt |
| Cấp 9 ➔ 10 (**Nghệ Nhân**) | `180 coin` | `850 lượt` | Đạt danh hiệu tối đa **NGHỆ NHÂN** (`81%` mua) |

*Ghi chú: Từ giao diện Quầy Tò He hoặc Xưởng Rối, người chơi vẫn có thể bấm nút trải nghiệm nhanh 2 mini-game tương ứng.*

---

## 🌊 4. Rạp Hát Thủy Đình: 6 Con Rối & 3 Vở Kịch Đại Cảnh

Khi nhấp chuột vào rạp hát **`Stage_Theater_Visual`**, giao diện **Rạp Hát Múa Rối Nước Thủy Đình** (`StagePerformanceModalUI`) mở ra gồm **lưới 3×2 cho 6 con rối** và **3 lựa chọn Vở Kịch Đại Cảnh** bên dưới.

### 4.1. Biểu Diễn Con Rối Đơn Lẻ (Hiệu lực 1 phút / lần)

Khi chọn một con rối, nhân vật xuất hiện ở **1 trong 6 ô ngẫu nhiên còn trống** thuộc `Puppet_Slots_Container` giữa lòng ao rạp, diễn trong **1 phút** và gọi thêm khách xuất hiện tuần tự, rải đều tại `Waypoint_SpawnPoint`:

| STT | Con Rối | Chi Phí | Tốc Độ Gọi Khách Thêm | Hiệu Lực |
| :---: | :--- | :---: | :--- | :---: |
| 1 | **Con Trâu** | `30 coin` | Gọi thêm `2 khách` mỗi `15 giây` | `1 phút` |
| 2 | **Rùa Vàng** | `50 coin` | Gọi thêm `3 khách` mỗi `12 giây` | `1 phút` |
| 3 | **Chú Tễu** | `80 coin` | Gọi thêm `3 khách` mỗi `7 giây` | `1 phút` |
| 4 | **Cô Tấm** (`Puppet_CoGai`) | `100 coin` | Gọi thêm `5 khách` mỗi `6 giây` | `1 phút` |
| 5 | **Vua Lê Lợi** | `120 coin` | Gọi thêm `5 khách` mỗi `5 giây` | `1 phút` |
| 6 | **Cô Tiên** (`Puppet_CoTien`) | `150 coin` | Gọi thêm `6 khách` mỗi `5 giây` | `1 phút` |

### 4.2. Ba Vở Kịch Đại Cảnh (Toàn Bộ 6 Con Rối Xuất Hiện)

- **Kịch: Chú Tễu diễn hài** — `300 coin/lần`
- **Truyện cổ tích Tấm Cám** — `300 coin/lần`
- **Sự tích Hồ Gươm** — `300 coin/lần`
- **Hiệu ứng**: Toàn bộ 6 con rối cùng ra mặt ao biểu diễn trong **3 phút (180 giây)**, phân bổ đều **180 lượt khách** ghé thăm tại điểm spawn trong suốt 3 phút (*Mô tả hiển thị: "Gọi thêm 5 khách mỗi 5 giây, hiệu lực trong 3 phút."*).

---

## 🎨 5. Giao Diện Gọn Gàng & Điều Khiển

- **Loại bỏ menu rườm rà 2 bên**: Các khung tĩnh che khuất góc nhìn (`UI_MainFrame`, `Thanh ben`, sổ ghi chép cố định góc dưới trái, danh sách rối góc phải dưới...) đã được gỡ khỏi bố cục chơi chính.
- **Tương tác trực tiếp trên bản đồ** (hỗ trợ chuẩn New Input System qua `Physics2DRaycaster` & `IPointerClickHandler`):
  - Bấm `Stall_ToHe [Quay To He]` / `Workshop_PuppetRepair [Xuong Roi]` / `cua hang qua luu niem` ➔ Mở cửa sổ thông tin & nâng cấp tay nghề gian hàng.
  - Bấm `Stage_Theater_Visual` ➔ Mở cửa sổ chọn con rối / vở kịch biểu diễn Thủy Đình.
  - Bấm `Stall_TicketBooth [Quay Ve]` ➔ Mở thông tin Quầy Vé (`10 coin/lượt`).
- **Camera**: Kéo chuột trái (trượt > 12px ngoài vùng UI), chuột phải/giữa, phím `WASD` / `Mũi tên`, và con lăn chuột để phóng to/thu nhỏ.

---

## ⚙️ 6. Kiến Trúc & Danh Sách Script Chính

- **Pooling**: [ObjectPool.cs](Assets/Scripts/Core/ObjectPool.cs), [AudiencePoolManager.cs](Assets/Scripts/Pooling/AudiencePoolManager.cs), [WorldCoinPopupManager.cs](Assets/Scripts/Pooling/WorldCoinPopupManager.cs), [CoinPoolManager.cs](Assets/Scripts/Pooling/CoinPoolManager.cs).
- **Observer Event Bus**: [GameEvents.cs](Assets/Scripts/Core/GameEvents.cs), [StallTypes.cs](Assets/Scripts/Core/StallTypes.cs).
- **Điều phối & Làng Nghề**: [EconomyManager.cs](Assets/Scripts/Managers/EconomyManager.cs), [ShowManager.cs](Assets/Scripts/Managers/ShowManager.cs), [StallManager.cs](Assets/Scripts/Managers/StallManager.cs), [PuppetStageManager.cs](Assets/Scripts/Managers/PuppetStageManager.cs).
- **Thế Giới & Di Chuyển**: [VillageWaypointNetwork.cs](Assets/Scripts/World/VillageWaypointNetwork.cs), [AudienceController.cs](Assets/Scripts/Audience/AudienceController.cs), [CameraPanningController.cs](Assets/Scripts/World/CameraPanningController.cs), [WorldInteractable.cs](Assets/Scripts/World/WorldInteractable.cs).
- **Giao Diện & Popup**: [UIManager.cs](Assets/Scripts/UI/UIManager.cs), [CraftStallModalUI.cs](Assets/Scripts/UI/CraftStallModalUI.cs), [StagePerformanceModalUI.cs](Assets/Scripts/UI/StagePerformanceModalUI.cs), [TicketBoothModalUI.cs](Assets/Scripts/UI/TicketBoothModalUI.cs), [WorldCoinPopup.cs](Assets/Scripts/Effects/WorldCoinPopup.cs).
