namespace Audio.Data
{
	[global::UnityEngine.CreateAssetMenuAttribute(menuName = "Scriptable objects/Audio/SoundBankWithSettings", fileName = "SoundBankWithSettings")]
	public class SoundBankWithSettings : global::UnityEngine.ScriptableObject
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::UnityEngine.AudioClip> Clips;
		[global::UnityEngine.RangeAttribute(0f, 5f)]
		public int Importance;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float BaseVolume;
		[global::UnityEngine.RangeAttribute(0f, 1000f)]
		public float Rolloff;
	}
}
