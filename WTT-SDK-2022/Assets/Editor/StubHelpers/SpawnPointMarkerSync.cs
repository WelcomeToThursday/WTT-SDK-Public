using EFT.Game.Spawning;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Copies each spawn marker's transform and name into the spawn point the game reads, whenever a scene is saved
[InitializeOnLoad]
public static class SpawnPointMarkerSync
{
    static SpawnPointMarkerSync()
    {
        EditorSceneManager.sceneSaving += OnSceneSaving;
    }

    private static void OnSceneSaving(Scene scene, string path)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var marker in root.GetComponentsInChildren<SpawnPointMarker>(true))
            {
                var serialized = new SerializedObject(marker);
                serialized.FindProperty("_spawnPoint.Position").vector3Value = marker.transform.position;
                serialized.FindProperty("_spawnPoint.Rotation").quaternionValue = marker.transform.rotation;
                serialized.FindProperty("_spawnPoint.Name").stringValue = marker.gameObject.name;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }
}
