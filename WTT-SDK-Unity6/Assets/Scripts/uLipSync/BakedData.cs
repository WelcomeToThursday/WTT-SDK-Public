namespace uLipSync
{
	public class BakedData : global::UnityEngine.ScriptableObject
	{
		public global::uLipSync.Profile profile;
		public global::UnityEngine.AudioClip audioClip;
		public global::uLipSync.Profile bakedProfile;
		public global::UnityEngine.AudioClip bakedAudioClip;
		public float duration;
		public global::System.Collections.Generic.List<global::uLipSync.BakedFrame> frames;
	}
}
