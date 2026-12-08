using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Audio;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Ses → Geçici sesleri üret ve sahneye kur.
    ///   1. Assets/Audio/Gecici altına matematikle üretilmiş geçici sesler yazar (yağmur, gök gürültüsü,
    ///      kapı gıcırtısı, çekmece, pencere, adım, saat).
    ///   2. Assets/Audio altında ses ayarlarını (SoundCue) ve ses kütüphanesini oluşturur (varsa dokunmaz).
    ///   3. Sahneye "Atmosfer (ses)" objesini ve "Duvar Saati (ses)" noktasını ekler.
    /// Gerçek ses kaydı bulunca: ilgili SoundCue'yu seç, Clips listesine yeni dosyayı koy. Kod değişmez.
    /// </summary>
    public static class PlaceholderSoundMenu
    {
        const string ClipFolder = "Assets/Audio/Gecici";
        const string CueFolder = "Assets/Audio/Cues";
        const string LibraryPath = "Assets/Audio/SesKutuphanesi.asset";
        public const string ImpactCueName = "Darbe";
        public const string BrakeCrashCueName = "Fren_Carpma";
        public const string GlassBreakCueName = "Cam_Kirilma";
        public const string ChairCueName = "Sandalye";
        public const string ChairCreakCueName = "Sandalye_Gicirti";
        public const string TensionCueName = "Gerilim";
        public const string FinaleMusicCueName = "Final_Muzik";
        public const string SorrowMusicCueName = "Son_B_Muzik";
        public static string CuePath(string name) => $"{CueFolder}/{name}.asset";

        [MenuItem("Yedinci Gece/Ses/Geçici sesleri üret ve sahneye kur")]
        internal static void Generate()
        {
            try
            {
                EditorUtility.DisplayProgressBar("Yedinci Gece", "Sesler üretiliyor...", 0.1f);
                var clips = WriteClips();

                EditorUtility.DisplayProgressBar("Yedinci Gece", "Ses ayarları oluşturuluyor...", 0.7f);
                var library = CreateLibrary(clips);

                SetupScene(library);
                Selection.activeObject = library;
                Debug.Log("[Ses] Geçici sesler hazır. Play'e bas; beğenmediğin sesi Assets/Audio/Cues altından ayarla ya da gerçek kayıtla değiştir.");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        // ---------- 1. ses dosyaları ----------

        static Dictionary<string, List<AudioClip>> WriteClips()
        {
            var synth = new SoundSynth(7);
            var files = new List<(string group, string name, float[] data)>
            {
                ("rain", "Yagmur_Dongu", synth.Rain(12f)),
                ("thunder", "Gok_Gurultusu_1", synth.Thunder(7f)),
                ("thunder", "Gok_Gurultusu_2", synth.Thunder(9f)),
                ("creak", "Kapi_Gicirti_1", synth.Creak(0.6f, 170f)),
                ("creak", "Kapi_Gicirti_2", synth.Creak(0.5f, 200f)),
                ("doorClose", "Kapi_Kapanma_1", synth.DoorClose(0.15f, 220f)),
                ("doorClose", "Kapi_Kapanma_2", synth.DoorClose(0f, 0f)),
                ("locked", "Kapi_Kilitli", synth.LockedRattle()),
                ("drawerOpen", "Cekmece_Acilma", synth.Slide(0.45f, 650f, 0.5f)),
                ("drawerClose", "Cekmece_Kapanma", synth.Slide(0.35f, 700f, 1f)),
                ("windowOpen", "Pencere_Acilma", synth.Slide(0.5f, 480f, 0.4f)),
                ("windowClose", "Pencere_Kapanma", synth.Slide(0.45f, 520f, 0.7f)),
                ("step", "Adim_1", synth.Footstep()),
                ("step", "Adim_2", synth.Footstep()),
                ("step", "Adim_3", synth.Footstep()),
                ("step", "Adim_4", synth.Footstep()),
                ("impact", "Darbe_Bas", synth.HeadImpact()),
                ("brake", "Fren_Carpma", synth.BrakeAndCrash()),
                ("glass", "Cam_Kirilma", synth.GlassBreak()),
                ("chair", "Sandalye_Devrilme", synth.ChairTip()),
                ("tension", "Gerilim_Dongu", synth.TensionDrone(24f)),
                ("finaleMusic", "Final_Piyano", synth.FinalePiano()),
                ("sorrowMusic", "Son_B_Huzun", synth.SorrowPiece()),
                ("tick", "Saat_Tik", synth.Tick(3400f)),
                ("tick", "Saat_Tak", synth.Tick(2700f)),
            };

            foreach (var f in files) SoundSynth.WriteWav($"{ClipFolder}/{f.name}.wav", f.data);
            AssetDatabase.Refresh();

            var groups = new Dictionary<string, List<AudioClip>>();
            foreach (var f in files)
            {
                string path = $"{ClipFolder}/{f.name}.wav";
                ConfigureImport(path, f.group == "rain" || f.group == "thunder" || f.group == "tension" || f.group == "finaleMusic" || f.group == "sorrowMusic");
                if (!groups.TryGetValue(f.group, out var list)) groups[f.group] = list = new List<AudioClip>();
                list.Add(AssetDatabase.LoadAssetAtPath<AudioClip>(path));
            }
            return groups;
        }

        static void ConfigureImport(string path, bool isLong)
        {
            if (!(AssetImporter.GetAtPath(path) is AudioImporter importer)) return;
            importer.forceToMono = true;
            var settings = importer.defaultSampleSettings;
            // Uzun sesler bellekte sıkıştırılmış kalsın (telefon), kısalar anında çalsın.
            settings.loadType = isLong ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.6f;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        // ---------- 2. ses ayarları ----------

        static SoundLibrary CreateLibrary(Dictionary<string, List<AudioClip>> clips)
        {
            var rain = Cue("Yagmur", clips["rain"], 1f, 1f, 1f, 0f, 50f);
            var thunder = Cue("Gok_Gurultusu", clips["thunder"], 0.9f, 0.85f, 1.1f, 0f, 50f);
            var tick = Cue("Saat", clips["tick"], 0.35f, 1f, 1f, 1f, 8f);
            var step = Cue("Adim", clips["step"], 0.4f, 0.9f, 1.1f, 0f, 10f);
            Cue(ImpactCueName, clips["impact"], 1f, 0.95f, 1.05f, 0f, 10f); // ölüm profili kullanır
            Cue(BrakeCrashCueName, clips["brake"], 1f, 1f, 1f, 0f, 10f);
            Cue(GlassBreakCueName, clips["glass"], 0.9f, 0.95f, 1.05f, 0f, 10f);
            Cue(ChairCueName, clips["chair"], 0.7f, 1f, 1f, 0f, 10f);
            Cue(ChairCreakCueName, clips["creak"], 0.45f, 1.25f, 1.35f, 0f, 10f);
            Cue(TensionCueName, clips["tension"], 0.22f, 1f, 1f, 0f, 50f);
            Cue(FinaleMusicCueName, clips["finaleMusic"], 0.45f, 1f, 1f, 0f, 50f);
            Cue(SorrowMusicCueName, clips["sorrowMusic"], 0.5f, 1f, 1f, 0f, 50f);

            var doorOpen = Cue("Kapi_Acilma", clips["creak"], 0.35f, 0.9f, 1.1f, 1f, 14f);
            var doorClose = Cue("Kapi_Kapanma", clips["doorClose"], 0.9f, 0.9f, 1.05f, 1f, 16f);
            var locked = Cue("Kapi_Kilitli", clips["locked"], 0.8f, 0.95f, 1.05f, 1f, 12f);
            var closetOpen = Cue("Dolap_Acilma", clips["creak"], 0.25f, 1.2f, 1.35f, 1f, 10f);
            var closetClose = Cue("Dolap_Kapanma", clips["doorClose"], 0.6f, 1.3f, 1.5f, 1f, 10f);
            var drawerOpen = Cue("Cekmece_Acilma", clips["drawerOpen"], 0.7f, 0.9f, 1.1f, 1f, 8f);
            var drawerClose = Cue("Cekmece_Kapanma", clips["drawerClose"], 0.7f, 0.9f, 1.1f, 1f, 8f);
            var windowOpen = Cue("Pencere_Acilma", clips["windowOpen"], 0.3f, 0.9f, 1.1f, 1f, 10f);
            var windowClose = Cue("Pencere_Kapanma", clips["windowClose"], 0.3f, 0.9f, 1.1f, 1f, 10f);

            var library = AssetDatabase.LoadAssetAtPath<SoundLibrary>(LibraryPath);
            if (library != null) return library; // kullanıcının ayarlarını ezme

            library = ScriptableObject.CreateInstance<SoundLibrary>();
            AssetDatabase.CreateAsset(library, LibraryPath);
            var so = new SerializedObject(library);
            so.FindProperty("rain").objectReferenceValue = rain;
            so.FindProperty("thunder").objectReferenceValue = thunder;
            so.FindProperty("clockTick").objectReferenceValue = tick;
            so.FindProperty("footstep").objectReferenceValue = step;

            var toggles = so.FindProperty("toggles");
            var rows = new (string name, SoundCue open, SoundCue close, SoundCue locked)[]
            {
                ("Kapı", doorOpen, doorClose, locked), // ilk satır: listede olmayanlar bunu kullanır
                ("Dolap", closetOpen, closetClose, null),
                ("Çekmece", drawerOpen, drawerClose, null),
                ("Fırın", drawerOpen, closetClose, null),
                ("Pencere", windowOpen, windowClose, null),
                ("Duşakabin", windowOpen, windowClose, null),
            };
            toggles.arraySize = rows.Length;
            for (int i = 0; i < rows.Length; i++)
            {
                var row = toggles.GetArrayElementAtIndex(i);
                row.FindPropertyRelative("objectName").stringValue = rows[i].name;
                row.FindPropertyRelative("open").objectReferenceValue = rows[i].open;
                row.FindPropertyRelative("close").objectReferenceValue = rows[i].close;
                row.FindPropertyRelative("locked").objectReferenceValue = rows[i].locked;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
            return library;
        }

        static SoundCue Cue(string name, List<AudioClip> clips, float volume, float pitchMin, float pitchMax, float spatial, float maxDistance)
        {
            string path = CuePath(name);
            var cue = AssetDatabase.LoadAssetAtPath<SoundCue>(path);
            if (cue != null) return cue;

            System.IO.Directory.CreateDirectory(CueFolder);
            cue = ScriptableObject.CreateInstance<SoundCue>();
            AssetDatabase.CreateAsset(cue, path);

            var so = new SerializedObject(cue);
            var list = so.FindProperty("clips");
            list.arraySize = clips.Count;
            for (int i = 0; i < clips.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = clips[i];
            so.FindProperty("volume").floatValue = volume;
            so.FindProperty("pitchMin").floatValue = pitchMin;
            so.FindProperty("pitchMax").floatValue = pitchMax;
            so.FindProperty("spatialBlend").floatValue = spatial;
            so.FindProperty("maxDistance").floatValue = maxDistance;
            so.ApplyModifiedPropertiesWithoutUndo();
            return cue;
        }

        // ---------- 3. sahne ----------

        static void SetupScene(SoundLibrary library)
        {
            var director = Object.FindAnyObjectByType<AtmosphereDirector>();
            if (director == null)
            {
                var go = new GameObject("Atmosfer (ses)");
                Undo.RegisterCreatedObjectUndo(go, "Atmosfer kur");
                director = go.AddComponent<AtmosphereDirector>();
            }

            var so = new SerializedObject(director);
            var lib = so.FindProperty("library");
            if (lib.objectReferenceValue == null) lib.objectReferenceValue = library;

            var clock = so.FindProperty("clock");
            if (clock.objectReferenceValue == null)
            {
                var clockGo = new GameObject("Duvar Saati (ses)");
                Undo.RegisterCreatedObjectUndo(clockGo, "Atmosfer kur");
                var view = SceneView.lastActiveSceneView;
                clockGo.transform.position = view != null ? view.pivot : Vector3.zero;
                clock.objectReferenceValue = clockGo.transform;
                Debug.Log("[Ses] 'Duvar Saati (ses)' Scene kamerasının baktığı yere kondu; salon duvarına taşı.", clockGo);
            }
            so.ApplyModifiedProperties();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorGUIUtility.PingObject(director);
        }
    }
}
