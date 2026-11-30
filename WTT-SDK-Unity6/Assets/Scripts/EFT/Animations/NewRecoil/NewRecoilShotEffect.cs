namespace EFT.Animations.NewRecoil
{
	[global::System.Serializable]
	public class NewRecoilShotEffect
	{
		public bool UseOffset;
		public bool RecoilEffectOn;
		public bool ProgressPowerOn;
		public int ProgressPowerShot;
		public float IncomingRotationStrengthMultiplier;
		public global::ShotEffector.RecoilShotVal[] ShotRecoilProcessValues;
		public global::System.Collections.Generic.List<global::ShotsGroupSettings> ShotsGroupsSettings;
		public global::UnityEngine.Vector2 BasicRecoilRotationStrengthRange;
		public global::UnityEngine.Vector2 BasicRecoilPositionStrengthRange;
		public int RecoilStableShotIndex;
		public global::EFT.Animations.NewRotationRecoilProcess HandRotationRecoil;
		public global::EFT.Animations.RecoilProcessBase HandPositionRecoil;
		public global::EFT.Animations.RecoilProcessBase CameraRotationRecoil;
		public global::WeaponRecoil WeaponRecoil;
		public global::UnityEngine.Vector2 BasicPlayerRecoilRotationStrength;
		public global::UnityEngine.Vector2 BasicPlayerRecoilPositionStrength;
		public global::UnityEngine.Vector2 BasicPlayerRecoilDegreeRange;
		public global::UnityEngine.Vector3 RecoilDirection;
		public global::UnityEngine.Vector2 BasicRecoilRadian;
		public global::UnityEngine.Vector3 IntensitySeparateFactors;
		public global::UnityEngine.Vector2 OverheatBarrelMove;
		public float BarrelMoveMult;
	}
}
