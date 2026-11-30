namespace uLipSync
{
	public class BakedData : global::UnityEngine.ScriptableObject
	{
		public global::uLipSync.Profile profile;
		public global::UnityEngine.AudioClip audioClip;
		[global::UnityEngine.HideInInspector]
		public global::uLipSync.Profile bakedProfile;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.AudioClip bakedAudioClip;
		public float duration;
		public global::System.Collections.Generic.List<global::uLipSync.BakedFrame> frames;
	}
}
