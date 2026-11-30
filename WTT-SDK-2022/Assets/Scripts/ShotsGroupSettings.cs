[global::System.Serializable]
public class ShotsGroupSettings
{
	public int StartShotIndex;
	public int EndShotIndex;
	[global::UnityEngine.TooltipAttribute("Разброс силы вращения, который добавляется к общим расчетам")]
	public global::UnityEngine.Vector2 ShotRecoilRotationStrength;
	[global::UnityEngine.TooltipAttribute("Разброс смещения позиции, который добавляется к общим расчетам")]
	public global::UnityEngine.Vector2 ShotRecoilPositionStrength;
	[global::UnityEngine.TooltipAttribute("Разброс угла вращения, который добавляется к общим расчетам")]
	public global::UnityEngine.Vector2 ShotRecoilRadianRange;
}
