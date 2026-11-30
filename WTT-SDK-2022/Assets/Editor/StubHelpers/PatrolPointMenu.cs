using UnityEditor;

public static class PatrolPointMenu
{
    [MenuItem("CONTEXT/PatrolPoint/CreateSubPoints")]
    private static void CreateSubPoints(MenuCommand command)
    {
        var point = (PatrolPoint)command.context;
        Undo.RegisterFullObjectHierarchyUndo(point.gameObject, "Create sub points");
        point.CreateSubPoints(point.PatrolWay);
    }
}
