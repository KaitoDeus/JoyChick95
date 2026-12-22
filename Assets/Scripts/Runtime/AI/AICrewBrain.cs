using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    /// <summary>
    /// Autonomous AI Crew controller: claims tasks atomically via TaskQueueManager,
    /// navigates multi-floor corridors & stairs using GridPathfinder2D (A*),
    /// interacts with real StationBase objects, and benefits from nearby Manager Aura.
    /// </summary>
    [RequireComponent(typeof(StaffAgent))]
    public class AICrewBrain : MonoBehaviour
    {
        private StaffAgent _agent;
        private StoreTask _activeTask;
        private readonly List<(FloorZoneId zone, Vector2 pos, bool isTeleport)> _route = new();
        private int _routeIdx;
        private float _thinkTimer;
        private float _workTimer;

        private void Awake()
        {
            _agent = GetComponent<StaffAgent>();
        }

        private void Update()
        {
            if (_agent == null || _agent.isPlayerControlled) return;
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsShiftRunning || gm.IsPaused)
            {
                _agent.MoveByVelocity(Vector2.zero, 1f, Time.deltaTime);
                return;
            }

            float dt = Time.deltaTime;
            float auraMult = gm.GetAuraMultiplierFor(_agent.transform.position);

            if (_workTimer > 0f)
            {
                _workTimer -= dt * auraMult;
                _agent.MoveByVelocity(Vector2.zero, auraMult, dt);
                if (_workTimer <= 0f) FinishCurrentTask();
                return;
            }

            if (_activeTask == null)
            {
                _thinkTimer -= dt;
                if (_thinkTimer <= 0f)
                {
                    _thinkTimer = 0.45f;
                    TryAcquireNextTask();
                }
                _agent.MoveByVelocity(Vector2.zero, auraMult, dt);
                return;
            }

            FollowRoute(auraMult, dt);
        }

        private void TryAcquireNextTask()
        {
            var tqm = TaskQueueManager.Instance;
            var reg = TilemapWorldRegistry.Instance;
            if (tqm == null || reg == null) return;

            if (tqm.TryClaimTask(_agent, out var task))
            {
                _activeTask = task;
                _route.Clear();
                _routeIdx = 0;

                if (!reg.Pathfinder.TryBuildRoute(_agent.CurrentZone, _agent.transform.position, task.zone, task.worldPos, out var built))
                {
                    tqm.ReleaseTask(task);
                    _activeTask = null;
                    return;
                }
                _route.AddRange(built);
            }
        }

        private void FollowRoute(float auraMult, float dt)
        {
            if (_routeIdx >= _route.Count)
            {
                _agent.MoveByVelocity(Vector2.zero, auraMult, dt);
                _workTimer = 0.4f;
                return;
            }

            var step = _route[_routeIdx];
            if (step.isTeleport)
            {
                _agent.transform.position = new Vector3(step.pos.x, step.pos.y, 0f);
                _agent.CurrentZone = step.zone;
                _routeIdx++;
                return;
            }

            Vector2 toTarget = step.pos - (Vector2)_agent.transform.position;
            if (toTarget.magnitude <= 0.2f)
            {
                _routeIdx++;
                if (_routeIdx >= _route.Count)
                {
                    _agent.MoveByVelocity(Vector2.zero, auraMult, dt);
                    _workTimer = 0.35f;
                }
                return;
            }

            _agent.MoveByVelocity(toTarget, auraMult, dt);
        }

        private void FinishCurrentTask()
        {
            if (_activeTask == null) return;
            if (_activeTask.targetStation != null && _activeTask.targetStation.CanInteract(_agent))
            {
                _activeTask.targetStation.Interact(_agent);
            }
            TaskQueueManager.Instance?.CompleteTask(_activeTask);
            _activeTask = null;
            _route.Clear();
        }
    }
}
