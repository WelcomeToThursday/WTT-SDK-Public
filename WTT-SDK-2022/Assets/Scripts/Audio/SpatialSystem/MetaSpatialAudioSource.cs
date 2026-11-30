namespace Audio.SpatialSystem
{
	[global::UnityEngine.RequireComponent(typeof(global::MetaXRAudioSource), typeof(global::MetaXRAudioSourceExperimentalFeatures))]
	public class MetaSpatialAudioSource : global::Audio.SpatialSystem.BaseSpatialAudioSource
	{
		[global::UnityEngine.SerializeField]
		private global::MetaXRAudioSource _metaXRAudioSource;
		[global::UnityEngine.SerializeField]
		private global::MetaXRAudioSourceExperimentalFeatures _metaXRAudioSourceExperimental;
	}
}
