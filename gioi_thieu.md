# 🎭 Nhà Hát Việt Rối Rít - Sổ Tay Hướng Dẫn & Giới Thiệu Trò Chơi

---

## 📌 1. Tổng Quan Trò Chơi (Game Overview)

**"Nhà Hát Việt Rối Rít"** là tựa game mô phỏng quản lý nhà hát dân gian (Tycoon / Idle Simulation) kết hợp các mini-game truyền thống, lấy cảm hứng sâu sắc từ văn hóa dân gian Việt Nam, đặc biệt là nghệ thuật **Múa rối nước Bắc Bộ** và nghề nặn **Tò he Xuân La**.

Trong game, bạn vào vai người quản lý khu thủy đình của một làng quê thanh bình. Nhiệm vụ của bạn là xây dựng, nâng cấp cơ sở vật chất, sắp xếp các con rối nước biểu diễn theo các tích trò nổi tiếng, đón tiếp các đoàn khán giả trong và ngoài nước, đồng thời duy trì và phát triển các gian hàng làng nghề truyền thống.

---

## 🌾 2. Bối Cảnh & Không Gian Nghệ Thuật Dân Gian

Không gian trong game được tái hiện đậm chất làng quê đồng bằng Bắc Bộ:
- **Thủy Đình Cổ Kính**: Sân khấu múa rối nước nằm giữa lòng ao làng với mái ngói cong, rèm mây che buồng trò và làn nước lăn tăn gợn sóng.
- **Quầy Vé Cổng Làng**: Nơi đón tiếp từng đoàn khách thập phương đến trẩy hội.
- **Gian Hàng Tò He**: Nơi lưu giữ nét đẹp tinh hoa từ bột gạo ngũ sắc của làng nghề Tò he Xuân La.
- **Xưởng Mộc Rối Nước**: Nơi bảo trì, đục đẽo và tô sơn lại các con rối gỗ sung ngâm nước sau mỗi buổi diễn.
- **Gian Hàng Quà Lưu Niệm**: Bán các món quà truyền thống (quạt nan, nón lá, rối gỗ mini) cho du khách.
- **Động Vật Thân Thuộc**: Chú chó vàng tung tăng vẫy đuôi bên hiên nhà và chú gà trống gáy sáng đầu ngõ tạo nên không khí hội làng sinh động.

---

## 🔄 3. Vòng Lặp Trò Chơi (Core Gameplay Loop)

```
       [ Khán Giả Đến Cổng Làng ]
                   │
                   ▼
       [ Mua Vé Tại Quầy Vé ] ───► (Thu Tiền Vé)
                   │
                   ▼
     [ Vào Khán Đài Thủy Đình ]
                   │
                   ▼
     [ Thưởng Thức Kịch Rối Nước ]
        │                       │
        ▼                       ▼
  [ Ném Tiền Tip ]      [ Mua Tò He & Lưu Niệm ]
        │                       │
        ▼                       ▼
 (Di chuột nhặt tiền)     (Doanh thu dịch vụ)
        │                       │
        └───────────┬───────────┘
                    ▼
          [ Tái Đầu Tư Lợi Nhuận ]
  ┌─────────────────┴─────────────────┐
  ▼                                   ▼
[ Nâng Cấp Sân Khấu / Mở Rộng ]   [ Mua Rối & Kích Hoạt Combo ]
```

1. **Đón khách & Bán vé**: Khán giả xuất hiện tại cổng làng (`SpawnPoint`), di chuyển đến Quầy vé để mua vé. Mỗi lượt mua vé cộng trực tiếp tiền vào quỹ nhà hát.
2. **Khán đài Thủy đình**: Khán giả sau khi soát vé sẽ vào vị trí quanh bờ ao, hào hứng theo dõi các con rối biểu diễn dưới nước.
3. **Tiền Tip (Tiền thưởng)**: Khán giả thích thú sẽ ném tiền tip ra sân. Người chơi rê chuột qua các đồng xu để thu lượm.
   > [!WARNING]
   > **Cơ chế rủi ro**: Nếu trên sân xuất hiện quá 10 đồng xu mà bạn không nhặt kịp, các đồng xu mới rơi sẽ bị trôi mất hoặc bị trừ phạt! Hãy chú ý thu tiền đều đặn.
4. **Bán Tò He & Đồ Lưu Niệm**: Khán giả đang xem diễn sẽ tiêu thụ tò he tại gian hàng và mua quà lưu niệm, tạo nguồn thu thụ động rất lớn.
5. **Bảo dưỡng rối**: Rối nước diễn liên tục 5 phút sẽ bị ngấm nước, hỏng hóc và giảm doanh thu. Cần đưa vào xưởng sửa chữa kịp thời!
6. **Mở rộng & Nâng sao**: Nâng cấp đủ 4 nhánh để tăng sao danh tiếng (0 ⭐ đến 5 ⭐), mở khóa thêm nhiều loại khán giả cao cấp (Tây ba lô, Phú ông...).

---

## 🏢 4. Các Hệ Thống & Cơ Chế Chuyên Sâu

### 4.1. Hệ Thống 4 Nhánh Nâng Cấp Sân Khấu (Stage Upgrades)

| Nhánh Nâng Cấp | Tác Dụng Trong Game | Chỉ Số Cấp Độ (Level 1 ➔ 10) |
| :--- | :--- | :--- |
| **1. Lượt Khách (Capacity)** | Tăng sức chứa tối đa khán giả trong khu vực khán đài xem múa rối. | Từ 5 khách ➔ 100 khách |
| **2. Giá Vé (Ticket Price)** | Tăng giá vé vào cửa, nâng cao trực tiếp doanh thu mỗi lượt khách. | Từ 1.000đ ➔ 25.000đ |
| **3. Tốc Độ (Service Speed)** | Giảm thời gian soát vé tại quầy, tránh tình trạng khách ùn ứ dài hàng. | Từ 0.80s ➔ 0.25s / khách |
| **4. Chỗ Diễn (Stage Slots)** | Mở khóa thêm bục diễn trên mặt nước (tối đa 6 bục diễn). | Từ 1 bục ➔ 6 bục diễn |

- **Bậc Sao Danh Tiếng (0 - 5 Sao)**:
  - 0 Sao: Hội làng sơ khai (đón trẻ em, bà cụ).
  - 1 - 2 Sao: Làng nghề nhộn nhịp (đón thanh niên, thiếu nữ, bà bán hàng).
  - 3 - 4 Sao: Điểm hẹn văn hóa (đón khách ngoại quốc - Tây ba lô, khách nữ du lịch).
  - 5 Sao: Nhà hát danh trấn (đón Phú ông với mức tip cực khủng).

---

### 4.2. Hệ Thống Nhân Vật Rối & Bộ Combo Vở Diễn

Game sở hữu 6 nhân vật rối nước truyền thống, được hoạt họa chi tiết bằng Sprite 2D mượt mà:

1. **Chú Tễu**: Nhân vật biểu tượng, bụng tròn, tay vẫy, miệng cười tươi mở màn cho hội làng.
2. **Vua Lê Lợi**: Tái hiện tích truyện trao trả gươm báu thần cho Rùa Vàng.
3. **Con Trâu**: Hình ảnh thân thương của đồng quê "con trâu là đầu cơ nghiệp".
4. **Rùa Vàng (Kim Quy)**: Thần kim quy rẽ sóng nổi lên giữa hồ.
5. **Cô Gái Nông Thôn**: Duyên dáng trong tà áo tứ thân bên dòng nước.
6. **Cô Tiên**: Bay lượn mềm mại trong vũ điệu Tiên Sa.

#### 🔥 Kích Hoạt Combo Tích Trò:
Khi bạn bố trí các nhân vật cùng một vở diễn lên sân khấu cùng lúc, hiệu ứng Combo sẽ tự động kích hoạt:
- **Combo "Làng Quê"** *(Chú Tễu + Con Trâu + Cô Gái)*:
  - 💰 `+25% Giá vé` | 🍀 `+15% Tỷ lệ ném tip` | 👥 `+2 Sức chứa khán giả`
- **Combo "Sự Tích Hồ Gươm"** *(Vua Lê Lợi + Rùa Vàng)*:
  - 💰 `+40% Giá vé` | 🍀 `+20% Tỷ lệ ném tip` | 👥 `+4 Sức chứa khán giả`
- **Combo "Tứ Linh / Tiên Cảnh"** *(Cô Tiên + Rùa Vàng + Vua Lê Lợi)*:
  - 💰 `+50% Giá vé` | 🍀 `+25% Tỷ lệ ném tip` | 👥 `+5 Sức chứa khán giả`

---

### 4.3. Quầy Tò He & Mini-game Nghệ Nhân Nặn Tò He

- **Cơ chế tiêu thụ**: Tò he được bán tự động cho khán giả trong khán đài. Càng đông khách, tốc độ bán tò he càng nhanh (chu kỳ từ 300s rút ngắn xuống tối đa 60s).
- **Phần thưởng**: Mỗi đợt bán hết tò he thu về khoản tiền lớn tính theo % giá vé.
- **Mini-game**: Nhấp vào quầy Tò he để tự tay nặn mẻ mới: tham gia mini-game ghép tranh dân gian để nhận ngay **20.000đ** tiền thưởng nóng và làm đầy kho tò he 100%!

---

### 4.4. Xưởng Rối Nước & Mini-game Đục Rối - Phục Hồi Độ Bền

- **Độ bền con rối**: Dưới tác động ngâm nước liên tục, sau **300 giây (5 phút)**, con rối sẽ bị hỏng hóc.
- **Debuff khi hỏng**: Sân khấu bị giảm **50% doanh thu** và khán giả phàn nàn.
- **Khắc phục**: Nhấp vào Xưởng rối để khởi động mini-game sửa chữa (ghép khớp gỗ, gọt giũa và sơn phết lại) để phục hồi 100% độ bền cho đoàn rối.

---

### 4.5. Sổ Tay Thợ Nghề & Tự Động Hóa (Staff Handbook)

Bạn không cần phải tự tay làm mãi một việc! Khi tích lũy đủ tài chính, bạn có thể thuê các nghệ nhân:
1. **Bà Cụ Tò He**: Tự động nhào bột và nặn tò he khi kho gần cạn. Cấp càng cao, tốc độ làm tò he càng nhanh.
2. **Bác Thợ Mộc Sửa Rối**: Tự động sửa chữa con rối ngay khi phát hiện hỏng hóc, giúp sân khấu luôn diễn liên tục không bị gián đoạn.
3. **Cô Bán Quà Lưu Niệm**: Bán quạt, nón lá, túi thổ cẩm theo từng đợt định kỳ (từ 30s rút ngắn xuống 10s/đợt), mang lại thêm 10% - 35% giá vé từ mỗi khách.

---

## 🎨 5. Bố Cục Giao Diện Mới (Modern Contextual UI)

Phiên bản mới đã **loại bỏ hoàn toàn 2 thanh menu tĩnh che kín hai bên màn hình**, thay thế bằng **Giao Diện Tương Tác Ngữ Cảnh (Contextual Popups)**:

- 🚪 **Bấm Quầy Vé** (`Stall_TicketBooth`): Mở cửa sổ nâng cấp 4 nhánh sân khấu (Sức chứa, Giá vé, Tốc độ, Chỗ diễn).
- 🐉 **Bấm Quầy Tò He** (`Stall_ToHe`): Mở cửa sổ theo dõi tồn kho tò he & chơi Mini-game Nặn Tò He.
- 🪵 **Bấm Xưởng Rối** (`Workshop_PuppetRepair`): Mở cửa sổ theo dõi độ bền rối nước & chơi Mini-game Sửa Rối.
- 🌊 **Bấm Thủy Đình** (`Stage_ThuyDinh`): Mở cửa sổ thiết lập bục diễn, gắn/tháo con rối và xem hiệu ứng Combo vở diễn.
- 🛍️ **Bấm Quầy Lưu Niệm** (`Stall_Souvenir`): Mở Sổ tay Thợ Nghề (thuê và nâng cấp 3 nghệ nhân).
- 📊 **Thanh HUD Đỉnh Màn Hình (Topbar)**: Tinh tế, gọn gàng, hiển thị số tiền hiện có, tốc độ thu nhập, cấp sao danh tiếng và thanh tiến trình buổi diễn.
- 🧭 **Thanh Điều Hướng Đáy (Bottom Quick Dock)**: Gồm 5 nút tắt nhanh giúp người chơi mở ngay các bảng điều khiển kể cả khi đang zoom sát camera ở một góc khác.

---

## 🎮 6. Hướng Dẫn Điều Khiển (Controls Guide)

| Thao Tác | Phím / Chuột | Tác Dụng |
| :--- | :--- | :--- |
| **Di Chuyển Camera (Pan)** | Phím `W`, `A`, `S`, `D` hoặc `Phím Mũi Tên` | Lướt xem toàn bộ khung cảnh làng quê |
| **Kéo Thả Bản Đồ** | `Giữ Chuột Phải` và kéo chuột | Kéo màn hình mượt mà tự do |
| **Phóng To / Thu Nhỏ** | `Cuộn Chuột Giữa (Scroll Wheel)` | Zoom cận cảnh ngắm nhân vật hoặc zoom toàn cảnh |
| **Thu Lượm Tiền Tip** | `Di Chuột Qua Đồng Xu (Hover)` | Tự động nhặt tiền ném thưởng vào tài khoản |
| **Mở Bảng Thiết Lập** | `Nhấp Chuột Trái` vào công trình tương ứng | Mở cửa sổ chức năng của công trình đó |
| **Đóng Bảng Cửa Sổ** | Nhấp nút `[X]` hoặc nhấp vào vùng nền mờ | Đóng cửa sổ đang mở để quay lại trò chơi |

---

## ⚙️ 7. Kiến Trúc Kỹ Thuật Mới & Tối Ưu Hóa (Clean Architecture)

Dự án đã được tái cấu trúc toàn diện theo các nguyên lý Clean Code và Design Patterns chuẩn mực:

1. **Loại bỏ 100% VideoPlayer trên Nhân Vật & Chuyển Sang 2D Sprite Animation Hoàn Toàn**:
   - Trước đây: Game chạy các video MP4 trên 3D Quads với ChromaKey Shader, gây tiêu tốn cực lớn tài nguyên CPU/GPU, dễ lệch khung hình và lag UI.
   - Hiện tại: Tất cả nhân vật (10 loại khán giả, 6 con rối nước, 2 con thú làng quê) đã được chuyển đổi 100% sang `SpriteRenderer` + `Animator` với chuỗi frame PNG trong suốt và AnimatorController mượt mà. Đã loại bỏ hoàn toàn các VideoPlayer và 3D Quads cũ trong scene `Play.unity`.
   - **Chuẩn hóa tỷ lệ kích thước (Asset Scaling Standards)**:
     - Khán giả (`Audience`): Kích thước chuẩn `Scale (70, 70, 1)`, chiều cao thực tế ~250 units, tỷ lệ cân đối hoàn hảo với quầy quán (~750-1200 units) và khung nhìn camera (chiều cao 1012 units).
     - Con rối nước (`Puppets`): Kích thước chuẩn `Scale (60, 60, 1)`, chiều cao ~175 units, vừa vặn trên mặt nước Thủy Đình và giữa các bục diễn (`Slot_01` ➔ `Slot_06`).
     - Vật nuôi (`Animals`): Chó vàng `Scale (40, 40, 1)` (cao 128 units), Gà trống `Scale (35, 35, 1)` (cao 112 units), sinh động và rõ nét trên nền cỏ làng quê.
2. **Object Pooling Pattern**:
   - `AudiencePoolManager`: Tái sử dụng toàn bộ 10 loại khán giả xuất hiện liên tục trong làng, không còn hiện tượng Garbage Collection (GC Alloc) do Instantiate/Destroy liên tục.
   - `CoinPoolManager`: Tái sử dụng đồng xu tiền tip.
   - `FloatingTextManager`: Tái sử dụng chữ số sát thương / tiền thưởng bay lên.
3. **Observer Pattern & Event Aggregator (`GameEvents`)**:
   - Decouple hoàn toàn giữa các Manager xử lý Logic (`EconomyManager`, `ShowManager`, `PuppetStageManager`...) và Hệ thống Giao diện (`UIManager`, các Panel). Khi số dư tiền hoặc độ bền thay đổi, Event kích hoạt độc lập, loại bỏ triệt để phụ thuộc chéo.
4. **State Machine (`AudienceController`)**:
   - Quản lý trạng thái khán giả chặt chẽ: `Spawning` ➔ `Queuing` ➔ `BuyingTicket` ➔ `Entering` ➔ `Watching` ➔ `Tipping` ➔ `Exiting`.
5. **Generic Singleton (`Singleton<T>`)**:
   - Khởi tạo an toàn, kiểm soát truy cập tập trung cho các hệ thống cốt lõi.

---

## 📁 8. Tổ Chức Cấu Trúc Dự Án & Hierarchy Chuẩn Mực

Dự án đã được dọn dẹp sạch sẽ toàn bộ các thư mục lộn xộn (`New Folder`, `Khán giả`, `Minigame`, các file trôi nổi ngoài thư mục gốc), đồng thời thiết lập hệ thống thư mục và Hierarchy chuyên nghiệp theo chuẩn dự án Unity thương mại:

### 8.1. Cấu Trúc Thư Mục Chuẩn (Project Layout)
- 🎨 `Assets/Art/`: Toàn bộ sprite và đồ họa được phân loại chi tiết theo ngữ cảnh:
  - `Backgrounds/`: Nền cỏ, hình ảnh ao làng, texture môi trường.
  - `Buildings/`: Các công trình (Thủy đình, Quầy vé, Gian hàng tò he, Xưởng sửa rối, Quầy lưu niệm).
  - `Environment/`: Cây cối, rào tre, khóm trúc, cổng làng.
  - `Minigames/`: Đồ họa cho các mini-game (bột nặn, khớp gỗ, dụng cụ gọt giũa).
  - `Puppets/`: Sprites các nhân vật múa rối nước.
  - `UI/`: Khung bảng, nút bấm, biểu tượng icon, thẻ bài.
- 🎬 `Assets/Animations/`: Chứa tất cả Animation Clips và Animator Controllers chuẩn 2D Sprite.
- 🎵 `Assets/Audio/`: File âm thanh nhạc nền (BGM) và hiệu ứng (SFX).
- 📜 `Assets/Data/`: ScriptableObjects cấu hình dữ liệu con rối (`Data_*.asset`).
- 📦 `Assets/Prefabs/`: Prefab chuẩn cho Khán giả (`Audience`), Sân khấu, Môi trường, UI và Minigame.
- 🗺️ `Assets/Scenes/`: Chứa scene chính `Play.unity` và scene gốc `Main.unity`.
- 💻 `Assets/Scripts/`: Mã nguồn C# phân nhóm mạch lạc theo Domain-Driven Design:
  - `Animals/`: Hành vi di chuyển tự do của vật nuôi trong làng.
  - `Audience/`: Bộ điều khiển trạng thái, hành vi và di chuyển của khán giả.
  - `Audio/`: Quản lý phát nhạc và âm thanh.
  - `Core/`: Các hệ thống cốt lõi, Singleton generic, Event Bus.
  - `Effects/`: Hiệu ứng đồ họa, xoay nút, di chuyển mây bóng râm.
  - `Legacy/`: Chứa các script nguyên bản cũ được bảo lưu trong namespace riêng biệt (`RoiRit.Legacy`).
  - `Managers/`: Toàn bộ 10 hệ thống quản lý game (Economy, Show, Workshop, Staff, StageUpgrade, PuppetStage, FloatingText...).
  - `Minigames/`: Logic mini-game nặn tò he và sửa chữa rối.
  - `Pooling/`: Các bộ điều khiển Generic Object Pooling.
  - `Puppets/`: Cấu trúc dữ liệu và điều khiển các con rối nước.
  - `UI/`: Các bảng giao diện tương tác, thanh HUD và menu.
  - `World/`: Tương tác chạm vào các công trình thế giới và bóng mây trôi.
- ⚙️ `Assets/Settings/`: Cấu hình URP 2D Render Pipeline.

### 8.2. Bố Cục Hierarchy Scene `Play.unity` (8 Nhóm Root Khoa Học)
Hierarchy của scene `Play.unity` đã được tổ chức lại thành 8 danh mục root rõ ràng, đánh dấu bằng header trực quan tại tọa độ gốc `(0, 0, 0)`:

1. `--- [MANAGERS] ---`:
   - Chứa `GameManager` tập trung toàn bộ 10 hệ thống cốt lõi (`EconomyManager`, `ShowManager`, `PuppetStageManager`, `WorkshopManager`, `StaffManager`, `StageUpgradeManager`, `AudiencePoolManager`, `CoinPoolManager`, `FloatingTextManager`, `UIManager`).
2. `--- [CAMERAS & LIGHTING] ---`:
   - `Main Camera` tích hợp `CameraPanningController` và `AudioListener`.
3. `--- [WORLD & SCENERY] ---`:
   - `World_Root`: Nền cỏ, bờ ao, khóm trúc, rặng liễu, rào chắn.
   - Các vùng sinh bóng mây trôi `Cloud_Zone_Area`.
4. `--- [BUILDINGS & STALLS] ---`:
   - `Stage_ThuyDinh`: Sân khấu múa rối nước.
   - `Puppet_Slots_Container`: Chứa 6 bục diễn (`Slot_01` ➔ `Slot_06`) được trang bị sẵn 6 con rối nước 2D animated (`Puppet_ChuTeu`, `Puppet_VuaLeLoi`, `Puppet_ConTrau`, `Puppet_RuaVang`, `Puppet_CoGai`, `Puppet_CoTien`) bơi múa trực tiếp trên mặt nước.
   - `Stall_TicketBooth`: Quầy vé đón khách.
   - `Stall_ToHe`: Gian hàng tò he làng nghề.
   - `Workshop_PuppetRepair`: Xưởng đục và bảo trì con rối.
   - `Stall_Souvenir`: Quầy lưu niệm văn hóa làng quê.
5. `--- [WAYPOINTS & GATES] ---`:
   - Các điểm mốc điều hướng AI khán giả: `Waypoint_SpawnPoint`, `Waypoint_TicketCounter`, `Gate_Entrance`, `Gate_Exit`.
   - `Audience_Village_Live`: Nhóm 10 khán giả 2D Sprite sống động hoạt động trực tiếp trong làng gồm đầy đủ 10 loại nhân vật trong project: Bà cụ (`Audience_BaCu`), Bé gái (`Audience_BeGai`), Bé trai (`Audience_BeTrai`), Chàng trai (`Audience_ChangTrai`), Thiếu nữ (`Audience_ThieuNu`), Khách nữ (`Audience_Khachnu`), Ông cụ (`Audience_OngCu`), Phú ông (`Audience_Phuong`), Tây ba lô (`Audience_Taybalo`), Bà bán hàng (`Audience_Banhang`).
6. `--- [ANIMALS] ---`:
   - Chú chó vàng vẫy đuôi (`Animal_ChoVang`, scale 40) và chú gà trống gáy sáng (`Animal_GaTrong`, scale 35).
7. `--- [UI & HUD CANVAS] ---`:
   - `Canvas_GamePlay`: HUD Topbar, Dock nút nhanh, các Popup tương tác công trình.
   - `Canvas_MainMenu`: Giao diện mở đầu trò chơi.
   - `Canvas_LoadingScreen`: Màn hình chờ.
   - `EventSystem`: Xử lý input sự kiện UI.
8. `--- [AUDIO] ---`:
   - Hệ thống phát nhạc nền lễ hội làng và âm thanh tương tác.

---

## ⛩️ 9. Hệ Thống Hoạt Họa Rạp Hát Múa Rối Nước (Thủy Đình) & Kiến Trúc Sắp Xếp Trục X/Y Theo Pivot (Y-Depth Sorting)

Để giải quyết triệt để vấn đề thiếu hụt hình ảnh Thủy Đình và lỗi hiển thị đè lớp (z-sorting) giữa các thực thể 2D, hệ thống đã được tái cấu trúc toàn diện:

### 9.1. Tách Frame Video & Hoạt Họa Rạp Hát Thủy Đình (Stage Theater Animation)
- **Nguồn Video**: Video gốc `gemini_generated_video_0b23461f.mp4` được giải mã và phân tích chu kỳ tuần hoàn gợn sóng/cờ bay (chu kỳ ~2.2s).
- **Tách 16 Frame Trong Suốt Chuẩn**:
  - Trích xuất 16 frame đại diện (`Stage_Theater_00.png` ➔ `Stage_Theater_15.png`) lưu tại `Assets/Animations/Environment/Stage_Theater/`.
  - Áp dụng thuật toán phân tích thành phần liên thông (Connected Components) kết hợp khử viền màu (De-fringing & Unmixing Alpha), loại bỏ triệt để 100% các mảng nền trắng bọc kín bên trong khung đèn lồng, kẽ cờ lễ hội, dải lụa buồng trò và chân đế rạp thủy đình mà không làm suy hao màu sắc hay chi tiết kiến trúc.
- **Animation Clip & Controller**:
  - `Stage_Theater_Anim.anim`: Chạy vòng lặp 16 frame ở tần số 8 fps (chu kỳ 2.0s) tạo cảm giác nước dập dềnh và cờ bay tự nhiên.
  - `Stage_Theater_Controller.controller`: Điều khiển trạng thái mặc định của Thủy Đình.
- **Bố Trí Vào Cảnh `Play.unity`**:
  - Đối tượng `Stage_ThuyDinh` được đặt chính xác tại tọa độ thế giới `(X: -5.4, Y: 3506.8, Z: 0)`.
  - Đối tượng con `Stage_Theater_Visual` mang `SpriteRenderer` kích thước thực `1888 x 1062` units (tỉ lệ scale 147.5 ở PPU 100), bao trùm toàn bộ lòng ao biểu diễn.
  - Tích hợp `BoxCollider2D` trigger `1888 x 1060` và script `WorldInteractable (FacilityType.WaterStage)` cho phép người chơi bấm vào bất kỳ đâu trên Thủy Đình để mở bảng thiết lập con rối.

---

### 9.2. Sắp Xếp Lưới Trục X - Y Cân Xứng (X/Y Coordinate Alignment)
Các vị trí biểu diễn trên sân khấu nước đã được căn chỉnh thành lưới 2 hàng đối xứng hoàn hảo:
- **Hàng sau (Row 1 - Bắc)**:
  - `Slot_01`: `(X: -300, Y: 3450, Z: -1)` - Biểu diễn `Puppet_ChuTeu`
  - `Slot_02`: `(X: 0, Y: 3450, Z: -1)` - Biểu diễn `Puppet_VuaLeLoi`
  - `Slot_03`: `(X: 300, Y: 3450, Z: -1)` - Biểu diễn `Puppet_ConTrau`
- **Hàng trước (Row 2 - Nam)**:
  - `Slot_04`: `(X: -300, Y: 3320, Z: -1)` - Biểu diễn `Puppet_RuaVang`
  - `Slot_05`: `(X: 0, Y: 3320, Z: -1)` - Biểu diễn `Puppet_CoGai`
  - `Slot_06`: `(X: 300, Y: 3320, Z: -1)` - Biểu diễn `Puppet_CoTien`

Cả 6 con rối đều nổi múa trực tiếp trong lòng ao nước của rạp hát Thủy Đình, không còn tình trạng lệch tọa độ hay trôi ra bãi cỏ.

---

### 9.3. Kiến Trúc Order Theo Pivot Đối Tượng (Y-Axis Pivot Depth Sorting)
Trong phối cảnh 2D Top-down / Isometric, quy tắc thị giác bất biến là: **Đối tượng ở càng xa (phía Bắc / Y cao hơn) phải vẽ trước và nằm phía sau đối tượng ở gần hơn (phía Nam / Y thấp hơn)**. Hệ thống đã triển khai giải pháp đồng bộ 4 lớp:

1. **Cấu Hình Pipeline Render (URP 2D & GraphicsSettings)**:
   - `m_TransparencySortMode: 3` (CustomAxis)
   - `m_TransparencySortAxis: {x: 0, y: 1, z: 0}`
   - Hệ thống tự động phân loại chiều sâu theo tọa độ Y của Pivot điểm tiếp đất.
2. **Chuẩn Hóa Pivot Trên 216 Sprite Meta Files**:
   - Khán giả (`Audience`): Pivot đặt tại vị trí bàn chân `(x: 0.5, y: 0.25)`.
   - Con rối (`Puppets`): Pivot đặt tại ngấn nước tiếp giáp `(x: 0.5, y: 0.15)`.
   - Vật nuôi (`Animals`): Pivot đặt tại chân chạm đất `(x: 0.5, y: 0.0)`.
   - Công trình (`Buildings`): Pivot đặt tại mép đáy chân móng `(x: 0.5, y: 0.0)`.
   - Thiết lập `m_SpriteSortPoint: 1` (Pivot) trên 100% các `SpriteRenderer` trong scene và prefab.
3. **Công Thức Tính Toán Thứ Tự Hiển Thị (`sortingOrder`)**:
   $$\text{sortingOrder} = 5000 - \text{RoundToInt}(Y_{\text{pivot}})$$
   - Nền cỏ & Ao nước (`Asset 1`, `Mat ho`): `Order = 0 ➔ 1` (Luôn ở dưới cùng).
   - Rạp Thủy Đình (`Stage_Theater_Visual`, $Y = 3507$): `Order = 1400`
   - Rối nước Hàng 1 ($Y = 3450$): `Order = 1550` (Nổi phía trước phông nền Thủy Đình).
   - Rối nước Hàng 2 ($Y = 3320$): `Order = 1680` (Nổi phía trước Hàng 1).
   - Quầy Vé ($Y = 2655$): `Order = 2345`
   - Khán giả khu soát vé ($Y = 2620 \rightarrow 2500$): `Order = 2380 ➔ 2500`
   - Động vật làng ($Y = 2350, 2200$): `Order = 2650, 2800`
   - Quầy Tò He ($Y = 2057$): `Order = 2943`
   - Quầy Lưu Niệm ($Y = 1997$): `Order = 3003`
   - Xưởng Sửa Rối ($Y = 1618$): `Order = 3382`
   - Khán giả cổng làng ($Y = 1600$): `Order = 3400`
   - Hiệu ứng rớt tiền & vé (`TipCoin`, `TicketPop`): `Order = 5000 - Y + 10` (Luôn hiển thị nổi bật trên mặt đất phía trước nhân vật).
4. **Cơ Chế Dynamic Y-Sorting Theo Thời Gian Thực (`DynamicYSorter.cs`)**:
   - Script `DynamicYSorter` (hoặc logic tích hợp trong `AudienceController` và `AnimalWander`) tự động tính toán lại `sortingOrder` mỗi khi đối tượng bước đi. Khán giả đi vòng qua sau quầy vé sẽ tự động lặn sau mái quầy vé, khi bước xuống trước sân sẽ lập tức hiển thị đè lên trước quầy vé một cách mượt mà và tự nhiên.

---

*Chúc bạn có những giây phút thư giãn tuyệt vời và đưa nghệ thuật Múa Rối Nước Việt Nam vươn xa cùng **Nhà Hát Việt Rối Rít**!* 🌟🎭
