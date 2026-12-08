using UnityEngine;
using YedinciGece.Interaction;

namespace YedinciGece.Audio
{
    /// <summary>Kapı/dolap/çekmece açılıp kapanınca sesini, objenin kendi yerinden çalar.</summary>
    public sealed class ToggleSoundEmitter : MonoBehaviour
    {
        ToggleAnimatorInteractable toggle;
        SoundLibrary.ToggleSounds sounds;
        AudioSource source;

        public void Construct(ToggleAnimatorInteractable target, SoundLibrary.ToggleSounds toggleSounds)
        {
            Unsubscribe();
            toggle = target;
            sounds = toggleSounds;

            if (source == null) source = gameObject.AddComponent<AudioSource>();
            var reference = sounds.open != null ? sounds.open : sounds.close;
            if (reference != null) reference.ConfigureSource(source);

            toggle.Toggled += OnToggled;
            toggle.LockedAttempted += OnLocked;
        }

        void OnToggled(bool opened) => (opened ? sounds.open : sounds.close)?.PlayOneShot(source);

        void OnLocked() => sounds.locked?.PlayOneShot(source);

        void OnDestroy() => Unsubscribe();

        void Unsubscribe()
        {
            if (toggle == null) return;
            toggle.Toggled -= OnToggled;
            toggle.LockedAttempted -= OnLocked;
        }
    }
}
