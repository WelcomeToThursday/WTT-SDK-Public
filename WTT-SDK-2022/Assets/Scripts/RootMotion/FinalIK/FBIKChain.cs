namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class FBIKChain
	{
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float pin;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float pull;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float push;
		[global::UnityEngine.RangeAttribute(-1f, 1f)]
		public float pushParent;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float reach;
		public global::RootMotion.FinalIK.FBIKChain.Smoothing reachSmoothing;
		public global::RootMotion.FinalIK.FBIKChain.Smoothing pushSmoothing;
		public global::RootMotion.FinalIK.IKSolver.Node[] nodes;
		public int[] children;
		public global::RootMotion.FinalIK.FBIKChain.ChildConstraint[] childConstraints;
		public global::RootMotion.FinalIK.IKConstraintBend bendConstraint;

		public enum Smoothing
		{
			None = 0,
			Exponential = 1,
			Cubic = 2,
		}

		[global::System.Serializable]
		public class ChildConstraint
		{
			public ChildConstraint(global::UnityEngine.Transform bone1, global::UnityEngine.Transform bone2, float pushElasticity = 0f, float pullElasticity = 0f)
			{
			}

			public float pushElasticity;
			public float pullElasticity;
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Transform bone1;
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Transform bone2;
		}
	}
}
