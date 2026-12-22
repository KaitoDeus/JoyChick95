using System;
using System.Collections.Generic;

namespace JoyChick95
{
    /// <summary>Runtime bilingual VI/EN localization service matching SRS & UI Flow specifications.</summary>
    public static class LocalizationService
    {
        public static string Lang = "vi";

        private static readonly Dictionary<string, (string vi, string en)> Table = new()
        {
            ["play"] = ("CHƠI", "PLAY"),
            ["option"] = ("CÀI ĐẶT", "OPTION"),
            ["credits"] = ("GIỚI THIỆU", "CREDITS"),
            ["quit"] = ("THOÁT", "QUIT"),
            ["back"] = ("<- QUAY LẠI", "<- BACK"),
            ["next"] = ("TIẾP TỤC ->", "NEXT ->"),
            ["start_shift"] = ("BẮT ĐẦU CA ->", "START SHIFT ->"),
            ["enter_shift"] = ("VÀO CA LÀM VIỆC ->", "ENTER SHIFT ->"),
            ["dept_title"] = ("CHỌN BỘ PHẬN", "SELECT DEPARTMENT"),
            ["mgr_locked"] = ("MANAGER — Đang phát triển (Mở khóa khi điểm ca >= 80)", "MANAGER — In Development (Unlocks at shift score >= 80)"),
            ["mgr_unlocked"] = ("MANAGER — ĐÃ MỞ KHÓA (Toàn quyền Counter/Dining/Kitchen + Aura)", "MANAGER — UNLOCKED (All Depts + Work Aura)"),
            ["station_title"] = ("CHỌN VỊ TRÍ ĐỨNG", "SELECT STATION"),
            ["fixed_f1_ctr"] = ("TẦNG TRỆT (Cố định) — Bộ phận COUNTER luôn làm việc ở Trệt.", "GROUND FLOOR (Fixed) — COUNTER always operates on Floor 1."),
            ["fixed_f1_kit"] = ("TẦNG TRỆT — KHU BẾP (Cố định) — Bếp một chiều ở Trệt.", "GROUND FLOOR — KITCHEN (Fixed) — One-way Kitchen on Floor 1."),
            ["dining_f1"] = ("TẦNG TRỆT (Đã chọn) — Phục vụ & dọn bàn Sảnh Trệt.", "GROUND FLOOR (Selected) — Ground Dining support."),
            ["dining_f2"] = ("TẦNG LẦU (Đã chọn) — Phục vụ & dọn bàn Sảnh Lầu.", "UPPER FLOOR (Selected) — Upper Dining support."),
            ["keybinds_btn"] = ("ĐỔI PHÍM ->", "KEY MAPPING ->"),
            ["kb_title"] = ("CẤU HÌNH PHÍM (KEY MAPPING)", "KEY MAPPING"),
            ["kb_hint"] = ("Bấm ô phím rồi nhấn phím mới (Esc để hủy). Trùng phím sẽ tự hoán đổi.", "Click a slot then press a new key (Esc cancels). Collisions auto-swap."),
            ["pause_title"] = ("TẠM DỪNG CA", "SHIFT PAUSED"),
            ["resume"] = ("TIẾP TỤC CA", "RESUME SHIFT"),
            ["return_menu"] = ("QUAY LẠI MENU", "RETURN TO MENU"),
            ["quit_confirm"] = ("Bạn có chắc chắn muốn thoát JoyChick 95 không?", "Are you sure you want to quit JoyChick 95?"),
            ["quit_safe"] = ("Đã ngắt vòng ca an toàn. Bấm để về Menu chính.", "Shift safely stopped. Click below to return to Main Menu."),
        };

        public static string T(string key)
        {
            if (Table.TryGetValue(key, out var pair))
                return Lang == "vi" ? pair.vi : pair.en;
            return key;
        }

        public static string Pick(string vi, string en) => Lang == "vi" ? vi : en;

        public static string StationLabel(StationCode code) => code switch
        {
            StationCode.CA1 => "CA 1",
            StationCode.CA2 => "CA 2",
            StationCode.TakeHome => "TAKE HOME",
            StationCode.Soda => "SODA",
            StationCode.CC => "CC",
            StationCode.CP => "CP",
            StationCode.DiningGround => Pick("TRỆT", "GROUND FLOOR"),
            StationCode.DiningUpper => Pick("LẦU", "UPPER FLOOR"),
            StationCode.Pantry => "PANTRY",
            StationCode.Fryman => "FRYMAN",
            StationCode.BackUp => "BACK UP",
            StationCode.RiceBurger => Pick("CƠM/BURGER", "RICE/BURGER"),
            StationCode.Fries => Pick("KHOAI", "FRIES"),
            StationCode.PC => "PC",
            _ => code.ToString()
        };

        public static string StationNote(StationCode code) => code switch
        {
            StationCode.CA1 or StationCode.CA2 => Pick("Tươi cười chào khách • Nhận đơn KDS", "Greet guests with a smile • Push KDS"),
            StationCode.TakeHome => Pick("Check note / Gạch đơn bằng bút cài áo", "Check notes / Cross off orders"),
            StationCode.Soda => Pick("Múc đá & pha nước tại quầy", "Scoop ice & prep drinks"),
            StationCode.CC => Pick("Điều phối Counter & xác nhận hoàn thành đơn", "Counter coordination & order tracking"),
            StationCode.CP => Pick("Đối chiếu khay GS, Số lượng & Note bill", "Verify tray GS, quantities & bill notes"),
            StationCode.DiningGround => Pick("Hỗ trợ khách, dọn bàn & châm sốt Tầng Trệt", "Ground floor guest care, clear & sauce"),
            StationCode.DiningUpper => Pick("Hỗ trợ khách, dọn bàn & nhận thang tời Tầng Lầu", "Upper floor guest care, clear & dumbwaiter"),
            StationCode.Pantry => Pick("Check HDT • Chuẩn bị Mì Sốt Nắng & món phụ", "Check HDT • Prep Sunny Pasta & sides"),
            StationCode.Fryman => Pick("Tẩm bột, chiên áp suất & nhắc đảo gà", "Breading, pressure fry & toss reminder"),
            StationCode.BackUp => Pick("Xuất FIFO, giữ nhiệt 60p & hủy Waste", "FIFO restock, 60m Holding & discard Waste"),
            StationCode.RiceBurger => Pick("Chia cơm & lắp Burger đạt chuẩn GS", "Portion rice & burger to GS"),
            StationCode.Fries => Pick("Chiên & chia phần Khoai tây", "Fry & portion Golden Fries"),
            StationCode.PC => Pick("Kiểm tra Gold Standard (GS) tại cửa ra món", "Inspect Gold Standard (GS) at pass-through"),
            _ => ""
        };

        public static Department DepartmentOf(StationCode code) => code switch
        {
            StationCode.CA1 or StationCode.CA2 or StationCode.TakeHome or StationCode.Soda or StationCode.CC or StationCode.CP => Department.Counter,
            StationCode.DiningGround or StationCode.DiningUpper => Department.Dining,
            _ => Department.Kitchen
        };

        public static FloorZoneId StartingFloorFor(Department dept, StationCode station)
        {
            if (dept == Department.Counter) return FloorZoneId.Floor1;
            if (dept == Department.Kitchen) return FloorZoneId.Kitchen;
            if (dept == Department.Dining && station == StationCode.DiningUpper) return FloorZoneId.Floor2;
            return FloorZoneId.Floor1;
        }
    }
}
