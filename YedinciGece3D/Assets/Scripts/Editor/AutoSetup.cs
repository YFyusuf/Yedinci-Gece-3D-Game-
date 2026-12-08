using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YedinciGece.Audio;
using YedinciGece.Characters;
using YedinciGece.Data;
using YedinciGece.Flow;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Otomatik kurulum: Unity kodları her derlediğinde (Ctrl+R) kendiliğinden çalışır ve eksik olan kurulumları yapar.
    /// Kullanıcı menülerle uğraşmaz; sadece Play'e basıp test eder.
    ///
    /// Her adım bir <see cref="ISetupStep"/> (Command pattern): eksik mi diye bakar, eksikse yapar.
    /// Adımlar tekrar tekrar çalışabilir; yapılmış işi bozmaz, kullanıcının değiştirdiğine dokunmaz.
    /// Yeni bir özellik geldiğinde listeye bir adım eklenir.
    /// </summary>
    [InitializeOnLoad]
    public static class AutoSetup
    {
        static readonly ISetupStep[] Steps =
        {
            new SoundsStep(),
            new ChapterDataStep(),
            new ClueShapesStep(),
            new ClueCopiesStep(),
            new BehindDoorClueStep(),
            new ClueLayoutStep(),
            new ClueVisualsStep(),
            new DeathZonesStep(),
            new ExitDoorStep(),
            new EndingChairStep(),
            new EndingRopeStep(),
            new MemoryBoxStep(),
            new ElifModelStep(),
        };

        static AutoSetup() => EditorApplication.delayCall += () => Run(manual: false);

        [MenuItem("Yedinci Gece/Otomatik kurulumu şimdi çalıştır")]
        static void RunFromMenu() => Run(manual: true);

        static void Run(bool manual)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || Application.isBatchMode) return;
            if (Object.FindAnyObjectByType<ChapterDirector>() == null) return; // oyun sahnesi açık değil

            var scene = EditorSceneManager.GetActiveScene();
            bool wasClean = !scene.isDirty;
            var done = new List<string>();

            foreach (var step in Steps)
            {
                if (!step.IsNeeded()) continue;
                step.Run();
                done.Add(step.Name);
            }

            if (done.Count == 0)
            {
                if (manual) Debug.Log("[Otomatik kurulum] Her şey hazır, yapılacak bir şey yok.");
                return;
            }

            // Sahne kurulumdan önce kayıtlıysa, yaptığımız değişiklikleri de kaydet.
            if (wasClean && scene.isDirty) EditorSceneManager.SaveScene(scene);
            Debug.Log($"[Otomatik kurulum] Yapıldı: {string.Join(", ", done)}." +
                      (scene.isDirty ? " Sahneyi kaydetmeyi unutma (Ctrl+S)." : " Sahne kaydedildi."));
        }

        // ---------- adımlar ----------

        interface ISetupStep
        {
            string Name { get; }
            bool IsNeeded();
            void Run();
        }

        sealed class SoundsStep : ISetupStep
        {
            public string Name => "geçici sesler";
            public bool IsNeeded() => Object.FindAnyObjectByType<AtmosphereDirector>() == null
                                      || AssetDatabase.LoadAssetAtPath<SoundCue>(PlaceholderSoundMenu.CuePath(PlaceholderSoundMenu.ImpactCueName)) == null
                                      || AssetDatabase.LoadAssetAtPath<SoundCue>(PlaceholderSoundMenu.CuePath(PlaceholderSoundMenu.SorrowMusicCueName)) == null;
            public void Run() => PlaceholderSoundMenu.Generate();
        }

        sealed class ChapterDataStep : ISetupStep
        {
            public string Name => "bölüm verileri";

            public bool IsNeeded()
            {
                var catalog = AssetDatabase.LoadAssetAtPath<ChapterCatalog>(ChapterSeedKit.CatalogPath);
                if (catalog == null || catalog.Chapters.Count < ChapterSeedMenu.SeededChapterCount) return true;
                foreach (var c in catalog.Chapters)
                {
                    if (c == null || c.Music == null) return true;
                    if (c.IsFinale) { if (c.Finale.Confrontation == null || c.Finale.ContinueMusic == null || c.Finale.BoxLines.Count == 0) return true; continue; }
                    if (c.Dialogue == null || c.Death == null || c.Death.ImpactSound == null) return true;
                }

                var director = Object.FindAnyObjectByType<ChapterDirector>();
                return new SerializedObject(director).FindProperty("catalog").objectReferenceValue == null;
            }

            public void Run() => ChapterSeedMenu.CreateLatest(); // öncekileri de kurar
        }

        sealed class ClueCopiesStep : ISetupStep
        {
            public string Name => "ipucu küpleri";
            ChapterCatalog Catalog => AssetDatabase.LoadAssetAtPath<ChapterCatalog>(ChapterSeedKit.CatalogPath);

            public bool IsNeeded()
            {
                var catalog = Catalog;
                if (catalog == null) return false;
                var placed = new HashSet<ClueDefinition>();
                foreach (var obj in Object.FindObjectsByType<YedinciGece.Clues.ClueObject>(FindObjectsInactive.Include))
                    if (obj.Clue != null) placed.Add(obj.Clue);
                foreach (var chapter in catalog.Chapters)
                    if (chapter != null)
                        foreach (var clue in chapter.Clues)
                            if (clue != null && !placed.Contains(clue)) return true;
                return false;
            }

            public void Run() => CluePlacementCopier.CopyAll(Catalog, quiet: true);
        }

        sealed class BehindDoorClueStep : ISetupStep
        {
            public string Name => "kapı arkasındaki ipucu";
            ChapterCatalog Catalog => AssetDatabase.LoadAssetAtPath<ChapterCatalog>(ChapterSeedKit.CatalogPath);

            public bool IsNeeded() => DoorClueAutoPlacer.FindPending(Catalog, out _) != null;

            public void Run()
            {
                var clue = DoorClueAutoPlacer.FindPending(Catalog, out var marker);
                if (clue != null) DoorClueAutoPlacer.Place(clue, marker);
            }
        }

        sealed class ClueShapesStep : ISetupStep
        {
            public string Name => "ipucu şekilleri";
            ChapterCatalog Catalog => AssetDatabase.LoadAssetAtPath<ChapterCatalog>(ChapterSeedKit.CatalogPath);
            public bool IsNeeded() => ClueSetDresser.ShapesNeeded(Catalog);
            public void Run() => ClueSetDresser.AssignShapes(Catalog);
        }

        // Her bölümün ipuçları farklı eşyaların üstünde (kolye: banyo dolabı).
        sealed class ClueLayoutStep : ISetupStep
        {
            public string Name => "ipucu yerleri";
            public bool IsNeeded() => ClueSetDresser.LayoutNeeded();
            public void Run() => ClueSetDresser.ApplyLayout();
        }

        sealed class ClueVisualsStep : ISetupStep
        {
            public string Name => "ipucu görüntüleri";
            public bool IsNeeded() => ClueSetDresser.VisualsNeeded();
            public void Run() => ClueSetDresser.BuildVisuals();
        }

        sealed class DeathZonesStep : ISetupStep
        {
            public string Name => "ölüm noktaları";
            ChapterCatalog Catalog => AssetDatabase.LoadAssetAtPath<ChapterCatalog>(ChapterSeedKit.CatalogPath);
            public bool IsNeeded() => DeathZonePlacer.Pending(Catalog).Count > 0;
            public void Run() => DeathZonePlacer.PlaceAll(Catalog);
        }

        sealed class ExitDoorStep : ISetupStep
        {
            public string Name => "daire kapısı (final + görünmez duvar)";
            public bool IsNeeded() => ExitDoorSetup.IsNeeded();
            public void Run() => ExitDoorSetup.Run();
        }

        sealed class EndingChairStep : ISetupStep
        {
            public string Name => "son sahnenin sandalyesi";
            public bool IsNeeded() => EndingChairSetup.IsNeeded();
            public void Run() => EndingChairSetup.Run();
        }

        sealed class MemoryBoxStep : ISetupStep
        {
            public string Name => "son gecenin anı kutusu";
            public bool IsNeeded() => MemoryBoxSetup.IsNeeded();
            public void Run() => MemoryBoxSetup.Run();
        }

        sealed class EndingRopeStep : ISetupStep
        {
            public string Name => "son sahnesinin ipi";
            public bool IsNeeded() => EndingChairSetup.RopeNeeded();
            public void Run() => EndingChairSetup.AddRope();
        }

        sealed class ElifModelStep : ISetupStep
        {
            public string Name => "Elif modeli";

            public bool IsNeeded()
            {
                var elif = Object.FindAnyObjectByType<ElifPresence>(FindObjectsInactive.Include);
                bool hasModel = AssetDatabase.FindAssets("Ch t:Model", new[] { CharacterImportRules.Root + "Elif" }).Length > 0;
                return hasModel && (elif == null || elif.GetComponentInChildren<Animator>(true) == null);
            }

            public void Run() => ElifModelSetupMenu.Setup();
        }
    }
}
