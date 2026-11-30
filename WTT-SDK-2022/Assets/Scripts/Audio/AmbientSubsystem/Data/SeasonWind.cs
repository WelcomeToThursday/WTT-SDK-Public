namespace Audio.AmbientSubsystem.Data
{
	[global::System.Serializable]
	public class SeasonWind : global::SerializableEnumDictionary<global::ESeasonStatus, global::Audio.AmbientSubsystem.Data.WindBySpeed>
	{
		[global::System.NonSerialized]
		private global::System.Collections.Generic.List<string> _keys;
	}
}
