using System;
using UnityEngine;

namespace YedinciGece.Interaction
{
    /// <summary>
    /// Açılıp kapanan her şey: kapı, dolap, çekmece, pencere...
    /// Animator'daki "açılma" ve "kapanma" durumlarını oynatır. Kilitli olabilir (örn. ön kapı).
    /// </summary>
    public sealed class ToggleAnimatorInteractable : MonoBehaviour, IInteractable, ISeeThroughInteractable
    {
        [SerializeField] Animator animator;
        [SerializeField] string objectName = "Kapı";
        [SerializeField] string openState = "Opening";
        [SerializeField] string closeState = "Closing";
        [SerializeField] float cooldown = 0.6f;

        [Header("Kilit")]
        [SerializeField] bool locked;
        [TextArea(2, 4)] [SerializeField] string lockedMessage = "Kilitli.";

        bool isOpen;
        float nextUseTime;

        /// <summary>Açıldı (true) / kapandı (false). Ses, görev vb. dinleyiciler için (Observer).</summary>
        public event Action<bool> Toggled;

        /// <summary>Kilitliyken açılmaya çalışıldı.</summary>
        public event Action LockedAttempted;

        public string ObjectName => objectName;

        public string Prompt => locked ? objectName : (isOpen ? objectName + " — kapat" : objectName + " — aç");
        public bool CanInteract => isActiveAndEnabled && animator != null && Time.time >= nextUseTime;
        public bool IsOpen => isOpen;
        public bool IsSeeThrough => isOpen;

        /// <summary>Koddan kurulum (örn. hazır paketlerdeki objeler için).</summary>
        public void Configure(Animator animator, string objectName, string openState, string closeState)
        {
            this.animator = animator;
            this.objectName = objectName;
            this.openState = openState;
            this.closeState = closeState;
        }

        public void SetLocked(bool value, string message = null)
        {
            locked = value;
            if (message != null) lockedMessage = message;
        }

        public void Interact(InteractionContext context)
        {
            nextUseTime = Time.time + cooldown;

            if (locked)
            {
                context.Messages?.Show(objectName, lockedMessage);
                LockedAttempted?.Invoke();
                return;
            }

            isOpen = !isOpen;
            animator.Play(isOpen ? openState : closeState, 0, 0f);
            Toggled?.Invoke(isOpen);
        }

        void Reset() => animator = GetComponent<Animator>();
    }
}
