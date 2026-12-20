using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Sdk.Inspection
{
    public sealed class InspectionSceneRegistry : ScriptableObject
    {
        internal const string DefaultId = "inspection";
        private const string RegistryGuid = "fc7e0c7de83e40d98010df8682456327";
        public Definition[] scenes = Array.Empty<Definition>();
        private static InspectionSceneRegistry instance;

        internal static InspectionSceneRegistry Instance
        {
            get
            {
                if (instance == null)
                    instance = AssetDatabase.LoadAssetAtPath<InspectionSceneRegistry>(AssetDatabase.GUIDToAssetPath(RegistryGuid));
                if (instance == null || instance.scenes.Length == 0)
                    throw new InvalidOperationException("The Inspection Scenes registry is missing or empty.");
                return instance;
            }
        }

        internal int IndexOf(string id)
        {
            int index = Array.FindIndex(scenes, entry => entry != null && entry.id == id);
            return index < 0 ? 0 : index;
        }

        internal Definition Get(string id) => scenes[IndexOf(id)];

        [Serializable]
        public sealed class Definition
        {
            public string id;
            public string displayName;
            public SceneAsset scene;
            public bool weaponPreview = true;
            public Material skybox;
            public Cubemap reflection;
            [Range(0, 2)] public float reflectionIntensity;
            [Tooltip("Estimated HDRI ambient strength. The game's custom ambient renderer was not captured exactly.")]
            [Range(0, 2)] public float ambientIntensity = 1;
            [HideInInspector] public float[] ambientProbe = new float[27];
            public bool fog;
            public FogMode fogMode = FogMode.ExponentialSquared;
            public Color fogColor = Color.gray;
            public float fogDensity = 0.01f;

            internal SphericalHarmonicsL2 Probe
            {
                get
                {
                    var sh = new SphericalHarmonicsL2();
                    if (ambientProbe != null && ambientProbe.Length == 27)
                        for (int channel = 0; channel < 3; channel++)
                            for (int coefficient = 0; coefficient < 9; coefficient++)
                                sh[channel, coefficient] = ambientProbe[channel * 9 + coefficient] * ambientIntensity;
                    return sh;
                }
            }
        }
    }
}
