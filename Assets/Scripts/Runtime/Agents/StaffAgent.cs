using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    /// <summary>Core staff agent supporting Player control, AI Crew dispatch, and permission checks.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class StaffAgent : MonoBehaviour
    {
        public string agentName = "Crew";
        public bool isPlayerControlled;
        public Department assignedDept = Department.Counter;
        public StationCode primaryStation = StationCode.CA1;
        public DailyDutyType optionalDailyDuty = DailyDutyType.None;
        public FloorZoneId CurrentZone = FloorZoneId.Floor1;

        public List<Department> allowedDepts = new() { Department.Counter };
        public HeldItemType heldItem = HeldItemType.None;
        public MenuItemType heldDishType = MenuItemType.Crispy95;
        public int heldTicketId = -1;
        public bool uniformEquipped = true;
        public float baseMoveSpeed = 5.4f;
        public bool hasWorkSpeedAura = false;

        protected Rigidbody2D _rb;
        protected CrewSpriteController _spriteCtrl;
        public FacingDir Facing { get; protected set; } = FacingDir.Down;

        protected virtual void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _spriteCtrl = GetComponentInChildren<CrewSpriteController>();
        }

        public void ConfigureRole(Department dept, StationCode station, DailyDutyType duty, bool playerControlled)
        {
            assignedDept = dept;
            primaryStation = station;
            optionalDailyDuty = duty;
            isPlayerControlled = playerControlled;
            allowedDepts = BuildDefaultPermissions(dept);
            hasWorkSpeedAura = dept == Department.Management;

            string key = CrewSpriteController.SpriteKeyForCrew(dept, station);
            _spriteCtrl?.LoadSheet($"Art/Sprites/Crew/{key}");
        }

        public virtual bool CanOperateDepartment(Department dept)
        {
            return allowedDepts != null && allowedDepts.Contains(dept);
        }

        public virtual float EffectiveMoveSpeed(float auraMultiplier = 1f)
        {
            float upgradeMult = GameManager.Instance != null && GameManager.Instance.CrewShoesUpgraded ? 1.15f : 1f;
            return baseMoveSpeed * upgradeMult * auraMultiplier;
        }

        public void WarpTo(Vector2 worldPos)
        {
            transform.position = new Vector3(worldPos.x, worldPos.y, 0f);
            if (_rb != null)
            {
                _rb.position = worldPos;
                _rb.linearVelocity = Vector2.zero;
            }
        }

        public void MoveByVelocity(Vector2 dir, float auraMultiplier, float dt)
        {
            if (dir.sqrMagnitude > 0.001f)
            {
                Vector2 n = dir.normalized;
                Facing = Mathf.Abs(n.x) >= Mathf.Abs(n.y)
                    ? (n.x > 0 ? FacingDir.Right : FacingDir.Left)
                    : (n.y > 0 ? FacingDir.Up : FacingDir.Down);
                _rb.linearVelocity = n * EffectiveMoveSpeed(auraMultiplier);
                _spriteCtrl?.SetFacing(Facing, true, dt);
            }
            else
            {
                _rb.linearVelocity = Vector2.zero;
                _spriteCtrl?.SetFacing(Facing, false, dt);
            }
        }

        protected virtual List<Department> BuildDefaultPermissions(Department dept)
        {
            if (dept == Department.Management)
                return new List<Department> { Department.Counter, Department.Dining, Department.Kitchen, Department.Management };
            return new List<Department> { dept };
        }
    }

    /// <summary>Phase-2 Shift Manager inheriting StaffAgent with cross-dept permissions & proximity speed Aura.</summary>
    public class ManagerAgent : StaffAgent
    {
        public float auraRadius = 4.5f;
        public float auraBonusMultiplier = 1.25f;

        protected override void Awake()
        {
            base.Awake();
            assignedDept = Department.Management;
            allowedDepts = new List<Department> { Department.Counter, Department.Dining, Department.Kitchen, Department.Management };
            hasWorkSpeedAura = true;
        }

        protected override List<Department> BuildDefaultPermissions(Department dept)
        {
            return new List<Department> { Department.Counter, Department.Dining, Department.Kitchen, Department.Management };
        }

        public bool IsWithinAura(Vector3 otherPos)
        {
            return Vector2.Distance(transform.position, otherPos) <= auraRadius;
        }
    }
}
