using UnityEngine;
using YedinciGece.Controls;
using YedinciGece.Interaction;

namespace YedinciGece.UI
{
    /// <summary>Ekran ortasındaki nişangah ve "[E] Fotoğraf" yazısı. Odak değişimini dinler.</summary>
    [RequireComponent(typeof(PlayerInteractor), typeof(PlayerInputProvider))]
    public sealed class InteractionPromptView : MonoBehaviour
    {
        static readonly Color IdleColor = new Color(1f, 1f, 1f, 0.6f);
        static readonly Color FocusColor = new Color(1f, 0.85f, 0.45f);

        PlayerInteractor interactor;
        IInputService input;
        string prompt;
        GUIStyle promptStyle;

        void Awake()
        {
            interactor = GetComponent<PlayerInteractor>();
            input = GetComponent<IInputService>();
        }

        void OnEnable() => interactor.FocusChanged += OnFocusChanged;
        void OnDisable() => interactor.FocusChanged -= OnFocusChanged;

        void OnFocusChanged(IInteractable target) => prompt = target?.Prompt;

        void OnGUI()
        {
            if (input.IsBlocked) return;
            if (promptStyle == null) promptStyle = GuiKit.Label(32, Color.white, TextAnchor.MiddleCenter);

            var screen = GuiKit.BeginScaled();
            var c = screen / 2f;
            bool focused = !string.IsNullOrEmpty(prompt);

            GuiKit.Fill(new Rect(c.x - 3f, c.y - 3f, 6f, 6f), focused ? FocusColor : IdleColor);
            if (focused) GUI.Label(new Rect(c.x - 400f, c.y + 25f, 800f, 50f), "[E]  " + prompt, promptStyle);
        }
    }
}
