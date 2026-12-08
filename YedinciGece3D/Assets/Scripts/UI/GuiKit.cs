using UnityEngine;

namespace YedinciGece.UI
{
    /// <summary>
    /// Prototip arayüzü (OnGUI) için ortak yardımcılar. Her ekran 1080 piksel yükseklik varsayılarak çizilir.
    /// Gerçek arayüze (UI Toolkit / uGUI) geçince sadece View sınıfları değişecek.
    /// </summary>
    public static class GuiKit
    {
        public const float ReferenceHeight = 1080f;

        public static float Scale => Screen.height / ReferenceHeight;

        /// <summary>Ölçeği ayarlar ve sanal ekran boyutunu döndürür.</summary>
        public static Vector2 BeginScaled()
        {
            float s = Scale;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(s, s, 1f));
            return new Vector2(Screen.width / s, ReferenceHeight);
        }

        /// <summary>Sanal koordinattaki alanı gerçek ekran (GUI) koordinatına çevirir.</summary>
        public static Rect ToScreen(Rect virtualRect)
        {
            float s = Scale;
            return new Rect(virtualRect.x * s, virtualRect.y * s, virtualRect.width * s, virtualRect.height * s);
        }

        public static void Fill(Rect r, Color c)
        {
            var old = GUI.color;
            GUI.color = c;
            GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = old;
        }

        public static GUIStyle Label(int size, Color color, TextAnchor anchor = TextAnchor.UpperLeft, bool bold = false)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = size,
                alignment = anchor,
                wordWrap = true,
                fontStyle = bold ? FontStyle.Bold : FontStyle.Normal,
            };
            style.normal.textColor = color;
            return style;
        }
    }
}
