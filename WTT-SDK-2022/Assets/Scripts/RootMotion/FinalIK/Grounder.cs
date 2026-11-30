namespace RootMotion.FinalIK
{
	public abstract class Grounder : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("The master weight. Use this to fade in/out the grounding effect.")]
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight;
		[global::UnityEngine.TooltipAttribute("The Grounding solver. Not to confuse with IK solvers.")]
		public global::RootMotion.FinalIK.Grounding solver;
	}
}
