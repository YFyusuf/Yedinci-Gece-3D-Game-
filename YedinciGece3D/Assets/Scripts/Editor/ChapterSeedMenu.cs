using System.IO;
using UnityEditor;
using UnityEngine;
using YedinciGece.Data;
using YedinciGece.Flow;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Bölüm 1 verisini oluştur.
    /// SENARYO.md'deki 1. bölümün ipuçlarını ve bölüm dosyasını Assets/Data/Bolum1 altına oluşturur.
    /// Var olan dosyaların üstüne yazmaz; sadece eksikleri ekler (diyalog dahil). Oluşturduktan sonra her şey Inspector'dan düzenlenebilir.
    /// </summary>
    public static class ChapterSeedMenu
    {
        const string Folder = "Assets/Data/Bolum1";

        [MenuItem("Yedinci Gece/Bölüm 1 verisini oluştur")]
        static void CreateChapter1()
        {
            Directory.CreateDirectory(Folder);
            AssetDatabase.Refresh();

            var photo = Clue("Fotograf_Ikisi", "fotograf_ikisi", "Fotoğraf",
                "Bu fotoğrafı Kapadokya'da çekmiştik. Balonlar yükselirken bana dönüp 'Hep böyle kalalım' demişti.",
                isKey: true, guaranteed: true);
            var coffee = Clue("Kahve_Fincanlari", "kahve_fincanlari", "Kahve fincanları",
                "İki fincan. Biri boş, diğeri hiç içilmemiş, soğumuş. Beni beklemiş.");
            var book = Clue("Kitap", "kitap", "Kitap",
                "Ayracı son sayfaların birinde. 'Bitince sana anlatacağım' demişti.");

            string chapterPath = $"{Folder}/Bolum1.asset";
            var chapter = AssetDatabase.LoadAssetAtPath<ChapterDefinition>(chapterPath);
            if (chapter == null)
            {
                chapter = ScriptableObject.CreateInstance<ChapterDefinition>();
                AssetDatabase.CreateAsset(chapter, chapterPath);

                var so = new SerializedObject(chapter);
                so.FindProperty("number").intValue = 1;
                so.FindProperty("title").stringValue = "İlk Gece";
                so.FindProperty("monologue").stringValue = "Bu sahneyi hatırlıyorum. Ama nasıl?";

                var opening = so.FindProperty("openingLines");
                SetLines(opening,
                    ("", "Bazı geceler bitmez."),
                    ("Elif", "Uyandın mı? Hatırlıyor musun neler olduğunu?"),
                    ("Mert", "Bir şeyler hatırlıyorum... ama tam değil."));

                var clues = so.FindProperty("clues");
                clues.arraySize = 3;
                clues.GetArrayElementAtIndex(0).objectReferenceValue = photo;
                clues.GetArrayElementAtIndex(1).objectReferenceValue = coffee;
                clues.GetArrayElementAtIndex(2).objectReferenceValue = book;

                so.FindProperty("breakdownAfterClues").intValue = 1;
                so.FindProperty("breakdownSeconds").floatValue = 25f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            EnsureDialogue(chapter, photo);
            AssetDatabase.SaveAssets();

            // Sahnedeki boş ChapterDirector'a otomatik bağla
            var director = Object.FindAnyObjectByType<ChapterDirector>();
            if (director != null)
            {
                var dso = new SerializedObject(director);
                var prop = dso.FindProperty("chapter");
                if (prop.objectReferenceValue == null)
                {
                    prop.objectReferenceValue = chapter;
                    dso.ApplyModifiedProperties();
                }
            }

            Selection.activeObject = chapter;
            EditorGUIUtility.PingObject(chapter);
            Debug.Log($"[Yedinci Gece] Bölüm 1 verisi hazır: {Folder}");
        }

        /// <summary>Bölümün diyaloğu yoksa SENARYO.md'deki 1. bölüm yüzleşmesini oluşturup bağlar.</summary>
        static void EnsureDialogue(ChapterDefinition chapter, ClueDefinition keyClue)
        {
            string path = $"{Folder}/Bolum1_Diyalog.asset";
            var dialogue = AssetDatabase.LoadAssetAtPath<DialogueDefinition>(path);
            if (dialogue == null)
            {
                dialogue = ScriptableObject.CreateInstance<DialogueDefinition>();
                AssetDatabase.CreateAsset(dialogue, path);

                var so = new SerializedObject(dialogue);
                SetLines(so.FindProperty("openingLines"),
                    ("Elif", "Yine mi geç kaldın? Saat 11, yemek soğudu."));

                var choices = so.FindProperty("choices");
                choices.arraySize = 3;
                SetChoice(choices.GetArrayElementAtIndex(0), "Özür dilerim, iş uzadı.", null,
                    ("Elif", "Her seferinde aynı bahane."));
                SetChoice(choices.GetArrayElementAtIndex(1), "Sana ne, benim işim.", null,
                    ("Elif", "İşte bu. Hep böylesin."));
                SetChoice(choices.GetArrayElementAtIndex(2), "O fotoğrafı hatırlıyor musun? Kapadokya'yı?", keyClue,
                    ("Elif", "Hatırlıyorum. Sen hatırlıyor musun, asıl soru o."));

                SetLines(so.FindProperty("outburstLines"),
                    ("Mert", "Bıktım senden artık!"));
                SetLines(so.FindProperty("closingLines"),
                    ("", "Elif kapıyı çarpıp çıktı. Yağmurun sesi içeri doldu."));
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            var cso = new SerializedObject(chapter);
            var prop = cso.FindProperty("dialogue");
            if (prop.objectReferenceValue == null)
            {
                prop.objectReferenceValue = dialogue;
                cso.FindProperty("elifHint").stringValue = "Salondan bir ses geliyor...";
                cso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(chapter);
            }
        }

        static void SetChoice(SerializedProperty element, string text, ClueDefinition requiredClue, params (string speaker, string text)[] reply)
        {
            element.FindPropertyRelative("text").stringValue = text;
            element.FindPropertyRelative("requiredClue").objectReferenceValue = requiredClue;
            SetLines(element.FindPropertyRelative("replyLines"), reply);
        }

        static ClueDefinition Clue(string fileName, string id, string displayName, string memory, bool isKey = false, bool guaranteed = false)
        {
            string path = $"{Folder}/{fileName}.asset";
            var clue = AssetDatabase.LoadAssetAtPath<ClueDefinition>(path);
            if (clue != null) return clue;

            clue = ScriptableObject.CreateInstance<ClueDefinition>();
            AssetDatabase.CreateAsset(clue, path);

            var so = new SerializedObject(clue);
            so.FindProperty("id").stringValue = id;
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("memory").stringValue = memory;
            so.FindProperty("isKey").boolValue = isKey;
            so.FindProperty("guaranteed").boolValue = guaranteed;
            so.ApplyModifiedPropertiesWithoutUndo();
            return clue;
        }

        static void SetLines(SerializedProperty list, params (string speaker, string text)[] lines)
        {
            list.arraySize = lines.Length;
            for (int i = 0; i < lines.Length; i++)
            {
                var element = list.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("speaker").stringValue = lines[i].speaker;
                element.FindPropertyRelative("text").stringValue = lines[i].text;
            }
        }
    }
}
