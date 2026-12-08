using System;
using UnityEngine;
using YedinciGece.Controls;
using YedinciGece.Player;
using YedinciGece.UI;

namespace YedinciGece.Interaction
{
    /// <summary>
    /// Bakılan objeyi takip eder ve etkileşim tuşunda onu çalıştırır.
    /// Odak değişince <see cref="FocusChanged"/> olayını yayınlar; arayüz bunu dinler (Observer pattern).
    /// </summary>
    [RequireComponent(typeof(PlayerInputProvider), typeof(CameraMount))]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] float reach = 2.2f;
        [SerializeField] LayerMask interactionMask = ~0;

        IInputService input;
        IMessagePresenter messages;
        IInteractionDetector detector;

        public IInteractable Current { get; private set; }
        public event Action<IInteractable> FocusChanged;

        void Awake()
        {
            input = GetComponent<IInputService>();
            messages = GetComponent<IMessagePresenter>();
        }

        void Start()
        {
            // Kamera CameraMount.Awake'te yerleşir; dedektörü ondan sonra kur.
            detector = new RaycastInteractionDetector(GetComponent<CameraMount>().Camera.transform, reach, interactionMask);
        }

        void Update()
        {
            var target = input.IsBlocked ? null : detector.Detect();
            SetFocus(IsAlive(target) && target.CanInteract ? target : null);

            if (Current != null && input.Actions.InteractPressed)
                Current.Interact(new InteractionContext(gameObject, messages));
        }

        void SetFocus(IInteractable target)
        {
            if (ReferenceEquals(Current, target)) return;
            Current = target;
            FocusChanged?.Invoke(Current);
        }

        // Unity'de yok edilmiş objeler C# tarafında null görünmez; bunu ayrıca kontrol et.
        static bool IsAlive(IInteractable target) => target is UnityEngine.Object o ? o != null : target != null;
    }
}
