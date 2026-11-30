using UnityEditor;
using UnityEngine;

// Sets a thermal object's heat and haze bounds from "center", "extent" and "haze" helper objects placed in the prefab
public static class HotObjectMenu
{
    [MenuItem("CONTEXT/HotObject/Fill Heat and Haze Bounds")]
    private static void FillBounds(MenuCommand command)
    {
        var hot = (HotObject)command.context;
        var center = Find(hot, "center");
        var extent = Find(hot, "extent");
        var haze = Find(hot, "haze");
        if (center == null || extent == null || haze == null)
        {
            Debug.LogError("One or more game objects not found. Please check their names. \"center, extent, haze\" Make sure they are named like this, case sensitive");
            return;
        }

        Undo.RecordObject(hot, "Fill Heat and Haze Bounds");
        hot.HeatBounds = new Bounds(center.localPosition, extent.localPosition * 4);
        hot.HeatHazeBounds = new Bounds(center.localPosition, haze.localPosition * 4);
        PrefabUtility.RecordPrefabInstancePropertyModifications(hot);
        Debug.Log("HeatBound and HazeBound filled successfully!");
    }

    [MenuItem("CONTEXT/HotObject/Create Points")]
    private static void CreatePoints(MenuCommand command)
    {
        var hot = (HotObject)command.context;
        if (Find(hot, "center") != null || Find(hot, "extent") != null || Find(hot, "haze") != null)
        {
            Debug.LogWarning("An existing game object already exist, no game object will be added. Please delete the existing one and run \"Create Points\" again.");
            return;
        }

        var center = Create("center", hot.transform);
        Create("extent", center);
        Create("haze", center);
    }

    private static Transform Find(HotObject hot, string name)
    {
        foreach (var child in hot.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name)
            {
                return child;
            }
        }

        return null;
    }

    private static Transform Create(string name, Transform parent)
    {
        var created = new GameObject(name).transform;
        Undo.RegisterCreatedObjectUndo(created.gameObject, "Create Points");
        created.SetParent(parent, false);
        return created;
    }
}
