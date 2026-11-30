namespace EFT.Animations
{
	[global::System.Serializable]
	public class NewRotationRecoilProcess : global::EFT.Animations.RotationRecoilProcessBase
	{
		[global::UnityEngine.TooltipAttribute("Диапазон вертикального смещения ствола в состоянии покоя после отдачи, прилетает с бэка")]
		public global::UnityEngine.Vector2 AfterRecoilOffsetVerticalRange = new global::UnityEngine.Vector2(-10f, 10f);
		[global::UnityEngine.TooltipAttribute("Диапазон горизонтального смещения ствола в состоянии покоя после отдачи, прилетает с бэка")]
		public global::UnityEngine.Vector2 AfterRecoilOffsetHorizontalRange = new global::UnityEngine.Vector2(-10f, 10f);
		[global::UnityEngine.TooltipAttribute("Диапазон допустимых значений для добавляемого во время стабилизации к основному углу разброса, прилетает с бэка")]
		public global::UnityEngine.Vector2 ProgressRecoilAngleOnStable = new global::UnityEngine.Vector2(2f, 30f);
		[global::UnityEngine.TooltipAttribute("Диапазон вертикального смещения ствола в состоянии покоя после отдачи")]
		public float ToNextStablePointDistanceLimit = 0.95f;
		[global::UnityEngine.TooltipAttribute("Диапазон рандомной дистанции следующией точки отдачи по расчитанному направлению из точки стабилизации")]
		public global::UnityEngine.Vector2 NextStablePointDistanceRange = new global::UnityEngine.Vector2(0.1f, 8f);
		[global::UnityEngine.TooltipAttribute("Сила с которой ствол будет отклоняться в сторону во время расчет траектории возврата оружия, прилетает с бэка")]
		public float RecoilReturnTrajectoryOffset = 0.01f;
		[global::UnityEngine.TooltipAttribute("Величина, добавляемая к общему углу разброса отдачи за каждый выстрел во время стабилизации огня, прилетает с бэка")]
		public float StableAngleIncreaseStep = 2.5f;
		[global::UnityEngine.TooltipAttribute("Величина затухания импульса силы смещения траектории возвращения ствола, прилетает с бэка")]
		public float ReturnTrajectoryDumping = 0.1f;
		[global::UnityEngine.TooltipAttribute("Множитель силы вращения ствола для категории оружия, прилетает с бэка")]
		public float CategoryIntensityMultiplier = 0.5f;
		[global::UnityEngine.TooltipAttribute("Скорость смещения ствола к следующей точке потенциального выстрела во время стабилизации огня")]
		public float ToNextCurrentSpeed = 0.2f;
		[global::UnityEngine.TooltipAttribute("Дополнительный модификатор отдачи, работающий при вертикальном упоре оружия")]
		public float MountVerticalRecoilMultiplier = 0.75f;
		[global::UnityEngine.TooltipAttribute("Дополнительный модификатор отдачи, работающий при горизонтальном упоре оружия")]
		public float MountHorizontalRecoilMultiplier = 0.6f;
		[global::UnityEngine.TooltipAttribute("Дополнительный модификатор cкорости возврата к исходному положению, работающий при упоре оружия")]
		public float MountingReturnHandSpeedMultiplier = 1f;
		[global::UnityEngine.TooltipAttribute("Дополнительный модификатор отдачи, работающий при упоре оружия на сошки")]
		public float BipodRecoilMultiplier = 0.2f;
		[global::UnityEngine.TooltipAttribute("Дополнительный модификатор cкорости возврата к исходному положению, работающий при упоре оружия на сошки")]
		public float BipodReturnHandSpeedMultiplier = 1f;
		[global::UnityEngine.TooltipAttribute("Параметр указывающий на сброс данных отдачи после выстрела в дефолтное состояние")]
		public bool ResetAfterShot;
		[global::UnityEngine.TooltipAttribute("Множитель скорости возврата вращения ствола в зависимости от времени автоматического огня")]
		public global::UnityEngine.AnimationCurve ReturnSpeedCurve;
		public bool AutoFireOn;
		public float MultiplayerByShotIndex = 1f;
		public float CurrentAngleAdd;
	}
}
