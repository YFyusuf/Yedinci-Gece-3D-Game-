using UnityEngine;

namespace YedinciGece.House
{
    /// <summary>
    /// Ev her gece biraz değişir: bu obje sadece belirtilen bölümlerde görünür.
    /// Örn. fotoğraflı çerçeve sadece 1. bölümde (1-1), boş çerçeve 2. bölümden sonra (2-99).
    /// Bölüm yöneticisi oyun başında hepsine uygular.
    /// </summary>
    public sealed class ChapterVisibility : MonoBehaviour
    {
        [Min(1)] [SerializeField] int fromChapter = 1;
        [Min(1)] [SerializeField] int toChapter = 99;

        public void Apply(int chapterNumber) =>
            gameObject.SetActive(chapterNumber >= fromChapter && chapterNumber <= toChapter);
    }
}
