namespace Sirenix.Serialization
{
	[global::System.Serializable]
	public struct SerializationData
	{
		[global::UnityEngine.SerializeField]
		public global::Sirenix.Serialization.DataFormat SerializedFormat;
		[global::UnityEngine.SerializeField]
		public byte[] SerializedBytes;
		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::UnityEngine.Object> ReferencedUnityObjects;
		[global::UnityEngine.SerializeField]
		public string SerializedBytesString;
		[global::UnityEngine.SerializeField]
		public global::UnityEngine.Object Prefab;
		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::UnityEngine.Object> PrefabModificationsReferencedUnityObjects;
		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<string> PrefabModifications;
		[global::UnityEngine.SerializeField]
		public global::System.Collections.Generic.List<global::Sirenix.Serialization.SerializationNode> SerializationNodes;
	}
}
