using System;
using UnityEngine;
using YedinciGece.Controls;

namespace YedinciGece.UI
{
    /// <summary>Anı metinlerini ekranın altında gösterir. Açıkken karakteri durdurur.</summary>
    [RequireComponent(typeof(PlayerInputProvider))]
    public sealed class MessagePanelView : MonoBehaviour, IMessagePresenter
    {
        IInputService input;
        string title, body;
        int openedFrame;
        float openedAt;
        GUIStyle titleStyle, bodyStyle, hintStyle;

        public bool IsOpen { get; private set; }
        public event Action Closed;

        void Awake() => input = GetComponent<IInputService>();

        public void Show(string title, string body)
        {
            this.title = title;
            this.body = body;
            openedFrame = Time.frameCount;
            openedAt = Time.unscaledTime;
            IsOpen = true;
            input.Block(this);
        }

        // LateUpdate: kapatan tuş aynı karede yeni bir etkileşimi tetiklemesin.
        void LateUpdate()
        {
            if (!IsOpen || Time.frameCount == openedFrame) return;
            if (CanClose && input.Actions.ConfirmPressed) Close();
        }

        // Anı okunacak kadar ekranda kalmadan kapanmaz.
        bool CanClose => Time.unscaledTime >= openedAt + ReadingTime.For(title, body);

        void Close()
        {
            IsOpen = false;
            input.Unblock(this);
            Closed?.Invoke();
        }

        void OnDisable()
        {
            if (IsOpen) Close();
        }

        void OnGUI()
        {
            if (!IsOpen) return;
            EnsureStyles();
            var screen = GuiKit.BeginScaled();

            var panel = new Rect(screen.x / 2f - 750f, screen.y - 340f, 1500f, 300f);
            GuiKit.Fill(panel, new Color(0.02f, 0.03f, 0.05f, 0.9f));
            GUI.Label(new Rect(panel.x + 40f, panel.y + 25f, panel.width - 80f, 40f), title, titleStyle);
            GUI.Label(new Rect(panel.x + 40f, panel.y + 75f, panel.width - 80f, 170f), body, bodyStyle);
            if (CanClose) GUI.Label(new Rect(panel.x + 40f, panel.yMax - 50f, panel.width - 80f, 40f), "devam: E / tıkla / dokun", hintStyle);
        }

        void EnsureStyles()
        {
            if (titleStyle != null) return;
            titleStyle = GuiKit.Label(30, new Color(1f, 0.8f, 0.45f), bold: true);
            bodyStyle = GuiKit.Label(34, Color.white);
            hintStyle = GuiKit.Label(22, new Color(1f, 1f, 1f, 0.4f), TextAnchor.MiddleRight);
        }
    }
}
