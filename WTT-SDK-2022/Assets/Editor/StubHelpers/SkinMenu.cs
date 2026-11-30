using System.Collections.Generic;
using Diz.Skinning;
using UnityEditor;
using UnityEngine;

public static class SkinMenu
{
    // Fills the bone paths the game uses to bind a skinned mesh to the player skeleton
    [MenuItem("CONTEXT/Skin/Procedurally get all bone paths")]
    private static void HydrateBonePaths(MenuCommand command)
    {
        var skin = (Skin)command.context;
        var serialized = new SerializedObject(skin);
        var renderer = (SkinnedMeshRenderer)serialized.FindProperty("_skinnedMeshRenderer").objectReferenceValue;
        if (renderer == null)
        {
            Debug.LogError("Skin has no skinned mesh renderer", skin);
            return;
        }

        var root = skin.transform.root;
        var paths = new List<string>();
        foreach (var bone in renderer.bones)
        {
            var path = bone.name;
            for (var parent = bone.parent; parent != root; parent = parent.parent)
            {
                path = parent.name + "/" + path;
            }

            paths.Add(path.Contains("Root_Joint") ? path.Replace("Skeleton/", "") : path.Replace("Skeleton", "Root_Joint"));
        }

        var bonePaths = serialized.FindProperty("_bonePaths");
        bonePaths.arraySize = paths.Count;
        for (var i = 0; i < paths.Count; i++)
        {
            bonePaths.GetArrayElementAtIndex(i).stringValue = paths[i];
        }

        serialized.FindProperty("_rootBonePath").stringValue = paths.Count > 0 ? paths[0] : "";
        serialized.ApplyModifiedProperties();
    }
}
