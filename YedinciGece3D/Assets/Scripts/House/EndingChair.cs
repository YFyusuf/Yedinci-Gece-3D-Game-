using UnityEngine;

namespace YedinciGece.House
{
    /// <summary>
    /// "Devam Et" sonundaki sandalye: oyun boyunca gizli, sadece o sonda salonun ortasında belirir.
    /// Mert <see cref="StartPoint"/>'ten ona doğru yürür ve üstüne çıkar. Otomatik kurulum sahneye koyar.
    /// </summary>
    public sealed class EndingChair : MonoBehaviour
    {
        [Tooltip("Sandalyenin görüntüsü (başta kapalı)")]
        [SerializeField] GameObject chair;
        [Tooltip("Tavandan sarkan ip (başta kapalı)")]
        [SerializeField] GameObject rope;
        [Tooltip("Mert'in yürümeye başladığı yer")]
        [SerializeField] Transform startPoint;
        [Tooltip("Oturağın yerden yüksekliği (metre)")]
        [SerializeField] float seatHeight = 0.47f;

        public Vector3 StartPoint => startPoint != null ? startPoint.position : transform.position - transform.forward * 3f;
        public Vector3 Seat => transform.position;
        public float SeatHeight => seatHeight;
        public bool HasRope => rope != null;
        /// <summary>Mert'in yukarı bakınca gözünü dikeceği nokta (ipin ortası); ip yoksa null.</summary>
        public Vector3? LookUpPoint
        {
            get
            {
                if (rope == null) return null;
                var renderers = rope.GetComponentsInChildren<Renderer>(true);
                if (renderers.Length == 0) return rope.transform.position;
                var b = renderers[0].bounds;
                foreach (var r in renderers) b.Encapsulate(r.bounds);
                return b.center; // ip görünürken (Show sonrası) okunmalı
            }
        }

        void Awake()
        {
            if (chair != null) chair.SetActive(false);
            if (rope != null) rope.SetActive(false);
        }

        public void Show()
        {
            if (chair != null) chair.SetActive(true);
            if (rope != null) rope.SetActive(true);
        }

        public static EndingChair Find() => FindAnyObjectByType<EndingChair>(FindObjectsInactive.Exclude);
    }
}
