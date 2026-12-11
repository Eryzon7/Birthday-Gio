using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

/// Scatters prefabs (trees, rocks, flowers...) over a planet's surface, standing upright.
/// Put it on the planet, fill in Prefabs, then use the "..." menu in the Inspector
/// (or right-click the component header) -> Scatter / Clear.
/// Works in the editor, so the result is saved with your scene.
public class PlanetScatter : MonoBehaviour
{
    [Header("What to place")]
    public GameObject[] prefabs;
    public int count = 60;

    [Header("Variation")]
    public Vector2 scaleRange = new Vector2(0.8f, 1.3f);
    [Tooltip("Push objects into the ground a bit so they don't float on bumpy surfaces.")]
    public float sinkAmount = 0.05f;
    [Tooltip("On = tilt to the surface normal (good for lumpy planets). Off = point straight away from the centre.")]
    public bool alignToSurfaceNormal = false;
    [Tooltip("Minimum distance between objects, in world units. 0 = no check.")]
    public float minSpacing = 1.5f;

    [Header("Seed")]
    public int seed = 1;

    const string ContainerName = "Scattered";

    [ContextMenu("Scatter")]
    public void Scatter()
    {
        if (prefabs == null || prefabs.Length == 0)
        {
            Debug.LogWarning("PlanetScatter: assign at least one prefab.", this);
            return;
        }

        for (int i = 0; i < prefabs.Length; i++)
            if (prefabs[i] == null)
                Debug.LogWarning($"PlanetScatter: Prefabs element {i} is empty and will be skipped.", this);

        Clear();

        Transform container = new GameObject(ContainerName).transform;
        container.SetParent(transform, false);
#if UNITY_EDITOR
        Undo.RegisterCreatedObjectUndo(container.gameObject, "Scatter planet");
#endif

        Collider planetCollider = GetComponent<Collider>();
        float radius = GetRadius();
        Vector3 center = transform.position;
        float rayStart = radius * 2f + 10f;

        Random.State oldState = Random.state;
        Random.InitState(seed);

        List<Vector3> placed = new List<Vector3>();
        int attempts = 0, maxAttempts = count * 20;

        while (placed.Count < count && attempts++ < maxAttempts)
        {
            Vector3 dir = Random.onUnitSphere;
            Vector3 point = center + dir * radius;
            Vector3 normal = dir;

            // Hit the real surface so lumpy planets work too
            if (planetCollider != null)
            {
                Ray ray = new Ray(center + dir * rayStart, -dir);
                if (planetCollider.Raycast(ray, out RaycastHit hit, rayStart * 2f))
                {
                    point = hit.point;
                    if (alignToSurfaceNormal) normal = hit.normal;
                }
            }

            if (minSpacing > 0f && TooClose(point, placed)) continue;

            GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
            if (prefab == null) continue;

            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, normal)
                                * Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float scale = Random.Range(scaleRange.x, scaleRange.y);

            GameObject instance = Spawn(prefab, container);
            instance.transform.SetPositionAndRotation(point - normal * sinkAmount, rotation);

            // The container sits under the planet, which is usually scaled up a lot.
            // Cancel that out so the object ends up at its prefab size * scale in the world.
            Vector3 parentScale = container.lossyScale;
            instance.transform.localScale = new Vector3(
                prefab.transform.localScale.x * scale / parentScale.x,
                prefab.transform.localScale.y * scale / parentScale.y,
                prefab.transform.localScale.z * scale / parentScale.z);

            placed.Add(point);
        }

        Random.state = oldState;

        if (placed.Count < count)
            Debug.LogWarning($"PlanetScatter: placed {placed.Count}/{count}. Lower minSpacing or count.", this);
        else
            Debug.Log($"PlanetScatter: placed {placed.Count} objects under '{name}/{ContainerName}'.", this);
    }

    [ContextMenu("Clear")]
    public void Clear()
    {
        Transform old = transform.Find(ContainerName);
        if (old == null) return;
#if UNITY_EDITOR
        if (!Application.isPlaying) { Undo.DestroyObjectImmediate(old.gameObject); return; }
#endif
        Destroy(old.gameObject);
    }

    GameObject Spawn(GameObject prefab, Transform parent)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            Undo.RegisterCreatedObjectUndo(go, "Scatter planet");
            return go;
        }
#endif
        return Instantiate(prefab, parent);
    }

    bool TooClose(Vector3 p, List<Vector3> others)
    {
        float sqr = minSpacing * minSpacing;
        for (int i = 0; i < others.Count; i++)
            if ((others[i] - p).sqrMagnitude < sqr) return true;
        return false;
    }

    float GetRadius()
    {
        Planet planet = GetComponent<Planet>();
        if (planet != null) return planet.Radius;
        Vector3 s = transform.lossyScale;
        return 0.5f * Mathf.Max(s.x, Mathf.Max(s.y, s.z));
    }
}