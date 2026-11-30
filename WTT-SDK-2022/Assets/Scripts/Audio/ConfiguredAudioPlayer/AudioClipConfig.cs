namespace Audio.ConfiguredAudioPlayer
{
	[global::System.Serializable]
	public class AudioClipConfig
	{
		public global::UnityEngine.AudioClip clip;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float volume = 1f;
		public float pitch = 1f;
		public bool loop;
		public float fadeInTime;
		public float fadeOutTime;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float spatialBlend;
	}
}
