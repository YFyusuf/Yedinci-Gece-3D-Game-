using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Data;
using YedinciGece.Interaction;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Her bölümün ölüm noktasını evin farklı bir yerine koyar (otomatik kurulum).
    /// Bina dışı henüz yok; senaryodaki yerlere (merdiven, bina girişi...) yakışan odalar seçildi.
    /// Nokta, odadaki bir eşyanın yanındaki boş zemine konur. Final bölümünün noktası daire kapısıdır (2. bölümünkiyle aynı yer).
    /// Kullanıcının taşıdığı noktaya dokunmaz: sadece hiç olmayan ya da başka noktanın üstüne kopyalanmış olanları yerleştirir.
    /// </summary>
    public static class DeathZonePlacer
    {
        /// <summary>Bölüm → yanına konacağı eşya (sahnedeki adı) ve oyuncuya gösterilecek yer.</summary>
        static readonly Dictionary<int, string> Anchors = new Dictionary<int, string>
        {
            { 3, "Fridge_01" },        // mutfak
            { 4, "Table_Apt_01" },     // yemek masası, pencere önü
            { 5, "BathTub_Base_01" },  // banyo: ıslak zemin
            { 6, "Bed_Apt_01" },       // küçük yatak odası: pencereden farlar
        };

        /// <summary>Bu bölümler kendi noktası yerine bu bölümün noktasının yerini kullanır.</summary>
        static readonly Dictionary<int, int> SameSpotAs = new Dictionary<int, int> { { 7, 2 } };

        const float Clearance = 0.9f;

        public static List<int> Pending(ChapterCatalog catalog)
        {
            var pending = new List<int>();
            if (catalog == null) return pending;
            var zones = Zones();
            foreach (var chapter in catalog.Chapters)
            {
                if (chapter == null || chapter.Number <= 2) continue;
                if (!zones.TryGetValue(chapter.Number, out var zone) || IsStackedCopy(zone, zones)) pending.Add(chapter.Number);
            }
            return pending;
        }

        public static void PlaceAll(ChapterCatalog catalog)
        {
            foreach (int chapter in Pending(catalog))
            {
                if (!TryFindSpot(chapter, out var spot, out string where))
                {
                    Debug.LogWarning($"[Ölüm] Bölüm {chapter} için yer bulunamadı; Scene'de elle koy.");
                    continue;
                }

                var zone = Zones().TryGetValue(chapter, out var existing) ? existing : DeathZoneMenu.CreateZone(chapter, spot);
                Undo.RecordObject(zone.transform, "Ölüm noktası yerleştir");
                zone.transform.position = spot;
                EditorSceneManager.MarkSceneDirty(zone.gameObject.scene);
                Debug.Log($"[Ölüm] Bölüm {chapter} ölüm noktası: {where}. İstersen sonra taşı.", zone);
            }
        }

        static bool TryFindSpot(int chapter, out Vector3 spot, out string where)
        {
            spot = default;
            where = "";

            if (SameSpotAs.TryGetValue(chapter, out int other))
            {
                if (!Zones().TryGetValue(other, out var source)) return false;
                spot = source.transform.position;
                where = $"{other}. bölümün noktası (daire kapısı)";
                return true;
            }

            if (!Anchors.TryGetValue(chapter, out string anchorName)) return false;
            var anchor = FindByName(anchorName);
            if (anchor == null || !TryGetBounds(anchor, out var bounds)) return false;

            float bestFree = -1f;
            foreach (var dir in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
            {
                float extent = Mathf.Abs(Vector3.Dot(bounds.extents, dir));
                var edge = new Vector3(bounds.center.x, bounds.min.y + 1f, bounds.center.z) + dir * (extent + 0.05f);
                float free = SceneGeometryRaycaster.Raycast(new Ray(edge, dir), 4f, anchor, out var wall) ? wall.distance : 4f;
                if (free < Clearance + 0.3f || free <= bestFree) continue;

                var candidate = edge + dir * Clearance;
                if (!SceneGeometryRaycaster.Raycast(new Ray(candidate, Vector3.down), 2f, null, out var floor)) continue;
                if (Mathf.Abs(floor.point.y - bounds.min.y) > 0.4f) continue; // başka bir eşyanın üstü olmasın

                bestFree = free;
                spot = floor.point;
            }

            where = $"'{anchorName}' yanı";
            return bestFree > 0f;
        }

        static bool IsStackedCopy(PlayerTriggerZone zone, Dictionary<int, PlayerTriggerZone> zones)
        {
            if (SameSpotAs.ContainsKey(zone.ChapterNumber)) return false;
            foreach (var other in zones.Values)
                if (other != zone && (other.transform.position - zone.transform.position).sqrMagnitude < 0.0001f) return true;
            return false;
        }

        static Dictionary<int, PlayerTriggerZone> Zones()
        {
            var zones = new Dictionary<int, PlayerTriggerZone>();
            foreach (var z in Object.FindObjectsByType<PlayerTriggerZone>(FindObjectsInactive.Include))
                if (z.ChapterNumber > 0 && !zones.ContainsKey(z.ChapterNumber)) zones[z.ChapterNumber] = z;
            return zones;
        }

        static Transform FindByName(string objectName)
        {
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Exclude))
                if (t.name == objectName) return t;
            return null;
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
