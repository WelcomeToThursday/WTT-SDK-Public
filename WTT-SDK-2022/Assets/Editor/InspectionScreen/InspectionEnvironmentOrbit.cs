using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Sdk.Inspection
{
    // Owns only objects in the isolated preview scene. Neither the item nor its camera
    // belongs to this transform, so moving the environment leaves the item stationary.
    internal sealed class InspectionEnvironmentOrbit : IDisposable
    {
        private readonly Scene scene;
        private readonly InspectionSceneRegistry.Definition definition;
        private readonly Transform root;
        private readonly Material skybox;
        private Quaternion rotation = Quaternion.identity;
        private Camera reflectionCamera;
        private RenderTexture reflection;
        private bool reflectionDirty;
        private Vector3[] ambientDirections;
        private Color[] ambientColors;
        private float[] ambientWeights;
        private SphericalHarmonicsL2 rotatedProbe;
        private bool ambientDirty;

        internal Material Skybox => skybox;
        internal Quaternion Rotation => rotation;

        internal InspectionEnvironmentOrbit(Scene previewScene, Camera camera, InspectionSceneRegistry.Definition settings)
        {
            scene = previewScene;
            definition = settings;
            var roots = scene.GetRootGameObjects();
            foreach (var original in roots)
                if (PrefabUtility.IsPartOfPrefabInstance(original))
                    PrefabUtility.UnpackPrefabInstance(original, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            camera.transform.SetParent(null, true);
            var holder = new GameObject("Environment orbit");
            SceneManager.MoveGameObjectToScene(holder, scene);
            root = holder.transform;
            foreach (var original in roots)
                if (original != camera.gameObject)
                    original.transform.SetParent(root, true);
            if (settings.skybox != null)
            {
                skybox = new Material(settings.skybox) { hideFlags = HideFlags.HideAndDontSave };
                var cameraSkybox = camera.GetComponent<Skybox>();
                if (cameraSkybox != null)
                    cameraSkybox.material = skybox;
            }
        }

        internal void SetRotation(Quaternion value)
        {
            rotation = value;
            root.rotation = value;
            if (skybox != null)
            {
                var inverse = Quaternion.Inverse(value);
                skybox.SetVector("_EnvironmentRotation", new Vector4(inverse.x, inverse.y, inverse.z, inverse.w));
            }
            reflectionDirty = true;
            ambientDirty = true;
        }

        internal SphericalHarmonicsL2 Probe
        {
            get
            {
                if (definition.reflection == null || Quaternion.Angle(rotation, Quaternion.identity) < 0.0001f)
                    return definition.Probe;
                if (ambientDirty)
                {
                    if (ambientDirections == null)
                        CacheAmbientSamples();
                    rotatedProbe.Clear();
                    for (int i = 0; i < ambientDirections.Length; i++)
                        rotatedProbe.AddDirectionalLight(rotation * ambientDirections[i], ambientColors[i], ambientWeights[i] * definition.ambientIntensity);
                    ambientDirty = false;
                }
                return rotatedProbe;
            }
        }

        internal Texture UpdateReflection()
        {
            Texture texture = definition.reflection;
            if (texture != null && Quaternion.Angle(rotation, Quaternion.identity) >= 0.0001f)
            {
                if (reflection == null)
                {
                    reflection = new RenderTexture(256, 256, 0, RenderTextureFormat.ARGBHalf, RenderTextureReadWrite.Linear)
                    {
                        name = "Rotated inspection environment",
                        dimension = TextureDimension.Cube,
                        useMipMap = true,
                        autoGenerateMips = false,
                        filterMode = FilterMode.Trilinear,
                        hideFlags = HideFlags.HideAndDontSave
                    };
                    reflection.Create();
                    var go = new GameObject("Environment reflection camera") { hideFlags = HideFlags.HideAndDontSave };
                    SceneManager.MoveGameObjectToScene(go, scene);
                    reflectionCamera = go.AddComponent<Camera>();
                    reflectionCamera.enabled = false;
                    reflectionCamera.scene = scene;
                    reflectionCamera.clearFlags = CameraClearFlags.Skybox;
                    reflectionCamera.cullingMask = 0;
                    reflectionCamera.allowHDR = true;
                    reflectionCamera.allowMSAA = false;
                    reflectionCamera.useOcclusionCulling = false;
                    go.AddComponent<Skybox>().material = skybox;
                    reflectionDirty = true;
                }
                if (reflectionDirty)
                {
                    if (!reflectionCamera.RenderToCubemap(reflection, 63))
                        throw new InvalidOperationException("The rotated preview reflection could not be rendered.");
                    reflection.GenerateMips();
                    reflectionDirty = false;
                }
                texture = reflection;
            }
            return texture;
        }

        private void CacheAmbientSamples()
        {
            const int width = 64, height = 32;
            ambientDirections = new Vector3[width * height];
            ambientColors = new Color[width * height];
            ambientWeights = new float[width * height];
            var cube = definition.reflection;
            for (int y = 0; y < height; y++)
                for (int x = 0; x < width; x++)
                {
                    int index = y * width + x;
                    float latitude = ((y + 0.5f) / height - 0.5f) * Mathf.PI;
                    float longitude = ((x + 0.5f) / width - 0.5f) * 2 * Mathf.PI;
                    var d = new Vector3(Mathf.Sin(longitude) * Mathf.Cos(latitude), Mathf.Sin(latitude), Mathf.Cos(longitude) * Mathf.Cos(latitude));
                    ambientDirections[index] = d;
                    ambientColors[index] = SampleCube(cube, d);
                    ambientWeights[index] = Mathf.Cos(latitude) * (Mathf.PI / height) * (2 * Mathf.PI / width);
                }
        }

        private static Color SampleCube(Cubemap cube, Vector3 d)
        {
            float ax = Mathf.Abs(d.x), ay = Mathf.Abs(d.y), az = Mathf.Abs(d.z);
            CubemapFace face;
            float u, v;
            if (ax >= ay && ax >= az)
            {
                face = d.x >= 0 ? CubemapFace.PositiveX : CubemapFace.NegativeX;
                u = (d.x >= 0 ? -d.z : d.z) / ax; v = -d.y / ax;
            }
            else if (ay >= az)
            {
                face = d.y >= 0 ? CubemapFace.PositiveY : CubemapFace.NegativeY;
                u = d.x / ay; v = (d.y >= 0 ? d.z : -d.z) / ay;
            }
            else
            {
                face = d.z >= 0 ? CubemapFace.PositiveZ : CubemapFace.NegativeZ;
                u = (d.z >= 0 ? d.x : -d.x) / az; v = -d.y / az;
            }
            int x = Mathf.Clamp(Mathf.FloorToInt((u + 1) * 0.5f * cube.width), 0, cube.width - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt((v + 1) * 0.5f * cube.width), 0, cube.width - 1);
            return cube.GetPixel(face, x, y);
        }

        public void Dispose()
        {
            if (reflectionCamera != null)
                Object.DestroyImmediate(reflectionCamera.gameObject);
            if (reflection != null)
            {
                reflection.Release();
                Object.DestroyImmediate(reflection);
            }
            if (skybox != null)
                Object.DestroyImmediate(skybox);
            if (root != null)
                Object.DestroyImmediate(root.gameObject);
        }
    }
}
