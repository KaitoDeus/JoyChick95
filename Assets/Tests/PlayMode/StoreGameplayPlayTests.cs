using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace JoyChick95.Tests.PlayMode
{
    public class StoreGameplayPlayTests
    {
        [UnityTest]
        public IEnumerator ShiftBootstrapSpawnsWorldKdsAndAtomicTaskQueue()
        {
            var camGo = new GameObject("Main Camera", typeof(Camera));
            camGo.tag = "MainCamera";
            var bootGo = new GameObject("Bootstrap", typeof(GameBootstrap));

            yield return null;

            var gm = GameManager.Instance;
            Assert.IsNotNull(gm);
            gm.StartShift(Department.Kitchen, StationCode.Fryman);

            yield return null;

            Assert.AreEqual(ShiftPhase.OpeningPrep, gm.CurrentPhase);
            Assert.AreEqual(FloorZoneId.Kitchen, gm.PlayerAgent.CurrentZone);
            Assert.GreaterOrEqual(gm.AllStations.Count, 18);

            // Spawn a customer and verify table dirty -> TaskQueueManager claim uniqueness
            var guest = gm.SpawnCustomer(false);
            Assert.IsNotNull(guest);

            var upperTable = gm.FindOpenTable(FloorZoneId.Floor2);
            Assert.IsNotNull(upperTable);
            upperTable.SetState(TableState.Dirty);
            Assert.IsTrue(gm.HasDirtyUpperDining());

            var diningBot1 = gm.AllCrew.Find(c => !c.isPlayerControlled && c.assignedDept == Department.Dining);
            var diningBot2 = gm.AllCrew.FindLast(c => !c.isPlayerControlled && c.assignedDept == Department.Dining);
            Assert.IsNotNull(diningBot1);

            bool claimed1 = TaskQueueManager.Instance.TryClaimTask(diningBot1, out var task1);
            Assert.IsTrue(claimed1);
            Assert.IsTrue(task1.isClaimed);

            // A second crew agent must not claim the already-claimed dirty table task!
            if (diningBot2 != null && diningBot2 != diningBot1)
            {
                bool claimed2 = TaskQueueManager.Instance.TryClaimTask(diningBot2, out var task2);
                Assert.IsFalse(claimed2 && task2 == task1);
            }

            Object.Destroy(bootGo);
            Object.Destroy(camGo);
            yield return null;
        }
    }
}
