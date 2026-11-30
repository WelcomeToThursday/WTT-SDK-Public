namespace Audio.Effects
{
	[global::System.Serializable]
	public sealed class ZombieInfectionHearingPreset : global::Audio.Effects.HearingPreset
	{
		[global::UnityEngine.TooltipAttribute("Played once when the infection starts accumulating.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip _startClip;
		[global::UnityEngine.TooltipAttribute("Heartbeat pitch by apply progress. 1 is the clip base tempo")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _heartbeatPitchCurve;
		[global::UnityEngine.SerializeField]
		private float _heartbeatVolume;
		[global::UnityEngine.SerializeField]
		private float _heartbeatFadeOut;
		[global::UnityEngine.TooltipAttribute("World lowpass frequency in Hz by apply progress from 0 to 1. The last key is held while the effect is active.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _lowpassCurve;
		[global::UnityEngine.TooltipAttribute("Highpass frequency in Hz by apply progress from 0 to 1. The last key is held while the effect is active.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _highpassCurve;
		[global::UnityEngine.SerializeField]
		private float _highpassResonance;
		[global::UnityEngine.TooltipAttribute("Head pain and psycho sounds played at random intervals.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip[] _psychoClips;
		[global::UnityEngine.TooltipAttribute("Random delay between psycho sounds, seconds: x is min, y is max.")]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _psychoDelay;
		[global::UnityEngine.TooltipAttribute("Interval between coughs while the infection is accumulating, seconds.")]
		[global::UnityEngine.SerializeField]
		private float _coughInterval;
	}
}
