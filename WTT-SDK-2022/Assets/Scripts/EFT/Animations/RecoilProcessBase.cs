namespace EFT.Animations
{
	[global::System.Serializable]
	public class RecoilProcessBase
	{
		[global::UnityEngine.TooltipAttribute("Скорость возврата к исходному положению")]
		public float ReturnSpeed;
		[global::UnityEngine.TooltipAttribute("Раскачивание")]
		public float Damping;
		[global::UnityEngine.TooltipAttribute("Сила отдачи")]
		public float Intensity;
		[global::UnityEngine.TooltipAttribute("Применение смещения извне, например эффект дыхния")]
		public bool UseOffset;
		public global::UnityEngine.Vector3 Offset;
		public global::UnityEngine.Vector3 Velocity;
		public global::UnityEngine.Vector3 Current;
		public global::UnityEngine.Vector3 ForceAccumulatorLimitless;
		public bool NeedUpdate;
		public bool StableOn;
	}
}
