using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Characters;
using YedinciGece.Clues;
using YedinciGece.Controls;
using YedinciGece.Data;
using YedinciGece.Flow.States;
using YedinciGece.House;
using YedinciGece.UI;

namespace YedinciGece.Flow
{
    /// <summary>
    /// Bir bölümü baştan sona yönetir. Bütün parçaları bulur, birbirine bağlar (composition root)
    /// ve aşamaları sırayla çalıştırır:
    ///
    ///   Açılış (siyah ekran) → Uyanış (iç ses) → Keşif + ev bozulması → Elif'i bul → Diyalog → (kovalamaca: sonraki adım)
    ///
    /// Kurulum: sahnede boş bir objeye ekle, Chapter alanına bölüm dosyasını sürükle.
    /// </summary>
    [RequireComponent(typeof(NarrationView), typeof(ChapterHudView), typeof(LightFlickerBreakdown))]
    [RequireComponent(typeof(ChoiceView))]
    public sealed class ChapterDirector : MonoBehaviour
    {
        [SerializeField] ChapterDefinition chapter;
        [Tooltip("Boşsa sahnede otomatik aranır")]
        [SerializeField] ElifPresence elif;
        [Tooltip("Prototip için: her Play'de ipucu kayıtlarını sıfırla")]
        [SerializeField] bool resetProgressOnPlay = true;

        readonly StateMachine machine = new StateMachine();
        ChapterContext ctx;

        void Start()
        {
            if (chapter == null)
            {
                Debug.LogError("[ChapterDirector] Chapter alanı boş. Menüden 'Yedinci Gece → Bölüm 1 verisini oluştur' çalıştır.", this);
                enabled = false;
                return;
            }

            var input = FindAnyObjectByType<PlayerInputProvider>();
            var messages = FindAnyObjectByType<MessagePanelView>();
            if (input == null || messages == null)
            {
                Debug.LogError("[ChapterDirector] Sahnede PlayerRig'li bir oyuncu bulunamadı.", this);
                enabled = false;
                return;
            }

            IClueRepository repository = new PlayerPrefsClueRepository();
            if (resetProgressOnPlay) repository.Clear();
            var tracker = new ClueTracker(chapter.Clues, repository);
            foreach (var clueObject in FindObjectsByType<ClueObject>(FindObjectsInactive.Include))
                clueObject.Bind(tracker);

            if (elif == null) elif = FindAnyObjectByType<ElifPresence>(FindObjectsInactive.Include);
            if (elif != null) elif.Hide();

            var breakdown = GetComponent<LightFlickerBreakdown>();
            breakdown.Restore();

            var narrator = GetComponent<NarrationView>();
            narrator.Construct(input);

            // Sahneye bu bileşenden önce eklenmiş director'larda RequireComponent kendiliğinden eklemez.
            if (!TryGetComponent(out ChoiceView choices)) choices = gameObject.AddComponent<ChoiceView>();
            choices.Construct(input);

            var hud = GetComponent<ChapterHudView>();
            hud.Construct(chapter, tracker, breakdown, input);

            ctx = new ChapterContext(chapter, tracker, narrator, messages, choices, hud, breakdown, elif);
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

        IState Explore() => new ExploreState(ctx, () => machine.ChangeTo(MeetElif()));

        IState MeetElif() => new MeetElifState(ctx, () => machine.ChangeTo(Dialogue()));

        IState Dialogue() => new DialogueState(ctx, chapter.Dialogue, () => machine.ChangeTo(ToBeContinued()));

        IState ToBeContinued()
        {
            var lines = new[] { new NarrativeLine("", "(Prototip: kovalamaca sonraki adımda.)") };
            return new NarrationState(ctx.Narrator, lines, NarrationStyle.FullScreen, null);
        }
    }
}
