using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// Adds Scatter / Clear buttons to the PlanetScatter component.
/// Must stay in a folder named "Editor".
[CustomEditor(typeof(PlanetScatter))]
public class PlanetScatterEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();

        PlanetScatter scatter = (PlanetScatter)target;

        if (GUILayout.Button("Scatter", GUILayout.Height(28)))
        {
            scatter.Scatter();
            if (!Application.isPlaying) EditorSceneManager.MarkSceneDirty(scatter.gameObject.scene);
        }
        if (GUILayout.Button("Clear"))
        {
            scatter.Clear();
            if (!Application.isPlaying) EditorSceneManager.MarkSceneDirty(scatter.gameObject.scene);
        }
    }
}