using UnityEngine;

namespace YedinciGece.EditorTools
{
    /// <summary>
    /// Editörde sahnedeki görünen modellere (mesh) ışın atar. Collider'a bakmaz; bu yüzden
    /// collider'ı olmayan ya da collider'ı modelden farklı olan eşyalarda da doğru yüzeyi bulur.
    /// </summary>
    public static class SceneGeometryRaycaster
    {
        public struct Hit
        {
            public Vector3 point;
            public float distance;
            public Transform transform;
        }

        public static bool Raycast(Ray ray, float maxDistance, Transform ignore, out Hit result)
        {
            result = default;
            float best = maxDistance;
            bool found = false;

            foreach (var filter in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Exclude))
            {
                var mesh = filter.sharedMesh;
                if (mesh == null) continue;
                if (ignore != null && filter.transform.IsChildOf(ignore)) continue;

                var renderer = filter.GetComponent<MeshRenderer>();
                if (renderer == null || !renderer.enabled) continue;
                if (!renderer.bounds.IntersectRay(ray, out float boundsDistance) || boundsDistance > best) continue;

                if (RaycastMesh(ray, filter.transform, mesh, best, out float distance))
                {
                    best = distance;
                    found = true;
                    result = new Hit { point = ray.GetPoint(distance), distance = distance, transform = filter.transform };
                }
            }

            return found;
        }

        static bool RaycastMesh(Ray worldRay, Transform t, Mesh mesh, float maxDistance, out float worldDistance)
        {
            worldDistance = maxDistance;
            var toLocal = t.worldToLocalMatrix;
            var localOrigin = toLocal.MultiplyPoint3x4(worldRay.origin);
            var localDir = toLocal.MultiplyVector(worldRay.direction);

            var vertices = mesh.vertices;
            var triangles = mesh.triangles;
            bool hit = false;

            for (int i = 0; i + 2 < triangles.Length; i += 3)
            {
                if (!IntersectTriangle(localOrigin, localDir, vertices[triangles[i]], vertices[triangles[i + 1]], vertices[triangles[i + 2]], out float u)) continue;

                // Yerel uzaydaki mesafeyi dünya mesafesine çevir (ölçekli objeler için).
                var worldPoint = t.localToWorldMatrix.MultiplyPoint3x4(localOrigin + localDir * u);
                float d = Vector3.Distance(worldRay.origin, worldPoint);
                if (d < worldDistance)
                {
                    worldDistance = d;
                    hit = true;
                }
            }

            return hit;
        }

        // Möller–Trumbore: ışın-üçgen kesişimi (iki yüzlü).
        static bool IntersectTriangle(Vector3 origin, Vector3 dir, Vector3 a, Vector3 b, Vector3 c, out float distance)
        {
            distance = 0f;
            var e1 = b - a;
            var e2 = c - a;
            var p = Vector3.Cross(dir, e2);
            float det = Vector3.Dot(e1, p);
            if (Mathf.Abs(det) < 1e-8f) return false;

            float inv = 1f / det;
            var s = origin - a;
            float u = Vector3.Dot(s, p) * inv;
            if (u < 0f || u > 1f) return false;

            var q = Vector3.Cross(s, e1);
            float v = Vector3.Dot(dir, q) * inv;
            if (v < 0f || u + v > 1f) return false;

            distance = Vector3.Dot(e2, q) * inv;
            return distance > 1e-5f;
        }
    }
}
