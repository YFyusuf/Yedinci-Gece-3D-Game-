using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Data;
using YedinciGece.House;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Son gecenin anı kutusunu salondaki sehpanın üstüne koyar (oyunda gizli; sadece finalde açılır),
    /// içine bütün ipuçlarının küçük görüntülerini dizer ve Mert'in yere oturacağı noktayı bulur.
    /// Oyunda hangi eşyanın kutuda görüneceğine oyuncunun gerçekten bulduklarına bakılarak karar verilir.
    /// </summary>
    public static class MemoryBoxSetup
    {
        const string TableName = "Coffee_Table_Apt_01";
        const string RootName = "Anı Kutusu";
        static readonly Vector3 Inner = new Vector3(0.62f, 0.15f, 0.42f); // iç ölçüler
        const float Wall = 0.015f;
        const int Columns = 7;

        public static bool IsNeeded() => MemoryBox.Find() == null && ClueSurfacePlacer.FindSurface(TableName) != null
                                         && AssetDatabase.LoadAssetAtPath<ChapterCatalog>(ChapterSeedKit.CatalogPath) != null;

        public static void Run()
        {
            var table = ClueSurfacePlacer.FindSurface(TableName);
            var catalog = AssetDatabase.LoadAssetAtPath<ChapterCatalog>(ChapterSeedKit.CatalogPath);
            if (table == null || catalog == null || !TryGetBounds(table, out var tb)) return;

            float top = SceneGeometryRaycaster.Raycast(new Ray(tb.center + Vector3.up * (tb.extents.y + 0.5f), Vector3.down), 2f, null, out var hit)
                        && hit.transform.IsChildOf(table) ? hit.point.y : tb.max.y;

            var root = new GameObject(RootName).transform;
            Undo.RegisterCreatedObjectUndo(root.gameObject, "Anı kutusu");
            root.position = new Vector3(tb.center.x, top, tb.center.z);
            bool alongX = tb.size.x >= tb.size.z;
            root.rotation = Quaternion.Euler(0f, alongX ? 0f : 90f, 0f); // kutunun uzun kenarı sehpanınkine paralel

            BuildBox(new ClueVisualKit(root));
            var items = BuildItems(root, catalog);

            // Etkileşim alanı: kutunun tamamı.
            var box = root.gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, Inner.y * 0.5f, 0f);
            box.size = new Vector3(Inner.x + Wall * 2f, Inner.y + 0.02f, Inner.z + Wall * 2f);

            var sit = new GameObject("Oturma Yeri").transform;
            sit.SetParent(root, false);
            sit.position = FindSitPoint(tb, root.position);

            var marker = root.gameObject.AddComponent<MemoryBox>();
            var so = new SerializedObject(marker);
            so.FindProperty("sitPoint").objectReferenceValue = sit;
            var list = so.FindProperty("items");
            list.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++)
            {
                var element = list.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("clueId").stringValue = items[i].id;
                element.FindPropertyRelative("visual").objectReferenceValue = items[i].visual;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            root.gameObject.SetActive(false); // oyunda sadece finalde görünür

            EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
            Debug.Log($"[Final] Anı kutusu sehpaya kondu, içinde {items.Count} eşya var (oyunda gizli; sadece 7. bölümde açılır).", root);
        }

        static void BuildBox(ClueVisualKit kit)
        {
            var card = ClueVisualKit.Mat("Karton", new Color(0.62f, 0.47f, 0.3f), 0.1f);
            float w = Inner.x + Wall * 2f, d = Inner.z + Wall * 2f, h = Inner.y;
            kit.Box(new Vector3(0f, Wall * 0.5f, 0f), new Vector3(w, Wall, d), card);
            kit.Box(new Vector3(0f, h * 0.5f, (d - Wall) * 0.5f), new Vector3(w, h, Wall), card);
            kit.Box(new Vector3(0f, h * 0.5f, -(d - Wall) * 0.5f), new Vector3(w, h, Wall), card);
            kit.Box(new Vector3((w - Wall) * 0.5f, h * 0.5f, 0f), new Vector3(Wall, h, d), card);
            kit.Box(new Vector3(-(w - Wall) * 0.5f, h * 0.5f, 0f), new Vector3(Wall, h, d), card);
            // Arkaya yaslanmış açık kapak.
            kit.Box(new Vector3(0f, h + 0.02f, d * 0.5f + 0.06f), new Vector3(w + 0.01f, Wall, d * 0.45f), card, new Vector3(-70f, 0f, 0f));
        }

        static List<(string id, GameObject visual)> BuildItems(Transform root, ChapterCatalog catalog)
        {
            var clues = new List<ClueDefinition>();
            foreach (var chapter in catalog.Chapters)
                if (chapter != null)
                    foreach (var clue in chapter.Clues)
                        if (clue != null && ClueVisualRecipes.Has(clue.Shape)) clues.Add(clue);

            var result = new List<(string, GameObject)>();
            int rows = Mathf.Max(1, Mathf.CeilToInt(clues.Count / (float)Columns));
            float cellX = Inner.x / Columns, cellZ = Inner.z / rows;

            for (int i = 0; i < clues.Count; i++)
            {
                var clue = clues[i];
                var item = new GameObject(clue.DisplayName).transform;
                item.SetParent(root, false);
                ClueVisualRecipes.Build(clue.Shape, new ClueVisualKit(item));

                // Hücreye sığacak kadar küçült, tabanını kutunun dibine oturt, biraz rastgele çevir.
                int col = i % Columns, row = i / Columns;
                var cell = new Vector3(-Inner.x * 0.5f + cellX * (col + 0.5f), Wall, -Inner.z * 0.5f + cellZ * (row + 0.5f));
                item.localRotation = Quaternion.Euler(0f, (i * 47f) % 60f - 30f, 0f);
                if (TryGetBounds(item, out var b))
                {
                    float scale = Mathf.Min(1f, cellX * 1.15f / Mathf.Max(b.size.x, 0.001f), cellZ * 1.15f / Mathf.Max(b.size.z, 0.001f),
                                            Inner.y * 0.9f / Mathf.Max(b.size.y, 0.001f));
                    item.localScale = Vector3.one * scale;
                    TryGetBounds(item, out b);
                    var worldCell = root.TransformPoint(cell);
                    item.position += new Vector3(worldCell.x - b.center.x, worldCell.y - b.min.y, worldCell.z - b.center.z);
                }
                else item.localPosition = cell;
                result.Add((clue.Id, item.gameObject));
            }
            return result;
        }

        // Sehpanın, önünde en çok boş yer olan kenarında yere oturulacak nokta.
        static Vector3 FindSitPoint(Bounds table, Vector3 boxPosition)
        {
            float floorY = table.min.y;
            Vector3 best = boxPosition + Vector3.back;
            float bestFree = -1f;
            foreach (var dir in new[] { Vector3.forward, Vector3.back, Vector3.right, Vector3.left })
            {
                float reach = Mathf.Abs(Vector3.Dot(table.extents, dir)) + 0.45f;
                var point = new Vector3(table.center.x, floorY, table.center.z) + dir * reach;
                if (!SceneGeometryRaycaster.Raycast(new Ray(point + Vector3.up * 2f, Vector3.down), 3f, null, out var floor)
                    || Mathf.Abs(floor.point.y - floorY) > 0.15f) continue;
                float free = SceneGeometryRaycaster.Raycast(new Ray(point + Vector3.up * 0.5f, dir), 4f, null, out var wall) ? wall.distance : 4f;
                if (free > bestFree)
                {
                    bestFree = free;
                    best = floor.point;
                }
            }
            return best;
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
