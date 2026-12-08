using System.IO;
using UnityEditor;
using UnityEngine;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Karakter → Saçı düzelt.
    ///
    /// Saç, tel tel çizilmiş saydam bir dokudur. Malzeme saydamlığı kullanmazsa tellerin arasındaki boşluk da
    /// boyanır ve saç düz, sarımsı bir kalıp gibi görünür. Bu araç dokusunda saydamlık olan malzemeleri
    /// (saç, kirpik) bulur, düzenlenebilir bir kopyasını çıkarır ve "alpha clip" (kesik saydamlık) açar:
    /// telefonda ucuz ve sıralama sorunu çıkarmaz. Modelin malzemesi bu kopyayla değiştirilir.
    /// </summary>
    public static class CharacterHairFixer
    {
        const float Cutoff = 0.45f;

        [MenuItem("Yedinci Gece/Karakter/Saçı düzelt")]
        static void FixAll()
        {
            int count = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { CharacterImportRules.Root.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (CharacterImportRules.IsModelFile(path)) count += Fix(path);
            }
            Debug.Log(count == 0
                ? "[Saç] Saydam dokulu malzeme bulunamadı (zaten düzeltilmiş olabilir)."
                : $"[Saç] {count} malzeme düzeltildi.");
        }

        /// <returns>Düzeltilen malzeme sayısı.</returns>
        public static int Fix(string modelPath)
        {
            if (!(AssetImporter.GetAtPath(modelPath) is ModelImporter importer)) return 0;
            string folder = Path.GetDirectoryName(modelPath).Replace('\\', '/') + "/Materials";

            int count = 0;
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(modelPath))
            {
                if (!(asset is Material embedded) || !HasAlphaTexture(embedded, out var texture)) continue;

                Directory.CreateDirectory(folder);
                string materialPath = $"{folder}/{embedded.name}.mat";
                var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (material == null)
                {
                    material = new Material(embedded);
                    AssetDatabase.CreateAsset(material, materialPath);
                }

                MakeCutout(material);
                MarkAlpha(texture);
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), embedded.name), material);
                count++;
                Debug.Log($"[Saç] '{embedded.name}' saydamlığı açıldı → {materialPath}", material);
            }

            if (count > 0)
            {
                AssetDatabase.SaveAssets();
                importer.SaveAndReimport();
            }
            return count;
        }

        static bool HasAlphaTexture(Material material, out Texture texture)
        {
            texture = material.HasProperty("_BaseMap") ? material.GetTexture("_BaseMap") : null;
            if (texture == null && material.HasProperty("_MainTex")) texture = material.GetTexture("_MainTex");
            if (texture == null) return false;

            return AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture)) is TextureImporter importer
                   && importer.DoesSourceTextureHaveAlpha();
        }

        static void MakeCutout(Material m)
        {
            m.SetFloat("_Surface", 0f);   // opak
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", Cutoff);
            m.EnableKeyword("_ALPHATEST_ON");
            m.SetFloat("_Cull", 0f);      // iki yüzlü: saç telleri arkadan da görünsün
            m.doubleSidedGI = true;
            if (m.HasProperty("_SmoothnessTextureChannel")) m.SetFloat("_SmoothnessTextureChannel", 0f);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.25f);
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            EditorUtility.SetDirty(m);
        }

        static void MarkAlpha(Texture texture)
        {
            if (!(AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(texture)) is TextureImporter importer)) return;
            if (importer.alphaIsTransparency) return;
            importer.alphaIsTransparency = true; // kenarlarda koyu hale olmasın
            importer.SaveAndReimport();
        }
    }
}
