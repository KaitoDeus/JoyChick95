# JoyChick 95 — Visual & UI Design System (`design.md`)

> Chuẩn thiết kế giao diện, bảng màu, font chữ và nhận diện hình ảnh đã chốt cho dự án **JoyChick 95** (2D Pixel Art Top-Down, Unity 2D URP → WebGL).

---

## 1. Nhận Diện Thương Hiệu & Bản Quyền (Parody An Toàn)
* **Tên hiển thị chính thức:** **`JoyChick 95`**
* **Mascot chính thức:** **Chú gà con đầu bếp** (tròn mũm mĩm, mắt cười híp `^ ^`, má hồng, mỏ cam nhỏ, mào đỏ ló dưới nón đầu bếp trắng) nằm trong huy hiệu tròn viền nâu đậm – vàng mật ong.
* **Logo Bảng hiệu chuẩn:** Khung bảng hiệu nền nâu cà phê (`#2A1D1B`) viền vàng mật ong (`#F2A93B`), chữ **`JoyChick`** màu kem bơ (`#FFF6E5`) đổ bóng vàng ấm, kết hợp tem biển số nhà đỏ gạch (`#C93B2B`) ghi **`95`** bên phải.
* **Background Menu chuẩn (`prototype/assets/menu_main.jpg`):**
  * Mặt tiền tòa nhà góc phố nhiều tầng chiều tà (mái ngói chữ A nhiều lớp, tường xám than, băng tôn sóng đỏ gạch, cửa kính hắt đèn vàng ấm, biển neon `OPEN` xanh ngọc, cây xanh góc phải, vỉa hè lát gạch).
  * Bảng quảng cáo tầng trên bên trái chỉ minh họa **xô gà rán không chữ** (không lộ tên thương hiệu gốc, không đám đông phía trước).

---

## 2. Bảng Màu Chính Thức (Color Palette — Quy tắc `60 – 30 – 10`)

### 2.1. Màu Kiến Trúc, Nền & UI Cốt Lõi
| Nhóm vai trò | Tên màu | Mã Hex | Tỷ lệ / Cách dùng |
| :--- | :--- | :---: | :--- |
| **Nền sâu / Khung bảng UI** | Nâu cà phê tối (Espresso) | `#2A1D1B` | Nền modal, khung bảng hiệu, vùng tối nền |
| **Nền thẻ con / Khối phụ** | Nâu gỗ rang / Ô con | `#221615` / `#3B2622` | Nhóm thiết lập (`Option`), nền thẻ bộ phận |
| **Tường kiến trúc quán** | Xám than / Xám đá | `#383539` / `#4A4648` | Tường ngoài `TRỆT` – `LẦU` (60% dịu mắt) |
| **Bầu trời chiều tà** | Xám tím hoàng hôn | `#2B2632` → `#3E3540` | Nền trời phía sau mái quán |
| **Màu quán biến tấu (Chính)** | Đỏ gạch ấm / Đỏ sẫm | `#C93B2B` / `#8E2220` | Biển số `95`, tôn sóng mặt tiền, tiêu đề popup `QUIT`, viền `COUNTER` |
| **Mái ngói** | Nâu đỏ ngói | `#7A322B` | Mái ngói tầng trên |
| **Điểm nhấn hành động** | Vàng mật ong / Vàng sẫm | `#F2A93B` / `#C97B22` | Nút chính (`PLAY`, `SAVE`, `BẮT ĐẦU CA`), viền khung bảng, thẻ được chọn |
| **Ánh sáng cửa kính** | Vàng đèn ấm | `#F5C45E` | Hắt sáng từ cửa sổ quán |
| **Chữ sáng & Vùng highlight** | Kem bơ ấm / Kem dịu | `#FFF6E5` / `#E6D2B5` | Chữ chính, chữ phụ mô tả *(không dùng `#FFFFFF`)* |
| **Màu nhấn cân bằng (10%)** | Xanh ngọc dịu (Mint) | `#47A89A` | Biển `OPEN`, nút bật (`BẬT/ON`), nút chuyển ngôn ngữ, viền `KITCHEN` |
| **Viền Pixel đậm nhất** | Nâu tím than (Ink) | `#211314` | Viền ngoài sprite, khung UI, bóng đổ chữ *(không dùng `#000000`)* |

### 2.2. Mã Màu Phân Biệt 3 Bộ Phận + Slot Mở Rộng (`MANAGER`)
| Bộ phận | Màu nhấn viền / Nhãn | Ghi chú áp dụng cho UI & Wireframe Map |
| :--- | :---: | :--- |
| **`COUNTER`** | `#C93B2B` *(Đỏ gạch)* + `#F2A93B` | Khu quầy đón khách, thu ngân, nước & đóng gói |
| **`DINING`** | `#F2A93B` *(Vàng mật ong)* | Khu bàn ăn sảnh `TRỆT` & `LẦU` |
| **`KITCHEN`** | `#47A89A` *(Xanh ngọc)* | Khu bếp một chiều (tương phản với món gà vàng) |
| **`MANAGER`** *(Đang phát triển)* | `#262123` / `#6A5E60` *(Xám khóa)* | Trạng thái khóa trên UI chọn bộ phận; chừa sẵn slot trên map |

---

## 3. Hệ Thống Font Chữ (`VT323`)
* **Font chính thức:** **`VT323`** (`prototype/assets/VT323-Regular.ttf`, giấy phép **SIL OFL**, hỗ trợ đầy đủ tập ký tự **`vietnamese`**).
* **Fallback CSS:** `'VT323', 'Courier New', monospace`.
* **Quy tắc hiển thị bắt buộc:**
  1. **Không ép in đậm (`font-weight: 400`):** `VT323` chỉ có nét Regular; ép đậm giả làm nhòe nét pixel và dính dấu tiếng Việt.
  2. **Ngưỡng cỡ chữ dễ đọc trên Web / 960×540:**
     * Tiêu đề Modal (`.panel-title`): `26px` (`line-height: 1`)
     * Tên Bộ phận / Vị trí đứng: `21px–24px`
     * Nút bấm (`.px-btn`) & Pop-up body: `20px–22px`
     * Nội dung / Mô tả / Chú thích / Thanh nhảy nhanh: `16px–19px` (tối thiểu `16px`)
  3. **Trong Unity (`NFR-LOC-01`):** Tạo *TextMeshPro Font Asset* trực tiếp từ `VT323-Regular.ttf` kèm đầy đủ bảng mã Unicode tiếng Việt.

---

## 4. Quy Chuẩn Component UI Pixel Art
* **Khung Modal (`.px-panel`):** Nền `#2A1D1B`, viền ngoài `4px solid #211314`, viền trong `inset 0 0 0 3px #F2A93B`. Riêng popup có thanh tiêu đề màu (`QUIT`) phải đặt `padding: 3px` để viền vàng bao trọn 4 cạnh.
* **Nút bấm (`.px-btn`):** Viền `3px solid #211314`, bóng khối đáy `3px` (`#C97B22` cho vàng, `#2D1D1A` cho nâu, `#571211` cho đỏ, `#2D756B` cho xanh ngọc), lún `translateY(2px)` khi nhấn.
* **Thẻ lựa chọn (`.dept-card`):** Nền `#3B2622`, viền `3px` theo màu bộ phận; khi được chọn chuyển nền `#4F312A` + viền sáng `#F2A93B`.
* **Thẻ bị khóa (`.mgr-locked`):** Nền `#262123`, viền nét đứt `#6A5E60`, icon ổ khóa 🔒, rung nhẹ (`shake`) + thông báo phụ đề khi bấm vào.
