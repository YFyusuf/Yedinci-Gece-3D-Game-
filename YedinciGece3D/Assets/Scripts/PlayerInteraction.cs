using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Oyuncunun baktığı objeyi bulur, ekranda nişangah ve "[E] Fotoğraf" yazısı gösterir,
/// anı metinlerini açar. FirstPersonController ile aynı objeye eklenir.
/// (Prototip arayüzü: OnGUI. Gerçek arayüz sonra yapılacak.)
/// </summary>
[RequireComponent(typeof(FirstPersonController))]
public class PlayerInteraction : MonoBehaviour
{
    public float reach = 2.2f;

    FirstPersonController fps;
    Interactable current;
    string msgTitle, msgText;
    bool messageOpen;
    int messageOpenedFrame;
    bool touchInteract;

    GUIStyle sPrompt, sTitle, sText, sHint, sButton;

    void Awake() => fps = GetComponent<FirstPersonController>();

    public void ShowMessage(string title, string text)
    {
        msgTitle = title;
        msgText = text;
        messageOpen = true;
        messageOpenedFrame = Time.frameCount;
        fps.inputLocked = true;
    }

    void CloseMessage()
    {
        messageOpen = false;
        fps.inputLocked = false;
    }

    void Update()
    {
        bool pressed = touchInteract
                       || (Keyboard.current != null && (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame));
        touchInteract = false;

        if (messageOpen)
        {
            bool click = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
            bool tap = Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
            if (Time.frameCount != messageOpenedFrame && (pressed || click || tap)) CloseMessage();
            return;
        }

        current = null;
        var cam = fps.Cam;
        var ray = new Ray(cam.transform.position, cam.transform.forward);
        if (Physics.Raycast(ray, out var hit, reach, ~0, QueryTriggerInteraction.Collide))
            current = hit.collider.GetComponentInParent<Interactable>();

        if (pressed && current != null) current.Interact(this);
    }

    void OnGUI()
    {
        EnsureStyles();
        float s = Screen.height / 1080f;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f));
        float W = Screen.width / s, H = 1080f;

        if (messageOpen)
        {
            var panel = new Rect(W / 2f - 750f, H - 340f, 1500f, 300f);
            Fill(panel, new Color(0.02f, 0.03f, 0.05f, 0.9f));
            GUI.Label(new Rect(panel.x + 40f, panel.y + 25f, panel.width - 80f, 40f), msgTitle, sTitle);
            GUI.Label(new Rect(panel.x + 40f, panel.y + 75f, panel.width - 80f, 170f), msgText, sText);
            GUI.Label(new Rect(panel.x + 40f, panel.yMax - 50f, panel.width - 80f, 40f), "devam: E / tıkla / dokun", sHint);
            return;
        }

        // Nişangah
        var c = new Vector2(W / 2f, H / 2f);
        Fill(new Rect(c.x - 3f, c.y - 3f, 6f, 6f), current != null ? new Color(1f, 0.85f, 0.45f) : new Color(1f, 1f, 1f, 0.6f));

        if (current != null)
            GUI.Label(new Rect(c.x - 400f, c.y + 25f, 800f, 50f), "[E]  " + current.label, sPrompt);

        // Telefon için etkileşim butonu
        if (Touchscreen.current != null)
        {
            var r = new Rect(W - 260f, H - 260f, 200f, 200f);
            fps.InteractButtonRect = new Rect(r.x * s, r.y * s, r.width * s, r.height * s);
            GUI.enabled = current != null;
            if (GUI.Button(r, "EL", sButton)) touchInteract = true;
            GUI.enabled = true;
        }
    }

    void EnsureStyles()
    {
        if (sPrompt != null) return;
        sPrompt = new GUIStyle(GUI.skin.label) { fontSize = 32, alignment = TextAnchor.MiddleCenter };
        sPrompt.normal.textColor = Color.white;
        sTitle = new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold };
        sTitle.normal.textColor = new Color(1f, 0.8f, 0.45f);
        sText = new GUIStyle(GUI.skin.label) { fontSize = 34, wordWrap = true };
        sText.normal.textColor = Color.white;
        sHint = new GUIStyle(GUI.skin.label) { fontSize = 22, alignment = TextAnchor.MiddleRight };
        sHint.normal.textColor = new Color(1f, 1f, 1f, 0.4f);
        sButton = new GUIStyle(GUI.skin.button) { fontSize = 40, fontStyle = FontStyle.Bold };
    }

    static void Fill(Rect r, Color c)
    {
        var old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }
}
