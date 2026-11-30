namespace RootMotion.FinalIK
{
	[global::System.Serializable]
	public class IKConstraintBend
	{
		public global::UnityEngine.Transform bone1;
		public global::UnityEngine.Transform bone2;
		public global::UnityEngine.Transform bone3;
		public global::UnityEngine.Transform bendGoal;
		public global::UnityEngine.Vector3 direction = global::UnityEngine.Vector3.right;
		public global::UnityEngine.Quaternion rotationOffset;
		[global::UnityEngine.RangeAttribute(0f, 1f)]
		public float weight;
		public global::UnityEngine.Vector3 defaultLocalDirection;
		public global::UnityEngine.Vector3 defaultChildDirection;
	}
}
