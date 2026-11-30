using UnityEditor;
using UnityEngine;

// Previews a level's ambient, fog and skybox settings in the editor while they are edited
[CustomEditor(typeof(LevelSettings))]
public class LevelSettingsEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        EditorGUI.BeginChangeCheck();
        DrawDefaultInspector();
        if (EditorGUI.EndChangeCheck())
        {
            Apply((LevelSettings)target);
        }
    }

    private static void Apply(LevelSettings settings)
    {
        RenderSettings.ambientMode = settings.AmbientMode;
        RenderSettings.ambientEquatorColor = settings.EquatorColor;
        RenderSettings.ambientGroundColor = settings.GroundColor;
        RenderSettings.ambientSkyColor = settings.SkyColor;
        RenderSettings.ambientLight = settings.SkyColor;
        RenderSettings.ambientIntensity = settings.AmbientIntensity;
        RenderSettings.fog = settings.fog;
        RenderSettings.fogColor = settings.fogColor;
        RenderSettings.fogDensity = settings.fogDensity;
        RenderSettings.fogEndDistance = settings.fogEndDistance;
        RenderSettings.fogMode = settings.fogMode;
        RenderSettings.fogStartDistance = settings.fogStartDistance;
        RenderSettings.skybox = settings.skybox;
    }
}
