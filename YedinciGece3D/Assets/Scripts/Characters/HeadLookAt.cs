using UnityEngine;

namespace YedinciGece.Characters
{
    /// <summary>Karakterin başını ve bakışını yönetir.</summary>
    public interface ICharacterGaze
    {
        /// <summary>Başı ve gözleri bu noktaya çevir (null: serbest bırak).</summary>
        void LookAt(Transform target);

        /// <summary>Konuşurken baş hafifçe sallanır, vurgu yapar gibi.</summary>
        void SetSpeaking(bool speaking);
    }

    /// <summary>Bakışı olmayan karakterler için: hiçbir şey yapmaz (Null Object).</summary>
    public sealed class NullCharacterGaze : ICharacterGaze
    {
        public static readonly NullCharacterGaze Instance = new NullCharacterGaze();
        NullCharacterGaze() { }
        public void LookAt(Transform target) { }
        public void SetSpeaking(bool speaking) { }
    }

    /// <summary>
    /// İnsan iskeletli (Humanoid) karakterde baş ve göz takibi: Animator'ın IK bakışını kullanır,
    /// animasyonun üstüne biner. Konuşurken bakış noktası hafifçe oynatılır; baş sallanıyormuş gibi görünür.
    /// Animator ile aynı objede olmalı ve Animator Controller'da "IK Pass" açık olmalı.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public sealed class HeadLookAt : MonoBehaviour, ICharacterGaze
    {
        [Header("Bakış")]
        [Range(0f, 1f)] [SerializeField] float bodyWeight = 0.15f;
        [Range(0f, 1f)] [SerializeField] float headWeight = 0.85f;
        [Range(0f, 1f)] [SerializeField] float eyesWeight = 1f;
        [Tooltip("Baş ne kadar dönebilir (0 = sınırsız, 1 = hiç)")]
        [Range(0f, 1f)] [SerializeField] float clampWeight = 0.5f;
        [SerializeField] float blendSpeed = 2.5f;

        [Header("Konuşurken baş hareketi")]
        [Tooltip("Bakış noktasının oynama miktarı (metre); baş sallama büyüklüğü")]
        [SerializeField] float nodAmount = 0.12f;
        [SerializeField] float nodSpeed = 1.4f;

        Animator animator;
        Transform target;
        float weight;
        float speakingBlend;
        bool speaking;
        float seed;

        public void LookAt(Transform newTarget) => target = newTarget;

        public void SetSpeaking(bool value) => speaking = value;

        void Awake()
        {
            animator = GetComponent<Animator>();
            seed = Random.value * 100f;
        }

        void Update()
        {
            weight = Mathf.MoveTowards(weight, target != null ? 1f : 0f, Time.deltaTime * blendSpeed);
            speakingBlend = Mathf.MoveTowards(speakingBlend, speaking ? 1f : 0f, Time.deltaTime * blendSpeed);
        }

        void OnAnimatorIK(int layerIndex)
        {
            if (weight <= 0f || target == null) return;

            animator.SetLookAtWeight(weight, bodyWeight, headWeight, eyesWeight, clampWeight);
            animator.SetLookAtPosition(target.position + NodOffset());
        }

        // Düzenli bir sallanma yerine iki farklı hızda gürültü: konuşmanın vurgusu gibi düzensiz.
        Vector3 NodOffset()
        {
            if (speakingBlend <= 0f) return Vector3.zero;
            float t = Time.time * nodSpeed + seed;
            float vertical = (Mathf.PerlinNoise(t, 0.3f) - 0.5f) * 2f + 0.35f * Mathf.Sin(t * 5.3f);
            float sideways = (Mathf.PerlinNoise(0.7f, t * 0.6f) - 0.5f) * 1.2f;
            return (Vector3.up * vertical + transform.right * sideways) * (nodAmount * speakingBlend);
        }
    }
}
