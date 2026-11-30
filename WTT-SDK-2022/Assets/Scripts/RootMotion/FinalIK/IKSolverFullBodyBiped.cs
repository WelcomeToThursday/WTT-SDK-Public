namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKSolverFullBodyBiped : global::RootMotion.FinalIK.IKSolverFullBody
	{
		public global::UnityEngine.Transform rootNode;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float spineStiffness = 0.5f;
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float pullBodyVertical = 0.5f;
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float pullBodyHorizontal;
	}
}
