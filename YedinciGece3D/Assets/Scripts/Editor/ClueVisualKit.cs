using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// İpucu görüntülerini basit şekillerden (kutu, silindir, küre) kurmak için yardımcı.
    /// Ölçüler metre; (0,0,0) eşyanın üstüne oturduğu nokta, +Y yukarı. Parçaların collider'ı olmaz.
    /// Renkler Assets/Materials/Ipucu altında malzeme olarak saklanır (oyunda da çalışsın diye).
    /// </summary>
    public sealed class ClueVisualKit
    {
        const string MaterialFolder = "Assets/Materials/Ipucu";
        static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        readonly Transform root;

        public ClueVisualKit(Transform root) => this.root = root;

        public Transform Group(string name, Vector3 position, Vector3 euler, Transform parent = null)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = position;
            go.transform.localEulerAngles = euler;
            return go.transform;
        }

        public Transform Box(Vector3 position, Vector3 size, Material material, Vector3 euler = default, Transform parent = null) =>
            Make(PrimitiveType.Cube, position, size, material, euler, parent);

        /// <summary>Dik silindir: çap ve yükseklik.</summary>
        public Transform Cylinder(Vector3 position, float diameter, float height, Material material, Vector3 euler = default, Transform parent = null) =>
            Make(PrimitiveType.Cylinder, position, new Vector3(diameter, height * 0.5f, diameter), material, euler, parent);

        public Transform Sphere(Vector3 position, Vector3 size, Material material, Transform parent = null) =>
            Make(PrimitiveType.Sphere, position, size, material, default, parent);

        /// <summary>Halka gibi dizilmiş küçük küreler (kolye, yüzük).</summary>
        public void Ring(Vector3 center, float radius, int count, float bead, Material material, bool upright = false, Transform parent = null)
        {
            for (int i = 0; i < count; i++)
            {
                float a = i * Mathf.PI * 2f / count;
                var offset = upright
                    ? new Vector3(Mathf.Cos(a) * radius, Mathf.Sin(a) * radius, 0f)
                    : new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
                Sphere(center + offset, Vector3.one * bead, material, parent);
            }
        }

        Transform Make(PrimitiveType type, Vector3 position, Vector3 scale, Material material, Vector3 euler, Transform parent)
        {
            var go = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.name = type.ToString();
            go.transform.SetParent(parent != null ? parent : root, false);
            go.transform.localPosition = position;
            go.transform.localEulerAngles = euler;
            go.transform.localScale = scale;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go.transform;
        }

        // ---------- malzemeler ----------

        public static Material Mat(string name, Color color, float smoothness = 0.35f, float metallic = 0f, Color? emission = null)
        {
            if (Cache.TryGetValue(name, out var cached) && cached != null) return cached;

            string path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                if (!AssetDatabase.IsValidFolder("Assets/Materials")) AssetDatabase.CreateFolder("Assets", "Materials");
                if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder("Assets/Materials", "Ipucu");

                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                material = new Material(shader) { name = name };
                material.SetColor("_BaseColor", color);
                material.color = color;
                material.SetFloat("_Smoothness", smoothness);
                material.SetFloat("_Metallic", metallic);
                if (emission.HasValue)
                {
                    material.EnableKeyword("_EMISSION");
                    material.SetColor("_EmissionColor", emission.Value);
                    material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }
                AssetDatabase.CreateAsset(material, path);
            }
            Cache[name] = material;
            return material;
        }

        public static Material Gold => Mat("Altin", new Color(0.95f, 0.75f, 0.3f), 0.8f, 1f);
        public static Material Silver => Mat("Gumus", new Color(0.8f, 0.82f, 0.85f), 0.8f, 1f);
        public static Material Paper => Mat("Kagit", new Color(0.95f, 0.93f, 0.86f), 0.1f);
        public static Material White => Mat("Beyaz", new Color(0.97f, 0.97f, 0.97f), 0.6f);
        public static Material Black => Mat("Siyah", new Color(0.05f, 0.05f, 0.06f), 0.7f);
        public static Material DarkWood => Mat("Koyu_Ahsap", new Color(0.25f, 0.15f, 0.08f), 0.4f);
    }
}
