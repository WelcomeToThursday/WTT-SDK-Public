namespace Audio.Data
{
	public class SoundBankWithSettings : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.AudioClip> Clips;
		public int Importance;
		public float BaseVolume;
		public float Rolloff;
	}
}
