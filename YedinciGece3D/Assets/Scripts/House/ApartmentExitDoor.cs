using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.House
{
    /// <summary>
    /// Dairenin dışarı açılan kapısını işaretler. Finalde kendiliğinden açılır.
    /// Dışarısı henüz yapılmadığı için kapının hemen dışında görünmez bir duvar vardır; oyuncu boşluğa düşmez.
    /// Otomatik kurulum bu işareti dışında zemin olmayan kapıya kendisi koyar.
    /// </summary>
    public sealed class ApartmentExitDoor : MonoBehaviour
    {
        /// <summary>Kapının açılır-kapanır parçası (paket kapıları için oyun başında eklenir).</summary>
        public ToggleAnimatorInteractable Door => GetComponentInChildren<ToggleAnimatorInteractable>(true);

        public void Open()
        {
            var door = Door;
            if (door == null)
            {
                Debug.LogWarning($"[Kapı] '{name}' üzerinde açılır-kapanır kapı bulunamadı.", this);
                return;
            }
            door.SetLocked(false);
            door.SetOpen(true);
        }

        public static ApartmentExitDoor Find() => FindAnyObjectByType<ApartmentExitDoor>(FindObjectsInactive.Exclude);
    }
}
