namespace EFT.Animations
{
	[global::System.Serializable]
	public class AnimVal
	{
		public global::UnityEngine.AnimationCurve Curve;
		public float TimeShift;
		[global::UberDrawAttribute("To 160;Component 100;Intensity 100", false)]
		public global::EFT.Animations.Val[] Vals;
	}
}
