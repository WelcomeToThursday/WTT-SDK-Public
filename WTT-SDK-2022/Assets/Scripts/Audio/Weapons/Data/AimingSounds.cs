namespace Audio.Weapons.Data
{
	[global::System.Serializable]
	public class AimingSounds : global::SerializableEnumDictionary<global::EFT.Weapons.Data.ESoundWeaponType, global::Audio.Data.SoundBankWithSettings>
	{
		[global::System.NonSerialized]
		private global::System.Collections.Generic.List<string> _keys;
	}
}
