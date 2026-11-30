namespace EFT.Animations
{
	[global::System.Serializable]
	public class NewRotationRecoilProcess : global::EFT.Animations.RotationRecoilProcessBase
	{
		public global::UnityEngine.Vector2 AfterRecoilOffsetVerticalRange;
		public global::UnityEngine.Vector2 AfterRecoilOffsetHorizontalRange;
		public global::UnityEngine.Vector2 ProgressRecoilAngleOnStable;
		public float ToNextStablePointDistanceLimit;
		public global::UnityEngine.Vector2 NextStablePointDistanceRange;
		public float RecoilReturnTrajectoryOffset;
		public float StableAngleIncreaseStep;
		public float ReturnTrajectoryDumping;
		public float CategoryIntensityMultiplier;
		public float ToNextCurrentSpeed;
		public float MountVerticalRecoilMultiplier;
		public float MountHorizontalRecoilMultiplier;
		public float MountingReturnHandSpeedMultiplier;
		public float BipodRecoilMultiplier;
		public float BipodReturnHandSpeedMultiplier;
		public bool ResetAfterShot;
		public global::UnityEngine.AnimationCurve ReturnSpeedCurve;
		[global::UnityEngine.HideInInspector]
		public bool AutoFireOn;
		[global::UnityEngine.HideInInspector]
		public float MultiplayerByShotIndex;
		[global::UnityEngine.HideInInspector]
		public float CurrentAngleAdd;
	}
}
