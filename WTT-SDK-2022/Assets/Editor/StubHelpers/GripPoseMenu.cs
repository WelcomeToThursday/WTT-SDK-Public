using UnityEditor;

public static class GripPoseMenu
{
    [MenuItem("CONTEXT/GripPose/Optionally cache values and !!DESTROY!! skeleton")]
    private static void CacheAndDestroy(MenuCommand command)
    {
        ((GripPose)command.context).CacheAndDestroy();
    }
}
