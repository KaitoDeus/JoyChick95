using UnityEngine;

namespace JoyChick95
{
    public interface IInteractable
    {
        bool CanInteract(StaffAgent agent);
        void Interact(StaffAgent agent);
        string GetPrompt(StaffAgent agent);
        Vector2 InteractPoint { get; }
        FloorZoneId Zone { get; }
    }

    /// <summary>Base class for all interactive JoyChick 95 stations enforcing Department permissions.</summary>
    public abstract class StationBase : MonoBehaviour, IInteractable
    {
        public string stationTitle = "Station";
        public Department requiredDept = Department.Counter;
        public StationCode stationCode = StationCode.CA1;
        public FloorZoneId floorZone = FloorZoneId.Floor1;
        public bool allowAnyDepartment = false;

        public Vector2 InteractPoint => transform.position;
        public FloorZoneId Zone => floorZone;

        protected virtual void Start()
        {
            GameManager.Instance?.RegisterStation(this);
        }

        public virtual bool CanInteract(StaffAgent agent)
        {
            if (agent == null) return false;
            return allowAnyDepartment || agent.CanOperateDepartment(requiredDept);
        }

        public abstract void Interact(StaffAgent agent);

        public virtual string GetPrompt(StaffAgent agent)
        {
            if (!CanInteract(agent))
                return LocalizationService.Pick($"Cần quyền {requiredDept}", $"Requires {requiredDept}");
            return stationTitle;
        }
    }
}
