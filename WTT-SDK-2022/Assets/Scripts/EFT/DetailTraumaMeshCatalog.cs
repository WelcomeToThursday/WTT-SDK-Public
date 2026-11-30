namespace EFT
{
	[global::UnityEngine.CreateAssetMenuAttribute(fileName = "DetailTraumaMeshCatalog", menuName = "Detail Trauma/Mesh Catalog")]
	public sealed class DetailTraumaMeshCatalog : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.TooltipAttribute("One group per head. Match by the spawned head object name.")]
		public global::EFT.DetailTraumaMeshCatalog.HeadGroup[] Heads;
		[global::UnityEngine.TooltipAttribute("Replacements used when the head has no own group, or that group has no bundle for the slot.")]
		public global::EFT.DetailTraumaMeshCatalog.SlotReplacement[] DefaultReplacements;
		[global::UnityEngine.TooltipAttribute("Particle prefab played when the slot has no own particle.")]
		public global::UnityEngine.GameObject DefaultParticlePrefab;
		[global::UnityEngine.TooltipAttribute("Sound played when the slot has no own sound.")]
		public global::EFT.SoundBank DefaultSound;

		[global::System.Serializable]
		public sealed class HeadGroup
		{
			[global::UnityEngine.TooltipAttribute("Spawned head object name. Filled from the source prefab.")]
			public string HeadName;
			public global::EFT.DetailTraumaMeshCatalog.SlotReplacement[] Replacements;
		}

		[global::System.Serializable]
		public sealed class SlotReplacement
		{
			public global::EFT.EDetailTraumaSlot Slot;
			[global::UnityEngine.TooltipAttribute("Bundle loaded asynchronously at spawn.")]
			public string BundlePath;
			[global::UnityEngine.TooltipAttribute("Asset name inside the bundle. Filled from the prefab name.")]
			public string AssetName;
			[global::UnityEngine.TooltipAttribute("Optional particle for this slot. Empty uses the catalog default.")]
			public global::UnityEngine.GameObject ParticlePrefab;
			[global::UnityEngine.TooltipAttribute("Optional sound for this slot. Empty uses the catalog default.")]
			public global::EFT.SoundBank Sound;
		}
	}
}
