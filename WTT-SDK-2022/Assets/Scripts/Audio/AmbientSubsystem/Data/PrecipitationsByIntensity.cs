namespace Audio.AmbientSubsystem.Data
{
	[global::System.Serializable]
	public class PrecipitationsByIntensity : global::SerializableEnumDictionary<global::ERainIntensity, global::Audio.AmbientSubsystem.Data.EnvironmentSoundContainer>
	{
		[global::System.NonSerialized]
		private global::System.Collections.Generic.List<string> _keys;
	}
}
