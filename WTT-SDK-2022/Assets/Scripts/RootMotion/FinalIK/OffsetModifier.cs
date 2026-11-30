namespace RootMotion.FinalIK
{
	public abstract class OffsetModifier : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("The master weight")]
		public float weight = 1f;
		[global::UnityEngine.TooltipAttribute("Reference to the FBBIK component")]
		[global::UnityEngine.SerializeField]
		protected global::RootMotion.FinalIK.FullBodyBipedIK ik;
	}
}
