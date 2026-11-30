using System;
using AssetBundleBrowser.AssetBundleDataSource;
using UnityEditor;
using UnityEngine;

namespace AssetBundleBrowser.Imposter
{
    /// <summary>
    ///     Entry point for building the configured bundles without opening the editor window
    /// </summary>
    public static class ImposterBatchBuild
    {
        private const string OutputArgument = "-imposterOutput";

        /// <summary>
        ///     Build every configured bundle for the active build target. Run it with -executeMethod, the folder after
        ///     -imposterOutput is where the bundles go
        /// </summary>
        public static void Build()
        {
            var output = "AssetBundles";
            var arguments = Environment.GetCommandLineArgs();
            var position = Array.IndexOf(arguments, OutputArgument);
            if (position >= 0 && position + 1 < arguments.Length)
                output = arguments[position + 1];

            var info = new ABBuildInfo
            {
                outputDirectory = output,
                options = BuildAssetBundleOptions.ChunkBasedCompression,
                buildTarget = EditorUserBuildSettings.activeBuildTarget,
            };
            var built = ImposterBuilder.BuildAssetBundles(info, AssetDatabaseABDataSource.CreateDataSources()[0]);
            Debug.Log("ImposterBatchBuild: " + (built ? "built into " : "failed to build into ") + output);
            EditorApplication.Exit(built ? 0 : 1);
        }
    }
}
