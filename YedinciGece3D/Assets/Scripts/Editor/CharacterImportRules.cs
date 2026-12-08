using UnityEditor;
using UnityEngine;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Assets/Character altına atılan Mixamo dosyalarını otomatik ayarlar; elle Inspector'a girmek gerekmez:
    ///   • Hepsi insan iskeleti (Humanoid) olarak alınır; böylece animasyonlar her insan modelinde çalışır.
    ///   • Animasyon dosyalarındaki gereksiz malzemeler alınmaz (sadece karakterin kendi dosyası malzeme getirir).
    ///   • Animasyonlar döngülü olur, klip adı dosya adı olur ("mixamo.com" yerine "Talking").
    ///   • Karakter olduğu yerde oynar (kök hareketi pozla birleştirilir); yürütmeyi kod yapar.
    /// Karakter dosyası: adı "Ch" ile başlayan Mixamo dosyası ya da adında "_model" geçen dosya.
    /// </summary>
    public sealed class CharacterImportRules : AssetPostprocessor
    {
        public const string Root = "Assets/Character/";

        bool IsCharacterAsset => assetPath.StartsWith(Root) && assetPath.EndsWith(".fbx", System.StringComparison.OrdinalIgnoreCase);

        public static bool IsModelFile(string path)
        {
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            return name.StartsWith("Ch") || name.Contains("_model");
        }

        void OnPreprocessModel()
        {
            if (!IsCharacterAsset) return;
            var importer = (ModelImporter)assetImporter;
            if (importer.importSettingsMissing == false) return; // sadece ilk içe aktarmada; sonra kullanıcı değiştirebilir

            importer.animationType = ModelImporterAnimationType.Human;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;

            if (IsModelFile(assetPath))
            {
                importer.importAnimation = false;
                importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            }
            else
            {
                importer.importAnimation = true;
                importer.materialImportMode = ModelImporterMaterialImportMode.None;
            }
        }

        void OnPreprocessAnimation()
        {
            if (!IsCharacterAsset || IsModelFile(assetPath)) return;
            var importer = (ModelImporter)assetImporter;
            if (importer.clipAnimations != null && importer.clipAnimations.Length > 0) return; // zaten ayarlı

            var clips = importer.defaultClipAnimations;
            string fileName = System.IO.Path.GetFileNameWithoutExtension(assetPath);
            for (int i = 0; i < clips.Length; i++)
            {
                clips[i].name = clips.Length == 1 ? fileName : $"{fileName}_{i}";
                clips[i].loopTime = true;
                clips[i].lockRootRotation = true;
                clips[i].keepOriginalOrientation = true;
                clips[i].lockRootHeightY = true;
                clips[i].keepOriginalPositionY = true;
                clips[i].lockRootPositionXZ = true;
                clips[i].keepOriginalPositionXZ = true;
            }
            importer.clipAnimations = clips;
        }
    }
}
