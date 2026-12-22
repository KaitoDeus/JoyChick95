using UnityEngine;

namespace JoyChick95
{
    /// <summary>
    /// URP 2D Camera follow clamped strictly inside the active FloorZoneId bounds,
    /// enforcing TransparencySortMode.CustomAxis (0, 1, 0) for pixel-art Y-Sort.
    /// </summary>
    public class CameraConfinerController : MonoBehaviour
    {
        public Transform target;
        public float smoothSpeed = 12f;
        private Camera _cam;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam != null)
            {
                _cam.orthographic = true;
                _cam.orthographicSize = 7.5f;
                _cam.backgroundColor = DesignPalette.Ink;
                _cam.transparencySortMode = TransparencySortMode.CustomAxis;
                _cam.transparencySortAxis = new Vector3(0f, 1f, 0f);
            }
        }

        public void SnapToTarget()
        {
            Vector3 desired = ComputeClampedTargetPosition();
            transform.position = desired;
        }

        private Vector3 ComputeClampedTargetPosition()
        {
            if (target == null || _cam == null) return transform.position;
            var reg = TilemapWorldRegistry.Instance;
            Rect bounds = reg != null
                ? TilemapWorldRegistry.GetWorldRect(reg.ActiveCameraZone)
                : new Rect(0, 0, 40, 28);

            float halfH = _cam.orthographicSize;
            float halfW = halfH * Mathf.Max(0.5f, _cam.aspect);

            float minX = bounds.xMin + halfW;
            float maxX = bounds.xMax - halfW;
            float minY = bounds.yMin + halfH;
            float maxY = bounds.yMax - halfH;

            float tx = minX > maxX ? bounds.center.x : Mathf.Clamp(target.position.x, minX, maxX);
            float ty = minY > maxY ? bounds.center.y : Mathf.Clamp(target.position.y, minY, maxY);

            return new Vector3(tx, ty, -10f);
        }

        private void LateUpdate()
        {
            if (target == null || _cam == null) return;
            Vector3 desired = ComputeClampedTargetPosition();
            transform.position = Vector3.Lerp(transform.position, desired, Mathf.Clamp01(smoothSpeed * Time.deltaTime));
        }
    }
}
