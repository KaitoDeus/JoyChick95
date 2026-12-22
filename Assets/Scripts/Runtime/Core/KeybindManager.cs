using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace JoyChick95
{
    [Serializable]
    public class KeyBindingPair
    {
        public KeyCode primary;
        public KeyCode alt;
    }

    [Serializable]
    public class KeybindSaveBlock
    {
        public KeyBindingPair moveUp = new() { primary = KeyCode.W, alt = KeyCode.UpArrow };
        public KeyBindingPair moveDown = new() { primary = KeyCode.S, alt = KeyCode.DownArrow };
        public KeyBindingPair moveLeft = new() { primary = KeyCode.A, alt = KeyCode.LeftArrow };
        public KeyBindingPair moveRight = new() { primary = KeyCode.D, alt = KeyCode.RightArrow };
        public KeyBindingPair interact = new() { primary = KeyCode.E, alt = KeyCode.Space };
        public KeyBindingPair pause = new() { primary = KeyCode.Escape, alt = KeyCode.P };
    }

    /// <summary>Manages rebindable controls with conflict auto-swap and reserved-key protection.</summary>
    public class KeybindManager
    {
        private static readonly HashSet<KeyCode> ReservedKeys = new()
        {
            KeyCode.Tab, KeyCode.F5, KeyCode.F11, KeyCode.F12,
            KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5,
            KeyCode.LeftWindows, KeyCode.RightWindows
        };

        public KeybindSaveBlock Current { get; private set; } = new();

        public void LoadFrom(KeybindSaveBlock saved)
        {
            Current = saved != null ? Clone(saved) : new KeybindSaveBlock();
        }

        public KeybindSaveBlock ExportClone() => Clone(Current);

        public void ResetDefaults() => Current = new KeybindSaveBlock();

        public bool TryRebind(KeyActionId action, bool isPrimary, KeyCode newKey, out bool swapped, out string statusMessage)
        {
            swapped = false;
            if (ReservedKeys.Contains(newKey))
            {
                statusMessage = LocalizationService.Pick(
                    $"Phím [{FormatKey(newKey)}] là phím hệ thống / phím tắt cố định!",
                    $"Key [{FormatKey(newKey)}] is reserved for system / floor shortcuts!");
                return false;
            }

            var targetPair = GetPair(Current, action);
            KeyCode oldKey = isPrimary ? targetPair.primary : targetPair.alt;

            foreach (KeyActionId otherAct in Enum.GetValues(typeof(KeyActionId)))
            {
                var otherPair = GetPair(Current, otherAct);
                if (!(otherAct == action && isPrimary) && otherPair.primary == newKey)
                {
                    otherPair.primary = oldKey;
                    swapped = true;
                }
                else if (!(otherAct == action && !isPrimary) && otherPair.alt == newKey)
                {
                    otherPair.alt = oldKey;
                    swapped = true;
                }
            }

            if (isPrimary) targetPair.primary = newKey;
            else targetPair.alt = newKey;

            statusMessage = swapped
                ? LocalizationService.Pick(
                    $"Đã hoán đổi [{FormatKey(newKey)}] <-> [{FormatKey(oldKey)}].",
                    $"Auto-swapped [{FormatKey(newKey)}] <-> [{FormatKey(oldKey)}].")
                : LocalizationService.Pick(
                    $"Đã gán phím [{FormatKey(newKey)}].",
                    $"Bound key [{FormatKey(newKey)}].");
            return true;
        }

        public bool IsActionHeld(KeyActionId action)
        {
            var p = GetPair(Current, action);
            return IsKeyHeldCompat(p.primary) || IsKeyHeldCompat(p.alt);
        }

        public bool IsActionDown(KeyActionId action)
        {
            var p = GetPair(Current, action);
            return IsKeyDownCompat(p.primary) || IsKeyDownCompat(p.alt);
        }

        private static bool IsKeyHeldCompat(KeyCode kc)
        {
            if (Input.GetKey(kc)) return true;
            var kb = Keyboard.current;
            return kb != null && TryMapKey(kc, out var key) && kb[key].isPressed;
        }

        private static bool IsKeyDownCompat(KeyCode kc)
        {
            if (Input.GetKeyDown(kc)) return true;
            var kb = Keyboard.current;
            return kb != null && TryMapKey(kc, out var key) && kb[key].wasPressedThisFrame;
        }

        private static bool TryMapKey(KeyCode kc, out Key key)
        {
            key = kc switch
            {
                KeyCode.W => Key.W,
                KeyCode.A => Key.A,
                KeyCode.S => Key.S,
                KeyCode.D => Key.D,
                KeyCode.E => Key.E,
                KeyCode.Q => Key.Q,
                KeyCode.R => Key.R,
                KeyCode.F => Key.F,
                KeyCode.I => Key.I,
                KeyCode.J => Key.J,
                KeyCode.K => Key.K,
                KeyCode.L => Key.L,
                KeyCode.P => Key.P,
                KeyCode.UpArrow => Key.UpArrow,
                KeyCode.DownArrow => Key.DownArrow,
                KeyCode.LeftArrow => Key.LeftArrow,
                KeyCode.RightArrow => Key.RightArrow,
                KeyCode.Space => Key.Space,
                KeyCode.Escape => Key.Escape,
                KeyCode.Return => Key.Enter,
                _ => Key.None
            };
            return key != Key.None;
        }

        public static KeyBindingPair GetPair(KeybindSaveBlock block, KeyActionId action) => action switch
        {
            KeyActionId.MoveUp => block.moveUp,
            KeyActionId.MoveDown => block.moveDown,
            KeyActionId.MoveLeft => block.moveLeft,
            KeyActionId.MoveRight => block.moveRight,
            KeyActionId.Interact => block.interact,
            _ => block.pause
        };

        public static string FormatKey(KeyCode k) => k switch
        {
            KeyCode.UpArrow => "UP ARROW",
            KeyCode.DownArrow => "DOWN ARROW",
            KeyCode.LeftArrow => "LEFT ARROW",
            KeyCode.RightArrow => "RIGHT ARROW",
            KeyCode.Space => "SPACE",
            KeyCode.Escape => "ESC",
            KeyCode.Return => "ENTER",
            _ => k.ToString().ToUpperInvariant()
        };

        private static KeybindSaveBlock Clone(KeybindSaveBlock src) => new()
        {
            moveUp = new KeyBindingPair { primary = src.moveUp.primary, alt = src.moveUp.alt },
            moveDown = new KeyBindingPair { primary = src.moveDown.primary, alt = src.moveDown.alt },
            moveLeft = new KeyBindingPair { primary = src.moveLeft.primary, alt = src.moveLeft.alt },
            moveRight = new KeyBindingPair { primary = src.moveRight.primary, alt = src.moveRight.alt },
            interact = new KeyBindingPair { primary = src.interact.primary, alt = src.interact.alt },
            pause = new KeyBindingPair { primary = src.pause.primary, alt = src.pause.alt },
        };
    }
}
