using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AnimationEventSystem;
using UnityEditor;
using UnityEngine;
using AnimationEvent = AnimationEventSystem.AnimationEvent;

/// <summary>
///     Keeps the hashes the game dispatches animation events by in step with the names they come from
/// </summary>
public class AnimationEventHashes : AssetModificationProcessor
{
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private static readonly FieldInfo Collections = typeof(AnimatorControllerStaticData).GetField("_stateHashToEventsCollection", Private);
    private static readonly FieldInfo Events = typeof(EventsCollection).GetField("_animationEvents", Private);
    private static readonly FieldInfo FunctionName = typeof(AnimationEvent).GetField("_functionName", Private);
    private static readonly FieldInfo FunctionNameHash = typeof(AnimationEvent).GetField("_functionNameHash", Private);

    /// <summary>
    ///     Recompute the function name hash and parameter type of every event in a static data asset
    /// </summary>
    /// <param name="data">Static data asset to update</param>
    public static void Refresh(AnimatorControllerStaticData data)
    {
        foreach (var collection in Collections.GetValue(data) as List<EventsCollection> ?? new List<EventsCollection>())
        {
            foreach (var evt in Events.GetValue(collection) as List<AnimationEvent> ?? new List<AnimationEvent>())
            {
                Refresh(evt);
            }
        }
    }

    /// <summary>
    ///     Recompute the function name hash and parameter type of one event
    /// </summary>
    /// <param name="evt">Event to update</param>
    public static void Refresh(AnimationEvent evt)
    {
        var name = (string)FunctionName.GetValue(evt);
        FunctionNameHash.SetValue(evt, string.IsNullOrEmpty(name) || name == "None" ? 0 : NameHash(name));
        if (evt.Parameter == null)
        {
            return;
        }

        switch (name)
        {
            case "ThirdAction":
                evt.Parameter.ParamType = (EAnimationEventParamType)1;
                break;
            case "UseProp":
                evt.Parameter.ParamType = (EAnimationEventParamType)4;
                break;
            case "Sound":
                evt.Parameter.ParamType = (EAnimationEventParamType)3;
                break;
        }
    }

    /// <summary>
    ///     Recompute the hash of a behaviour's state path
    /// </summary>
    /// <param name="behaviour">Behaviour to update</param>
    public static void Refresh(AnimationEventsStateBehaviour behaviour)
    {
        behaviour.FullNameHash = Animator.StringToHash(behaviour.FullName);
    }

    private static string[] OnWillSaveAssets(string[] paths)
    {
        foreach (var path in paths)
        {
            foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (asset is AnimatorControllerStaticData data)
                {
                    Refresh(data);
                }
                else if (asset is AnimationEventsStateBehaviour behaviour)
                {
                    Refresh(behaviour);
                }
            }
        }

        return paths;
    }

    // The game hashes function names with the .NET Framework string hash. string.GetHashCode differs between runtimes
    private static int NameHash(string name)
    {
        unchecked
        {
            int first = 5381, second = 5381;
            for (var i = 0; i < name.Length; i += 2)
            {
                first = ((first << 5) + first) ^ name[i];
                if (i + 1 < name.Length)
                {
                    second = ((second << 5) + second) ^ name[i + 1];
                }
            }

            return first + second * 1566083941;
        }
    }
}

[CustomEditor(typeof(AnimationEventsStateBehaviour))]
public class AnimationEventsStateBehaviourEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        EditorGUI.BeginChangeCheck();
        DrawDefaultInspector();
        if (EditorGUI.EndChangeCheck())
        {
            AnimationEventHashes.Refresh((AnimationEventsStateBehaviour)target);
        }
    }
}

[CustomEditor(typeof(AnimatorControllerStaticData))]
public class AnimatorControllerStaticDataEditor : UnityEditor.Editor
{
    public override void OnInspectorGUI()
    {
        EditorGUI.BeginChangeCheck();
        DrawDefaultInspector();
        if (EditorGUI.EndChangeCheck())
        {
            AnimationEventHashes.Refresh((AnimatorControllerStaticData)target);
        }
    }
}
