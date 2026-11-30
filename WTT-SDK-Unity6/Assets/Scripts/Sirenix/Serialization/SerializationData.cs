namespace Sirenix.Serialization
{
	[global::System.Serializable]
	public struct SerializationData
	{
		public global::Sirenix.Serialization.DataFormat SerializedFormat;
		public byte[] SerializedBytes;
		public global::System.Collections.Generic.List<global::UnityEngine.Object> ReferencedUnityObjects;
		public string SerializedBytesString;
		public global::UnityEngine.Object Prefab;
		public global::System.Collections.Generic.List<global::UnityEngine.Object> PrefabModificationsReferencedUnityObjects;
		public global::System.Collections.Generic.List<string> PrefabModifications;
		public global::System.Collections.Generic.List<global::Sirenix.Serialization.SerializationNode> SerializationNodes;
	}
}
