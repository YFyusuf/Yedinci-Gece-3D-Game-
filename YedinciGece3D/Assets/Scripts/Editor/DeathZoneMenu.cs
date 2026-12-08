using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Bölüm → Ölüm noktası ekle.
    /// Scene kamerasının baktığı yerin zeminine görünmez bir alan koyar (Scene'de kırmızı kutu).
    /// Oyuncu Elif'in peşinden giderken bu alana girince bölümün ölümü başlar.
    /// Taşımak için: seç, sürükle ya da baktığın yere koymak için Home tuşu.
    /// </summary>
    public static class DeathZoneMenu
    {
        [MenuItem("Yedinci Gece/Bölüm/Ölüm noktası ekle")]
        static void Create()
        {
            var view = SceneView.lastActiveSceneView;
            var position = Vector3.zero;
            if (view != null)
            {
                var cam = view.camera.transform;
                position = SceneGeometryRaycaster.Raycast(new Ray(cam.position, cam.forward), 100f, null, out var hit)
                    ? hit.point
                    : view.pivot;
            }

            int chapter = NextFreeChapter();
            var go = CreateZone(chapter, position).gameObject;
            EditorSceneManager.MarkSceneDirty(go.scene);
            Selection.activeGameObject = go;
            Debug.Log($"[Ölüm] Bölüm {chapter} ölüm noktası eklendi (Inspector'da Chapter Number ile değiştirilebilir). " +
                      "Scene'de kırmızı kutu olarak görünür; oyunda görünmez.", go);
        }

        /// <summary>Görünmez ölüm alanı oluşturur (Scene'de kırmızı kutu).</summary>
        internal static PlayerTriggerZone CreateZone(int chapter, Vector3 position)
        {
            var go = new GameObject($"Ölüm Noktası (Bölüm {chapter})");
            Undo.RegisterCreatedObjectUndo(go, "Ölüm noktası ekle");
            go.transform.position = position;
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(1.6f, 2.2f, 1.6f);
            box.center = new Vector3(0f, 1.1f, 0f);
            var zone = go.AddComponent<PlayerTriggerZone>();
            var so = new SerializedObject(zone);
            so.FindProperty("chapterNumber").intValue = chapter;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(go.scene);
            return zone;
        }

        // İlk eklenen 1. bölümün, sonraki 2. bölümün... noktası olur.
        static int NextFreeChapter()
        {
            int max = 0;
            foreach (var z in Object.FindObjectsByType<PlayerTriggerZone>(FindObjectsInactive.Include))
                max = Mathf.Max(max, z.ChapterNumber);
            return max + 1;
        }

        [MenuItem("Yedinci Gece/Bölüm/Seçili kapıyı kapanan kapı yap (Bölüm 2)")]
        static void MarkClosingDoor()
        {
            var animator = Selection.activeTransform != null ? Selection.activeTransform.GetComponentInParent<Animator>() : null;
            if (animator == null)
            {
                Debug.LogWarning("[Kapı] Seçili objede ya da üstünde açılır-kapanır kapı (Animator) yok. Kapının kanadını seç.");
                return;
            }

            var marker = animator.GetComponent<YedinciGece.House.ChapterDoorMarker>();
            if (marker == null) marker = Undo.AddComponent<YedinciGece.House.ChapterDoorMarker>(animator.gameObject);
            EditorSceneManager.MarkSceneDirty(animator.gameObject.scene);
            Selection.activeGameObject = animator.gameObject;
            Debug.Log($"[Kapı] '{animator.name}' 2. bölümde kendi kendine kapanacak.", animator);
        }

        [MenuItem("Yedinci Gece/Bölüm/Seçili kapıyı kapanan kapı yap (Bölüm 2)", true)]
        static bool HasSelection() => Selection.activeTransform != null;
    }
}
