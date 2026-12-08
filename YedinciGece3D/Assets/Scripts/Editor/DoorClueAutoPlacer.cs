using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Clues;
using YedinciGece.Data;
using YedinciGece.House;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// "Kapanan kapı" bozulması olan bölümde, kapının arkasındaki odaya (örn. banyo) bir ipucu koyar.
    /// Böylece oyuncu ipucunu almak için kapı kapanmadan içeri girmek zorunda kalır.
    ///
    /// Hangi taraf oda? Kapı kasasının iki yanına ışın atılır; duvara daha yakın olan taraf küçük odadır.
    /// Sadece ipucu hâlâ 1. bölüm ipucunun kopyalandığı yerdeyse taşır; kullanıcının koyduğu yere dokunmaz.
    /// </summary>
    public static class DoorClueAutoPlacer
    {
        const float MaxScan = 8f;
        const float MaxInset = 1.2f;

        /// <summary>Taşınması gereken ipucu (yoksa null).</summary>
        public static ClueObject FindPending(ChapterCatalog catalog, out ChapterDoorMarker marker)
        {
            marker = null;
            if (catalog == null) return null;

            foreach (var chapter in catalog.Chapters)
            {
                if (chapter == null || chapter.BreakdownKind != BreakdownKind.DoorClosing) continue;
                marker = ChapterDoorMarker.Find(chapter.Number);
                if (marker == null) continue;

                var clueObject = FindClueObject(chapter, ChapterSeedMenu.BehindDoorClueId);
                if (clueObject != null && SitsOnAnotherClue(clueObject)) return clueObject;
            }
            return null;
        }

        public static bool Place(ClueObject clueObject, ChapterDoorMarker marker)
        {
            var frame = marker.transform.parent != null ? marker.transform.parent : marker.transform;
            if (!TryGetBounds(frame, out var bounds))
            {
                Debug.LogWarning($"[İpucu] '{frame.name}' kapısının boyutu bulunamadı; ipucu taşınmadı.", frame);
                return false;
            }

            // Kasanın ince ekseni duvarın dik yönüdür.
            var normal = bounds.size.x < bounds.size.z ? Vector3.right : Vector3.forward;
            var origin = new Vector3(bounds.center.x, bounds.min.y + 1f, bounds.center.z);

            float front = FreeDistance(origin, normal, frame);
            float back = FreeDistance(origin, -normal, frame);
            var side = front <= back ? normal : -normal;
            float inset = Mathf.Min(MaxInset, Mathf.Min(front, back) * 0.5f);

            var target = origin + side * inset;
            // Küpün altı yere değsin: pivot ile alt yüz arasındaki farkı koru.
            float bottomToPivot = TryGetBounds(clueObject.transform, out var clueBounds)
                ? clueObject.transform.position.y - clueBounds.min.y
                : 0.1f;
            if (SceneGeometryRaycaster.Raycast(new Ray(target, Vector3.down), 3f, clueObject.transform, out var floor))
                target.y = floor.point.y + bottomToPivot;

            Undo.RecordObject(clueObject.transform, "İpucunu kapının arkasına koy");
            clueObject.transform.position = target;
            EditorSceneManager.MarkSceneDirty(clueObject.gameObject.scene);
            Debug.Log($"[İpucu] '{clueObject.name}' kapanan kapının ('{frame.name}') arkasındaki odaya kondu. İstersen sonra taşı.", clueObject);
            return true;
        }

        static ClueObject FindClueObject(ChapterDefinition chapter, string clueId)
        {
            foreach (var obj in Object.FindObjectsByType<ClueObject>(FindObjectsInactive.Include))
                if (obj.Clue != null && !obj.IsExtraSpot && obj.Clue.Id == clueId && Belongs(chapter, obj.Clue))
                    return obj;
            return null;
        }

        static bool Belongs(ChapterDefinition chapter, ClueDefinition clue)
        {
            foreach (var c in chapter.Clues) if (c == clue) return true;
            return false;
        }

        static bool SitsOnAnotherClue(ClueObject clueObject)
        {
            foreach (var other in Object.FindObjectsByType<ClueObject>(FindObjectsInactive.Include))
                if (other != clueObject && other.Clue != clueObject.Clue
                    && (other.transform.position - clueObject.transform.position).sqrMagnitude < 0.0001f)
                    return true;
            return false;
        }

        static float FreeDistance(Vector3 origin, Vector3 direction, Transform ignore) =>
            SceneGeometryRaycaster.Raycast(new Ray(origin, direction), MaxScan, ignore, out var hit) ? hit.distance : MaxScan;

        static bool TryGetBounds(Transform root, out Bounds bounds)
        {
            bounds = default;
            bool found = false;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (!found) { bounds = r.bounds; found = true; }
                else bounds.Encapsulate(r.bounds);
            }
            return found;
        }
    }
}
