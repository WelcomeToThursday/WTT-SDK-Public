namespace Audio.AmbientSubsystem.Data
{
	[global::System.Serializable]
	public class WindSoundStorage : global::Audio.AmbientSubsystem.Data.ISeasonSoundStorage<global::EFT.Weather.EWindSpeed>
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.SeasonWind _seasonPrecipitations = new global::Audio.AmbientSubsystem.Data.SeasonWind();
	}
}
