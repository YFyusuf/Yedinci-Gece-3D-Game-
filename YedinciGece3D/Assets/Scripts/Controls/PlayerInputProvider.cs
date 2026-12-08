using System;
using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.Controls
{
    /// <summary>
    /// Girdi kaynaklarını kurar, her karede günceller ve <see cref="IInputService"/> olarak sunar.
    /// Diğer bileşenlerden önce çalışır ki herkes bu karenin girdisini okusun.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class PlayerInputProvider : MonoBehaviour, IInputService
    {
        [SerializeField] float mouseSensitivity = 0.08f;
        [SerializeField] float touchLookSensitivity = 0.15f;
        [Tooltip("Sol joystick yarıçapı (ekran yüksekliğinin oranı)")]
        [SerializeField] float joystickRadius = 0.12f;

        readonly HashSet<object> blockers = new HashSet<object>();
        CompositeInput composite;
        TouchInput touch;

        public IMovementInput Movement => IsBlocked ? NullMovementInput.Instance : (IMovementInput)composite;
        public IActionInput Actions => composite;
        public IVirtualButtonSink VirtualButtons => touch;
        public bool IsBlocked => blockers.Count > 0;
        public event Action<bool> BlockedChanged;

        void Awake()
        {
            touch = new TouchInput(touchLookSensitivity, joystickRadius);
            composite = new CompositeInput(new KeyboardMouseInput(mouseSensitivity), touch);
        }

        void Update() => composite.Tick();

        public void Block(object owner)
        {
            if (blockers.Add(owner) && blockers.Count == 1) BlockedChanged?.Invoke(true);
        }

        public void Unblock(object owner)
        {
            if (blockers.Remove(owner) && blockers.Count == 0) BlockedChanged?.Invoke(false);
        }
    }
}
