using UnityEngine;
using UnityEngine.Events;

namespace YedinciGece.Interaction
{
    /// <summary>
    /// İncelenebilir obje: bakıp etkileşince anı metni açar, istenirse kaybolur (ipucu gibi).
    /// Bir objeye ekle; objede (ya da çocuklarında) Collider olmalı.
    /// Özel davranışlar (kapı, Elif) için IInteractable'ı uygulayan ayrı sınıflar yazılır; bu sınıf değişmez.
    /// </summary>
    public class Interactable : MonoBehaviour, IInteractable
    {
        [Tooltip("Bakınca ekranda görünen yazı, örn. 'Fotoğraf'")]
        [SerializeField] string label = "İncele";

        [Tooltip("Etkileşince açılan anı metni (boşsa metin açılmaz)")]
        [TextArea(3, 8)] [SerializeField] string message;

        [Tooltip("İpucu gibi bir kez alınıp kaybolan objeler için işaretle")]
        [SerializeField] bool collectOnUse;

        [Tooltip("Etkileşince ayrıca çalışacak şeyler (ses, ışık vb.)")]
        [SerializeField] UnityEvent onInteract;

        public string Prompt => label;
        public virtual bool CanInteract => isActiveAndEnabled;

        public virtual void Interact(InteractionContext context)
        {
            onInteract?.Invoke();
            if (!string.IsNullOrWhiteSpace(message)) context.Messages?.Show(label, message);
            if (collectOnUse) gameObject.SetActive(false);
        }
    }
}
