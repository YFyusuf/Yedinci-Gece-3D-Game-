using UnityEngine;
using UnityEngine.InputSystem;

namespace YedinciGece.Controls
{
    /// <summary>PC'de fareyi kilitler: oyun ekranına tıklayınca kilitlenir, Esc ile serbest kalır.</summary>
    [RequireComponent(typeof(PlayerInputProvider))]
    public sealed class CursorLockService : MonoBehaviour
    {
        IInputService input;

        void Awake() => input = GetComponent<IInputService>();

        void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (mouse == null) return; // sadece dokunmatik cihaz

            if (kb != null && kb.escapeKey.wasPressedThisFrame)
            {
                SetLocked(false);
            }
            else if (mouse.leftButton.wasPressedThisFrame && !input.IsBlocked && Cursor.lockState != CursorLockMode.Locked)
            {
                SetLocked(true);
            }
        }

        void OnDisable() => SetLocked(false);

        static void SetLocked(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
