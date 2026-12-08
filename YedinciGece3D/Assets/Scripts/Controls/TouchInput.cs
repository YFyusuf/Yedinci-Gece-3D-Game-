using UnityEngine;
using UnityEngine.InputSystem;

namespace YedinciGece.Controls
{
    /// <summary>
    /// Telefon girdisi.
    /// Ekranın sol yarısında parmağı sürükle = yürü (sonuna kadar itersen hızlı yürü).
    /// Sağ yarısında sürükle = bak. Etkileşim ekrandaki butondan gelir.
    /// </summary>
    public sealed class TouchInput : IPlayerInput, ITickable, IVirtualButtonSink
    {
        readonly float lookSensitivity;
        readonly float joystickRadius; // ekran yüksekliğinin oranı

        int moveTouchId = -1, lookTouchId = -1;
        Vector2 moveOrigin, move, look;
        bool interactQueued, interactThisFrame, tapThisFrame;

        public TouchInput(float lookSensitivity, float joystickRadius)
        {
            this.lookSensitivity = lookSensitivity;
            this.joystickRadius = joystickRadius;
        }

        public Vector2 Move => move;
        public Vector2 Look => look;
        public bool Sprint => move.magnitude > 0.95f;
        public bool InteractPressed => interactThisFrame;
        public bool ConfirmPressed => interactThisFrame || tapThisFrame;

        public Rect BlockedArea { private get; set; }

        public void PressInteract() => interactQueued = true;

        public void Tick()
        {
            // Buton OnGUI'de (Update'ten sonra) basılır; bir sonraki karede okunur.
            interactThisFrame = interactQueued;
            interactQueued = false;
            look = Vector2.zero;

            var ts = Touchscreen.current;
            if (ts == null)
            {
                moveTouchId = lookTouchId = -1;
                move = Vector2.zero;
                tapThisFrame = false;
                return;
            }

            tapThisFrame = ts.primaryTouch.press.wasPressedThisFrame;
            bool moveSeen = false, lookSeen = false;
            float radiusPx = Screen.height * joystickRadius;

            foreach (var t in ts.touches)
            {
                if (!t.press.isPressed) continue;
                int id = t.touchId.ReadValue();
                Vector2 pos = t.position.ReadValue();

                if (id == moveTouchId)
                {
                    moveSeen = true;
                    move = Vector2.ClampMagnitude((pos - moveOrigin) / radiusPx, 1f);
                }
                else if (id == lookTouchId)
                {
                    lookSeen = true;
                    look += t.delta.ReadValue() * lookSensitivity;
                }
                else if (t.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    // Dokunma koordinatında y yukarı, GUI koordinatında aşağı doğru artar.
                    var guiPos = new Vector2(pos.x, Screen.height - pos.y);
                    if (BlockedArea.Contains(guiPos)) continue;

                    if (pos.x < Screen.width * 0.5f && moveTouchId == -1)
                    {
                        moveTouchId = id;
                        moveOrigin = pos;
                        moveSeen = true;
                    }
                    else if (pos.x >= Screen.width * 0.5f && lookTouchId == -1)
                    {
                        lookTouchId = id;
                        lookSeen = true;
                    }
                }
            }

            if (!moveSeen) { moveTouchId = -1; move = Vector2.zero; }
            if (!lookSeen) lookTouchId = -1;
        }
    }
}
