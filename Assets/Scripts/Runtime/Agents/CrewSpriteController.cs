using System.Collections.Generic;
using UnityEngine;

namespace JoyChick95
{
    /// <summary>
    /// Slices 192x96 transparent 3-pose (Down | Right | Up) character sheets with FilterMode.Point
    /// and drives directional flipX + walk bob animations cleanly.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class CrewSpriteController : MonoBehaviour
    {
        private static readonly Dictionary<string, Sprite[]> Cache = new();

        public SpriteRenderer spriteRenderer;
        private Sprite[] _frames;
        private float _walkTimer;

        private void Awake()
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void LoadSheet(string resourcePath)
        {
            if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
            if (!Cache.TryGetValue(resourcePath, out _frames))
            {
                var tex = Resources.Load<Texture2D>(resourcePath);
                if (tex != null)
                {
                    tex.filterMode = FilterMode.Point;
                    _frames = new Sprite[3];
                    for (int i = 0; i < 3; i++)
                    {
                        var rect = new Rect(i * 64, 0, 64, 96);
                        _frames[i] = Sprite.Create(tex, rect, new Vector2(0.5f, 0.08f), 32f, 0, SpriteMeshType.FullRect);
                    }
                    Cache[resourcePath] = _frames;
                }
            }
            if (_frames != null && _frames.Length == 3 && spriteRenderer != null)
            {
                spriteRenderer.sprite = _frames[0];
            }
        }

        public void SetFacing(FacingDir facing, bool isMoving, float dt)
        {
            if (_frames == null || _frames.Length < 3 || spriteRenderer == null) return;
            switch (facing)
            {
                case FacingDir.Up:
                    spriteRenderer.sprite = _frames[2];
                    spriteRenderer.flipX = false;
                    break;
                case FacingDir.Right:
                    spriteRenderer.sprite = _frames[1];
                    spriteRenderer.flipX = false;
                    break;
                case FacingDir.Left:
                    spriteRenderer.sprite = _frames[1];
                    spriteRenderer.flipX = true;
                    break;
                default:
                    spriteRenderer.sprite = _frames[0];
                    spriteRenderer.flipX = false;
                    break;
            }

            if (isMoving)
            {
                _walkTimer += dt * 12f;
                float tilt = Mathf.Sin(_walkTimer) * 4.5f;
                spriteRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, tilt);
            }
            else
            {
                _walkTimer = 0f;
                spriteRenderer.transform.localRotation = Quaternion.identity;
            }
        }

        public static string SpriteKeyForCrew(Department dept, StationCode station)
        {
            if (dept == Department.Dining)
                return station == StationCode.DiningUpper ? "dining_female" : "dining_male";
            if (dept == Department.Kitchen)
                return (station == StationCode.Fryman || station == StationCode.BackUp)
                    ? "kitchen_masterchef_male"
                    : "kitchen_regular_female";
            if (dept == Department.Management)
                return "kitchen_masterchef_female";
            return station == StationCode.TakeHome ? "counter_female" : "counter_male";
        }
    }
}
