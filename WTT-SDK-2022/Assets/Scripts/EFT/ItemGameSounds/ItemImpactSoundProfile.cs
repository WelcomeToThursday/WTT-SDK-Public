namespace EFT.ItemGameSounds
{
	[global::System.Serializable]
	public class ItemImpactSoundProfile
	{
		[global::UnityEngine.SerializeField]
		private string _soundId;
		[global::UnityEngine.SerializeField]
		private global::EFT.ItemGameSounds.ItemImpactSoundProfile.SurfaceSoundDictionary _soundBanks = new global::EFT.ItemGameSounds.ItemImpactSoundProfile.SurfaceSoundDictionary();

		[global::System.Serializable]
		private class SurfaceSoundDictionary : global::SerializableEnumDictionary<global::BaseBallistic.ESurfaceSound, global::EFT.SoundBank>
		{
		}
	}
}
