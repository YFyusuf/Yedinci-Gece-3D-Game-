using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Clues;
using YedinciGece.Data;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Bölüm → İpuçlarını Bölüm 1'in yerlerine koy.
    ///
    /// Prototip kolaylığı: sonraki bölümlerin ipuçlarını, 1. bölüm ipuçlarının durduğu yerlere kopyalar
    /// (1. bölümün 1. ipucu yerine 2. bölümün 1. ipucu, vb.). Böylece her gece ipuçları aynı yerlerde olur.
    /// Her bölümde sadece o bölümün ipuçları görünür; üst üste durmaları sorun değil.
    /// Asıl yerlerine taşımak için sonra objeleri sürüklemek yeterli. Zaten yeri olan ipucuna dokunmaz.
    /// </summary>
    public static class CluePlacementCopier
    {
        [MenuItem("Yedinci Gece/Bölüm/İpuçlarını Bölüm 1'in yerlerine koy")]
        static void CopyFromMenu()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ChapterCatalog>(ChapterSeedKit.CatalogPath);
            if (catalog == null || catalog.First == null)
            {
                Debug.LogWarning("[İpucu] Bölüm listesi yok. Önce 'Yedinci Gece → Bölüm 2 verisini oluştur' çalıştır.");
                return;
            }
            CopyAll(catalog);
        }

        public static int CopyAll(ChapterCatalog catalog, bool quiet = false)
        {
            var placed = new Dictionary<ClueDefinition, ClueObject>();
            foreach (var obj in Object.FindObjectsByType<ClueObject>(FindObjectsInactive.Include))
                if (obj.Clue != null && !obj.IsExtraSpot && !placed.ContainsKey(obj.Clue)) placed[obj.Clue] = obj;

            var templates = catalog.First.Clues;
            int created = 0;
            Undo.SetCurrentGroupName("İpuçlarını kopyala");

            foreach (var chapter in catalog.Chapters)
            {
                if (chapter == null || chapter == catalog.First) continue;
                for (int i = 0; i < chapter.Clues.Count; i++)
                {
                    var clue = chapter.Clues[i];
                    if (clue == null || placed.ContainsKey(clue)) continue;

                    var template = i < templates.Count && templates[i] != null && placed.TryGetValue(templates[i], out var t) ? t : null;
                    if (template == null)
                    {
                        Debug.LogWarning($"[İpucu] '{clue.DisplayName}' için örnek alınacak 1. bölüm ipucu (sıra {i + 1}) sahnede yok.");
                        continue;
                    }

                    placed[clue] = Copy(template, clue, chapter.Number);
                    created++;
                }
            }

            if (created > 0) EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            if (created > 0 || !quiet) Debug.Log(created == 0
                ? "[İpucu] Kopyalanacak yeni ipucu yok (hepsinin zaten yeri var)."
                : $"[İpucu] {created} ipucu 1. bölüm ipuçlarının yerlerine kondu. Sahneyi kaydetmeyi unutma (Ctrl+S).");
            return created;
        }

        static ClueObject Copy(ClueObject template, ClueDefinition clue, int chapterNumber)
        {
            var go = Object.Instantiate(template.gameObject, template.transform.parent);
            go.transform.SetPositionAndRotation(template.transform.position, template.transform.rotation);
            go.name = $"İpucu B{chapterNumber} - {clue.DisplayName}";
            go.SetActive(true);
            Undo.RegisterCreatedObjectUndo(go, "İpuçlarını kopyala");

            var copy = go.GetComponent<ClueObject>();
            var so = new SerializedObject(copy);
            so.FindProperty("clue").objectReferenceValue = clue;
            so.FindProperty("extraSpot").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            return copy;
        }
    }
}
