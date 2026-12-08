using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using YedinciGece.Audio;
using YedinciGece.Characters;
using YedinciGece.Clues;
using YedinciGece.Controls;
using YedinciGece.Data;
using YedinciGece.Flow.States;
using YedinciGece.House;
using YedinciGece.Interaction;
using YedinciGece.Player;
using YedinciGece.UI;

namespace YedinciGece.Flow
{
    /// <summary>
    /// Bir bölümü baştan sona yönetir. Bütün parçaları bulur, birbirine bağlar (composition root)
    /// ve aşamaları sırayla çalıştırır:
    ///
    ///   Açılış (siyah ekran) → Uyanış (iç ses) → Keşif + ev bozulması → Elif'i bul → Diyalog → Peşinden git → Ölüm → "Yine aynı gece."
    ///
    /// Hangi bölümün oynanacağı kayıttan gelir (Bölüm Listesi + kayıtlı bölüm numarası). Bölüm bitince
    /// sıradaki bölüm kaydedilir ve sahne baştan yüklenir: "aynı gece" yeniden başlar ama ev biraz değişmiştir.
    ///
    /// Kurulum: menüden "Yedinci Gece → Bölüm 2 verisini oluştur" listeyi hazırlayıp buraya bağlar.
    /// </summary>
    [RequireComponent(typeof(NarrationView), typeof(ChapterHudView), typeof(LightFlickerBreakdown))]
    [RequireComponent(typeof(ChoiceView))]
    public sealed class ChapterDirector : MonoBehaviour
    {
        [Tooltip("Bölümlerin sırası")]
        [SerializeField] ChapterCatalog catalog;
        [Tooltip("Test için: işaretliyse kayıt yerine aşağıdaki bölüm oynar")]
        [SerializeField] bool playTestChapter;
        [SerializeField] ChapterDefinition chapter;
        [Tooltip("Boşsa sahnede otomatik aranır")]
        [SerializeField] ElifPresence elif;
        [Tooltip("Prototip için: Play'e her basışta kayıtları sıfırla (bölüm geçişlerinde sıfırlanmaz)")]
        [SerializeField] bool resetProgressOnPlay = true;

        readonly StateMachine machine = new StateMachine();
        readonly IChapterProgress progress = new PlayerPrefsChapterProgress();
        ChapterContext ctx;
        IClueRepository repository;
        MusicPlayer music;
        PlayerInputProvider player;

        void Start()
        {
            repository = new PlayerPrefsClueRepository();
            if (PlaySession.ConsumeFreshStart() && resetProgressOnPlay)
            {
                repository.Clear();
                progress.Clear();
            }

            if (Debug.isDebugBuild) // test kısayolu: F1–F7 o bölüme atlar
            {
                if (!TryGetComponent(out DevChapterJump jump)) jump = gameObject.AddComponent<DevChapterJump>();
                jump.JumpRequested += JumpTo;
            }

            chapter = ChooseChapter();
            if (chapter == null)
            {
                Debug.LogError("[ChapterDirector] Oynanacak bölüm yok. Menüden 'Yedinci Gece → Bölüm 2 verisini oluştur' çalıştır.", this);
                enabled = false;
                return;
            }
            progress.SetCurrent(chapter.Number);
            Debug.Log($"[ChapterDirector] Bölüm {chapter.Number} — {chapter.Title} başlıyor (bozulma: {chapter.BreakdownKind}).", this);

            var input = FindAnyObjectByType<PlayerInputProvider>();
            var messages = FindAnyObjectByType<MessagePanelView>();
            if (input == null || messages == null)
            {
                Debug.LogError("[ChapterDirector] Sahnede PlayerRig'li bir oyuncu bulunamadı.", this);
                enabled = false;
                return;
            }
            player = input;

            foreach (var v in FindObjectsByType<ChapterVisibility>(FindObjectsInactive.Include))
                v.Apply(chapter.Number);

            // Finalde eşya toplanmaz: bütün eşyalar salondaki kutudadır.
            var earlier = catalog != null && !chapter.IsFinale ? catalog.CluesBefore(chapter) : null;
            var tracker = new ClueTracker(chapter.IsFinale ? (IEnumerable<ClueDefinition>)new ClueDefinition[0] : chapter.Clues, repository, earlier);
            BindClueObjects(tracker);
            CloseClueContainers();
            var box = MemoryBox.Find();
            if (box != null) box.Hide(); // sadece finalde açılır

            if (elif == null) elif = FindAnyObjectByType<ElifPresence>(FindObjectsInactive.Include);
            if (elif != null) elif.Hide();

            if (!TryGetComponent(out music)) music = gameObject.AddComponent<MusicPlayer>();
            music.Play(chapter.Music);

            var lights = GetComponent<LightFlickerBreakdown>();
            lights.Restore();
            var breakdown = CreateBreakdown(lights, input);
            breakdown.Restore();

            var narrator = GetComponent<NarrationView>();
            narrator.Construct(input);

            // Sahneye bu bileşenden önce eklenmiş director'larda RequireComponent kendiliğinden eklemez.
            if (!TryGetComponent(out ChoiceView choices)) choices = gameObject.AddComponent<ChoiceView>();
            choices.Construct(input);

            var hud = GetComponent<ChapterHudView>();
            hud.Construct(chapter, tracker, breakdown, input);

            // Sahneye bu bileşenden önce eklenmiş oyuncularda RequireComponent kendiliğinden eklemez.
            if (!input.TryGetComponent(out FirstPersonDeathView death)) death = input.gameObject.AddComponent<FirstPersonDeathView>();

            ctx = new ChapterContext(chapter, tracker, narrator, messages, choices, hud, breakdown, elif,
                                     narrator, death, FindDeathZone(chapter.Number), lights);
            machine.ChangeTo(Opening());
        }

        void Update() => machine.Tick();

        // ---------- aşama sırası ----------

        IState Opening()
        {
            var lines = new List<NarrativeLine>(chapter.OpeningLines) { new NarrativeLine("", chapter.Heading) };
            return new NarrationState(ctx.Narrator, lines, NarrationStyle.FullScreen, () => machine.ChangeTo(WakeUp()));
        }

        IState WakeUp()
        {
            var lines = new[] { new NarrativeLine("İç ses", chapter.Monologue) };
            return new NarrationState(ctx.Narrator, lines, NarrationStyle.Subtitle, () => machine.ChangeTo(Explore()));
        }

        IState Explore() => chapter.IsFinale
            ? MemoryBoxScene()
            : new ExploreState(ctx, () => machine.ChangeTo(MeetElif()));

        IState MeetElif() => new MeetElifState(ctx, () => machine.ChangeTo(Dialogue()));

        IState Dialogue() => new DialogueState(ctx, chapter.Dialogue, () => machine.ChangeTo(Follow()));

        IState Follow() => new FollowState(ctx, () => machine.ChangeTo(Death()));

        IState Death() => new DeathState(ctx, () => machine.ChangeTo(Closing()));

        IState Closing()
        {
            var next = catalog != null ? catalog.After(chapter) : null;
            var lines = new List<NarrativeLine>(chapter.AfterDeathLines) { new NarrativeLine("", chapter.ClosingLine) };
            if (next == null) lines.Add(new NarrativeLine("", "(Prototip: sonraki bölüm henüz yok. Baştan başlıyor.)"));

            return new NarrationState(ctx.Narrator, lines, NarrationStyle.FullScreen, () =>
            {
                if (next != null) progress.SetCurrent(next.Number);
                else progress.Clear();
                RestartLoop();
            });
        }

        // ---------- final (son bölüm) ----------
        //   Keşif → daire kapısına yürü → yürüyüş (siyah ekran) → kavşakta yüzleşme → son seçimi → Son A / Son B → baştan

        IState MemoryBoxScene()
        {
            if (!player.TryGetComponent(out SitDownView sit)) sit = player.gameObject.AddComponent<SitDownView>();
            return new MemoryBoxState(ctx, chapter.Finale, MemoryBox.Find(), sit, IsInMemoryBox, CollectedClueNames(),
                                      () => machine.ChangeTo(LeaveHome()));
        }

        // Kutuda: önceki gecelerde bulunan her şey + son gecenin kendi eşyaları (fotoğraf, yüzük, mektup).
        bool IsInMemoryBox(string clueId)
        {
            foreach (var clue in chapter.Clues)
                if (clue != null && clue.Id == clueId) return true;
            return repository.IsCollected(clueId);
        }

        IState LeaveHome()
        {
            // Daire kapısı kendiliğinden açılır; oyuncu eşiğe gelince yürüyüş başlar.
            var exit = ApartmentExitDoor.Find();
            if (exit != null) exit.Open();
            else Debug.LogWarning("[ChapterDirector] Daire kapısı işaretli değil; finalde açılacak kapı yok.", this);
            return new FollowState(ctx, () => machine.ChangeTo(Walk()));
        }

        IState Walk() => new NarrationState(ctx.Narrator, chapter.Finale.WalkLines, NarrationStyle.FullScreen, () => machine.ChangeTo(Confront()));

        IState Confront()
        {
            var mount = player.GetComponent<CameraMount>();
            return new FinaleConfrontState(ctx, chapter.Finale, player.transform,
                                           mount != null ? mount.Camera.transform : player.transform, player.GetComponent<PlayerLook>(),
                                           FindAnyObjectByType<RainAmbience>(), FindAnyObjectByType<ThunderStorm>(),
                                           () => machine.ChangeTo(FinalChoice()));
        }

        IState FinalChoice() => new FinalChoiceState(ctx.Choices, chapter.Finale,
                                                     accept => machine.ChangeTo(accept ? AcceptEnding() : ContinueEnding()));

        IState AcceptEnding() => new EndingAcceptState(ctx, chapter.Finale, CollectedClueNames(), EndGame);

        IState ContinueEnding()
        {
            if (!player.TryGetComponent(out EndingCinematicView cinematic)) cinematic = player.gameObject.AddComponent<EndingCinematicView>();
            return new EndingContinueState(ctx, chapter.Finale, cinematic, music, EndGame);
        }

        // Test: istenen bölümü baştan başlat (önceki gecelerin kayıtları olduğu gibi kalır).
        void JumpTo(int chapterNumber)
        {
            if (catalog == null || catalog.ByNumber(chapterNumber) == null)
            {
                Debug.LogWarning($"[ChapterDirector] Bölüm {chapterNumber} yok.", this);
                return;
            }
            if (playTestChapter) Debug.LogWarning("[ChapterDirector] 'Play Test Chapter' işaretli; atlama yerine o bölüm açılır.", this);
            Debug.Log($"[ChapterDirector] Test: Bölüm {chapterNumber}'e atlanıyor.", this);
            AudioListener.pause = false;
            progress.SetCurrent(chapterNumber);
            RestartLoop();
        }

        // Oyun bitti: kayıtlar silinir, oyun baştan başlar.
        void EndGame()
        {
            Debug.Log("[ChapterDirector] Oyun bitti. Kayıtlar sıfırlandı, 1. bölümden başlıyor.", this);
            AudioListener.pause = false; // Son B'deki sessizlik yeni oyuna taşınmasın
            repository.Clear();
            progress.Clear();
            RestartLoop();
        }

        // Bütün geceler boyunca toplanan ipuçları, bölüm sırasıyla (finaldeki kutu için).
        string CollectedClueNames()
        {
            var names = new List<string>();
            if (catalog == null) return "";
            foreach (var c in catalog.Chapters)
            {
                if (c == null) continue;
                foreach (var clue in c.Clues)
                    if (clue != null && repository.IsCollected(clue.Id)) names.Add(clue.DisplayName);
            }
            return string.Join(", ", names);
        }

        // ---------- kurulum yardımcıları ----------

        ChapterDefinition ChooseChapter()
        {
            if (playTestChapter || catalog == null) return chapter;
            var saved = catalog.ByNumber(progress.CurrentChapter);
            return saved != null ? saved : catalog.First;
        }

        // İçinde ipucu olan çekmece/dolap her gece kapalı başlar; ipucunu bulmak için açılması gerekir.
        static void CloseClueContainers()
        {
            var closed = new HashSet<ToggleAnimatorInteractable>();
            foreach (var clue in FindObjectsByType<ClueObject>(FindObjectsInactive.Include))
            {
                var container = clue.GetComponentInParent<ToggleAnimatorInteractable>(true);
                if (container != null && closed.Add(container)) container.SnapClosed();
            }
        }

        static void BindClueObjects(ClueTracker tracker)
        {
            var all = FindObjectsByType<ClueObject>(FindObjectsInactive.Include);
            var withExtraSpot = new HashSet<ClueDefinition>();
            foreach (var c in all)
                if (c.IsExtraSpot && c.Clue != null) withExtraSpot.Add(c.Clue);

            foreach (var c in all)
                c.Bind(tracker, withExtraSpot.Contains(c.Clue));
        }

        // Strategy: bölümün bozulma türüne göre doğru bozulma seçilir.
        IHouseBreakdown CreateBreakdown(LightFlickerBreakdown lights, PlayerInputProvider input)
        {
            switch (chapter.BreakdownKind)
            {
                case BreakdownKind.DoorClosing:
                    var marker = ChapterDoorMarker.Find(chapter.Number);
                    if (marker == null || marker.Door == null)
                    {
                        Debug.LogWarning($"[ChapterDirector] Bölüm {chapter.Number} için kapanan kapı işaretlenmemiş; ışık bozulması kullanılıyor. " +
                                         "Kapıyı seç → 'Yedinci Gece → Bölüm → Seçili kapıyı kapanan kapı yap'.", this);
                        return lights;
                    }
                    if (!TryGetComponent(out DoorClosingBreakdown door)) door = gameObject.AddComponent<DoorClosingBreakdown>();
                    door.Construct(marker.Door);
                    Debug.Log($"[ChapterDirector] Kendi kendine kapanacak kapı: '{marker.name}'. İlk ipucunun anısı kapanınca başlar.", marker);
                    return door;

                case BreakdownKind.FloorSway:
                    // Sahneye bu bileşenden önce eklenmiş oyuncularda RequireComponent kendiliğinden eklemez.
                    if (!input.TryGetComponent(out PlayerSway sway)) sway = input.gameObject.AddComponent<PlayerSway>();
                    if (!TryGetComponent(out FloorSwayBreakdown floor)) floor = gameObject.AddComponent<FloorSwayBreakdown>();
                    floor.Construct(sway);
                    return floor;

                case BreakdownKind.DoorLockSequence:
                    if (!TryGetComponent(out DoorLockBreakdown locks)) locks = gameObject.AddComponent<DoorLockBreakdown>();
                    return locks;

                case BreakdownKind.IndoorRain:
                    if (!TryGetComponent(out IndoorRainBreakdown indoorRain)) indoorRain = gameObject.AddComponent<IndoorRainBreakdown>();
                    var mount = input.GetComponent<CameraMount>();
                    indoorRain.Construct(input.GetComponent<PlayerMotor>(), mount != null ? mount.Camera.transform : null,
                                         FindAnyObjectByType<RainAmbience>());
                    return indoorRain;

                case BreakdownKind.WallsDissolve:
                    if (!TryGetComponent(out WallsDissolveBreakdown walls)) walls = gameObject.AddComponent<WallsDissolveBreakdown>();
                    walls.Construct(FindAnyObjectByType<ThunderStorm>());
                    return walls;

                default:
                    return lights;
            }
        }

        // Döngü: aynı gece baştan başlar.
        static void RestartLoop()
        {
            var scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
            if (scene.buildIndex < 0) // sahne Build listesinde değilse editörde yine de yükle
            {
                UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path, new LoadSceneParameters(LoadSceneMode.Single));
                return;
            }
#endif
            SceneManager.LoadScene(scene.buildIndex);
        }

        static PlayerTriggerZone FindDeathZone(int chapterNumber)
        {
            PlayerTriggerZone any = null;
            foreach (var zone in FindObjectsByType<PlayerTriggerZone>(FindObjectsInactive.Exclude))
            {
                if (zone.ChapterNumber == chapterNumber) return zone;
                if (zone.ChapterNumber == 0) any = zone;
            }
            return any;
        }
    }
}
