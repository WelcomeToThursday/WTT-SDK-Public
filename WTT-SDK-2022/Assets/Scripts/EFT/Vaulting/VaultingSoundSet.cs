namespace EFT.Vaulting
{
	[global::System.Serializable]
	public class VaultingSoundSet
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::EFT.Vaulting.VaultingSoundSet.VaultingSoundElement> VaultingBanks;

		[global::System.Serializable]
		public class VaultingSoundElement
		{
			[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("SoundStateType")]
			public global::EFT.Vaulting.EVaultingSoundState SoundState;
			public global::EFT.SoundBank SoundBank;
			public global::EFT.Vaulting.VolumeRange VolumeRange;
		}
	}
}
