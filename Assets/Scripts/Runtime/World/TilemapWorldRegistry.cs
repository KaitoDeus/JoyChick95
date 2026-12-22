using System;
using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    [Serializable]
    public struct ZoneBounds
    {
        public FloorZoneId zoneId;
        public Rect worldBounds;
        public Vector2 spawnPoint;
    }

    /// <summary>
    /// Single-Scene multi-floor spatial coordinator: allocates non-overlapping regions for all 5 maps,
    /// builds GridPathfinder2D walkable masks (with >=2-tile walkways), and tracks active camera zone bounds.
    /// </summary>
    public class TilemapWorldRegistry : MonoBehaviour
    {
        public static TilemapWorldRegistry Instance { get; private set; }

        public const int WorldGridWidth = 140;
        public const int WorldGridHeight = 84;

        // Spatial offsets inside single MainStoreScene (FR-SYS-02)
        public static readonly Dictionary<FloorZoneId, RectInt> ZoneTileRects = new()
        {
            [FloorZoneId.Floor1] = new RectInt(0, 0, 40, 28),
            [FloorZoneId.Kitchen] = new RectInt(46, 0, 46, 33),
            [FloorZoneId.Floor2] = new RectInt(0, 38, 48, 33),
            [FloorZoneId.DryStorage] = new RectInt(54, 42, 35, 22),
            [FloorZoneId.PartyRoom] = new RectInt(94, 38, 27, 27),
        };

        public GridPathfinder2D Pathfinder { get; private set; }
        public FloorZoneId ActiveCameraZone { get; private set; } = FloorZoneId.Floor1;

        public Vector2 Floor1Entrance => ZoneCellToWorld(FloorZoneId.Floor1, 33, 2);
        public Vector2 Floor1CounterQueueCA1 => ZoneCellToWorld(FloorZoneId.Floor1, 27, 9);
        public Vector2 Floor1CounterQueueCA2 => ZoneCellToWorld(FloorZoneId.Floor1, 31, 9);
        public Vector2 KitchenFrymanSpawn => ZoneCellToWorld(FloorZoneId.Kitchen, 37, 22);
        public Vector2 Floor2Spawn => ZoneCellToWorld(FloorZoneId.Floor2, 16, 16);
        public Vector2 DryStorageSpawn => ZoneCellToWorld(FloorZoneId.DryStorage, 29, 13);
        public Vector2 PartyRoomSpawn => ZoneCellToWorld(FloorZoneId.PartyRoom, 6, 18);

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            InitializePathfinderGraph();
        }

        public void InitializePathfinderGraph()
        {
            Pathfinder = new GridPathfinder2D(WorldGridWidth, WorldGridHeight, 1f, Vector2.zero);

            // Walkable floor regions (>=2-tile corridors & stairs per AGENTS.md)
            foreach (var kv in ZoneTileRects)
            {
                var r = kv.Value;
                Pathfinder.FillRect(r.x + 1, r.y + 1, r.width - 2, r.height - 2, true);
            }

            // Block solid counters/equipment inside grid while keeping >=2-tile paths open
            // Floor 1 Counter & Kitchen Zone boundary islands
            BlockZoneRect(FloorZoneId.Floor1, 24, 10, 12, 2); // COUNTER ZONE
            BlockZoneRect(FloorZoneId.Floor1, 11, 6, 5, 6);   // 8-Seat table
            // Kitchen cooking blocks
            BlockZoneRect(FloorZoneId.Kitchen, 9, 17, 11, 6); // OFFICE
            BlockZoneRect(FloorZoneId.Kitchen, 25, 11, 4, 14); // Middle noodle stoves
            BlockZoneRect(FloorZoneId.Kitchen, 39, 9, 4, 18); // Frying line
            // Dry Storage racks (with walkable loops around island rack)
            BlockZoneRect(FloorZoneId.DryStorage, 4, 17, 9, 2);
            BlockZoneRect(FloorZoneId.DryStorage, 4, 3, 9, 2);
            BlockZoneRect(FloorZoneId.DryStorage, 8, 7, 2, 8);
            // Party Room perimeter tables
            BlockZoneRect(FloorZoneId.PartyRoom, 18, 17, 5, 4); // LOVE TABLE

            // Cross-zone portal graph (bi-directional Stairs, Staff Door, Kitchen Door, Dry Storage KEY, Party Door)
            RegisterPortalBidirectional(
                FloorZoneId.Floor1, ZoneCellToWorld(FloorZoneId.Floor1, 18, 17),
                FloorZoneId.Floor2, ZoneCellToWorld(FloorZoneId.Floor2, 16, 22),
                ZoneCellToWorld(FloorZoneId.Floor2, 16, 19), ZoneCellToWorld(FloorZoneId.Floor1, 18, 13));

            RegisterPortalBidirectional(
                FloorZoneId.Floor1, ZoneCellToWorld(FloorZoneId.Floor1, 30, 21),
                FloorZoneId.Kitchen, ZoneCellToWorld(FloorZoneId.Kitchen, 19, 4),
                ZoneCellToWorld(FloorZoneId.Kitchen, 19, 2), ZoneCellToWorld(FloorZoneId.Floor1, 30, 17));

            RegisterPortalBidirectional(
                FloorZoneId.Floor2, ZoneCellToWorld(FloorZoneId.Floor2, 24, 28),
                FloorZoneId.DryStorage, ZoneCellToWorld(FloorZoneId.DryStorage, 31, 13),
                ZoneCellToWorld(FloorZoneId.DryStorage, 32, 13), ZoneCellToWorld(FloorZoneId.Floor2, 26, 28));

            RegisterPortalBidirectional(
                FloorZoneId.Floor2, ZoneCellToWorld(FloorZoneId.Floor2, 33, 18),
                FloorZoneId.PartyRoom, ZoneCellToWorld(FloorZoneId.PartyRoom, 4, 18),
                ZoneCellToWorld(FloorZoneId.PartyRoom, 2, 18), ZoneCellToWorld(FloorZoneId.Floor2, 31, 18));
        }

        private void BlockZoneRect(FloorZoneId zone, int lx, int ly, int w, int h)
        {
            var r = ZoneTileRects[zone];
            Pathfinder.FillRect(r.x + lx, r.y + ly, w, h, false);
        }

        private void RegisterPortalBidirectional(
            FloorZoneId zA, Vector2 entryA,
            FloorZoneId zB, Vector2 spawnB,
            Vector2 entryB, Vector2 spawnA)
        {
            Pathfinder.RegisterPortal(zA, zB, entryA, spawnB);
            Pathfinder.RegisterPortal(zB, zA, entryB, spawnA);
        }

        public static Vector2 ZoneCellToWorld(FloorZoneId zone, int localX, int localY)
        {
            var r = ZoneTileRects[zone];
            return new Vector2(r.x + localX + 0.5f, r.y + localY + 0.5f);
        }

        public static Rect GetWorldRect(FloorZoneId zone)
        {
            var r = ZoneTileRects[zone];
            return new Rect(r.x, r.y, r.width, r.height);
        }

        public void SetActiveCameraZone(FloorZoneId zone)
        {
            ActiveCameraZone = zone;
        }

        public Vector2 GetZoneDefaultSpawn(FloorZoneId zone) => zone switch
        {
            FloorZoneId.Kitchen => KitchenFrymanSpawn,
            FloorZoneId.Floor2 => Floor2Spawn,
            FloorZoneId.DryStorage => DryStorageSpawn,
            FloorZoneId.PartyRoom => PartyRoomSpawn,
            _ => ZoneCellToWorld(FloorZoneId.Floor1, 27, 13)
        };
    }
}
