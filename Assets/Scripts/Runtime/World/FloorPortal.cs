using UnityEngine;

namespace JoyChick95
{
    /// <summary>Triggers floor transitions between Floor 1, Kitchen, Floor 2, Dry Storage, and Party Room.</summary>
    public class FloorPortal : MonoBehaviour
    {
        public FloorZoneId sourceZone;
        public FloorZoneId targetZone;
        public Vector2 targetWorldSpawn;
        public bool requiresKey;
        public string labelText;

        private float _cooldownUntil;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (Time.time < _cooldownUntil) return;
            var agent = other.GetComponent<StaffAgent>();
            if (agent == null || !agent.isPlayerControlled) return;
            TryTraverse(agent);
        }

        public bool TryTraverse(StaffAgent agent)
        {
            if (requiresKey && !GameManager.HasDryStorageKey)
            {
                InGameHUD.ShowToastStatic(LocalizationService.Pick("Cửa Kho Khô đang khóa (cần KEY)!", "Dry Storage Door requires Key!"));
                AudioManager.Instance?.PlaySfx("sfx_alarm");
                return false;
            }

            _cooldownUntil = Time.time + 0.6f;
            agent.WarpTo(targetWorldSpawn);
            agent.CurrentZone = targetZone;
            if (agent.isPlayerControlled)
            {
                TilemapWorldRegistry.Instance?.SetActiveCameraZone(targetZone);
                Camera.main?.GetComponent<CameraConfinerController>()?.SnapToTarget();
                AudioManager.Instance?.PlaySfx("sfx_blip");
                InGameHUD.ShowToastStatic(LocalizationService.Pick($"Đã chuyển tới: {targetZone}", $"Entered: {targetZone}"));
            }
            return true;
        }
    }
}
