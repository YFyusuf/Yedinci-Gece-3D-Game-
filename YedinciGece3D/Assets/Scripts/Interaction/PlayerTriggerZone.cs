using System;
using UnityEngine;

namespace YedinciGece.Interaction
{
    /// <summary>
    /// Görünmez alan: oyuncu içine girince <see cref="Entered"/> yayınlar. Sadece "kurulu" (Armed) iken çalışır;
    /// böylece aynı alan bölüm akışı istemeden tetiklenmez. Örn. bölüm sonundaki ölüm noktası.
    /// Not: oyuncunun CharacterController'ı alana girince Unity tetikleme olayını kendisi gönderir.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PlayerTriggerZone : MonoBehaviour
    {
        [Tooltip("Hangi bölümün alanı (0 = hepsi). Sahnede birden çok bölümün noktası olabilir.")]
        [SerializeField] int chapterNumber = 1;

        public event Action Entered;

        public int ChapterNumber => chapterNumber;
        public bool Armed { get; private set; }

        public void Arm()
        {
            Armed = true;
            // Oyuncu zaten içindeyse beklemeden tetikle.
            var box = GetComponent<BoxCollider>();
            var hits = Physics.OverlapBox(box.bounds.center, box.bounds.extents, transform.rotation, ~0, QueryTriggerInteraction.Ignore);
            foreach (var h in hits)
                if (IsPlayer(h)) { Fire(); return; }
        }

        public void Disarm() => Armed = false;

        void OnTriggerEnter(Collider other)
        {
            if (Armed && IsPlayer(other)) Fire();
        }

        void Fire()
        {
            Armed = false;
            Entered?.Invoke();
        }

        static bool IsPlayer(Collider c) => c is CharacterController;

        void Reset()
        {
            var box = GetComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.6f, 2.2f, 1.6f);
            box.center = new Vector3(0f, 1.1f, 0f);
        }

        void OnDrawGizmos()
        {
            var box = GetComponent<BoxCollider>();
            if (box == null) return;
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.8f, 0.1f, 0.1f, 0.25f);
            Gizmos.DrawCube(box.center, box.size);
            Gizmos.color = new Color(0.9f, 0.2f, 0.2f, 0.9f);
            Gizmos.DrawWireCube(box.center, box.size);
        }
    }
}
