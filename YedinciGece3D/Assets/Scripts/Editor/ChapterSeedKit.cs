using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using YedinciGece.Audio;
using YedinciGece.Data;
using YedinciGece.Flow;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Bölüm verisi oluşturmanın ortak parçaları (her bölümün tarifi ChapterSeedMenu'de).
    /// Kural: var olan dosyanın üstüne yazmaz, sadece eksik olanı oluşturur ve boş bağlantıları doldurur.
    /// Böylece kullanıcının Inspector'da yaptığı değişiklikler korunur.
    /// </summary>
    public sealed class ChapterSeedKit
    {
        public const string CatalogPath = "Assets/Data/Bolumler.asset";
        readonly string folder;

        public ChapterSeedKit(string folder)
        {
            this.folder = folder;
            Directory.CreateDirectory(folder);
            AssetDatabase.Refresh();
        }

        public ClueDefinition Clue(string fileName, string id, string displayName, string memory, bool isKey = false, bool guaranteed = false)
        {
            return LoadOrCreate<ClueDefinition>(fileName, so =>
            {
                so.FindProperty("id").stringValue = id;
                so.FindProperty("displayName").stringValue = displayName;
                so.FindProperty("memory").stringValue = memory;
                so.FindProperty("isKey").boolValue = isKey;
                so.FindProperty("guaranteed").boolValue = guaranteed;
            });
        }

        public ChapterDefinition Chapter(string fileName, Action<SerializedObject> fill) => LoadOrCreate<ChapterDefinition>(fileName, fill);

        public DialogueDefinition Dialogue(string fileName, Action<SerializedObject> fill) => LoadOrCreate<DialogueDefinition>(fileName, fill);

        public FinaleDefinition Finale(string fileName, Action<SerializedObject> fill) => LoadOrCreate<FinaleDefinition>(fileName, fill);

        /// <summary>Geçici seslerden birini yükler (yoksa null).</summary>
        public static SoundCue Sound(string cueName) => AssetDatabase.LoadAssetAtPath<SoundCue>(PlaceholderSoundMenu.CuePath(cueName));

        /// <summary>Alan hâlâ eski varsayılan değerindeyse yenisini yazar (kullanıcının değiştirdiğine dokunmaz).</summary>
        public static void ReplaceIfDefault(UnityEngine.Object owner, string property, string oldValue, string newValue)
        {
            var so = new SerializedObject(owner);
            var prop = so.FindProperty(property);
            if (prop == null || prop.stringValue != oldValue) return;
            prop.stringValue = newValue;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(owner);
        }

        public DeathProfile Death(string fileName, Action<SerializedObject> fill)
        {
            var death = LoadOrCreate<DeathProfile>(fileName, fill);
            var so = new SerializedObject(death);
            var sound = so.FindProperty("impactSound");
            if (sound.objectReferenceValue == null)
            {
                sound.objectReferenceValue = AssetDatabase.LoadAssetAtPath<SoundCue>(PlaceholderSoundMenu.CuePath(PlaceholderSoundMenu.ImpactCueName));
                so.ApplyModifiedPropertiesWithoutUndo();
                if (sound.objectReferenceValue == null)
                    Debug.LogWarning("[Yedinci Gece] Darbe sesi bulunamadı. Önce 'Ses → Geçici sesleri üret' çalıştır, sonra bu menüyü tekrar.");
            }
            return death;
        }

        /// <summary>Bölümün boş bağlantısını doldurur (dolu olana dokunmaz).</summary>
        public static void LinkIfEmpty(UnityEngine.Object owner, string property, UnityEngine.Object value)
        {
            var so = new SerializedObject(owner);
            var prop = so.FindProperty(property);
            if (prop == null || prop.objectReferenceValue != null) return;
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(owner);
        }

        /// <summary>Bölümü bölüm listesine (numarasına göre sıralı) ekler ve sahnedeki yöneticiye bağlar.</summary>
        public static ChapterCatalog AddToCatalog(ChapterDefinition chapter)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ChapterCatalog>(CatalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<ChapterCatalog>();
                AssetDatabase.CreateAsset(catalog, CatalogPath);
            }

            var so = new SerializedObject(catalog);
            var list = so.FindProperty("chapters");
            for (int i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue == chapter) return catalog;

            int insertAt = list.arraySize;
            for (int i = 0; i < list.arraySize; i++)
            {
                var other = list.GetArrayElementAtIndex(i).objectReferenceValue as ChapterDefinition;
                if (other != null && other.Number > chapter.Number) { insertAt = i; break; }
            }
            list.InsertArrayElementAtIndex(insertAt);
            list.GetArrayElementAtIndex(insertAt).objectReferenceValue = chapter;
            so.ApplyModifiedPropertiesWithoutUndo();

            var director = UnityEngine.Object.FindAnyObjectByType<ChapterDirector>();
            if (director != null)
            {
                var dso = new SerializedObject(director);
                var prop = dso.FindProperty("catalog");
                if (prop.objectReferenceValue == null)
                {
                    prop.objectReferenceValue = catalog;
                    dso.ApplyModifiedProperties();
                }
            }
            return catalog;
        }

        // ---------- liste doldurma ----------

        public static void SetLines(SerializedProperty list, params (string speaker, string text)[] lines)
        {
            list.arraySize = lines.Length;
            for (int i = 0; i < lines.Length; i++)
            {
                var element = list.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("speaker").stringValue = lines[i].speaker;
                element.FindPropertyRelative("text").stringValue = lines[i].text;
            }
        }

        public static void SetObjects(SerializedProperty list, params UnityEngine.Object[] items)
        {
            list.arraySize = items.Length;
            for (int i = 0; i < items.Length; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        public static void SetChoices(SerializedProperty list, params (string text, ClueDefinition requiredClue, string elifReply)[] choices)
        {
            list.arraySize = choices.Length;
            for (int i = 0; i < choices.Length; i++)
            {
                var element = list.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("text").stringValue = choices[i].text;
                element.FindPropertyRelative("requiredClue").objectReferenceValue = choices[i].requiredClue;
                SetLines(element.FindPropertyRelative("replyLines"), ("Elif", choices[i].elifReply));
            }
        }

        T LoadOrCreate<T>(string fileName, Action<SerializedObject> fill) where T : ScriptableObject
        {
            string path = $"{folder}/{fileName}.asset";
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            var so = new SerializedObject(asset);
            fill(so);
            so.ApplyModifiedPropertiesWithoutUndo();
            return asset;
        }
    }
}
