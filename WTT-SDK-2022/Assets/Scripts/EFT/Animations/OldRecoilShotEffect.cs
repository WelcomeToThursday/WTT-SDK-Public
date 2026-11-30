namespace EFT.Animations
{
	[global::System.Serializable]
	public class OldRecoilShotEffect
	{
		public bool UseOffset;
		public bool RecoilEffectOn;
		public global::ShotEffector.RecoilShotVal[] ShotRecoilProcessValues;
		public global::UnityEngine.Vector2 BasicRecoilRotationStrength;
		public global::UnityEngine.Vector2 BasicRecoilPositionStrength;
		public global::EFT.Animations.OldRotationRecoilProcess HandRotationRecoil;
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
