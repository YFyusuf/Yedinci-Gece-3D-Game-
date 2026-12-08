using System;
using System.Collections.Generic;
using UnityEngine;
using YedinciGece.Controls;
using YedinciGece.Data;

namespace YedinciGece.UI
{
    /// <summary>
    /// Diyalog seçeneklerini ekranın altında düğme olarak çizer (prototip, OnGUI).
    /// Seçim: tıkla / dokun, 1-2-3 tuşları ya da ok tuşları + Enter/E.
    /// Açıkken karakter durur ve fare imleci serbest kalır; kapanınca eski hâline döner.
    /// </summary>
    public sealed class ChoiceView : MonoBehaviour, IChoicePresenter
    {
        const float ButtonHeight = 78f;
        const float ButtonGap = 14f;
        const float PanelWidth = 1500f;

        IInputService input;
        NarrativeLine context;
        IReadOnlyList<ChoiceOption> options;
        Action<int> onChosen;
        int openedFrame;
        int selected;
        CursorLockMode previousLock;
        bool previousVisible;
        GUIStyle speakerStyle, contextStyle, buttonStyle, buttonSelectedStyle, specialStyle, hintStyle;

        public bool IsOpen { get; private set; }

        public void Construct(IInputService inputService) => input = inputService;

        public void Present(NarrativeLine contextLine, IReadOnlyList<ChoiceOption> choiceOptions, Action<int> chosen)
        {
            if (choiceOptions == null || choiceOptions.Count == 0)
            {
                chosen?.Invoke(-1);
                return;
            }

            context = contextLine;
            options = choiceOptions;
            onChosen = chosen;
            selected = 0;
            openedFrame = Time.frameCount;

            if (!IsOpen)
            {
                input?.Block(this);
                previousLock = Cursor.lockState;
                previousVisible = Cursor.visible;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            IsOpen = true;
        }

        void OnGUI()
        {
            if (!IsOpen) return;
            GUI.depth = -9;
            EnsureStyles();
            var screen = GuiKit.BeginScaled();

            bool acceptInput = Time.frameCount > openedFrame; // seçenekleri açan tuş hemen seçim yapmasın
            if (acceptInput && HandleKeys()) return;

            float buttonsHeight = options.Count * (ButtonHeight + ButtonGap);
            var panel = new Rect(screen.x / 2f - PanelWidth / 2f, screen.y - buttonsHeight - 220f, PanelWidth, buttonsHeight + 190f);
            GuiKit.Fill(panel, new Color(0.02f, 0.03f, 0.05f, 0.88f));

            float y = panel.y + 20f;
            if (!string.IsNullOrEmpty(context.speaker))
                GUI.Label(new Rect(panel.x + 40f, y, panel.width - 80f, 40f), context.speaker, speakerStyle);
            GUI.Label(new Rect(panel.x + 40f, y + 40f, panel.width - 80f, 80f), context.text, contextStyle);
            y += 130f;

            for (int i = 0; i < options.Count; i++)
            {
                var option = options[i];
                var rect = new Rect(panel.x + 40f, y, panel.width - 80f, ButtonHeight);
                bool isSelected = i == selected;
                GuiKit.Fill(rect, isSelected ? new Color(1f, 1f, 1f, 0.14f) : new Color(1f, 1f, 1f, 0.05f));

                string label = $"{i + 1}.  {(option.Highlighted ? "★ " : "")}{option.Text}";
                var style = option.Highlighted ? specialStyle : (isSelected ? buttonSelectedStyle : buttonStyle);
                if (GUI.Button(rect, label, style) && acceptInput)
                {
                    Choose(i);
                    return;
                }
                y += ButtonHeight + ButtonGap;
            }

            GUI.Label(new Rect(panel.x + 40f, panel.yMax - 45f, panel.width - 80f, 35f), "seç: tıkla / dokun / 1-2-3", hintStyle);
        }

        bool HandleKeys()
        {
            var e = Event.current;
            if (e.type != EventType.KeyDown) return false;

            int digit = e.keyCode - KeyCode.Alpha1;
            if (digit < 0 || digit >= options.Count) digit = e.keyCode - KeyCode.Keypad1;
            if (digit >= 0 && digit < options.Count)
            {
                Choose(digit);
                return true;
            }

            switch (e.keyCode)
            {
                case KeyCode.UpArrow:
                case KeyCode.W:
                    selected = (selected - 1 + options.Count) % options.Count;
                    e.Use();
                    break;
                case KeyCode.DownArrow:
                case KeyCode.S:
                    selected = (selected + 1) % options.Count;
                    e.Use();
                    break;
                case KeyCode.Return:
                case KeyCode.KeypadEnter:
                case KeyCode.E:
                case KeyCode.Space:
                    Choose(selected);
                    return true;
            }
            return false;
        }

        void Choose(int index)
        {
            Close();
            var done = onChosen;
            onChosen = null;
            done?.Invoke(index);
        }

        void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            input?.Unblock(this);
            Cursor.lockState = previousLock;
            Cursor.visible = previousVisible;
        }

        void OnDisable() => Close();

        void EnsureStyles()
        {
            if (speakerStyle != null) return;
            var gold = new Color(1f, 0.8f, 0.45f);
            speakerStyle = GuiKit.Label(30, gold, bold: true);
            contextStyle = GuiKit.Label(34, Color.white);
            buttonStyle = GuiKit.Label(32, new Color(0.85f, 0.85f, 0.85f), TextAnchor.MiddleLeft);
            buttonStyle.padding = new RectOffset(24, 24, 0, 0);
            buttonSelectedStyle = new GUIStyle(buttonStyle);
            buttonSelectedStyle.normal.textColor = Color.white;
            specialStyle = new GUIStyle(buttonStyle) { fontStyle = FontStyle.Bold };
            specialStyle.normal.textColor = gold;
            hintStyle = GuiKit.Label(22, new Color(1f, 1f, 1f, 0.4f), TextAnchor.MiddleRight);
        }
    }
}
