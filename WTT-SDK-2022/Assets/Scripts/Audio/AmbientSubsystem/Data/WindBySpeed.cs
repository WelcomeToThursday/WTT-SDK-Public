namespace Audio.AmbientSubsystem.Data
{
	[global::System.Serializable]
	public class WindBySpeed : global::SerializableEnumDictionary<global::EFT.Weather.EWindSpeed, global::Audio.AmbientSubsystem.Data.EnvironmentSoundContainer>
	{
		[global::System.NonSerialized]
		private global::System.Collections.Generic.List<string> _keys;
	}
}
