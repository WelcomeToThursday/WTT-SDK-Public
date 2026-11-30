namespace Audio.Effects
{
	[global::System.Serializable]
	public class TinnitusHearingPreset : global::Audio.Effects.HearingPreset
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip _ringingClip;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _ringingVolumeCurve;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _lowpassCurve;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _worldVolumeCurve;
	}
}
