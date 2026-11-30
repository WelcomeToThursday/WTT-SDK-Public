namespace Audio.SpatialSystem
{
	[global::UnityEngine.RequireComponent(typeof(global::UnityEngine.AudioSource))]
	public abstract class BaseSpatialAudioSource : global::UnityEngine.MonoBehaviour, global::Audio.SpatialSystem.ISpatialized, global::Audio.ReverbSubsystem.IReverberated, global::Audio.IManualUpdated
	{
	}
}
