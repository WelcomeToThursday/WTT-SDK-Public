namespace DialogSystem
{
	public class TraderLipSyncSO : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::DialogSystem.TraderLipSyncSO.LipSyncEntry> _entries;

		[global::System.Serializable]
		public class LipSyncEntry
		{
			public global::EFT.Profile.ETraderType TraderType;
			public global::EFT.AnimationSequencePlayer.LipSyncDictionary LipSyncDict;
		}
	}
}
