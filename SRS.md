# Software Requirements Specification (SRS) — JoyChick 95

> **Ngôn ngữ / Language:** **Tiếng Việt** | [English (`SRS.en.md`)](./SRS.en.md)  
> **Trạng thái tài liệu:** Baseline Tháng 0 (Hoàn thiện Phân tích & Đặc tả trước khi lập trình Unity)  
> **Cập nhật lần cuối:** 2026-11-28  
> **Chính sách bảo trì:** Tự động cập nhật đồng bộ cả 2 bản (`SRS.md` & `SRS.en.md`) mỗi ngày sau mỗi task hoàn thành.  
> **Tác giả / Solo Dev:** `KaitoDeus`  
> **Kho lưu trữ Git:** `https://github.com/KaitoDeus/JoyChick95`  
> **Tài nguyên công khai liên quan trong repo:** [`README.md`](./README.md) · [`prototype/index.html`](./prototype/index.html) · [`prototype/assets/menu_main.jpg`](./prototype/assets/menu_main.jpg) · [`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf)

---

## Mục Lục

1. [Giới Thiệu & Tổng Quan Dự Án](#1-giới-thiệu--tổng-quan-dự-án)
2. [Mô Tả Tổng Thể Hệ Thống & Ánh Xạ Vị Trí Ca Làm Việc](#2-mô-tả-tổng-thể-hệ-thống--ánh-xạ-vị-trí-ca-làm-việc)
3. [Yêu Cầu Chức Năng (Functional Requirements)](#3-yêu-cầu-chức-năng-functional-requirements)
4. [Yêu Cầu Phi Chức Năng (Non-Functional Requirements)](#4-yêu-cầu-phi-chức-năng-non-functional-requirements)
5. [Hệ Thống Sơ Đồ Phân Tích & Thiết Kế](#5-hệ-thống-sơ-đồ-phân-tích--thiết-kế)
6. [Ma Trận Phạm Vi: MVP vs Phase 2](#6-ma-trận-phạm-vi-mvp-vs-phase-2)
7. [Lộ Trình Thực Thi & Kiểm Thử WebGL (7 Tháng)](#7-lộ-trình-thực-thi--kiểm-thử-webgl-7-tháng)
8. [Danh Mục Câu Hỏi Mở Cần Chốt Trước Khi Code Unity](#8-danh-mục-câu-hỏi-mở-cần-chốt-trước-khi-code-unity)
9. [Nhật Ký Cập Nhật Tài Liệu](#9-nhật-ký-cập-nhật-tài-liệu)

---

## 1. Giới Thiệu & Tổng Quan Dự Án

### 1.1. Mục Đích & Quy Trình Phát Triển
Tài liệu này là đặc tả yêu cầu phần mềm (**SRS**) chuẩn hóa cho tựa game **JoyChick 95** *(tên Việt hóa tham chiếu: Tiệm Gà 95)* — game mô phỏng làm việc và vận hành cửa hàng gà rán phong cách **2D Pixel Art, góc nhìn từ trên xuống (Top-Down)**, thiết kế **nhiều tầng (Multi-floor)**.

Dự án được triển khai bài bản bởi **Solo Dev** theo quy trình:

$$\text{Phân tích Nghiệp vụ} \rightarrow \text{Diagram \& SRS} \rightarrow \text{Prototype UI \& Wireframe} \rightarrow \text{Code Unity C\#} \rightarrow \text{Build WebGL Custom Domain}$$

### 1.2. Bối Cảnh Không Gian & Cơ Sở Nghiệp Vụ
* **Bối cảnh cửa hàng:** Mô hình cửa hàng gà rán **nhà phố độc lập nhiều tầng** đặc trưng tại TP. Hồ Chí Minh — gồm **Tầng Trệt (`TRỆT`)** cho quầy nhận đơn, bếp một chiều và sảnh ăn tầng trệt; **Tầng Lầu (`LẦU`)** cho sảnh ăn gia đình và khu vực tiệc; cùng khu điều hành/kho mở rộng ở giai đoạn sau.
* **Cơ sở vận hành QSR:** Mô phỏng quy trình vận hành thực tế của chuỗi cửa hàng thức ăn nhanh (bếp một chiều, nguyên tắc kho `FIFO`, tẩm bột–nghỉ bột, chiên áp suất, giới hạn giữ nhiệt `Holding Time`, đơn hàng đa kênh và bộ tiêu chuẩn chấm điểm `F-S-C`) kết hợp ánh xạ 1-1 với dữ liệu bảng phân ca cửa hàng.
* **Nguyên tắc đặc tả:** Không tự suy diễn các mã viết tắt nội bộ chưa có giải nghĩa chi tiết (`GS`, `HDT`) hoặc cơ chế gameplay chưa chốt; các điểm còn mở được ghi nhận minh bạch tại [Mục 8](#8-danh-mục-câu-hỏi-mở-cần-chốt-trước-khi-code-unity).

### 1.3. Quy Tắc Bản Quyền & Nhận Diện Parody (BẮT BUỘC)
* **An toàn sở hữu trí tuệ:** Toàn bộ tên game, tên món ăn, logo, linh vật và nhận diện hình ảnh trong game đều là **tài sản hư cấu / parody độc lập**, không sử dụng tên thương hiệu, tên món độc quyền hay logo của bất kỳ chuỗi F&B thực tế nào ngoài đời.
* **Bộ nhận diện chính thức của `JoyChick 95`:**
  * **Tên game:** **`JoyChick 95`**
  * **Logo & Linh vật:** Khung bảng hiệu nâu tối (`#2A1D1B`) viền vàng mật ong (`#F2A93B`), tem biển số nhà `95` đỏ gạch (`#C93B2B`), kết hợp huy hiệu **chú gà con tròn mũm mĩm đội nón đầu bếp trắng** (minh họa chuẩn tại [`prototype/assets/menu_main.jpg`](./prototype/assets/menu_main.jpg)).
  * **Font UI chính thức:** **`VT323`** ([`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf), giấy phép mở SIL OFL, hỗ trợ đầy đủ tiếng Việt có dấu).

### 1.4. Thuật Ngữ & Ký Hiệu Viết Tắt

| Ký hiệu / Thuật ngữ | Định nghĩa / Vai trò trong tài liệu | Trạng thái |
| :--- | :--- | :--- |
| **F – S – C** | Bộ 3 chỉ số vận hành sống còn: **F**ood (Chất lượng món), **S**peed & Service (Tốc độ & dịch vụ), **C**leanliness & Condition (Vệ sinh & điều kiện cơ sở vật chất). | Đã chốt |
| **FIFO** | *First In, First Out* — Nguyên tắc nhập trước – xuất trước trong kho lạnh/kho khô và thứ tự xử lý đơn bếp. | Đã chốt |
| **Holding Time** | Giới hạn thời gian giữ nóng tối đa của thành phẩm trong tủ giữ nhiệt (quy chuẩn 60 phút thực tế; quá hạn chuyển thành `Waste`). | Đã chốt |
| **Waste** | Thành phẩm quá hạn giữ nhiệt hoặc cháy hỏng phải hủy bỏ và ghi nhận hao hụt. | Đã chốt |
| **KDS** | *Kitchen Display System* — Màn hình hiển thị đơn hàng truyền từ quầy thu ngân/Kiosk/App xuống bếp. | Đã chốt |
| **SOS** | *Speed of Service* — Tốc độ phục vụ từ khi khách gọi món đến khi nhận món. | Đã chốt |
| **StationCode** | Mã định danh 14 vị trí làm việc cố định hàng ngày theo bảng phân ca. | Đã chốt |
| **DailyDuty** | 3 nhiệm vụ phát sinh tùy ngày không cố định (`TRANG TRÍ TIỆC`, `2NDTC`, `MASCOT`). | Đã chốt |
| **URP 2D / PPU** | *Universal Render Pipeline 2D* và *Pixels Per Unit* (`16` hoặc `32 px/unit`) trong Unity. | Đã chốt |
| **Brotli (`.br`) / WASM** | Chuẩn nén file WebGL của Unity và định dạng WebAssembly chạy trên trình duyệt. | Đã chốt |
| **`CC`**, **`CP`** | Vị trí cố định tại `COUNTER`; đã có chú thích thao tác lõi trong `prototype/index.html`, cần chốt thêm cơ chế tương tác chi tiết trong Unity. | Đã có chú thích lõi |
| **`GS`**, **`HDT`** | Hai ký hiệu nghiệp vụ nội bộ ghi nhận trong chú thích trạm ở `prototype/index.html` (`CP`, `CƠM/BURGER`, `PC`, `PANTRY`). | **Chờ xác nhận nghĩa** |

---

## 2. Mô Tả Tổng Thể Hệ Thống & Ánh Xạ Vị Trí Ca Làm Việc

### 2.1. Tầm Nhìn Gameplay & Thiết Kế Đa Tầng
* **Thể loại:** Time-Management / Job & Store Simulation / Semi-Tycoon (2D Pixel Art Top-Down, góc nhìn 3/4 hơi nghiêng).
* **Khái niệm "Design theo tầng" gồm 3 lớp:**
  1. **Không gian nhiều tầng (`Multi-floor`):** Tầng `TRỆT` (Counter, Bếp một chiều, Sảnh trệt) và Tầng `LẦU` (Sảnh ăn gia đình, Khu tiệc), chừa sẵn không gian cho `MANAGER` (văn phòng điều hành / kho tổng) ở Phase 2.
  2. **Kỹ thuật phân lớp hiển thị (`Tilemap Layering & Y-Sort`):** Nhân vật đi ra sau quầy/bàn bị che một phần thân, đi ra trước thì đè lên vật thể; toàn bộ các tầng chạy mô phỏng song song trong cùng Scene.
  3. **Tiến trình vai trò (`Tiered Career`):** MVP chơi ở 3 bộ phận **Crew** (`COUNTER`, `DINING`, `KITCHEN`); Phase 2 mở khóa **`MANAGER`** (quản lý ca, xếp lịch, P&L).

### 2.2. Bảng Phân Loại Bộ Phận & Vị Trí (Ánh Xạ 1-1 Bảng Phân Ca)

Tham số tham chiếu theo 2 khung ca từ dữ liệu phân ca thực tế:
* **Khung Ca 1 (Sáng/Trưa):** `7.0–16.0` | Total Hour: `102.0` | Sales ref: `50,000,000` | Dailies: `5.4%`.
* **Khung Ca 2 (Chiều/Tối):** `15.0–23.0` | Total Hour: `85.0`.

#### Bảng 2.2A — 14 Vị Trí Cố Định Hàng Ngày (`Fixed Stations`)

| Bộ phận | `StationCode` | Khung ca phân bổ tham chiếu | Chú thích thao tác lõi (`prototype/index.html`) | Vai trò đặc tả trong SRS |
| :--- | :--- | :--- | :--- | :--- |
| **COUNTER** | `CA 1` | Ca 1 (`10.0–15.0`, 4.0h), Ca 2 (`15.0–23.0`, 7.0h) | *Tươi cười chào khách* | Quầy thu ngân 1: chào khách, nhận đơn ăn tại chỗ/mang về, thanh toán, đẩy `OrderTicket` lên `KDS`. |
| **COUNTER** | `CA 2` | Ca 1 (`7.0–14.0`, 6.0h), Ca 2 (`17.0–23.0`, 5.0h) | *Tươi cười chào khách* | Quầy thu ngân 2: hoạt động song song `CA 1` chia tải hàng chờ. |
| **COUNTER** | `TAKE HOME` | Ca 1 (`4` slot), Ca 2 (`2` slot) | *Check lại note / Gạch đơn / Đảm bảo đầy đủ món* | Đóng gói, rà soát ghi chú/gạch đơn đủ món và giao đơn mang đi (và đơn giao hàng ở Phase 2). |
| **COUNTER** | `SODA` | Ca 1 (`9.0–16.0`, 6.0h), Ca 2 (`16.0–23.0`, 6.0h) | *Chuẩn bị đồ uống tại quầy* | Lấy đá, rót đồ uống đúng loại & số lượng theo `OrderTicket`. |
| **COUNTER** | `CC` | Ca 1 (`7.0–14.0`, 6.0h), Ca 2 (`CC/ TRANG TRÍ TIỆC 300K`, `15.0–23.0`) | *Check Zalo / Kiểm soát hoàn thành đơn* | Kiểm tra tin nhắn/ghi chú điều phối và kiểm soát hoàn thành đơn tại quầy; kiêm `TRANG TRÍ TIỆC` khi có tiệc. |
| **COUNTER** | `CP` | Ca 2 (`15.0–23.0`, 7.0h) | *Kiểm tra GS, Số lượng / Note bill* | Vị trí hỗ trợ Counter ca chiều tối: kiểm tra tiêu chuẩn `GS`, số lượng và ghi chú hóa đơn (`Note bill`). |
| **DINING** | `TRỆT` | Ca 1 (`7.0–14.0`, 6.0h), Ca 2 (`15.0–23.0`, 7.0h) | *Hỗ trợ khách & dọn sảnh Tầng Trệt* | Hỗ trợ khách tại tầng trệt, thu dọn khay bẩn (`Bus-clearing`), lau bàn/sàn, châm vật dụng sảnh. |
| **DINING** | `LẦU` | Ca 1 (`7.0–14.0`, 6.0h), Ca 2 (`16.0–23.0`, 6.0h) | *Hỗ trợ khách & dọn sảnh Tầng Lầu* | Hỗ trợ khách tại tầng lầu, thu dọn khay bẩn, lau dọn giữ điểm `C`, hỗ trợ khu bàn gia đình/tiệc. |
| **KITCHEN** | `PANTRY` | Ca 1 (`7.0–15.0`, 7.0h), Ca 2 (`PANTRY/ MASCOT`, `15.0–23.0`, 7.0h) | *Check HDT / Làm sản phẩm đúng tiêu chuẩn* | Kiểm tra `HDT` và chế biến Mì Ý & các món phụ đúng chuẩn. |
| **KITCHEN** | `FRYMAN` | Ca 1 (`7.0–15.0`, 7.0h), Ca 2 (`16.0–23.0`, 6.0h) | *Nhắc đảo gà* | Tẩm bột – chờ nghỉ – vận hành nồi chiên áp suất (nhắc đảo gà, lọc dầu) – chuyển tủ giữ nhiệt. |
| **KITCHEN** | `BACK UP` | Ca 1 (`2` slot `9.0–16.0`), Ca 2 (`15.0–23.0`, `17.0–23.0`) | *Chuẩn bị sản phẩm giờ cao điểm* | Tiếp liệu `FIFO` từ kho lạnh/kho khô, chuẩn bị hàng giờ cao điểm, kiểm soát `Holding Time` & hủy `Waste`. |
| **KITCHEN** | `CƠM/BURGER` | Ca 1 (`8.0–15.0`, 6.0h), Ca 2 (`17.0–23.0`, 5.0h) | *Đảm bảo hoàn thành sản phẩm đạt GS* | Chế biến Cơm và lắp ráp Burger đúng định lượng, đạt chuẩn `GS`. |
| **KITCHEN** | `KHOAI` | Ca 1 (`7.0–15.0`, 7.0h) | *Chiên & chia phần khoai tây* | Chiên khoai tây, vớt ráo dầu và chia khẩu phần theo đơn. |
| **KITCHEN** | `PC` | Ca 2 (`15.0–23.0`, 7.0h) | *Check kỹ món / Đạt GS* | Kiểm soát chất lượng món đạt `GS` và điều phối sản lượng bếp trong ca chiều tối. |

#### Bảng 2.2B — 3 Nhiệm Vụ Phát Sinh Tùy Ngày (`Dynamic Duties`) & Vai Trò Mở Rộng

| Loại | Tên nhiệm vụ / Vai trò | Bộ phận gắn kèm | Dữ liệu bảng phân ca & nghiệp vụ |
| :--- | :--- | :--- | :--- |
| **Dynamic Duty** | `TRANG TRÍ TIỆC` | `COUNTER` (kiêm cùng `CC`) | Bảng phân ca ghi `CC/ TRANG TRÍ TIỆC 300K`. Chuẩn bị trang trí khu tiệc khi có sự kiện. |
| **Dynamic Duty** | `2NDTC` | `DINING` | Bảng phân ca ghi `2NDTC 400K` (`8.0–15.0`, 6.0h). Chăm sóc khách tại bàn & bán thêm món phụ/nước. |
| **Dynamic Duty** | `MASCOT` | `KITCHEN` (kiêm cùng `PANTRY`) | Bảng phân ca ghi `PANTRY/ MASCOT`. Mặc đồ Mascot gà đầu bếp hoạt náo khu vực khách/tiệc. |
| **Mở rộng Phase 2** | `MANAGER` | Liên bộ phận (`Counter \| Dining \| Kitchen`) | Hiển thị ở trạng thái **KHÓA ("Đang phát triển")** tại màn hình chọn bộ phận trong MVP. |

### 2.3. Ràng Buộc Công Nghệ & Hạ Tầng Đích
* **Game Engine:** **Unity** (Unity 6 hoặc 2022.3 LTS), template **Universal 2D (URP)**, ngôn ngữ **C#**.
* **Đích phát hành bắt buộc:** **WebGL** triển khai trên **Tên miền riêng (Custom Domain)** (Cloudflare Pages, Vercel, Netlify, hoặc VPS Nginx/Apache) — không dừng ở itch.io.
* **Công cụ thiết kế & quản lý mã nguồn:**
  * Phác thảo luồng đi: **Excalidraw**
  * Wireframe ô lưới: **LDtk / Tiled / Unity Tilemap**
  * Vẽ Pixel Art: **Aseprite / LibreSprite**
  * Quản lý phiên bản: **Git + GitHub Desktop** (`.gitignore` loại trừ `Library/`, `Temp/`, `Build/`, v.v.).

---

## 3. Yêu Cầu Chức Năng (Functional Requirements)

> **Quy ước trạng thái:**
> * **`MVP`:** Giai đoạn lõi (Tháng 1–3 code Unity) — chơi trọn vẹn vòng lặp Crew đa tầng.
> * **`Phase 2`:** Giai đoạn mở rộng (Tháng 4–6) — bổ sung `DynamicDuty`, `MANAGER`, sự kiện TP.HCM, nâng cấp & cân bằng phát hành.
> * **`Prototype Ready`:** Đã kiểm chứng luồng UI tương tác song ngữ tại [`prototype/index.html`](./prototype/index.html).

### 3.1. Nhóm Giao Diện Ngoài Ca & Điều Hướng (`FR-UI`)

| Mã | Tên yêu cầu | Mô tả chi tiết | Trạng thái / Giai đoạn |
| :--- | :--- | :--- | :--- |
| `FR-UI-01` | Màn hình Menu Chính (`Main Menu`) | Hiển thị nền mặt tiền tòa nhà `JoyChick 95` đa tầng chiều tà (tỷ lệ `16:9`) với 4 nút xếp dọc chính giữa: `PLAY`, `OPTION`, `CREDITS`, `QUIT`. | `MVP` (`Prototype Ready`) |
| `FR-UI-02` | Luồng `PLAY` 2 Bước (`Chọn Bộ Phận` → `Chọn Vị Trí`) | **Bước 1:** Hiển thị 3 thẻ bộ phận Crew đang mở (`COUNTER`, `DINING`, `KITCHEN`) và thẻ `MANAGER` bị khóa kèm thông báo *"Đang phát triển"* (rung & hiện phụ đề cảnh báo khi nhấn).<br>**Bước 2:** Hiển thị danh sách `StationCode` cố định kèm mô tả thao tác lõi thuộc bộ phận vừa chọn để người chơi chọn vị trí vào ca. | `MVP` (`Prototype Ready`) |
| `FR-UI-03` | Màn hình `OPTION` (Cài đặt) | Điều chỉnh 3 thanh âm lượng (`Master` mặc định 80%, `BGM` 65%, `SFX` 90%), chuyển ngôn ngữ (`Tiếng Việt` / `English`), bật/tắt `Subtitle`, chọn độ phân giải `16:9` (`1280×720`, `1600×900`, `1920×1080`), chế độ màn hình (`Windowed`, `Borderless`, `Fullscreen`), nút `MẶC ĐỊNH` và `LƯU & QUAY LẠI`. | `MVP` (`Prototype Ready`) |
| `FR-UI-04` | Màn hình `CREDITS` (Tác giả & Chính sách) | Gồm 2 tab:<br>- **Người phát triển:** Hiển thị tên game (`JoyChick 95`) và tác giả (`KaitoDeus`).<br>- **Chính sách & Bản quyền:** Tuyên bố Parody độc lập, quyền riêng tư lưu cục bộ (`IndexedDB`/`LocalStorage`), điều khoản sử dụng. | `MVP` (`Prototype Ready`) |
| `FR-UI-05` | Pop-up `QUIT` (Xác nhận Thoát) | Hiển thị hộp thoại *"Bạn có chắc chắn muốn thoát khỏi trò chơi không?"* với 2 nút `KHÔNG` / `CÓ`. Trên WebGL (trình duyệt không cho tự đóng tab), khi chọn `CÓ` chuyển sang trạng thái thoát an toàn và cung cấp nút quay lại Menu chính. | `MVP` (`Prototype Ready`) |
| `FR-UI-06` | Kích hoạt Âm thanh WebGL (`Audio Gate`) | Nút tương tác đầu tiên / nút `BẮT ĐẦU CA` phải mở khóa `AudioContext` và bắt đầu phát BGM theo đúng quy định Autoplay của trình duyệt. | `MVP` |

### 3.2. Nhóm Hệ Thống Lõi, Đa Tầng & Điều Phối Ca (`FR-SYS`)

| Mã | Tên yêu cầu | Mô tả chi tiết | Giai đoạn |
| :--- | :--- | :--- | :--- |
| `FR-SYS-01` | Điều khiển Top-Down & Tương tác Trạm | Người chơi di chuyển 4 hướng (`Rigidbody2D` với `Gravity Scale = 0`) và tương tác với trạm thuộc phân quyền bằng `E` / `Space` thông qua interface `IInteractable`. | `MVP` |
| `FR-SYS-02` | Mô phỏng Đa Tầng Song Song (`TRỆT` – `LẦU`) | Toàn bộ các tầng (`TRỆT`, `LẦU`, và khu quản lý sau này) nằm trong **cùng 1 Scene** (tách nhau theo khoảng cách tọa độ + `Cinemachine Confiner`) để AI và khách ở mọi tầng chạy ngầm song song, không mất trạng thái và nhẹ bộ nhớ WebGL. | `MVP` |
| `FR-SYS-03` | Cầu thang & Thang nâng món (`Dumbwaiter`) | Người chơi/AI lên xuống tầng qua **Cầu thang** (dịch chuyển vị trí & camera sang tầng đích); hỗ trợ **Thang nâng thức ăn** chuyển khay giữa `TRỆT` và `LẦU` sau độ trễ ngắn (~2s). | `MVP` |
| `FR-SYS-04` | Phân Ca & Quyền Theo Bộ Phận | `StaffAgent` lưu `assignedDept` (`Counter`, `Dining`, `Kitchen`, `Management`), `primaryStation` (`StationCode`), `optionalDailyDuty` (`DailyDutyType`) và `allowedDepts`. | `MVP` |
| `FR-SYS-05` | Điều Phối Crew AI (`TaskQueue` & Pathfinding 2D) | Các vị trí còn lại trong ca do AI đảm nhiệm: di chuyển tránh chướng ngại vật bằng `NavMeshPlus` (hoặc A* 2D) và nhận việc từ `TaskQueueManager` khớp `StationCode`/`Department`, khóa bằng `isClaimed = true` để tránh trùng lặp. | `MVP` |
| `FR-SYS-06` | Chu Kỳ Một Ca & Cảnh Báo Liên Tầng | Một ca vận hành theo chu trình `Đầu ca → Trong ca → Cuối ca` (tổng kết doanh thu, `Waste`, `F-S-C`). Có icon/tab cảnh báo tầng khác khi tầng không quan sát bị bẩn hoặc khách chờ lâu. | `MVP` |
| `FR-SYS-07` | Kích Hoạt Nhiệm Vụ Tùy Ngày (`DynamicDuty`) | Đầu ngày chơi, căn cứ sự kiện ngày đó (VD: có đặt tiệc), hệ thống gán thêm `TRANG TRÍ TIỆC`, `2NDTC`, hoặc `MASCOT` vào slot Crew tương ứng. | `Phase 2` |
| `FR-SYS-08` | Lưu / Tải Dữ liệu Cục bộ (`Save/Load`) | Lưu tiến độ ngày chơi, doanh thu, nâng cấp và cài đặt dạng JSON vào bộ nhớ trình duyệt (`IndexedDB` trên WebGL / `Application.persistentDataPath`), bảo toàn dữ liệu khi F5 trang web. | `MVP` |

### 3.3. Nhóm Bộ Phận `COUNTER` (`FR-CTR`)

| Mã | Vị trí tương ứng | Tên chức năng | Nghiệp vụ chi tiết trong game | Giai đoạn |
| :--- | :--- | :--- | :--- | :--- |
| `FR-CTR-01` | **`CA 1`**, **`CA 2`** | Chào khách, Nhận đơn & Thanh toán | Thực hiện *"Tươi cười chào khách"*, nhận order từ hàng chờ (ăn tại `TRỆT`/`LẦU` hoặc `TAKE HOME`), thu tiền và phát hành `OrderTicket` lên `KDS`. | `MVP` |
| `FR-CTR-02` | **`TAKE HOME`** | Kiểm tra note, Đóng gói & Giao mang đi | Tiếp nhận thành phẩm từ bếp/quầy nước; thực hiện *"Check lại note / Gạch đơn / Đảm bảo đầy đủ món"*, đóng gói túi mang đi và giao khách. | `MVP` |
| `FR-CTR-03` | **`SODA`** | Chuẩn bị đồ uống tại quầy | Lấy đá, rót đồ uống theo đúng loại & số lượng trên `OrderTicket`, chuyển ra bàn giao cho `CA 1`/`CA 2` hoặc `TAKE HOME`. | `MVP` |
| `FR-CTR-04` | **`CC`** | Điều phối & Kiểm soát hoàn thành đơn | Thực hiện *"Check Zalo / Kiểm soát hoàn thành đơn"* tại quầy; có thể kiêm `TRANG TRÍ TIỆC` vào ngày có sự kiện *(chờ chốt cơ chế tương tác chi tiết trong Unity)*. | `MVP` *(chờ chốt chi tiết)* |
| `FR-CTR-05` | **`CP`** | Kiểm tra `GS`, Số lượng & Note bill | Thực hiện *"Kiểm tra GS, Số lượng / Note bill"* ở ca chiều tối (`15.0–23.0`) để tránh giao thiếu/nhầm đơn giờ cao điểm *(chờ chốt nghĩa `GS` & cơ chế chi tiết)*. | `MVP` *(chờ chốt chi tiết)* |
| `FR-CTR-06` | **`TRANG TRÍ TIỆC`** *(Tùy ngày)* | Trang trí & Chuẩn bị khu tiệc | Khi ngày có lịch tiệc, Crew được gán `CC/ TRANG TRÍ TIỆC` chuẩn bị trang trí khu tiệc trước giờ khách đến để mở khóa thưởng tiệc. | `Phase 2` |
| `FR-CTR-07` | *Mở rộng quầy* | Kiosk Tự Phục Vụ & Kênh Giao Hàng App | Khách tự đặt tại Kiosk (đôi khi kẹt giấy cần nhấn `E` sửa); tiếp nhận đơn từ tablet App giao hàng đối tác trong giờ cao điểm / trời mưa. | `Phase 2` |

### 3.4. Nhóm Bộ Phận `DINING` (`FR-DIN`)

| Mã | Vị trí tương ứng | Tên chức năng | Nghiệp vụ chi tiết trong game | Giai đoạn |
| :--- | :--- | :--- | :--- | :--- |
| `FR-DIN-01` | **`TRỆT`** | Hỗ trợ khách & Vệ sinh sảnh Tầng Trệt | Hướng dẫn/hỗ trợ khách tầng trệt, thu dọn khay bẩn (`Bus-clearing`) giải phóng bàn ăn, lau bàn/sàn và châm vật dụng trạm gia vị (giấy ăn, tương). | `MVP` |
| `FR-DIN-02` | **`LẦU`** | Hỗ trợ khách & Vệ sinh sảnh Tầng Lầu | Hỗ trợ khách tầng lầu, thu dọn khay bẩn giải phóng chỗ ngồi, lau dọn giữ điểm `C` và hỗ trợ bàn gia đình/tiệc trên lầu. | `MVP` |
| `FR-DIN-03` | **`2NDTC`** *(Tùy ngày)* | Chăm sóc & Bán thêm tại bàn | Vào ngày có `2NDTC`, Crew đi tuần quanh sảnh chăm sóc khách đang dùng bữa, nhận yêu cầu gọi thêm món phụ/nước tại bàn để tăng doanh thu. | `Phase 2` |

### 3.5. Nhóm Bộ Phận `KITCHEN` (`FR-KIT`)

| Mã | Vị trí tương ứng | Tên chức năng | Nghiệp vụ chi tiết trong game | Giai đoạn |
| :--- | :--- | :--- | :--- | :--- |
| `FR-KIT-01` | **`FRYMAN`** | Tẩm bột, Chiên áp suất & Giữ nhiệt gà | Lấy gà từ kho lạnh → Tẩm bột & chờ thanh nghỉ bột (*Resting*) → Nồi chiên áp suất (đếm ngược quy đổi `9–11s`, thao tác *"Nhắc đảo gà"*, lọc dầu định kỳ; quá giờ thành `Burnt`) → Tủ giữ nhiệt. | `MVP` |
| `FR-KIT-02` | **`PANTRY`** | Kiểm tra `HDT` & Chế biến Mì Ý / Món phụ | Thực hiện *"Check HDT / Làm sản phẩm đúng tiêu chuẩn"*, lấy nguyên liệu & hoàn thiện các phần ăn thuộc quầy Pantry theo `OrderTicket` *(chờ chốt nghĩa `HDT`)*. | `MVP` *(chờ chốt `HDT`)* |
| `FR-KIT-03` | **`CƠM/BURGER`** | Chế biến & Ráp Cơm / Burger đạt `GS` | Chuẩn bị phần Cơm và lắp ráp Burger đúng định lượng/thành phần, *"Đảm bảo hoàn thành sản phẩm đạt GS"* theo đơn hàng *(chờ chốt nghĩa `GS`)*. | `MVP` |
| `FR-KIT-04` | **`KHOAI`** | Chiên & Chia phần Khoai tây | Vận hành mẻ chiên khoai tây, vớt ráo dầu và chia khẩu phần khoai. | `MVP` |
| `FR-KIT-05` | **`BACK UP`** | Tiếp liệu FIFO, Chuẩn bị cao điểm & Hủy Waste | Cấp nguyên liệu dự phòng (`FIFO`) từ kho lạnh (`< 5°C`)/kho khô cho các trạm bếp; *"Chuẩn bị sản phẩm giờ cao điểm"*; kiểm soát `Holding Time` (`60 phút` quy đổi) ở tủ giữ nhiệt và hủy thành phẩm quá hạn vào thùng `Waste`. | `MVP` |
| `FR-KIT-06` | **`PC`** | Kiểm tra kỹ món & Sản lượng đạt `GS` | Thực hiện *"Check kỹ món / Đạt GS"*: theo dõi lượng tồn tủ giữ nhiệt, đối chiếu tốc độ đơn hàng và kiểm tra món bếp trước khi ra quầy. | `Phase 2` *(hoặc MVP nếu giữ đủ 14 trạm)* |
| `FR-KIT-07` | **`MASCOT`** *(Tùy ngày)* | Hoạt náo Mascot | Vào ngày có tiệc/sự kiện, Crew gán `PANTRY/ MASCOT` mặc đồ Mascot gà đầu bếp lên khu vực khách/tiệc thực hiện mini-game tương tác giữ thanh *Joy*. | `Phase 2` |

### 3.6. Nhóm Chỉ Số `F–S–C`, Sự Kiện & Bộ Phận `MANAGER` (`FR-FSC`, `FR-EVT`, `FR-MGR`)

| Mã | Nhóm | Tên chức năng | Mô tả nghiệp vụ | Giai đoạn |
| :--- | :--- | :--- | :--- | :--- |
| `FR-FSC-01` | Chấm điểm | Hệ thống 3 trụ cột `F – S – C` | Chấm điểm cuối ca/ngày theo 3 thanh:<br>- **F (Food):** Tỷ lệ món đạt chuẩn, không để gà cháy hoặc bán gà quá `Holding Time`.<br>- **S (Speed & Service):** Tốc độ ra món (`SOS`), độ chính xác đơn, chỉ số hài lòng khách.<br>- **C (Cleanliness & Condition):** Vệ sinh sảnh `TRỆT`/`LẦU`, tần suất lọc dầu/vệ sinh bếp & bảo trì thiết bị. | `MVP` |
| `FR-EVT-01` | Sự kiện | Giờ cao điểm & Mưa Sài Gòn | Giờ cao điểm (`11:30–13:00`, `18:00–20:30`) tăng khách tại quán; **Mưa Sài Gòn** làm khách tại chỗ giảm nhưng đơn giao hàng tăng đột biến. | `Phase 2` |
| `FR-EVT-02` | Sự kiện | Tiệc Sinh Nhật (*Kids Party*) | Mở sự kiện tiệc ở `LẦU`: kết hợp `TRANG TRÍ TIỆC`, khay tiệc lớn và `MASCOT` hoạt náo giữ thanh *Joy*. | `Phase 2` |
| `FR-EVT-03` | Sự kiện | Thanh tra `F-S-C` đột xuất | Thanh tra đi kiểm tra từng tầng: tủ hóa chất khóa riêng, tác phong nhân viên, `Holding Time` trong tủ giữ nhiệt và vệ sinh sảnh. | `Phase 2` |
| `FR-MGR-01` | `MANAGER` | Shift Manager đa quyền & Aura | Mở khóa vai trò `MANAGER` có quyền can thiệp cả `COUNTER \| DINING \| KITCHEN`, vòng *Aura* tăng tốc Crew lân cận và xử lý khách khiếu nại. | `Phase 2` |
| `FR-MGR-02` | `MANAGER` | Xếp ca, Báo cáo P&L & Nâng cấp | Mở giao diện quản trị để xếp `Total Hour` cho từng vị trí, bật/tắt `DailyDuty`, theo dõi P&L (`Sales`, `Waste`, `Dailies %`), đặt hàng nguyên liệu và mua nâng cấp máy móc. | `Phase 2` |

---

## 4. Yêu Cầu Phi Chức Năng (Non-Functional Requirements)

| Mã | Nhóm | Yêu cầu cụ thể & Tiêu chí nghiệm thu |
| :--- | :--- | :--- |
| `NFR-WEB-01` | Build WebGL & Custom Domain | Build Unity **WebGL** dùng nén **Brotli (`.br`)**; cấu hình HTTP Header trên máy chủ (`Content-Encoding: br`, MIME `application/wasm`) hoặc bật *Decompression Fallback* trong Player Settings. |
| `NFR-WEB-02` | Dung lượng & Âm thanh Web | Tổng dung lượng tải lần đầu **≤ 35–40 MB**; âm thanh BGM dùng `.ogg`/`.mp3` nén tối ưu; tuyệt đối chỉ phát âm thanh sau cú click đầu tiên của người chơi. |
| `NFR-WEB-03` | Lưu trữ Trình duyệt | Dữ liệu lưu trong `IndexedDB` không bị mất sau khi tải lại trang (`F5`) hoặc mở lại trình duyệt. |
| `NFR-GFX-01` | Hiển thị Pixel Art Sắc nét | Dùng **URP 2D Pixel Perfect Camera** (`PPU = 16` hoặc `32`, `Reference Resolution` 16:9 như `640×360` / `480×270`), mọi Sprite đặt `Filter Mode = Point (no filter)` và `Compression = None`, CSS web gắn `image-rendering: pixelated; image-rendering: crisp-edges;`. |
| `NFR-GFX-02` | Xếp lớp Y-Sort & Bảng màu | Cấu hình `Transparency Sort Mode = Custom Axis (0, 1, 0)`; sử dụng bảng màu 16-bit chuẩn (`#2A1D1B`, `#211314`, `#383539`, `#4A4648`, `#7A322B`, `#C93B2B`, `#8E2220`, `#F2A93B`, `#C97B22`, `#FFF6E5`, `#E6D2B5`, `#F5C45E`, `#47A89A`). |
| `NFR-LOC-01` | Tiếng Việt & Song ngữ | Dùng **TextMeshPro (TMP)** với Font Asset nhúng từ [`prototype/assets/VT323-Regular.ttf`](./prototype/assets/VT323-Regular.ttf) đủ bảng mã tiếng Việt có dấu; hỗ trợ chuyển đổi `Tiếng Việt` / `English`. |
| `NFR-PERF-01` | Hiệu năng trình duyệt | Đạt tối thiểu **60 FPS** trên trình duyệt desktop tầm trung khi chạy đủ 15–17 Crew và khách hàng hoạt động song song ở cả `TRỆT` và `LẦU`. |
| `NFR-EXT-01` | Kiến trúc Mở rộng | Tách biệt `StationCode` (cố định) và `DailyDutyType` (tùy ngày); dữ liệu món ăn/thiết bị lưu bằng `ScriptableObject`; thêm `ManagerAgent` ở Phase 2 không phải sửa code xử lý các trạm Crew MVP. |

---

## 5. Hệ Thống Sơ Đồ Phân Tích & Thiết Kế

### 5.1. Sơ Đồ Luồng Giao Diện Ngoài Ca (Khớp `prototype/index.html`)

```mermaid
flowchart LR
    Boot["WebGL Click Gate"] --> Menu["Main Menu (PLAY / OPTION / CREDITS / QUIT)"]
    Menu -->|PLAY| Dept["Chon Bo Phan (COUNTER / DINING / KITCHEN / MANAGER-Locked)"]
    Dept -->|Chon 1 trong 3 Crew| Station["Chon Vi Tri Dung (StationCode)"]
    Dept -.->|Bam MANAGER| LockedMsg["Canh bao: Dang phat trien"]
    Station -->|BAT DAU CA| Shift["Man choi Da tang (TRET - LAU)"]
    Menu -->|OPTION| Opt["Am thanh / Ngon ngu VT323 / Phu de / Do phan giai / Man hinh"]
    Opt -->|Luu cuc bo| Menu
    Menu -->|CREDITS| Cred["Tab Nguoi phat trien & Chinh sach Parody"]
    Menu -->|QUIT| Quit["Pop-up Xac nhan Thoat (Web Safe)"]
```

### 5.2. Sơ Đồ Use Case Theo 3 Bộ Phận & Nhiệm Vụ Tùy Ngày

```mermaid
flowchart LR
    Customer(["Khach hang"])
    CrewPlayer(["Player / Crew"])
    CrewAI(["AI Crew"])
    Manager(["Phase 2: Manager"])

    subgraph CTR["Bo phan COUNTER"]
        UC_CA["CA 1 & CA 2: Chao khach, Nhan don, Thu tien"]
        UC_SODA["SODA: Chuan bi nuoc uong"]
        UC_TH["TAKE HOME: Check note, Gach don, Dong goi & Giao"]
        UC_CC_CP["CC & CP: Check Zalo, Kiem tra GS & Note bill"]
        UC_PARTY["Tuy ngay: TRANG TRI TIEC"]
    end

    subgraph DIN["Bo phan DINING"]
        UC_TRET["TRET: Ho tro khach & Don tang tret"]
        UC_LAU["LAU: Ho tro khach & Don tang lau"]
        UC_2ND["Tuy ngay: 2NDTC cham soc ban them"]
    end

    subgraph KIT["Bo phan KITCHEN"]
        UC_FRY["FRYMAN: Tam bot, Chien ap suat & Tu giu nhiet"]
        UC_PAN["PANTRY: Check HDT, Mi Y & Mon phu"]
        UC_CB["COM/BURGER: Chuan bi Com & Burger dat GS"]
        UC_KHOAI["KHOAI: Chien & Chia khoai tay"]
        UC_BU["BACK UP: Tiep lieu FIFO & Xu ly Waste"]
        UC_PC["PC: Check ky mon & San luong dat GS"]
        UC_MAS["Tuy ngay: MASCOT hoat nao"]
    end

    subgraph MGR["Phase 2: MANAGER"]
        UC_MGR["Xep ca, Bat nhiem vu ngay & Xem P&L"]
    end

    Customer --> UC_CA
    Customer --> UC_TH
    Customer --> UC_TRET
    Customer --> UC_LAU

    CrewPlayer --> CTR
    CrewPlayer --> DIN
    CrewPlayer --> KIT
    CrewAI --> CTR
    CrewAI --> DIN
    CrewAI --> KIT

    Manager -.-> UC_MGR
    Manager -.-> UC_CC_CP
    Manager -.-> UC_PC
```

### 5.3. Sơ Đồ Kiến Trúc Lớp C# (`StationCode` + `DailyDuty` + `Manager`)

```mermaid
classDiagram
    class Department {
        <<enumeration>>
        Counter
        Dining
        Kitchen
        Management
    }

    class StationCode {
        <<enumeration>>
        CA_1
        CA_2
        TAKE_HOME
        SODA
        CC
        CP
        TRET
        LAU
        PANTRY
        FRYMAN
        BACK_UP
        COM_BURGER
        KHOAI
        PC
    }

    class DailyDutyType {
        <<enumeration>>
        None
        TRANG_TRI_TIEC
        SECOND_TC
        MASCOT
    }

    class IInteractable {
        <<interface>>
        +CanInteract(StaffAgent agent) bool
        +Interact(StaffAgent agent) void
    }

    class StaffAgent {
        +string staffId
        +Department assignedDept
        +StationCode primaryStation
        +DailyDutyType optionalDailyDuty
        +List~Department~ allowedDepts
        +bool isPlayerControlled
        +CanOperate(Department dept, DailyDutyType duty) bool
    }

    class ManagerAgent {
        +float auraRadius
        +AssignShiftRoster(ShiftSchedule schedule) void
        +ToggleDailyDuty(StaffAgent staff, DailyDutyType duty) void
    }

    class StationBase {
        #Department ownerDept
        #StationCode stationCode
        +CanInteract(StaffAgent agent) bool
        +Interact(StaffAgent agent) void
    }

    class ShiftSchedule {
        +int shiftIndex
        +float totalHours
        +float dailySalesTarget
        +float laborPercent
        +List~ShiftSlot~ slots
    }

    class TaskQueueManager {
        +List~TaskItem~ pendingTasks
        +EnqueueTask(Department dept, StationCode station, DailyDutyType duty) void
        +ClaimTask(StaffAgent agent) TaskItem
    }

    StaffAgent <|-- ManagerAgent
    StaffAgent --> Department : belongs_to
    StaffAgent --> StationCode : assigned_station
    StaffAgent --> DailyDutyType : optional_duty
    IInteractable <|.. StationBase
    StationBase --> Department : owner
    StationBase --> StationCode : code
    ShiftSchedule --> StaffAgent : configures
    StaffAgent --> TaskQueueManager : requests_task
```

### 5.4. Sơ Đồ Tuần Tự Luồng Đơn Hàng Chính

```mermaid
sequenceDiagram
    actor KH as Khach hang
    participant CA as COUNTER (CA 1 / CA 2)
    participant SODA as COUNTER (SODA)
    participant TH as COUNTER (TAKE HOME)
    participant KIT as KITCHEN (FRYMAN / PANTRY / COM_BURGER / KHOAI)
    participant BU as KITCHEN (BACK UP / PC)
    participant DIN as DINING (TRET / LAU)

    KH->>CA: Goi mon tai quay (Dine-in hoac Take-home)
    CA->>KIT: Day don xuong KDS & cac tram Bep
    CA->>SODA: Yeu cau chuan bi nuoc uong

    BU-->>KIT: Tiep lieu nguyen lieu FIFO & kiem soat san luong (PC)
    KIT-->>CA: Chuyen thanh pham chin len quay

    alt Khach an tai cho (Dine-in)
        SODA-->>CA: Giao ly nuoc vao khay
        CA->>KH: Tra khay an tai cho
        KH->>DIN: Ngoi an tai TRET hoac LAU
        KH-->>DIN: An xong de lai khay ban
        DIN->>DIN: Crew TRET/LAU thu don & lau ban
    else Khach mang ve (Take-home)
        SODA-->>TH: Chuyen nuoc sang quay Take Home
        KIT-->>TH: Chuyen mon an sang quay Take Home
        TH->>KH: Check note, gach don, dong tui & giao khach
    end
```

### 5.5. Sơ Đồ Trạng Thái (State Machines)

#### 5.5.1. Trạng Thái Lô Sản Phẩm Bếp (`FRYMAN` & `BACK UP` Kiểm Soát Holding Time)
```mermaid
stateDiagram-v2
    [*] --> ColdStock : BACK_UP cap tu kho lanh (FIFO)
    ColdStock --> Prepping : FRYMAN tam bot & cho nghi
    Prepping --> Frying : FRYMAN chien ap suat
    Frying --> Burnt : Qua gio khong vot
    Frying --> HotHolding : Dat tu giu nhiet
    HotHolding --> Delivered : Giao ra CA / TAKE_HOME
    HotHolding --> Waste : Qua han Holding Time
    Burnt --> Waste : Loai bo
    Waste --> [*] : BACK_UP huy & ghi hao hut
    Delivered --> [*]
```

#### 5.5.2. Trạng Thái Bàn Ăn Tại Khu `TRỆT` / `LẦU` (`DINING`)
```mermaid
stateDiagram-v2
    [*] --> CleanEmpty : San sang don khach
    CleanEmpty --> Occupied : Khach ngoi dung bua
    Occupied --> DirtyLocked : Khach roi di de lai khay
    DirtyLocked --> BeingCleaned : Crew TRET hoac LAU thu don
    BeingCleaned --> CleanEmpty : Lau sach & mo ban lai
```

#### 5.5.3. Chu Kỳ Một Ca Làm Việc (`Shift Lifecycle`)
```mermaid
stateDiagram-v2
    [*] --> ShiftSetup : Chon Bo phan & StationCode
    ShiftSetup --> OpeningPrep : Dau ca (Briefing, bat may, kiem FIFO)
    OpeningPrep --> ActiveService : Trong ca (Nhan don, che bien, phuc vu, don ban)
    ActiveService --> ShiftClosing : Het gio ca (Tong ket doanh thu, Waste, F-S-C)
    ShiftClosing --> SavedSummary : Luu IndexedDB / JSON
    SavedSummary --> [*] : Quay lai Menu hoac Sang ngay tiep theo
```

### 5.6. Sơ Đồ Mô Hình Dữ Liệu (ERD — Khớp Bảng Phân Ca & Báo Cáo Ngày)

```mermaid
erDiagram
    SHIFT_SCHEDULE ||--|{ SHIFT_SLOT : has_assignments
    MENU_ITEM ||--o{ ORDER_LINE : contains
    ORDER_TICKET ||--|{ ORDER_LINE : includes
    SHIFT_SCHEDULE ||--o{ ORDER_TICKET : processes

    SHIFT_SCHEDULE {
        int dayNumber PK
        int shiftNumber "1 | 2"
        float totalHours
        int salesTarget
        float laborRatioPercent
    }

    SHIFT_SLOT {
        string slotId PK
        int dayNumber FK
        string department "COUNTER | DINING | KITCHEN"
        string stationCode "CA_1 | TAKE_HOME | FRYMAN | TRET..."
        string dynamicDuty "None | TRANG_TRI_TIEC | 2NDTC | MASCOT"
        float fromHour
        float toHour
        float breakHour
        float totalHour
    }

    MENU_ITEM {
        string itemId PK
        string displayName
        string prepStation "FRYMAN | PANTRY | COM_BURGER | KHOAI | SODA"
        int sellPrice
        int costPrice
        float prepSeconds
    }

    ORDER_TICKET {
        string orderId PK
        string cashierStation "CA_1 | CA_2"
        string fulfillmentType "TRET | LAU | TAKE_HOME"
        string status "Pending | Ready | Completed"
        float createdAt
    }

    ORDER_LINE {
        string orderId FK
        string itemId FK
        int quantity
    }
```

---

## 6. Ma Trận Phạm Vi: MVP vs Phase 2

| Hạng mục | MVP (Tháng 1–3) | Phase 2 (Tháng 4–6) | Hiện trạng |
| :--- | :---: | :---: | :--- |
| **Menu UI (`PLAY`, `OPTION`, `CREDITS`, `QUIT`)** | ✅ | ➖ | Đã có bản tương tác tại [`prototype/index.html`](./prototype/index.html). |
| **3 Bộ phận Crew (`COUNTER`, `DINING`, `KITCHEN`)** | ✅ | ➖ | Chạy đủ luồng nhận đơn, bếp, sảnh. |
| **Bộ phận `MANAGER` & P&L / Xếp ca** | 🔒 *(Khóa)* | ✅ | Đã thiết kế sẵn quyền trong `StaffAgent`/`ManagerAgent`. |
| **14 `StationCode` cố định** | ✅ *(chờ chốt đủ 14 hay rút gọn)* | ➖ | Cần xác nhận danh sách trạm triển khai trước ở MVP. |
| **3 `DailyDuty` (`TRANG TRÍ TIỆC`, `2NDTC`, `MASCOT`)** | ❌ | ✅ | Tách riêng `DailyDutyType` để bật theo sự kiện ngày. |
| **Đa tầng (`TRỆT` – `LẦU` + Cầu thang + Thang nâng)** | ✅ | ✅ *(thêm khu Manager)* | Chạy song song trong cùng 1 Scene. |
| **Crew AI (`NavMeshPlus` + `TaskQueue`)** | ✅ | ✅ *(thêm Aura Manager)* | Khóa việc bằng `isClaimed = true`. |
| **Chỉ số `F – S – C` & Tổng kết ca** | ✅ *(cơ bản)* | ✅ *(thêm Thanh tra Audit)* | Cần chốt công thức/trọng số tính điểm F-S-C. |
| **Sự kiện TP.HCM (Mưa, Shipper, Kids Party, Kiosk)** | ❌ | ✅ | Tập trung triển khai ở Tháng 5. |
| **Build WebGL Brotli + Deploy Custom Domain** | Kiểm thử mỗi tháng | ✅ *(Tối ưu & phát hành)* | Đảm bảo ≤ 35–40 MB, `IndexedDB`, Audio Gate. |

---

## 7. Lộ Trình Thực Thi & Kiểm Thử WebGL (7 Tháng)

```mermaid
flowchart LR
    M0["Thang 0: SRS, Diagrams, Prototype & Wireframe"] --> M1["Thang 1: Unity 2D URP, Git, Font VT323 & IInteractable"]
    M1 --> M2["Thang 2: Counter + Kitchen (Vertical Slice Tang Tret)"]
    M2 --> M3["Thang 3: Da tang, Dining, Crew AI & F-S-C (MVP)"]
    M3 --> M4["Thang 4: Pixel Art (Point/NoComp), Audio & Manager"]
    M4 --> M5["Thang 5: Shipper, Mua Sai Gon, Kids Party & Audit"]
    M5 --> M6["Thang 6: Playtest, Brotli WebGL & Custom Domain"]
```

* **Cổng chuyển giai đoạn Tháng 0 → Tháng 1:**
  1. Hoàn tất cả 2 bản đặc tả `SRS.md` & `SRS.en.md` cùng sơ đồ hệ thống này.
  2. Chốt các điểm mở ở [Mục 8](#8-danh-mục-câu-hỏi-mở-cần-chốt-trước-khi-code-unity).
  3. Hoàn thành Wireframe ô lưới 2 tầng (`TRỆT` – `LẦU`) trên Excalidraw/LDtk/Tiled/Unity Tilemap khớp các `StationCode`.
* **Quy tắc kiểm thử WebGL định kỳ:** Từ cuối Tháng 1 trở đi, cuối mỗi tháng phải chạy `Build & Run (WebGL)` để kiểm tra font tiếng Việt `VT323` trên `TMP`, hiệu năng FPS, `IndexedDB` và luật Autoplay Audio.

---

## 8. Danh Mục Câu Hỏi Mở Cần Chốt Trước Khi Code Unity

Để đảm bảo không tự suy diễn nghiệp vụ trước khi dựng Wireframe chi tiết và lập trình C#, các điểm sau đang chờ xác nhận:

1. **Nghiệp vụ & cơ chế tương tác chi tiết trong game của `CC`, `CP` và giải nghĩa `GS`, `HDT`:**
   * Đã có chú thích lõi trong prototype (`CC`: *Check Zalo / Kiểm soát hoàn thành đơn*; `CP`: *Kiểm tra GS, Số lượng / Note bill*; `PANTRY`: *Check HDT...*; `CƠM/BURGER` & `PC`: *đạt GS*).
   * Cần xác nhận nghĩa đầy đủ của **`GS`** và **`HDT`**, đồng thời chốt thao tác gameplay cụ thể khi người chơi tương tác với trạm `CC` và `CP` trong Unity.
2. **Chốt phạm vi trạm cho bản MVP (Tháng 1–3):**
   * Trong 14 `StationCode` cố định, ở MVP sẽ làm **đủ cả 14 trạm** ngay từ đầu hay **rút gọn về nhóm trạm cốt lõi** trước (rồi bổ sung các trạm còn lại ở Phase 2)?
3. **Layout mặt bằng ô lưới `TRỆT` – `LẦU`:**
   * Cần bản mô tả hoặc phác thảo vị trí tương đối giữa cửa ra vào, cụm `COUNTER` (`CA 1`, `CA 2`, `TAKE HOME`, `SODA`, `CC`, `CP`), cầu thang/thang nâng, bếp (`FRYMAN`, `PANTRY`, `BACK UP`, `CƠM/BURGER`, `KHOAI`, `PC`) và khu bàn `TRỆT` / `LẦU`.
4. **Thực đơn tối giản & Công thức chấm điểm `F – S – C`:**
   * Chốt danh sách 3–4 món ăn cốt lõi cho MVP (đặt tên hư cấu an toàn bản quyền) và quy tắc cộng/trừ điểm cho 3 thanh `F – S – C`.

---

## 9. Nhật Ký Cập Nhật Tài Liệu

| Ngày | Nội dung công việc / Thay đổi đã đồng bộ | Mục bị ảnh hưởng |
| :--- | :--- | :--- |
| `2026-11-28` | Phát hành bộ đặc tả song ngữ đầu tiên (`SRS.md` & `SRS.en.md`) tổng hợp phân tích vận hành, bảng phân ca, luồng UI [`prototype/index.html`](./prototype/index.html), font `VT323`, hệ thống sơ đồ Mermaid, ma trận MVP vs Phase 2 và quy tắc tự động cập nhật tài liệu hàng ngày sau mỗi task. | Toàn bộ mục (`1`–`9`) |
