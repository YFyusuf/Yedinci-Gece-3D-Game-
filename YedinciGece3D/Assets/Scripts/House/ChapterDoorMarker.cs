using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.House
{
    /// <summary>
    /// Bir bölümün ev bozulmasında rol alan kapıyı işaretler (örn. 2. bölümde kendi kendine kapanan banyo kapısı).
    /// Menüden: kapıyı seç → "Yedinci Gece → Bölüm → Seçili kapıyı kapanan kapı yap".
    /// </summary>
    public sealed class ChapterDoorMarker : MonoBehaviour
    {
        [Min(1)] [SerializeField] int chapterNumber = 2;

        public int ChapterNumber => chapterNumber;

        /// <summary>Kapının etkileşim bileşeni (paket kapıları için oyun başında eklenir).</summary>
        public ToggleAnimatorInteractable Door => GetComponentInChildren<ToggleAnimatorInteractable>(true);

        /// <summary>
        /// Test: Play sırasında bu bileşenin sağ üstteki ⋮ menüsünden "Test: kapıyı kapat".
        /// Bölümü oynamadan kapının kendi kendine kapanmasını görmek için.
        /// </summary>
        [ContextMenu("Test: kapıyı kapat (Play'de, 8 sn)")]
        void TestClose()
        {
            if (!Application.isPlaying)
            {
                Debug.LogWarning("[Kapı] Testi Play'e basınca çalıştır.");
                return;
            }
            if (Door == null)
            {
                Debug.LogWarning($"[Kapı] '{name}' üzerinde açılır-kapanır kapı bileşeni yok.", this);
                return;
            }
            var test = GetComponent<DoorClosingBreakdown>();
            if (test == null) test = gameObject.AddComponent<DoorClosingBreakdown>();
            test.Construct(Door);
            test.Begin(8f);
        }

        public static ChapterDoorMarker Find(int chapter)
        {
            foreach (var m in FindObjectsByType<ChapterDoorMarker>(FindObjectsInactive.Include))
                if (m.chapterNumber == chapter) return m;
            return null;
        }
    }
}
