using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Injector;
using UnityEditor.Build.Pipeline.Interfaces;

namespace AssetBundleBrowser.Imposter
{
    /// <summary>
    ///     Build task that empties the reference lists of stand-in assets
    /// </summary>
    /// <remarks>
    ///     SBP leaves out of a mod's file every object that a referenced asset also references, scripts included.
    ///     A stand-in's bundle is deleted after the build, so anything it claimed would be missing in game.
    /// </remarks>
    public class StripImposterReferences : IBuildTask
    {
        /// <inheritdoc />
        public int Version => 1;

#pragma warning disable 649
        [InjectContext(ContextUsage.In)]
        private IBundleBuildContent m_Content;

        [InjectContext]
        private IDependencyData m_DependencyData;
#pragma warning restore 649

        /// <inheritdoc />
        public ReturnCode Run()
        {
            foreach (var bundle in m_Content.BundleLayout)
            {
                if (!ImposterBuilder.IsImposterBundle(bundle.Key))
                {
                    continue;
                }

                foreach (var asset in bundle.Value)
                {
                    if (m_DependencyData.AssetInfo.TryGetValue(asset, out AssetLoadInfo info))
                    {
                        info.referencedObjects = new List<ObjectIdentifier>();
                    }
                }
            }

            return ReturnCode.Success;
        }
    }
}
