namespace Audio.AmbientSubsystem.Data
{
	[global::System.Serializable]
	public class PrecipitationSoundStorage : global::Audio.AmbientSubsystem.Data.ISeasonSoundStorage<global::ERainIntensity>
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.SeasonPrecipitations _seasonPrecipitations = new global::Audio.AmbientSubsystem.Data.SeasonPrecipitations();
	}
}
