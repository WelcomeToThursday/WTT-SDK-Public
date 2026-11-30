namespace Audio.Data
{
	public class AudioLibrary : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::Audio.Data.AudioLibrary.AudioConfig[] _data;
		[global::UnityEngine.SerializeField]
		private bool _preloadAudioData;

		[global::System.Serializable]
		public class AudioConfig
		{
			public string key;
			public global::UnityEngine.AudioClip clip;
			public float volume = 1f;
		}
	}
}
