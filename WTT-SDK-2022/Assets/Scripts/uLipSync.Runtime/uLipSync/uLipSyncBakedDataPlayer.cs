namespace uLipSync
{
	public class uLipSyncBakedDataPlayer : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.AudioSource audioSource;
		public global::uLipSync.BakedData bakedData;
		public bool playOnAwake = true;
		public bool playAudioSource = true;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float volume = 1f;
		[global::UnityEngine.RangeAttribute(-0.3f, 0.3f)]
		public float timeOffset = 0.1f;
		public global::uLipSync.LipSyncUpdateEvent onLipSyncUpdate;
		public float soundFadeInDurationSec = 0.02f;
		public float soundFadeOutDurationSec = 0.25f;
		public float skipFadeOutDurationSec = 0.015f;
	}
}
