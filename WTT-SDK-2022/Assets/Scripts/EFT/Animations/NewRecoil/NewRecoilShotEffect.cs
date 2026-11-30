namespace EFT.Animations.NewRecoil
{
	[global::System.Serializable]
	public class NewRecoilShotEffect : global::EFT.Animations.Recoil.IRecoilShotEffect
	{
		[global::UnityEngine.TooltipAttribute("Влияние внешних пассивных еффектов смещения, напр Эффект Дыхания")]
		public bool UseOffset;
		[global::UnityEngine.TooltipAttribute("Задействовать отдачу")]
		public bool RecoilEffectOn;
		public bool ProgressPowerOn = true;
		[global::UnityEngine.TooltipAttribute("С какого выстрела по счету начинаеться прогрессирование силы выстрела до полной")]
		public int ProgressPowerShot = 1;
		[global::UnityEngine.TooltipAttribute("Мультипликатор  входящих параметров разброса вращения")]
		public float IncomingRotationStrengthMultiplier = 0.1399f;
		[global::UnityEngine.TooltipAttribute("Настройки влияния на оси вращения смещения во время выстрела, здесь можно усилить ослабить кажду ось.")]
		public global::ShotEffector.RecoilShotVal[] ShotRecoilProcessValues;
		[global::UnityEngine.TooltipAttribute("Настройки групп выстрелов, если один и тот же выстрел попадает в разные группы, то значения из этих групп суммируются при расчетах. Приходит из таксы")]
		public global::System.Collections.Generic.List<global::ShotsGroupSettings> ShotsGroupsSettings;
		[global::UnityEngine.TooltipAttribute("Базовый расброс силы вращения, все расчеты ведутся от нее")]
		public global::UnityEngine.Vector2 BasicRecoilRotationStrengthRange = new global::UnityEngine.Vector2(0.9f, 1.15f);
		[global::UnityEngine.TooltipAttribute("Базовый расброс силы смещения позиции, все расчеты ведутся от нее")]
		public global::UnityEngine.Vector2 BasicRecoilPositionStrengthRange = new global::UnityEngine.Vector2(0.65f, 1.05f);
		[global::UnityEngine.TooltipAttribute("Номер выстрела стабилизации во время автоматического огня")]
		public int RecoilStableShotIndex = 3;
		public global::EFT.Animations.NewRotationRecoilProcess HandRotationRecoil;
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
