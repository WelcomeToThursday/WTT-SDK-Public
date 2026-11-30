namespace Audio.Effects
{
	[global::System.Serializable]
	public sealed class TinnitusHearingPreset : global::Audio.Effects.HearingPreset
	{
		[global::UnityEngine.TooltipAttribute("Ringing loop played while the effect is active.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip _ringingClip;
		[global::UnityEngine.TooltipAttribute("Ringing volume by effect progress.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _ringingVolumeCurve;
		[global::UnityEngine.TooltipAttribute("World lowpass frequency by effect progress.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _lowpassCurve;
		[global::UnityEngine.TooltipAttribute("World volume offset in dB by effect progress")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _worldVolumeCurve;
	}
}
