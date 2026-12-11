using System.IO;
using UnityEditor;
using UnityEngine;

/// Menu: Tools > Galaxy > Create Scatter Prefabs
/// Builds simple low-poly prefabs from Unity primitives into Assets/Prefabs/Scatter.
/// This file must stay in a folder named "Editor".
public static class ScatterPrefabMaker
{
    const string Folder = "Assets/Prefabs/Scatter";

    [MenuItem("Tools/Galaxy/Create Scatter Prefabs")]
    static void CreateAll()
    {
        Directory.CreateDirectory(Folder);
        AssetDatabase.Refresh();

        Material bark = Mat("Bark", new Color(0.40f, 0.26f, 0.13f));
        Material leaf = Mat("Leaf", new Color(0.30f, 0.70f, 0.30f));
        Material pine = Mat("Pine", new Color(0.12f, 0.42f, 0.28f));
        Material rock = Mat("Rock", new Color(0.50f, 0.50f, 0.54f));
        Material crystal = Mat("Crystal", new Color(0.35f, 0.85f, 1.00f), new Color(0.2f, 0.9f, 1.4f));
        Material stem = Mat("Stem", new Color(0.95f, 0.90f, 0.80f));
        Material cap = Mat("Cap", new Color(0.85f, 0.15f, 0.20f));
        Material bush = Mat("Bush", new Color(0.22f, 0.58f, 0.25f));

        // Tree
        GameObject tree = Root("Tree");
        Part(tree, PrimitiveType.Cylinder, "Trunk", new Vector3(0, 0.6f, 0), new Vector3(0.25f, 0.6f, 0.25f), bark, true);
        Part(tree, PrimitiveType.Sphere, "Leaves", new Vector3(0, 1.7f, 0), new Vector3(1.4f, 1.4f, 1.4f), leaf, false);
        Save(tree);

        // Pine
        GameObject pineTree = Root("Pine");
        Part(pineTree, PrimitiveType.Cylinder, "Trunk", new Vector3(0, 0.4f, 0), new Vector3(0.2f, 0.4f, 0.2f), bark, true);
        Part(pineTree, PrimitiveType.Sphere, "Tier1", new Vector3(0, 1.0f, 0), new Vector3(1.5f, 0.9f, 1.5f), pine, false);
        Part(pineTree, PrimitiveType.Sphere, "Tier2", new Vector3(0, 1.7f, 0), new Vector3(1.1f, 0.8f, 1.1f), pine, false);
        Part(pineTree, PrimitiveType.Sphere, "Tier3", new Vector3(0, 2.3f, 0), new Vector3(0.7f, 0.7f, 0.7f), pine, false);
        Save(pineTree);

        // Rock
        GameObject rockObj = Root("Rock");
        Part(rockObj, PrimitiveType.Sphere, "Big", new Vector3(0, 0.25f, 0), new Vector3(1.0f, 0.6f, 0.8f), rock, true);
        Part(rockObj, PrimitiveType.Sphere, "Small", new Vector3(0.6f, 0.12f, 0.2f), new Vector3(0.5f, 0.3f, 0.45f), rock, false);
        Save(rockObj);

        // Crystal cluster
        GameObject crystalObj = Root("Crystal");
        Part(crystalObj, PrimitiveType.Cube, "Main", new Vector3(0, 0.7f, 0), new Vector3(0.35f, 1.4f, 0.35f), crystal, false, new Vector3(0, 45, 0));
        Part(crystalObj, PrimitiveType.Cube, "Left", new Vector3(-0.4f, 0.35f, 0), new Vector3(0.25f, 0.8f, 0.25f), crystal, false, new Vector3(0, 20, 20));
        Part(crystalObj, PrimitiveType.Cube, "Right", new Vector3(0.4f, 0.3f, 0.1f), new Vector3(0.22f, 0.7f, 0.22f), crystal, false, new Vector3(0, 70, -25));
        Save(crystalObj);

        // Mushroom
        GameObject mushroom = Root("Mushroom");
        Part(mushroom, PrimitiveType.Cylinder, "Stem", new Vector3(0, 0.2f, 0), new Vector3(0.12f, 0.2f, 0.12f), stem, false);
        Part(mushroom, PrimitiveType.Sphere, "Cap", new Vector3(0, 0.45f, 0), new Vector3(0.55f, 0.3f, 0.55f), cap, false);
        Save(mushroom);

        // Bush
        GameObject bushObj = Root("Bush");
        Part(bushObj, PrimitiveType.Sphere, "Body", new Vector3(0, 0.25f, 0), new Vector3(0.9f, 0.6f, 0.9f), bush, false);
        Save(bushObj);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Scatter prefabs created in " + Folder + ". Drag them into the Prefabs list of PlanetScatter.");
    }

    static GameObject Root(string name) => new GameObject(name);

    static void Part(GameObject root, PrimitiveType type, string name, Vector3 pos, Vector3 scale,
                     Material mat, bool keepCollider, Vector3 euler = default(Vector3))
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(root.transform, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        go.transform.localEulerAngles = euler;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!keepCollider) Object.DestroyImmediate(go.GetComponent<Collider>());
    }

    static void Save(GameObject root)
    {
        PrefabUtility.SaveAsPrefabAsset(root, Folder + "/" + root.name + ".prefab");
        Object.DestroyImmediate(root);
    }

    static Material Mat(string name, Color color, Color? emission = null)
    {
        string path = Folder + "/" + name + ".mat";
        Material existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing != null) return existing;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material m = new Material(shader);

        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
        if (m.HasProperty("_Color")) m.SetColor("_Color", color);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.1f);

        if (emission.HasValue)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", emission.Value);
        }

        AssetDatabase.CreateAsset(m, path);
        return m;
    }
}