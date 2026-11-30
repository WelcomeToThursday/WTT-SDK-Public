namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class FBIKChain
	{
		public float pin;
		public float pull;
		public float push;
		public float pushParent;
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
			public float pushElasticity;
			public float pullElasticity;
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Transform bone1;
			[global::UnityEngine.SerializeField]
			private global::UnityEngine.Transform bone2;
		}
	}
}
