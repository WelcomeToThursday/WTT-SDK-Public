using UnityEditor;
using UnityEngine;

public static class BotZoneGizmos
{
    // Outlines the "Bounds" box colliders that mark a bot zone's area when BotConfigurationDataStore.DrawBounds is on
    [DrawGizmo(GizmoType.NonSelected | GizmoType.Selected)]
    private static void DrawBounds(BotZone zone, GizmoType type)
    {
        if (!BotConfigurationDataStore.DrawBounds)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        foreach (Transform child in zone.transform)
        {
            if (!child.name.Contains("Bounds") || !child.TryGetComponent(out BoxCollider box))
            {
                continue;
            }

            var scale = box.transform.localScale;
            Gizmos.matrix = Matrix4x4.TRS(box.transform.position, box.transform.rotation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, Vector3.Scale(box.size, scale));
        }

        Gizmos.matrix = Matrix4x4.identity;
    }
}
