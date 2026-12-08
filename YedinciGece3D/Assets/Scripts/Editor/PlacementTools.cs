using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Obje yerleştirmeyi kolaylaştıran kısayollar (sadece editörde):
    ///   End  → seçili objeyi altındaki yüzeye (masa, çekmece tabanı, zemin) oturt.
    ///   Home → seçili objeyi Scene kamerasının tam ortada baktığı yüzeye koy.
    /// Görünen modellere göre çalışır (collider gerekmez). Geri almak için Ctrl+Z.
    /// </summary>
    public static class PlacementTools
    {
        const float SkinOffset = 0.002f; // yüzeye gömülüp titremesin
        const float StartAbove = 0.02f;  // ışın objenin tepesinin biraz üstünden başlar

        [MenuItem("Yedinci Gece/Yerleştirme/Alttaki yüzeye oturt _END")]
        static void DropToSurface()
        {
            foreach (var t in Selection.transforms)
            {
                var b = BoundsOf(t);
                var ray = new Ray(new Vector3(b.center.x, b.max.y + StartAbove, b.center.z), Vector3.down);
                if (SceneGeometryRaycaster.Raycast(ray, 50f, t, out var hit))
                {
                    MoveBottomTo(t, b, hit.point.y, "Yüzeye oturt");
                    Debug.Log($"[Yerleştirme] '{t.name}' → '{hit.transform.name}' yüzeyine oturtuldu.", hit.transform);
                }
                else
                {
                    Debug.LogWarning($"[Yerleştirme] '{t.name}' altında yüzey bulunamadı.", t);
                }
            }
        }

        [MenuItem("Yedinci Gece/Yerleştirme/Kameranın baktığı yere koy _HOME")]
        static void PlaceAtSceneViewCenter()
        {
            var view = SceneView.lastActiveSceneView;
            var t = Selection.activeTransform;
            if (view == null || t == null) return;

            var cam = view.camera.transform;
            if (!SceneGeometryRaycaster.Raycast(new Ray(cam.position, cam.forward), 100f, t, out var hit))
            {
                Debug.LogWarning("[Yerleştirme] Scene kamerasının baktığı yerde yüzey yok.");
                return;
            }

            Undo.RecordObject(t, "Kameranın baktığı yere koy");
            t.position = hit.point;
            MoveBottomTo(t, BoundsOf(t), hit.point.y, null);
            Debug.Log($"[Yerleştirme] '{t.name}' → '{hit.transform.name}' üzerine kondu.", hit.transform);
        }

        [MenuItem("Yedinci Gece/Yerleştirme/Alttaki yüzeye oturt _END", true)]
        [MenuItem("Yedinci Gece/Yerleştirme/Kameranın baktığı yere koy _HOME", true)]
        static bool HasSelection() => Selection.activeTransform != null;

        // ---------- yardımcılar ----------

        static void MoveBottomTo(Transform t, Bounds b, float surfaceY, string undoName)
        {
            if (undoName != null) Undo.RecordObject(t, undoName);
            t.position += Vector3.up * (surfaceY - b.min.y + SkinOffset);
        }

        static Bounds BoundsOf(Transform t)
        {
            var bounds = new List<Bounds>();
            foreach (var r in t.GetComponentsInChildren<Renderer>()) bounds.Add(r.bounds);
            if (bounds.Count == 0)
                foreach (var c in t.GetComponentsInChildren<Collider>()) bounds.Add(c.bounds);
            if (bounds.Count == 0) return new Bounds(t.position, Vector3.zero);

            var result = bounds[0];
            for (int i = 1; i < bounds.Count; i++) result.Encapsulate(bounds[i]);
            return result;
        }
    }
}
