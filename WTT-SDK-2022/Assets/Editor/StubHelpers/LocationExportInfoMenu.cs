using System;
using EFT;
using UnityEditor;

public static class LocationExportInfoMenu
{
    [MenuItem("CONTEXT/LocationExportInfo/Set current time")]
    private static void SetTime(MenuCommand command)
    {
        var info = (LocationExportInfo)command.context;
        Undo.RecordObject(info, "Set current time");
        info._unixDateTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        EditorUtility.SetDirty(info);
    }
}
