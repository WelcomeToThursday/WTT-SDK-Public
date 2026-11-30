namespace Audio.Effects
{
	[global::System.Serializable]
	public class ZombieInfectionHearingPreset : global::Audio.Effects.HearingPreset
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip _startClip;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _heartbeatPitchCurve;
		[global::UnityEngine.SerializeField]
		private float _heartbeatVolume;
		[global::UnityEngine.SerializeField]
		private float _heartbeatFadeOut;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _lowpassCurve;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _highpassCurve;
		[global::UnityEngine.SerializeField]
		private float _highpassResonance;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AudioClip[] _psychoClips;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _psychoDelay;
		[global::UnityEngine.SerializeField]
		private float _coughInterval;
	}
}
