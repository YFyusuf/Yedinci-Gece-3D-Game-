using System.Collections.Generic;
using UnityEngine;

namespace YedinciGece.Data
{
    /// <summary>
    /// Bölümlerin sırası. Yeni bölüm eklemek = listeye bir satır eklemek.
    /// Menü "Yedinci Gece → Bölüm 2 verisini oluştur" bu listeyi kendisi hazırlar.
    /// </summary>
    [CreateAssetMenu(menuName = "Yedinci Gece/Bölüm Listesi", fileName = "Bolumler")]
    public sealed class ChapterCatalog : ScriptableObject
    {
        [SerializeField] List<ChapterDefinition> chapters = new List<ChapterDefinition>();

        public IReadOnlyList<ChapterDefinition> Chapters => chapters;

        public ChapterDefinition First => chapters.Count > 0 ? chapters[0] : null;

        public ChapterDefinition ByNumber(int number)
        {
            foreach (var c in chapters)
                if (c != null && c.Number == number) return c;
            return null;
        }

        /// <summary>Sıradaki bölüm; son bölümse null.</summary>
        public ChapterDefinition After(ChapterDefinition chapter)
        {
            int i = chapters.IndexOf(chapter);
            return i >= 0 && i + 1 < chapters.Count ? chapters[i + 1] : null;
        }

        /// <summary>Bu bölümden önceki bütün bölümlerin ipuçları (kaybolanları geri getirmek için).</summary>
        public IEnumerable<ClueDefinition> CluesBefore(ChapterDefinition chapter)
        {
            foreach (var c in chapters)
            {
                if (c == chapter) yield break;
                if (c == null) continue;
                foreach (var clue in c.Clues)
                    if (clue != null) yield return clue;
            }
        }
    }
}
