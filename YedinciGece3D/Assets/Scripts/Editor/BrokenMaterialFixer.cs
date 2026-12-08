using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Menü: Yedinci Gece → Atmosfer → Pembe objeleri düzelt.
    /// Açık sahnede pembe (hatalı) görünen malzemeleri bulur ve URP'ye çevirir:
    ///   • Malzemesi boş olan yuvalar → gri yedek malzeme.
    ///   • URP'de çalışmayan eski shader'lar (Standard, Legacy, Particles...) → URP Lit / URP Particles.
    /// Rengi ve dokuyu korur. Ne düzelttiyse Console'a tek tek yazar.
    /// </summary>
    public static class BrokenMaterialFixer
    {
        const string FallbackPath = "Assets/Data/Yedek_Gri.mat";
        const string LitShader = "Universal Render Pipeline/Lit";
        const string ParticleShader = "Universal Render Pipeline/Particles/Unlit";

        static readonly string[] UrpIncompatiblePrefixes =
        {
            "Standard", "Legacy Shaders/", "Particles/", "Mobile/", "Nature/", "Autodesk Interactive",
        };

        [MenuItem("Yedinci Gece/Atmosfer/Pembe objeleri düzelt")]
        static void FixScene()
        {
            int fixedSlots = 0;
            var converted = new HashSet<Material>();

            foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                bool isParticle = renderer is ParticleSystemRenderer || renderer is TrailRenderer || renderer is LineRenderer;
                var materials = renderer.sharedMaterials;
                bool changed = false;

                for (int i = 0; i < materials.Length; i++)
                {
                    var material = materials[i];
                    if (material == null)
                    {
                        if (isParticle) continue; // boş parçacık yuvası çizilmez
                        materials[i] = Fallback();
                        changed = true;
                        Debug.Log($"[Pembe] '{PathOf(renderer.transform)}' yuva {i}: malzeme yoktu → gri yedek.", renderer);
                        continue;
                    }

                    if (!IsBroken(material) || converted.Contains(material)) continue;
                    Convert(material, isParticle);
                    converted.Add(material);
                    Debug.Log($"[Pembe] '{material.name}' ({PathOf(renderer.transform)}) → {(isParticle ? ParticleShader : LitShader)}.", material);
                }

                if (changed)
                {
                    Undo.RecordObject(renderer, "Pembe objeleri düzelt");
                    renderer.sharedMaterials = materials;
                    fixedSlots++;
                }
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log(fixedSlots + converted.Count == 0
                ? "[Pembe] Sahnede hatalı malzeme bulunamadı. Hâlâ pembe bir şey varsa onu seçip ekran görüntüsü at."
                : $"[Pembe] Bitti: {converted.Count} malzeme çevrildi, {fixedSlots} objeye yedek malzeme verildi.");
        }

        static bool IsBroken(Material material)
        {
            var shader = material.shader;
            if (shader == null || !shader.isSupported || shader.name == "Hidden/InternalErrorShader") return true;
            foreach (var prefix in UrpIncompatiblePrefixes)
                if (shader.name.StartsWith(prefix)) return true;
            return false;
        }

        static void Convert(Material material, bool isParticle)
        {
            var texture = material.HasProperty("_MainTex") ? material.GetTexture("_MainTex") : null;
            var color = material.HasProperty("_Color") ? material.GetColor("_Color")
                      : material.HasProperty("_TintColor") ? material.GetColor("_TintColor") : Color.white;
            bool additive = material.shader != null && material.shader.name.Contains("Additive");

            Undo.RecordObject(material, "Pembe objeleri düzelt");
            material.shader = Shader.Find(isParticle ? ParticleShader : LitShader);
            if (texture != null) material.SetTexture("_BaseMap", texture);
            material.SetColor("_BaseColor", color);
            if (isParticle) MakeTransparent(material, additive);
            EditorUtility.SetDirty(material);
        }

        static void MakeTransparent(Material m, bool additive)
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", additive ? 2f : 0f);
            m.SetFloat("_SrcBlend", additive ? (float)UnityEngine.Rendering.BlendMode.One : (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", additive ? (float)UnityEngine.Rendering.BlendMode.One : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        }

        static Material Fallback()
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(FallbackPath);
            if (material != null) return material;

            System.IO.Directory.CreateDirectory("Assets/Data");
            material = new Material(Shader.Find(LitShader)) { name = "Yedek_Gri" };
            material.SetColor("_BaseColor", new Color(0.35f, 0.35f, 0.37f));
            AssetDatabase.CreateAsset(material, FallbackPath);
            return material;
        }

        static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;
    }
}
