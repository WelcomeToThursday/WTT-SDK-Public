namespace EFT
{
	public class DetailTraumaMeshCatalog : global::UnityEngine.ScriptableObject
	{
		public global::EFT.DetailTraumaMeshCatalog.HeadGroup[] Heads;
		public global::EFT.DetailTraumaMeshCatalog.SlotReplacement[] DefaultReplacements;
		public global::UnityEngine.GameObject DefaultParticlePrefab;
		public global::EFT.SoundBank DefaultSound;

		[global::System.Serializable]
		public class HeadGroup
		{
			public string HeadName;
			public global::EFT.DetailTraumaMeshCatalog.SlotReplacement[] Replacements;
		}

		[global::System.Serializable]
		public class SlotReplacement
		{
			public global::EFT.EDetailTraumaSlot Slot;
			public string BundlePath;
			public string AssetName;
			public global::UnityEngine.GameObject ParticlePrefab;
			public global::EFT.SoundBank Sound;
		}
	}
}
