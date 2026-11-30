namespace Audio.ConfiguredAudioPlayer
{
	[global::System.Serializable]
	public class AudioClipConfig : global::System.IEquatable<global::Audio.ConfiguredAudioPlayer.AudioClipConfig>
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

		public bool Equals(global::Audio.ConfiguredAudioPlayer.AudioClipConfig other)
		{
			return default;
		}
	}
}
