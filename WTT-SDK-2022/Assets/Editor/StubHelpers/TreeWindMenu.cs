using EFT.SpeedTree;
using UnityEditor;

public static class TreeWindMenu
{
    [MenuItem("CONTEXT/TreeWind/SetParams")]
    private static void SetParams(MenuCommand command)
    {
        ((TreeWind)command.context).SetParamsForce();
    }

    [MenuItem("CONTEXT/TreeWind/Clear Wind")]
    private static void ClearWind(MenuCommand command)
    {
        ((TreeWind)command.context).SetClearWind();
    }
}
