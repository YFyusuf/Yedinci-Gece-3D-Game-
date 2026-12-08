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
        public bool IsLocked => locked;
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

        /// <summary>
        /// Kapıyı elle belli bir konuma getirir ve orada tutar (0 = hareketin başı, 1 = sonu).
        /// Örn. ev bozulmasında yavaş yavaş kapanan kapı. Bırakmak için <see cref="ReleaseHold"/>.
        /// </summary>
        public void Hold(bool opening, float normalizedTime)
        {
            if (animator == null) return;
            isOpen = opening;
            animator.speed = 0f;
            animator.Play(opening ? openState : closeState, 0, Mathf.Clamp01(normalizedTime));
            animator.Update(0f);
        }

        /// <summary>Elle tutmayı bırakır; animasyon kaldığı yerden normal hızla devam eder.</summary>
        public void ReleaseHold(bool notify)
        {
            if (animator == null) return;
            animator.speed = 1f;
            if (notify) Toggled?.Invoke(isOpen);
        }

        /// <summary>Hiç oynatmadan kapalı hâline getirir (örn. bölüm başında; sahnede açık kaydedilmiş çekmece).</summary>
        public void SnapClosed()
        {
            if (animator == null) return;
            isOpen = false;
            animator.speed = 1f;
            animator.Play(closeState, 0, 1f);
            animator.Update(0f);
        }

        /// <summary>Koddan aç/kapa (örn. ev bozulmasında kendi kendine kapanan kapı). Kilide bakmaz.</summary>
        public void SetOpen(bool open)
        {
            if (animator == null || isOpen == open) return;
            animator.speed = 1f;
            isOpen = open;
            animator.Play(isOpen ? openState : closeState, 0, 0f);
            Toggled?.Invoke(isOpen);
        }

        public void Interact(InteractionContext context)
        {
            nextUseTime = Time.time + cooldown;
            if (animator != null) animator.speed = 1f;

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
