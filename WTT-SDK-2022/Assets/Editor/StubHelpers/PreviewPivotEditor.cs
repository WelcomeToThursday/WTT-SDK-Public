using UnityEditor;
using UnityEngine;

// Lets the icon rotation be edited as euler angles and fills in the usual preview settings
[CustomEditor(typeof(PreviewPivot))]
public class PreviewPivotEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        var pivot = (PreviewPivot)target;
        if (pivot.Icon == null)
        {
            return;
        }

        EditorGUI.BeginChangeCheck();
        var euler = EditorGUILayout.Vector3Field("Icon rotation (euler)", pivot.Icon.rotation.eulerAngles);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(pivot, "Icon rotation");
            pivot.Icon.rotation = Quaternion.Euler(euler);
            PrefabUtility.RecordPrefabInstancePropertyModifications(pivot);
        }
    }

    [MenuItem("CONTEXT/PreviewPivot/Apply Default Settings")]
    private static void ApplyDefaultSettings(MenuCommand command)
    {
        var pivot = (PreviewPivot)command.context;
        Undo.RecordObject(pivot, "Applied default PreviewPivot settings");
        pivot.pivotPosition = ItemPreview.GetBounds(pivot.gameObject).center;
        pivot.pivotRotation = new Quaternion(0f, 0.7071068f, 0f, 0.7071068f);
        pivot.Icon = new PreviewPivot.IconSettings
        {
            rotation = new Quaternion(0f, 0.8433914f, 0f, -0.537299633f),
            boundsScale = 0.9f,
        };
        PrefabUtility.RecordPrefabInstancePropertyModifications(pivot);
    }
}
