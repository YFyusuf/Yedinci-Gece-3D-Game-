using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.House;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// "Devam Et" sonu için salonun ortasına, etrafı boş bir yere bir sandalye koyar (oyunda gizli; sadece o sonda belirir)
    /// ve Mert'in yürümeye başlayacağı noktayı, önünde birkaç metre boş yol olan yöne yerleştirir.
    /// Sandalye evdeki yemek sandalyelerinden birinin kopyasıdır.
    /// </summary>
    public static class EndingChairSetup
    {
        const string ChairName = "Chair_Apt_01";
        const string RoomCenterName = "Rug_Apt_01"; // salon halısı
        const float Clearance = 0.7f;
        const float SearchRadius = 4f;
        const float SearchStep = 0.25f;

        public static bool IsNeeded() => Object.FindAnyObjectByType<EndingChair>(FindObjectsInactive.Include) == null
                                         && ClueSurfacePlacer.FindSurface(ChairName) != null;

        public static void Run()
        {
            var template = ClueSurfacePlacer.FindSurface(ChairName);
            var center = ClueSurfacePlacer.FindSurface(RoomCenterName);
            if (template == null || center == null || !TryGetBounds(center, out var room) || !TryGetBounds(template, out var chairBounds))
            {
                Debug.LogWarning("[Son] Salon ya da sandalye bulunamadı; 'Devam Et' sonunda Mert olduğu yerde adım atar.");
                return;
            }

            float floorY = room.min.y;
            if (!TryFindSpot(new Vector3(room.center.x, floorY, room.center.z), out var spot, out var start))
            {
                Debug.LogWarning("[Son] Salonda sandalye için boş yer bulunamadı.");
                return;
            }

            var root = new GameObject("Son B Sandalyesi").transform;
            Undo.RegisterCreatedObjectUndo(root.gameObject, "Son sandalyesi");
            root.position = spot;

            var bottomCenter = new Vector3(chairBounds.center.x, chairBounds.min.y, chairBounds.center.z);
            var chair = Object.Instantiate(template.gameObject, root);
            chair.name = "Sandalye";
            chair.transform.position = spot + (template.position - bottomCenter);
            chair.transform.rotation = template.rotation;
            chair.SetActive(false); // oyunda da sadece o sonda görünür

            var startPoint = new GameObject("Başlangıç").transform;
            startPoint.SetParent(root, false);
            startPoint.position = start;

            var marker = root.gameObject.AddComponent<EndingChair>();
            var so = new SerializedObject(marker);
            so.FindProperty("chair").objectReferenceValue = chair;
            so.FindProperty("startPoint").objectReferenceValue = startPoint;
            so.FindProperty("seatHeight").floatValue = Mathf.Clamp(chairBounds.size.y * 0.5f, 0.4f, 0.55f);
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
            Debug.Log("[Son] 'Devam Et' sonu için sandalye salona kondu (oyunda gizli). Yerini değiştirmek için 'Son B Sandalyesi'ni taşı.", root);
        }

        // ---------- ip ----------

        const string RopeName = "Halat (tavan)";

        public static bool RopeNeeded()
        {
            var marker = Object.FindAnyObjectByType<EndingChair>(FindObjectsInactive.Include);
            if (marker == null) return false;
            var rope = new SerializedObject(marker).FindProperty("rope").objectReferenceValue as GameObject;
            return rope == null || rope.name != RopeName; // eski, ince/kısa ip yenisiyle değişir
        }

        /// <summary>Sandalyenin üstünde tavandan sarkan sade bir ip (oyunda gizli; sadece o sonda görünür).</summary>
        public static void AddRope()
        {
            var marker = Object.FindAnyObjectByType<EndingChair>(FindObjectsInactive.Include);
            if (marker == null) return;

            var so = new SerializedObject(marker);
            var old = so.FindProperty("rope").objectReferenceValue as GameObject;
            if (old != null) Undo.DestroyObjectImmediate(old);

            var seat = marker.Seat;
            // Tavan: sandalyenin kendisine çarpmasın diye işaretçinin altındakileri yok sayar.
            float ceiling = SceneGeometryRaycaster.Raycast(new Ray(seat + Vector3.up * 1.2f, Vector3.up), 6f, marker.transform, out var hit)
                ? hit.point.y
                : seat.y + 2.8f;
            // Düğüm başın biraz üstünde; halka onun altında sarkar.
            float knot = Mathf.Min(seat.y + marker.SeatHeight + 1.95f, ceiling - 0.4f);
            float length = ceiling - knot;
            const float loopRadius = 0.12f;
            var mat = ClueVisualKit.Mat("Halat", new Color(0.52f, 0.42f, 0.27f), 0.05f);

            var rope = new GameObject(RopeName);
            Undo.RegisterCreatedObjectUndo(rope, "Son sahnesi halatı");
            rope.transform.SetParent(marker.transform, false);
            rope.transform.position = new Vector3(seat.x, knot, seat.z);
            // Halka yürüyüşün geldiği yöne dönük: Mert onu yuvarlak olarak görür.
            var toStart = marker.StartPoint - seat;
            toStart.y = 0f;
            if (toStart.sqrMagnitude > 0.001f) rope.transform.rotation = Quaternion.LookRotation(toStart.normalized, Vector3.up);

            var kit = new ClueVisualKit(rope.transform);
            kit.Cylinder(new Vector3(0f, length * 0.5f, 0f), 0.05f, length, mat);                       // halat
            kit.Cylinder(new Vector3(0f, length - 0.02f, 0f), 0.16f, 0.04f,
                         ClueVisualKit.Mat("Tavan_Kanca", new Color(0.3f, 0.3f, 0.32f), 0.5f, 0.6f));   // tavandaki bağlantı
            kit.Cylinder(new Vector3(0f, -0.04f, 0f), 0.075f, 0.14f, mat);                               // sarılı düğüm
            kit.Ring(new Vector3(0f, -0.11f - loopRadius, 0f), loopRadius, 30, 0.05f, mat, upright: true); // halka
            rope.SetActive(false);

            so.FindProperty("rope").objectReferenceValue = rope;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorSceneManager.MarkSceneDirty(marker.gameObject.scene);
        }

        // Halının ortasına en yakın, etrafı boş ve önünde yürünecek yol olan zemin noktası.
        static bool TryFindSpot(Vector3 center, out Vector3 spot, out Vector3 start)
        {
            spot = start = default;
            var candidates = new List<Vector3>();
            for (float x = -SearchRadius; x <= SearchRadius; x += SearchStep)
                for (float z = -SearchRadius; z <= SearchRadius; z += SearchStep)
                    if (x * x + z * z <= SearchRadius * SearchRadius) candidates.Add(center + new Vector3(x, 0f, z));
            candidates.Sort((a, b) => (a - center).sqrMagnitude.CompareTo((b - center).sqrMagnitude));

            foreach (var c in candidates)
            {
                if (!OnFloor(c, center.y)) continue;
                if (!Clear(c, Clearance)) continue;

                foreach (float walk in new[] { 3f, 2.2f })
                    foreach (var dir in Directions())
                    {
                        if (FreeDistance(c, dir, 0.4f) < walk + 0.4f || FreeDistance(c, dir, 1.2f) < walk + 0.4f) continue;
                        var s = c + dir * walk;
                        if (!OnFloor(s, center.y)) continue;
                        spot = c;
                        start = s;
                        return true;
                    }
            }
            return false;
        }

        static bool OnFloor(Vector3 point, float floorY) =>
            SceneGeometryRaycaster.Raycast(new Ray(new Vector3(point.x, floorY + 2.2f, point.z), Vector3.down), 3f, null, out var hit)
            && Mathf.Abs(hit.point.y - floorY) < 0.12f;

        static bool Clear(Vector3 point, float radius)
        {
            foreach (var dir in Directions())
                if (FreeDistance(point, dir, 0.4f) < radius || FreeDistance(point, dir, 1.2f) < radius) return false;
            return true;
        }

        static float FreeDistance(Vector3 point, Vector3 dir, float height) =>
            SceneGeometryRaycaster.Raycast(new Ray(point + Vector3.up * height, dir), 6f, null, out var hit) ? hit.distance : 6f;

        static IEnumerable<Vector3> Directions()
        {
            for (int i = 0; i < 8; i++)
                yield return Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward;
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
