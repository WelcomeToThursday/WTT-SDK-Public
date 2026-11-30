namespace Audio.AmbientSubsystem
{
	[global::System.Serializable]
	public class DayTimeAmbientSeasonClips : global::SerializableEnumDictionary<global::ESeasonStatus, global::Audio.AmbientSubsystem.DayTimeAmbientSoundContainer>
	{
		[global::System.NonSerialized]
		private global::System.Collections.Generic.List<string> _keys;
	}
}
