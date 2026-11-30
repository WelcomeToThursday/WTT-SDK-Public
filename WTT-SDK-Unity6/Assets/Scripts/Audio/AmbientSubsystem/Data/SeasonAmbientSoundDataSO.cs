namespace Audio.AmbientSubsystem.Data
{
	public class SeasonAmbientSoundDataSO : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.WindSoundStorage _windSoundStorage;
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.DayTimeAmbientSeasonClips _dayTimeAmbientSeasonClips;
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.PrecipitationSoundStorageSO _precipitationSoundStorageSo;
	}
}
