using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Content;
using UnityEditor.Build.Pipeline;
using UnityEditor.Build.Pipeline.Interfaces;

namespace AssetBundleBrowser
{
    public class ImposterIdentifierGenerator : IDeterministicIdentifiers
    {
        private readonly IDeterministicIdentifiers m_FallbackGenerator;
        public Dictionary<string, string> CustomCabIdMap { get; } = new Dictionary<string, string>();

        public ImposterIdentifierGenerator()
        {
            m_FallbackGenerator = new PrefabPackedIdentifiers();
        }

        public long SerializationIndexFromObjectIdentifier(ObjectIdentifier objectID)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(objectID.guid);

            // custom data stored in an asset's .meta file at 'userData'
            long canonicalPathID = AssetUserDataHelper.GetData<long>(assetPath, Imposter.ImposterBuilder.CanonicalPathIDKey);
            if (canonicalPathID != default && objectID.localIdentifierInFile == MainObjectID(assetPath))
            {
                return canonicalPathID;
            }

            return m_FallbackGenerator.SerializationIndexFromObjectIdentifier(objectID);
        }

        // The base game's id belongs to the asset's main object. A prefab's other objects would otherwise share it
        private readonly Dictionary<string, long> m_MainObjectIDs = new Dictionary<string, long>();

        private long MainObjectID(string assetPath)
        {
            if (!m_MainObjectIDs.TryGetValue(assetPath, out long id))
            {
                var main = AssetDatabase.LoadMainAssetAtPath(assetPath);
                if (main == null || !AssetDatabase.TryGetGUIDAndLocalFileIdentifier(main, out string _, out id))
                {
                    id = 0;
                }

                m_MainObjectIDs[assetPath] = id;
            }

            return id;
        }

        public string GenerateInternalFileName(string bundleName)
        {
            if (CustomCabIdMap.TryGetValue(bundleName, out string customCabId))
            {
                return customCabId;
            }

            return m_FallbackGenerator.GenerateInternalFileName(bundleName);
        }
    }
}