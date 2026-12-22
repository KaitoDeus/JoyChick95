using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JoyChick95
{
    /// <summary>
    /// Full interactive Menu Shell (Main Menu, Play Dept -> Station -> Shift Confirm,
    /// Options, Key Mapping, Credits, WebGL-safe Quit) built cleanly with VT323 + DESIGN.md palette.
    /// </summary>
    public class MenuFlowController : MonoBehaviour
    {
        public static MenuFlowController Instance { get; private set; }

        private GameObject _rootCanvasGo;
        private RawImage _bgImage;
        private GameObject _modalRoot;

        private string _screen = "MENU"; // MENU | PLAY_DEPT | PLAY_STATION | SHIFT | OPTIONS | KEYBINDS | CREDITS | QUIT
        private string _kbReturn = "OPTIONS";
        private Department _selDept = Department.Counter;
        private StationCode _selStation = StationCode.CA1;
        private DailyDutyType _selDuty = DailyDutyType.None;
        private KeyActionId? _listenAction;
        private bool _listenPrimary;
        private string _kbStatus = "";
        private string _quitBanner = "";

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            BuildCanvas();
            ShowScreen("MENU");
        }

        private void BuildCanvas()
        {
            _rootCanvasGo = new GameObject("MenuCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            _rootCanvasGo.transform.SetParent(transform, false);
            var canvas = _rootCanvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            var scaler = _rootCanvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = 0.5f;

            var bgGo = new GameObject("MenuBackdrop", typeof(RectTransform), typeof(RawImage));
            bgGo.transform.SetParent(_rootCanvasGo.transform, false);
            var bgrt = bgGo.GetComponent<RectTransform>();
            bgrt.anchorMin = Vector2.zero;
            bgrt.anchorMax = Vector2.one;
            bgrt.offsetMin = Vector2.zero;
            bgrt.offsetMax = Vector2.zero;
            _bgImage = bgGo.GetComponent<RawImage>();

            _modalRoot = new GameObject("ModalRoot", typeof(RectTransform));
            _modalRoot.transform.SetParent(_rootCanvasGo.transform, false);
            var mrt = _modalRoot.GetComponent<RectTransform>();
            mrt.anchorMin = Vector2.zero;
            mrt.anchorMax = Vector2.one;
            mrt.offsetMin = Vector2.zero;
            mrt.offsetMax = Vector2.zero;
        }

        private void Update()
        {
            if (_screen == "KEYBINDS" && _listenAction.HasValue && Input.anyKeyDown)
            {
                foreach (KeyCode k in Enum.GetValues(typeof(KeyCode)))
                {
                    if (k == KeyCode.None || k >= KeyCode.Mouse0) continue;
                    if (Input.GetKeyDown(k))
                    {
                        if (k == KeyCode.Escape)
                        {
                            _listenAction = null;
                            _kbStatus = LocalizationService.Pick("Đã hủy chờ phím.", "Cancelled.");
                            RebuildUI();
                            return;
                        }
                        var gm = GameManager.Instance;
                        if (gm != null && gm.Keybinds.TryRebind(_listenAction.Value, _listenPrimary, k, out _, out string msg))
                        {
                            _kbStatus = msg;
                            gm.PersistSettingsAndKeybinds();
                        }
                        else
                        {
                            _kbStatus = LocalizationService.Pick("Phím hệ thống bị khóa!", "Reserved key blocked!");
                        }
                        _listenAction = null;
                        RebuildUI();
                        return;
                    }
                }
            }
        }

        public void ShowMenuCanvas(bool visible)
        {
            if (_rootCanvasGo != null) _rootCanvasGo.SetActive(visible);
            if (visible) ShowScreen("MENU");
        }

        public void ShowScreen(string screen)
        {
            _screen = screen;
            _quitBanner = "";
            // Always use clean storefront backdrop (menu_main) so baked mockup popups never peek behind modals
            var tex = Resources.Load<Texture2D>("Art/UI/menu_main");
            if (_bgImage != null)
            {
                _bgImage.texture = tex;
                bool isMain = screen == "MENU";
                _bgImage.color = tex != null ? (isMain ? Color.white : new Color(0.14f, 0.11f, 0.11f, 1f)) : DesignPalette.Ink;
            }
            RebuildUI();
        }

        private void ClearChildren(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
        }

        private void RebuildUI()
        {
            if (_modalRoot == null) return;
            ClearChildren(_modalRoot.transform);

            if (_screen != "MENU")
            {
                // Fullscreen dim veil behind every modal over menu_main
                var veil = new GameObject("ModalDim", typeof(RectTransform), typeof(Image));
                veil.transform.SetParent(_modalRoot.transform, false);
                var vrt = veil.GetComponent<RectTransform>();
                vrt.anchorMin = Vector2.zero;
                vrt.anchorMax = Vector2.one;
                vrt.offsetMin = Vector2.zero;
                vrt.offsetMax = Vector2.zero;
                veil.GetComponent<Image>().color = new Color(0.08f, 0.05f, 0.05f, 0.96f);
            }

            switch (_screen)
            {
                case "MENU": BuildMainMenu(); break;
                case "PLAY_DEPT": BuildPlayDept(); break;
                case "PLAY_STATION": BuildPlayStation(); break;
                case "SHIFT": BuildShiftConfirm(); break;
                case "OPTIONS": BuildOptions(); break;
                case "KEYBINDS": BuildKeybinds(); break;
                case "CREDITS": BuildCredits(); break;
                case "QUIT": BuildQuit(); break;
            }
        }

        private void BuildMainMenu()
        {
            var topTag = UIPanelStyles.CreatePanel(_modalRoot.transform, "TopTag", new Vector2(360, 32), DesignPalette.Espresso, DesignPalette.Gold);
            topTag.GetComponent<RectTransform>().anchoredPosition = new Vector2(-280, 240);
            var tt = UIPanelStyles.CreateText(topTag.transform, $"JoyChick 95 | {LocalizationService.Lang.ToUpper()} | Cash: {GameManager.Instance.SaveData.totalCashVnd:N0}d", 17, DesignPalette.Gold, TextAlignmentOptions.Center);
            tt.GetComponent<RectTransform>().sizeDelta = new Vector2(350, 28);

            // Cover the exact wooden plank positions of menu_main.jpg (540p reference: 45%, 58%, 71%, 84% from top)
            UIPanelStyles.CreateButton(_modalRoot.transform, LocalizationService.T("play"), new Vector2(0, 0), new Vector2(214, 54), DesignPalette.GoldDark, DesignPalette.Cream, DesignPalette.Cream, 28, () =>
            {
                AudioManager.Instance?.UnlockAndStartBgm();
                ShowScreen("PLAY_DEPT");
            });
            UIPanelStyles.CreateButton(_modalRoot.transform, LocalizationService.T("option"), new Vector2(0, -70), new Vector2(214, 54), new Color(0.43f, 0.26f, 0.17f), DesignPalette.Gold, DesignPalette.Cream, 26, () => ShowScreen("OPTIONS"));
            UIPanelStyles.CreateButton(_modalRoot.transform, LocalizationService.T("credits"), new Vector2(0, -140), new Vector2(214, 54), new Color(0.43f, 0.26f, 0.17f), DesignPalette.Gold, DesignPalette.Cream, 26, () => ShowScreen("CREDITS"));
            UIPanelStyles.CreateButton(_modalRoot.transform, LocalizationService.T("quit"), new Vector2(0, -210), new Vector2(214, 54), DesignPalette.RedDark, DesignPalette.Red, DesignPalette.Cream, 26, () => ShowScreen("QUIT"));
        }

        private void BuildPlayDept()
        {
            var p = UIPanelStyles.CreatePanel(_modalRoot.transform, "PlayDeptPanel", new Vector2(720, 430), DesignPalette.Espresso, DesignPalette.Gold);
            var title = UIPanelStyles.CreateText(p.transform, LocalizationService.T("dept_title"), 28, DesignPalette.Gold);
            title.GetComponent<RectTransform>().anchoredPosition = new Vector2(-200, 178);
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(280, 36);

            UIPanelStyles.CreateButton(p.transform, LocalizationService.T("back"), new Vector2(270, 178), new Vector2(130, 34), DesignPalette.Card, DesignPalette.CreamDim, DesignPalette.Cream, 20, () => ShowScreen("MENU"));

            var depts = new[] { (Department.Counter, DesignPalette.Red), (Department.Dining, DesignPalette.Gold), (Department.Kitchen, DesignPalette.Mint) };
            for (int i = 0; i < depts.Length; i++)
            {
                var (d, col) = depts[i];
                bool sel = _selDept == d;
                UIPanelStyles.CreateButton(
                    p.transform,
                    d.ToString().ToUpper(),
                    new Vector2(-220 + i * 220, 56),
                    new Vector2(200, 128),
                    sel ? new Color(0.32f, 0.2f, 0.16f) : DesignPalette.Card,
                    sel ? DesignPalette.Cream : col,
                    DesignPalette.Cream,
                    26,
                    () => { _selDept = d; _selStation = DefaultStationFor(d); RebuildUI(); });
            }

            // MANAGER Card (Locked unless earned score >= 80 or Dev Unlocked)
            bool mgrOpen = GameManager.Instance.SaveData.managerUnlocked;
            UIPanelStyles.CreateButton(
                p.transform,
                mgrOpen ? LocalizationService.T("mgr_unlocked") : LocalizationService.T("mgr_locked"),
                new Vector2(0, -64),
                new Vector2(640, 46),
                mgrOpen ? DesignPalette.MintDark : DesignPalette.Locked,
                mgrOpen ? DesignPalette.Gold : DesignPalette.Muted,
                mgrOpen ? DesignPalette.Cream : DesignPalette.CreamDim,
                18,
                () =>
                {
                    if (mgrOpen)
                    {
                        _selDept = Department.Management;
                        _selStation = StationCode.CA1;
                        ShowScreen("SHIFT");
                    }
                    else
                    {
                        AudioManager.Instance?.PlaySfx("sfx_alarm");
                    }
                });

            // Quick Sandbox Toggle for immediate testing (per approved Plan)
            UIPanelStyles.CreateButton(
                p.transform,
                LocalizationService.Pick(mgrOpen ? "[Test] Khóa MANAGER" : "[Test] Mở khóa MANAGER", mgrOpen ? "[Test] Lock MANAGER" : "[Test] Unlock MANAGER"),
                new Vector2(-175, -148),
                new Vector2(240, 38),
                DesignPalette.Card,
                DesignPalette.Mint,
                DesignPalette.Mint,
                17,
                () =>
                {
                    GameManager.Instance.SaveData.managerUnlocked = !GameManager.Instance.SaveData.managerUnlocked;
                    GameManager.Instance.PersistSettingsAndKeybinds();
                    RebuildUI();
                });

            UIPanelStyles.CreateButton(p.transform, LocalizationService.T("next"), new Vector2(220, -148), new Vector2(180, 42), DesignPalette.Gold, DesignPalette.Ink, DesignPalette.Ink, 24, () => ShowScreen("PLAY_STATION"));
        }

        private void BuildPlayStation()
        {
            var p = UIPanelStyles.CreatePanel(_modalRoot.transform, "StationPanel", new Vector2(740, 440), DesignPalette.Espresso, DesignPalette.Gold);
            var title = UIPanelStyles.CreateText(p.transform, $"{LocalizationService.T("station_title")} — {_selDept.ToString().ToUpper()}", 26, DesignPalette.Gold);
            title.GetComponent<RectTransform>().anchoredPosition = new Vector2(-120, 182);
            title.GetComponent<RectTransform>().sizeDelta = new Vector2(440, 34);

            UIPanelStyles.CreateButton(p.transform, LocalizationService.T("back"), new Vector2(280, 182), new Vector2(130, 34), DesignPalette.Card, DesignPalette.CreamDim, DesignPalette.Cream, 20, () => ShowScreen("PLAY_DEPT"));

            var list = StationsFor(_selDept);
            int cols = list.Count <= 2 ? 2 : 3;
            float cw = cols == 2 ? 310f : 206f;
            for (int i = 0; i < list.Count; i++)
            {
                var st = list[i];
                int r = i / cols;
                int c = i % cols;
                float x = (c - (cols - 1) * 0.5f) * (cw + 16f);
                float y = 78f - r * 102f;
                bool sel = _selStation == st;
                string txt = $"{LocalizationService.StationLabel(st)}\n<size=14>{LocalizationService.StationNote(st)}</size>";
                UIPanelStyles.CreateButton(p.transform, txt, new Vector2(x, y), new Vector2(cw, 86), sel ? new Color(0.32f, 0.2f, 0.16f) : DesignPalette.Card, sel ? DesignPalette.Gold : DesignPalette.CreamDim, DesignPalette.Cream, 20, () =>
                {
                    _selStation = st;
                    RebuildUI();
                });
            }

            // Optional Phase-2 Daily Duty toggle (Party Decor showcase)
            string dutyTxt = _selDuty == DailyDutyType.PartyDecor
                ? LocalizationService.Pick("DailyDuty: PARTY DECOR (BẬT)", "DailyDuty: PARTY DECOR (ON)")
                : LocalizationService.Pick("DailyDuty: Thường (Bấm bật Party)", "DailyDuty: Standard (Click for Party)");
            UIPanelStyles.CreateButton(p.transform, dutyTxt, new Vector2(-170, -162), new Vector2(310, 38), _selDuty == DailyDutyType.PartyDecor ? DesignPalette.MintDark : DesignPalette.Card, DesignPalette.Mint, DesignPalette.Cream, 17, () =>
            {
                _selDuty = _selDuty == DailyDutyType.PartyDecor ? DailyDutyType.None : DailyDutyType.PartyDecor;
                RebuildUI();
            });

            UIPanelStyles.CreateButton(p.transform, LocalizationService.T("start_shift"), new Vector2(230, -162), new Vector2(190, 42), DesignPalette.Gold, DesignPalette.Ink, DesignPalette.Ink, 24, () => ShowScreen("SHIFT"));
        }

        private void BuildShiftConfirm()
        {
            var p = UIPanelStyles.CreatePanel(_modalRoot.transform, "ShiftConfirm", new Vector2(640, 320), DesignPalette.Espresso, DesignPalette.Gold);
            var t = UIPanelStyles.CreateText(p.transform, $"{_selDept.ToString().ToUpper()} -> {LocalizationService.StationLabel(_selStation)}", 26, DesignPalette.Gold);
            t.GetComponent<RectTransform>().anchoredPosition = new Vector2(-80, 120);
            t.GetComponent<RectTransform>().sizeDelta = new Vector2(420, 34);

            UIPanelStyles.CreateButton(p.transform, LocalizationService.T("back"), new Vector2(230, 120), new Vector2(130, 34), DesignPalette.Card, DesignPalette.CreamDim, DesignPalette.Cream, 20, () => ShowScreen("PLAY_STATION"));

            // Locked Fixed Zone Banner (COUNTER & KITCHEN always locked to Floor 1!)
            string zoneMsg = _selDept switch
            {
                Department.Counter => LocalizationService.T("fixed_f1_ctr"),
                Department.Kitchen => LocalizationService.T("fixed_f1_kit"),
                Department.Management => LocalizationService.Pick("MANAGER — Tự do di chuyển Tầng Trệt & Tầng Lầu + Speed Aura!", "MANAGER — Cross-Floor Access + Crew Speed Aura!"),
                _ => _selStation == StationCode.DiningUpper ? LocalizationService.T("dining_f2") : LocalizationService.T("dining_f1")
            };
            var zPanel = UIPanelStyles.CreatePanel(p.transform, "ZoneBanner", new Vector2(580, 96), DesignPalette.Subpanel, _selDept == Department.Kitchen ? DesignPalette.Mint : DesignPalette.Gold);
            zPanel.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 14);
            var zt = UIPanelStyles.CreateText(zPanel.transform, zoneMsg, 20, DesignPalette.Cream, TextAlignmentOptions.Center);
            zt.GetComponent<RectTransform>().sizeDelta = new Vector2(540, 76);

            UIPanelStyles.CreateButton(p.transform, LocalizationService.T("enter_shift"), new Vector2(160, -104), new Vector2(260, 46), DesignPalette.Mint, DesignPalette.Ink, DesignPalette.Ink, 24, () =>
            {
                AudioManager.Instance?.UnlockAndStartBgm();
                ShowMenuCanvas(false);
                GameManager.Instance.StartShift(_selDept, _selStation, _selDuty);
            });
        }

        private void BuildOptions()
        {
            var p = UIPanelStyles.CreatePanel(_modalRoot.transform, "OptionsPanel", new Vector2(580, 400), DesignPalette.Espresso, DesignPalette.Gold);
            var t = UIPanelStyles.CreateText(p.transform, LocalizationService.T("option"), 28, DesignPalette.Gold);
            t.GetComponent<RectTransform>().anchoredPosition = new Vector2(-170, 164);
            t.GetComponent<RectTransform>().sizeDelta = new Vector2(180, 34);
            UIPanelStyles.CreateButton(p.transform, "X", new Vector2(246, 164), new Vector2(36, 32), DesignPalette.Card, DesignPalette.CreamDim, DesignPalette.Cream, 20, () => ShowScreen("MENU"));

            var s = GameManager.Instance.SaveData;
            UIPanelStyles.CreateButton(p.transform, LocalizationService.Pick($"Âm lượng tổng: {Mathf.RoundToInt(s.masterVolume * 100)}%", $"Master Volume: {Mathf.RoundToInt(s.masterVolume * 100)}%"), new Vector2(0, 96), new Vector2(490, 38), DesignPalette.Subpanel, DesignPalette.Gold, DesignPalette.Cream, 20, () =>
            {
                s.masterVolume = s.masterVolume >= 0.99f ? 0.2f : Mathf.Min(1f, s.masterVolume + 0.2f);
                AudioManager.Instance?.ApplyVolumes(s.masterVolume, s.bgmVolume, s.sfxVolume);
                RebuildUI();
            });
            UIPanelStyles.CreateButton(p.transform, LocalizationService.Pick($"Nhạc nền (BGM): {Mathf.RoundToInt(s.bgmVolume * 100)}%", $"Music (BGM): {Mathf.RoundToInt(s.bgmVolume * 100)}%"), new Vector2(0, 46), new Vector2(490, 38), DesignPalette.Subpanel, DesignPalette.Gold, DesignPalette.Cream, 20, () =>
            {
                s.bgmVolume = s.bgmVolume >= 0.99f ? 0.0f : Mathf.Min(1f, s.bgmVolume + 0.2f);
                AudioManager.Instance?.ApplyVolumes(s.masterVolume, s.bgmVolume, s.sfxVolume);
                RebuildUI();
            });
            UIPanelStyles.CreateButton(p.transform, LocalizationService.Pick("Ngôn ngữ: Tiếng Việt (Bấm đổi EN)", "Language: English (Click for VI)"), new Vector2(0, -10), new Vector2(490, 40), DesignPalette.MintDark, DesignPalette.Mint, DesignPalette.Cream, 20, () =>
            {
                LocalizationService.Lang = LocalizationService.Lang == "vi" ? "en" : "vi";
                s.language = LocalizationService.Lang;
                RebuildUI();
            });
            UIPanelStyles.CreateButton(p.transform, LocalizationService.T("keybinds_btn"), new Vector2(0, -64), new Vector2(490, 42), DesignPalette.Card, DesignPalette.Mint, DesignPalette.Gold, 22, () =>
            {
                _kbReturn = "OPTIONS";
                _listenAction = null;
                _kbStatus = "";
                ShowScreen("KEYBINDS");
            });

            UIPanelStyles.CreateButton(p.transform, LocalizationService.Pick("LƯU & QUAY LẠI", "SAVE & BACK"), new Vector2(140, -148), new Vector2(210, 40), DesignPalette.Gold, DesignPalette.Ink, DesignPalette.Ink, 22, () =>
            {
                GameManager.Instance.PersistSettingsAndKeybinds();
                ShowScreen("MENU");
            });
        }

        public void OpenKeybindsFromGameplay()
        {
            _kbReturn = "GAMEPLAY_PAUSE";
            _listenAction = null;
            _kbStatus = "";
            if (_rootCanvasGo != null) _rootCanvasGo.SetActive(true);
            if (_bgImage != null) _bgImage.color = new Color(0.08f, 0.05f, 0.05f, 0.85f);
            _screen = "KEYBINDS";
            RebuildUI();
        }

        private void BuildKeybinds()
        {
            var p = UIPanelStyles.CreatePanel(_modalRoot.transform, "KeybindPanel", new Vector2(700, 450), DesignPalette.Espresso, DesignPalette.Gold);
            var t = UIPanelStyles.CreateText(p.transform, LocalizationService.T("kb_title"), 25, DesignPalette.Gold);
            t.GetComponent<RectTransform>().anchoredPosition = new Vector2(-130, 194);
            t.GetComponent<RectTransform>().sizeDelta = new Vector2(390, 32);

            var hint = UIPanelStyles.CreateText(p.transform, LocalizationService.T("kb_hint"), 15, DesignPalette.CreamDim);
            hint.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 162);
            hint.GetComponent<RectTransform>().sizeDelta = new Vector2(650, 24);

            var gm = GameManager.Instance;
            KeyActionId[] acts = { KeyActionId.MoveUp, KeyActionId.MoveDown, KeyActionId.MoveLeft, KeyActionId.MoveRight, KeyActionId.Interact, KeyActionId.Pause };
            for (int i = 0; i < acts.Length; i++)
            {
                var act = acts[i];
                float y = 116f - i * 42f;
                var rowTxt = UIPanelStyles.CreateText(p.transform, act.ToString(), 18, DesignPalette.Cream);
                rowTxt.GetComponent<RectTransform>().anchoredPosition = new Vector2(-210, y);
                rowTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(210, 32);

                var pair = KeybindManager.GetPair(gm.Keybinds.Current, act);
                bool listenPri = _listenAction == act && _listenPrimary;
                bool listenAlt = _listenAction == act && !_listenPrimary;

                UIPanelStyles.CreateButton(p.transform, listenPri ? "PRESS KEY..." : KeybindManager.FormatKey(pair.primary), new Vector2(40, y), new Vector2(150, 32),
                    listenPri ? DesignPalette.Gold : DesignPalette.Card, DesignPalette.Gold, listenPri ? DesignPalette.Ink : DesignPalette.Cream, 17,
                    () => { _listenAction = act; _listenPrimary = true; RebuildUI(); });

                UIPanelStyles.CreateButton(p.transform, listenAlt ? "PRESS KEY..." : KeybindManager.FormatKey(pair.alt), new Vector2(210, y), new Vector2(150, 32),
                    listenAlt ? DesignPalette.Gold : DesignPalette.Card, DesignPalette.CreamDim, listenAlt ? DesignPalette.Ink : DesignPalette.CreamDim, 17,
                    () => { _listenAction = act; _listenPrimary = false; RebuildUI(); });
            }

            if (!string.IsNullOrEmpty(_kbStatus))
            {
                var st = UIPanelStyles.CreateText(p.transform, _kbStatus, 16, DesignPalette.Mint);
                st.GetComponent<RectTransform>().anchoredPosition = new Vector2(-90, -142);
                st.GetComponent<RectTransform>().sizeDelta = new Vector2(470, 26);
            }

            UIPanelStyles.CreateButton(p.transform, LocalizationService.Pick("MẶC ĐỊNH", "DEFAULT"), new Vector2(-170, -190), new Vector2(140, 36), DesignPalette.Card, DesignPalette.CreamDim, DesignPalette.Cream, 19, () =>
            {
                gm.Keybinds.ResetDefaults();
                gm.PersistSettingsAndKeybinds();
                _kbStatus = LocalizationService.Pick("Đã khôi phục mặc định.", "Defaults restored.");
                RebuildUI();
            });

            UIPanelStyles.CreateButton(p.transform, LocalizationService.Pick("ÁP DỤNG & ĐÓNG", "APPLY & CLOSE"), new Vector2(210, -190), new Vector2(190, 36), DesignPalette.Gold, DesignPalette.Ink, DesignPalette.Ink, 20, () =>
            {
                gm.PersistSettingsAndKeybinds();
                if (_kbReturn == "GAMEPLAY_PAUSE")
                {
                    if (_rootCanvasGo != null) _rootCanvasGo.SetActive(false);
                }
                else
                {
                    ShowScreen(_kbReturn);
                }
            });
        }

        private void BuildCredits()
        {
            var p = UIPanelStyles.CreatePanel(_modalRoot.transform, "CreditsPanel", new Vector2(600, 360), DesignPalette.Espresso, DesignPalette.Gold);
            var t = UIPanelStyles.CreateText(p.transform, LocalizationService.T("credits"), 28, DesignPalette.Gold);
            t.GetComponent<RectTransform>().anchoredPosition = new Vector2(-170, 144);
            t.GetComponent<RectTransform>().sizeDelta = new Vector2(200, 34);
            UIPanelStyles.CreateButton(p.transform, "X", new Vector2(256, 144), new Vector2(36, 32), DesignPalette.Card, DesignPalette.CreamDim, DesignPalette.Cream, 20, () => ShowScreen("MENU"));

            string body = LocalizationService.Pick(
                "JoyChick 95 — Tác giả: KaitoDeus\n\n1. Bản quyền & Parody: Toàn bộ tên gọi, linh vật gà đầu bếp và đồ họa được thiết kế mới độc lập.\n2. Quyền riêng tư: Tiến độ lưu cục bộ trên máy / IndexedDB.\n3. Font VT323 (SIL OFL v1.1).",
                "JoyChick 95 — Author: KaitoDeus\n\n1. Parody Identity: Independent original parody assets & Baby Chick Chef mascot.\n2. Privacy: Local IndexedDB / persistent JSON only.\n3. Font VT323 (SIL OFL v1.1).");
            var bt = UIPanelStyles.CreateText(p.transform, body, 19, DesignPalette.Cream);
            bt.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -10);
            bt.GetComponent<RectTransform>().sizeDelta = new Vector2(540, 220);
        }

        private void BuildQuit()
        {
            var p = UIPanelStyles.CreatePanel(_modalRoot.transform, "QuitPanel", new Vector2(520, 240), DesignPalette.Espresso, DesignPalette.Red);
            string msg = string.IsNullOrEmpty(_quitBanner) ? LocalizationService.T("quit_confirm") : _quitBanner;
            var t = UIPanelStyles.CreateText(p.transform, msg, 22, DesignPalette.Cream, TextAlignmentOptions.Center);
            t.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 36);
            t.GetComponent<RectTransform>().sizeDelta = new Vector2(460, 90);

            if (string.IsNullOrEmpty(_quitBanner))
            {
                UIPanelStyles.CreateButton(p.transform, LocalizationService.Pick("KHÔNG", "NO"), new Vector2(-90, -64), new Vector2(130, 40), DesignPalette.Gold, DesignPalette.Ink, DesignPalette.Ink, 22, () => ShowScreen("MENU"));
                UIPanelStyles.CreateButton(p.transform, LocalizationService.Pick("CÓ", "YES"), new Vector2(90, -64), new Vector2(130, 40), DesignPalette.RedDark, DesignPalette.Red, DesignPalette.Cream, 22, () =>
                {
#if UNITY_WEBGL && !UNITY_EDITOR
                    _quitBanner = LocalizationService.T("quit_safe");
                    RebuildUI();
#elif UNITY_EDITOR
                    _quitBanner = LocalizationService.T("quit_safe");
                    RebuildUI();
#else
                    Application.Quit();
#endif
                });
            }
            else
            {
                UIPanelStyles.CreateButton(p.transform, LocalizationService.T("return_menu"), new Vector2(0, -64), new Vector2(240, 40), DesignPalette.Mint, DesignPalette.Ink, DesignPalette.Ink, 22, () => ShowScreen("MENU"));
            }
        }

        private static StationCode DefaultStationFor(Department d) => d switch
        {
            Department.Dining => StationCode.DiningGround,
            Department.Kitchen => StationCode.Fryman,
            _ => StationCode.CA1
        };

        private static List<StationCode> StationsFor(Department d) => d switch
        {
            Department.Counter => new List<StationCode> { StationCode.CA1, StationCode.CA2, StationCode.TakeHome, StationCode.Soda, StationCode.CC, StationCode.CP },
            Department.Dining => new List<StationCode> { StationCode.DiningGround, StationCode.DiningUpper },
            _ => new List<StationCode> { StationCode.Pantry, StationCode.Fryman, StationCode.BackUp, StationCode.RiceBurger, StationCode.Fries, StationCode.PC }
        };
    }
}
