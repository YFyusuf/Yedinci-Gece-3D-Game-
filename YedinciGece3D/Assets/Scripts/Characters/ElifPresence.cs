using System;
using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.Characters
{
    /// <summary>
    /// Elif'in evdeki varlığı. Bölüm akışı onu uygun anda gösterir; oyuncu konuşunca <see cref="Talked"/> yayınlanır.
    /// Görünüşü bilmez: animasyon <see cref="ICharacterAnimator"/>'a, dönme <see cref="FaceTarget"/>'a bırakılır.
    /// İkisi de yoksa (yer tutucu silindir) sessizce çalışmaya devam eder.
    /// </summary>
    public sealed class ElifPresence : MonoBehaviour, IInteractable
    {
        [SerializeField] string displayName = "Elif";
        [Tooltip("Belirince altındaki zemine otursun (havada / tavanda kalmasın)")]
        [SerializeField] bool snapToFloor = true;
        [Tooltip("Oyuncuyu beklerken hâli (Idle = kırgın bekleyiş)")]
        [SerializeField] CharacterMood waitingMood = CharacterMood.Idle;

        ICharacterAnimator animator;
        FaceTarget facing;
        bool resolved;

        public event Action Talked;

        public string Prompt => displayName;
        public bool CanInteract => isActiveAndEnabled;

        ICharacterAnimator Animator => Resolve().animator;
        FaceTarget Facing => Resolve().facing;

        public void Appear()
        {
            gameObject.SetActive(true);
            if (snapToFloor && !GroundSnapper.Snap(transform))
                Debug.LogWarning("[ElifPresence] Elif'in altında zemin bulunamadı; yerini Scene'de kontrol et.", this);
            Animator.SetMood(waitingMood);
        }

        public void Hide()
        {
            if (Facing != null) Facing.Stop();
            gameObject.SetActive(false);
        }

        public void SetMood(CharacterMood mood) => Animator.SetMood(mood);

        public void Interact(InteractionContext context)
        {
            if (Facing != null && context.Interactor != null) Facing.Look(context.Interactor.transform);
            Talked?.Invoke();
        }

        ElifPresence Resolve()
        {
            if (resolved) return this;
            resolved = true;
            var found = GetComponentInChildren<ICharacterAnimator>(true);
            animator = found as UnityEngine.Object != null ? found : NullCharacterAnimator.Instance; // Unity'nin "sahte null"una karşı
            facing = GetComponent<FaceTarget>();
            return this;
        }
    }
}
