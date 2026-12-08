using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Karakter → Dokuları çıkar ve bağla.
    ///
    /// Mixamo dokuları (cilt, kıyafet, saç) .fbx dosyasının içine gömülü gelir; Unity onları kendiliğinden
    /// çıkarmadığı için karakter bembeyaz görünür. Bu araç:
    ///   1. Gömülü dokuları karakter klasörünün altındaki "Textures" klasörüne çıkarır.
    ///   2. Normal haritalarını (adında "Normal" geçen) doğru türde işaretler.
    ///   3. Modeli yeniden içe aktarır; Unity çıkan dokuları malzemelere kendisi bağlar.
    /// </summary>
    public static class CharacterTextureExtractor
    {
        [MenuItem("Yedinci Gece/Karakter/Dokuları çıkar ve bağla")]
        static void ExtractAll()
        {
            int models = 0;
            foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { CharacterImportRules.Root.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!CharacterImportRules.IsModelFile(path)) continue;
                if (Extract(path)) models++;
            }

            Debug.Log(models == 0
                ? "[Doku] Çıkarılacak doku bulunamadı (zaten çıkarılmış olabilir)."
                : $"[Doku] {models} karakterin dokuları çıkarıldı ve bağlandı.");
        }

        /// <returns>Doku çıkarıldıysa true.</returns>
        public static bool Extract(string modelPath)
        {
            if (!(AssetImporter.GetAtPath(modelPath) is ModelImporter importer)) return false;

            string folder = Path.GetDirectoryName(modelPath).Replace('\\', '/') + "/Textures";
            Directory.CreateDirectory(folder);
            var before = new HashSet<string>(AssetDatabase.FindAssets("t:Texture2D", new[] { folder }));

            if (!importer.ExtractTextures(folder)) return false;
            AssetDatabase.Refresh();

            foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { folder }))
            {
                if (before.Contains(guid)) continue;
                MarkTexture(AssetDatabase.GUIDToAssetPath(guid));
            }

            importer.SaveAndReimport(); // malzemeler artık dokuları bulur
            CharacterHairFixer.Fix(modelPath);
            ReportUntextured(modelPath);
            return true;
        }

        static void MarkTexture(string path)
        {
            if (!(AssetImporter.GetAtPath(path) is TextureImporter texture)) return;
            string name = Path.GetFileNameWithoutExtension(path).ToLowerInvariant();

            if (name.Contains("normal")) texture.textureType = TextureImporterType.NormalMap;
            else if (name.Contains("specular") || name.Contains("gloss")) texture.sRGBTexture = false;

            texture.maxTextureSize = 2048; // telefon için yeterli
            texture.SaveAndReimport();
        }

        static void ReportUntextured(string modelPath)
        {
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(modelPath))
            {
                if (!(asset is Material m)) continue;
                bool hasTexture = (m.HasProperty("_BaseMap") && m.GetTexture("_BaseMap") != null)
                               || (m.HasProperty("_MainTex") && m.GetTexture("_MainTex") != null);
                if (!hasTexture)
                    Debug.LogWarning($"[Doku] '{m.name}' malzemesine doku bağlanamadı. Ekran görüntüsü at, elle bağlarız.", m);
            }
        }
    }
}
