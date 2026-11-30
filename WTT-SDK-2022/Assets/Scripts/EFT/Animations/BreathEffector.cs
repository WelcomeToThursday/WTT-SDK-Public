namespace EFT.Animations
{
	[global::System.Serializable]
	public class BreathEffector : global::EFT.Animations.IEffector
	{
		public bool IsAiming;
		public float Intensity;
		public global::CW2.Animations.SmoothRandom XRandom;
		public global::CW2.Animations.SmoothRandom YRandom;
		[global::UnityEngine.HeaderAttribute("Tremor")]
		public global::CW2.Animations.SmoothRandom TremorXRandom;
		public global::CW2.Animations.SmoothRandom TremorYRandom;
		public global::CW2.Animations.SmoothRandom TremorZRandom;
		[global::UnityEngine.HeaderAttribute("Hip Wiggle")]
		public global::CW2.Animations.SmoothRandom HipXRandom;
		public global::CW2.Animations.SmoothRandom HipZRandom;
		public float HipPenalty;
		public global::EFT.Animations.AnimVal[] Curves;
		public global::BreathParameters BreathParams;
		public bool TremorOn;
		public bool Fracture;
		public float StiffUntill;
		public float EnergyLowerLimit;
		public float EnergyFractureLimit;
		public float AmplitudeGainPerShot;
		public float Delay;
		[global::UnityEngine.HeaderAttribute("Mounting")]
		public float MountingVerticalOutOfBreathMultiplier;
		public float MountingHorizontalOutOfBreathMultiplier;
		public float BipodOutOfBreathMultiplier;
		public bool IsInMounting;
		public bool IsVerticalMounting;
		public bool IsBipodUsed;
		public global::EFT.Player.BetterValueBlender AmplitudeGain;
		public global::EFT.Player.BetterValueBlender Hardness;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _baseHipRandomAmplitudes;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 _randomBetween;
		[global::UnityEngine.SerializeField]
		private float _shotHardness;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.AnimationCurve _lackOfOxygenStrength;
		public bool TestBreath;
	}
}
