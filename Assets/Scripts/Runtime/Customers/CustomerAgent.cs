using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    /// <summary>
    /// Authentic Customer NPC driving queues, patience timers, angry walkouts,
    /// multi-floor dining table seating via GridPathfinder2D (A*), eating, and table dirtying.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class CustomerAgent : MonoBehaviour
    {
        public string groupName = "Guest";
        public MenuItemSO desiredDish;
        public bool isTakeHome;
        public FloorZoneId preferredFloor = FloorZoneId.Floor1;
        public CustomerState state = CustomerState.Entering;
        public float patienceRemaining = 48f;
        public float maxPatience = 48f;
        public FloorZoneId currentZone = FloorZoneId.Floor1;

        public DiningTableStation assignedTable;
        public OrderTicket activeTicket;

        private Rigidbody2D _rb;
        private CrewSpriteController _spriteCtrl;
        private readonly List<(FloorZoneId zone, Vector2 pos, bool isTeleport)> _route = new();
        private int _routeIdx;
        private float _eatTimer;
        private bool _orderSubmitted;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _spriteCtrl = GetComponentInChildren<CrewSpriteController>();
        }

        public void Initialize(MenuItemSO dish, bool takeHome, FloorZoneId targetFloor, string spriteKey, float patienceSec)
        {
            desiredDish = dish;
            isTakeHome = takeHome;
            preferredFloor = targetFloor;
            patienceRemaining = patienceSec;
            maxPatience = patienceSec;
            _spriteCtrl?.LoadSheet($"Art/Sprites/Customers/{spriteKey}");

            var reg = TilemapWorldRegistry.Instance;
            if (reg != null)
            {
                Vector2 queuePos = UnityEngine.Random.value > 0.45f ? reg.Floor1CounterQueueCA1 : reg.Floor1CounterQueueCA2;
                SetRoute(FloorZoneId.Floor1, queuePos);
            }
        }

        private void SetRoute(FloorZoneId targetZone, Vector2 targetPos)
        {
            _route.Clear();
            _routeIdx = 0;
            var reg = TilemapWorldRegistry.Instance;
            if (reg != null && reg.Pathfinder.TryBuildRoute(currentZone, transform.position, targetZone, targetPos, out var built))
                _route.AddRange(built);
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || !gm.IsShiftRunning || gm.IsPaused)
            {
                if (_rb != null) _rb.linearVelocity = Vector2.zero;
                return;
            }

            float dt = Time.deltaTime;
            switch (state)
            {
                case CustomerState.Entering:
                    if (AdvanceRoute(3.6f, dt))
                    {
                        state = CustomerState.QueuingAtCounter;
                        if (!_orderSubmitted)
                        {
                            _orderSubmitted = true;
                            gm.NotifyCustomerQueued(this);
                        }
                    }
                    break;

                case CustomerState.QueuingAtCounter:
                case CustomerState.WaitingOrder:
                    patienceRemaining -= dt * gm.PatienceDrainMultiplier(preferredFloor);
                    _rb.linearVelocity = Vector2.zero;
                    _spriteCtrl?.SetFacing(FacingDir.Up, false, dt);
                    if (patienceRemaining <= 0f)
                    {
                        TriggerAngryWalkout();
                    }
                    break;

                case CustomerState.WalkingToSeat:
                    if (AdvanceRoute(3.8f, dt))
                    {
                        state = CustomerState.Eating;
                        _eatTimer = UnityEngine.Random.Range(11f, 16f);
                        _rb.linearVelocity = Vector2.zero;
                    }
                    break;

                case CustomerState.Eating:
                    _eatTimer -= dt;
                    _rb.linearVelocity = Vector2.zero;
                    _spriteCtrl?.SetFacing(FacingDir.Down, false, dt);
                    if (_eatTimer <= 0f)
                    {
                        FinishDiningAndDirtyTable();
                    }
                    break;

                case CustomerState.Leaving:
                case CustomerState.AngryWalkout:
                    if (AdvanceRoute(state == CustomerState.AngryWalkout ? 5.2f : 3.8f, dt))
                    {
                        Destroy(gameObject);
                    }
                    break;
            }
        }

        public void OnOrderPlaced(OrderTicket ticket)
        {
            activeTicket = ticket;
            state = CustomerState.WaitingOrder;
            patienceRemaining = Mathf.Max(patienceRemaining, 38f);
        }

        public void OnOrderDelivered(DiningTableStation openTable = null)
        {
            if (isTakeHome || openTable == null)
            {
                state = CustomerState.Leaving;
                SetRoute(FloorZoneId.Floor1, TilemapWorldRegistry.Instance.Floor1Entrance);
                return;
            }

            assignedTable = openTable;
            assignedTable.SetState(TableState.Occupied);
            state = CustomerState.WalkingToSeat;
            SetRoute(assignedTable.floorZone, assignedTable.InteractPoint);
        }

        private void FinishDiningAndDirtyTable()
        {
            if (assignedTable != null)
            {
                assignedTable.SetState(TableState.Dirty);
                assignedTable = null;
            }
            state = CustomerState.Leaving;
            SetRoute(FloorZoneId.Floor1, TilemapWorldRegistry.Instance.Floor1Entrance);
        }

        public void TriggerAngryWalkout()
        {
            if (state == CustomerState.AngryWalkout) return;
            state = CustomerState.AngryWalkout;
            if (activeTicket != null) GameManager.Instance?.KDS.CancelTicket(activeTicket);
            if (assignedTable != null && assignedTable.State == TableState.Reserved)
                assignedTable.SetState(TableState.Ready);
            GameManager.Instance?.ApplyServicePenalty(5, LocalizationService.Pick("Khách chờ quá lâu bỏ đi (-5 điểm S)!", "Customer walked out (-5 S Score)!"));
            AudioManager.Instance?.PlaySfx("sfx_alarm");
            SetRoute(FloorZoneId.Floor1, TilemapWorldRegistry.Instance.Floor1Entrance);
        }

        private bool AdvanceRoute(float speed, float dt)
        {
            if (_routeIdx >= _route.Count)
            {
                _rb.linearVelocity = Vector2.zero;
                _spriteCtrl?.SetFacing(FacingDir.Down, false, dt);
                return true;
            }

            var step = _route[_routeIdx];
            if (step.isTeleport)
            {
                transform.position = new Vector3(step.pos.x, step.pos.y, 0f);
                currentZone = step.zone;
                _routeIdx++;
                return false;
            }

            Vector2 toTarget = step.pos - (Vector2)transform.position;
            if (toTarget.magnitude <= 0.22f)
            {
                _routeIdx++;
                return _routeIdx >= _route.Count;
            }

            Vector2 n = toTarget.normalized;
            _rb.linearVelocity = n * speed;
            FacingDir dir = Mathf.Abs(n.x) >= Mathf.Abs(n.y)
                ? (n.x > 0 ? FacingDir.Right : FacingDir.Left)
                : (n.y > 0 ? FacingDir.Up : FacingDir.Down);
            _spriteCtrl?.SetFacing(dir, true, dt);
            return false;
        }
    }
}
