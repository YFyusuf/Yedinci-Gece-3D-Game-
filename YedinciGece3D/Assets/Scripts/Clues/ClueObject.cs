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

        public int Priority => priority;

        ClueTracker tracker;

        public ClueDefinition Clue => clue;
        public string Prompt => clue != null ? clue.DisplayName : "İpucu";
        public bool CanInteract => tracker != null && tracker.StateOf(clue) == ClueState.Pending;

        /// <summary>Bölüm başlarken çağrılır. Bu bölüme ait değilse obje gizlenir.</summary>
        public void Bind(ClueTracker clueTracker)
        {
            Unbind();
            tracker = clueTracker;
            tracker.Lost += OnLost;
            gameObject.SetActive(tracker.StateOf(clue) == ClueState.Pending);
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
