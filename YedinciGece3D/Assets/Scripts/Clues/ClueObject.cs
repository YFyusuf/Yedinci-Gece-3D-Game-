using UnityEngine;
using YedinciGece.Data;
using YedinciGece.Interaction;

namespace YedinciGece.Clues
{
    /// <summary>
    /// Evdeki fiziksel ipucu objesi. Bir modele (fotoğraf, fincan, kitap...) eklenir ve bir <see cref="ClueDefinition"/> seçilir.
    /// Bütün bölümlerin ipuçları sahnede durabilir: sadece o anki bölüme ait olanlar görünür.
    /// Objede (ya da çocuklarında) Collider olmalı.
    /// </summary>
    public sealed class ClueObject : MonoBehaviour, IInteractable, IPrioritizedInteractable
    {
        [SerializeField] ClueDefinition clue;
        [Tooltip("Çekmece/dolap gibi etkileşimli objelerle aynı hizadaysa ipucu öne geçsin")]
        [SerializeField] int priority = 10;
        [Tooltip("Yedek yer: bu ipucu önceki gece kaybolduysa bu gece burada çıkar (asıl yerinde değil).")]
        [SerializeField] bool extraSpot;

        public int Priority => priority;

        ClueTracker tracker;

        public ClueDefinition Clue => clue;
        public bool IsExtraSpot => extraSpot;
        public string Prompt => clue != null ? clue.DisplayName : "İpucu";
        public bool CanInteract => tracker != null && tracker.StateOf(clue) == ClueState.Pending;

        /// <summary>Bölüm başlarken çağrılır. Bu bölüme ait değilse obje gizlenir.</summary>
        /// <param name="clueHasExtraSpot">Sahnede bu ipucu için bir yedek yer var mı?</param>
        public void Bind(ClueTracker clueTracker, bool clueHasExtraSpot = false)
        {
            Unbind();
            tracker = clueTracker;
            tracker.Lost += OnLost;
            gameObject.SetActive(ShouldShow(clueHasExtraSpot));
        }

        // Kaybolup geri gelen ipucu yedek yerinde çıkar; yedek yer yoksa asıl yerinde.
        // Normal gecelerde yedek yerler boş kalır.
        bool ShouldShow(bool clueHasExtraSpot)
        {
            if (tracker.StateOf(clue) != ClueState.Pending) return false;
            bool returning = tracker.IsCarried(clue);
            if (!returning) return !extraSpot;
            return extraSpot || !clueHasExtraSpot;
        }

        public void Interact(InteractionContext context)
        {
            if (!CanInteract) return;
            context.Messages?.Show(clue.DisplayName, clue.Memory);
            tracker.Collect(clue);
            gameObject.SetActive(false);
        }

        void OnLost(ClueDefinition lostClue)
        {
            if (lostClue == clue) gameObject.SetActive(false);
        }

        void Unbind()
        {
            if (tracker != null) tracker.Lost -= OnLost;
            tracker = null;
        }

        void OnDestroy() => Unbind();
    }
}
