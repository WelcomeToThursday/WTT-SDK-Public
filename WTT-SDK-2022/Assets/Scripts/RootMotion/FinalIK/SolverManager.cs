namespace RootMotion.FinalIK
{
	public class SolverManager : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.TooltipAttribute("If zero, will update the solver in every LateUpdate(). Use this for chains that are animated. If > 0, will be used as updating frequency so that the solver will reach its target in the same time on all machines.")]
		public float timeStep;
		[global::UnityEngine.TooltipAttribute("If true, will fix all the Transforms used by the solver to their initial state in each Update. This prevents potential problems with unanimated bones and animator culling with a small cost of performance. Not recommended for CCD and FABRIK solvers.")]
		public bool fixTransforms = true;
	}
}
