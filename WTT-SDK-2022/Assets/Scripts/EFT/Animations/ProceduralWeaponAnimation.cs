namespace EFT.Animations
{
	public class ProceduralWeaponAnimation : global::UnityEngine.MonoBehaviour
	{
		public global::UnityEngine.Vector3 WeaponLocalPosition;
		public global::UnityEngine.Vector3 WeaponLocalRotation;
		public global::EFT.Animations.PlayerSpring HandsContainer;
		public global::UnityEngine.GameObject CameraContainer;
		[global::EnumBitMaskAttribute(typeof(global::EFT.Animations.EProceduralAnimationMask))]
		public global::EFT.Animations.EProceduralAnimationMask Mask;
		public global::EFT.Animations.BreathEffector Breath;
		public global::WalkEffector Walk;
		public global::MotionEffector MotionReact;
		public global::ForceEffector ForceReact;
		public global::ShotEffector Shootingg;
		public global::TurnAwayEffector TurnAway;
		public global::CustomEffector CustomEffector;
		public global::EFT.Animations.HandShakeEffector HandShakeEffector;
		public global::WeaponAiming WeaponAiming;
		public global::UnityEngine.Vector3 Offset;
		public global::UnityEngine.Vector2 AgsDeltaHeightRange;
		public global::UnityEngine.Vector2 _cameraShiftToLineOfSight;
		public float WeaponFlipSpeed;
		public float CameraSmoothTime;
		[global::UnityEngine.SerializeField]
		private bool _crankRecoil;
		public bool _shouldMoveWeaponCloser;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 _vCameraTarget;
		public global::UnityEngine.Vector3 RotationCameraOffset;
		public global::EFT.EPointOfView _pointOfView;
		public global::WeaponPrefab.AimPlane _currentAimingPlane;
		public global::WeaponPrefab.AimPlane _farPlane;
		public float _fovCompensatoryDistance;
		public float _agsDeltaHeight;
		public global::UnityEngine.Vector3 _shotDirection;
		public global::UnityEngine.Vector3 TacticalReloadStiffnes;
		public float TacticalReloadPosition;
		[global::UnityEngine.TooltipAttribute("Диапазон возможной скорости, с которой камера будет доворачиваться до угла задирания оружия, активизируется при автоматическом огне")]
		public global::UnityEngine.Vector2 CameraToWeaponAngleSpeedRange;
		[global::UnityEngine.TooltipAttribute("Шаг роста скорости, с которой камера будет доворачиваться до угла задирания оружия, активизируется при автоматическом огне")]
		public float CameraToWeaponAngleStep;
		public float CameraSmoothSteady;
		public float CameraSmoothRecoil;
		public float MountingCameraSmoothRecoilMultiplier;
		public float BipodCameraSmoothRecoilMultiplier;
		public float CameraSmoothOut;
		public float MountingCameraSpeed;
		public global::EFT.Player.BetterValueBlender CameraSmoothBlender;
		public global::UnityEngine.Vector3 AimSwayMax;
		public global::UnityEngine.Vector3 AimSwayMin;
		public float SwayFalloff;
		public float AimSwayStartsThreshold;
		public float AimSwayMaxThreshold;
		public global::UnityEngine.Vector3 PlayerBonesThirdRootOffset;
		public global::UnityEngine.Quaternion PlayerBonesThirdRootRotationOffset;
		public float SmoothedTilt;
		public float PossibleTilt;
		public float _launcherZeroZ;
		public float _launcherRotationZeroX;
		public global::UnityEngine.Vector3 RotationZeroSum;
		public global::UnityEngine.Vector3 PositionZeroSum;
		public global::EFT.Player.BetterValueBlender BlindfireBlender;
		public global::EFT.Player.ValueBlender TiltBlender;
		public global::UnityEngine.Vector3 BlindFireOffset;
		public global::UnityEngine.Vector3 BlindFireRotation;
		public global::UnityEngine.Vector3 BlindFireCamera;
		public global::UnityEngine.Vector3 SideFireOffset;
		public global::UnityEngine.Vector3 SideFireRotation;
		public global::UnityEngine.Vector3 SideFireCamera;
		public float Pitch;
		public float AimingDisplacementStr;
		public global::UnityEngine.Vector3 BlindFireEndPosition;
		public bool BlockOverrideWeaponTransformParameters;
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector3 vector;
	}
}
