namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public abstract class IKSolver
	{
		public bool Quick;
		[global::UnityEngine.HideInInspector]
		public global::UnityEngine.Vector3 IKPosition;
		public float IKPositionWeight;
		[global::UnityEngine.HideInInspector]
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Transform root;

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
			public float weight;
			public global::UnityEngine.Vector3 solverPosition;
			public global::UnityEngine.Quaternion solverRotation;
			public global::UnityEngine.Vector3 defaultLocalPosition;
			public global::UnityEngine.Quaternion defaultLocalRotation;
		}
	}
}
