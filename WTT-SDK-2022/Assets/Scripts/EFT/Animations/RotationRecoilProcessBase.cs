namespace EFT.Animations
{
	[global::System.Serializable]
	public class RotationRecoilProcessBase : global::EFT.Animations.RecoilProcessBase
	{
		[global::UnityEngine.TooltipAttribute("Максимальный базовый угол разброса вращения оружия от отдачи, применяеться при подсчете базового угла отдачи во время инициализации оружия")]
		public int MaxRecoilRotationAngle = 90;
	}
}
