using System;
using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    /// <summary>
    /// Central runtime director coordinating the 4-minute shift clock, 3 events (Peak Rush,
    /// Saigon Rain, Surprise Audit), F-S-C scoring, KDS orders, AI Crew dispatch, and Manager unlocks.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public static bool HasDryStorageKey = true;

        public const float TotalShiftDuration = 240f; // 4 minutes real-time
        public const float PrepPhaseDuration = 20f;

        public GameSaveData SaveData { get; private set; }
        public KeybindManager Keybinds { get; } = new();
        public OrderKDS KDS { get; } = new();

        public ShiftPhase CurrentPhase { get; private set; } = ShiftPhase.NotStarted;
        public StoreEventType ActiveEvent { get; private set; } = StoreEventType.None;
        public float ShiftElapsed { get; private set; }
        public bool IsPaused { get; set; }
        public bool IsShiftRunning => CurrentPhase == ShiftPhase.OpeningPrep || CurrentPhase == ShiftPhase.ActiveService;

        public bool KitchenPowerOn { get; set; } = true;
        public bool FryerSpeedUpgraded => SaveData != null && SaveData.fryerSpeedUpgrade;
        public bool CrewShoesUpgraded => SaveData != null && SaveData.crewShoesUpgrade;

        public int FScore { get; private set; } = 100;
        public int SScore { get; private set; } = 100;
        public int CScore { get; private set; } = 100;
        public int OverallFsc => Mathf.RoundToInt((FScore + SScore + CScore) / 3f);
        public int WasteCount { get; private set; }
        public long ShiftRevenueVnd { get; private set; }

        public Department SelectedDept { get; set; } = Department.Counter;
        public StationCode SelectedStation { get; set; } = StationCode.CA1;
        public DailyDutyType SelectedDuty { get; set; } = DailyDutyType.None;

        public StaffAgent PlayerAgent { get; private set; }
        public readonly List<StaffAgent> AllCrew = new();
        public readonly List<StationBase> AllStations = new();
        public readonly List<DiningTableStation> AllTables = new();
        public DumbwaiterStation Dumbwaiter { get; private set; }
        public PartyRoomController PartyController { get; private set; }
        public HoldingCabinetStation HoldingCabinet { get; private set; }

        private readonly List<MenuItemSO> _menuItems = new();
        private readonly Queue<CustomerAgent> _counterQueue = new();
        private float _spawnCooldown = 2.5f;
        private bool _peakTriggered;
        private bool _rainTriggered;
        private bool _auditTriggered;
        private bool _partyTriggered;

        public event Action<ShiftPhase> OnPhaseChanged;
        public event Action<StoreEventType> OnEventTriggered;
        public event Action OnShiftClosed;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;

            SaveData = SaveService.Load();
            LocalizationService.Lang = SaveData.language;
            Keybinds.LoadFrom(SaveData.keybinds);
            AudioManager.Instance?.ApplyVolumes(SaveData.masterVolume, SaveData.bgmVolume, SaveData.sfxVolume);
            EnsureMenuItemsLoaded();
        }

        public void EnsureMenuItemsLoaded()
        {
            if (_menuItems.Count > 0) return;
            var loaded = Resources.LoadAll<MenuItemSO>("Configs");
            if (loaded != null && loaded.Length > 0)
            {
                _menuItems.AddRange(loaded);
                return;
            }

            _menuItems.Add(CreateMenuRuntime(MenuItemType.Crispy95, "Crispy 95", "Gà Giòn 95", 55000, StationCode.Fryman));
            _menuItems.Add(CreateMenuRuntime(MenuItemType.SunnyPasta, "Sunny Pasta", "Mì Sốt Nắng", 45000, StationCode.Pantry));
            _menuItems.Add(CreateMenuRuntime(MenuItemType.ChickRiceBurger, "Chick Rice / Burger", "Cơm / Burger Gà", 50000, StationCode.RiceBurger));
            _menuItems.Add(CreateMenuRuntime(MenuItemType.FriesSoda, "Golden Fries & Soda", "Khoai & Soda", 35000, StationCode.Fries));
        }

        private static MenuItemSO CreateMenuRuntime(MenuItemType type, string en, string vi, int price, StationCode src)
        {
            var m = ScriptableObject.CreateInstance<MenuItemSO>();
            m.itemType = type;
            m.displayNameEn = en;
            m.displayNameVi = vi;
            m.priceVnd = price;
            m.sourceStation = src;
            return m;
        }

        public MenuItemSO GetRandomMenuItem()
        {
            EnsureMenuItemsLoaded();
            return _menuItems[UnityEngine.Random.Range(0, _menuItems.Count)];
        }

        public void RegisterStation(StationBase st)
        {
            if (!AllStations.Contains(st)) AllStations.Add(st);
            if (st is DiningTableStation dt && !AllTables.Contains(dt)) AllTables.Add(dt);
            if (st is DumbwaiterStation dw && !dw.isUpperLanding) Dumbwaiter = dw;
            if (st is PartyRoomController pr) PartyController = pr;
            if (st is HoldingCabinetStation hc) HoldingCabinet = hc;
        }

        public void RegisterCrew(StaffAgent agent, bool isPlayer)
        {
            if (!AllCrew.Contains(agent)) AllCrew.Add(agent);
            if (isPlayer) PlayerAgent = agent;
        }

        public void StartShift(Department dept, StationCode station, DailyDutyType duty = DailyDutyType.None)
        {
            SelectedDept = dept;
            SelectedStation = station;
            SelectedDuty = duty;
            IsPaused = false;
            ShiftElapsed = 0f;
            FScore = 100;
            SScore = 100;
            CScore = 100;
            WasteCount = 0;
            ShiftRevenueVnd = 0;
            KitchenPowerOn = true;
            _peakTriggered = false;
            _rainTriggered = false;
            _auditTriggered = false;
            _partyTriggered = false;
            ActiveEvent = StoreEventType.None;
            KDS.ActiveTickets.Clear();
            _counterQueue.Clear();
            if (TaskQueueManager.Instance != null) TaskQueueManager.Instance.Queue.Clear();

            var startZone = LocalizationService.StartingFloorFor(dept, station);
            if (PlayerAgent != null)
            {
                PlayerAgent.ConfigureRole(dept, station, duty, true);
                var spawn = TilemapWorldRegistry.Instance != null
                    ? TilemapWorldRegistry.Instance.GetZoneDefaultSpawn(startZone)
                    : Vector2.zero;
                PlayerAgent.WarpTo(spawn);
                PlayerAgent.CurrentZone = startZone;
            }

            TilemapWorldRegistry.Instance?.SetActiveCameraZone(startZone);
            Camera.main?.GetComponent<CameraConfinerController>()?.SnapToTarget();
            AudioManager.Instance?.UnlockAndStartBgm();
            SetPhase(ShiftPhase.OpeningPrep);
        }

        private void Update()
        {
            if (!IsShiftRunning || IsPaused) return;
            float dt = Time.deltaTime;
            ShiftElapsed += dt;

            if (CurrentPhase == ShiftPhase.OpeningPrep && ShiftElapsed >= PrepPhaseDuration)
            {
                SetPhase(ShiftPhase.ActiveService);
                InGameHUD.ShowToastStatic(LocalizationService.Pick("CA LÀM VIỆC BẮT ĐẦU! Đón khách tại Quầy!", "ACTIVE SERVICE! Welcome first guests!"));
            }

            if (CurrentPhase == ShiftPhase.ActiveService)
            {
                UpdateEvents();
                UpdateCustomerSpawner(dt);
                UpdateAutomatedStationTasks();
            }

            if (ShiftElapsed >= TotalShiftDuration)
            {
                FinishShift();
            }
        }

        private void UpdateEvents()
        {
            if (!_peakTriggered && ShiftElapsed >= 80f)
            {
                _peakTriggered = true;
                ActiveEvent = StoreEventType.PeakRush;
                OnEventTriggered?.Invoke(ActiveEvent);
                AudioManager.Instance?.PlaySfx("sfx_bell");
                InGameHUD.ShowToastStatic(LocalizationService.Pick("SỰ KIỆN: GIỜ CAO ĐIỂM! Khách tăng gấp đôi!", "EVENT: PEAK RUSH! 2x Guest Traffic!"));
            }
            else if (!_rainTriggered && ShiftElapsed >= 140f)
            {
                _rainTriggered = true;
                ActiveEvent = StoreEventType.SaigonRain;
                OnEventTriggered?.Invoke(ActiveEvent);
                AudioManager.Instance?.PlaySfx("sfx_alarm");
                InGameHUD.ShowToastStatic(LocalizationService.Pick("MƯA SÀI GÒN! Khách giao hàng Take Home tăng vọt!", "SAIGON RAIN! Take-Home / 3PL Delivery Surge!"));
            }
            else if (!_auditTriggered && ShiftElapsed >= 195f)
            {
                _auditTriggered = true;
                ActiveEvent = StoreEventType.SurpriseAudit;
                OnEventTriggered?.Invoke(ActiveEvent);
                RunSurpriseAudit();
            }
            else if (!_partyTriggered && SelectedDuty == DailyDutyType.PartyDecor && ShiftElapsed >= 60f)
            {
                _partyTriggered = true;
                ActiveEvent = StoreEventType.KidsParty;
                PartyController?.SetLayoutMode(true); // >=10 U-Shape Party showcase
                OnEventTriggered?.Invoke(ActiveEvent);
                AudioManager.Instance?.PlaySfx("sfx_party");
                InGameHUD.ShowToastStatic(LocalizationService.Pick("KIDS PARTY (>=10 khách Chữ U) trên Tầng 2!", "KIDS PARTY (>=10 U-Shape) on Floor 2!"));
            }
        }

        private void RunSurpriseAudit()
        {
            int dirtyCount = 0;
            foreach (var t in AllTables) if (t.State == TableState.Dirty) dirtyCount++;
            bool holdingExpired = HoldingCabinet != null && HoldingCabinet.IsExpired;
            bool passed = dirtyCount <= 1 && !holdingExpired && (PlayerAgent == null || PlayerAgent.uniformEquipped);

            if (passed)
            {
                AddScores(5, 3, 5);
                AudioManager.Instance?.PlaySfx("sfx_success");
                InGameHUD.ShowToastStatic(LocalizationService.Pick("AUDIT F-S-C ĐẠT CHUẨN! (+5 F / +3 S / +5 C)", "SURPRISE AUDIT PASSED! (+5 F / +3 S / +5 C)"));
            }
            else
            {
                AddScores(-6, 0, -6);
                AudioManager.Instance?.PlaySfx("sfx_alarm");
                InGameHUD.ShowToastStatic(LocalizationService.Pick("TRƯỢT AUDIT F-S-C! Dọn bàn / kiểm tra Holding! (-6 F/C)", "FAILED F-S-C AUDIT! (-6 F / -6 C)"));
            }
        }

        private void UpdateCustomerSpawner(float dt)
        {
            _spawnCooldown -= dt;
            if (_spawnCooldown > 0f || _counterQueue.Count >= 6) return;

            float interval = ActiveEvent == StoreEventType.PeakRush ? 5.5f : 10.5f;
            _spawnCooldown = interval;
            SpawnCustomer();
        }

        public CustomerAgent SpawnCustomer(bool? forceTakeHome = null)
        {
            var reg = TilemapWorldRegistry.Instance;
            if (reg == null) return null;

            bool takeHome = forceTakeHome ?? (ActiveEvent == StoreEventType.SaigonRain
                ? UnityEngine.Random.value < 0.72f
                : UnityEngine.Random.value < 0.35f);
            FloorZoneId floor = (!takeHome && UnityEngine.Random.value < 0.42f) ? FloorZoneId.Floor2 : FloorZoneId.Floor1;
            string spriteKey = takeHome ? "customer_delivery" : (floor == FloorZoneId.Floor2 ? "customer_family" : "customer_casual");

            var go = new GameObject($"Customer_{Time.frameCount}");
            go.transform.position = new Vector3(reg.Floor1Entrance.x, reg.Floor1Entrance.y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = 5;
            go.AddComponent<CrewSpriteController>();
            var cust = go.AddComponent<CustomerAgent>();
            cust.Initialize(GetRandomMenuItem(), takeHome, floor, spriteKey, takeHome ? 45f : 52f);
            return cust;
        }

        public void NotifyCustomerQueued(CustomerAgent guest)
        {
            _counterQueue.Enqueue(guest);
            var cashier = FindStation<CashierStation>(FloorZoneId.Floor1);
            if (cashier != null)
            {
                TaskQueueManager.Instance?.EnqueueTask(
                    StoreTaskType.GreetAndTakeOrder, Department.Counter, StationCode.CA1,
                    FloorZoneId.Floor1, cashier.InteractPoint, cashier, null, 4f);
            }
        }

        public CustomerAgent PopNextQueuedCustomer()
        {
            while (_counterQueue.Count > 0)
            {
                var c = _counterQueue.Dequeue();
                if (c != null && c.state == CustomerState.QueuingAtCounter) return c;
            }
            return null;
        }

        public void EnqueueProductionTasksForTicket(OrderTicket ticket)
        {
            var tqm = TaskQueueManager.Instance;
            if (tqm == null) return;

            var soda = FindStation<SodaStation>(FloorZoneId.Floor1);
            if (soda != null)
                tqm.EnqueueTask(StoreTaskType.PrepSodaDrink, Department.Counter, StationCode.Soda, FloorZoneId.Floor1, soda.InteractPoint, soda, ticket, 2.5f);

            var prepStation = FindPrepStationFor(ticket.dishType);
            if (prepStation != null)
            {
                tqm.EnqueueTask(
                    prepStation is PressureFryerStation ? StoreTaskType.FryChickenBatch : StoreTaskType.CookSideDish,
                    Department.Kitchen, prepStation.stationCode, FloorZoneId.Kitchen, prepStation.InteractPoint, prepStation, ticket, 3f);
            }
        }

        private void UpdateAutomatedStationTasks()
        {
            var tqm = TaskQueueManager.Instance;
            if (tqm == null) return;

            var pc = FindStation<PassThroughPCStation>(FloorZoneId.Kitchen);
            var needGS = KDS.FindFirstNeedingGSCheck();
            if (pc != null && needGS != null)
                tqm.EnqueueTask(StoreTaskType.CheckQualityPC, Department.Kitchen, StationCode.PC, FloorZoneId.Kitchen, pc.InteractPoint, pc, needGS, 3.2f);

            var cp = FindStation<CounterVerifyCPStation>(FloorZoneId.Floor1);
            var needCP = KDS.FindFirstNeedingCPOrHandoff();
            if (cp != null && needCP != null)
                tqm.EnqueueTask(StoreTaskType.VerifyPassThroughCP, Department.Counter, StationCode.CP, FloorZoneId.Floor1, cp.InteractPoint, cp, needCP, 3.8f);
        }

        public void EnqueueDumbwaiterTransfer(OrderTicket ticket)
        {
            if (Dumbwaiter != null) Dumbwaiter.StartTransfer(ticket);
        }

        public void TryCompleteAndHandoffTicket(OrderTicket ticket, DiningTableStation table = null)
        {
            if (ticket == null || ticket.isCompleted) return;
            KDS.CompleteTicket(ticket);
            ShiftRevenueVnd += ticket.priceVnd;
            AddScores(1, 2, 0);
            AudioManager.Instance?.PlaySfx("sfx_cash");

            if (ticket.customer != null)
                ticket.customer.OnOrderDelivered(ticket.isTakeHome ? null : (table ?? FindOpenTable(ticket.targetFloor)));
        }

        public DiningTableStation FindOpenTable(FloorZoneId zone)
        {
            foreach (var t in AllTables)
                if (t.floorZone == zone && t.State == TableState.Ready) return t;
            return null;
        }

        public bool HasDirtyUpperDining()
        {
            foreach (var t in AllTables)
                if (t.floorZone == FloorZoneId.Floor2 && t.State == TableState.Dirty) return true;
            return false;
        }

        public float PatienceDrainMultiplier(FloorZoneId zone) => 1.0f;

        public float GetAuraMultiplierFor(Vector3 worldPos)
        {
            foreach (var c in AllCrew)
                if (c is ManagerAgent mgr && mgr.IsWithinAura(worldPos)) return mgr.auraBonusMultiplier;
            return 1f;
        }

        public void AddScores(int df, int ds, int dc)
        {
            FScore = Mathf.Clamp(FScore + df, 0, 100);
            SScore = Mathf.Clamp(SScore + ds, 0, 100);
            CScore = Mathf.Clamp(CScore + dc, 0, 100);
        }

        public void ApplyServicePenalty(int amount, string message)
        {
            AddScores(0, -Mathf.Abs(amount), 0);
            InGameHUD.ShowToastStatic(message);
        }

        public void RecordWaste(int fPenalty)
        {
            WasteCount++;
            AddScores(-Mathf.Abs(fPenalty), 0, 0);
        }

        public void FinishShift()
        {
            if (CurrentPhase == ShiftPhase.ClosingSummary) return;
            SetPhase(ShiftPhase.ClosingSummary);
            IsPaused = true;

            SaveData.totalCashVnd += ShiftRevenueVnd;
            SaveData.shiftsCompleted++;
            SaveData.bestOverallFsc = Mathf.Max(SaveData.bestOverallFsc, OverallFsc);
            if (OverallFsc >= 80) SaveData.managerUnlocked = true;
            SaveData.keybinds = Keybinds.ExportClone();
            SaveService.Save(SaveData);

            AudioManager.Instance?.PlaySfx("sfx_success");
            OnShiftClosed?.Invoke();
        }

        public void PersistSettingsAndKeybinds()
        {
            SaveData.language = LocalizationService.Lang;
            SaveData.keybinds = Keybinds.ExportClone();
            SaveService.Save(SaveData);
        }

        public T FindStation<T>(FloorZoneId zone) where T : StationBase
        {
            foreach (var s in AllStations)
                if (s is T typed && s.floorZone == zone) return typed;
            return null;
        }

        private StationBase FindPrepStationFor(MenuItemType dish)
        {
            if (dish == MenuItemType.Crispy95) return FindStation<PressureFryerStation>(FloorZoneId.Kitchen);
            foreach (var s in AllStations)
                if (s is PantryPrepStation p && p.producedDish == dish) return p;
            return FindStation<PantryPrepStation>(FloorZoneId.Kitchen) ?? (StationBase)FindStation<PressureFryerStation>(FloorZoneId.Kitchen);
        }

        private void SetPhase(ShiftPhase next)
        {
            CurrentPhase = next;
            OnPhaseChanged?.Invoke(next);
        }
    }
}
