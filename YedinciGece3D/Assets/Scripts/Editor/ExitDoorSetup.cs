using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.House;
using YedinciGece.Interaction;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Dairenin dışarı açılan kapısını bulur (bir yanında zemin olmayan kapı kasası) ve:
    ///   • kasaya <see cref="ApartmentExitDoor"/> koyar (finalde kendiliğinden açılır),
    ///   • kapının hemen dışına görünmez bir duvar koyar (dışarısı yokken oyuncu boşluğa düşmesin),
    ///   • final bölümünün noktasını kapının eşiğine taşır (eşiğe gelince yürüyüş başlar).
    /// </summary>
    public static class ExitDoorSetup
    {
        const string FramePrefix = "DoorFrame";
        const int FinaleChapter = 7;

        public static bool IsNeeded() => Object.FindAnyObjectByType<ApartmentExitDoor>(FindObjectsInactive.Include) == null;

        public static void Run()
        {
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude))
            {
                if (!t.name.StartsWith(FramePrefix) || !TryGetBounds(t, out var bounds)) continue;

                var normal = bounds.size.x < bounds.size.z ? Vector3.right : Vector3.forward;
                bool front = HasFloor(bounds, normal, t);
                bool back = HasFloor(bounds, -normal, t);
                if (front == back) continue; // iki yanı da ev (oda kapısı) ya da ikisi de boş

                var outward = front ? -normal : normal;
                Setup(t, bounds, outward);
                return;
            }
            Debug.LogWarning("[Kapı] Dışarı açılan kapı bulunamadı (bir yanında zemin olmayan kapı kasası yok).");
        }

        static void Setup(Transform frame, Bounds bounds, Vector3 outward)
        {
            Undo.AddComponent<ApartmentExitDoor>(frame.gameObject);
            var threshold = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
            float width = Mathf.Max(bounds.size.x, bounds.size.z);

            // Görünmez duvar: kapı açılınca dışarı adım atılamasın.
            var wall = new GameObject("Görünmez Duvar (daire kapısı)");
            Undo.RegisterCreatedObjectUndo(wall, "Daire kapısı kur");
            wall.transform.position = threshold + outward * 0.55f + Vector3.up * 1.5f;
            var box = wall.AddComponent<BoxCollider>();
            box.size = Mathf.Abs(outward.x) > 0.5f ? new Vector3(0.2f, 3f, width + 0.6f) : new Vector3(width + 0.6f, 3f, 0.2f);

            // Final noktası eşikte: kapıya yaklaşınca yürüyüş başlar.
            PlayerTriggerZone finale = null;
            foreach (var z in Object.FindObjectsByType<PlayerTriggerZone>(FindObjectsInactive.Include))
                if (z.ChapterNumber == FinaleChapter) finale = z;
            if (finale == null) finale = DeathZoneMenu.CreateZone(FinaleChapter, threshold);
            Undo.RecordObject(finale.transform, "Daire kapısı kur");
            finale.transform.position = threshold - outward * 0.2f;
            finale.name = $"Ölüm Noktası (Bölüm {FinaleChapter}) — final, daire kapısı";

            EditorSceneManager.MarkSceneDirty(frame.gameObject.scene);
            Debug.Log($"[Kapı] Daire kapısı: '{frame.name}'. Finalde açılır; dışına görünmez duvar kondu, final noktası eşikte.", frame);
        }

        // Kasanın bir yanında, 1 m ötede ayak basacak zemin var mı?
        static bool HasFloor(Bounds bounds, Vector3 side, Transform ignore)
        {
            float extent = Mathf.Abs(Vector3.Dot(bounds.extents, side));
            var origin = new Vector3(bounds.center.x, bounds.min.y + 0.5f, bounds.center.z) + side * (extent + 1f);
            return SceneGeometryRaycaster.Raycast(new Ray(origin, Vector3.down), 1.5f, ignore, out var hit)
                   && hit.point.y > bounds.min.y - 0.3f;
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
