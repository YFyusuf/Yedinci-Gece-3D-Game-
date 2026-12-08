using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Clues;
using YedinciGece.Data;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// İpuçlarını evde "giydirir" (otomatik kurulum):
    ///   • her ipucunun şeklini belirler (kupa kupa, fotoğraf çerçeve...),
    ///   • 2. bölümden itibaren ipuçlarını senaryodaki yerlerine yakın eşyaların üstüne koyar (her bölüm farklı yerler),
    ///   • kırmızı küpün yerine o şekli basit parçalardan kurar.
    /// Hepsi bir kez yapılır; kullanıcının sonradan taşıdığı ya da değiştirdiğine dokunmaz.
    /// 1. bölüm ipuçları kullanıcının koyduğu yerlerde kalır.
    /// </summary>
    public static class ClueSetDresser
    {
        const string VisualName = "Görsel";
        const float MinColliderSize = 0.12f;

        static readonly Dictionary<string, ClueShape> Shapes = new Dictionary<string, ClueShape>
        {
            { "fotograf_ikisi", ClueShape.PhotoTogether }, { "kahve_fincanlari", ClueShape.Cups }, { "kitap", ClueShape.Book },
            { "sinema_biletleri", ClueShape.Tickets }, { "kolye", ClueShape.Necklace }, { "telefon", ClueShape.PhoneBroken },
            { "kupa", ClueShape.Trophy }, { "mektup", ClueShape.Letter }, { "parfum", ClueShape.PerfumeBroken },
            { "yuzuk", ClueShape.RingBox }, { "gunluk_sayfasi", ClueShape.DiaryPage }, { "ev_anahtari", ClueShape.HouseKey },
            { "fotograf_silik", ClueShape.PhotoFaded }, { "cevapsiz_aramalar", ClueShape.PhoneLit }, { "eldiven", ClueShape.Glove },
            { "araba_anahtari", ClueShape.CarKey }, { "hastane_bilekligi", ClueShape.Bracelet }, { "semsiye", ClueShape.Umbrella },
            { "fotograf_sadece_mert", ClueShape.PhotoMertOnly }, { "yuzuk_masada", ClueShape.RingLoose }, { "mektup_tam", ClueShape.LetterFull },
        };

        /// <summary>İpucu → üstüne konacağı eşya (sahnedeki adı) ve eşyanın üstünde nerede (0-1, uzun kenar boyunca).</summary>
        static readonly Dictionary<string, (string surface, float slot)> Layout = new Dictionary<string, (string, float)>
        {
            // 2. bölüm
            { "sinema_biletleri", ("Table_Apt_01", 0.3f) },          // yemek masası
            { "kolye", (ClueSurfacePlacer.BathroomVanity, 0.15f) },   // banyo dolabı
            { "telefon", ("Table_End_01 (1)", 0.3f) },                // yatak odası komodini
            // 3. bölüm
            { "kupa", ("MediaTable_01", 0.15f) },                     // salon, TV ünitesi (vitrin yerine)
            { "mektup", ("ComputerTable_Apt_01", 0.3f) },             // çalışma masası
            { "parfum", ("Table_Side_Apt_01 (1)", 0.5f) },            // koridor tarafındaki sehpa
            // 4. bölüm
            { "yuzuk", ("Dresser_Apt_01", 0.3f) },                    // yatak odası şifonyeri
            { "gunluk_sayfasi", ("Coffee_Table_Apt_01", 0.3f) },      // salon
            { "ev_anahtari", ("Bench_Apt_01", 0.2f) },                // giriş, bank
            // 5. bölüm
            { "fotograf_silik", ("Coffee_Table_Apt_01", 0.6f) },      // sehpa
            { "cevapsiz_aramalar", ("Bench_Apt_01", 0.7f) },          // giriş
            { "eldiven", ("Table_Side_Apt_01 (1)", 0.3f) },           // koridor
            // 6. bölüm
            { "araba_anahtari", ("Bench_Apt_01", 0.4f) },             // giriş
            { "hastane_bilekligi", ("Table_End_01 (1)", 0.6f) },      // komodin
            { "semsiye", ("Table_Apt_01", 0.75f) },                   // masa (şemsiyelik yok)
            // 7. bölüm
            { "fotograf_sadece_mert", ("Coffee_Table_Apt_01", 0.5f) },// sehpa
            { "yuzuk_masada", ("Table_Apt_01", 0.5f) },               // yemek masası
            { "mektup_tam", ("ComputerTable_Apt_01", 0.6f) },         // çekmece yerine çalışma masası
        };

        // ---------- şekiller ----------

        public static bool ShapesNeeded(ChapterCatalog catalog)
        {
            foreach (var clue in AllClues(catalog))
                if (clue.Shape == ClueShape.Cube && Shapes.ContainsKey(clue.Id)) return true;
            return false;
        }

        public static void AssignShapes(ChapterCatalog catalog)
        {
            foreach (var clue in AllClues(catalog))
            {
                if (clue.Shape != ClueShape.Cube || !Shapes.TryGetValue(clue.Id, out var shape)) continue;
                var so = new SerializedObject(clue);
                so.FindProperty("shape").enumValueIndex = (int)shape;
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(clue);
            }
            AssetDatabase.SaveAssets();
        }

        // ---------- yerler ----------

        public static bool LayoutNeeded()
        {
            foreach (var pair in Layout)
                if (!ClueSurfacePlacer.IsDone(pair.Key) && ClueSurfacePlacer.FindClue(pair.Key) != null) return true;
            return false;
        }

        public static void ApplyLayout()
        {
            foreach (var pair in Layout)
            {
                if (ClueSurfacePlacer.IsDone(pair.Key)) continue;
                var clue = ClueSurfacePlacer.FindClue(pair.Key);
                if (clue == null) continue;
                var surface = ClueSurfacePlacer.FindSurface(pair.Value.surface);
                if (surface == null)
                {
                    Debug.LogWarning($"[İpucu] '{pair.Value.surface}' sahnede yok; '{clue.name}' yerinde kaldı.", clue);
                    EditorPrefs.SetBool($"YedinciGece.ClueOnSurface.{pair.Key}", true);
                    continue;
                }
                ClueSurfacePlacer.Place(clue, surface, pair.Value.slot);
            }
        }

        // ---------- görüntüler ----------

        public static bool VisualsNeeded()
        {
            foreach (var obj in Object.FindObjectsByType<ClueObject>(FindObjectsInactive.Include))
                if (NeedsVisual(obj)) return true;
            return false;
        }

        public static void BuildVisuals()
        {
            int built = 0;
            foreach (var obj in Object.FindObjectsByType<ClueObject>(FindObjectsInactive.Include))
            {
                if (!NeedsVisual(obj)) continue;
                Build(obj);
                built++;
            }
            if (built > 0) Debug.Log($"[İpucu] {built} ipucunun görüntüsü kuruldu (kırmızı küp yerine). Gerçek model gelince 'Görsel' altını değiştir.");
        }

        static bool NeedsVisual(ClueObject obj) =>
            obj.Clue != null && obj.Clue.Shape != ClueShape.Cube && ClueVisualRecipes.Has(obj.Clue.Shape)
            && obj.transform.Find(VisualName) == null;

        static void Build(ClueObject obj)
        {
            var root = obj.transform;
            float bottom = TryGetBounds(root, out var cube) ? cube.min.y : root.position.y;

            var visual = new GameObject(VisualName).transform;
            Undo.RegisterCreatedObjectUndo(visual.gameObject, "İpucu görüntüsü");
            visual.SetParent(root, false);
            visual.position = new Vector3(root.position.x, bottom, root.position.z);
            visual.rotation = Quaternion.Euler(0f, root.eulerAngles.y, 0f);
            var lossy = root.lossyScale;
            visual.localScale = new Vector3(1f / Safe(lossy.x), 1f / Safe(lossy.y), 1f / Safe(lossy.z));

            ClueVisualRecipes.Build(obj.Clue.Shape, new ClueVisualKit(visual));

            // Kırmızı küp gizlenir; tıklama alanı yeni görüntüyü sarar.
            var cubeRenderer = root.GetComponent<MeshRenderer>();
            if (cubeRenderer != null) cubeRenderer.enabled = false;
            FitCollider(root, visual);
            EditorSceneManager.MarkSceneDirty(root.gameObject.scene);
        }

        static void FitCollider(Transform root, Transform visual)
        {
            if (!TryGetBounds(visual, out var b)) return;
            var size = Vector3.Max(b.size, Vector3.one * MinColliderSize);
            var box = root.GetComponent<BoxCollider>();
            if (box == null) box = Undo.AddComponent<BoxCollider>(root.gameObject);
            var lossy = root.lossyScale;
            box.center = root.InverseTransformPoint(b.center);
            box.size = new Vector3(size.x / Safe(lossy.x), size.y / Safe(lossy.y), size.z / Safe(lossy.z));
        }

        static float Safe(float v) => Mathf.Abs(v) < 0.0001f ? 1f : Mathf.Abs(v);

        static IEnumerable<ClueDefinition> AllClues(ChapterCatalog catalog)
        {
            if (catalog == null) yield break;
            foreach (var chapter in catalog.Chapters)
                if (chapter != null)
                    foreach (var clue in chapter.Clues)
                        if (clue != null) yield return clue;
        }

        static bool TryGetBounds(Transform root, out Bounds bounds)
        {
            bounds = default;
            bool found = false;
            foreach (var r in root.GetComponentsInChildren<Renderer>())
            {
                if (!r.enabled) continue;
                if (!found) { bounds = r.bounds; found = true; }
                else bounds.Encapsulate(r.bounds);
            }
            return found;
        }
    }
}
