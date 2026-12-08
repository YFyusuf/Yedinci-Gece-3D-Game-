using System.Collections;
using UnityEngine;

namespace YedinciGece.Audio
{
    /// <summary>
    /// Ara ara şimşek çakar: ay ışığı birkaç kez parlar, biraz sonra gök gürler.
    /// Işık ve ses dışarıdan verilir (<see cref="Construct"/>).
    /// </summary>
    public sealed class ThunderStorm : MonoBehaviour
    {
        [SerializeField] Vector2 secondsBetween = new Vector2(25f, 60f);
        [SerializeField] float firstDelay = 12f;
        [SerializeField] float flashIntensity = 2.5f;
        [Tooltip("Şimşekten gök gürültüsüne kadar geçen süre (uzaklık hissi)")]
        [SerializeField] Vector2 thunderDelay = new Vector2(0.4f, 2.5f);

        Light sky;
        SoundCue thunder;
        AudioSource source;

        public void Construct(Light skyLight, SoundCue thunderCue)
        {
            sky = skyLight;
            thunder = thunderCue;
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            StopAllCoroutines();
            StartCoroutine(Run());
        }

        /// <summary>Hemen bir şimşek (sahne olayları için; örn. önemli bir anı).</summary>
        public void Strike() => StartCoroutine(StrikeRoutine());

        IEnumerator Run()
        {
            yield return new WaitForSeconds(firstDelay);
            while (true)
            {
                yield return StrikeRoutine();
                yield return new WaitForSeconds(Random.Range(secondsBetween.x, secondsBetween.y));
            }
        }

        IEnumerator StrikeRoutine()
        {
            if (sky != null)
            {
                float baseIntensity = sky.intensity;
                int flashes = Random.Range(1, 4);
                for (int i = 0; i < flashes; i++)
                {
                    sky.intensity = flashIntensity * Random.Range(0.6f, 1f);
                    yield return new WaitForSeconds(Random.Range(0.04f, 0.1f));
                    sky.intensity = baseIntensity;
                    yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
                }
            }

            yield return new WaitForSeconds(Random.Range(thunderDelay.x, thunderDelay.y));
            thunder?.PlayOneShot(source);
        }
    }
}
