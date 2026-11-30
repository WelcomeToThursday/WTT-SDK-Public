namespace Audio.AmbientSubsystem.Data
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Scriptable objects/Audio/SeasonAmbientSoundDataSO", fileName = "SeasonAmbientSoundData")]
	public class SeasonAmbientSoundDataSO : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.WindSoundStorage _windSoundStorage;
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.DayTimeAmbientSeasonClips _dayTimeAmbientSeasonClips = new global::Audio.AmbientSubsystem.DayTimeAmbientSeasonClips();
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.PrecipitationSoundStorageSO _precipitationSoundStorageSo;
	}
}
