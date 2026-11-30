namespace EFT.Animations
{
	[global::System.Serializable]
	public class OldRecoilShotEffect : global::EFT.Animations.Recoil.IRecoilShotEffect
	{
		[global::UnityEngine.TooltipAttribute("Влияние внешних пассивных еффектов смещения, напр Эффект Дыхания")]
		public bool UseOffset;
		[global::UnityEngine.TooltipAttribute("Задействовать отдачу")]
		public bool RecoilEffectOn;
		[global::UnityEngine.TooltipAttribute("Настройки влияния на оси вращения смещения во время выстрела, здесь можно усилить ослабить кажду ось.")]
		public global::ShotEffector.RecoilShotVal[] ShotRecoilProcessValues;
		[global::UnityEngine.TooltipAttribute("Базовый расброс силы вращения, все расчеты ведутся от нее")]
		public global::UnityEngine.Vector2 BasicRecoilRotationStrength;
		[global::UnityEngine.TooltipAttribute("Базовый расброс силы смещения позиции, все расчеты ведутся от нее")]
		public global::UnityEngine.Vector2 BasicRecoilPositionStrength = new global::UnityEngine.Vector2(0.65f, 1.05f);
		public global::EFT.Animations.OldRotationRecoilProcess HandRotationRecoil;
		public global::EFT.Animations.RecoilProcessBase HandPositionRecoil;
		public global::EFT.Animations.RecoilProcessBase CameraRotationRecoil;
		public global::WeaponRecoil WeaponRecoil;
		public global::UnityEngine.Vector2 BasicPlayerRecoilRotationStrength;
		public global::UnityEngine.Vector2 BasicPlayerRecoilPositionStrength;
		public global::UnityEngine.Vector2 BasicPlayerRecoilDegreeRange;
		public global::UnityEngine.Vector3 RecoilDirection;
		public global::UnityEngine.Vector2 BasicRecoilRadian;
		public global::UnityEngine.Vector3 IntensitySeparateFactors = global::UnityEngine.Vector3.one;
		public global::UnityEngine.Vector2 OverheatBarrelMove;
		public float BarrelMoveMult;
	}
}
