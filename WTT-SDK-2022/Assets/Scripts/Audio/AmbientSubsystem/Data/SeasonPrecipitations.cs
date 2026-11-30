namespace Audio.AmbientSubsystem.Data
{
	[global::System.Serializable]
	public class SeasonPrecipitations : global::SerializableEnumDictionary<global::ESeasonStatus, global::Audio.AmbientSubsystem.Data.PrecipitationsByIntensity>
	{
		[global::System.NonSerialized]
		private global::System.Collections.Generic.List<string> _keys;
	}
}
