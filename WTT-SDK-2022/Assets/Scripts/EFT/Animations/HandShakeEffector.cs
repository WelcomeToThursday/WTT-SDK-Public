namespace EFT.Animations
{
	[global::System.Serializable]
	public class HandShakeEffector : global::EFT.Animations.IEffector
	{
		public bool IsAiming;
		[global::UnityEngine.SerializeField]
		private float _shakeIntensity = 3f;
		[global::UnityEngine.SpaceAttribute(10f)]
		[global::UnityEngine.HeaderAttribute("Smooth Random")]
		[global::UnityEngine.SerializeField]
		private float _energyMultiplier = 1f;
		[global::UnityEngine.SerializeField]
		private float _energyLowerLimit = 0.05f;
		[global::UnityEngine.SerializeField]
		private float _energyFractureLimit = 0.3f;
		[global::UnityEngine.SerializeField]
		private bool _useHandShakeParams;
		[global::UnityEngine.SerializeField]
		private global::BreathParameters _handShakeParams;
		[global::UnityEngine.TooltipAttribute("Affects on Hands Rotation Spring")]
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _handsRotationSpringXRandom;
		[global::UnityEngine.TooltipAttribute("Affects on Hands Rotation Spring")]
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _handsRotationSpringYRandom;
		[global::UnityEngine.SpaceAttribute(10f)]
		[global::UnityEngine.HeaderAttribute("Tremor")]
		[global::UnityEngine.TooltipAttribute("Affects on Recoil Rotation Spring Zero")]
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _recoilRotationSpringTremorXRandom;
		[global::UnityEngine.TooltipAttribute("Affects on Recoil Rotation Spring Zero")]
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _recoilRotationSpringTremorYRandom;
		[global::UnityEngine.TooltipAttribute("Affects on Recoil Rotation Spring Zero")]
		[global::UnityEngine.SerializeField]
		private global::CW2.Animations.SmoothRandom _recoilRotationSpringTremorZRandom;
		[global::UnityEngine.SpaceAttribute(10f)]
		[global::UnityEngine.HeaderAttribute("Curves")]
		[global::UnityEngine.SerializeField]
		private float _curveFrequency = 1f;
		[global::UnityEngine.SerializeField]
		private float _curveIntensity = 1f;
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("Curves")]
		[global::UnityEngine.TooltipAttribute("Curves are initializing on weapon switch, so if you delete vals of curves or curves themselves, need to initialize them again to apply changes by switching the gun")]
		[global::UnityEngine.SerializeField]
		private global::EFT.Animations.AnimVal[] _curves;
		[global::UnityEngine.SpaceAttribute(10f)]
		[global::UnityEngine.HeaderAttribute("Damping")]
		[global::UnityEngine.SerializeField]
		private bool _enableDamping = true;
		[global::UnityEngine.SerializeField]
		private float _dampingStartTimePercent = 50f;
	}
}
