using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    public class BreakerPanelStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.KitchenPowerOn = !gm.KitchenPowerOn;
            AudioManager.Instance?.PlaySfx(gm.KitchenPowerOn ? "sfx_bell" : "sfx_alarm");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    $"BREAKER PANEL (Pull <->): Điện bếp đã {(gm.KitchenPowerOn ? "BẬT" : "TẮT")}!",
                    $"BREAKER PANEL (Pull <->): Power switched {(gm.KitchenPowerOn ? "ON" : "OFF")}!"));
        }
    }

    public class StaffRoomStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            agent.uniformEquipped = true;
            GameManager.Instance?.AddScores(0, 0, 2);
            AudioManager.Instance?.PlaySfx("sfx_success");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    "STAFF ROOM (3 Lockers): Đã cất điện thoại & mặc đúng đồng phục (+2 C)!",
                    "STAFF ROOM (3 Lockers): Personal items stowed & uniform verified (+2 C)!"));
        }
    }

    public class FreezerFIFOStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            agent.heldItem = HeldItemType.RawChickenFIFO;
            AudioManager.Instance?.PlaySfx("sfx_blip");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    $"{stationTitle}: Đã lấy lô gà FIFO (<5°C)!",
                    $"{stationTitle}: Pulled oldest FIFO chicken crate (<5°C)!"));
        }
    }

    /// <summary>Pressure Fryer & Breading FSM (Empty -> Breaded -> Frying 9.5s -> TossPrompt -> Ready -> Burnt).</summary>
    public class PressureFryerStation : StationBase
    {
        public FryerState State { get; private set; } = FryerState.Empty;
        public float Timer { get; private set; }
        public bool TossedOnCue { get; private set; }
        public int BatchesSinceOilFilter { get; private set; }

        public HoldingCabinetStation linkedHolding;

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsShiftRunning || gm.IsPaused || !gm.KitchenPowerOn) return;

            float speed = gm.FryerSpeedUpgraded ? 1.25f : 1f;
            float dt = Time.deltaTime * speed;

            if (State == FryerState.Frying)
            {
                Timer -= dt;
                if (Timer <= 5.0f && !TossedOnCue)
                {
                    State = FryerState.TossPrompt;
                    AudioManager.Instance?.PlaySfx("sfx_bell");
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("FRYER: Nhắc đảo gà! Bấm E tại FRYER!", "FRYER: Toss chicken cue! Press Interact!"));
                }
            }
            else if (State == FryerState.TossPrompt)
            {
                Timer -= dt;
                if (Timer <= 0f) BecomeReady();
            }
            else if (State == FryerState.Ready)
            {
                Timer -= dt;
                if (Timer <= 0f)
                {
                    State = FryerState.Burnt;
                    AudioManager.Instance?.PlaySfx("sfx_alarm");
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("CHÁY GÀ (BURNT)! Bỏ Waste ngay!", "FRYER BURNT! Discard to Waste!"));
                }
            }
        }

        private void BecomeReady()
        {
            State = FryerState.Ready;
            Timer = 8.0f;
            AudioManager.Instance?.PlaySfx("sfx_bell");
        }

        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm != null && !gm.KitchenPowerOn)
            {
                AudioManager.Instance?.PlaySfx("sfx_alarm");
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("Mất điện! Bật BREAKER PANEL trước khi chiên!", "Power OFF! Flip BREAKER PANEL first!"));
                return;
            }

            if (State == FryerState.Empty || State == FryerState.Breaded)
            {
                State = FryerState.Frying;
                Timer = 9.5f;
                TossedOnCue = false;
                agent.heldItem = HeldItemType.None;
                AudioManager.Instance?.PlaySfx("sfx_sizzle");
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("FRYER: Đang chiên áp suất (9.5s) — chú ý đảo gà!", "FRYER: Pressure frying (9.5s) — watch toss cue!"));
            }
            else if (State == FryerState.TossPrompt || (State == FryerState.Frying && Timer <= 5.5f && !TossedOnCue))
            {
                TossedOnCue = true;
                State = FryerState.Frying;
                GameManager.Instance?.AddScores(2, 0, 0);
                AudioManager.Instance?.PlaySfx("sfx_blip");
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("FRYER: Đã đảo gà đúng nhịp (+2 F)!", "FRYER: Tossed chicken on cue (+2 F)!"));
            }
            else if (State == FryerState.Ready)
            {
                State = FryerState.Empty;
                BatchesSinceOilFilter++;
                if (linkedHolding != null) linkedHolding.AddBatch(3);
                GameManager.Instance?.AddScores(TossedOnCue ? 2 : 0, 0, BatchesSinceOilFilter > 4 ? -1 : 0);
                AudioManager.Instance?.PlaySfx("sfx_success");
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("FRYER -> BACK UP: Đã vớt 3 phần Gà Giòn 95 vào Tủ Giữ Nhiệt!", "FRYER -> BACK UP: Moved 3 Crispy 95 batches to Holding!"));
            }
            else if (State == FryerState.Burnt)
            {
                State = FryerState.Empty;
                GameManager.Instance?.RecordWaste(4);
                AudioManager.Instance?.PlaySfx("sfx_alarm");
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("Đã bỏ mẻ gà cháy vào Waste (-4 F).", "Discarded burnt batch to Waste (-4 F)."));
            }
        }
    }

    /// <summary>Hot-Holding Cabinet tracking 60s scaled Holding Time -> EXPIRED_WASTE (BR-04).</summary>
    public class HoldingCabinetStation : StationBase
    {
        public int portionCount = 4;
        public float holdingTimer = 60f;
        public bool IsExpired => portionCount > 0 && holdingTimer <= 0f;

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsShiftRunning || gm.IsPaused) return;
            if (portionCount > 0 && holdingTimer > 0f)
            {
                holdingTimer = Mathf.Max(0f, holdingTimer - Time.deltaTime);
            }
        }

        public void AddBatch(int qty)
        {
            portionCount += qty;
            holdingTimer = 60f;
        }

        public bool TryConsumePortion()
        {
            if (portionCount <= 0 || IsExpired) return false;
            portionCount--;
            return true;
        }

        public override void Interact(StaffAgent agent)
        {
            if (IsExpired)
            {
                portionCount = 0;
                GameManager.Instance?.RecordWaste(1); // Safe discard saves major F penalty
                AudioManager.Instance?.PlaySfx("sfx_blip");
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick(
                        "BACK UP: Đã hủy gà hết hạn 60p vào Waste (bảo vệ chuẩn F)!",
                        "BACK UP: Discarded expired holding batch to Waste!"));
                return;
            }

            if (portionCount > 0)
            {
                agent.heldItem = HeldItemType.CookedChicken;
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick(
                        $"Tủ giữ nhiệt: Còn {portionCount} phần ({Mathf.CeilToInt(holdingTimer)}s Holding).",
                        $"Holding Cabinet: {portionCount} portions ({Mathf.CeilToInt(holdingTimer)}s left)."));
            }
        }
    }

    /// <summary>PANTRY (HDT SOP), RICE/BURGER, and FRIES prep stations producing OrderTicket dishes.</summary>
    public class PantryPrepStation : StationBase
    {
        public MenuItemType producedDish = MenuItemType.SunnyPasta;
        public bool checksHDT = false;

        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm != null && !gm.KitchenPowerOn)
            {
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("Mất điện! Bật BREAKER PANEL trước!", "Power OFF!"));
                return;
            }

            var t = gm?.KDS.FindFirstNeedingKitchenPrep();
            if (t != null)
            {
                t.dishPrepped = true;
                AudioManager.Instance?.PlaySfx("sfx_sizzle");
                if (agent.isPlayerControlled)
                {
                    string extra = checksHDT ? " (Đã check HDT)" : "";
                    InGameHUD.ShowToastStatic(LocalizationService.Pick(
                        $"{stationTitle}{extra}: Đã làm xong đơn #{t.ticketId} -> chuyển PC!",
                        $"{stationTitle}: Prepped ticket #{t.ticketId} -> move to PC!"));
                }
            }
            else
            {
                agent.heldItem = HeldItemType.SunnyPasta;
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick($"{stationTitle}: Đã chuẩn bị sẵn phần dự phòng.", $"{stationTitle}: Ready prep batch."));
            }
        }
    }

    /// <summary>PC PASS-THROUGH running Gold Standard (GS) QC before sending tray to Counter CP.</summary>
    public class PassThroughPCStation : StationBase
    {
        public HoldingCabinetStation holdingCabinet;

        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var t = gm.KDS.FindFirstNeedingGSCheck() ?? gm.KDS.FindFirstNeedingKitchenPrep();
            if (t == null)
            {
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("PC PASS-THROUGH: Chưa có đơn KDS đang chờ kiểm tra GS.", "PC PASS-THROUGH: No KDS ticket waiting for GS."));
                return;
            }

            if (holdingCabinet != null && holdingCabinet.IsExpired)
            {
                gm.AddScores(-3, 0, 0);
                AudioManager.Instance?.PlaySfx("sfx_alarm");
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("CẢNH BÁO GS: Gà giữ nhiệt quá 60p! Hủy tại BACK UP trước!", "GS ALERT: Holding batch expired! Discard first!"));
                return;
            }

            if (t.dishType == MenuItemType.Crispy95 && !t.dishPrepped)
            {
                if (holdingCabinet == null || !holdingCabinet.TryConsumePortion())
                {
                    if (agent.isPlayerControlled)
                        InGameHUD.ShowToastStatic(LocalizationService.Pick("Thiếu Gà Giòn 95 nóng trong Tủ Giữ Nhiệt!", "Out of hot Crispy 95 in Holding Cabinet!"));
                    return;
                }
                t.dishPrepped = true;
            }

            t.gsVerified = true;
            gm.AddScores(1, 1, 0);
            AudioManager.Instance?.PlaySfx("sfx_bell");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    $"PC PASS-THROUGH: Đạt chuẩn GS! Chuyển đơn #{t.ticketId} ra CP ngoài quầy.",
                    $"PC PASS-THROUGH: Gold Standard (GS) Passed -> Sent #{t.ticketId} to CP!"));
        }
    }

    public class DryStorageRackStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            agent.heldItem = HeldItemType.DrySuppliesFIFO;
            AudioManager.Instance?.PlaySfx("sfx_blip");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick("KHO KHÔ: Đã xuất bao bì & hộp theo FIFO!", "DRY STORAGE: Pulled dry packaging via FIFO!"));
        }
    }

    public class PartyRoomController : StationBase
    {
        public bool uShapeLayout = false;
        public readonly List<GameObject> standardTables = new();
        public readonly List<GameObject> uShapeTables = new();

        public void SetLayoutMode(bool isUShape)
        {
            uShapeLayout = isUShape;
            foreach (var g in standardTables) if (g != null) g.SetActive(!uShapeLayout);
            foreach (var g in uShapeTables) if (g != null) g.SetActive(uShapeLayout);
        }

        public override void Interact(StaffAgent agent)
        {
            SetLayoutMode(!uShapeLayout);
            AudioManager.Instance?.PlaySfx("sfx_party");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    uShapeLayout ? "PARTY ROOM: Bố cục >=10 khách Chữ U (13 bàn + 15 ghế)" : "PARTY ROOM: Bố cục <10 khách Chuẩn (5 cụm)",
                    uShapeLayout ? "PARTY ROOM: >=10 U-Shape Banquet (13 tables + 15 stools)" : "PARTY ROOM: <10 Standard Layout"));
        }
    }
}
