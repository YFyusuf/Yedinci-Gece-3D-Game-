using System;
using UnityEngine;
using YedinciGece.Controls;
using YedinciGece.Data;

namespace YedinciGece.Player
{
    /// <summary>Ölüm anını oyuncunun gözünden oynatır; darbe anında geri bildirir.</summary>
    public interface IDeathPresenter
    {
        void Play(DeathProfile profile, Action onImpact);

        /// <summary>Kamerayı normale döndürür (yeni bölüm / döngü için).</summary>
        void ResetView();
    }

    /// <summary>
    /// Birinci şahıs ölüm: önce kısa bir takılma, sonra hızlanarak düşen/savrulan kamera, darbe sesi.
    /// Kamera hareketini her karenin en sonunda yazar; bakış ve baş sallanması karışmaz.
    /// Oynarken oyuncunun kontrolü kapalıdır.
    /// </summary>
    [DefaultExecutionOrder(1000)]
    [RequireComponent(typeof(CameraMount), typeof(PlayerInputProvider))]
    public sealed class FirstPersonDeathView : MonoBehaviour, IDeathPresenter
    {
        CameraMount mount;
        IInputService input;
        AudioSource source;

        DeathProfile profile;
        Action impact;
        float elapsed;
        bool playing;
        bool holding; // darbeden sonra son pozda kal
        Vector3 startPos;
        Quaternion startRot;
        Vector3 endPos;
        Quaternion endRot;

        void Awake()
        {
            mount = GetComponent<CameraMount>();
            input = GetComponent<IInputService>();
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.ignoreListenerPause = true; // ölüm anında diğer sesler dursa da darbe duyulsun
        }

        public void Play(DeathProfile deathProfile, Action onImpact)
        {
            profile = deathProfile;
            impact = onImpact;
            elapsed = 0f;
            playing = true;
            holding = false;
            input.Block(this);
            profile.LeadSound?.PlayOneShot(source);

            var cam = mount.Camera.transform;
            startPos = cam.localPosition;
            startRot = cam.localRotation;
            endPos = startPos + new Vector3(0f, -profile.Drop, profile.Forward);
            endRot = startRot * Quaternion.Euler(profile.Pitch, profile.Yaw, profile.Roll);
        }

        public void ResetView()
        {
            playing = false;
            holding = false;
            input.Unblock(this);
            var cam = mount.Camera.transform;
            cam.localPosition = new Vector3(0f, mount.EyeHeight, 0f);
            cam.localRotation = Quaternion.identity;
        }

        void LateUpdate()
        {
            if (!playing && !holding) return;
            var cam = mount.Camera.transform;

            if (holding)
            {
                cam.localPosition = endPos;
                cam.localRotation = endRot;
                return;
            }

            elapsed += Time.deltaTime;
            float stumble = profile.StumbleSeconds;
            float total = stumble + profile.FallSeconds;

            if (elapsed < stumble)
            {
                // Takılma: kamera bir an öne sendeler.
                float s = Mathf.Sin(elapsed / stumble * Mathf.PI);
                cam.localPosition = startPos + new Vector3(0f, -0.06f * s, 0.08f * s);
                cam.localRotation = startRot * Quaternion.Euler(8f * s, 0f, 0f);
                return;
            }

            // Düşüş: yerçekimi gibi giderek hızlanır.
            float t = Mathf.Clamp01((elapsed - stumble) / profile.FallSeconds);
            float eased = t * t;
            cam.localPosition = Vector3.Lerp(startPos, endPos, eased);
            cam.localRotation = Quaternion.Slerp(startRot, endRot, eased);

            if (elapsed >= total)
            {
                playing = false;
                holding = true;
                profile.ImpactSound?.PlayOneShot(source);
                var done = impact;
                impact = null;
                done?.Invoke();
            }
        }

        // Araba farları: düşüş ilerledikçe ekran beyaza boğulur, darbede ekran kararır.
        void OnGUI()
        {
            if (!playing || profile == null || profile.HeadlightFlash <= 0f) return;
            float t = Mathf.Clamp01(elapsed / (profile.StumbleSeconds + profile.FallSeconds));
            var previous = GUI.color;
            GUI.color = new Color(1f, 0.97f, 0.85f, profile.HeadlightFlash * t * t);
            GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = previous;
        }

        void OnDisable()
        {
            if (playing || holding) input?.Unblock(this);
        }
    }
}
