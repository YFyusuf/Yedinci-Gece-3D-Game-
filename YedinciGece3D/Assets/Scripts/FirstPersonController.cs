using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Birinci şahıs karakter (Mert).
/// PC: WASD ile yürü, fare ile bak, Shift ile hızlı yürü. Oyun ekranına tıklayınca fare kilitlenir, Esc ile bırakılır.
/// Telefon: ekranın sol yarısında parmağı sürükle = yürü, sağ yarısında sürükle = bak.
///
/// Kurulum: boş bir objeye ekle. Main Camera'yı kendisi bulup kafa hizasına yerleştirir.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Hareket")]
    public float walkSpeed = 2.0f;
    public float fastSpeed = 3.4f;
    public float gravity = 20f;

    [Header("Bakış")]
    public float eyeHeight = 1.65f;
    public float mouseSensitivity = 0.08f;
    public float touchSensitivity = 0.15f;
    public float maxLookAngle = 80f;

    [Header("Kafa sallanması")]
    public float bobAmount = 0.035f;
    public float bobSpeed = 9f;

    [Header("Telefon")]
    [Tooltip("Sol joystick için parmağın gidebileceği en uzak mesafe (ekran yüksekliğinin oranı)")]
    public float joystickRadius = 0.12f;

    /// <summary>Diyalog, anı metni vb. açıkken true yapılır; karakter durur.</summary>
    [HideInInspector] public bool inputLocked;

    public Camera Cam { get; private set; }
    public Vector2 TouchMove => touchMove;
    public Vector2 TouchMoveOrigin => moveOrigin;
    public bool TouchMoveActive => moveTouchId != -1;
    public Rect InteractButtonRect { get; set; } // dokunmada bakış başlatmasın diye

    CharacterController controller;
    float pitch;
    float verticalVelocity;
    float bobTimer;

    int moveTouchId = -1, lookTouchId = -1;
    Vector2 moveOrigin, touchMove, touchLookDelta;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        controller.height = 1.8f;
        controller.radius = 0.3f;
        controller.center = new Vector3(0f, 0.9f, 0f);
        controller.stepOffset = 0.35f;

        Cam = GetComponentInChildren<Camera>();
        if (Cam == null) Cam = Camera.main;
        if (Cam == null) Cam = new GameObject("Kamera").AddComponent<Camera>();

        Cam.transform.SetParent(transform, false);
        Cam.transform.localPosition = new Vector3(0f, eyeHeight, 0f);
        Cam.transform.localRotation = Quaternion.identity;
        Cam.nearClipPlane = 0.05f;
    }

    void Update()
    {
        ReadTouches();
        HandleCursorLock();

        if (!inputLocked) Look();
        Move();
    }

    void HandleCursorLock()
    {
        if (Touchscreen.current != null && Mouse.current == null) return;
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (mouse != null && mouse.leftButton.wasPressedThisFrame && !inputLocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Look()
    {
        Vector2 delta = touchLookDelta * touchSensitivity;
        if (Mouse.current != null && Cursor.lockState == CursorLockMode.Locked)
            delta += Mouse.current.delta.ReadValue() * mouseSensitivity;

        transform.Rotate(0f, delta.x, 0f);
        pitch = Mathf.Clamp(pitch - delta.y, -maxLookAngle, maxLookAngle);
        Cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void Move()
    {
        Vector2 input = Vector2.zero;
        bool fast = false;
        if (!inputLocked)
        {
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) input.y += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) input.y -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) input.x += 1f;
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) input.x -= 1f;
                fast = kb.leftShiftKey.isPressed;
            }
            input += touchMove;
            if (touchMove.magnitude > 0.95f) fast = true; // joystick sonuna kadar itilirse hızlı yürü
            input = Vector2.ClampMagnitude(input, 1f);
        }

        Vector3 move = (transform.right * input.x + transform.forward * input.y) * (fast ? fastSpeed : walkSpeed);

        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity -= gravity * Time.deltaTime;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        // Yürürken kafa hafifçe sallanır
        float speed01 = input.magnitude;
        if (speed01 > 0.1f && controller.isGrounded)
        {
            bobTimer += Time.deltaTime * bobSpeed * (fast ? 1.4f : 1f);
            float y = eyeHeight + Mathf.Sin(bobTimer) * bobAmount * speed01;
            Cam.transform.localPosition = new Vector3(0f, y, 0f);
        }
        else
        {
            bobTimer = 0f;
            var p = Cam.transform.localPosition;
            Cam.transform.localPosition = new Vector3(0f, Mathf.Lerp(p.y, eyeHeight, Time.deltaTime * 8f), 0f);
        }
    }

    void ReadTouches()
    {
        touchLookDelta = Vector2.zero;
        var ts = Touchscreen.current;
        if (ts == null) { moveTouchId = lookTouchId = -1; touchMove = Vector2.zero; return; }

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
                touchMove = Vector2.ClampMagnitude((pos - moveOrigin) / radiusPx, 1f);
            }
            else if (id == lookTouchId)
            {
                lookSeen = true;
                touchLookDelta += t.delta.ReadValue();
            }
            else if (t.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
            {
                // GUI koordinatı (y aşağı) ile dokunma koordinatı (y yukarı) farklı
                var guiPos = new Vector2(pos.x, Screen.height - pos.y);
                if (InteractButtonRect.Contains(guiPos)) continue;

                if (pos.x < Screen.width * 0.5f && moveTouchId == -1)
                {
                    moveTouchId = id; moveOrigin = pos; moveSeen = true;
                }
                else if (pos.x >= Screen.width * 0.5f && lookTouchId == -1)
                {
                    lookTouchId = id; lookSeen = true;
                }
            }
        }

        if (!moveSeen) { moveTouchId = -1; touchMove = Vector2.zero; }
        if (!lookSeen) lookTouchId = -1;
    }
}
