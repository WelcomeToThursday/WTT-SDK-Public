namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public abstract class IKSolver
	{
		public bool Quick;
		public global::UnityEngine.Vector3 IKPosition;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float IKPositionWeight = 1f;
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.Transform root;

		[global::System.Serializable]
		public class Node : global::RootMotion.FinalIK.IKSolver.Point
		{
			public float length;
			public float effectorPositionWeight;
			public float effectorRotationWeight;
			public global::UnityEngine.Vector3 offset;
		}

		[global::System.Serializable]
		public class Bone : global::RootMotion.FinalIK.IKSolver.Point
		{
			public float length;
			public float sqrMag;
			public global::UnityEngine.Vector3 axis;
		}

		[global::System.Serializable]
		public class Point
		{
			public global::UnityEngine.Transform transform;
			[global::UnityEngine.RangeAttribute(0f, 1f)]
			public float weight = 1f;
			public global::UnityEngine.Vector3 solverPosition;
			public global::UnityEngine.Quaternion solverRotation = global::UnityEngine.Quaternion.identity;
			public global::UnityEngine.Vector3 defaultLocalPosition;
			public global::UnityEngine.Quaternion defaultLocalRotation;
		}
	}
}
