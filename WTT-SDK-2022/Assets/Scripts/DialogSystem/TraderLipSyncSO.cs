namespace DialogSystem
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "TraderLipSyncSO", menuName = "ScriptableObjects/Dialog/TraderLipSyncSO")]
	public class TraderLipSyncSO : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::DialogSystem.TraderLipSyncSO.LipSyncEntry> _entries = new global::System.Collections.Generic.List<global::DialogSystem.TraderLipSyncSO.LipSyncEntry>();

		[global::System.Serializable]
		public class LipSyncEntry
		{
			public global::EFT.Profile.ETraderType TraderType;
			public global::EFT.AnimationSequencePlayer.LipSyncDictionary LipSyncDict;
		}
	}
}
