namespace Audio.ConfiguredAudioPlayer
{
	[global::System.Serializable]
	public class AudioClipConfig
	{
		public global::UnityEngine.AudioClip clip;
		public float volume;
		public float pitch;
		public bool loop;
		public float fadeInTime;
		public float fadeOutTime;
		public float spatialBlend;
	}
}
