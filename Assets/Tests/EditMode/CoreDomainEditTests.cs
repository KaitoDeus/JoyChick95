using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace JoyChick95.Tests.EditMode
{
    public class CoreDomainEditTests
    {
        [Test]
        public void CounterAndKitchenAlwaysStartOnGroundFloor()
        {
            Assert.AreEqual(FloorZoneId.Floor1, LocalizationService.StartingFloorFor(Department.Counter, StationCode.CA1));
            Assert.AreEqual(FloorZoneId.Floor1, LocalizationService.StartingFloorFor(Department.Counter, StationCode.CP));
            Assert.AreEqual(FloorZoneId.Kitchen, LocalizationService.StartingFloorFor(Department.Kitchen, StationCode.Fryman));
            Assert.AreEqual(FloorZoneId.Kitchen, LocalizationService.StartingFloorFor(Department.Kitchen, StationCode.BackUp));
            Assert.AreEqual(FloorZoneId.Floor1, LocalizationService.StartingFloorFor(Department.Dining, StationCode.DiningGround));
            Assert.AreEqual(FloorZoneId.Floor2, LocalizationService.StartingFloorFor(Department.Dining, StationCode.DiningUpper));
        }

        [Test]
        public void KeybindManagerAutoSwapsAndBlocksReservedKeys()
        {
            var kb = new KeybindManager();
            Assert.IsFalse(kb.TryRebind(KeyActionId.Interact, true, KeyCode.Tab, out _, out _));
            Assert.IsFalse(kb.TryRebind(KeyActionId.MoveUp, true, KeyCode.Alpha1, out _, out _));

            bool ok = kb.TryRebind(KeyActionId.MoveUp, true, KeyCode.E, out bool swapped, out _);
            Assert.IsTrue(ok);
            Assert.IsTrue(swapped);
            Assert.AreEqual(KeyCode.E, kb.Current.moveUp.primary);
            Assert.AreEqual(KeyCode.W, kb.Current.interact.primary);
        }

        [Test]
        public void GridPathfinderBuildsMultiFloorRouteBetweenFloor1AndFloor2()
        {
            var go = new GameObject("TempReg");
            var reg = go.AddComponent<TilemapWorldRegistry>();
            reg.InitializePathfinderGraph();

            Vector2 f1 = TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Floor1, 12, 14);
            Vector2 f2 = TilemapWorldRegistry.ZoneCellToWorld(FloorZoneId.Floor2, 18, 12);
            bool ok = reg.Pathfinder.TryBuildRoute(FloorZoneId.Floor1, f1, FloorZoneId.Floor2, f2, out var steps);

            Assert.IsTrue(ok);
            Assert.Greater(steps.Count, 2);
            Object.DestroyImmediate(go);
        }

        [Test]
        public void SaveServiceRoundTripsJsonAndUnlockFlags()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), "jc95_edit_save_test.json");
            if (File.Exists(tempFile)) File.Delete(tempFile);

            var data = new GameSaveData
            {
                totalCashVnd = 350000,
                bestOverallFsc = 92,
                managerUnlocked = true,
                language = "en"
            };
            data.keybinds.interact.primary = KeyCode.F;

            SaveService.Save(data, tempFile);
            var loaded = SaveService.Load(tempFile);

            Assert.AreEqual(350000, loaded.totalCashVnd);
            Assert.AreEqual(92, loaded.bestOverallFsc);
            Assert.IsTrue(loaded.managerUnlocked);
            Assert.AreEqual("en", loaded.language);
            Assert.AreEqual(KeyCode.F, loaded.keybinds.interact.primary);
            File.Delete(tempFile);
        }

        [Test]
        public void ManagerAgentInheritsAllFourDepartmentPermissions()
        {
            var mgrGo = new GameObject("Mgr");
            mgrGo.AddComponent<Rigidbody2D>();
            var mgr = mgrGo.AddComponent<ManagerAgent>();
            mgr.ConfigureRole(Department.Management, StationCode.CA1, DailyDutyType.None, true);

            Assert.IsTrue(mgr.CanOperateDepartment(Department.Counter));
            Assert.IsTrue(mgr.CanOperateDepartment(Department.Dining));
            Assert.IsTrue(mgr.CanOperateDepartment(Department.Kitchen));
            Assert.IsTrue(mgr.CanOperateDepartment(Department.Management));
            Object.DestroyImmediate(mgrGo);
        }
    }
}
