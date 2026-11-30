using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Draws lasers in play mode inside the editor. The game draws them through its own render stack, which the SDK doesn't have
[InitializeOnLoad]
public static class LaserBeamPreview
{
    private const float BeamSize = 0.002f;
    private static readonly int Distance = Shader.PropertyToID("_Distance");
    private static readonly int Intensity = Shader.PropertyToID("_Intensity");
    private static readonly int Size = Shader.PropertyToID("_Size");
    private static readonly int MaxDist = Shader.PropertyToID("_MaxDist");
    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int FactorId = Shader.PropertyToID("_Factor");
    private static readonly FieldInfo IntensityFactor = typeof(LaserBeam).GetField("IntensityFactor", BindingFlags.NonPublic | BindingFlags.Instance);
    private static readonly FieldInfo BeamMaterial = typeof(LaserBeam).GetField("BeamMaterial", BindingFlags.NonPublic | BindingFlags.Instance);
    private static readonly FieldInfo PointMaterial = typeof(LaserBeam).GetField("PointMaterial", BindingFlags.NonPublic | BindingFlags.Instance);
    private static readonly Dictionary<LaserBeam, State> States = new Dictionary<LaserBeam, State>();
    private static int _frame = -1;

    static LaserBeamPreview()
    {
        Camera.onPreCull += OnPreCull;
        EditorApplication.playModeStateChanged += change =>
        {
            if (change == PlayModeStateChange.ExitingPlayMode)
            {
                Clear();
            }
        };
    }

    private static void OnPreCull(Camera camera)
    {
        if (!EditorApplication.isPlaying)
        {
            return;
        }

        if (_frame != Time.frameCount)
        {
            _frame = Time.frameCount;
            Refresh();
        }

        foreach (var pair in States)
        {
            var beam = pair.Key;
            var state = pair.Value;
            var beamMaterial = beam != null ? (Material)BeamMaterial.GetValue(beam) : null;
            if (beam == null || !beam.isActiveAndEnabled || beamMaterial == null)
            {
                continue;
            }

            Graphics.DrawMesh(state.Beam, beam.transform.position, beam.transform.rotation, beamMaterial, 0, camera, 0, state.BeamBlock);
            var pointMaterial = (Material)PointMaterial.GetValue(beam);
            if (state.HasPoint && pointMaterial != null)
            {
                Graphics.DrawMesh(state.Point, state.PointPosition, state.PointRotation, pointMaterial, 0, camera, 0, state.PointBlock);
            }
        }
    }

    private static void Refresh()
    {
        foreach (var beam in Object.FindObjectsByType<LaserBeam>(FindObjectsSortMode.None))
        {
            if (!States.TryGetValue(beam, out var state))
            {
                state = Create(beam);
                States[beam] = state;
            }

            var factor = (float)IntensityFactor.GetValue(beam);
            var mask = (int)beam.Mask | LayerMask.GetMask("HitCollider");
            var position = beam.transform.position;
            var forward = beam.transform.forward;
            state.HasPoint = Physics.Raycast(position + forward * beam.RayStart, forward, out var hit, beam.MaxDistance, mask);
            if (state.HasPoint)
            {
                var size = Mathf.Lerp(beam.PointSizeClose, beam.PointSizeFar, hit.distance / beam.MaxDistance);
                var intensity = (1f - hit.distance / beam.MaxDistance) * factor;
                state.BeamBlock.SetFloat(Distance, hit.distance + beam.RayStart);
                state.BeamBlock.SetFloat(Intensity, intensity);
                state.PointBlock.SetFloat(Intensity, intensity);
                state.PointBlock.SetFloat(Size, size);
                state.PointBlock.SetFloat(MaxDist, beam.MaxDistance);
                state.PointPosition = hit.point;
                state.PointRotation = Quaternion.LookRotation(hit.normal);
                var lightPosition = hit.point + (hit.normal - forward).normalized * beam.SurfaceOffsetForLight;
                state.Light.transform.SetPositionAndRotation(lightPosition,
                    Quaternion.Lerp(Quaternion.LookRotation(hit.point - lightPosition, Vector3.up), beam.transform.rotation, 0.25f));
                state.Light.intensity = intensity * beam.LightIntensity;
                state.Light.spotAngle = Mathf.Lerp(beam.AngleCloseFar.x, beam.AngleCloseFar.y, hit.distance / beam.MaxDistance);
            }
            else
            {
                state.Light.intensity = 0f;
                state.BeamBlock.SetFloat(Distance, beam.MaxDistance);
                state.BeamBlock.SetFloat(Intensity, factor);
            }
        }
    }

    private static State Create(LaserBeam beam)
    {
        var state = new State
        {
            Point = Quad("LaserBeam point", -1f, 1f, -1f),
            Beam = Quad("LaserBeam beam", -BeamSize, BeamSize, 0f),
        };
        state.Beam.bounds = new Bounds(new Vector3(BeamSize, BeamSize, beam.MaxDistance * 0.5f), new Vector3(BeamSize * 2f, BeamSize * 2f, beam.MaxDistance));
        var lightObject = new GameObject("laserBeamLight");
        lightObject.transform.SetParent(beam.transform, true);
        state.Light = lightObject.AddComponent<Light>();
        state.Light.enabled = beam.UsePointLight;
        state.Light.type = LightType.Spot;
        state.Light.range = beam.LightRange;
        state.Light.cookie = beam.Cookie;
        state.Light.shadows = LightShadows.None;
        var beamMaterial = (Material)BeamMaterial.GetValue(beam);
        if (beamMaterial != null)
        {
            state.Light.color = beamMaterial.GetColor(ColorId) * beamMaterial.GetFloat(FactorId);
        }

        return state;
    }

    private static Mesh Quad(string name, float left, float right, float bottom)
    {
        var mesh = new Mesh
        {
            name = name,
            vertices = new[] { new Vector3(left, bottom), new Vector3(right, bottom), new Vector3(left, 1f), new Vector3(right, 1f) },
            uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) },
            triangles = new[] { 0, 1, 3, 3, 2, 0 },
        };
        mesh.RecalculateBounds();
        return mesh;
    }

    private static void Clear()
    {
        foreach (var state in States.Values)
        {
            Object.DestroyImmediate(state.Point);
            Object.DestroyImmediate(state.Beam);
        }

        States.Clear();
    }

    private sealed class State
    {
        public Mesh Point;
        public Mesh Beam;
        public Light Light;
        public bool HasPoint;
        public Vector3 PointPosition;
        public Quaternion PointRotation;
        public readonly MaterialPropertyBlock BeamBlock = new MaterialPropertyBlock();
        public readonly MaterialPropertyBlock PointBlock = new MaterialPropertyBlock();
    }
}
