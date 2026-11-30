namespace EFT
{
	public class ScenesPreset : global::UnityEngine.ScriptableObject
	{
		public global::EFT.ScenesPreset.Guid ActiveSceneGuid;
		public string ServerName;
		public global::System.Collections.Generic.List<global::EFT.ScenesPreset.Guid> ScenesGuids;
		public global::EFT.ScenesPreset[] ChildPresets;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("ActiveSceneName")]
		[global::UnityEngine.SerializeField]
		private string _activeSceneName;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("ScenesResourceKeys")]
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::EFT.SceneResourceKey> _scenesResourceKeys;

		[global::System.Serializable]
		public class Guid : global::EFT.ISceneResource
		{
			public Guid(string guid, bool onlyOffline)
			{
			}

			public string guid;
			[global::UnityEngine.SerializeField]
			private bool _onlyOffline;
		}
	}
}
