using System.Collections.Generic;
using UnityEngine;

/// Put this on a sphere (the default Unity Sphere works). It pulls the player toward its centre.
public class Planet : MonoBehaviour
{
    [Tooltip("Gravity strength (m/s^2) while inside the gravity range.")]
    public float gravity = 25f;
    [Tooltip("How far above the surface the full gravity reaches.")]
    public float gravityRange = 12f;
    [Tooltip("0 = detect from the SphereCollider / scale.")]
    public float radiusOverride = 0f;

    static readonly List<Planet> all = new List<Planet>();

    void OnEnable() { all.Add(this); }
    void OnDisable() { all.Remove(this); }

    public float Radius
    {
        get
        {
            if (radiusOverride > 0f) return radiusOverride;
            Vector3 s = transform.lossyScale;
            float maxScale = Mathf.Max(s.x, Mathf.Max(s.y, s.z));
            SphereCollider sc = GetComponent<SphereCollider>();
            return (sc != null ? sc.radius : 0.5f) * maxScale;
        }
    }

    public float SurfaceDistance(Vector3 p) => Vector3.Distance(p, transform.position) - Radius;

    /// Direction pointing away from the planet at p ("up" for someone standing there).
    public Vector3 UpAt(Vector3 p) => (p - transform.position).normalized;

    /// The planet whose gravity range contains p (closest surface wins), or null if p is in no planet's range.
    public static Planet FindInRange(Vector3 p)
    {
        Planet best = null;
        float bestDist = float.MaxValue;
        for (int i = 0; i < all.Count; i++)
        {
            float d = all[i].SurfaceDistance(p);
            if (d <= all[i].gravityRange && d < bestDist) { bestDist = d; best = all[i]; }
        }
        return best;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 0.8f, 1f, 0.6f);
        Gizmos.DrawWireSphere(transform.position, Radius + gravityRange);
    }
}