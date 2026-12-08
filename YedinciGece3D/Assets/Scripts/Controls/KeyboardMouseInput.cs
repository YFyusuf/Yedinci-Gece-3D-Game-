using UnityEngine;
using UnityEngine.InputSystem;

namespace YedinciGece.Controls
{
    /// <summary>PC girdisi: WASD / oklar, fare, Shift, E / Boşluk.</summary>
    public sealed class KeyboardMouseInput : IPlayerInput
    {
        readonly float mouseSensitivity;

        public KeyboardMouseInput(float mouseSensitivity)
        {
            this.mouseSensitivity = mouseSensitivity;
        }

        public Vector2 Move
        {
            get
            {
                var kb = Keyboard.current;
                if (kb == null) return Vector2.zero;
                var v = Vector2.zero;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) v.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) v.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) v.x -= 1f;
                return Vector2.ClampMagnitude(v, 1f);
            }
        }

        public Vector2 Look
        {
            get
            {
                var mouse = Mouse.current;
                if (mouse == null || Cursor.lockState != CursorLockMode.Locked) return Vector2.zero;
                return mouse.delta.ReadValue() * mouseSensitivity;
            }
        }

        public bool Sprint => Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;

        public bool InteractPressed
        {
            get
            {
                var kb = Keyboard.current;
                return kb != null && (kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame);
            }
        }

        public bool ConfirmPressed
        {
            get
            {
                var kb = Keyboard.current;
                bool key = kb != null && (kb.eKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame
                                          || kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame);
                bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
                return key || click;
            }
        }
    }
}
