namespace EFT
{
	[global::System.Serializable]
	public class AudioSingleClipContainer : global::EFT.IAudioClipContainer
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip _clip;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		[global::UnityEngine.SerializeField]
		private float _volume = 1f;
		[global::UnityEngine.SerializeField]
		private int _maxDistance = 100;
	}
}
