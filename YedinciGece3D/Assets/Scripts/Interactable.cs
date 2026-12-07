using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Etkileşime girilebilen obje: ipucu, kapı, Elif...
/// Bir objeye ekle (objede Collider olmalı). Oyuncu ona bakıp E'ye basınca (ya da dokunma butonuna) çalışır.
/// </summary>
public class Interactable : MonoBehaviour
{
    [Tooltip("Bakınca ekranda görünen yazı, örn. 'Fotoğraf'")]
    public string label = "İncele";

    [Tooltip("Etkileşince açılan anı metni (boşsa metin açılmaz)")]
    [TextArea(3, 8)] public string message;

    [Tooltip("İpucu gibi bir kez alınıp kaybolan objeler için işaretle")]
    public bool collectOnUse;

    [Tooltip("Etkileşince ayrıca çalışacak şeyler (ses, kapı açma vb.)")]
    public UnityEvent onInteract;

    public void Interact(PlayerInteraction player)
    {
        onInteract?.Invoke();
        if (!string.IsNullOrWhiteSpace(message)) player.ShowMessage(label, message);
        if (collectOnUse) gameObject.SetActive(false);
    }
}
