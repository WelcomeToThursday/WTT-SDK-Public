namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKSolverFullBody : global::RootMotion.FinalIK.IKSolver
	{
		[global::UnityEngine.RangeAttribute(0f, 10f)]
		public int iterations;
		public global::RootMotion.FinalIK.FBIKChain[] chain;
		public global::RootMotion.FinalIK.IKEffector[] effectors;
		public global::RootMotion.FinalIK.IKMappingSpine spineMapping;
		public global::RootMotion.FinalIK.IKMappingBone[] boneMappings;
		public global::RootMotion.FinalIK.IKMappingLimb[] limbMappings;
	}
}
