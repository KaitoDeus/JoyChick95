using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    public enum StoreTaskType
    {
        GreetAndTakeOrder,
        PrepSodaDrink,
        PackTakeHome,
        CheckCounterCC,
        VerifyPassThroughCP,
        FryChickenBatch,
        CookSideDish,
        CheckQualityPC,
        RestockBackUpFIFO,
        ClearDirtyTable,
        RefillSauce,
        TransferDumbwaiter
    }

    public class StoreTask
    {
        public int taskId;
        public StoreTaskType taskType;
        public Department requiredDept;
        public StationCode preferredStation;
        public FloorZoneId zone;
        public Vector2 worldPos;
        public IInteractable targetStation;
        public OrderTicket linkedTicket;
        public bool isClaimed;
        public StaffAgent claimedBy;
        public float priority = 1f;
    }

    /// <summary>
    /// Atomic task dispatcher matching StaffAgent permissions/stations and locking isClaimed = true
    /// so duplicate AI Crew never walk to the same dirty table or ticket (BR-08).
    /// </summary>
    public class TaskQueueManager : MonoBehaviour
    {
        public static TaskQueueManager Instance { get; private set; }

        private int _nextTaskId = 1;
        public readonly List<StoreTask> Queue = new();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public StoreTask EnqueueTask(
            StoreTaskType type,
            Department dept,
            StationCode station,
            FloorZoneId zone,
            Vector2 pos,
            IInteractable target,
            OrderTicket ticket = null,
            float priority = 1f)
        {
            // Avoid duplicate un-claimed identical station+ticket tasks
            foreach (var existing in Queue)
            {
                if (existing.taskType == type && existing.targetStation == target && existing.linkedTicket == ticket)
                    return existing;
            }

            var t = new StoreTask
            {
                taskId = _nextTaskId++,
                taskType = type,
                requiredDept = dept,
                preferredStation = station,
                zone = zone,
                worldPos = pos,
                targetStation = target,
                linkedTicket = ticket,
                priority = priority
            };
            Queue.Add(t);
            return t;
        }

        public bool TryClaimTask(StaffAgent agent, out StoreTask claimed)
        {
            claimed = null;
            if (agent == null) return false;

            StoreTask best = null;
            float bestScore = float.MinValue;

            foreach (var t in Queue)
            {
                if (t.isClaimed) continue;
                if (!agent.CanOperateDepartment(t.requiredDept)) continue;

                float score = t.priority;
                if (t.preferredStation == agent.primaryStation) score += 5f;
                if (t.zone == agent.CurrentZone) score += 2f;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = t;
                }
            }

            if (best == null) return false;
            best.isClaimed = true;
            best.claimedBy = agent;
            claimed = best;
            return true;
        }

        public void CompleteTask(StoreTask task)
        {
            if (task == null) return;
            Queue.Remove(task);
        }

        public void ReleaseTask(StoreTask task)
        {
            if (task == null) return;
            task.isClaimed = false;
            task.claimedBy = null;
        }
    }
}
