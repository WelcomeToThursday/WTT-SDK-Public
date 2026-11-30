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
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector2 BasicPlayerRecoilRotationStrength;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector2 BasicPlayerRecoilPositionStrength;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector2 BasicPlayerRecoilDegreeRange;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector3 RecoilDirection;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector2 BasicRecoilRadian;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector3 IntensitySeparateFactors;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector2 OverheatBarrelMove;
		[global::UnityEngine.HideInInspector]
		public float BarrelMoveMult;
	}
}
