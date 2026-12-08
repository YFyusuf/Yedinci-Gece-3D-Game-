using UnityEngine;
using UnityEngine.InputSystem;
using YedinciGece.Controls;
using YedinciGece.Interaction;

namespace YedinciGece.UI
{
    /// <summary>Dokunmatik ekranda etkileşim butonunu çizer. Dokunmatik yoksa hiçbir şey göstermez.</summary>
    [RequireComponent(typeof(PlayerInteractor), typeof(PlayerInputProvider))]
    public sealed class TouchControlsView : MonoBehaviour
    {
        [SerializeField] float buttonSize = 200f;
        [SerializeField] float margin = 60f;

        PlayerInteractor interactor;
        IInputService input;
        GUIStyle buttonStyle;

        void Awake()
        {
            interactor = GetComponent<PlayerInteractor>();
            input = GetComponent<IInputService>();
        }

        void OnGUI()
        {
            if (Touchscreen.current == null || input.IsBlocked) return;
            if (buttonStyle == null) buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 40, fontStyle = FontStyle.Bold };

            var screen = GuiKit.BeginScaled();
            var rect = new Rect(screen.x - buttonSize - margin, screen.y - buttonSize - margin, buttonSize, buttonSize);
            input.VirtualButtons.BlockedArea = GuiKit.ToScreen(rect);

            GUI.enabled = interactor.Current != null;
            if (GUI.Button(rect, "EL", buttonStyle)) input.VirtualButtons.PressInteract();
            GUI.enabled = true;
        }
    }
}
