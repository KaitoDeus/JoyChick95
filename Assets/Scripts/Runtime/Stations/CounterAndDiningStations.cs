using UnityEngine;

namespace JoyChick95
{
    public class CashierStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;

            var guest = gm.PopNextQueuedCustomer();
            if (guest == null)
            {
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("Quầy chưa có khách xếp hàng.", "No customer waiting at register."));
                return;
            }

            var dish = guest.desiredDish != null ? guest.desiredDish : gm.GetRandomMenuItem();
            var ticket = gm.KDS.CreateTicket(guest, dish.itemType, guest.isTakeHome, guest.preferredFloor, dish.priceVnd);
            guest.OnOrderPlaced(ticket);
            AudioManager.Instance?.PlaySfx("sfx_cash");

            if (agent.isPlayerControlled)
            {
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    $"{stationTitle}: Nhận đơn #{ticket.ticketId} ({dish.displayNameVi}) -> KDS!",
                    $"{stationTitle}: Ticket #{ticket.ticketId} ({dish.displayNameEn}) -> KDS!"));
            }
            gm.EnqueueProductionTasksForTicket(ticket);
        }
    }

    public class SodaStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var ticket = gm.KDS.FindFirstNeedingDrink();
            if (ticket == null)
            {
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("Không có đơn đang chờ nước tại SODA.", "No active ticket needing SODA."));
                return;
            }

            ticket.drinkPrepped = true;
            AudioManager.Instance?.PlaySfx("sfx_blip");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick($"SODA: Đã múc đá & pha nước đơn #{ticket.ticketId}!", $"SODA: Prepped beverage for #{ticket.ticketId}!"));
        }
    }

    public class CounterCoordinationStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            gm.AddScores(0, 2, 0);
            AudioManager.Instance?.PlaySfx("sfx_bell");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    $"CC (Điều phối Counter): Đã rà soát {gm.KDS.ActiveTickets.Count} đơn chờ (+2 S)!",
                    $"CC Coordination: Verified {gm.KDS.ActiveTickets.Count} active Counter orders (+2 S)!"));
        }
    }

    public class CounterVerifyCPStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var ticket = gm.KDS.FindFirstNeedingCPOrHandoff();
            if (ticket == null)
            {
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick("CP: Chưa có khay từ bếp PC Pass-Through.", "CP: No tray ready from Kitchen PC yet."));
                return;
            }

            ticket.cpChecked = true;
            if (!ticket.drinkPrepped) ticket.drinkPrepped = true; // fallback if SODA busy

            if (ticket.isTakeHome)
            {
                gm.TryCompleteAndHandoffTicket(ticket);
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick($"CP -> TAKE HOME: Đã check GS & giao đơn #{ticket.ticketId} (+{ticket.priceVnd:N0}đ)!", $"CP -> TAKE HOME: Handed off #{ticket.ticketId}!"));
                return;
            }

            // Dine-in guest
            var openTable = gm.FindOpenTable(ticket.targetFloor) ?? gm.FindOpenTable(FloorZoneId.Floor1);
            if (ticket.targetFloor == FloorZoneId.Floor2 && gm.Dumbwaiter != null && !ticket.transferredUpstairs)
            {
                gm.EnqueueDumbwaiterTransfer(ticket);
            }
            gm.TryCompleteAndHandoffTicket(ticket, openTable);
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick($"CP (Dine-In): Đã đối chiếu bill & giao khay #{ticket.ticketId}!", $"CP (Dine-In): Verified bill & served #{ticket.ticketId}!"));
        }
    }

    public class TakeHomeStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            foreach (var t in gm.KDS.ActiveTickets)
            {
                if (t.isTakeHome && t.gsVerified)
                {
                    t.cpChecked = true;
                    t.drinkPrepped = true;
                    gm.TryCompleteAndHandoffTicket(t);
                    if (agent.isPlayerControlled)
                        InGameHUD.ShowToastStatic(LocalizationService.Pick(
                            $"TAKE HOME: Đã gạch đơn bằng bút cài áo & giao túi #{t.ticketId}!",
                            $"TAKE HOME: Crossed off note & handed off bag #{t.ticketId}!"));
                    return;
                }
            }
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick("TAKE HOME: Chưa có đơn mang về sẵn sàng.", "TAKE HOME: No take-away bag ready."));
        }
    }

    public class DiningTableStation : StationBase
    {
        public TableState State { get; private set; } = TableState.Ready;
        public int seatCapacity = 4;

        public void SetState(TableState next)
        {
            State = next;
            if (next == TableState.Dirty)
            {
                TaskQueueManager.Instance?.EnqueueTask(
                    StoreTaskType.ClearDirtyTable,
                    Department.Dining,
                    floorZone == FloorZoneId.Floor2 ? StationCode.DiningUpper : StationCode.DiningGround,
                    floorZone,
                    InteractPoint,
                    this,
                    priority: 3.5f);
            }
        }

        public override void Interact(StaffAgent agent)
        {
            if (State != TableState.Dirty)
            {
                if (agent.isPlayerControlled)
                    InGameHUD.ShowToastStatic(LocalizationService.Pick($"Bàn trạng thái: {State}", $"Table status: {State}"));
                return;
            }

            SetState(TableState.Ready);
            GameManager.Instance?.AddScores(0, 0, 4);
            AudioManager.Instance?.PlaySfx("sfx_success");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    "DINING: Thu khay & lau sạch bằng đai 3 túi (APS + 2 khăn) (+4 C)!",
                    "DINING: Bussed tray & sanitized with 3-pouch belt (+4 C)!"));
        }
    }

    public class FillSauceStation : StationBase
    {
        public float sauceLevel = 100f;

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsShiftRunning && !GameManager.Instance.IsPaused)
            {
                sauceLevel = Mathf.Max(0f, sauceLevel - Time.deltaTime * 0.45f);
            }
        }

        public override void Interact(StaffAgent agent)
        {
            sauceLevel = 100f;
            GameManager.Instance?.AddScores(0, 2, 0);
            AudioManager.Instance?.PlaySfx("sfx_blip");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick("FILL SAUCE: Đã châm đầy tương cà/tương ớt (100%)!", "FILL SAUCE: Condiments refilled (100%)!"));
        }
    }

    public class DumbwaiterStation : StationBase
    {
        public bool isUpperLanding;
        private OrderTicket _inTransit;
        private float _transitRemaining;

        public void StartTransfer(OrderTicket ticket)
        {
            _inTransit = ticket;
            _transitRemaining = 2.0f; // FR-SYS-03 ~2s transfer
        }

        private void Update()
        {
            if (_inTransit == null) return;
            _transitRemaining -= Time.deltaTime;
            if (_transitRemaining <= 0f)
            {
                _inTransit.transferredUpstairs = true;
                AudioManager.Instance?.PlaySfx("sfx_bell");
                _inTransit = null;
            }
        }

        public override void Interact(StaffAgent agent)
        {
            AudioManager.Instance?.PlaySfx("sfx_bell");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    "DUMBWAITER: Thang nâng chuyển khay Trệt <-> Lầu (~2s).",
                    "DUMBWAITER: Floor 1 <-> Floor 2 lift (~2s)."));
        }
    }

    public class WashSinkStation : StationBase
    {
        public override void Interact(StaffAgent agent)
        {
            GameManager.Instance?.AddScores(0, 0, 2);
            AudioManager.Instance?.PlaySfx("sfx_blip");
            if (agent.isPlayerControlled)
                InGameHUD.ShowToastStatic(LocalizationService.Pick(
                    $"{stationTitle}: Rửa & khử trùng đúng chuẩn 3 ngăn (+2 C)!",
                    $"{stationTitle}: Sanitized cleanly (+2 C)!"));
        }
    }
}
