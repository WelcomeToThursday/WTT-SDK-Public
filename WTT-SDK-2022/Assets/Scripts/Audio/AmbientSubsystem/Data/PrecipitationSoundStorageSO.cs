namespace Audio.AmbientSubsystem.Data
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Scriptable objects/Audio/PrecipitationSoundStorageSO", fileName = "PrecipitationSoundStorageSO")]
	public class PrecipitationSoundStorageSO : global::UnityEngine.ScriptableObject, global::Audio.AmbientSubsystem.Data.ISeasonSoundStorage<global::ERainIntensity>
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.AmbientSubsystem.Data.PrecipitationSoundStorage _storage;
	}
}
