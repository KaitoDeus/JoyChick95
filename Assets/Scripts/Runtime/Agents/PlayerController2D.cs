using UnityEngine;

namespace JoyChick95
{
    /// <summary>Player 4-directional movement & nearest IInteractable prompt/trigger controller.</summary>
    [RequireComponent(typeof(StaffAgent))]
    public class PlayerController2D : MonoBehaviour
    {
        public float interactRadius = 2.1f;
        private StaffAgent _agent;
        public IInteractable NearestStation { get; private set; }

        private void Awake()
        {
            _agent = GetComponent<StaffAgent>();
        }

        private void Update()
        {
            var gm = GameManager.Instance;
            if (gm == null || _agent == null || !_agent.isPlayerControlled) return;

            if (gm.IsShiftRunning && gm.Keybinds.IsActionDown(KeyActionId.Pause))
            {
                InGameHUD.Instance?.TogglePause();
                return;
            }

            if (!gm.IsShiftRunning || gm.IsPaused)
            {
                _agent.MoveByVelocity(Vector2.zero, 1f, Time.deltaTime);
                return;
            }

            float dx = (gm.Keybinds.IsActionHeld(KeyActionId.MoveRight) ? 1f : 0f) - (gm.Keybinds.IsActionHeld(KeyActionId.MoveLeft) ? 1f : 0f);
            float dy = (gm.Keybinds.IsActionHeld(KeyActionId.MoveUp) ? 1f : 0f) - (gm.Keybinds.IsActionHeld(KeyActionId.MoveDown) ? 1f : 0f);

            float aura = _agent is ManagerAgent ? 1.25f : gm.GetAuraMultiplierFor(transform.position);
            _agent.MoveByVelocity(new Vector2(dx, dy), aura, Time.deltaTime);

            NearestStation = FindNearestInteractable();
            if (gm.Keybinds.IsActionDown(KeyActionId.Interact) && NearestStation != null)
            {
                if (NearestStation.CanInteract(_agent))
                    NearestStation.Interact(_agent);
                else
                {
                    AudioManager.Instance?.PlaySfx("sfx_alarm");
                    InGameHUD.ShowToastStatic(NearestStation.GetPrompt(_agent));
                }
            }
        }

        private IInteractable FindNearestInteractable()
        {
            var gm = GameManager.Instance;
            if (gm == null) return null;

            IInteractable best = null;
            float bestDist = interactRadius;
            foreach (var st in gm.AllStations)
            {
                if (st == null || st.Zone != _agent.CurrentZone) continue;
                float d = Vector2.Distance(transform.position, st.InteractPoint);
                if (d < bestDist)
                {
                    bestDist = d;
                    best = st;
                }
            }
            return best;
        }
    }
}
