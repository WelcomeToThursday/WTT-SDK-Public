namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKSolverFullBodyBiped : global::RootMotion.FinalIK.IKSolverFullBody
	{
		public global::UnityEngine.Transform rootNode;
		public float spineStiffness;
		public float pullBodyVertical;
		public float pullBodyHorizontal;
	}
}
