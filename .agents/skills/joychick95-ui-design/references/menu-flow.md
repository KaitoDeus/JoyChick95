# JoyChick 95 — Đặc Tả Luồng Màn Hình Menu (`menu-flow.md`)

Tài liệu chi tiết luồng tương tác 5 màn hình đầu game đã hiện thực hóa tại `prototype/index.html`.

---

## 1. Màn Hình Chính (`MAIN MENU`)
* **Ảnh nền chuẩn:** `prototype/assets/menu_main.jpg`
* **4 nút xếp dọc chính giữa:**
  * **Tiếng Việt (`vi`):** `CHƠI`, `CÀI ĐẶT`, `GIỚI THIỆU`, `THOÁT`
  * **Tiếng Anh (`en`):** `PLAY`, `OPTION`, `CREDITS`, `QUIT`
* **Tooltip khi rê chuột:** Giải thích ngắn chức năng từng nút theo ngôn ngữ đang chọn.
* **Lưu ý WebGL:** Nút `QUIT` trên PC đóng ứng dụng; trên WebGL đưa về màn hình nghỉ hoặc hiển thị thông báo thay cho đóng tab trình duyệt.

---

## 2. Luồng `PLAY` / `CHỌN BỘ PHẬN` (2 Bước Chọn Trước Khi Vào Ca)

### Bước 1: Chọn Bộ Phận (`SELECT DEPARTMENT`)
* **3 thẻ mở khóa (xếp 3 cột ngang):**
  1. **`COUNTER`** *(Nhãn `MỞ` / `OPEN`)* — Quầy đơn, nước & đóng gói (`CA 1, CA 2, TAKE HOME, SODA, CC, CP`)
  2. **`DINING`** *(Nhãn `MỞ` / `OPEN`)* — Phục vụ & vệ sinh sảnh ăn (`TRỆT, LẦU (dọn khay, bàn ăn)`)
  3. **`KITCHEN`** *(Nhãn `MỞ` / `OPEN`)* — Bếp chiên & chế biến món (`FRYMAN, PANTRY, BACK UP, CƠM/BURGER, KHOAI, PC` | EN: `... RICE/BURGER, FRIES, PC`)
  *(Không hiển thị dòng "Vị trí: ..." trên 3 thẻ bộ phận).*
* **Slot bị khóa phía dưới:**
  * **`MANAGER`** *(Nhãn `ĐÃ KHÓA` / `LOCKED`)* — chỉ hiển thị text **`Đang phát triển`** *(EN: `In Development`)*, không thêm ghi chú Phase 2 hay mở khóa sau.
* **Nút tiếp theo:** **`TIẾP TỤC →`** (`NEXT →`).

### Bước 2: Chọn Vị Trí Đứng (`SELECT STATION`)
* **`COUNTER` (Lưới 3×2 — 6 vị trí):**
  * `CA 1` / `CA 2`: *Tươi cười chào khách* (`Greet customers with a smile`)
  * `TAKE HOME`: *Check lại note / Gạch đơn / Đảm bảo đầy đủ món* (`Check notes / Cross off orders / Ensure all items`)
  * `SODA`: *Chuẩn bị đồ uống tại quầy* (`Prepare drinks at counter`)
  * `CC`: *Check Zalo / Kiểm soát hoàn thành đơn* (`Check Zalo / Monitor order completion`)
  * `CP`: *Kiểm tra GS, Số lượng / Note bill* (`Check GS, Quantity / Bill notes`)
* **`KITCHEN` (Lưới 3×2 — 6 vị trí):**
  * `PANTRY`: *Check HDT / Làm sản phẩm đúng tiêu chuẩn* (`Check HDT / Prepare items to standard`)
  * `FRYMAN`: *Nhắc đảo gà* (`Remind to toss chicken`)
  * `BACK UP`: *Chuẩn bị sản phẩm giờ cao điểm* (`Prepare products for peak hours`)
  * `CƠM/BURGER` *(EN: `RICE/BURGER`)*: *Đảm bảo hoàn thành sản phẩm đạt GS* (`Ensure finished items meet GS`)
  * `KHOAI` *(EN: `FRIES`)*: *Chiên & chia phần khoai tây* (`Fry & portion French fries`)
  * `PC`: *Check kỹ món / Đạt GS* (`Check items thoroughly / Meet GS`)
* **`DINING` (Lưới 2 cột — 2 lựa chọn):**
  * `HỖ TRỢ KHÁCH TRỆT` *(EN: `SUPPORT GROUND FLOOR`)*: *Hỗ trợ khách & dọn sảnh Tầng Trệt*
  * `HỖ TRỢ KHÁCH LẦU` *(EN: `SUPPORT UPPER FLOOR`)*: *Hỗ trợ khách & dọn sảnh Tầng Lầu*
* **Nút hoàn tất:** **`BẮT ĐẦU CA →`** (`START SHIFT →`) chuyển sang màn xem trước ca (`TRỆT` – `LẦU`), chờ nối vào scene bản đồ game.

---

## 3. Luồng `OPTION` / `CÀI ĐẶT`
* **Âm thanh:** Thanh trượt `Âm lượng tổng` (`Master`), `Nhạc nền` (`BGM`), `Hiệu ứng âm thanh` (`SFX`) — tuân thủ quy tắc *Autoplay Audio* trình duyệt (chỉ phát sau tương tác đầu tiên).
* **Ngôn ngữ:** Chuyển đổi trực tiếp **`Tiếng Việt` ↔ `English`** (dịch toàn bộ màn hình, kể cả 4 nút Menu chính và thanh nhảy nhanh).
* **Phụ đề (`Subtitle`):** Nút bật/tắt (`BẬT` / `TẮT` | `ON` / `OFF`).
* **Độ phân giải (16:9):** `1280 × 720`, `1600 × 900`, `1920 × 1080`.
* **Chế độ màn hình:**
  * `VI`: `Cửa sổ` / `Không viền` / `Toàn màn hình`
  * `EN`: `Windowed` / `Borderless` / `Fullscreen`
* **Nút chân trang:** `MẶC ĐỊNH` (`DEFAULT`) & `LƯU & QUAY LẠI` (`SAVE & BACK`) — lưu cấu hình vào `localStorage` (Prototype) / `IndexedDB` (Unity WebGL).

---

## 4. Luồng `CREDITS` / `GIỚI THIỆU`
* **Tab 1 — `NGƯỜI PHÁT TRIỂN` (`DEVELOPER`):** Chỉ hiển thị gọn 2 dòng:
  * **Tên game / Game Title:** `JoyChick 95`
  * **Tác giả / Author:** `KaitoDeus`
* **Tab 2 — `CHÍNH SÁCH & BẢN QUYỀN` (`POLICIES & TERMS`):**
  1. Tuyên bố Parody độc lập (không đại diện/liên kết thương hiệu F&B thực tế).
  2. Chính sách quyền riêng tư (lưu cục bộ trên trình duyệt `IndexedDB` / `LocalStorage`).
  3. Điều khoản sử dụng tài nguyên.

---

## 5. Luồng `QUIT` / `THOÁT`
* **Tiêu đề thanh đỏ:** `XÁC NHẬN THOÁT TRÒ CHƠI` (`QUIT GAME?`)
* **Câu hỏi:** `"Bạn có chắc chắn muốn thoát khỏi trò chơi không?"` (`"Are you sure you want to quit the game?"`)
* **2 nút (không kèm chữ trong ngoặc `()`):** **`KHÔNG`** (`NO`) và **`CÓ`** (`YES`).
