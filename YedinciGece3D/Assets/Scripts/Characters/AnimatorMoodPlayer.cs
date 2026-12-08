using UnityEngine;

namespace YedinciGece.Characters
{
    /// <summary>
    /// Hâl değişince Animator'da aynı adlı duruma yumuşak geçiş yapar (Idle → Talking → Angry...).
    /// Animator Controller'ı "Yedinci Gece → Karakter → Elif modelini kur" menüsü hazırlar.
    /// </summary>
    public sealed class AnimatorMoodPlayer : MonoBehaviour, ICharacterAnimator
    {
        [SerializeField] Animator animator;
        [SerializeField] float blendSeconds = 0.35f;

        CharacterMood current = CharacterMood.Idle;

        public void SetMood(CharacterMood mood)
        {
            if (animator == null || !animator.isActiveAndEnabled) { current = mood; return; }
            if (mood == current) return;
            current = mood;
            animator.CrossFadeInFixedTime(mood.ToString(), blendSeconds);
        }

        // Obje tekrar görünür olunca Animator baştan başlar; son hâle dön.
        void OnEnable()
        {
            if (animator != null) animator.Play(current.ToString(), 0, Random.value);
        }

        void Reset() => animator = GetComponentInChildren<Animator>();
    }
}
