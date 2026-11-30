namespace EFT
{
	[global::System.Serializable]
	[global::System.Reflection.ObfuscationAttribute(Exclude = true)]
	public class SurfaceSet
	{
		public global::BaseBallistic.ESurfaceSound Surface;
		public global::EFT.SoundBank RunSoundBank;
		public global::EFT.SoundBank SprintSoundBank;
		public global::EFT.SoundBank StopSoundBank;
		public global::EFT.SoundBank LandingSoundBank;
		public global::EFT.SoundBank TurnSoundBank;
		public global::EFT.SoundBank DuckSoundBank;
		public global::EFT.SoundBank ProneSoundBank;
		public global::EFT.SoundBank ProneDropSoundBank;
		public global::EFT.SoundBank JumpSoundBank;
		[global::UnityEngine.SpaceAttribute]
		[global::UnityEngine.HeaderAttribute("Vaulting Sounds")]
		public global::EFT.Vaulting.VaultingSoundSet VaultSoundSet = new global::EFT.Vaulting.VaultingSoundSet();
		public global::EFT.Vaulting.VaultingSoundSet SprintVaultSoundSet = new global::EFT.Vaulting.VaultingSoundSet();
		public global::EFT.Vaulting.VaultingSoundSet ClimbSoundSet = new global::EFT.Vaulting.VaultingSoundSet();
	}
}
