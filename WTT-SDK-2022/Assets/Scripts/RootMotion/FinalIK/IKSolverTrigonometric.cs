namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKSolverTrigonometric : global::RootMotion.FinalIK.IKSolver
	{
		public global::UnityEngine.Transform target;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float IKRotationWeight;
		public global::UnityEngine.Quaternion IKRotation;
		public global::UnityEngine.Vector3 bendNormal;
		public global::RootMotion.FinalIK.IKSolverTrigonometric.TrigonometricBone bone1;
		public global::RootMotion.FinalIK.IKSolverTrigonometric.TrigonometricBone bone2;
		public global::RootMotion.FinalIK.IKSolverTrigonometric.TrigonometricBone bone3;

		[global::System.Serializable]
		public class TrigonometricBone : global::RootMotion.FinalIK.IKSolver.Bone
		{
		}
	}
}
