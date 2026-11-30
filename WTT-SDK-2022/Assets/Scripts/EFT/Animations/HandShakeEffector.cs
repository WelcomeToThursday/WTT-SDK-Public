namespace EFT.Animations
{
	[global::System.Serializable]
	public class HandShakeEffector
	{
		public bool IsAiming;
		[global::UnityEngine.SerializeField]
		private float _shakeIntensity;
		[global::UnityEngine.SerializeField]
		private float _energyMultiplier;
		[global::UnityEngine.SerializeField]
		private float _energyLowerLimit;
		[global::UnityEngine.SerializeField]
		private float _energyFractureLimit;
		[global::UnityEngine.SerializeField]
		private bool _useHandShakeParams;
		[global::UnityEngine.SerializeField]
		private global::BreathParameters _handShakeParams;
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _handsRotationSpringXRandom;
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _handsRotationSpringYRandom;
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _recoilRotationSpringTremorXRandom;
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _recoilRotationSpringTremorYRandom;
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _recoilRotationSpringTremorZRandom;
		[global::UnityEngine.SerializeField]
		private float _curveFrequency;
		[global::UnityEngine.SerializeField]
		private float _curveIntensity;
		[global::UnityEngine.SerializeField]
		private global::EFT.Animations.AnimVal[] _curves;
		[global::UnityEngine.SerializeField]
		private bool _enableDamping;
		[global::UnityEngine.SerializeField]
		private float _dampingStartTimePercent;
	}
}
