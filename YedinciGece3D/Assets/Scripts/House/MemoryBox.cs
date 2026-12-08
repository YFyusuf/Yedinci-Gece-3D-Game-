using System;
using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.House
{
    /// <summary>
    /// Son gecede salondaki kutu: içinde Mert'in bütün geceler boyunca bulduğu eşyalar durur.
    /// Oyun boyunca gizli; sadece finalde açılır. Oyuncu etkileşince <see cref="Opened"/> çalışır.
    /// Otomatik kurulum sahneye koyar ve her ipucunun küçük görüntüsünü içine dizer.
    /// </summary>
    public sealed class MemoryBox : MonoBehaviour, IInteractable
    {
        [Serializable]
        struct Item
        {
            public string clueId;
            public GameObject visual;
        }

        [SerializeField] string prompt = "Kutuyu incele";
        [Tooltip("İpucu kimliği → kutunun içindeki görüntüsü")]
        [SerializeField] List<Item> items = new List<Item>();
        [Tooltip("Mert'in kutunun başına oturduğu yer")]
        [SerializeField] Transform sitPoint;
        [Tooltip("Otururken göz yüksekliği (metre)")]
        [SerializeField] float sitEyeHeight = 0.95f;

        bool waiting;

        public event Action Opened;

        public string Prompt => prompt;
        public bool CanInteract => waiting && isActiveAndEnabled;
        public Vector3 SitPoint => sitPoint != null ? sitPoint.position : transform.position - transform.forward * 0.8f;
        public float SitEyeHeight => sitEyeHeight;
        public Vector3 Center => transform.position + Vector3.up * 0.08f;

        /// <summary>Kutuyu gösterir; içinde sadece <paramref name="isInside"/> doğru olan eşyalar durur.</summary>
        public void Open(Func<string, bool> isInside, string label = null)
        {
            if (!string.IsNullOrEmpty(label)) prompt = label;
            foreach (var item in items)
                if (item.visual != null) item.visual.SetActive(isInside == null || isInside(item.clueId));
            gameObject.SetActive(true);
            waiting = true;
        }

        public void Hide()
        {
            waiting = false;
            gameObject.SetActive(false);
        }

        public void Interact(InteractionContext context)
        {
            if (!CanInteract) return;
            waiting = false; // bir kez açılır
            Opened?.Invoke();
        }

        public static MemoryBox Find() => FindAnyObjectByType<MemoryBox>(FindObjectsInactive.Include);
    }
}
