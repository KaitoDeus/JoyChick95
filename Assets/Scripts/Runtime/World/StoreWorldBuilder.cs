using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace JoyChick95
{
    /// <summary>
    /// Constructs the 5 interconnected wireframe zones (Floor 1, Kitchen, Floor 2, Dry Storage,
    /// Party Room &lt;10 / &gt;=10 U-Shape) using Unity Tilemap + 14 interactive StationBase objects + Player + AI Crew.
    /// </summary>
    public class StoreWorldBuilder : MonoBehaviour
    {
        private Sprite _whiteTileSprite;
        private TileBase[] _tiles;

        public void BuildWorldIfNeeded()
        {
            if (transform.Find("WorldGrid") != null) return;
            EnsureTilesLoaded();

            var gridGo = new GameObject("WorldGrid", typeof(Grid));
            gridGo.transform.SetParent(transform, false);

            var floorMapGo = new GameObject("FloorTilemap", typeof(Tilemap), typeof(TilemapRenderer));
            floorMapGo.transform.SetParent(gridGo.transform, false);
            var floorTm = floorMapGo.GetComponent<Tilemap>();
            var fTr = floorMapGo.GetComponent<TilemapRenderer>();
            fTr.sortingOrder = -20;
            if (GetUnlitSpriteMaterial() is { } fMat) fTr.sharedMaterial = fMat;

            var wallMapGo = new GameObject("WallTilemap", typeof(Tilemap), typeof(TilemapRenderer), typeof(TilemapCollider2D));
            wallMapGo.transform.SetParent(gridGo.transform, false);
            var wallTm = wallMapGo.GetComponent<Tilemap>();
            var wTr = wallMapGo.GetComponent<TilemapRenderer>();
            wTr.sortingOrder = -10;
            if (GetUnlitSpriteMaterial() is { } wMat) wTr.sharedMaterial = wMat;

            PaintAllWireframeZones(floorTm, wallTm);
            SpawnAllStationsAndPortals();
            SpawnPlayerAndAICrew();
        }

        private void EnsureTilesLoaded()
        {
            if (_whiteTileSprite != null) return;
            var sqTex = new Texture2D(16, 16) { filterMode = FilterMode.Point };
            var cols = new Color[16 * 16];
            for (int i = 0; i < cols.Length; i++) cols[i] = Color.white;
            sqTex.SetPixels(cols);
            sqTex.Apply();
            _whiteTileSprite = Sprite.Create(sqTex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f, 0, SpriteMeshType.FullRect);

            var sheet = Resources.Load<Texture2D>("Art/Tiles/joychick_tiles");
            _tiles = new TileBase[12];
            for (int i = 0; i < 12; i++)
            {
                var tile = ScriptableObject.CreateInstance<Tile>();
                if (sheet != null)
                {
                    sheet.filterMode = FilterMode.Point;
                    int c = i % 8;
                    int r = 1 - (i / 8); // top row first in Unity tex coords
                    tile.sprite = Sprite.Create(sheet, new Rect(c * 32, r * 32, 32, 32), new Vector2(0.5f, 0.5f), 32f, 0, SpriteMeshType.FullRect);
                }
                else
                {
                    tile.sprite = _whiteTileSprite;
                    tile.color = i == 2 ? DesignPalette.CreamDim : DesignPalette.Espresso;
                }
                _tiles[i] = tile;
            }
        }

        private void PaintAllWireframeZones(Tilemap floorTm, Tilemap wallTm)
        {
            foreach (var kv in TilemapWorldRegistry.ZoneTileRects)
            {
                var zone = kv.Key;
                var r = kv.Value;
                int fTileIdx = zone == FloorZoneId.Kitchen ? 3 : (zone == FloorZoneId.PartyRoom ? 6 : 0);

                for (int y = 0; y < r.height; y++)
                {
                    for (int x = 0; x < r.width; x++)
                    {
                        var cell = new Vector3Int(r.x + x, r.y + y, 0);
                        bool border = x == 0 || y == 0 || x == r.width - 1 || y == r.height - 1;
                        if (border)
                            wallTm.SetTile(cell, _tiles[2]);
                        else
                            floorTm.SetTile(cell, _tiles[(x + y) % 2 == 0 ? fTileIdx : (fTileIdx == 0 ? 1 : fTileIdx)]);
                    }
                }
            }
        }

        private void SpawnAllStationsAndPortals()
        {
            // --- FLOOR 1 (Ground Floor) ---
            CreateStation<CashierStation>("CA1_Station", FloorZoneId.Floor1, 27, 11, new Vector2(4, 1.5f), DesignPalette.Red, Department.Counter, StationCode.CA1, "CA 1");
            CreateStation<CashierStation>("CA2_Station", FloorZoneId.Floor1, 31, 11, new Vector2(4, 1.5f), DesignPalette.Red, Department.Counter, StationCode.CA2, "CA 2");
            CreateStation<TakeHomeStation>("TakeHome_Station", FloorZoneId.Floor1, 34, 11, new Vector2(2.5f, 1.5f), DesignPalette.RedDark, Department.Counter, StationCode.TakeHome, "TAKE HOME");
            CreateStation<SodaStation>("Soda_Station", FloorZoneId.Floor1, 24, 11, new Vector2(2.2f, 1.5f), DesignPalette.MintDark, Department.Counter, StationCode.Soda, "SODA");
            CreateStation<CounterCoordinationStation>("CC_Station", FloorZoneId.Floor1, 25, 13, new Vector2(2f, 1.4f), DesignPalette.Red, Department.Counter, StationCode.CC, "CC");
            CreateStation<CounterVerifyCPStation>("CP_Station", FloorZoneId.Floor1, 30, 14, new Vector2(3f, 1.4f), DesignPalette.GoldDark, Department.Counter, StationCode.CP, "CP");

            CreateStation<FillSauceStation>("Sauce_F1", FloorZoneId.Floor1, 21, 13, new Vector2(2.2f, 2f), DesignPalette.Red, Department.Dining, StationCode.DiningGround, "FILL SAUCE");
            CreateStation<WashSinkStation>("Sink_F1", FloorZoneId.Floor1, 3, 22, new Vector2(2.5f, 2f), DesignPalette.GoldDark, Department.Dining, StationCode.DiningGround, "SINK F1");
            var dw1 = CreateStation<DumbwaiterStation>("Service_F1", FloorZoneId.Floor1, 8, 24, new Vector2(3f, 1.8f), DesignPalette.GoldDark, Department.Dining, StationCode.DiningGround, "SERVICE STATION");
            dw1.isUpperLanding = false;

            CreateTable("Table8p_F1", FloorZoneId.Floor1, 13, 9, new Vector2(4.2f, 4.8f), 8);
            CreateTable("Booth1_F1", FloorZoneId.Floor1, 9, 3, new Vector2(2f, 2f), 4);
            CreateTable("Booth2_F1", FloorZoneId.Floor1, 17, 3, new Vector2(2f, 2f), 4);
            CreateTable("Booth3_F1", FloorZoneId.Floor1, 25, 3, new Vector2(2f, 2f), 4);

            // --- KITCHEN (Ground Floor One-Way) ---
            CreateStation<FreezerFIFOStation>("WalkIn_Freezer", FloorZoneId.Kitchen, 4, 28, new Vector2(4f, 3.5f), DesignPalette.MintDark, Department.Kitchen, StationCode.BackUp, "WALK-IN FREEZER");
            CreateStation<StaffRoomStation>("StaffRoom", FloorZoneId.Kitchen, 4, 20, new Vector2(4f, 2.5f), DesignPalette.Locked, Department.Kitchen, StationCode.BackUp, "STAFF ROOM (3 Lockers)", allowAny: true);
            CreateStation<BreakerPanelStation>("BreakerPanel", FloorZoneId.Kitchen, 15, 22, new Vector2(7f, 1.6f), DesignPalette.RedDark, Department.Kitchen, StationCode.BackUp, "BREAKER PANEL (Pull <->)", allowAny: true);
            CreateStation<WashSinkStation>("Sink_3Bay", FloorZoneId.Kitchen, 16, 29, new Vector2(5f, 2f), DesignPalette.Muted, Department.Kitchen, StationCode.BackUp, "3-BAY SINK + DISHWASHER");

            var hold = CreateStation<HoldingCabinetStation>("BackUp_Holding", FloorZoneId.Kitchen, 11, 29, new Vector2(2.6f, 2f), DesignPalette.Mint, Department.Kitchen, StationCode.BackUp, "BACK UP HOLDING");
            var fryer1 = CreateStation<PressureFryerStation>("Fryer_Line", FloorZoneId.Kitchen, 40, 16, new Vector2(3.5f, 5f), DesignPalette.Red, Department.Kitchen, StationCode.Fryman, "FRYER 1-4");
            fryer1.linkedHolding = hold;

            var pantry = CreateStation<PantryPrepStation>("Pantry_Stoves", FloorZoneId.Kitchen, 27, 16, new Vector2(3.2f, 3.2f), DesignPalette.RedDark, Department.Kitchen, StationCode.Pantry, "PANTRY / NOODLE STOVE");
            pantry.producedDish = MenuItemType.SunnyPasta;
            pantry.checksHDT = true;

            var rice = CreateStation<PantryPrepStation>("RiceBurger_Prep", FloorZoneId.Kitchen, 33, 17, new Vector2(2.6f, 4f), DesignPalette.MintDark, Department.Kitchen, StationCode.RiceBurger, "RICE / BURGER PREP");
            rice.producedDish = MenuItemType.ChickRiceBurger;

            var fries = CreateStation<PantryPrepStation>("Fries_SmallFryer", FloorZoneId.Kitchen, 33, 24, new Vector2(3f, 2.5f), DesignPalette.GoldDark, Department.Kitchen, StationCode.Fries, "FRIES / SMALL FRYER");
            fries.producedDish = MenuItemType.FriesSoda;

            var pc = CreateStation<PassThroughPCStation>("PassThrough_PC", FloorZoneId.Kitchen, 35, 3, new Vector2(9f, 1.4f), DesignPalette.Gold, Department.Kitchen, StationCode.PC, "PC PASS-THROUGH (GS)");
            pc.holdingCabinet = hold;

            // --- FLOOR 2 (Upper Floor) ---
            CreateStation<FillSauceStation>("Sauce_F2", FloorZoneId.Floor2, 11, 18, new Vector2(2.2f, 1.6f), DesignPalette.Red, Department.Dining, StationCode.DiningUpper, "FILL SAUCE F2");
            var dw2 = CreateStation<DumbwaiterStation>("Service_F2", FloorZoneId.Floor2, 21, 22, new Vector2(3.2f, 3f), DesignPalette.GoldDark, Department.Dining, StationCode.DiningUpper, "SERVICE STATION F2");
            dw2.isUpperLanding = true;
            CreateStation<WashSinkStation>("Sink_F2", FloorZoneId.Floor2, 21, 17, new Vector2(3.2f, 2f), DesignPalette.GoldDark, Department.Dining, StationCode.DiningUpper, "SINK F2");

            CreateTable("Table8p_F2", FloorZoneId.Floor2, 22, 9, new Vector2(6f, 3f), 8);
            CreateTable("Booth1_F2", FloorZoneId.Floor2, 23, 3, new Vector2(2f, 2f), 4);
            CreateTable("Booth2_F2", FloorZoneId.Floor2, 31, 3, new Vector2(2f, 2f), 4);
            CreateTable("Booth3_F2", FloorZoneId.Floor2, 39, 3, new Vector2(2f, 2f), 4);

            // --- DRY STORAGE & PARTY ROOM ---
            CreateStation<DryStorageRackStation>("DryRack_Island", FloorZoneId.DryStorage, 9, 11, new Vector2(2f, 7f), DesignPalette.MintDark, Department.Kitchen, StationCode.BackUp, "DRY GOODS RACK (FIFO)");
            var partyCtrl = CreateStation<PartyRoomController>("PartyRoom_Panel", FloorZoneId.PartyRoom, 20, 19, new Vector2(4.2f, 3.6f), DesignPalette.GoldDark, Department.Counter, StationCode.CC, "LOVE TABLE / PARTY LAYOUT", allowAny: true);
            BuildPartyTables(partyCtrl);

            // --- PORTALS ---
            CreatePortal("Portal_F1_To_F2", FloorZoneId.Floor1, 18, 17, new Vector2(2.4f, 4.5f), FloorZoneId.Floor2, TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Floor2, 16, 14), "STAIR ^ FLOOR 2", false);
            CreatePortal("Portal_F2_To_F1", FloorZoneId.Floor2, 16, 22, new Vector2(2.4f, 4f), FloorZoneId.Floor1, TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Floor1, 18, 12), "STAIR v FLOOR 1", false);
            CreatePortal("Portal_F1_To_Kitchen", FloorZoneId.Floor1, 30, 21, new Vector2(7f, 4f), FloorZoneId.Kitchen, TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Kitchen, 19, 6), "KITCHEN ZONE", false);
            CreatePortal("Portal_Kitchen_To_F1", FloorZoneId.Kitchen, 19, 2, new Vector2(5f, 2f), FloorZoneId.Floor1, TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Floor1, 30, 17), "TO COUNTER (Floor 1)", false);
            CreatePortal("Portal_F2_To_Dry", FloorZoneId.Floor2, 24, 28, new Vector2(2f, 2f), FloorZoneId.DryStorage, TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.DryStorage, 29, 13), "DRY STORAGE DOOR", true);
            CreatePortal("Portal_Dry_To_F2", FloorZoneId.DryStorage, 32, 13, new Vector2(2f, 3f), FloorZoneId.Floor2, TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Floor2, 26, 27), "DOOR 1 (KEY)", true);
            CreatePortal("Portal_F2_To_Party", FloorZoneId.Floor2, 33, 18, new Vector2(2.2f, 2.2f), FloorZoneId.PartyRoom, TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.PartyRoom, 6, 18), "PARTY DOOR ->", false);
            CreatePortal("Portal_Party_To_F2", FloorZoneId.PartyRoom, 2, 18, new Vector2(2f, 3f), FloorZoneId.Floor2, TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Floor2, 30, 18), "<- FLOOR 2", false);

            // Zone banners for immediate visual orientation
            SpawnZoneBanner("ZoneBanner_Counter", FloorZoneId.Floor1, 29, 17, "COUNTER ZONE", DesignPalette.Red);
            SpawnZoneBanner("ZoneBanner_DiningF1", FloorZoneId.Floor1, 13, 19, "DINING HALL (F1)", DesignPalette.Gold);
            SpawnZoneBanner("ZoneBanner_Kitchen", FloorZoneId.Kitchen, 24, 28, "KITCHEN ZONE (ONE-WAY)", DesignPalette.Mint);
            SpawnZoneBanner("ZoneBanner_DiningF2", FloorZoneId.Floor2, 20, 27, "UPPER FLOOR (F2)", DesignPalette.Gold);
            SpawnZoneBanner("ZoneBanner_Dry", FloorZoneId.DryStorage, 18, 19, "DRY STORAGE", DesignPalette.Mint);
            SpawnZoneBanner("ZoneBanner_Party", FloorZoneId.PartyRoom, 13, 24, "KIDS PARTY ROOM", DesignPalette.Gold);
        }

        private void SpawnZoneBanner(string name, FloorZoneId zone, int lx, int ly, string text, Color col)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            Vector2 pos = TilemapWorldRegistry.ZoneCellToWorld(zone, lx, ly);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);
            var tmp = go.AddComponent<TextMeshPro>();
            tmp.font = UIPanelStyles.GetPixelFont();
            tmp.text = text;
            tmp.fontSize = 6.5f;
            tmp.color = col;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.sortingOrder = 15;
            var rect = tmp.GetComponent<RectTransform>();
            if (rect != null) rect.sizeDelta = new Vector2(18f, 2.5f);
        }

        private void BuildPartyTables(PartyRoomController ctrl)
        {
            for (int i = 0; i < 3; i++)
            {
                var std = CreateVisualBox($"Party_Std_{i}", TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.PartyRoom, 6, 6 + i * 4), new Vector2(3.2f, 1.6f), DesignPalette.GoldDark, "Std Table");
                ctrl.standardTables.Add(std);
            }
            for (int i = 0; i < 5; i++)
            {
                var u = CreateVisualBox($"Party_U_{i}", TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.PartyRoom, 9 + i * 2, 6), new Vector2(1.6f, 1.6f), DesignPalette.Red, "U");
                u.SetActive(false);
                ctrl.uShapeTables.Add(u);
            }
        }

        private T CreateStation<T>(string objName, FloorZoneId zone, int lx, int ly, Vector2 size, Color col, Department dept, StationCode code, string title, bool allowAny = false) where T : StationBase
        {
            Vector2 pos = TilemapWorldRegistry.ZoneCellToWorld(zone, lx, ly);
            var go = CreateVisualBox(objName, pos, size, col, title);
            var col2d = go.AddComponent<BoxCollider2D>();
            col2d.size = size;
            col2d.isTrigger = true;
            var st = go.AddComponent<T>();
            st.stationTitle = title;
            st.requiredDept = dept;
            st.stationCode = code;
            st.floorZone = zone;
            st.allowAnyDepartment = allowAny;
            return st;
        }

        private void CreateTable(string objName, FloorZoneId zone, int lx, int ly, Vector2 size, int seats)
        {
            var dt = CreateStation<DiningTableStation>(objName, zone, lx, ly, size, DesignPalette.GoldDark, Department.Dining,
                zone == FloorZoneId.Floor2 ? StationCode.DiningUpper : StationCode.DiningGround, $"Table ({seats}p)");
            dt.seatCapacity = seats;
        }

        private void CreatePortal(string objName, FloorZoneId srcZone, int lx, int ly, Vector2 size, FloorZoneId dstZone, Vector2 dstSpawn, string label, bool needsKey)
        {
            Vector2 pos = TilemapWorldRegistry.ZoneCellToWorld(srcZone, lx, ly);
            var go = CreateVisualBox(objName, pos, size, DesignPalette.Muted, label);
            foreach (var sr in go.GetComponentsInChildren<SpriteRenderer>())
                sr.sortingOrder -= 6;
            var box = go.AddComponent<BoxCollider2D>();
            box.size = size;
            box.isTrigger = true;
            var portal = go.AddComponent<FloorPortal>();
            portal.sourceZone = srcZone;
            portal.targetZone = dstZone;
            portal.targetWorldSpawn = dstSpawn;
            portal.requiresKey = needsKey;
            portal.labelText = label;
        }

        private Material GetUnlitSpriteMaterial()
        {
            if (_unlitMat != null) return _unlitMat;
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default") ?? Shader.Find("Sprites/Default");
            if (shader != null) _unlitMat = new Material(shader);
            return _unlitMat;
        }
        private Material _unlitMat;

        private GameObject CreateVisualBox(string objName, Vector2 pos, Vector2 size, Color col, string label)
        {
            var go = new GameObject(objName);
            go.transform.SetParent(transform, false);
            go.transform.position = new Vector3(pos.x, pos.y, 0f);

            var mat = GetUnlitSpriteMaterial();

            var borderGo = new GameObject("Frame");
            borderGo.transform.SetParent(go.transform, false);
            var bsr = borderGo.AddComponent<SpriteRenderer>();
            bsr.sprite = _whiteTileSprite;
            bsr.color = DesignPalette.Ink;
            if (mat != null) bsr.sharedMaterial = mat;
            bsr.sortingOrder = -1;
            borderGo.transform.localScale = new Vector3(size.x + 0.18f, size.y + 0.18f, 1f);

            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(go.transform, false);
            var fsr = fillGo.AddComponent<SpriteRenderer>();
            fsr.sprite = _whiteTileSprite;
            fsr.color = col;
            if (mat != null) fsr.sharedMaterial = mat;
            fsr.sortingOrder = 0;
            fillGo.transform.localScale = new Vector3(size.x, size.y, 1f);

            if (!string.IsNullOrEmpty(label))
            {
                var lblGo = new GameObject("Label");
                lblGo.transform.SetParent(go.transform, false);
                lblGo.transform.localPosition = new Vector3(0f, 0f, -0.05f);
                var tmp = lblGo.AddComponent<TextMeshPro>();
                tmp.font = UIPanelStyles.GetPixelFont();
                tmp.text = label;
                tmp.fontSize = 3.2f;
                tmp.color = DesignPalette.Cream;
                tmp.alignment = TextAlignmentOptions.Center;
                tmp.sortingOrder = 12;
                var rt = tmp.GetComponent<RectTransform>();
                if (rt != null) rt.sizeDelta = new Vector2(Mathf.Max(3.6f, size.x + 1.5f), 1.4f);
            }

            return go;
        }

        private void SpawnPlayerAndAICrew()
        {
            // Player StaffAgent
            var pGo = new GameObject("PlayerAgent");
            pGo.transform.SetParent(transform, false);
            Vector2 initSpawn = TilemapWorldRegistry.Instance != null
                ? TilemapWorldRegistry.Instance.GetZoneDefaultSpawn(FloorZoneId.Floor1)
                : TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Floor1, 27, 13);
            pGo.transform.position = new Vector3(initSpawn.x, initSpawn.y, 0f);
            var pCol = pGo.AddComponent<CircleCollider2D>();
            pCol.radius = 0.42f;
            var psr = pGo.AddComponent<SpriteRenderer>();
            psr.sortingOrder = 4;
            pGo.AddComponent<CrewSpriteController>();
            var player = pGo.AddComponent<StaffAgent>();
            pGo.AddComponent<PlayerController2D>();
            player.ConfigureRole(Department.Counter, StationCode.CA1, DailyDutyType.None, true);
            player.WarpTo(initSpawn);
            GameManager.Instance?.RegisterCrew(player, true);

            if (Camera.main != null && Camera.main.GetComponent<CameraConfinerController>() is { } camCtrl)
                camCtrl.target = pGo.transform;

            // Autonomous AI Crew Agents covering all 3 departments across both floors
            var roster = new[]
            {
                ("AI_TakeHome_CP", Department.Counter, StationCode.TakeHome, FloorZoneId.Floor1, 29, 13),
                ("AI_Dining_F1", Department.Dining, StationCode.DiningGround, FloorZoneId.Floor1, 14, 15),
                ("AI_Dining_F2", Department.Dining, StationCode.DiningUpper, FloorZoneId.Floor2, 19, 14),
                ("AI_Fryman", Department.Kitchen, StationCode.Fryman, FloorZoneId.Kitchen, 37, 18),
                ("AI_Pantry", Department.Kitchen, StationCode.Pantry, FloorZoneId.Kitchen, 24, 16),
                ("AI_PC", Department.Kitchen, StationCode.PC, FloorZoneId.Kitchen, 34, 6),
            };

            foreach (var (rname, dept, st, z, lx, ly) in roster)
            {
                var botGo = new GameObject(rname);
                botGo.transform.SetParent(transform, false);
                var spawn = TilemapWorldRegistry.ZoneCellToWorld(z, lx, ly);
                botGo.transform.position = new Vector3(spawn.x, spawn.y, 0f);
                var bsr = botGo.AddComponent<SpriteRenderer>();
                bsr.sortingOrder = 4;
                botGo.AddComponent<CrewSpriteController>();
                var agent = botGo.AddComponent<StaffAgent>();
                botGo.AddComponent<AICrewBrain>();
                agent.ConfigureRole(dept, st, DailyDutyType.None, false);
                agent.CurrentZone = z;
                GameManager.Instance?.RegisterCrew(agent, false);
            }
        }
    }
}
