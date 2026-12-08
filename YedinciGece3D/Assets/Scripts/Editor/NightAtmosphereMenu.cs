using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Atmosfer → Gece yap.
    /// Açık sahneyi geceye çevirir:
    ///   • Gökyüzü kalkar, pencerelerden koyu lacivert bir gece görünür (kamera arka planı).
    ///   • Güneş (Directional Light) zayıf, mavimsi ay ışığına döner.
    ///   • Ortam ışığı karanlık; hafif sis derinlik verir.
    ///   • Lambalar sıcak (sarımsı) renge döner ve gölgeleri kapanır (telefonda performans +
    ///     "shadow atlas" uyarıları biter).
    /// Işık ve kameradaki değişiklikler Ctrl+Z ile geri alınır; ortam ayarları için
    /// "Gündüze dön" menüsü var.
    /// </summary>
    public static class NightAtmosphereMenu
    {
        // ---- gece ayarları (tek yerde) ----
        static readonly Color NightSky = new Color(0.015f, 0.02f, 0.04f);
        static readonly Color Ambient = new Color(0.05f, 0.06f, 0.09f);
        static readonly Color FogColor = new Color(0.02f, 0.025f, 0.04f);
        const float FogDensity = 0.02f;
        static readonly Color MoonColor = new Color(0.55f, 0.65f, 0.95f);
        const float MoonIntensity = 0.12f;
        static readonly Color LampColor = new Color(1f, 0.78f, 0.55f);
        const float ReflectionIntensity = 0.25f;

        const string DaySkyKey = "YedinciGece.Night.DaySkyGuid";

        [MenuItem("Yedinci Gece/Atmosfer/Gece yap")]
        static void ApplyNight()
        {
            int lamps = 0, moons = 0, cameras = 0;
            Undo.SetCurrentGroupName("Gece yap");

            foreach (var light in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                Undo.RecordObject(light, "Gece yap");
                if (light.type == LightType.Directional)
                {
                    light.color = MoonColor;
                    light.intensity = MoonIntensity;
                    light.shadows = LightShadows.Soft; // tek gölgeli ışık: ay
                    moons++;
                }
                else
                {
                    light.color = LampColor;
                    light.shadows = LightShadows.None;
                    lamps++;
                }
            }

            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                Undo.RecordObject(cam, "Gece yap");
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = NightSky;
                cameras++;
            }

            RememberDaySky();
            RenderSettings.skybox = null;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = Ambient;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = FogColor;
            RenderSettings.fogDensity = FogDensity;
            RenderSettings.reflectionIntensity = ReflectionIntensity;
            DynamicGI.UpdateEnvironment();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log($"[Gece] Uygulandı: {lamps} lamba (gölgesiz, sıcak renk), {moons} ay ışığı, {cameras} kamera. " +
                      "Beğenmezsen ışık/kamera için Ctrl+Z, ortam için 'Atmosfer → Gündüze dön'.");
        }

        [MenuItem("Yedinci Gece/Atmosfer/Gündüze dön (ortam ayarları)")]
        static void RevertEnvironment()
        {
            string guid = EditorPrefs.GetString(DaySkyKey, "");
            var sky = string.IsNullOrEmpty(guid) ? null : AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            RenderSettings.skybox = sky;
            RenderSettings.ambientMode = AmbientMode.Skybox;
            RenderSettings.fog = false;
            RenderSettings.reflectionIntensity = 1f;
            DynamicGI.UpdateEnvironment();

            foreach (var cam in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                Undo.RecordObject(cam, "Gündüze dön");
                cam.clearFlags = CameraClearFlags.Skybox;
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("[Gece] Ortam ayarları gündüze döndü (lambalar ve güneş için Ctrl+Z ya da Inspector).");
        }

        static void RememberDaySky()
        {
            if (RenderSettings.skybox == null) return;
            if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(RenderSettings.skybox, out string guid, out long _))
                EditorPrefs.SetString(DaySkyKey, guid);
        }
    }
}
