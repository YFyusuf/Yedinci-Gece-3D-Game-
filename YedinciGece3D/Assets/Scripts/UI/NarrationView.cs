using System;
using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Controls;
using YedinciGece.Data;

namespace YedinciGece.UI
{
    /// <summary>
    /// Anlatım satırlarını çizer. Oynarken karakter durur. Tam ekran anlatım bitince siyah yavaşça açılır.
    /// Bağımlılığı (girdi) dışarıdan verilir: <see cref="Construct"/>.
    /// </summary>
    public sealed class NarrationView : MonoBehaviour, INarrator, IScreenCurtain
    {
        [SerializeField] float fadeOutSeconds = 1.2f;
        [Tooltip("İstemsiz patlama yazısının titreme genliği (sanal piksel)")]
        [SerializeField] float outburstShake = 6f;

        IInputService input;
        IReadOnlyList<NarrativeLine> lines;
        NarrationStyle style;
        Action onComplete;
        int index;
        int startedFrame;
        float lineShownAt;
        float blackAlpha;
        bool covered;
        GUIStyle centerStyle, speakerCenterStyle, speakerStyle, textStyle, outburstStyle, hintStyle, hintCenterStyle;

        public bool IsPlaying { get; private set; }

        public void Construct(IInputService inputService) => input = inputService;

        public void Cover()
        {
            covered = true;
            blackAlpha = 1f;
        }

        /// <summary>Karanlığı serbest bırakır; ekran yavaşça açılır (tam ekran anlatım sürmüyorsa).</summary>
        public void Uncover() => covered = false;

        public void Play(IReadOnlyList<NarrativeLine> narrativeLines, NarrationStyle narrationStyle, Action completed)
        {
            if (narrativeLines == null || narrativeLines.Count == 0)
            {
                completed?.Invoke();
                return;
            }

            lines = narrativeLines;
            style = narrationStyle;
            onComplete = completed;
            index = 0;
            startedFrame = Time.frameCount;
            lineShownAt = Time.unscaledTime;
            if (style == NarrationStyle.FullScreen) blackAlpha = 1f;

            if (!IsPlaying) input?.Block(this);
            IsPlaying = true;
        }

        // LateUpdate: geçme tuşu aynı karede başka bir etkileşimi tetiklemesin.
        void LateUpdate()
        {
            bool fullScreenShowing = IsPlaying && style == NarrationStyle.FullScreen;
            if (!fullScreenShowing && !covered && blackAlpha > 0f)
                blackAlpha = Mathf.MoveTowards(blackAlpha, 0f, Time.deltaTime / fadeOutSeconds);

            if (!IsPlaying) return;
            if (Time.frameCount == startedFrame || input == null || !CanContinue || !input.Actions.ConfirmPressed) return;

            index++;
            lineShownAt = Time.unscaledTime;
            if (index < lines.Count) return;

            IsPlaying = false;
            input.Unblock(this);
            var done = onComplete;
            onComplete = null;
            done?.Invoke(); // yeni bir anlatım başlatabilir
        }

        // Yazı okunacak kadar ekranda kalmadan geçilemez.
        bool CanContinue => IsPlaying && Time.unscaledTime >= lineShownAt + ReadingTime.For(lines[index].speaker, lines[index].text);

        void OnGUI()
        {
            if (!IsPlaying && blackAlpha <= 0f) return;
            GUI.depth = -10; // HUD'un üstünde
            EnsureStyles();
            var screen = GuiKit.BeginScaled();

            if (blackAlpha > 0f) GuiKit.Fill(new Rect(0, 0, screen.x, screen.y), new Color(0f, 0f, 0f, blackAlpha));
            if (!IsPlaying) return;

            var line = lines[index];
            if (style == NarrationStyle.FullScreen)
            {
                if (!string.IsNullOrEmpty(line.speaker))
                    GUI.Label(new Rect(screen.x / 2f - 700f, screen.y / 2f - 130f, 1400f, 50f), line.speaker, speakerCenterStyle);
                GUI.Label(new Rect(screen.x / 2f - 700f, screen.y / 2f - 80f, 1400f, 200f), line.text, centerStyle);
                if (CanContinue) GUI.Label(new Rect(0f, screen.y - 80f, screen.x, 40f), "devam: E / tıkla / dokun", hintCenterStyle);
                return;
            }

            var panel = new Rect(screen.x / 2f - 750f, screen.y - 300f, 1500f, 260f);
            GuiKit.Fill(panel, new Color(0.02f, 0.03f, 0.05f, 0.85f));
            if (!string.IsNullOrEmpty(line.speaker))
                GUI.Label(new Rect(panel.x + 40f, panel.y + 25f, panel.width - 80f, 40f), line.speaker, speakerStyle);
            var textRect = new Rect(panel.x + 40f, panel.y + 75f, panel.width - 80f, 130f);
            if (style == NarrationStyle.Outburst)
            {
                // Kendi isteğiyle söylemiyor: yazı titrer.
                float t = Time.unscaledTime * 40f;
                textRect.position += new Vector2(Mathf.PerlinNoise(t, 0f) - 0.5f, Mathf.PerlinNoise(0f, t) - 0.5f) * (2f * outburstShake);
                GUI.Label(textRect, line.text, outburstStyle);
            }
            else
            {
                GUI.Label(textRect, line.text, textStyle);
            }
            if (CanContinue) GUI.Label(new Rect(panel.x + 40f, panel.yMax - 50f, panel.width - 80f, 40f), "devam: E / tıkla / dokun", hintStyle);
        }

        void OnDisable()
        {
            if (IsPlaying) input?.Unblock(this);
            IsPlaying = false;
        }

        void EnsureStyles()
        {
            if (centerStyle != null) return;
            var gold = new Color(1f, 0.8f, 0.45f);
            var faint = new Color(1f, 1f, 1f, 0.4f);
            centerStyle = GuiKit.Label(42, Color.white, TextAnchor.MiddleCenter);
            speakerCenterStyle = GuiKit.Label(30, gold, TextAnchor.MiddleCenter, bold: true);
            speakerStyle = GuiKit.Label(30, gold, bold: true);
            textStyle = GuiKit.Label(34, Color.white);
            outburstStyle = GuiKit.Label(40, new Color(1f, 0.55f, 0.5f), bold: true);
            hintStyle = GuiKit.Label(22, faint, TextAnchor.MiddleRight);
            hintCenterStyle = GuiKit.Label(22, faint, TextAnchor.MiddleCenter);
        }
    }
}
