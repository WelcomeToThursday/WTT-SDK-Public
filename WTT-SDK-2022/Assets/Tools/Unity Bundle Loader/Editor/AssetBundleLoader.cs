using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

// Loads the bundles in Loaded Bundles when play mode starts in a scene with an active root object named "Bundle Loader"
[InitializeOnLoad]
public static class AssetBundleLoader
{
    private const string MarkerName = "Bundle Loader";
    private const string SmapDecalMenu = "Custom Windows/Bundle Loader/Use SMap Decal";
    private const string SmapDecalPrefKey = "AssetBundleLoader_UseSmapDecal";
    private static string bundleFolderPath;
    private static bool UseSmapDecal;

    static AssetBundleLoader()
    {
        EditorApplication.playModeStateChanged += change =>
        {
            if (change == PlayModeStateChange.EnteredPlayMode && HasMarker())
            {
                Start();
            }
        };
    }

    [MenuItem(SmapDecalMenu)]
    private static void ToggleSmapDecal()
    {
        EditorPrefs.SetBool(SmapDecalPrefKey, !EditorPrefs.GetBool(SmapDecalPrefKey, false));
    }

    [MenuItem(SmapDecalMenu, true)]
    private static bool ShowSmapDecal()
    {
        Menu.SetChecked(SmapDecalMenu, EditorPrefs.GetBool(SmapDecalPrefKey, false));
        return true;
    }

    private static bool HasMarker()
    {
        for (var i = 0; i < SceneManager.sceneCount; i++)
        {
            foreach (var root in SceneManager.GetSceneAt(i).GetRootGameObjects())
            {
                if (root.name == MarkerName && root.activeInHierarchy)
                {
                    return true;
                }
            }
        }

        return false;
    }

    static void Start()
    {
        UseSmapDecal = EditorPrefs.GetBool(SmapDecalPrefKey, false);
        bundleFolderPath = Path.Combine(Application.dataPath + "/Tools/Unity Bundle Loader/Loaded Bundles");
        LoadAssetBundles();
    }
    static void LoadAssetBundles()
    {
        if (!Directory.Exists(bundleFolderPath))
        {
            Debug.LogError("Bundle folder not found at path: " + bundleFolderPath);
            return;
        }

        string[] bundlePaths = Directory.GetFiles(bundleFolderPath, "*.bundle");
        foreach (string bundlePath in bundlePaths)
        {
            LoadAssetBundle(bundlePath);
        }
    }
    static void LoadAssetBundle(string path)
    {
        path = path.Replace("\\", "/");
        AssetBundle assetBundle = AssetBundle.LoadFromFile(path);
        if (assetBundle == null)
        {
            Debug.LogError("Failed to load asset bundle at path: " + path);
            return;
        }
        Object[] assets = assetBundle.LoadAllAssets();

        foreach (Object asset in assets)
        {
            if (asset is GameObject)
            {
                GameObject instantiatedObject = Object.Instantiate((GameObject)asset);

                Renderer[] renderers = instantiatedObject.GetComponentsInChildren<Renderer>();
                foreach (Renderer renderer in renderers)
                {
                    if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
                    {
                        foreach (Material m in renderer.materials)
                        {
                            if(UseSmapDecal)
                            {
                                m.shader = Shader.Find("p0/Reflective/Bumped Specular SMap_Decal");
                            }
                            else
                            {
                                m.shader = Shader.Find("p0/Reflective/Bumped Specular SMap");
                            }
                        }
                    }
                }
            }
        }
        assetBundle.Unload(false);
    }
}
