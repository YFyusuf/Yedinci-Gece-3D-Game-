using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Clues;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Bir ipucunu sahnedeki bir eşyanın üstüne koyar (örn. kolye → banyo dolabının tezgâhı).
    /// Eşyanın üstüne birkaç noktadan aşağı ışın atar; lavabo çukuru ya da musluk yerine düz tezgâhı seçer.
    /// Bir kez yapılır (kayıt tutulur); sonra kullanıcı ipucunu istediği yere taşıyabilir.
    /// </summary>
    public static class ClueSurfacePlacer
    {
        public const string BathroomVanity = "BR_Vanity_01";

        static string DoneKey(string clueId) => $"YedinciGece.ClueOnSurface.{clueId}";

        public static bool IsDone(string clueId) => EditorPrefs.GetBool(DoneKey(clueId), false);

        public static ClueObject FindClue(string clueId)
        {
            foreach (var obj in Object.FindObjectsByType<ClueObject>(FindObjectsInactive.Include))
                if (obj.Clue != null && !obj.IsExtraSpot && obj.Clue.Id == clueId) return obj;
            return null;
        }

        public static Transform FindSurface(string objectName)
        {
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude))
                if (t.name == objectName) return t;
            return null;
        }

        public static bool Place(ClueObject clue, Transform surface, float preferredT = 0.15f)
        {
            if (!TryGetBounds(surface, out var bounds)) return false;
            bool alongX = bounds.size.x >= bounds.size.z;
            float top = bounds.max.y;

            foreach (float t in new[] { preferredT, 0.15f, 0.85f, 0.3f, 0.7f, 0.5f })
            {
                var point = bounds.center;
                if (alongX) point.x = Mathf.Lerp(bounds.min.x, bounds.max.x, t);
                else point.z = Mathf.Lerp(bounds.min.z, bounds.max.z, t);
                point.y = top + 0.5f;

                if (!SceneGeometryRaycaster.Raycast(new Ray(point, Vector3.down), 2f, clue.transform, out var hit)) continue;
                if (!hit.transform.IsChildOf(surface) || hit.point.y < top - 0.35f) continue; // lavabo çukuru / zemin değil

                // Çekmece gibi hareketli bir şeyin içindeyse oradan çıkar; yeni yerinde sabit dursun.
                var group = Group();
                if (clue.transform.parent != group) Undo.SetTransformParent(clue.transform, group, "İpucunu taşı");

                float bottomToPivot = TryGetBounds(clue.transform, out var clueBounds) ? clue.transform.position.y - clueBounds.min.y : 0.05f;
                Undo.RecordObject(clue.transform, "İpucunu eşyanın üstüne koy");
                clue.transform.position = hit.point + Vector3.up * bottomToPivot;
                EditorSceneManager.MarkSceneDirty(clue.gameObject.scene);
                EditorPrefs.SetBool(DoneKey(clue.Clue.Id), true);
                Debug.Log($"[İpucu] '{clue.name}' → '{surface.name}' üstüne kondu.", clue);
                return true;
            }

            Debug.LogWarning($"[İpucu] '{surface.name}' üstünde düz bir yer bulunamadı; '{clue.name}' yerinde kaldı.", surface);
            EditorPrefs.SetBool(DoneKey(clue.Clue.Id), true); // her derlemede tekrar denemesin
            return false;
        }

        static Transform Group()
        {
            var existing = GameObject.Find("İpuçları");
            if (existing != null) return existing.transform;
            var go = new GameObject("İpuçları");
            Undo.RegisterCreatedObjectUndo(go, "İpuçları grubu");
            return go.transform;
        }

        static bool TryGetBounds(Transform root, out Bounds bounds)
        {
            bounds = default;
            bool found = false;
            foreach (var r in root.GetComponentsInChildren<Renderer>())
            {
                if (!found) { bounds = r.bounds; found = true; }
                else bounds.Encapsulate(r.bounds);
            }
            return found;
        }
    }
}
