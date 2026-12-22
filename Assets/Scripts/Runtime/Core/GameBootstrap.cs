using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

namespace JoyChick95
{
    /// <summary>Root scene entry point wiring core singletons, EventSystem, Camera, World, and Menus.</summary>
    public class GameBootstrap : MonoBehaviour
    {
        private void Awake()
        {
            EnsureComponent<AudioManager>("AudioManager");
            EnsureComponent<TilemapWorldRegistry>("WorldRegistry");
            EnsureComponent<TaskQueueManager>("TaskQueueManager");
            EnsureComponent<GameManager>("GameManager");

            if (Object.FindAnyObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                es.transform.SetParent(transform, false);
            }

            if (Camera.main != null && Camera.main.GetComponent<CameraConfinerController>() == null)
                Camera.main.gameObject.AddComponent<CameraConfinerController>();

            var worldBuilder = EnsureComponent<StoreWorldBuilder>("StoreWorld");
            worldBuilder.BuildWorldIfNeeded();

            EnsureComponent<InGameHUD>("InGameHUD");
            EnsureComponent<MenuFlowController>("MenuFlow");
        }

        private T EnsureComponent<T>(string objName) where T : Component
        {
            var existing = Object.FindAnyObjectByType<T>();
            if (existing != null) return existing;
            var go = new GameObject(objName);
            return go.AddComponent<T>();
        }
    }
}
