using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JoyChick95
{
    /// <summary>
    /// In-shift HUD displaying active floor, F-S-C & Waste scorecard, shift clock, events,
    /// cross-floor Floor 2 alert, Pause menu, and Shift Closing Scorecard + Upgrade Shop.
    /// </summary>
    public class InGameHUD : MonoBehaviour
    {
        public static InGameHUD Instance { get; private set; }

        private GameObject _hudRoot;
        private TMP_Text _leftInfo;
        private TMP_Text _rightFsc;
        private TMP_Text _floorAlert;
        private TMP_Text _promptText;
        private TMP_Text _toastText;
        private GameObject _pausePanel;
        private GameObject _summaryPanel;
        private float _toastTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            BuildHUDCanvas();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnPhaseChanged += OnPhaseChanged;
                GameManager.Instance.OnShiftClosed += ShowClosingSummary;
            }
            SetHudVisible(false);
        }

        private void BuildHUDCanvas()
        {
            var go = new GameObject("GameHUDCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceOverlay;
            c.sortingOrder = 10;

            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 0.5f;
            _hudRoot = go;

            var left = UIPanelStyles.CreatePanel(go.transform, "LeftCard", new Vector2(360, 74), DesignPalette.Ink, DesignPalette.Mint);
            left.GetComponent<RectTransform>().anchoredPosition = new Vector2(-290, 224);
            _leftInfo = UIPanelStyles.CreateText(left.transform, "", 16, DesignPalette.Cream);
            _leftInfo.GetComponent<RectTransform>().sizeDelta = new Vector2(342, 64);

            var right = UIPanelStyles.CreatePanel(go.transform, "RightCard", new Vector2(340, 74), DesignPalette.Ink, DesignPalette.Gold);
            right.GetComponent<RectTransform>().anchoredPosition = new Vector2(300, 224);
            _rightFsc = UIPanelStyles.CreateText(right.transform, "", 16, DesignPalette.Gold);
            _rightFsc.GetComponent<RectTransform>().sizeDelta = new Vector2(324, 64);

            var alertBg = UIPanelStyles.CreatePanel(go.transform, "FloorAlert", new Vector2(280, 28), DesignPalette.RedDark, DesignPalette.Gold);
            alertBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(300, 168);
            _floorAlert = UIPanelStyles.CreateText(alertBg.transform, "", 15, DesignPalette.Cream, TextAlignmentOptions.Center);
            _floorAlert.GetComponent<RectTransform>().sizeDelta = new Vector2(272, 24);
            _floorAlert.transform.parent.gameObject.SetActive(false);

            var promptBg = UIPanelStyles.CreatePanel(go.transform, "PromptBox", new Vector2(300, 30), DesignPalette.Ink, DesignPalette.Gold);
            promptBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -196);
            _promptText = UIPanelStyles.CreateText(promptBg.transform, "", 17, DesignPalette.Gold, TextAlignmentOptions.Center);
            _promptText.GetComponent<RectTransform>().sizeDelta = new Vector2(290, 26);

            var toastBg = UIPanelStyles.CreatePanel(go.transform, "ToastBox", new Vector2(560, 34), DesignPalette.Espresso, DesignPalette.Gold);
            toastBg.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -234);
            _toastText = UIPanelStyles.CreateText(toastBg.transform, "", 17, DesignPalette.Cream, TextAlignmentOptions.Center);
            _toastText.GetComponent<RectTransform>().sizeDelta = new Vector2(544, 28);
            toastBg.SetActive(false);

            BuildPausePanel(go.transform);
            BuildSummaryPanel(go.transform);
        }

        private void BuildPausePanel(Transform parent)
        {
            _pausePanel = UIPanelStyles.CreatePanel(parent, "PausePanel", new Vector2(360, 250), DesignPalette.Espresso, DesignPalette.Gold);
            var t = UIPanelStyles.CreateText(_pausePanel.transform, LocalizationService.T("pause_title"), 26, DesignPalette.Gold, TextAlignmentOptions.Center);
            t.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 86);
            t.GetComponent<RectTransform>().sizeDelta = new Vector2(300, 34);

            UIPanelStyles.CreateButton(_pausePanel.transform, LocalizationService.T("resume"), new Vector2(0, 26), new Vector2(280, 40), DesignPalette.Mint, DesignPalette.Ink, DesignPalette.Ink, 22, () => TogglePause(false));
            UIPanelStyles.CreateButton(_pausePanel.transform, LocalizationService.T("keybinds_btn"), new Vector2(0, -28), new Vector2(280, 40), DesignPalette.Card, DesignPalette.Gold, DesignPalette.Gold, 22, () => MenuFlowController.Instance?.OpenKeybindsFromGameplay());
            UIPanelStyles.CreateButton(_pausePanel.transform, LocalizationService.T("return_menu"), new Vector2(0, -82), new Vector2(280, 40), DesignPalette.RedDark, DesignPalette.Red, DesignPalette.Cream, 22, ReturnToMenu);
            _pausePanel.SetActive(false);
        }

        private void BuildSummaryPanel(Transform parent)
        {
            _summaryPanel = UIPanelStyles.CreatePanel(parent, "SummaryPanel", new Vector2(560, 360), DesignPalette.Espresso, DesignPalette.Gold);
            _summaryPanel.SetActive(false);
        }

        private void OnPhaseChanged(ShiftPhase phase)
        {
            bool active = phase == ShiftPhase.OpeningPrep || phase == ShiftPhase.ActiveService;
            SetHudVisible(active);
        }

        public void SetHudVisible(bool visible)
        {
            if (_hudRoot != null) _hudRoot.SetActive(visible);
        }

        public void TogglePause(bool? force = null)
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsShiftRunning) return;
            gm.IsPaused = force ?? !gm.IsPaused;
            if (gm.IsPaused && _hudRoot != null)
            {
                if (_pausePanel != null) Destroy(_pausePanel);
                BuildPausePanel(_hudRoot.transform);
            }
            if (_pausePanel != null) _pausePanel.SetActive(gm.IsPaused);
        }

        public void ReturnToMenu()
        {
            var gm = GameManager.Instance;
            if (gm != null) gm.IsPaused = false;
            if (_pausePanel != null) _pausePanel.SetActive(false);
            if (_summaryPanel != null) _summaryPanel.SetActive(false);
            SetHudVisible(false);
            MenuFlowController.Instance?.ShowMenuCanvas(true);
        }

        private void ShowClosingSummary()
        {
            SetHudVisible(true);
            for (int i = _summaryPanel.transform.childCount - 1; i >= 0; i--)
                Destroy(_summaryPanel.transform.GetChild(i).gameObject);

            var gm = GameManager.Instance;
            var s = gm.SaveData;
            var title = UIPanelStyles.CreateText(_summaryPanel.transform, LocalizationService.Pick("TỔNG KẾT CA LÀM VIỆC", "SHIFT CLOSING SCORECARD"), 26, DesignPalette.Gold, TextAlignmentOptions.Center);
            title.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 144);
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(500, 34);

            string unlockNote = gm.OverallFsc >= 80
                ? LocalizationService.Pick("ĐÃ ĐẠT CHUẨN MỞ KHÓA MANAGER!", "MANAGER ROLE UNLOCKED!")
                : LocalizationService.Pick("Đạt trung bình >= 80 để mở khóa MANAGER.", "Reach >= 80 avg to unlock MANAGER.");
            string body = LocalizationService.Pick(
                $"Doanh thu ca: {gm.ShiftRevenueVnd:N0}đ  |  Tổng quỹ: {s.totalCashVnd:N0}đ\nĐiểm F: {gm.FScore}  |  S: {gm.SScore}  |  C: {gm.CScore}  (TB: {gm.OverallFsc})\nHủy Waste: {gm.WasteCount} phần\n\n{unlockNote}",
                $"Shift Revenue: {gm.ShiftRevenueVnd:N0}đ  |  Bank: {s.totalCashVnd:N0}đ\nF: {gm.FScore}  |  S: {gm.SScore}  |  C: {gm.CScore}  (Avg: {gm.OverallFsc})\nWaste Count: {gm.WasteCount}\n\n{unlockNote}");

            var bt = UIPanelStyles.CreateText(_summaryPanel.transform, body, 19, DesignPalette.Cream, TextAlignmentOptions.Center);
            bt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 42);
            bt.GetComponent<RectTransform>().sizeDelta = new Vector2(510, 140);

            // Upgrade Shop buttons
            UIPanelStyles.CreateButton(
                _summaryPanel.transform,
                s.fryerSpeedUpgrade ? "Fryer +25% [OWNED]" : "Upgrade Fryer +25% (120,000đ)",
                new Vector2(-132, -66), new Vector2(246, 38),
                s.fryerSpeedUpgrade ? DesignPalette.MintDark : DesignPalette.Card, DesignPalette.Mint, DesignPalette.Cream, 16,
                () =>
                {
                    if (!s.fryerSpeedUpgrade && s.totalCashVnd >= 120000)
                    {
                        s.totalCashVnd -= 120000; s.fryerSpeedUpgrade = true;
                        SaveService.Save(s);
                        ShowClosingSummary();
                    }
                });

            UIPanelStyles.CreateButton(
                _summaryPanel.transform,
                s.crewShoesUpgrade ? "Non-Slip Shoes +15% [OWNED]" : "Upgrade Shoes +15% (90,000đ)",
                new Vector2(132, -66), new Vector2(246, 38),
                s.crewShoesUpgrade ? DesignPalette.MintDark : DesignPalette.Card, DesignPalette.Gold, DesignPalette.Cream, 16,
                () =>
                {
                    if (!s.crewShoesUpgrade && s.totalCashVnd >= 90000)
                    {
                        s.totalCashVnd -= 90000; s.crewShoesUpgrade = true;
                        SaveService.Save(s);
                        ShowClosingSummary();
                    }
                });

            UIPanelStyles.CreateButton(_summaryPanel.transform, LocalizationService.T("return_menu"), new Vector2(0, -134), new Vector2(240, 42), DesignPalette.Gold, DesignPalette.Ink, DesignPalette.Ink, 22, ReturnToMenu);
            _summaryPanel.SetActive(true);
        }

        private void Update()
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.deltaTime;
                if (_toastTimer <= 0f && _toastText != null) _toastText.transform.parent.gameObject.SetActive(false);
            }

            var gm = GameManager.Instance;
            if (gm == null || !gm.IsShiftRunning || _leftInfo == null) return;

            var zone = TilemapWorldRegistry.Instance != null ? TilemapWorldRegistry.Instance.ActiveCameraZone : FloorZoneId.Floor1;
            float rem = Mathf.Max(0f, GameManager.TotalShiftDuration - gm.ShiftElapsed);
            int mins = Mathf.FloorToInt(rem / 60f);
            int secs = Mathf.FloorToInt(rem % 60f);

            string pwr = gm.KitchenPowerOn ? "ON" : "OFF";
            int holdQty = gm.HoldingCabinet != null ? gm.HoldingCabinet.portionCount : 0;
            _leftInfo.text = $"{zone} | {gm.SelectedDept} ({LocalizationService.StationLabel(gm.SelectedStation)})\nPower: {pwr} | Holding: {holdQty} | Time: {mins:00}:{secs:00}";

            string evStr = gm.ActiveEvent == StoreEventType.None ? gm.CurrentPhase.ToString() : gm.ActiveEvent.ToString().ToUpper();
            _rightFsc.text = $"Cash: {gm.ShiftRevenueVnd:N0}đ  |  Waste: {gm.WasteCount}\nF:{gm.FScore}  S:{gm.SScore}  C:{gm.CScore}  |  {evStr}  |  KDS:{gm.KDS.ActiveTickets.Count}";

            bool f2Dirty = gm.HasDirtyUpperDining() && zone != FloorZoneId.Floor2;
            _floorAlert.transform.parent.gameObject.SetActive(f2Dirty);
            if (f2Dirty)
                _floorAlert.text = LocalizationService.Pick("TẦNG 2 CÓ BÀN DƠ!", "UPPER FLOOR DIRTY TABLE!");

            var pCtrl = gm.PlayerAgent != null ? gm.PlayerAgent.GetComponent<PlayerController2D>() : null;
            if (pCtrl != null && pCtrl.NearestStation != null)
            {
                string keyStr = KeybindManager.FormatKey(gm.Keybinds.Current.interact.primary);
                _promptText.text = $"[{keyStr}] {pCtrl.NearestStation.GetPrompt(gm.PlayerAgent)}";
            }
            else
            {
                string pauseStr = KeybindManager.FormatKey(gm.Keybinds.Current.pause.primary);
                _promptText.text = LocalizationService.Pick($"[WASD] Di chuyển | [{pauseStr}] Tạm dừng", $"[WASD] Move | [{pauseStr}] Pause");
            }
        }

        public static void ShowToastStatic(string msg, float duration = 2.6f)
        {
            if (Instance == null || Instance._toastText == null) return;
            Instance._toastText.text = msg;
            Instance._toastText.transform.parent.gameObject.SetActive(true);
            Instance._toastTimer = duration;
        }
    }
}
