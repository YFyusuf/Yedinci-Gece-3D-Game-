using UnityEngine;
using YedinciGece.Controls;
using YedinciGece.Interaction;
using YedinciGece.UI;

namespace YedinciGece.Player
{
    /// <summary>
    /// Oyuncu karakterini kuran tek bileşen. Boş bir objeye bunu eklemek yeterli:
    /// gerekli bütün parçalar (girdi, hareket, bakış, etkileşim, arayüz) otomatik eklenir.
    /// Her parça tek bir işten sorumlu; aralarında sadece arayüzler (interface) üzerinden konuşurlar.
    /// </summary>
    [RequireComponent(typeof(PlayerInputProvider), typeof(CursorLockService), typeof(CameraMount))]
    [RequireComponent(typeof(PlayerMotor), typeof(PlayerLook), typeof(HeadBob))]
    [RequireComponent(typeof(PlayerInteractor), typeof(MessagePanelView), typeof(InteractionPromptView))]
    [RequireComponent(typeof(TouchControlsView), typeof(FirstPersonDeathView), typeof(PlayerSway))]
    [RequireComponent(typeof(EndingCinematicView), typeof(SitDownView))]
    [DisallowMultipleComponent]
    public sealed class PlayerRig : MonoBehaviour { }
}
